using NewMagicDesk.Models;
using Spectre.Console;

namespace NewMagicDesk.Utils
{
    public static class SelectionMenu
    {
        /// <summary>
        /// Exibe uma lista navegável com setas (↑/↓), Enter confirma, Esc cancela.
        /// Retorna null se o usuário cancelar.
        /// </summary>
        public static string? Show(string title, List<string> options)
        {
            if (options.Count == 0) return null;

            AnsiConsole.MarkupLine($"[{Palette.DeepPink4.Color}]{Markup.Escape(title)}[/]");
            int listTop = Console.CursorTop;
            int selected = 0;

            for (int i = 0; i < options.Count; i++)
                Console.WriteLine();

            void Draw()
            {
                for (int i = 0; i < options.Count; i++)
                {
                    Console.SetCursorPosition(0, listTop + i);
                    Console.Write(new string(' ', Console.WindowWidth - 1));
                    Console.SetCursorPosition(0, listTop + i);

                    if (i == selected)
                        AnsiConsole.Markup($"  [{Palette.Fuchsia.Color}]> {Markup.Escape(options[i])}[/]");
                    else
                        AnsiConsole.Markup($"  [{Palette.Gray100.Color}]{Markup.Escape(options[i])}[/]");
                }
            }

            Draw();

            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selected = selected == 0 ? options.Count - 1 : selected - 1;
                        Draw();
                        break;

                    case ConsoleKey.DownArrow:
                        selected = (selected + 1) % options.Count;
                        Draw();
                        break;

                    case ConsoleKey.Enter:
                        Console.SetCursorPosition(0, listTop + options.Count);
                        return options[selected];

                    case ConsoleKey.Escape:
                        Console.SetCursorPosition(0, listTop + options.Count);
                        return null;
                }
            }
        }
    }
}