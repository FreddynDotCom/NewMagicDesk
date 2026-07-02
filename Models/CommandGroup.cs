namespace NewMagicDesk.Models
{
    /// <summary>
    /// Agrupa um comando de primeiro nível (e seus aliases) com a lista de
    /// subcomandos que ele aceita, usado pelo <see cref="Services.AutoCompleteInput"/>
    /// para generalizar o autocomplete do segundo token para qualquer comando
    /// (desk, volume, etc.), sem acoplar a lógica a um comando específico.
    /// </summary>
    public class CommandGroup
    {
        public string[] Aliases { get; }
        public List<CommandInfo> SubCommands { get; }

        public CommandGroup(string[] aliases, List<CommandInfo> subCommands)
        {
            Aliases = aliases;
            SubCommands = subCommands;
        }
    }
}
