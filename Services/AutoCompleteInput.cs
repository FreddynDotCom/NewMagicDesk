using Spectre.Console;
using NewMagicDesk.Models;

namespace NewMagicDesk.Services
{
    public static class AutoCompleteInput
    {
        public static string Read(string prompt)
        {
            var input = new System.Text.StringBuilder();
            int selectedIndex = -1;
            int previousLineCount = 0;

            int reservedLines = GlobalConfigs.CommandGroups
                .Select(g => g.SubCommands.Count)
                .Append(GlobalConfigs.ListCommands.Count)
                .Max();

            AnsiConsole.Markup(prompt);
            int inputLineLeft = Console.CursorLeft;

            for (int i = 0; i < reservedLines; i++)
                Console.WriteLine();

            int inputLineTop = Console.CursorTop - reservedLines;
            SafeSetCursorPosition(inputLineLeft, inputLineTop);

            while (true)
            {
                var suggestions = GetContextualSuggestions(input.ToString());

                if (selectedIndex >= suggestions.Count)
                    selectedIndex = suggestions.Count - 1;

                RedrawInputLine(inputLineTop, inputLineLeft, input.ToString());
                DrawSuggestions(inputLineTop, suggestions, selectedIndex, ref previousLineCount);
                SafeSetCursorPosition(Math.Min(inputLineLeft + input.Length, Console.WindowWidth - 1), inputLineTop);

                var key = Console.ReadKey(intercept: true);

                switch (key.Key)
                {
                    case ConsoleKey.Enter:
                        ClearSuggestions(inputLineTop, ref previousLineCount);
                        SafeSetCursorPosition(0, inputLineTop + 1);
                        return input.ToString();

                    case ConsoleKey.Backspace:
                        if (input.Length > 0)
                            input.Length--;
                        selectedIndex = -1;
                        break;

                    case ConsoleKey.Escape:
                        input.Clear();
                        selectedIndex = -1;
                        break;

                    case ConsoleKey.DownArrow:
                        if (suggestions.Count > 0)
                            selectedIndex = (selectedIndex + 1) % suggestions.Count;
                        break;

                    case ConsoleKey.UpArrow:
                        if (suggestions.Count > 0)
                            selectedIndex = selectedIndex <= 0 ? suggestions.Count - 1 : selectedIndex - 1;
                        break;

                    case ConsoleKey.Tab:
                        if (suggestions.Count > 0)
                        {
                            var chosen = selectedIndex >= 0 ? suggestions[selectedIndex] : suggestions[0];
                            ReplaceLastToken(input, chosen.Name);
                        }
                        selectedIndex = -1;
                        break;

                    default:
                        if (!char.IsControl(key.KeyChar))
                        {
                            input.Append(key.KeyChar);
                            selectedIndex = -1;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Decide quais sugestões mostrar com base na posição do cursor/token atual:
        /// - 1º token: sugere comandos de <see cref="GlobalConfigs.ListCommands"/>
        /// - 2º token: sugere os subcomandos do <see cref="CommandGroup"/> cujo alias
        ///   bate com o 1º token, generalizado para qualquer comando (desk, effect, volume, etc).
        /// - 3º token em diante: nenhuma sugestão (nomes de perfil, valores, etc).
        /// </summary>
        private static List<CommandInfo> GetContextualSuggestions(string fullInput)
        {
            var tokens = fullInput.Split(' ');

            if (tokens.Length <= 1)
            {
                var current = tokens.Length == 0 ? "" : tokens[0];
                if (string.IsNullOrEmpty(current)) return new();

                return GlobalConfigs.ListCommands
                    .Where(c => c.Name.StartsWith(current, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (tokens.Length == 2)
            {
                var firstWord = tokens[0].ToLowerInvariant();
                var group = GlobalConfigs.CommandGroups.FirstOrDefault(g => g.Aliases.Contains(firstWord));

                if (group is not null)
                {
                    var current = tokens[1];
                    return group.SubCommands
                        .Where(c => c.Name.StartsWith(current, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
            }

            return new();
        }

        /// <summary>
        /// Substitui apenas o último token digitado (após o último espaço) pela sugestão escolhida,
        /// preservando os tokens anteriores intactos.
        /// </summary>
        private static void ReplaceLastToken(System.Text.StringBuilder input, string replacement)
        {
            var text = input.ToString();
            int lastSpace = text.LastIndexOf(' ');

            input.Clear();
            if (lastSpace >= 0)
                input.Append(text[..(lastSpace + 1)]);

            input.Append(replacement);
        }

        private static void RedrawInputLine(int top, int left, string text)
        {
            SafeSetCursorPosition(left, top);
            Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - left - 1)));
            SafeSetCursorPosition(left, top);
            Console.Write(text);
        }

        private static void DrawSuggestions(int inputLineTop, List<CommandInfo> suggestions, int selectedIndex, ref int previousLineCount)
        {
            ClearSuggestions(inputLineTop, ref previousLineCount);

            int maxNameLength = suggestions.Count > 0 ? suggestions.Max(s => s.Name.Length) : 0;

            for (int i = 0; i < suggestions.Count; i++)
            {
                SafeSetCursorPosition(0, inputLineTop + 1 + i);

                var name = suggestions[i].Name.PadRight(maxNameLength);
                var description = suggestions[i].Description;

                if (i == selectedIndex)
                    AnsiConsole.Markup($"  [{Palette.Fuchsia.Color}]> {Markup.Escape(name)}[/]  [{Palette.DeepPink3_1.Color}]{Markup.Escape(description)}[/]");
                else
                    AnsiConsole.Markup($"  [{Palette.Gray100.Color}]{Markup.Escape(name)}[/]  [{Palette.DeepPink3_1.Color}]{Markup.Escape(description)}[/]");
            }

            previousLineCount = suggestions.Count;
        }

        private static void ClearSuggestions(int inputLineTop, ref int lineCount)
        {
            for (int i = 0; i < lineCount; i++)
            {
                SafeSetCursorPosition(0, inputLineTop + 1 + i);
                Console.Write(new string(' ', Console.WindowWidth - 1));
            }
            lineCount = 0;
        }

        private static void SafeSetCursorPosition(int left, int top)
        {
            left = Math.Clamp(left, 0, Math.Max(0, Console.BufferWidth - 1));
            top = Math.Clamp(top, 0, Math.Max(0, Console.BufferHeight - 1));
            Console.SetCursorPosition(left, top);
        }
    }
}
