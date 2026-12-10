using System.ComponentModel;
using System.Windows;
using TextEditor.ViewModels;

namespace TextEditor.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnClosing(object? sender, CancelEventArgs e)
        {
            if (DataContext is MainViewModel viewModel && !viewModel.ConfirmDiscardChanges())
                e.Cancel = true;
        }
    }
}
