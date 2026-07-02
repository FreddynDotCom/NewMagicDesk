using NewMagicDesk;
using NewMagicDesk.Commands;
using NewMagicDesk.Models;
using NewMagicDesk.Services;
using NewMagicDesk.Utils;
using Spectre.Console;

public class Program
{
    private static readonly string[] DeskAliases = { "desk", "magic" };
    private static readonly string[] VolumeAliases = { "volume", "vol", "mute" };
    private static readonly string[] DashboardAliases = { "dashboard", "dash", "afk" };
    private static readonly string[] HelpAliases = { "help", "?" };

    private static async Task Main(string[] args)
    {
        ConsoleUtils.HardClear();
        OperationGuard.Initialize();

        var desk = new DeskCommand();
        var volume = new VolumeCommand();
        var dashboard = new DashboardCommand();
        var help = new HelpCommand();

        if (args.Length > 0)
        {
            await RunDirectCommand(args, desk, volume, dashboard, help);
            return;
        }

        await RunInteractiveLoop(desk, volume, dashboard, help);
    }

    /// <summary>
    /// Executa um único comando a partir dos argumentos de linha de comando
    /// (ex: "newmagic desk sw PC") e encerra o processo, sem entrar no loop interativo.
    /// </summary>
    private static async Task RunDirectCommand(string[] args, DeskCommand desk, VolumeCommand volume, DashboardCommand dashboard, HelpCommand help)
    {
        var firstWord = args[0].ToLowerInvariant();
        var rest = args.Skip(1).ToArray();

        if (DeskAliases.Contains(firstWord))
        {
            var canonical = rest.Length == 0 ? "desk" : $"desk {string.Join(' ', rest)}";
            var result = await desk.Execute(canonical);
            PrintDirectResult(result);
        }
        else if (VolumeAliases.Contains(firstWord))
        {
            var canonical = string.Join(' ', args); // VolumeCommand.Execute espera o input original completo
            await volume.Execute(canonical);
        }
        else if (DashboardAliases.Contains(firstWord))
        {
            var result = dashboard.Execute();
            PrintDirectResult(result);
        }
        else if (HelpAliases.Contains(firstWord))
        {
            var result = help.Execute();
            PrintDirectResult(result);
        }
        else
        {
            AnsiConsole.MarkupLine("[red]Comando desconhecido.[/] Use: newmagic <desk|volume|dashboard|help> [...]");
        }
    }

    /// <summary>
    /// Imprime o resultado de um comando no modo direto (sem HardClear, sem animação,
    /// já que o processo encerra logo em seguida).
    /// </summary>
    private static void PrintDirectResult(ResultLog result)
    {
        if (result.Renderable is not null)
        {
            AnsiConsole.Write(result.Renderable);
            return;
        }

        var color = result.Code switch
        {
            ResultCode.Ok => "green",
            ResultCode.HideOk => (string?)null,
            ResultCode.Fail => "red",
            ResultCode.Result => Palette.Gray100.Color,
            _ => Palette.Gray100.Color
        };

        foreach (var line in result.Message.Split('\n'))
        {
            if (color is not null)
                AnsiConsole.MarkupLine($"[{color}]{Markup.Escape(line)}[/]");
        }
    }

    private static async Task RunInteractiveLoop(DeskCommand desk, VolumeCommand volume, DashboardCommand dashboard, HelpCommand help)
    {
        var banner = new Banner();

        while (true)
        {
            PrintHeader(banner);

            var userInput = AutoCompleteInput.Read("> ");
            var normalized = userInput.Trim();

            if (string.Equals(normalized, "exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.Beep();
                break;
            }
            else if (DashboardAliases.Any(a => normalized.Equals(a, StringComparison.OrdinalIgnoreCase)))
            {
                var result = dashboard.Execute();
                RenderResult(result);
            }
            else if (DeskAliases.Any(a => normalized.StartsWith(a, StringComparison.OrdinalIgnoreCase)))
            {
                var result = await desk.Execute(BuildCanonical(normalized, "desk"));
                RenderResult(result);
            }
            else if (VolumeAliases.Any(a => normalized.StartsWith(a, StringComparison.OrdinalIgnoreCase)))
            {
                await volume.Execute(userInput);
            }
            else if (HelpAliases.Any(a => normalized.Equals(a, StringComparison.OrdinalIgnoreCase)))
            {
                var result = help.Execute();
                RenderResult(result);
            }

            ConsoleUtils.HardClear();
        }

        Console.Clear();
    }

    private static void RenderResult(ResultLog result)
    {
        if (result.Renderable is not null)
        {
            ConsoleUtils.HardClear();
            AnsiConsole.Write(result.Renderable);

            if (result.AnimateIdle)
                WaitForKeyAnimated();
            else
                WaitForKey();

            return;
        }

        var color = result.Code switch
        {
            ResultCode.Ok => "green",
            ResultCode.HideOk => null,
            ResultCode.Fail => "red",
            ResultCode.Result => Palette.Gray100.Color,
            _ => Palette.Gray100.Color
        };

        ConsoleUtils.Br();
        foreach (var line in result.Message.Split('\n'))
        {
            if (color is not null)
                ConsoleUtils.Raw($"[{color}]{Markup.Escape(line)}[/]");
        }

        WaitForKey();
    }

    private static void WaitForKey()
    {
        ConsoleUtils.Br();
        ConsoleUtils.Left(text: "...", color: Palette.DeepPink3_1);
        Console.ReadKey(intercept: true);
    }

    private static void WaitForKeyAnimated()
    {
        ConsoleUtils.Br();

        int topLine = Console.CursorTop;
        double t = 0;
        double speed = 0.015;

        while (true)
        {
            while (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        speed = Math.Min(speed + 0.005, 0.10);
                        break;

                    case ConsoleKey.DownArrow:
                        speed = Math.Max(speed - 0.005, 0.001);
                        break;

                    default:
                        return;
                }
            }

            Console.SetCursorPosition(0, topLine);
            Banner.PrintTitleCenterGradientFrame(t);

            t += speed;
            Thread.Sleep(80);
        }
    }

    private static string BuildCanonical(string input, string canonicalName)
    {
        int spaceIndex = input.IndexOf(' ');
        var argsAfter = spaceIndex >= 0 ? input[(spaceIndex + 1)..] : "";
        return string.IsNullOrEmpty(argsAfter) ? canonicalName : $"{canonicalName} {argsAfter}";
    }

    private static void PrintHeader(Banner banner)
    {
        ConsoleUtils.Br();
        banner.PrintTitleCenter();
        ConsoleUtils.Center(text: GlobalConfigs.SubTitleFirst);
        PrintSubTitle();
    }

    private static void PrintSubTitle()
    {
        ConsoleUtils.Br();
        ConsoleUtils.Left(text: $"Perfil selecionado: [{Palette.Fuchsia.Color}]{GlobalConfigs.Profile}[/]");
        ConsoleUtils.Left(text: GlobalConfigs.SubTitleSecond);
        ConsoleUtils.Br();
    }
}