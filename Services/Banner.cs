using Spectre.Console;
using NewMagicDesk.Models;

namespace NewMagicDesk.Services
{
    public class Banner
    {
        /// <summary>
        /// Representação estática em ASCII art do título "NewMagicDesk".
        /// Utilizada como banner de abertura da aplicação, sem aplicação de estilos ou cores.
        /// </summary>
        public static readonly string Title = """
            ███╗   ██╗███████╗██╗    ██╗███╗   ███╗ █████╗  ██████╗ ██╗ ██████╗██████╗ ███████╗███████╗██╗  ██╗
            ████╗  ██║██╔════╝██║    ██║████╗ ████║██╔══██╗██╔════╝ ██║██╔════╝██╔══██╗██╔════╝██╔════╝██║ ██╔╝
            ██╔██╗ ██║█████╗  ██║ █╗ ██║██╔████╔██║███████║██║  ███╗██║██║     ██║  ██║█████╗  ███████╗█████╔╝ 
            ██║╚██╗██║██╔══╝  ██║███╗██║██║╚██╔╝██║██╔══██║██║   ██║██║██║     ██║  ██║██╔══╝  ╚════██║██╔═██╗ 
            ██║ ╚████║███████╗╚███╔███╔╝██║ ╚═╝ ██║██║  ██║╚██████╔╝██║╚██████╗██████╔╝███████╗███████║██║  ██╗
            ╚═╝  ╚═══╝╚══════╝ ╚══╝╚══╝ ╚═╝     ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚═╝ ╚═════╝╚═════╝ ╚══════╝╚══════╝╚═╝  ╚═╝
            """;

        /// <summary>
        /// Renderiza o banner <see cref="Title"/> no console com estilização de cores via Spectre.Console.
        /// <para>
        /// Caracteres de bloco (<c>█</c>) são exibidos na cor escura sorteada,
        /// enquanto bordas e conectores de caixa são exibidos na cor clara sorteada.
        /// Ambas as cores são sorteadas aleatoriamente se <see cref="GlobalConfigs.TitleRandomColor"/> estiver habilitado,
        /// garantindo que sempre sejam cores distintas entre si.
        /// </para>
        /// </summary>
        public void PrintTitleCenter()
        {
            var darkChars = new HashSet<char> { '█' };
            var corEscura = TrocaCor();
            ColorPalette corClara;
            do { corClara = TrocaCor(); }
            while (corClara.Color == corEscura.Color);

            var width = Console.WindowWidth - 1;

            foreach (var line in Title.Split('\n').Select(l => l.TrimEnd('\r')))
            {
                var padding = Math.Max(0, (width - line.Length) / 2);
                AnsiConsole.Write(new string(' ', padding));

                foreach (var c in line)
                {
                    if (darkChars.Contains(c))
                        AnsiConsole.Markup($"[{corEscura.Color}]{Markup.Escape(c.ToString())}[/]");
                    else if (c == ' ')
                        AnsiConsole.Write(" ");
                    else
                        AnsiConsole.Markup($"[{corClara.Color}]{Markup.Escape(c.ToString())}[/]");
                }
                AnsiConsole.WriteLine();
            }
        }

