using AudioSwitcher.AudioApi.CoreAudio;
using NewMagicDesk.Models;

namespace NewMagicDesk.Commands
{
    public class VolumeCommand
    {
        private static readonly Lazy<CoreAudioController> _controller = new(() => new CoreAudioController());
        private static CoreAudioController Controller => _controller.Value;

        public async Task<ResultLog> Execute(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return ResultLog.Fail("Uso: volume <0-100> | mute");

            var parts = query.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts[0].Equals("mute", StringComparison.OrdinalIgnoreCase))
                return await SetVolume(0);

            if (parts.Length < 2 || !int.TryParse(parts[1], out var value))
                return ResultLog.Fail("Uso: volume <0-100> | +N | -N");

            var isRelative = parts[1].StartsWith('+') || parts[1].StartsWith('-');

            return isRelative
                ? await AdjustVolume(value)
                : await SetVolume(value);
        }

        private async Task<ResultLog> AdjustVolume(int delta)
        {
            try
            {
                var output = Controller.DefaultPlaybackDevice;
                var device = Controller.GetDevice(output.Id);

                if (device is null)
                    return ResultLog.Fail("Não foi possível localizar o dispositivo de saída padrão.");

                var current = (int)Math.Round(device.Volume);
                var target = Math.Clamp(current + delta, 0, 100);

                return await SetVolume(target);
            }
            catch (Exception ex)
            {
                return ResultLog.Fail($"Erro ao ajustar volume: {ex.Message}");
            }
        }

        private async Task<ResultLog> SetVolume(int volume)
        {
            if (volume < 0 || volume > 100)
                return ResultLog.Fail("O volume deve estar entre 0 e 100.");

            return await Task.Run(() =>
            {
                try
                {
                    var output = Controller.DefaultPlaybackDevice;
                    var device = Controller.GetDevice(output.Id);

                    if (device is null)
                        return ResultLog.Fail("Não foi possível localizar o dispositivo de saída padrão.");

                    device.Volume = volume;
                    return ResultLog.HideOk($"Volume ajustado para {volume}%.");
                }
                catch (Exception ex)
                {
                    return ResultLog.Fail($"Erro ao ajustar volume: {ex.Message}");
                }
            });
        }
    }
}
