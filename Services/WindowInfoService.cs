using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SpectraScope.Services
{
    public class WindowInfoService
    {
        #region Win32 API Declarations

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool QueryFullProcessImageName(
            IntPtr hProcess,
            uint dwFlags,
            StringBuilder lpExeName,
            ref uint lpdwSize);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, out SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        private const uint SHGFI_ICON = 0x000000100;
        private const uint SHGFI_SMALLICON = 0x000000001;
        private const uint SHGFI_LARGEICON = 0x000000000;
        private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        private const uint WM_GETICON = 0x007F;
        private const uint ICON_SMALL = 0;
        private const uint ICON_BIG = 1;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        #endregion

        public class WindowInfo
        {
            public IntPtr Handle { get; set; }
            public string ClassName { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public uint ProcessId { get; set; }
            public string ProcessPath { get; set; } = string.Empty;
            public ImageSource? ProcessIcon { get; set; }
        }

        public WindowInfo? GetWindowInfoAtCursor()
        {
            try
            {
                // Obtener posición del cursor
                if (!GetCursorPos(out POINT cursorPos))
                    return null;

                // Obtener handle de la ventana bajo el cursor
                IntPtr hWnd = WindowFromPoint(cursorPos);
                if (hWnd == IntPtr.Zero)
                    return null;

                // Obtener información de la ventana
                var windowInfo = new WindowInfo
                {
                    Handle = hWnd
                };

                // Obtener clase de ventana
                var classNameBuilder = new StringBuilder(256);
                GetClassName(hWnd, classNameBuilder, classNameBuilder.Capacity);
                windowInfo.ClassName = classNameBuilder.ToString();

                // Obtener título de ventana
                var titleBuilder = new StringBuilder(256);
                GetWindowText(hWnd, titleBuilder, titleBuilder.Capacity);
                windowInfo.Title = titleBuilder.ToString();

                // Obtener ID del proceso
                GetWindowThreadProcessId(hWnd, out uint processId);
                windowInfo.ProcessId = processId;

                // Obtener ruta del proceso
                windowInfo.ProcessPath = GetProcessPath(processId);

                // Extraer icono del ejecutable si está disponible
                if (!string.IsNullOrEmpty(windowInfo.ProcessPath) && windowInfo.ProcessPath != "N/A")
                {
                    windowInfo.ProcessIcon = GetIconFromPath(windowInfo.ProcessPath);
                }

                return windowInfo;
            }
            catch
            {
                return null;
            }
        }

        private string GetProcessPath(uint processId)
        {
            IntPtr hProcess = IntPtr.Zero;
            try
            {
                hProcess = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, processId);
                if (hProcess == IntPtr.Zero)
                    return "N/A";

                var pathBuilder = new StringBuilder(1024);
                uint size = (uint)pathBuilder.Capacity;

                if (QueryFullProcessImageName(hProcess, 0, pathBuilder, ref size))
                {
                    return pathBuilder.ToString();
                }

                return "N/A";
            }
            catch
            {
                return "N/A";
            }
            finally
            {
                if (hProcess != IntPtr.Zero)
                    CloseHandle(hProcess);
            }
        }

        private ImageSource? GetIconFromPath(string path)
        {
            try
            {
                var shfi = new SHFILEINFO();
                IntPtr res = SHGetFileInfo(path, 0, out shfi, (uint)Marshal.SizeOf(shfi), SHGFI_ICON | SHGFI_SMALLICON);
                if (res == IntPtr.Zero || shfi.hIcon == IntPtr.Zero)
                    return null;

                var img = Imaging.CreateBitmapSourceFromHIcon(shfi.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(32, 32));
                DestroyIcon(shfi.hIcon);
                img.Freeze();
                return img;
            }
            catch
            {
                return null;
            }
        }

        public string GetWindowInfoAtCursorFormatted()
        {
            var info = GetWindowInfoAtCursor();
            if (info == null)
                return "No se pudo obtener información de la ventana";

            var sb = new StringBuilder();
            sb.AppendLine($"Handle: 0x{info.Handle.ToString("X")}");
            sb.AppendLine($"Clase: {info.ClassName}");
            sb.AppendLine($"Título: {info.Title}");
            sb.AppendLine($"PID: {info.ProcessId}");
            sb.AppendLine($"Ruta: {info.ProcessPath}");
            return sb.ToString();
        }
    }
}
