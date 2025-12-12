using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using SpectraScope.Services;

namespace SpectraScope.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly WindowInfoService _windowInfoService;
        private readonly DispatcherTimer _captureTimer;
        
        private bool _isCapturing;
        private string _windowHandle = string.Empty;
        private string _windowClass = string.Empty;
        private string _windowTitle = string.Empty;
        private uint _processId;
        private string _processPath = string.Empty;
        private ImageSource? _processIcon;
        private bool _hasData;

        public MainViewModel()
        {
            _windowInfoService = new WindowInfoService();
            _captureTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _captureTimer.Tick += CaptureTimer_Tick;

            StartCaptureCommand = new RelayCommand(StartCapture, () => !IsCapturing);
            StopCaptureCommand = new RelayCommand(StopCapture, () => IsCapturing);
            ToggleCaptureCommand = new RelayCommand(ToggleCapture);
            ClearCommand = new RelayCommand(Clear, () => HasData);
            SaveReportCommand = new RelayCommand(SaveReport, () => HasData);
            OpenExecutableCommand = new RelayCommand(OpenExecutable, () => !string.IsNullOrEmpty(ProcessPath) && File.Exists(ProcessPath));
        }

        #region Properties

        public bool IsCapturing
        {
            get => _isCapturing;
            set
            {
                if (SetProperty(ref _isCapturing, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string WindowHandle
        {
            get => _windowHandle;
            set => SetProperty(ref _windowHandle, value);
        }

        public string WindowClass
        {
            get => _windowClass;
            set => SetProperty(ref _windowClass, value);
        }

        public string WindowTitle
        {
            get => _windowTitle;
            set => SetProperty(ref _windowTitle, value);
        }

        public uint ProcessId
        {
            get => _processId;
            set => SetProperty(ref _processId, value);
        }

        public string ProcessPath
        {
            get => _processPath;
            set
            {
                if (SetProperty(ref _processPath, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public ImageSource? ProcessIcon
        {
            get => _processIcon;
            set => SetProperty(ref _processIcon, value);
        }

        public bool HasData
        {
            get => _hasData;
            set
            {
                if (SetProperty(ref _hasData, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        #endregion

        #region Commands

        public ICommand StartCaptureCommand { get; }
        public ICommand StopCaptureCommand { get; }
        public ICommand ToggleCaptureCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand SaveReportCommand { get; }
        public ICommand OpenExecutableCommand { get; }

        #endregion

        #region Methods

        private void StartCapture()
        {
            IsCapturing = true;
            _captureTimer.Start();
        }

        private void StopCapture()
        {
            IsCapturing = false;
            _captureTimer.Stop();
        }

        private void CaptureTimer_Tick(object? sender, EventArgs e)
        {
            var windowInfo = _windowInfoService.GetWindowInfoAtCursor();
            if (windowInfo != null)
            {
                WindowHandle = $"0x{windowInfo.Handle.ToString("X")}";
                WindowClass = windowInfo.ClassName;
                WindowTitle = string.IsNullOrEmpty(windowInfo.Title) ? "(Sin título)" : windowInfo.Title;
                ProcessId = windowInfo.ProcessId;
                ProcessPath = windowInfo.ProcessPath;
                HasData = true;
                ProcessIcon = windowInfo.ProcessIcon;
            }
        }

        private void Clear()
        {
            WindowHandle = string.Empty;
            WindowClass = string.Empty;
            WindowTitle = string.Empty;
            ProcessId = 0;
            ProcessPath = string.Empty;
            HasData = false;
        }

        private void SaveReport()
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileName = $"SpectraScope_Report_{timestamp}.txt";
                var filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    fileName);

                var report = $@"SpectraScope - Reporte de Ventana
=====================================
Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss}

INFORMACIÓN DE VENTANA
-----------------------
Handle (HWND):     {WindowHandle}
Clase de ventana:  {WindowClass}
Título:            {WindowTitle}

INFORMACIÓN DE PROCESO
-----------------------
Process ID (PID):  {ProcessId}
Ruta ejecutable:   {ProcessPath}

=====================================
Generado por SpectraScope
";

                System.IO.File.WriteAllText(filePath, report);
                System.Windows.MessageBox.Show(
                    $"Reporte guardado exitosamente en:\n{filePath}",
                    "SpectraScope",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Error al guardar el reporte:\n{ex.Message}",
                    "SpectraScope - Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }

        private void OpenExecutable()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ProcessPath))
                {
                    System.Windows.MessageBox.Show("No hay una ruta de ejecutable disponible.", "SpectraScope", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                if (File.Exists(ProcessPath))
                {
                    var args = $"/select,\"{ProcessPath}\"";
                    Process.Start(new ProcessStartInfo("explorer.exe", args) { UseShellExecute = true });
                }
                else
                {
                    var dir = Path.GetDirectoryName(ProcessPath) ?? ProcessPath;
                    if (Directory.Exists(dir))
                    {
                        Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
                    }
                    else
                    {
                        System.Windows.MessageBox.Show($"La ruta no existe:\n{ProcessPath}", "SpectraScope", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al abrir la ruta:\n{ex.Message}", "SpectraScope - Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ToggleCapture()
        {
            if (IsCapturing)
                StopCapture();
            else
                StartCapture();
        }

        #endregion
    }
}
