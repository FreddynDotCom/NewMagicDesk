namespace NewMagicDesk.Models
{
    public class ColorPalette
    {
        public string Color { get; set; } = string.Empty;
        public string ColorHex { get; set; } = string.Empty;
    }

    public static class Palette
    {
        public static readonly ColorPalette Gray100 = new() { Color = "gray100", ColorHex = "#FFFFFF" };
        public static readonly ColorPalette Fuchsia = new() { Color = "fuchsia", ColorHex = "#FF00FF" };
        public static readonly ColorPalette DeepPink3_1 = new() { Color = "deeppink3_1", ColorHex = "#D70087" };
        public static readonly ColorPalette DeepPink4 = new() { Color = "deeppink4", ColorHex = "#5F005F" };

        public static readonly List<ColorPalette> All =
        [
            Gray100,
            Fuchsia,
            DeepPink3_1,
            DeepPink4
        ];
    }
}