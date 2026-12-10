using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using TextEditor.Commands;

namespace TextEditor.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string FileFilter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
        private const string AppName = "Text Editor";

        public event PropertyChangedEventHandler? PropertyChanged;

        private TextDocument _document = new TextDocument();
        private string? _filePath;
        private bool _isModified;
        private bool _useCrlf = true;
        private Encoding _encoding = new UTF8Encoding(false);

        public TextDocument Document
        {
            get => _document;
            private set
            {
                if (ReferenceEquals(_document, value))
                    return;

                _document.Changed -= OnDocumentChanged;
                _document = value;
                _document.Changed += OnDocumentChanged;

                OnPropertyChanged(nameof(Document));
            }
        }

        public string? FilePath
        {
            get => _filePath;
            private set
            {
                _filePath = value;
                OnPropertyChanged(nameof(FilePath));
                OnPropertyChanged(nameof(Title));
            }
        }

        public bool IsModified
        {
            get => _isModified;
            private set
            {
                if (_isModified == value)
                    return;

                _isModified = value;
                OnPropertyChanged(nameof(IsModified));
                OnPropertyChanged(nameof(Title));
            }
        }

        public string Title
        {
            get
            {
                string name = _filePath is null ? "Untitled" : Path.GetFileName(_filePath);
                return $"{(_isModified ? "*" : string.Empty)}{name} - {AppName}";
            }
        }

        public ICommand NewFile { get; }
        public ICommand Open { get; }
        public ICommand Save { get; }
        public ICommand SaveAs { get; }
        public ICommand Exit { get; }

        public MainViewModel()
        {
            _document.Changed += OnDocumentChanged;

            NewFile = new NewFileCommand(CreateDocument);
            Open = new OpenFileCommand(OpenDocument);
            Save = new SaveCommand(() => SaveDocument());
            SaveAs = new SaveAsCommand(() => SaveDocumentAs());
            Exit = new ExitCommand(() => Application.Current.MainWindow?.Close());
        }

        private void OnDocumentChanged(object? sender, EventArgs e)
        {
            IsModified = true;
        }

        public bool ConfirmDiscardChanges()
        {
            if (!IsModified)
                return true;

            string name = _filePath is null ? "Untitled" : Path.GetFileName(_filePath);

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to save changes to {name}?",
                AppName,
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Warning);

            return result switch
            {
                MessageBoxResult.Yes => SaveDocument(),
                MessageBoxResult.No => true,
                _ => false
            };
        }

        private void CreateDocument()
        {
            if (!ConfirmDiscardChanges())
                return;

            Document = new TextDocument();
            _useCrlf = true;
            _encoding = new UTF8Encoding(false);
            FilePath = null;
            IsModified = false;
        }

        private void OpenDocument()
        {
            if (!ConfirmDiscardChanges())
                return;

            var dialog = new OpenFileDialog
            {
                Filter = FileFilter,
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
                return;

            string content;
            Encoding encoding;

            try
            {
                using var reader = new StreamReader(dialog.FileName, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: true);
                content = reader.ReadToEnd();
                encoding = reader.CurrentEncoding;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Failed to open file:\n{ex.Message}", "Open error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _useCrlf = content.Contains("\r\n") || !content.Contains('\n');
            _encoding = encoding;

            var document = new TextDocument(content.Replace("\r\n", "\n").Replace('\r', '\n'));
            document.SetCursorPosition(0);

            Document = document;
            FilePath = dialog.FileName;
            IsModified = false;
        }

        private bool SaveDocument()
        {
            if (_filePath is null)
                return SaveDocumentAs();

            return WriteToFile(_filePath);
        }

        private bool SaveDocumentAs()
        {
            var dialog = new SaveFileDialog
            {
                Filter = FileFilter,
                DefaultExt = ".txt",
                FileName = _filePath is null ? "Untitled.txt" : Path.GetFileName(_filePath),
                InitialDirectory = _filePath is null ? string.Empty : Path.GetDirectoryName(_filePath) ?? string.Empty
            };

            if (dialog.ShowDialog() != true)
                return false;

            if (!WriteToFile(dialog.FileName))
                return false;

            FilePath = dialog.FileName;
            return true;
        }

        private bool WriteToFile(string path)
        {
            string text = Document.ToString();

            if (_useCrlf)
                text = text.Replace("\n", "\r\n");

            try
            {
                File.WriteAllText(path, text, _encoding);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Failed to save file:\n{ex.Message}", "Save error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            IsModified = false;
            return true;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
