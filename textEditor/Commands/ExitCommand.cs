namespace TextEditor.Commands
{
    public class ExitCommand : CommandBase
    {
        private readonly Action _onExit;

        public ExitCommand(Action onExit)
        {
            _onExit = onExit;
        }

        public override void Execute(object? parameter)
        {
            _onExit();
        }
    }
}
