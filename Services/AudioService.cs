using AudioSwitcher.AudioApi;
using AudioSwitcher.AudioApi.CoreAudio;
using NewMagicDesk.Models;

namespace NewMagicDesk.Services
{
    public class AudioService
    {
        private static readonly Lazy<CoreAudioController> _controller = new(() => new CoreAudioController());
        private static CoreAudioController Controller => _controller.Value;

        public AudioProfile CaptureCurrent(string name)
        {
            var output = Controller.DefaultPlaybackDevice;
            var input = Controller.DefaultCaptureDevice;

            return new AudioProfile
            {
                Name = name,
                OutputDeviceId = output?.Id.ToString(),
                OutputDeviceName = output?.FullName,
                InputDeviceId = input?.Id.ToString(),
                InputDeviceName = input?.FullName,
                Volume = output?.Volume ?? 0,
                Muted = output?.IsMuted ?? false,
                AppOverrides = CaptureAppOverrides(output?.Id)
            };
        }

        /// <summary>
        /// Varre todos os dispositivos de saída ativos (exceto o padrão) e lista
        /// quais processos têm sessões de áudio ativas neles — ou seja, apps
        /// configurados manualmente (Configurações > Som > Volume do app) para
        /// tocar em um dispositivo diferente do padrão do sistema.
        /// </summary>
        private List<AppAudioOverride> CaptureAppOverrides(Guid? defaultOutputId)
        {
            var overrides = new List<AppAudioOverride>();
            var playbackDevices = Controller.GetPlaybackDevices(DeviceState.Active);

            foreach (var device in playbackDevices)
            {
                if (defaultOutputId.HasValue && device.Id == defaultOutputId.Value)
                    continue;

                if (device.SessionController is null)
                    continue;

                foreach (var session in device.SessionController)
                {
                    if (session.ProcessId <= 4) continue;

                    var processName = GetProcessName(session.ProcessId);
                    if (string.IsNullOrWhiteSpace(processName)) continue;

                    if (overrides.Any(o => o.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    overrides.Add(new AppAudioOverride
                    {
                        ProcessName = processName,
                        DeviceId = device.Id.ToString(),
                        DeviceName = device.FullName
                    });
                }
            }

            return overrides;
        }

        private static string? GetProcessName(int processId)
        {
            try
            {
                using var process = System.Diagnostics.Process.GetProcessById(processId);
                return process.ProcessName;
            }
            catch
            {
                return null;
            }
        }

        public async Task<AudioApplyResult> ApplyAsync(AudioProfile profile)
        {
            bool success = true;
            var warnings = new List<string>();

            if (!string.IsNullOrWhiteSpace(profile.OutputDeviceId) &&
                Guid.TryParse(profile.OutputDeviceId, out var outputGuid))
            {
                var device = Controller.GetDevice(outputGuid);
                if (device is not null)
                {
                    await device.SetAsDefaultAsync();
                    device.Volume = profile.Volume;
                    device.Mute(profile.Muted);
                }
                else success = false;
            }

            if (!string.IsNullOrWhiteSpace(profile.InputDeviceId) &&
                Guid.TryParse(profile.InputDeviceId, out var inputGuid))
            {
                var device = Controller.GetDevice(inputGuid);
                if (device is not null)
                    await device.SetAsDefaultAsync();
                else success = false;
            }

            foreach (var appOverride in profile.AppOverrides)
                warnings.Add(BuildAppOverrideWarning(appOverride));

            return new AudioApplyResult(success, warnings);
        }

        /// <summary>
        /// Não existe API pública estável do Windows para forçar a troca do
        /// dispositivo de saída de um app específico em execução — isso só é
        /// feito manualmente em Configurações > Som > Volume do app. Por isso,
        /// aqui só verificamos se o app está aberto e avisamos o usuário.
        /// </summary>
        private static string BuildAppOverrideWarning(AppAudioOverride appOverride)
        {
            var isRunning = System.Diagnostics.Process
                .GetProcessesByName(appOverride.ProcessName)
                .Length > 0;

            return isRunning
                ? $"'{appOverride.ProcessName}' está aberto, mas a saída ('{appOverride.DeviceName}') precisa ser ajustada manualmente em Configurações > Som > Volume do app."
                : $"'{appOverride.ProcessName}' não está aberto — não foi possível conferir a saída salva ('{appOverride.DeviceName}').";
        }
    }
}