using NewMagicDesk.Models;
using NewMagicDesk.Services;
using NewMagicDesk.Utils;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace NewMagicDesk.Commands
{
    public class DeskCommand
    {
        private readonly AudioService _audioService = new();

        public async Task<ResultLog> Execute(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return ResultLog.Fail("Query vazia");

            var parts = query.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                return ResultLog.Fail("Uso: desk <store|switch|default|delete|list|info|infoall> [nome]");

            var subCommand = parts[1].ToLowerInvariant();
            var name = parts.Length > 2 ? string.Join(' ', parts.Skip(2)) : null;

            return subCommand switch
            {
                "store" or "st" => await Store(name),
                "switch" or "sw" => await Switch(name),
                "default" => await SwitchTo("default"),
                "delete" => Delete(name),
                "list" => List(),
                "info" => Info(name, showIds: false),
                "infoall" => Info(name, showIds: true),
                _ => ResultLog.Fail($"Subcomando desconhecido: '{subCommand}'")
            };
        }

        private async Task<ResultLog> Store(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ResultLog.Fail("Informe um nome. Uso: desk store <nome>");

            if (string.Equals(name, "CUSTOM", StringComparison.OrdinalIgnoreCase))
                return ResultLog.Fail("Esse nome é reservado.");

            ResultLog result = ResultLog.Fail("Falha desconhecida ao salvar.");

            await ProgressRunner.RunAsync("Salvando perfil", async ctx =>
            {
                var captureTask = ctx.AddTask("Capturando dispositivos de áudio");
                var saveTask = ctx.AddTask("Gravando perfil em disco");

                var profile = await Task.Run(() => _audioService.CaptureCurrent(name));
                captureTask.Increment(100);

                AudioProfileStore.Save(profile);
                saveTask.Increment(100);

                result = ResultLog.Ok($"Perfil '{name}' salvo com sucesso.");
            });

            return result;
        }

        /// <summary>
        /// "switch" com nome troca direto. Sem nome, abre a seleção interativa
        /// de perfis salvos, igual usado em <see cref="Info"/>.
        /// </summary>
        private async Task<ResultLog> Switch(string? name)
        {
            var resolved = ResolveProfileName(name);

            if (resolved.Cancelled)
                return ResultLog.Fail("Operação cancelada.");

            if (resolved.Name is null)
                return ResultLog.Fail("Nenhum perfil salvo ainda. Use 'desk store <nome>' primeiro.");

            return await SwitchTo(resolved.Name);
        }

        private async Task<ResultLog> SwitchTo(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                name = "default";

            var profile = AudioProfileStore.Get(name);
            if (profile is null)
                return ResultLog.Fail($"Perfil '{name}' não encontrado.");

            ResultLog result = ResultLog.Fail("Falha desconhecida ao trocar perfil.");

            await ProgressRunner.RunAsync("Aplicando perfil", async ctx =>
            {
                var task = ctx.AddTask($"Aplicando '{profile.Name}'");

                var applyResult = await _audioService.ApplyAsync(profile);
                task.Increment(100);

                if (applyResult.Success)
                {
                    if (!string.Equals(GlobalConfigs.Profile, profile.Name, StringComparison.OrdinalIgnoreCase))
                        GlobalConfigs.PreviousProfile = GlobalConfigs.Profile;

                    GlobalConfigs.Profile = profile.Name;
                }

                var message = applyResult.Success
                    ? $"Perfil '{profile.Name}' aplicado com sucesso."
                    : $"Não foi possível aplicar todos os dispositivos do perfil '{profile.Name}'.";

                if (applyResult.Warnings.Count > 0)
                    message += "\n" + string.Join('\n', applyResult.Warnings.Select(w => $"⚠ {w}"));

                result = applyResult.Success ? ResultLog.Ok(message) : ResultLog.Fail(message);
            });

            return result;
        }

        private ResultLog Delete(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ResultLog.Fail("Informe um nome. Uso: desk delete <nome>");

            var removed = AudioProfileStore.Delete(name);

            return removed
                ? ResultLog.Ok($"Perfil '{name}' removido.")
                : ResultLog.Fail($"Perfil '{name}' não encontrado.");
        }

        private ResultLog List()
        {
            var profiles = AudioProfileStore.LoadAll();

            if (profiles.Count == 0)
                return ResultLog.Result("Nenhum perfil salvo ainda.");

            var names = profiles.Values.Select(p => p.Name).OrderBy(n => n);
            return ResultLog.Result("Perfis salvos:\n" + string.Join('\n', names.Select(n => $"  - {n}")));
        }

        /// <summary>
        /// Mostra os detalhes de um perfil em uma tabela. Se <paramref name="name"/> não for
        /// informado, abre a seleção interativa de perfis salvos (mesmo comportamento do "switch"
        /// sem nome).
        /// </summary>
        private ResultLog Info(string? name, bool showIds)
        {
            var resolved = ResolveProfileName(name);

            if (resolved.Cancelled)
                return ResultLog.Fail("Operação cancelada.");

            if (resolved.Name is null)
                return ResultLog.Fail("Nenhum perfil salvo ainda. Use 'desk store <nome>' primeiro.");

            var profile = AudioProfileStore.Get(resolved.Name);
            if (profile is null)
                return ResultLog.Fail($"Perfil '{resolved.Name}' não encontrado.");

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Fuchsia)
                .AddColumn(new TableColumn("Campo"))
                .AddColumn(new TableColumn("Valor"));

            void Row(string field, string value) => table.AddRow(
                $"[{Palette.DeepPink3_1.Color}]{Markup.Escape(field)}[/]",
                $"[{Palette.Gray100.Color}]{Markup.Escape(value)}[/]");

            Row("Nome", profile.Name);
            Row("Saída", profile.OutputDeviceName ?? "-");
            Row("Entrada", profile.InputDeviceName ?? "-");
            Row("Volume", profile.Volume.ToString("0"));
            Row("Mudo", profile.Muted ? "Sim" : "Não");

            if (showIds)
            {
                Row("OutputDeviceId", profile.OutputDeviceId ?? "-");
                Row("InputDeviceId", profile.InputDeviceId ?? "-");
            }

            IRenderable finalRenderable = table;

            if (profile.AppOverrides.Count > 0)
            {
                var appTable = new Table()
                    .Border(TableBorder.Simple)
                    .BorderColor(Color.DeepPink4)
                    .ShowHeaders()
                    .AddColumn(new TableColumn("App"))
                    .AddColumn(new TableColumn("Saída"));

                foreach (var app in profile.AppOverrides)
                {
                    appTable.AddRow(
                        $"[{Palette.Fuchsia.Color}]{Markup.Escape(app.ProcessName)}[/]",
                        $"[{Palette.Gray100.Color}]{Markup.Escape(app.DeviceName ?? "-")}[/]");
                }

                finalRenderable = new Rows(
                    table,
                    new Markup($"\n[{Palette.DeepPink3_1.Color}]Apps com saída diferente do padrão:[/]"),
                    appTable
                );
            }

            return ResultLog.Table(finalRenderable);
        }

        private readonly record struct ProfileResolution(string? Name, bool Cancelled);

        /// <summary>
        /// Resolve o nome de um perfil: se <paramref name="name"/> já foi informado, retorna
        /// ele direto. Caso contrário, busca a lista de perfis salvos e abre uma seleção
        /// interativa (igual ao antigo "switch" sem argumento), retornando o escolhido.
        /// </summary>
        private static ProfileResolution ResolveProfileName(string? name)
        {
            if (!string.IsNullOrWhiteSpace(name))
                return new ProfileResolution(name, Cancelled: false);

            var profiles = AudioProfileStore.LoadAll();
            if (profiles.Count == 0)
                return new ProfileResolution(null, Cancelled: false);

            var names = profiles.Values.Select(p => p.Name).OrderBy(n => n).ToList();
            var chosen = SelectionMenu.Show("Selecione um perfil (↑/↓ + Enter, Esc cancela):", names);

            return chosen is null
                ? new ProfileResolution(null, Cancelled: true)
                : new ProfileResolution(chosen, Cancelled: false);
        }
    }
}