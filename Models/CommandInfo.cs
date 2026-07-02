namespace NewMagicDesk.Models
{
    /// <summary>
    /// Representa um comando disponível na CLI, com seu nome e descrição
    /// exibida no autocomplete.
    /// </summary>
    public class CommandInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public CommandInfo(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}