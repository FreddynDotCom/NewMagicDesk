using NewMagicDesk.Models;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace NewMagicDesk.Commands
{
    /// <summary>
    /// Exibe a lista de comandos disponíveis e seus respectivos subcomandos,
    /// reaproveitando as mesmas listas usadas pelo autocomplete
    /// (<see cref="GlobalConfigs.ListCommands"/> e <see cref="GlobalConfigs.CommandGroups"/>),
    /// para que a tela de ajuda nunca fique dessincronizada dos comandos reais.
    /// </summary>
    public class HelpCommand
    {
        public ResultLog Execute()
        {
            var commandsTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Fuchsia)
                .AddColumn(new TableColumn("Comando"))
                .AddColumn(new TableColumn("Descrição"));

            foreach (var command in GlobalConfigs.ListCommands)
            {
                commandsTable.AddRow(
                    $"[{Palette.Fuchsia.Color}]{Markup.Escape(command.Name)}[/]",
                    $"[{Palette.Gray100.Color}]{Markup.Escape(command.Description)}[/]");
            }

            var renderables = new List<IRenderable> { commandsTable };

            foreach (var group in GlobalConfigs.CommandGroups)
            {
                var groupTable = new Table()
                    .Border(TableBorder.Simple)
                    .BorderColor(Color.DeepPink4)
                    .AddColumn(new TableColumn("Subcomando"))
                    .AddColumn(new TableColumn("Descrição"));

                foreach (var sub in group.SubCommands)
                {
                    groupTable.AddRow(
                        $"[{Palette.DeepPink3_1.Color}]{Markup.Escape(sub.Name)}[/]",
                        $"[{Palette.Gray100.Color}]{Markup.Escape(sub.Description)}[/]");
                }

                renderables.Add(new Markup($"\n[{Palette.DeepPink3_1.Color}]{Markup.Escape(string.Join(" / ", group.Aliases))}[/]"));
                renderables.Add(groupTable);
            }

            return ResultLog.Table(new Rows(renderables));
        }
    }
}
