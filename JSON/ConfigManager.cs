using System.Text.Json;

namespace NewMagicDesk.JSON
{
    /// <summary>
    /// Gerencia leitura e escrita de arquivos de configuração em JSON,
    /// salvos em %AppData%/NewMagicDesk.
    /// </summary>
    public static class ConfigManager
    {
        private static readonly string AppFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "NewMagicDesk"
        );

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        /// <summary>
        /// Garante que a pasta de configuração exista.
        /// </summary>
        private static void EnsureFolderExists()
        {
            if (!Directory.Exists(AppFolder))
                Directory.CreateDirectory(AppFolder);
        }

        /// <summary>
        /// Retorna o caminho completo de um arquivo de config dentro da pasta da aplicação.
        /// </summary>
        public static string GetFilePath(string fileName) => Path.Combine(AppFolder, fileName);

        /// <summary>
        /// Salva um objeto como JSON no arquivo especificado.
        /// </summary>
        public static void Save<T>(string fileName, T data)
        {
            EnsureFolderExists();
            var json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(GetFilePath(fileName), json);
        }

        /// <summary>
        /// Carrega um objeto a partir de um arquivo JSON. Retorna default(T) se o arquivo não existir.
        /// </summary>
        public static T? Load<T>(string fileName)
        {
            var path = GetFilePath(fileName);

            if (!File.Exists(path))
                return default;

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }

        /// <summary>
        /// Verifica se um arquivo de config existe.
        /// </summary>
        public static bool Exists(string fileName) => File.Exists(GetFilePath(fileName));
    }
}