using NewMagicDesk.Models;

namespace NewMagicDesk
{
    public static class GlobalConfigs
    {
        public static string Profile = "CUSTOM";
        public static string? PreviousProfile = null;

        public static readonly bool TitleRandomColor = true;

        public static readonly string SubTitleFirst = "Gerencie seus dispositivos de áudio via CLI.";
        public static readonly string SubTitleSecond = "Digite [fuchsia]help[/] para ajuda.";

        // Comandos de "primeiro nível" (autocomplete do primeiro token)
        public static readonly List<CommandInfo> ListCommands = new()
        {
            new CommandInfo("help", "Exibe a lista de comandos disponíveis."),
            new CommandInfo("exit", "Encerra a aplicação."),

            new CommandInfo("desk", "Gerencia perfis de áudio (store, switch, default, delete, list, info)."),
            new CommandInfo("magic", "Alias para desk."),

            new CommandInfo("volume", "Altera o volume da saída de áudio atual."),
            new CommandInfo("vol", "Alias para volume."),
            new CommandInfo("mute", "Muta automaticamente."),

            new CommandInfo("dashboard", "Mostra o status atual dos dispositivos de áudio."),
            new CommandInfo("dash", "Alias para dashboard."),
            new CommandInfo("afk", "Alias para dashboard."),
        };

        // Subcomandos do "desk" (autocomplete do segundo token, só quando o primeiro é desk/magic/d)
        public static readonly List<CommandInfo> DeskSubCommands = new()
        {
            new CommandInfo("store", "Salva a configuração de som atual com um nome."),
            new CommandInfo("st", "Alias para store."),
            new CommandInfo("switch", "Troca de perfil. Sem nome, mostra lista para selecionar."),
            new CommandInfo("sw", "Alias para switch."),
            new CommandInfo("default", "Troca para o perfil 'default'."),
            new CommandInfo("delete", "Remove um perfil salvo."),
            new CommandInfo("list", "Lista os nomes de todos os perfis salvos."),
            new CommandInfo("info", "Mostra detalhes de um perfil (sem IDs). Sem nome, mostra lista para selecionar."),
            new CommandInfo("infoall", "Mostra detalhes de um perfil, incluindo IDs. Sem nome, mostra lista para selecionar."),
            new CommandInfo("toggle", "Alterna entre os dois últimos perfis usados."),
            new CommandInfo("tg", "Alias para toggle."),
        };

        // Subcomandos do "volume" (autocomplete do segundo token, só quando o primeiro é volume/vol)
        public static readonly List<CommandInfo> VolumeSubCommands = new()
        {
            new CommandInfo("mute", "Muta a saída de áudio."),
        };

        /// <summary>
        /// Agrupa cada comando com seus aliases e subcomandos, usado pelo
        /// <see cref="Services.AutoCompleteInput"/> para generalizar o autocomplete
        /// do segundo token, independente de qual comando de primeiro nível foi digitado.
        /// </summary>
        public static readonly List<CommandGroup> CommandGroups = new()
        {
            new CommandGroup(new[] { "desk", "magic" }, DeskSubCommands),
            new CommandGroup(new[] { "volume", "vol" }, VolumeSubCommands),
        };
    }
}
