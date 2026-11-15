using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using TextEditor.Commands;

namespace TextEditor.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private TextDocument _document = new TextDocument();
        private string? _filePath;

        public TextDocument Document
        {
            get => _document;
            private set
            {
                if (ReferenceEquals(_document, value))
                    return;

                _document = value;
                OnPropertyChanged(nameof(Document));
            }
        }

        public ICommand NewFile { get; }
        public ICommand Save { get; }
        public ICommand SaveAs { get; }
        public ICommand? Exit { get; }

        public MainViewModel()
        {
            NewFile = new NewFileCommand(CreateDocument);
            Save = new SaveCommand(SaveDocument);
            SaveAs = new SaveAsCommand(SaveDocumentAs);
        }

        private void CreateDocument()
        {
            Document = new TextDocument();
            _filePath = null;
        }

        private void SaveDocument()
        {
            if (_filePath is null)
            {
                SaveDocumentAs();
                return;
            }

            WriteToFile(_filePath);
        }

        private void SaveDocumentAs()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                DefaultExt = ".txt",
                FileName = _filePath is null ? string.Empty : Path.GetFileName(_filePath)
            };

            if (dialog.ShowDialog() != true)
                return;

            _filePath = dialog.FileName;
            WriteToFile(_filePath);
        }

        private void WriteToFile(string path)
        {
            try
            {
                File.WriteAllText(path, Document.ToString());
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Failed to save file:\n{ex.Message}", "Save error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show($"No permission to write:\n{ex.Message}", "Save error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}