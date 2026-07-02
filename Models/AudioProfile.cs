namespace NewMagicDesk.Models
{
    public class AudioProfile
    {
        public string Name { get; set; } = string.Empty;

        public string? OutputDeviceId { get; set; }
        public string? OutputDeviceName { get; set; }

        public string? InputDeviceId { get; set; }
        public string? InputDeviceName { get; set; }

        public double Volume { get; set; }
        public bool Muted { get; set; }

        public List<AppAudioOverride> AppOverrides { get; set; } = new();
    }
}