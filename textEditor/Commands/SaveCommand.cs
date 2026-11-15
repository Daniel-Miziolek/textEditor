namespace TextEditor.Commands
{
    public class SaveCommand : CommandBase
    {
        private readonly Action _onSave;

        public SaveCommand(Action onSave)
        {
            _onSave = onSave;
        }

        public override void Execute(object? parameter)
        {
            _onSave();
        }
    }
}