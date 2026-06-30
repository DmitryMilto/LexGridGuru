namespace Editor.NPMPublisher.Commands
{
    public abstract class CommandBase : ICommandPayload
    { 
        public abstract string BuildCommand();
    }
}