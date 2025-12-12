using System.Windows;
using System.Windows.Input;

namespace SpectraScope.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Manejar la tecla ESC para detener la captura
            KeyDown += MainWindow_KeyDown;
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && DataContext is ViewModels.MainViewModel viewModel)
            {
                viewModel.StopCaptureCommand.Execute(null);
            }
        }
    }
}
