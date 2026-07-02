using NewMagicDesk.Models;
using Spectre.Console;

namespace NewMagicDesk.Services
{
    public static class ConsoleUtils
    {
        private static readonly Random _random = new();
        private static int TerminalWidth => Console.WindowWidth - 1;
        private static ColorPalette RandomColor() =>
            Palette.All[_random.Next(Palette.All.Count)];
        private static ColorPalette TitleColor() =>
            GlobalConfigs.TitleRandomColor ? RandomColor() : Palette.Fuchsia;
        private static void PrintColored(string content, ColorPalette color) =>
            AnsiConsole.Markup($"[{color.Color}]{content}[/]");

        /// <summary>
        /// Gera uma linha divisória com o caractere especificado.
        /// Se um título for informado, ele é centralizado na linha.
        /// Se <paramref name="count"/> for informado, usa quantidade fixa de caracteres de cada lado ao invés da largura do terminal.
        /// </summary>
        /// <param name="title">Título opcional centralizado na linha.</param>
        /// <param name="character">Caractere usado para preencher a linha. Padrão: '═'</param>
        /// <param name="count">Quantidade fixa de caracteres de cada lado. Se nulo, usa a largura do terminal.</param>
        public static string Divider(string? title = null, char character = '═', int? count = null)
        {
            if (string.IsNullOrEmpty(title))
            {
                var width = count.HasValue ? count.Value * 2 : TerminalWidth;
                return new string(character, width);
            }

            if (count.HasValue)
            {
                var side = new string(character, count.Value);
                return $"{side} {title} {side}";
            }

            var padding = TerminalWidth - title.Length - 1;
            var left = padding / 2;
            var right = padding - left;
            return $"{new string(character, left)} {title} {new string(character, right)}";
        }

        /// <summary>
        /// Imprime conteúdo centralizado no terminal.
        /// Se <paramref name="title"/> for informado, <paramref name="text"/> é ignorado.
        /// </summary>
        public static void Center(string? text = null, string? title = null, ColorPalette? color = null)
        {
            var content = title ?? text;
            if (content is null) return;

            var width = TerminalWidth;
            var padding = Math.Max(0, (width - content.Length) / 2);
            var paddingStr = new string(' ', padding);

            if (title is not null)
            {
                AnsiConsole.Markup(paddingStr);
                PrintColored(title, TitleColor());
                AnsiConsole.WriteLine();
            }
            else
            {
                AnsiConsole.Markup(paddingStr);
                PrintColored(text!, color ?? Palette.Gray100);
                AnsiConsole.WriteLine();
            }
        }

        /// <summary>
        /// Imprime conteúdo alinhado à esquerda.
        /// Se <paramref name="title"/> for informado, <paramref name="text"/> é ignorado.
        /// </summary>
        public static void Left(string? text = null, string? title = null, ColorPalette? color = null)
        {
            if (title is not null)
            {
                PrintColored(title, TitleColor());
                AnsiConsole.WriteLine();
            }
            else if (text is not null)
            {
                PrintColored(text, color ?? Palette.Gray100);
                AnsiConsole.WriteLine();
            }
        }

        /// <summary>
        /// Imprime conteúdo alinhado à direita.
        /// Se <paramref name="title"/> for informado, <paramref name="text"/> é ignorado.
        /// </summary>
        public static void Right(string? text = null, string? title = null, ColorPalette? color = null)
        {
            var content = title ?? text;
            if (content is null) return;

            var width = TerminalWidth;
            var padding = Math.Max(0, width - content.Length);
            var paddingStr = new string(' ', padding);

            AnsiConsole.Markup(paddingStr);

            if (title is not null)
            {
                PrintColored(title, TitleColor());
                AnsiConsole.WriteLine();
            }
            else
            {
                PrintColored(text!, color ?? Palette.Gray100);
                AnsiConsole.WriteLine();
            }
        }

        /// <summary>
        /// Imprime uma linha de markup já formatado manualmente (ex: contendo suas próprias
        /// tags de cor), sem aplicar nenhuma cor adicional por cima. Útil para mensagens de
        /// status que usam cores fora da paleta padrão (ex: verde/vermelho de sucesso/erro).
        /// </summary>
        public static void Raw(string markup)
        {
            AnsiConsole.Markup(markup);
            AnsiConsole.WriteLine();
        }

        /// <summary>
        /// Imprime uma ou mais linhas em branco para espaçamento.
        /// </summary>
        /// <param name="lines">Quantidade de linhas em branco. Padrão: 1</param>
        public static void Br(int lines = 1)
        {
            for (int i = 0; i < lines; i++)
                AnsiConsole.WriteLine();
        }

        /// <summary>
        /// Limpa o console de forma completa, incluindo o scrollback buffer
        /// (histórico de rolagem), não apenas a área visível.
        /// Em terminais que não suportam ANSI, faz fallback para Console.Clear().
        /// </summary>
        public static void HardClear()
        {
            try
            {
                int width = Console.BufferWidth;
                int height = Console.WindowHeight;

                Console.SetWindowPosition(0, 0);
                Console.SetBufferSize(width, height);
                Console.Clear();
            }
            catch
            {
                Console.Write("\x1b[3J\x1b[2J\x1b[H");
                Console.Clear();
            }
        }
    }
}