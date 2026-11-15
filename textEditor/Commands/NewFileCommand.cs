namespace TextEditor.Commands
{
    public class NewFileCommand : CommandBase
    {
        private readonly Action _onNewFile;

        public NewFileCommand(Action onNewFile)
        {
            _onNewFile = onNewFile;
        }

        public override void Execute(object? parameter)
        {
            _onNewFile();
        }
    }
}
