using NewMagicDesk.Models;
using NewMagicDesk.Services;
using Spectre.Console;

namespace NewMagicDesk.Commands
{
    /// <summary>
    /// Exibe o status atual dos dispositivos de áudio do sistema (saída, entrada,
    /// volume e mudo), sem depender de nenhum perfil salvo. Usado para conferência
    /// rápida ou como tela "idle" (aliases dash/afk).
    /// </summary>
    public class DashboardCommand
    {
        private readonly AudioService _audioService = new();

        public ResultLog Execute()
        {
            var current = _audioService.CaptureCurrent(GlobalConfigs.Profile);

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Fuchsia)
                .AddColumn(new TableColumn("Campo"))
                .AddColumn(new TableColumn("Valor"));

            void Row(string field, string value) => table.AddRow(
                $"[{Palette.DeepPink3_1.Color}]{Markup.Escape(field)}[/]",
                $"[{Palette.Gray100.Color}]{Markup.Escape(value)}[/]");

            Row("Perfil atual", GlobalConfigs.Profile);
            Row("Saída", current.OutputDeviceName ?? "-");
            Row("Entrada", current.InputDeviceName ?? "-");
            Row("Volume", current.Volume.ToString("0"));
            Row("Mudo", current.Muted ? "Sim" : "Não");

            return ResultLog.Table(table, animateIdle: true);
        }
    }
}
