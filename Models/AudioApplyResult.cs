namespace NewMagicDesk.Models
{
    /// <summary>
    /// Representa um aplicativo identificado com uma sessão de áudio ativa em um
    /// dispositivo de saída diferente do padrão do sistema (configurado manualmente
    /// pelo usuário em Configurações &gt; Som &gt; Volume do app).
    /// </summary>
    public class AppAudioOverride
    {
        public string ProcessName { get; set; } = string.Empty;
        public string? DeviceId { get; set; }
        public string? DeviceName { get; set; }
    }

    /// <summary>
    /// Resultado da aplicação de um <see cref="AudioProfile"/> nos dispositivos do sistema.
    /// </summary>
    public class AudioApplyResult
    {
        public bool Success { get; }
        public List<string> Warnings { get; }

        public AudioApplyResult(bool success, List<string> warnings)
        {
            Success = success;
            Warnings = warnings;
        }
    }
}