        /// <summary>
        /// Renderiza o banner <see cref="Title"/> no console com estilização de cores via Spectre.Console.
        /// Não centraliza o Título.
        /// <para>
        /// Caracteres de bloco (<c>█</c>) são exibidos na cor escura sorteada,
        /// enquanto bordas e conectores de caixa são exibidos na cor clara sorteada.
        /// Ambas as cores são sorteadas aleatoriamente se <see cref="GlobalConfigs.TitleRandomColor"/> estiver habilitado,
        /// garantindo que sempre sejam cores distintas entre si.
        /// </para>
        /// </summary>
        public void PrintTitle()
        {
            var darkChars = new HashSet<char> { '█' };
            var corEscura = TrocaCor();
            ColorPalette corClara;
            do { corClara = TrocaCor(); }
            while (corClara.Color == corEscura.Color);

            var width = Console.WindowWidth - 1;

            foreach (var line in Title.Split('\n').Select(l => l.TrimEnd('\r')))
            {
                foreach (var c in line)
                {
                    if (darkChars.Contains(c))
                        AnsiConsole.Markup($"[{corEscura.Color}]{Markup.Escape(c.ToString())}[/]");
                    else if (c == ' ')
                        AnsiConsole.Write(" ");
                    else
                        AnsiConsole.Markup($"[{corClara.Color}]{Markup.Escape(c.ToString())}[/]");
                }
                AnsiConsole.WriteLine();
            }
        }

        /// <summary>
        /// Sorteia e retorna uma <see cref="ColorPalette"/> aleatória da paleta de cores disponíveis,
        /// caso <see cref="GlobalConfigs.TitleRandomColor"/> esteja habilitado.
        /// Caso contrário, retorna a cor padrão (<c>fuchsia</c>).
        /// </summary>
        public ColorPalette TrocaCor()
        {
            if (GlobalConfigs.TitleRandomColor)
            {
                var random = new Random();
                return Palette.All[random.Next(Palette.All.Count)];
            }

            return Palette.Fuchsia;
        }

        private static readonly (int R, int G, int B)[] GradientStops =
        {
            (0xFF, 0xFF, 0xFF), // Gray100
            (0xFF, 0x00, 0xFF), // Fuchsia
            (0xD7, 0x00, 0x87), // DeepPink3_1
            (0x5F, 0x00, 0x5F), // DeepPink4
        };

        /// <summary>
        /// Interpola suavemente entre os stops da paleta (Gray100 -> Fuchsia -> DeepPink3_1 -> DeepPink4 -> Gray100...),
        /// dado um progresso contínuo <paramref name="t"/> (sem limite, cresce indefinidamente conforme a animação avança).
        /// Retorna o hex sem o "#" (ex: "FF00FF").
        /// </summary>
        public static string GradientColorHex(double t)
        {
            var stops = GradientStops;
            var segment = t % stops.Length;
            if (segment < 0) segment += stops.Length;

            int index = (int)segment;
            double frac = segment - index;

            var (r1, g1, b1) = stops[index];
            var (r2, g2, b2) = stops[(index + 1) % stops.Length];

            int r = (int)(r1 + (r2 - r1) * frac);
            int g = (int)(g1 + (g2 - g1) * frac);
            int b = (int)(b1 + (b2 - b1) * frac);

            return $"{r:X2}{g:X2}{b:X2}";
        }

        /// <summary>
        /// Renderiza um frame do banner centralizado, inteiro em uma cor sólida interpolada
        /// (ver <see cref="GradientColorHex"/>). Usado na animação "idle" do dashboard.
        /// </summary>
        public static void PrintTitleCenterGradientFrame(double t)
        {
            var darkChars = new HashSet<char> { '█' };

            var hexDark = GradientColorHex(t);
            var hexLight = GradientColorHex(t + 2.0);

            var width = Console.WindowWidth - 1;

            foreach (var line in Title.Split('\n').Select(l => l.TrimEnd('\r')))
            {
                var padding = Math.Max(0, (width - line.Length) / 2);

                AnsiConsole.Write(new string(' ', padding));

                foreach (var c in line)
                {
                    if (c == ' ')
                    {
                        AnsiConsole.Write(" ");
                    }
                    else if (darkChars.Contains(c))
                    {
                        AnsiConsole.Markup($"[#{hexDark}]{Markup.Escape(c.ToString())}[/]");
                    }
                    else
                    {
                        AnsiConsole.Markup($"[#{hexLight}]{Markup.Escape(c.ToString())}[/]");
                    }
                }

                AnsiConsole.WriteLine();
            }
        }
    }
}