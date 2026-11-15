namespace TextEditor.Commands
{
    public class SaveAsCommand : CommandBase
    {
        private readonly Action _onSaveAs;

        public SaveAsCommand(Action onSaveAs)
        {
            _onSaveAs = onSaveAs;
        }

        public override void Execute(object? parameter)
        {
            _onSaveAs();
        }
    }
}