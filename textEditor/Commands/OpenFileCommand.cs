namespace TextEditor.Commands
{
    public class OpenFileCommand : CommandBase
    {
        private readonly Action _onOpen;

        public OpenFileCommand(Action onOpen)
        {
            _onOpen = onOpen;
        }

        public override void Execute(object? parameter)
        {
            _onOpen();
        }
    }
}
