public class CommandModel
{
    public string CommandName { get; set; }
    public string CommandDescription { get; set; }

    public CommandModel(string commandName, string commandDescription)
    {
        CommandName = commandName;
        CommandDescription = commandDescription;
    }
}