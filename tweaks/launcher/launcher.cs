using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace WindowsTweaks.Launcher
{
    internal static class Native
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int WM_QUIT = 0x0012;

        public const int VK_BACK = 0x08;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const int VK_LSHIFT = 0xA0;
        public const int VK_RSHIFT = 0xA1;
        public const int VK_LCONTROL = 0xA2;
        public const int VK_RCONTROL = 0xA3;
        public const int VK_LMENU = 0xA4;
        public const int VK_RMENU = 0xA5;
        public const ushort VK_MASK = 0xE8;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint LLKHF_ALTDOWN = 0x20;

        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOOLWINDOW = 0x00000080L;
        public const long WS_EX_APPWINDOW = 0x00040000L;
        public const long WS_EX_NOACTIVATE = 0x08000000L;
        public const uint GW_OWNER = 4;
        public const int DWMWA_CLOAKED = 14;
        public const int SW_RESTORE = 9;
        public const int SC_MONITORPOWER = 0xF170;
        public const uint ASFW_ANY = 0xFFFFFFFF;
        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;
        public const uint MONITOR_DEFAULTTONEAREST = 2;

        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
        public static readonly IntPtr MY_EXTRA_INFO = new IntPtr(0x57544C4E); // "WTLN"

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public POINT pt;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public long p0;
            [FieldOffset(8)] public long p1;
            [FieldOffset(16)] public long p2;
            [FieldOffset(24)] public long p3;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ACCENTPOLICY
        {
            public int AccentState;
            public uint AccentFlags;
            public uint GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWCOMPOSITIONATTRIBDATA
        {
            public int Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int L, R, T, B;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public uint cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct OSVERSIONINFOEXW
        {
            public uint dwOSVersionInfoSize;
            public uint dwMajorVersion;
            public uint dwMinorVersion;
            public uint dwBuildNumber;
            public uint dwPlatformId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szCSDVersion;
            public ushort wServicePackMajor;
            public ushort wServicePackMinor;
            public ushort wSuiteMask;
            public byte wProductType;
            public byte wReserved;
        }

        [DllImport("ntdll.dll")]
        public static extern int RtlGetVersion(ref OSVERSIONINFOEXW info);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr min, IntPtr max);

        [DllImport("kernel32.dll")]
        public static extern bool AttachConsole(uint dwProcessId);

        [DllImport("kernel32.dll")]
        public static extern bool GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);

        [DllImport("kernel32.dll")]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref uint lpdwSize);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max);

        [DllImport("user32.dll")]
        public static extern bool PeekMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max, uint remove);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern bool PostThreadMessage(uint idThread, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool AllowSetForegroundWindow(uint dwProcessId);

        [DllImport("user32.dll")]
        public static extern bool BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        public static long GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex).ToInt64() : GetWindowLong32(hWnd, nIndex);
        }

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

        public static long SetWindowLongPtr(IntPtr hWnd, int nIndex, long newValue)
        {
            return IntPtr.Size == 8 ? SetWindowLongPtr64(hWnd, nIndex, new IntPtr(newValue)).ToInt64() : SetWindowLong32(hWnd, nIndex, (int)newValue);
        }

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool LockWorkStation();

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct SHFILEINFOW
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfoW")]
        public static extern IntPtr SHGetFileInfo(IntPtr pszPath, uint dwFileAttributes, ref SHFILEINFOW psfi, uint cbFileInfo, uint uFlags);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHGetNameFromIDList(IntPtr pidl, int sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx; public int cy; }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAP { public int bmType, bmWidth, bmHeight, bmWidthBytes; public ushort bmPlanes, bmBitsPixel; public IntPtr bmBits; }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth, biHeight;
            public ushort biPlanes, biBitCount;
            public uint biCompression, biSizeImage;
            public int biXPelsPerMeter, biYPelsPerMeter;
            public uint biClrUsed, biClrImportant;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHCreateItemFromIDList(IntPtr pidl, ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

        [DllImport("gdi32.dll")]
        public static extern int GetObject(IntPtr hgdiobj, int cbBuffer, out BITMAP lpvObject);

        [DllImport("gdi32.dll")]
        public static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint uStartScan, uint cScanLines, byte[] lpvBits, ref BITMAPINFOHEADER lpbmi, uint uUsage);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("user32.dll")]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);

        [DllImport("user32.dll")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("powrprof.dll", SetLastError = true)]
        public static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

        [DllImport("user32.dll")]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetColorizationColor(out uint pcrColorization, [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);

        [DllImport("dwmapi.dll")]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS pMarInset);

        [DllImport("user32.dll")]
        public static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WINDOWCOMPOSITIONATTRIBDATA data);

        public static void SetAccentPolicy(IntPtr hwnd, int accentState, uint accentFlags, uint gradientColor)
        {
            if (hwnd == IntPtr.Zero) return;
            ACCENTPOLICY policy = new ACCENTPOLICY
            {
                AccentState = accentState,
                AccentFlags = accentFlags,
                GradientColor = gradientColor,
                AnimationId = 0
            };
            int size = Marshal.SizeOf(typeof(ACCENTPOLICY));
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(policy, ptr, false);
                WINDOWCOMPOSITIONATTRIBDATA data = new WINDOWCOMPOSITIONATTRIBDATA
                {
                    Attribute = 19 /* WCA_ACCENT_POLICY */,
                    SizeOfData = size,
                    Data = ptr
                };
                SetWindowCompositionAttribute(hwnd, ref data);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }

        public static void StripCaptionButtons(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            long style = GetWindowLongPtr(hwnd, -16);
            // Strip WS_CAPTION | WS_SYSMENU | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX so Windows 11 draws no title bar close button
            SetWindowLongPtr(hwnd, -16, style & ~0x00CF0000L);
            SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 0x0027 /* SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER */);
            MARGINS m = new MARGINS { L = -1, R = -1, T = -1, B = -1 };
            DwmExtendFrameIntoClientArea(hwnd, ref m);
        }

        public static uint GetWindowsBuildNumber()
        {
            OSVERSIONINFOEXW osvi = new OSVERSIONINFOEXW();
            osvi.dwOSVersionInfoSize = (uint)Marshal.SizeOf(typeof(OSVERSIONINFOEXW));
            if (RtlGetVersion(ref osvi) == 0) return osvi.dwBuildNumber;
            return (uint)Environment.OSVersion.Version.Build;
        }

        public static void TrimWorkingSet()
        {
            try { SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1)); }
            catch { }
        }

        public static string GetProcessExePath(uint pid)
        {
            IntPtr h = OpenProcess(0x1000 /*PROCESS_QUERY_LIMITED_INFORMATION*/, false, pid);
            if (h == IntPtr.Zero) return "";
            try
            {
                StringBuilder sb = new StringBuilder(512);
                uint sz = (uint)sb.Capacity;
                if (QueryFullProcessImageName(h, 0, sb, ref sz))
                {
                    return sb.ToString();
                }
            }
            catch { }
            finally { CloseHandle(h); }
            return "";
        }
    }

    // Minimal COM Interop for Virtual Desktop switching when activating windows across desktops
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
    internal interface IServiceProvider10
    {
        [PreserveSig]
        int QueryService(ref Guid guidService, ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObject);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("92CA9DCD-5622-4BBA-A805-5E9F541BD8C9")]
    internal interface IObjectArray
    {
        void GetCount(out uint count);
        [PreserveSig]
        int GetAt(uint index, ref Guid iid, [MarshalAs(UnmanagedType.IUnknown)] out object obj);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B")]
    internal interface IVirtualDesktopManager
    {
        [PreserveSig]
        int IsWindowOnCurrentVirtualDesktop(IntPtr topLevelWindow, [MarshalAs(UnmanagedType.Bool)] out bool onCurrentDesktop);
        [PreserveSig]
        int GetWindowDesktopId(IntPtr topLevelWindow, out Guid desktopId);
        [PreserveSig]
        int MoveWindowToDesktop(IntPtr topLevelWindow, ref Guid desktopId);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("3F07F4BE-B107-441A-AF0F-39D82529072C")]
    internal interface IVirtualDesktop24H2
    {
        bool IsViewVisible(IntPtr view);
        Guid GetId();
        IntPtr GetName();
        IntPtr GetWallpaperPath();
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("53F5CA0B-158F-4124-900C-057158060B27")]
    internal interface IVirtualDesktopManagerInternal24H2
    {
        int GetCount();
        void MoveViewToDesktop(IntPtr view, IVirtualDesktop24H2 desktop);
        bool CanViewMoveDesktops(IntPtr view);
        IVirtualDesktop24H2 GetCurrentDesktop();
        void GetDesktops(out IObjectArray desktops);
        [PreserveSig]
        int GetAdjacentDesktop(IVirtualDesktop24H2 from, int direction, out IVirtualDesktop24H2 desktop);
        void SwitchDesktop(IVirtualDesktop24H2 desktop);
        void SwitchDesktopAndMoveForegroundView(IVirtualDesktop24H2 desktop);
        IVirtualDesktop24H2 CreateDesktop();
        void MoveDesktop(IVirtualDesktop24H2 desktop, int nIndex);
        void RemoveDesktop(IVirtualDesktop24H2 desktop, IVirtualDesktop24H2 fallback);
        IVirtualDesktop24H2 FindDesktop(ref Guid desktopId);
        void GetDesktopSwitchIncludeExcludeViews(IVirtualDesktop24H2 desktop, out IObjectArray u1, out IObjectArray u2);
        void SetDesktopName(IVirtualDesktop24H2 desktop, IntPtr name);
        void SetDesktopWallpaper(IVirtualDesktop24H2 desktop, IntPtr path);
        void UpdateWallpaperPathForAllDesktops(IntPtr path);
        void CopyDesktopState(IntPtr v0, IntPtr v1);
        void CreateRemoteDesktop(IntPtr path, out IVirtualDesktop24H2 desktop);
        void SwitchRemoteDesktop(IVirtualDesktop24H2 desktop, int switchType);
        void SwitchDesktopWithAnimation(IVirtualDesktop24H2 desktop);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("53F5CA0B-158F-4124-900C-057158060B27")]
    internal interface IVirtualDesktopManagerInternal23H2
    {
        int GetCount();
        void MoveViewToDesktop(IntPtr view, IVirtualDesktop24H2 desktop);
        bool CanViewMoveDesktops(IntPtr view);
        IVirtualDesktop24H2 GetCurrentDesktop();
        void GetDesktops(out IObjectArray desktops);
        [PreserveSig]
        int GetAdjacentDesktop(IVirtualDesktop24H2 from, int direction, out IVirtualDesktop24H2 desktop);
        void SwitchDesktop(IVirtualDesktop24H2 desktop);
        IVirtualDesktop24H2 CreateDesktop();
        void MoveDesktop(IVirtualDesktop24H2 desktop, int nIndex);
        void RemoveDesktop(IVirtualDesktop24H2 desktop, IVirtualDesktop24H2 fallback);
        IVirtualDesktop24H2 FindDesktop(ref Guid desktopId);
        void GetDesktopSwitchIncludeExcludeViews(IVirtualDesktop24H2 desktop, out IObjectArray u1, out IObjectArray u2);
        void SetDesktopName(IVirtualDesktop24H2 desktop, IntPtr name);
        void SetDesktopWallpaper(IVirtualDesktop24H2 desktop, IntPtr path);
        void UpdateWallpaperPathForAllDesktops(IntPtr path);
        void CopyDesktopState(IntPtr v0, IntPtr v1);
        void CreateRemoteDesktop(IntPtr path, out IVirtualDesktop24H2 desktop);
        void SwitchRemoteDesktop(IVirtualDesktop24H2 desktop, int switchType);
        void SwitchDesktopWithAnimation(IVirtualDesktop24H2 desktop);
    }

    internal static class DesktopBridge
    {
        private static readonly Guid CLSID_ImmersiveShell = new Guid("C2F03A33-21F5-47FA-B4BB-156362A2F239");
        private static readonly Guid CLSID_VDMgrInternal = new Guid("C5E0CDCA-7B6E-41B2-9FC4-D93975CC467B");
        private static readonly Guid IID_VDMgrInternal = new Guid("53F5CA0B-158F-4124-900C-057158060B27");
        private static readonly Guid IID_IVirtualDesktop = new Guid("3F07F4BE-B107-441A-AF0F-39D82529072C");
        private static readonly Guid CLSID_VDManager = new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A");

        private static readonly bool Is24H2 = Native.GetWindowsBuildNumber() >= 26100;

        public static Dictionary<Guid, int> GetDesktopOrderMap(out Guid currentDesktopId)
        {
            currentDesktopId = Guid.Empty;
            Dictionary<Guid, int> map = new Dictionary<Guid, int>();
            try
            {
                IServiceProvider10 sp = (IServiceProvider10)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_ImmersiveShell));
                Guid svc = CLSID_VDMgrInternal;
                Guid iid = IID_VDMgrInternal;
                object raw;
                if (sp.QueryService(ref svc, ref iid, out raw) != 0 || raw == null) return map;

                IVirtualDesktop24H2 cur = Is24H2 ? ((IVirtualDesktopManagerInternal24H2)raw).GetCurrentDesktop() : ((IVirtualDesktopManagerInternal23H2)raw).GetCurrentDesktop();
                if (cur != null) currentDesktopId = cur.GetId();

                IObjectArray arr;
                if (Is24H2) ((IVirtualDesktopManagerInternal24H2)raw).GetDesktops(out arr);
                else ((IVirtualDesktopManagerInternal23H2)raw).GetDesktops(out arr);

                if (arr != null)
                {
                    try
                    {
                        uint cnt;
                        arr.GetCount(out cnt);
                        Guid vdIid = IID_IVirtualDesktop;
                        for (uint i = 0; i < cnt; i++)
                        {
                            object dObj;
                            if (arr.GetAt(i, ref vdIid, out dObj) == 0 && dObj != null)
                            {
                                map[((IVirtualDesktop24H2)dObj).GetId()] = (int)i + 1;
                            }
                        }
                    }
                    finally { Marshal.ReleaseComObject(arr); }
                }
            }
            catch { }
            return map;
        }

        public static void ActivateWindow(IntPtr hwnd, bool animateSwitch)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return;

            try
            {
                IVirtualDesktopManager pub = (IVirtualDesktopManager)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_VDManager));
                bool onCurrent;
                if (pub.IsWindowOnCurrentVirtualDesktop(hwnd, out onCurrent) == 0 && !onCurrent)
                {
                    Guid targetDesk;
                    if (pub.GetWindowDesktopId(hwnd, out targetDesk) == 0 && targetDesk != Guid.Empty)
                    {
                        IServiceProvider10 sp = (IServiceProvider10)Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_ImmersiveShell));
                        Guid svc = CLSID_VDMgrInternal;
                        Guid iid = IID_VDMgrInternal;
                        object raw;
                        if (sp.QueryService(ref svc, ref iid, out raw) == 0 && raw != null)
                        {
                            if (Is24H2)
                            {
                                IVirtualDesktopManagerInternal24H2 mgr = (IVirtualDesktopManagerInternal24H2)raw;
                                IVirtualDesktop24H2 d = mgr.FindDesktop(ref targetDesk);
                                if (d != null)
                                {
                                    if (animateSwitch) mgr.SwitchDesktopWithAnimation(d);
                                    else mgr.SwitchDesktop(d);
                                    Thread.Sleep(animateSwitch ? 200 : 20);
                                }
                            }
                            else
                            {
                                IVirtualDesktopManagerInternal23H2 mgr = (IVirtualDesktopManagerInternal23H2)raw;
                                IVirtualDesktop24H2 d = mgr.FindDesktop(ref targetDesk);
                                if (d != null)
                                {
                                    if (animateSwitch) mgr.SwitchDesktopWithAnimation(d);
                                    else mgr.SwitchDesktop(d);
                                    Thread.Sleep(animateSwitch ? 200 : 20);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            if (Native.IsIconic(hwnd))
            {
                Native.ShowWindow(hwnd, Native.SW_RESTORE);
            }

            IntPtr fg = Native.GetForegroundWindow();
            if (fg == hwnd) return;

            uint fgPid;
            uint fgTid = fg != IntPtr.Zero ? Native.GetWindowThreadProcessId(fg, out fgPid) : 0;
            uint curTid = Native.GetCurrentThreadId();
            bool attached = false;
            try
            {
                if (fgTid != 0 && fgTid != curTid) attached = Native.AttachThreadInput(curTid, fgTid, true);
                Native.AllowSetForegroundWindow(Native.ASFW_ANY);
                Native.BringWindowToTop(hwnd);
                Native.SetForegroundWindow(hwnd);
            }
            finally
            {
                if (attached) Native.AttachThreadInput(curTid, fgTid, false);
            }
        }
    }

    internal sealed class LauncherConfig
    {
        public bool ReplaceStartMenu = true;
        public string AltHotkey = "";
        public bool IncludeMinimized = true;
        public bool IncludeOtherDesktops = true;
        public int MaxResults = 9;
        public string Position = "Top"; // Top | Center
        public string LeftWidget = "None"; // None | Clock | SystemStats | QuickActions | PinnedApps | Note
        public string RightWidget = "None";
        public string CustomNote = "Quick scratchpad\n- Edit in Launcher Settings";
        public List<string> PinnedApps = new List<string>();
        public bool EnableCalculator = true;
        public bool EnableShellPrefix = true;
        public bool EnableWebSearchPrefix = true;
        public bool EnableSettingsSearch = true;
        public bool AnimateDesktopSwitch = true;
        public string BackdropStyle = "AeroGlass"; // AeroGlass | GlassBlur | FrostedAcrylic | Mica | Solid | Custom
        public string CustomBackdropBase = "AeroGlass"; // AeroGlass | GlassBlur | FrostedAcrylic | Mica | Solid
        public int GlassBlur = 85;                 // 0..100
        public int GlassIntensity = 42;            // 0..100
        public int GlassOpacity = 32;              // 10..100
        public int AeroReflection = 35;            // 0..100
        public bool PreferDedicatedGpu = true;
        public bool ShowTaskbarPinnedRow = true;
        public bool ReplaceTaskbarStartButton = false;
        public bool RunElevated = false;
        public bool AutoCheckUpdates = false;
        public string UpdateTarget = "all";        // all | launcher | shortcuts | workspace
        public List<string> QuickActions = new List<string> { "Lock", "DisplayOff", "TaskManager", "Settings" };

        public const string AppVersion = "1.9.0";

        public LauncherConfig Clone()
        {
            LauncherConfig c = (LauncherConfig)MemberwiseClone();
            c.PinnedApps = new List<string>(PinnedApps);
            c.QuickActions = new List<string>(QuickActions);
            return c;
        }

        public static string NormalizeBaseBackdrop(string style)
        {
            if (string.Equals(style, "GlassBlur", StringComparison.OrdinalIgnoreCase)) return "GlassBlur";
            if (string.Equals(style, "FrostedAcrylic", StringComparison.OrdinalIgnoreCase)) return "FrostedAcrylic";
            if (string.Equals(style, "Mica", StringComparison.OrdinalIgnoreCase)) return "Mica";
            if (string.Equals(style, "Solid", StringComparison.OrdinalIgnoreCase)) return "Solid";
            return "AeroGlass";
        }

        public static string ResolveBackdropMode(LauncherConfig cfg)
        {
            if (cfg == null) return "AeroGlass";
            if (string.Equals(cfg.BackdropStyle, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                return NormalizeBaseBackdrop(cfg.CustomBackdropBase);
            }
            return NormalizeBaseBackdrop(cfg.BackdropStyle);
        }

        public static void GetPresetValues(string preset, out int blur, out int intensity, out int opacity, out int reflection)
        {
            if (string.Equals(preset, "GlassBlur", StringComparison.OrdinalIgnoreCase))
            {
                blur = 80; intensity = 35; opacity = 28; reflection = 0;
            }
            else if (string.Equals(preset, "FrostedAcrylic", StringComparison.OrdinalIgnoreCase))
            {
                blur = 75; intensity = 60; opacity = 52; reflection = 0;
            }
            else if (string.Equals(preset, "Mica", StringComparison.OrdinalIgnoreCase))
            {
                blur = 0; intensity = 35; opacity = 12; reflection = 0;
            }
            else if (string.Equals(preset, "Solid", StringComparison.OrdinalIgnoreCase))
            {
                blur = 0; intensity = 75; opacity = 96; reflection = 0;
            }
            else
            {
                blur = 85; intensity = 42; opacity = 32; reflection = 35;
            }
        }

        public static string DefaultConfigPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string sibling = System.IO.Path.Combine(baseDir, "launcher.json");
            if (File.Exists(sibling)) return sibling;

            string parent = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, ".."));
            string parentCfg = System.IO.Path.Combine(parent, "config");
            if (Directory.Exists(parentCfg)) return System.IO.Path.Combine(parentCfg, "launcher.json");

            string localCfg = System.IO.Path.Combine(baseDir, "config");
            if (Directory.Exists(localCfg)) return System.IO.Path.Combine(localCfg, "launcher.json");

            return sibling;
        }

        public static LauncherConfig LoadOrSeed(string path)
        {
            LauncherConfig cfg = new LauncherConfig();
            cfg.PinnedApps.Add("wt.exe");
            cfg.PinnedApps.Add("explorer.exe");
            cfg.PinnedApps.Add("ms-settings:");
            cfg.PinnedApps.Add("notepad.exe");

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Save(path, cfg);
                return cfg;
            }

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                LauncherConfig parsed = ParseJson(json);
                if (parsed != null) return parsed;
            }
            catch { }
            return cfg;
        }

        public static void Save(string path, LauncherConfig cfg)
        {
            if (string.IsNullOrEmpty(path)) return;
            string dir = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            AppendBool(sb, "replaceStartMenu", cfg.ReplaceStartMenu, true);
            AppendStr(sb, "altHotkey", cfg.AltHotkey, true);
            AppendBool(sb, "includeMinimized", cfg.IncludeMinimized, true);
            AppendBool(sb, "includeOtherDesktops", cfg.IncludeOtherDesktops, true);
            AppendInt(sb, "maxResults", cfg.MaxResults, true);
            AppendStr(sb, "position", cfg.Position, true);
            AppendStr(sb, "leftWidget", cfg.LeftWidget, true);
            AppendStr(sb, "rightWidget", cfg.RightWidget, true);
            AppendStr(sb, "customNote", cfg.CustomNote, true);
            AppendBool(sb, "enableCalculator", cfg.EnableCalculator, true);
            AppendBool(sb, "enableShellPrefix", cfg.EnableShellPrefix, true);
            AppendBool(sb, "enableWebSearchPrefix", cfg.EnableWebSearchPrefix, true);
            AppendBool(sb, "enableSettingsSearch", cfg.EnableSettingsSearch, true);
            AppendBool(sb, "animateDesktopSwitch", cfg.AnimateDesktopSwitch, true);
            AppendStr(sb, "backdropStyle", cfg.BackdropStyle, true);
            AppendStr(sb, "customBackdropBase", cfg.CustomBackdropBase, true);
            AppendInt(sb, "glassBlur", cfg.GlassBlur, true);
            AppendInt(sb, "glassIntensity", cfg.GlassIntensity, true);
            AppendInt(sb, "glassOpacity", cfg.GlassOpacity, true);
            AppendInt(sb, "aeroReflection", cfg.AeroReflection, true);
            AppendBool(sb, "preferDedicatedGpu", cfg.PreferDedicatedGpu, true);
            AppendBool(sb, "showTaskbarPinnedRow", cfg.ShowTaskbarPinnedRow, true);
            AppendBool(sb, "replaceTaskbarStartButton", cfg.ReplaceTaskbarStartButton, true);
            AppendBool(sb, "runElevated", cfg.RunElevated, true);
            AppendBool(sb, "autoCheckUpdates", cfg.AutoCheckUpdates, true);
            AppendStr(sb, "updateTarget", cfg.UpdateTarget, true);

            sb.Append("  \"quickActions\": [");
            for (int i = 0; i < cfg.QuickActions.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append('"').Append(Escape(cfg.QuickActions[i] ?? "")).Append('"');
            }
            sb.AppendLine("],");

            sb.Append("  \"pinnedApps\": [");
            for (int i = 0; i < cfg.PinnedApps.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append('"').Append(Escape(cfg.PinnedApps[i] ?? "")).Append('"');
            }
            sb.AppendLine("]");
            sb.AppendLine("}");

            string tmp = path + ".tmp";
            using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            using (StreamWriter sw = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                sw.Write(sb.ToString());
                sw.Flush();
                fs.Flush(true);
            }
            if (File.Exists(path))
            {
                try { File.Replace(tmp, path, null, true); }
                catch
                {
                    File.Delete(path);
                    File.Move(tmp, path);
                }
            }
            else
            {
                File.Move(tmp, path);
            }
        }

        private static void AppendStr(StringBuilder sb, string k, string v, bool comma)
        {
            sb.Append("  \"").Append(k).Append("\": \"").Append(Escape(v ?? "")).Append('"');
            if (comma) sb.Append(',');
            sb.AppendLine();
        }
        private static void AppendBool(StringBuilder sb, string k, bool v, bool comma)
        {
            sb.Append("  \"").Append(k).Append("\": ").Append(v ? "true" : "false");
            if (comma) sb.Append(',');
            sb.AppendLine();
        }
        private static void AppendInt(StringBuilder sb, string k, int v, bool comma)
        {
            sb.Append("  \"").Append(k).Append("\": ").Append(v);
            if (comma) sb.Append(',');
            sb.AppendLine();
        }

        private static string Escape(string s)
        {
            StringBuilder b = new StringBuilder(s.Length + 4);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\') b.Append("\\\\");
                else if (c == '"') b.Append("\\\"");
                else if (c == '\r') b.Append("\\r");
                else if (c == '\n') b.Append("\\n");
                else if (c == '\t') b.Append("\\t");
                else b.Append(c);
            }
            return b.ToString();
        }

        private static LauncherConfig ParseJson(string s)
        {
            LauncherConfig cfg = new LauncherConfig();
            int idx = 0;
            SkipWs(s, ref idx);
            if (idx >= s.Length || s[idx] != '{') return null;
            idx++;

            while (idx < s.Length)
            {
                SkipWs(s, ref idx);
                if (idx >= s.Length || s[idx] == '}') break;
                if (s[idx] == ',') { idx++; continue; }
                string key = ReadString(s, ref idx);
                SkipWs(s, ref idx);
                if (idx < s.Length && s[idx] == ':') idx++;
                SkipWs(s, ref idx);

                if (idx < s.Length && s[idx] == '"')
                {
                    string v = ReadString(s, ref idx);
                    switch (key)
                    {
                        case "altHotkey": cfg.AltHotkey = v; break;
                        case "position": cfg.Position = v; break;
                        case "leftWidget": cfg.LeftWidget = v; break;
                        case "rightWidget": cfg.RightWidget = v; break;
                        case "customNote": cfg.CustomNote = v; break;
                        case "backdropStyle": cfg.BackdropStyle = v; break;
                        case "customBackdropBase": cfg.CustomBackdropBase = LauncherConfig.NormalizeBaseBackdrop(v); break;
                        case "updateTarget": cfg.UpdateTarget = v; break;
                    }
                }
                else if (idx < s.Length && s[idx] == '[')
                {
                    idx++;
                    List<string> arr = new List<string>();
                    while (idx < s.Length)
                    {
                        SkipWs(s, ref idx);
                        if (idx >= s.Length || s[idx] == ']') { idx++; break; }
                        if (s[idx] == ',') { idx++; continue; }
                        if (s[idx] == '"') arr.Add(ReadString(s, ref idx));
                        else break;
                    }
                    if (string.Equals(key, "quickActions", StringComparison.Ordinal))
                    {
                        cfg.QuickActions.Clear();
                        cfg.QuickActions.AddRange(arr);
                    }
                    else if (string.Equals(key, "pinnedApps", StringComparison.Ordinal))
                    {
                        cfg.PinnedApps.Clear();
                        cfg.PinnedApps.AddRange(arr);
                    }
                }
                else
                {
                    string tok = ReadToken(s, ref idx);
                    bool b = string.Equals(tok, "true", StringComparison.OrdinalIgnoreCase);
                    int num;
                    switch (key)
                    {
                        case "replaceStartMenu": cfg.ReplaceStartMenu = b; break;
                        case "includeMinimized": cfg.IncludeMinimized = b; break;
                        case "includeOtherDesktops": cfg.IncludeOtherDesktops = b; break;
                        case "enableCalculator": cfg.EnableCalculator = b; break;
                        case "enableShellPrefix": cfg.EnableShellPrefix = b; break;
                        case "enableWebSearchPrefix": cfg.EnableWebSearchPrefix = b; break;
                        case "enableSettingsSearch": cfg.EnableSettingsSearch = b; break;
                        case "animateDesktopSwitch": cfg.AnimateDesktopSwitch = b; break;
                        case "preferDedicatedGpu": cfg.PreferDedicatedGpu = b; break;
                        case "showTaskbarPinnedRow": cfg.ShowTaskbarPinnedRow = b; break;
                        case "replaceTaskbarStartButton": cfg.ReplaceTaskbarStartButton = b; break;
                        case "runElevated": cfg.RunElevated = b; break;
                        case "autoCheckUpdates": cfg.AutoCheckUpdates = b; break;
                        case "maxResults":
                            if (int.TryParse(tok, out num) && num >= 3 && num <= 15) cfg.MaxResults = num;
                            break;
                        case "glassBlur":
                            if (int.TryParse(tok, out num)) cfg.GlassBlur = Math.Max(0, Math.Min(100, num));
                            break;
                        case "glassIntensity":
                            if (int.TryParse(tok, out num)) cfg.GlassIntensity = Math.Max(0, Math.Min(100, num));
                            break;
                        case "glassOpacity":
                            if (int.TryParse(tok, out num)) cfg.GlassOpacity = Math.Max(10, Math.Min(100, num));
                            break;
                        case "aeroReflection":
                            if (int.TryParse(tok, out num)) cfg.AeroReflection = Math.Max(0, Math.Min(100, num));
                            break;
                    }
                }
            }
            return cfg;
        }

        private static void SkipWs(string s, ref int idx) { while (idx < s.Length && char.IsWhiteSpace(s[idx])) idx++; }
        private static string ReadToken(string s, ref int idx)
        {
            int st = idx;
            while (idx < s.Length && s[idx] != ',' && s[idx] != '}' && !char.IsWhiteSpace(s[idx])) idx++;
            return s.Substring(st, idx - st);
        }
        private static string ReadString(string s, ref int idx)
        {
            if (idx >= s.Length || s[idx] != '"') return "";
            idx++;
            StringBuilder sb = new StringBuilder();
            while (idx < s.Length)
            {
                char c = s[idx++];
                if (c == '"') break;
                if (c == '\\' && idx < s.Length)
                {
                    char n = s[idx++];
                    if (n == '\\') sb.Append('\\');
                    else if (n == '"') sb.Append('"');
                    else if (n == 'r') sb.Append('\r');
                    else if (n == 'n') sb.Append('\n');
                    else if (n == 't') sb.Append('\t');
                    else sb.Append(n);
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
    internal interface IShellItemImageFactory
    {
        [PreserveSig]
        int GetImage(Native.SIZE size, int flags, out IntPtr phbm);
    }

    internal enum LauncherItemKind
    {
        OpenWindow,
        InstalledApp,
        WindowsSetting,
        Calculator,
        ShellCommand,
        WebSearch
    }

    internal sealed class LauncherItem
    {
        public LauncherItemKind Kind;
        public string Title = "";
        public string Subtitle = "";
        public string Target = ""; // Executable, AUMID, math result, or command
        public IntPtr WindowHandle = IntPtr.Zero;
        public bool IsMinimized;
        public bool IsOtherDesktop;
        public int DesktopNumber;
        public ImageSource IconImage;
        public string FallbackGlyph = "\uE737";
        public int Score;
    }

    internal static class MathEvaluator
    {
        public static bool TryEvaluate(string expr, out double result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(expr)) return false;
            try
            {
                int pos = 0;
                double val = ParseExpr(expr, ref pos);
                SkipWs(expr, ref pos);
                if (pos != expr.Length || double.IsNaN(val) || double.IsInfinity(val)) return false;
                result = val;
                return true;
            }
            catch { return false; }
        }

        private static void SkipWs(string s, ref int p) { while (p < s.Length && char.IsWhiteSpace(s[p])) p++; }

        private static double ParseExpr(string s, ref int p)
        {
            double v = ParseTerm(s, ref p);
            while (true)
            {
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == '+') { p++; v += ParseTerm(s, ref p); }
                else if (p < s.Length && s[p] == '-') { p++; v -= ParseTerm(s, ref p); }
                else break;
            }
            return v;
        }

        private static double ParseTerm(string s, ref int p)
        {
            double v = ParsePower(s, ref p);
            while (true)
            {
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == '*') { p++; v *= ParsePower(s, ref p); }
                else if (p < s.Length && s[p] == '/')
                {
                    p++;
                    double d = ParsePower(s, ref p);
                    if (d == 0) throw new DivideByZeroException();
                    v /= d;
                }
                else if (p < s.Length && s[p] == '%') { p++; v %= ParsePower(s, ref p); }
                else break;
            }
            return v;
        }

        private static double ParsePower(string s, ref int p)
        {
            double v = ParseFactor(s, ref p);
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == '^') { p++; v = Math.Pow(v, ParsePower(s, ref p)); }
            return v;
        }

        private static double ParseFactor(string s, ref int p)
        {
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == '+') { p++; return ParseFactor(s, ref p); }
            if (p < s.Length && s[p] == '-') { p++; return -ParseFactor(s, ref p); }
            if (p < s.Length && s[p] == '(')
            {
                p++;
                double v = ParseExpr(s, ref p);
                SkipWs(s, ref p);
                if (p >= s.Length || s[p] != ')') throw new FormatException();
                p++;
                return v;
            }
            int st = p;
            bool hasDot = false;
            while (p < s.Length && (char.IsDigit(s[p]) || (s[p] == '.' && !hasDot)))
            {
                if (s[p] == '.') hasDot = true;
                p++;
            }
            if (p == st) throw new FormatException();
            return double.Parse(s.Substring(st, p - st), System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    internal static class SystemProviders
    {
        private static readonly Dictionary<string, ImageSource> IconCache = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);
        private static List<LauncherItem> _cachedApps = new List<LauncherItem>();
        private static DateTime _lastAppIndexUtc = DateTime.MinValue;
        private static int _lastTaskbarChanges = int.MinValue;
        private static List<LauncherItem> _cachedTaskbarApps = new List<LauncherItem>();
        private static readonly object AppLock = new object();

        private static ImageSource ResolveTaskbarItemIcon(IntPtr pidl, string target, string displayName)
        {
            if (string.Equals(target, "Microsoft.Windows.Explorer", StringComparison.OrdinalIgnoreCase)
                || string.Equals(displayName, "File Explorer", StringComparison.OrdinalIgnoreCase)
                || (!string.IsNullOrEmpty(target) && target.EndsWith("File Explorer.lnk", StringComparison.OrdinalIgnoreCase)))
            {
                string exp = Environment.ExpandEnvironmentVariables(@"%WINDIR%\explorer.exe");
                if (File.Exists(exp))
                {
                    ImageSource expIco = GetExeIcon(exp);
                    if (expIco != null) return expIco;
                }
            }

            if (!string.IsNullOrEmpty(target) && target.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) && File.Exists(target))
            {
                try
                {
                    Type shType = Type.GetTypeFromProgID("WScript.Shell");
                    if (shType != null)
                    {
                        object sh = Activator.CreateInstance(shType);
                        object sc = shType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { target });
                        string tp = (string)sc.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, sc, null);
                        if (!string.IsNullOrEmpty(tp) && File.Exists(tp))
                        {
                            ImageSource exeIco = GetExeIcon(tp);
                            if (exeIco != null) return exeIco;
                        }
                    }
                }
                catch { }
            }

            try
            {
                Guid iid = new Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b");
                object factoryObj;
                if (Native.SHCreateItemFromIDList(pidl, ref iid, out factoryObj) == 0 && factoryObj is IShellItemImageFactory)
                {
                    IntPtr hbm;
                    int hr = ((IShellItemImageFactory)factoryObj).GetImage(new Native.SIZE { cx = 48, cy = 48 }, 0x00, out hbm);
                    if (hr == 0 && hbm != IntPtr.Zero)
                    {
                        try
                        {
                            Native.BITMAP bm;
                            if (Native.GetObject(hbm, Marshal.SizeOf(typeof(Native.BITMAP)), out bm) > 0 && bm.bmWidth > 0 && bm.bmHeight > 0)
                            {
                                Native.BITMAPINFOHEADER bmi = new Native.BITMAPINFOHEADER
                                {
                                    biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER)),
                                    biWidth = bm.bmWidth,
                                    biHeight = -bm.bmHeight,
                                    biPlanes = 1,
                                    biBitCount = 32,
                                    biCompression = 0
                                };
                                byte[] px = new byte[bm.bmWidth * bm.bmHeight * 4];
                                IntPtr hdc = Native.GetDC(IntPtr.Zero);
                                try
                                {
                                    if (Native.GetDIBits(hdc, hbm, 0, (uint)bm.bmHeight, px, ref bmi, 0) > 0)
                                    {
                                        BitmapSource bs = BitmapSource.Create(bm.bmWidth, bm.bmHeight, 96, 96, PixelFormats.Bgra32, null, px, bm.bmWidth * 4);
                                        bs.Freeze();
                                        return bs;
                                    }
                                }
                                finally { Native.ReleaseDC(IntPtr.Zero, hdc); }
                            }
                        }
                        finally { Native.DeleteObject(hbm); }
                    }
                }
            }
            catch { }

            return null;
        }

        public static List<LauncherItem> GetTaskbarPinnedApps()
        {
            List<LauncherItem> list = new List<LauncherItem>();
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband"))
                {
                    if (k != null)
                    {
                        int changes = 0;
                        object chObj = k.GetValue("FavoritesChanges");
                        if (chObj is int) changes = (int)chObj;

                        lock (AppLock)
                        {
                            if (changes != 0 && changes == _lastTaskbarChanges && _cachedTaskbarApps.Count > 0)
                            {
                                return new List<LauncherItem>(_cachedTaskbarApps);
                            }
                        }

                        byte[] data = k.GetValue("Favorites") as byte[];
                        if (data != null && data.Length > 5)
                        {
                            int p = 0;
                            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            while (p + 5 <= data.Length)
                            {
                                byte tag = data[p];
                                if (tag == 0xFF) break;
                                int len = BitConverter.ToInt32(data, p + 1);
                                if (len <= 0 || p + 5 + len > data.Length) break;

                                IntPtr pidl = Marshal.AllocHGlobal(len);
                                try
                                {
                                    Marshal.Copy(data, p + 5, pidl, len);
                                    Native.SHFILEINFOW shfi = new Native.SHFILEINFOW();
                                    // SHGFI_PIDL(0x8) | SHGFI_DISPLAYNAME(0x200)
                                    Native.SHGetFileInfo(pidl, 0, ref shfi, (uint)Marshal.SizeOf(typeof(Native.SHFILEINFOW)), 0x8 | 0x200);

                                    string parseName = "";
                                    try { Native.SHGetNameFromIDList(pidl, unchecked((int)0x80028000), out parseName); }
                                    catch { }

                                    string disp = !string.IsNullOrWhiteSpace(shfi.szDisplayName) ? shfi.szDisplayName.Trim() : "";
                                    if (string.IsNullOrEmpty(disp))
                                    {
                                        try { Native.SHGetNameFromIDList(pidl, 0, out disp); }
                                        catch { }
                                    }
                                    string target = !string.IsNullOrWhiteSpace(parseName) ? parseName.Trim() : disp;
                                    if (!string.IsNullOrEmpty(target) && seen.Add(target))
                                    {
                                        ImageSource iconSrc = ResolveTaskbarItemIcon(pidl, target, disp);
                                        if (iconSrc == null)
                                        {
                                            Native.SHGetFileInfo(pidl, 0, ref shfi, (uint)Marshal.SizeOf(typeof(Native.SHFILEINFOW)), 0x8 | 0x100);
                                            try
                                            {
                                                if (shfi.hIcon != IntPtr.Zero)
                                                {
                                                    BitmapSource bs = Imaging.CreateBitmapSourceFromHIcon(
                                                        shfi.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(32, 32));
                                                    bs.Freeze();
                                                    iconSrc = bs;
                                                }
                                            }
                                            finally
                                            {
                                                if (shfi.hIcon != IntPtr.Zero) Native.DestroyIcon(shfi.hIcon);
                                            }
                                        }
                                        LauncherItem item = new LauncherItem();
                                        item.Kind = LauncherItemKind.InstalledApp;
                                        item.Title = !string.IsNullOrEmpty(disp) ? disp : System.IO.Path.GetFileNameWithoutExtension(target);
                                        item.Target = target;
                                        item.IconImage = iconSrc;
                                        item.FallbackGlyph = "\uE71D";
                                        list.Add(item);
                                    }
                                }
                                finally
                                {
                                    Marshal.FreeHGlobal(pidl);
                                }
                                p += 5 + len;
                            }

                            if (list.Count > 0)
                            {
                                lock (AppLock)
                                {
                                    _lastTaskbarChanges = changes;
                                    _cachedTaskbarApps = new List<LauncherItem>(list);
                                }
                                return list;
                            }
                        }
                    }
                }
            }
            catch { }

            try
            {
                string tbDir = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
                if (Directory.Exists(tbDir))
                {
                    string[] lnks = Directory.GetFiles(tbDir, "*.lnk");
                    for (int i = 0; i < lnks.Length; i++)
                    {
                        LauncherItem item = new LauncherItem();
                        item.Kind = LauncherItemKind.InstalledApp;
                        item.Title = System.IO.Path.GetFileNameWithoutExtension(lnks[i]);
                        item.Target = lnks[i];
                        item.IconImage = GetExeIcon(lnks[i]);
                        item.FallbackGlyph = "\uE71D";
                        list.Add(item);
                    }
                }
            }
            catch { }
            return list;
        }

        public static void LaunchTarget(string target)
        {
            if (string.IsNullOrWhiteSpace(target)) return;
            string t = target.Trim();
            try
            {
                if (t.StartsWith(">"))
                {
                    string cmd = t.Substring(1).Trim();
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-NoExit -NoProfile -ExecutionPolicy Bypass -Command \"" + cmd.Replace("\"", "\\\"") + "\"",
                        UseShellExecute = true
                    });
                }
                else if (File.Exists(t) || Directory.Exists(t) || t.Contains("://") || t.Contains(":"))
                {
                    Process.Start(new ProcessStartInfo { FileName = t, UseShellExecute = true });
                }
                else if (t.Contains("!") && !t.Contains("\\"))
                {
                    Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = "shell:AppsFolder\\" + t, UseShellExecute = true });
                }
                else
                {
                    int sp = t.IndexOf(' ');
                    if (sp > 0)
                    {
                        Process.Start(new ProcessStartInfo { FileName = t.Substring(0, sp), Arguments = t.Substring(sp + 1), UseShellExecute = true });
                    }
                    else
                    {
                        Process.Start(new ProcessStartInfo { FileName = t, UseShellExecute = true });
                    }
                }
            }
            catch { }
        }

        public static ImageSource GetExeIcon(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            ImageSource cached;
            lock (IconCache)
            {
                if (IconCache.TryGetValue(path, out cached)) return cached;
            }
            if (!File.Exists(path)) return null;

            try
            {
                using (Icon ico = Icon.ExtractAssociatedIcon(path))
                {
                    if (ico != null)
                    {
                        BitmapSource src = Imaging.CreateBitmapSourceFromHIcon(
                            ico.Handle,
                            Int32Rect.Empty,
                            BitmapSizeOptions.FromWidthAndHeight(32, 32));
                        src.Freeze();
                        lock (IconCache) { IconCache[path] = src; }
                        return src;
                    }
                }
            }
            catch { }
            return null;
        }

        public static List<LauncherItem> GetOpenWindows(LauncherConfig cfg, IntPtr selfHwnd)
        {
            List<LauncherItem> result = new List<LauncherItem>();
            Guid curDesk;
            Dictionary<Guid, int> deskMap = DesktopBridge.GetDesktopOrderMap(out curDesk);

            IVirtualDesktopManager pubVd = null;
            try { pubVd = (IVirtualDesktopManager)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A"))); }
            catch { }

            Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
            {
                if (hwnd == selfHwnd || !Native.IsWindowVisible(hwnd)) return true;
                if (hwnd == Native.GetShellWindow()) return true;

                long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return true;
                if ((ex & Native.WS_EX_NOACTIVATE) != 0) return true;
                if (Native.GetWindow(hwnd, Native.GW_OWNER) != IntPtr.Zero && (ex & Native.WS_EX_APPWINDOW) == 0) return true;

                StringBuilder clsSb = new StringBuilder(64);
                Native.GetClassName(hwnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();
                if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                    cls == "Progman" || cls == "WorkerW" || cls == "ForegroundStaging" ||
                    cls == "Windows.UI.Core.CoreWindow" || cls == "ApplicationManager_DesktopShellWindow")
                {
                    return true;
                }

                int titleLen = Native.GetWindowTextLength(hwnd);
                if (titleLen == 0) return true;
                StringBuilder titleSb = new StringBuilder(titleLen + 2);
                Native.GetWindowText(hwnd, titleSb, titleSb.Capacity);
                string title = titleSb.ToString().Trim();
                if (title.Length == 0) return true;

                bool isMin = Native.IsIconic(hwnd);
                if (isMin && !cfg.IncludeMinimized) return true;

                int cloaked = 0;
                Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, 4);
                if ((cloaked & 0x5) != 0 && !isMin) return true; // Suspended/hidden UWP frame

                bool otherDesk = false;
                int deskNum = 1;
                if (pubVd != null)
                {
                    Guid wDesk;
                    if (pubVd.GetWindowDesktopId(hwnd, out wDesk) == 0 && wDesk != Guid.Empty)
                    {
                        if (curDesk != Guid.Empty && wDesk != curDesk)
                        {
                            if (!cfg.IncludeOtherDesktops) return true;
                            otherDesk = true;
                        }
                        int dIdx;
                        if (deskMap.TryGetValue(wDesk, out dIdx)) deskNum = dIdx;
                    }
                }

                uint pid;
                Native.GetWindowThreadProcessId(hwnd, out pid);
                string procName = "";
                string exePath = Native.GetProcessExePath(pid);
                if (!string.IsNullOrEmpty(exePath))
                {
                    procName = System.IO.Path.GetFileNameWithoutExtension(exePath);
                }

                List<string> tags = new List<string>();
                if (!string.IsNullOrEmpty(procName)) tags.Add(procName);
                tags.Add(isMin ? "Minimized" : "Open Window");
                if (otherDesk) tags.Add("Desktop " + deskNum);

                LauncherItem item = new LauncherItem();
                item.Kind = LauncherItemKind.OpenWindow;
                item.Title = title;
                item.Subtitle = string.Join(" · ", tags.ToArray());
                item.Target = exePath;
                item.WindowHandle = hwnd;
                item.IsMinimized = isMin;
                item.IsOtherDesktop = otherDesk;
                item.DesktopNumber = deskNum;
                item.IconImage = GetExeIcon(exePath);
                item.FallbackGlyph = "\uE737";
                result.Add(item);
                return true;
            }, IntPtr.Zero);

            // Order: current desktop unminimized -> current desktop minimized -> other desktops
            result.Sort(delegate(LauncherItem a, LauncherItem b)
            {
                int ra = (a.IsOtherDesktop ? 2 : (a.IsMinimized ? 1 : 0));
                int rb = (b.IsOtherDesktop ? 2 : (b.IsMinimized ? 1 : 0));
                return ra.CompareTo(rb);
            });
            return result;
        }

        public static List<LauncherItem> GetInstalledApps(bool forceRefresh)
        {
            lock (AppLock)
            {
                if (!forceRefresh && _cachedApps.Count > 0 && (DateTime.UtcNow - _lastAppIndexUtc).TotalMinutes < 5)
                {
                    return new List<LauncherItem>(_cachedApps);
                }
            }

            List<LauncherItem> indexed = IndexAppsFolder();
            lock (AppLock)
            {
                _cachedApps = indexed;
                _lastAppIndexUtc = DateTime.UtcNow;
                return new List<LauncherItem>(_cachedApps);
            }
        }

        private static List<LauncherItem> IndexAppsFolder()
        {
            List<LauncherItem> list = new List<LauncherItem>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                Type shellType = Type.GetTypeFromProgID("Shell.Application");
                object shell = Activator.CreateInstance(shellType);
                object folder = shellType.InvokeMember("NameSpace", BindingFlags.InvokeMethod, null, shell,
                    new object[] { "shell:::{4234d49b-0245-4df3-b780-3893943456e1}" });

                if (folder != null)
                {
                    object items = folder.GetType().InvokeMember("Items", BindingFlags.InvokeMethod, null, folder, null);
                    int count = (int)items.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, items, null);
                    for (int i = 0; i < count; i++)
                    {
                        object it = items.GetType().InvokeMember("Item", BindingFlags.InvokeMethod, null, items, new object[] { i });
                        if (it == null) continue;
                        string name = (string)it.GetType().InvokeMember("Name", BindingFlags.GetProperty, null, it, null);
                        string path = (string)it.GetType().InvokeMember("Path", BindingFlags.GetProperty, null, it, null);
                        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(path)) continue;
                        if (!seen.Add(name + "|" + path)) continue;

                        LauncherItem item = new LauncherItem();
                        item.Kind = LauncherItemKind.InstalledApp;
                        item.Title = name.Trim();
                        item.Subtitle = path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? "Application" : "App";
                        item.Target = path;
                        if (File.Exists(path)) item.IconImage = GetExeIcon(path);
                        item.FallbackGlyph = "\uE71D";
                        list.Add(item);
                    }
                }
            }
            catch { }

            list.Sort(delegate(LauncherItem a, LauncherItem b)
            {
                return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        private sealed class SettingSpec
        {
            public readonly string Title;
            public readonly string Uri;
            public readonly string Desc;
            public readonly string Keywords;
            public readonly string Glyph;
            public SettingSpec(string title, string uri, string desc, string keywords, string glyph)
            {
                Title = title;
                Uri = uri;
                Desc = desc;
                Keywords = keywords;
                Glyph = glyph;
            }
        }

        private static readonly SettingSpec[] _settingsCatalog = new SettingSpec[]
        {
            new SettingSpec("Display Settings", "ms-settings:display", "Resolution, scale, orientation, HDR & monitors", "screen monitor resolution refresh rate brightness scale scaling dual display", "\uE7F4"),
            new SettingSpec("Night Light Settings", "ms-settings:nightlight", "Blue light filter and schedule", "night light blue light warm eye comfort schedule", "\uE708"),
            new SettingSpec("Sound & Audio Settings", "ms-settings:sound", "Volume, output devices, input & spatial sound", "audio volume speakers headphones output input mic sound mixer", "\uE767"),
            new SettingSpec("Notifications & Actions", "ms-settings:notifications", "App notifications and do not disturb", "notifications alerts banners toast do not disturb", "\uEA8F"),
            new SettingSpec("Focus & Focus Sessions", "ms-settings:quiethours", "Focus sessions and quiet hours", "focus mode quiet hours timer concentration", "\uE708"),
            new SettingSpec("Power & Battery", "ms-settings:powersleep", "Screen timeout, sleep, power mode & battery", "power sleep battery energy saver power plan screen off timeout", "\uE850"),
            new SettingSpec("Storage & Disk Cleanup", "ms-settings:storagesense", "Storage usage, temporary files & cleanup", "disk space storage cleanup temp files drive capacity", "\uEDA2"),
            new SettingSpec("Multitasking & Snap", "ms-settings:multitasking", "Window snapping, Alt+Tab & virtual desktops", "snap windows alt tab virtual desktops timeline multitasking", "\uE737"),
            new SettingSpec("Activation Settings", "ms-settings:activation", "Windows license & activation status", "license product key activate windows", "\uE8D7"),
            new SettingSpec("About This PC", "ms-settings:about", "Device specs, Windows version, rename PC", "specs ram cpu system info computer name windows version build", "\uE946"),
            new SettingSpec("Clipboard History", "ms-settings:clipboard", "Clipboard history and sync across devices", "copy paste clipboard history", "\uE77F"),
            new SettingSpec("Remote Desktop", "ms-settings:remotedesktop", "Remote Desktop access settings", "rdp remote desktop connection", "\uE8AF"),
            new SettingSpec("Recovery & Reset PC", "ms-settings:recovery", "Reset this PC, advanced startup & go back", "reset windows factory recovery safe mode reboot uefi bios", "\uE777"),
            new SettingSpec("Troubleshoot Windows", "ms-settings:troubleshoot", "Windows troubleshooters and diagnostics", "fix repair diagnostics troubleshooter", "\uE90F"),
            new SettingSpec("Bluetooth & Devices", "ms-settings:bluetooth", "Pair Bluetooth headphones, controllers & devices", "bluetooth pair headphones earbuds speaker controller wireless device", "\uE702"),
            new SettingSpec("Printers & Scanners", "ms-settings:printers", "Manage printers, scanners & print queue", "printer scanner print pdf", "\uE749"),
            new SettingSpec("Mouse Settings", "ms-settings:mousetouchpad", "Pointer speed, scroll direction & buttons", "mouse cursor sensitivity scroll speed primary button", "\uE962"),
            new SettingSpec("Touchpad Settings", "ms-settings:devices-touchpad", "Touchpad sensitivity, gestures & taps", "touchpad trackpad gestures tap scroll", "\uEFA5"),
            new SettingSpec("Typing & Keyboard", "ms-settings:typing", "Touch keyboard, autocorrect & multilingual text", "keyboard typing spellcheck autocorrect hardware keyboard", "\uE765"),
            new SettingSpec("Cameras Settings", "ms-settings:camera", "Connected cameras and brightness controls", "webcam camera video", "\uE714"),
            new SettingSpec("USB Settings", "ms-settings:usb", "USB connection notifications and saver", "usb ports devices", "\uE88E"),
            new SettingSpec("Network & Internet", "ms-settings:network", "Network status, adapter properties & data", "internet connection network status ip dns", "\uE968"),
            new SettingSpec("Wi-Fi Settings", "ms-settings:network-wifi", "Connect to wireless networks & saved passwords", "wifi wireless wlan hotspot ssid password", "\uE701"),
            new SettingSpec("Ethernet Settings", "ms-settings:network-ethernet", "Wired network connection, IP & DNS", "ethernet lan cable wired ip dns", "\uE839"),
            new SettingSpec("VPN Settings", "ms-settings:network-vpn", "Add and connect virtual private networks", "vpn tunnel private network", "\uE705"),
            new SettingSpec("Mobile Hotspot", "ms-settings:network-mobilehotspot", "Share internet connection over Wi-Fi", "hotspot tether share wifi", "\uE704"),
            new SettingSpec("Proxy Settings", "ms-settings:network-proxy", "Automatic and manual HTTP proxy server", "proxy pac server network", "\uE969"),
            new SettingSpec("Airplane Mode", "ms-settings:network-airplanemode", "Disable all wireless radios quickly", "airplane flight wireless off", "\uE709"),
            new SettingSpec("Personalization", "ms-settings:personalization", "Wallpaper, themes, colors & lock screen", "appearance look customize theme personalization", "\uE771"),
            new SettingSpec("Background & Wallpaper", "ms-settings:personalization-background", "Desktop background picture, slideshow or color", "wallpaper desktop background picture image", "\uEB9F"),
            new SettingSpec("Colors, Dark & Light Mode", "ms-settings:colors", "Dark/Light mode, accent colors & transparency", "dark mode light mode theme accent color transparency effects", "\uE790"),
            new SettingSpec("Themes Settings", "ms-settings:themes", "Desktop icon settings, cursors & themes", "themes desktop icons mouse cursor", "\uE771"),
            new SettingSpec("Lock Screen Settings", "ms-settings:lockscreen", "Lock screen image, widgets & screen saver", "lock screen clock widgets screen saver", "\uE72E"),
            new SettingSpec("Taskbar Settings", "ms-settings:taskbar", "Taskbar alignment, system tray & behaviors", "taskbar tray auto hide corner icons widgets", "\uE75B"),
            new SettingSpec("Start Menu Settings", "ms-settings:personalization-start", "Start pins, recent items & folders", "start menu pins recommendations folders", "\uE74C"),
            new SettingSpec("Fonts Settings", "ms-settings:fonts", "Installed fonts preview and drag-to-install", "fonts typography", "\uE8D2"),
            new SettingSpec("Installed Apps", "ms-settings:appsfeatures", "Uninstall, repair or modify installed apps", "uninstall remove programs installed apps software", "\uE71D"),
            new SettingSpec("Default Apps", "ms-settings:defaultapps", "Set default browser, file types & links", "default browser file association open with extensions", "\uE74C"),
            new SettingSpec("Startup Apps", "ms-settings:startupapps", "Manage apps that start automatically on sign-in", "startup autorun boot programs logon login", "\uE7E8"),
            new SettingSpec("Accounts & Profile", "ms-settings:yourinfo", "Microsoft account, avatar & profile details", "account user profile email", "\uE77B"),
            new SettingSpec("Sign-in Options", "ms-settings:signinoptions", "Windows Hello, PIN, fingerprint & password", "password pin windows hello fingerprint lock login", "\uE8D7"),
            new SettingSpec("Date & Time Settings", "ms-settings:dateandtime", "Time zone, automatic sync & format", "clock timezone date time sync ntp", "\uE823"),
            new SettingSpec("Language & Region", "ms-settings:regionlanguage", "Display language, keyboard layouts & region", "language keyboard layout input locale region country", "\uE775"),
            new SettingSpec("Game Mode & Gaming", "ms-settings:gaming-gamemode", "Optimize Windows PC for gaming", "gaming game mode fps", "\uE7FC"),
            new SettingSpec("Accessibility Settings", "ms-settings:easeofaccess", "Text size, contrast, magnifier & narrator", "accessibility ease of access text size magnifier high contrast", "\uE776"),
            new SettingSpec("Privacy & Security", "ms-settings:privacy", "App permissions, diagnostics & security", "privacy permissions telemetry tracking", "\uE72E"),
            new SettingSpec("Camera Privacy", "ms-settings:privacy-webcam", "Choose which apps can access your camera", "camera permission webcam privacy", "\uE714"),
            new SettingSpec("Microphone Privacy", "ms-settings:privacy-microphone", "Choose which apps can access your microphone", "microphone mic permission audio privacy", "\uE720"),
            new SettingSpec("Location Privacy", "ms-settings:privacy-location", "Location services and app access", "location gps privacy", "\uE81D"),
            new SettingSpec("Windows Security & Firewall", "ms-settings:windowsdefender", "Virus threat protection, firewall & defender", "defender antivirus firewall security scan protection", "\uEA18"),
            new SettingSpec("Windows Update", "ms-settings:windowsupdate", "Check for updates, pause & update history", "windows update check updates patch restart", "\uE895"),
            new SettingSpec("Developer Settings", "ms-settings:developers", "Developer Mode, PowerShell policy & terminal", "developer mode sideload powershell sudo", "\uEC7A"),
            new SettingSpec("Device Manager", "devmgmt.msc", "Inspect hardware drivers & devices", "drivers hardware gpu usb device manager", "\uE950"),
            new SettingSpec("Windows Services", "services.msc", "Manage background Windows services", "services daemon background", "\uE913"),
            new SettingSpec("Disk Management", "diskmgmt.msc", "Partitions, volumes & drive letters", "partition format drive volume disk", "\uEDA2"),
            new SettingSpec("Network Connections", "ncpa.cpl", "Classic network adapter properties (IPv4/IPv6)", "adapter ethernet wifi ipv4 dns control panel", "\uE839"),
            new SettingSpec("Environment Variables", "rundll32.exe sysdm.cpl,EditEnvironmentVariables", "Edit user and system PATH & env vars", "path environment variables env system properties", "\uE943"),
            new SettingSpec("Control Panel", "control.exe", "Classic Windows Control Panel", "control panel classic settings", "\uE713")
        };

        public static List<LauncherItem> GetMatchingSettings(string query)
        {
            List<LauncherItem> matches = new List<LauncherItem>();
            if (string.IsNullOrWhiteSpace(query)) return matches;

            string q = query.Trim();
            if (q.StartsWith("settings ", StringComparison.OrdinalIgnoreCase))
            {
                q = q.Substring(9).Trim();
            }
            else if (q.StartsWith("setting ", StringComparison.OrdinalIgnoreCase))
            {
                q = q.Substring(8).Trim();
            }

            for (int i = 0; i < _settingsCatalog.Length; i++)
            {
                SettingSpec spec = _settingsCatalog[i];
                int score = ScoreSetting(spec, q);
                if (score <= 0) continue;

                LauncherItem item = new LauncherItem();
                item.Kind = LauncherItemKind.WindowsSetting;
                item.Title = spec.Title;
                item.Subtitle = "Windows Settings · " + spec.Desc;
                item.Target = spec.Uri;
                item.FallbackGlyph = spec.Glyph;
                item.Score = score;
                matches.Add(item);
            }
            return matches;
        }

        private static int ScoreSetting(SettingSpec spec, string q)
        {
            if (q.Length == 0) return 240;
            int idxT = spec.Title.IndexOf(q, StringComparison.OrdinalIgnoreCase);
            if (idxT == 0) return 560 - spec.Title.Length;
            if (idxT > 0)
            {
                // Word-start match inside title scores higher than mid-word match
                bool wordBoundary = spec.Title[idxT - 1] == ' ';
                return (wordBoundary ? 420 : 320) - idxT;
            }
            int idxK = spec.Keywords.IndexOf(q, StringComparison.OrdinalIgnoreCase);
            if (idxK == 0 || (idxK > 0 && spec.Keywords[idxK - 1] == ' ')) return 340 - idxK / 2;
            if (idxK > 0) return 230;
            int idxD = spec.Desc.IndexOf(q, StringComparison.OrdinalIgnoreCase);
            if (idxD >= 0) return 190;
            int idxU = spec.Uri.IndexOf(q, StringComparison.OrdinalIgnoreCase);
            if (idxU >= 0) return 160;
            return 0;
        }
    }

    internal static class WinTheme
    {
        public static bool IsDark { get; private set; }
        public static System.Windows.Media.Color AccentColor { get; private set; }
        public static System.Windows.Media.Color AccentTextColor { get; private set; }
        private static Style _scrollBarStyle;
        private static Style _sliderStyle;

        public static void Refresh(ResourceDictionary res)
        {
            Refresh(res, null);
        }

        private static byte ClampByte(int val, int min, int max)
        {
            return (byte)Math.Max(min, Math.Min(max, val));
        }

        public static void Refresh(ResourceDictionary res, LauncherConfig cfg)
        {
            IsDark = ReadIsDarkMode();
            AccentColor = ReadAccentColor(IsDark);
            double lum = (0.299 * AccentColor.R + 0.587 * AccentColor.G + 0.114 * AccentColor.B) / 255.0;
            AccentTextColor = lum > 0.58 ? System.Windows.Media.Color.FromRgb(16, 16, 16) : Colors.White;

            int blurVal = cfg != null ? Math.Max(0, Math.Min(100, cfg.GlassBlur)) : 85;
            int intVal = cfg != null ? Math.Max(0, Math.Min(100, cfg.GlassIntensity)) : 42;
            int opVal = cfg != null ? Math.Max(10, Math.Min(100, cfg.GlassOpacity)) : 32;
            int reflVal = cfg != null ? Math.Max(0, Math.Min(100, cfg.AeroReflection)) : 35;
            string style = LauncherConfig.ResolveBackdropMode(cfg);
            bool isMica = string.Equals(style, "Mica", StringComparison.OrdinalIgnoreCase);
            bool isSolid = string.Equals(style, "Solid", StringComparison.OrdinalIgnoreCase);
            bool isAero = string.Equals(style, "AeroGlass", StringComparison.OrdinalIgnoreCase);
            bool isAcrylic = string.Equals(style, "FrostedAcrylic", StringComparison.OrdinalIgnoreCase);

            double blurNorm = blurVal / 100.0;
            double intNorm = intVal / 100.0;
            double opNorm = opVal / 100.0;
            double reflNorm = (isMica || isSolid) ? 0.0 : (reflVal / 100.0);

            if (isSolid)
            {
                opNorm = Math.Max(opNorm, 0.92);
            }
            else if (isAcrylic)
            {
                opNorm = opNorm * 0.45;
            }
            else if (isMica)
            {
                opNorm = opNorm * 0.35;
            }
            else
            {
                // AeroGlass & GlassBlur: keep WPF tint veil clean so DWMSBT_TRANSIENTWINDOW / glass glow bleeds vividly
                opNorm = opNorm * 0.62;
            }
            byte glassAlpha = isMica
                ? ClampByte((int)Math.Round(opNorm * 255.0), 4, 120)
                : ClampByte((int)Math.Round(opNorm * 255.0), isSolid ? 235 : 14, 255);

            // Diagonal Aero glass reflection sheen brush (DWMBlurGlass AeroPeek-style diagonal ribbons)
            if (reflNorm > 0.01)
            {
                byte peak = ClampByte((int)Math.Round((IsDark ? 68.0 : 128.0) * reflNorm), 6, 155);
                byte soft = ClampByte((int)Math.Round(peak * 0.45), 3, 85);
                LinearGradientBrush streakBrush = new LinearGradientBrush
                {
                    StartPoint = new System.Windows.Point(0.0, 0.0),
                    EndPoint = new System.Windows.Point(0.88, 1.0)
                };
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, 255, 255, 255), 0.00));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(soft, 230, 244, 255), 0.14));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(peak, 255, 255, 255), 0.23));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, 255, 255, 255), 0.33));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(soft, 225, 240, 255), 0.47));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(peak, 255, 255, 255), 0.56));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, 255, 255, 255), 0.67));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb((byte)(soft / 2), 235, 246, 255), 0.82));
                streakBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, 255, 255, 255), 1.00));
                streakBrush.Freeze();
                res["LauncherAeroStreakBrush"] = streakBrush;
            }
            else
            {
                res["LauncherAeroStreakBrush"] = System.Windows.Media.Brushes.Transparent;
            }

            if (IsDark)
            {
                res["WindowFallbackBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(32, 32, 32));
                res["SurfaceBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(225, 36, 36, 36));
                byte baseR = isMica ? (byte)32 : ClampByte((int)Math.Round(18.0 + 18.0 * intNorm + 6.0 * blurNorm), 10, 56);
                byte baseG = isMica ? (byte)32 : ClampByte((int)Math.Round(22.0 + 18.0 * intNorm + 7.0 * blurNorm), 12, 60);
                byte baseB = isMica ? (byte)34 : ClampByte((int)Math.Round(28.0 + 20.0 * intNorm + 10.0 * blurNorm), 16, 72);
                if (isAero || reflVal > 0)
                {
                    byte topA = ClampByte((int)Math.Round(glassAlpha + 20.0 + 26.0 * intNorm), 22, 245);
                    byte midA = ClampByte((int)Math.Round(glassAlpha * 0.88), 10, 240);
                    byte botA = ClampByte(glassAlpha + 8, 16, 245);
                    LinearGradientBrush surf = new LinearGradientBrush
                    {
                        StartPoint = new System.Windows.Point(0, 0),
                        EndPoint = new System.Windows.Point(0, 1)
                    };
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(topA,
                        ClampByte(baseR + 24, 0, 255), ClampByte(baseG + 30, 0, 255), ClampByte(baseB + 42, 0, 255)), 0.0));
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(midA, baseR, baseG, baseB), 0.36));
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(botA, baseR, baseG, baseB), 1.0));
                    surf.Freeze();
                    res["LauncherSurfaceBg"] = surf;
                }
                else
                {
                    res["LauncherSurfaceBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(glassAlpha, baseR, baseG, baseB));
                }
                res["LauncherBorderBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                    isMica ? (byte)84 : ClampByte((int)Math.Round(96 + 65 * intNorm + 55 * reflNorm), 60, 225), 255, 255, 255));
                LinearGradientBrush rimDark = new LinearGradientBrush { StartPoint = new System.Windows.Point(0, 0), EndPoint = new System.Windows.Point(0, 1) };
                rimDark.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(ClampByte((int)Math.Round(70 + 85 * reflNorm + 30 * intNorm), 35, 195), 255, 255, 255), 0.0));
                rimDark.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(24, 210, 230, 255), 0.55));
                rimDark.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(36, 255, 255, 255), 1.0));
                rimDark.Freeze();
                res["LauncherInnerRimBrush"] = rimDark;
                res["LauncherNoteBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                    ClampByte((int)Math.Round(Math.Max(isMica ? 42 : 44, isMica ? glassAlpha * 1.4 : glassAlpha * 0.65)), 36, 200),
                    isMica ? (byte)24 : (byte)16, isMica ? (byte)24 : (byte)18, isMica ? (byte)26 : (byte)24));
                res["CardBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(230, 45, 45, 45));
                res["CardHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(245, 58, 58, 58));
                res["CardBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(195, 72, 72, 72));
                res["SubtleBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 54, 54, 54));
                res["SubtleHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(230, 70, 70, 70));
                res["InputBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(45, 45, 45));
                res["InputBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(78, 78, 78));
                res["KeycapBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(58, 58, 58));
                res["KeycapBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(86, 86, 86));
                res["SelectedBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(85, 255, 255, 255));
                res["TextPrimary"] = new SolidColorBrush(Colors.White);
                res["TextSecondary"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(205, 205, 205));
                res["TextMuted"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 148, 148));
                res["DividerBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(65, 255, 255, 255));
                res["SuccessBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(108, 203, 95));
                res["ScrollbarThumbBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(105, 255, 255, 255));
                res["ScrollbarThumbHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(165, 255, 255, 255));
                res["ScrollbarTrackHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, 255, 255, 255));
            }
            else
            {
                res["WindowFallbackBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(243, 243, 243));
                res["SurfaceBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(238, 249, 249, 249));
                byte baseR = isMica ? (byte)244 : ClampByte((int)Math.Round(236.0 + 18.0 * intNorm + 2.0 * blurNorm), 224, 255);
                byte baseG = isMica ? (byte)244 : ClampByte((int)Math.Round(240.0 + 14.0 * intNorm + 2.0 * blurNorm), 226, 255);
                byte baseB = isMica ? (byte)246 : ClampByte((int)Math.Round(246.0 + 9.0 * intNorm), 232, 255);
                if (isAero || reflVal > 0)
                {
                    byte topA = ClampByte((int)Math.Round(glassAlpha + 36.0 + 26.0 * intNorm), 36, 248);
                    byte midA = ClampByte((int)Math.Round(glassAlpha * 0.85), 14, 242);
                    byte botA = ClampByte(glassAlpha + 10, 20, 245);
                    LinearGradientBrush surf = new LinearGradientBrush
                    {
                        StartPoint = new System.Windows.Point(0, 0),
                        EndPoint = new System.Windows.Point(0, 1)
                    };
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(topA, 255, 255, 255), 0.0));
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(midA, baseR, baseG, baseB), 0.38));
                    surf.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(botA, baseR, baseG, baseB), 1.0));
                    surf.Freeze();
                    res["LauncherSurfaceBg"] = surf;
                }
                else
                {
                    res["LauncherSurfaceBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(glassAlpha, baseR, baseG, baseB));
                }
                res["LauncherBorderBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                    isMica ? (byte)64 : ClampByte((int)Math.Round(70 + 48 * intNorm + 40 * reflNorm), 42, 180), 0, 0, 0));
                LinearGradientBrush rimLight = new LinearGradientBrush { StartPoint = new System.Windows.Point(0, 0), EndPoint = new System.Windows.Point(0, 1) };
                rimLight.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(ClampByte((int)Math.Round(135 + 85 * reflNorm + 25 * intNorm), 85, 235), 255, 255, 255), 0.0));
                rimLight.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(65, 255, 255, 255), 0.55));
                rimLight.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(90, 255, 255, 255), 1.0));
                rimLight.Freeze();
                res["LauncherInnerRimBrush"] = rimLight;
                res["LauncherNoteBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(
                    ClampByte((int)Math.Round(Math.Max(isMica ? 64 : 68, isMica ? glassAlpha * 1.5 : glassAlpha * 0.72)), 52, 220), 255, 255, 255));
                res["CardBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(248, 255, 255, 255));
                res["CardHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 244, 244));
                res["CardBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(224, 224, 224));
                res["SubtleBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 245, 245));
                res["SubtleHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(234, 234, 234));
                res["InputBg"] = new SolidColorBrush(Colors.White);
                res["InputBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(204, 204, 204));
                res["KeycapBg"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 242, 242));
                res["KeycapBorder"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(208, 208, 208));
                res["SelectedBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(28, 0, 0, 0));
                res["TextPrimary"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(26, 26, 26));
                res["TextSecondary"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(90, 90, 90));
                res["TextMuted"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(122, 122, 122));
                res["DividerBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(36, 0, 0, 0));
                res["SuccessBrush"] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 123, 15));
                res["ScrollbarThumbBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(95, 0, 0, 0));
                res["ScrollbarThumbHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(155, 0, 0, 0));
                res["ScrollbarTrackHoverBg"] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(16, 0, 0, 0));
            }

            res["AccentBrush"] = new SolidColorBrush(AccentColor);
            res["AccentHoverBrush"] = new SolidColorBrush(Blend(AccentColor, IsDark ? Colors.Black : Colors.White, 0.14));
            res["AccentTextBrush"] = new SolidColorBrush(AccentTextColor);
            System.Windows.Media.Color iconCol = IsDark
                ? (lum < 0.52 ? Blend(AccentColor, Colors.White, 0.48) : AccentColor)
                : (lum > 0.55 ? Blend(AccentColor, Colors.Black, 0.25) : AccentColor);
            res["LauncherIconBrush"] = new SolidColorBrush(iconCol);
            if (_scrollBarStyle == null) _scrollBarStyle = CreateFluentScrollBarStyle();
            if (_sliderStyle == null) _sliderStyle = CreateFluentSliderStyle();
            res[typeof(System.Windows.Controls.Primitives.ScrollBar)] = _scrollBarStyle;
        }

        private static Style CreateFluentScrollBarStyle()
        {
            string repeatTpl = "<RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template>";
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ScrollBar'>" +
                "  <Setter Property='SnapsToDevicePixels' Value='True'/>" +
                "  <Setter Property='OverridesDefaultStyle' Value='True'/>" +
                "  <Setter Property='Background' Value='Transparent'/>" +
                "  <Style.Triggers>" +
                "    <Trigger Property='Orientation' Value='Vertical'>" +
                "      <Setter Property='Width' Value='10'/>" +
                "      <Setter Property='MinWidth' Value='10'/>" +
                "      <Setter Property='Height' Value='Auto'/>" +
                "      <Setter Property='Margin' Value='0,2,2,2'/>" +
                "      <Setter Property='Template'>" +
                "        <Setter.Value>" +
                "          <ControlTemplate TargetType='ScrollBar'>" +
                "            <Border x:Name='Bg' CornerRadius='5' Background='Transparent'>" +
                "              <Track x:Name='PART_Track' IsDirectionReversed='True' Focusable='False'>" +
                "                <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand' Focusable='False' IsTabStop='False'>" + repeatTpl + "</RepeatButton></Track.DecreaseRepeatButton>" +
                "                <Track.Thumb>" +
                "                  <Thumb x:Name='Thumb'>" +
                "                    <Thumb.Template><ControlTemplate TargetType='Thumb'>" +
                "                      <Border x:Name='Pill' CornerRadius='2' Margin='3,4' MinHeight='24' Background='{DynamicResource ScrollbarThumbBg}'/>" +
                "                      <ControlTemplate.Triggers>" +
                "                        <DataTrigger Binding='{Binding IsMouseOver, RelativeSource={RelativeSource AncestorType=ScrollBar}}' Value='True'>" +
                "                          <Setter TargetName='Pill' Property='Margin' Value='2,4'/>" +
                "                          <Setter TargetName='Pill' Property='CornerRadius' Value='3'/>" +
                "                          <Setter TargetName='Pill' Property='Background' Value='{DynamicResource ScrollbarThumbHoverBg}'/>" +
                "                        </DataTrigger>" +
                "                        <Trigger Property='IsDragging' Value='True'>" +
                "                          <Setter TargetName='Pill' Property='Margin' Value='2,4'/>" +
                "                          <Setter TargetName='Pill' Property='CornerRadius' Value='3'/>" +
                "                          <Setter TargetName='Pill' Property='Background' Value='{DynamicResource ScrollbarThumbHoverBg}'/>" +
                "                        </Trigger>" +
                "                      </ControlTemplate.Triggers>" +
                "                    </ControlTemplate></Thumb.Template>" +
                "                  </Thumb>" +
                "                </Track.Thumb>" +
                "                <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand' Focusable='False' IsTabStop='False'>" + repeatTpl + "</RepeatButton></Track.IncreaseRepeatButton>" +
                "              </Track>" +
                "            </Border>" +
                "            <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Bg' Property='Background' Value='{DynamicResource ScrollbarTrackHoverBg}'/></Trigger></ControlTemplate.Triggers>" +
                "          </ControlTemplate>" +
                "        </Setter.Value>" +
                "      </Setter>" +
                "    </Trigger>" +
                "    <Trigger Property='Orientation' Value='Horizontal'>" +
                "      <Setter Property='Height' Value='10'/>" +
                "      <Setter Property='MinHeight' Value='10'/>" +
                "      <Setter Property='Width' Value='Auto'/>" +
                "      <Setter Property='Margin' Value='2,0,2,2'/>" +
                "      <Setter Property='Template'>" +
                "        <Setter.Value>" +
                "          <ControlTemplate TargetType='ScrollBar'>" +
                "            <Border x:Name='Bg' CornerRadius='5' Background='Transparent'>" +
                "              <Track x:Name='PART_Track' IsDirectionReversed='False' Focusable='False'>" +
                "                <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageLeftCommand' Focusable='False' IsTabStop='False'>" + repeatTpl + "</RepeatButton></Track.DecreaseRepeatButton>" +
                "                <Track.Thumb>" +
                "                  <Thumb x:Name='Thumb'>" +
                "                    <Thumb.Template><ControlTemplate TargetType='Thumb'>" +
                "                      <Border x:Name='Pill' CornerRadius='2' Margin='4,3' MinWidth='24' Background='{DynamicResource ScrollbarThumbBg}'/>" +
                "                      <ControlTemplate.Triggers>" +
                "                        <DataTrigger Binding='{Binding IsMouseOver, RelativeSource={RelativeSource AncestorType=ScrollBar}}' Value='True'>" +
                "                          <Setter TargetName='Pill' Property='Margin' Value='4,2'/>" +
                "                          <Setter TargetName='Pill' Property='CornerRadius' Value='3'/>" +
                "                          <Setter TargetName='Pill' Property='Background' Value='{DynamicResource ScrollbarThumbHoverBg}'/>" +
                "                        </DataTrigger>" +
                "                        <Trigger Property='IsDragging' Value='True'>" +
                "                          <Setter TargetName='Pill' Property='Margin' Value='4,2'/>" +
                "                          <Setter TargetName='Pill' Property='CornerRadius' Value='3'/>" +
                "                          <Setter TargetName='Pill' Property='Background' Value='{DynamicResource ScrollbarThumbHoverBg}'/>" +
                "                        </Trigger>" +
                "                      </ControlTemplate.Triggers>" +
                "                    </ControlTemplate></Thumb.Template>" +
                "                  </Thumb>" +
                "                </Track.Thumb>" +
                "                <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageRightCommand' Focusable='False' IsTabStop='False'>" + repeatTpl + "</RepeatButton></Track.IncreaseRepeatButton>" +
                "              </Track>" +
                "            </Border>" +
                "            <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Bg' Property='Background' Value='{DynamicResource ScrollbarTrackHoverBg}'/></Trigger></ControlTemplate.Triggers>" +
                "          </ControlTemplate>" +
                "        </Setter.Value>" +
                "      </Setter>" +
                "    </Trigger>" +
                "  </Style.Triggers>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style CreateFluentSliderStyle()
        {
            if (_sliderStyle != null) return _sliderStyle;
            string rptTpl = "<RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Height='4' CornerRadius='2' Background='{TemplateBinding Background}'/></ControlTemplate></RepeatButton.Template>";
            _sliderStyle = (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>" +
                "  <Setter Property='Height' Value='24'/>" +
                "  <Setter Property='IsMoveToPointEnabled' Value='True'/>" +
                "  <Setter Property='SnapsToDevicePixels' Value='True'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Slider'>" +
                "        <Grid VerticalAlignment='Center'>" +
                "          <Border Height='4' CornerRadius='2' Background='{DynamicResource DividerBrush}' VerticalAlignment='Center'/>" +
                "          <Track x:Name='PART_Track'>" +
                "            <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Background='{DynamicResource AccentBrush}'>" + rptTpl + "</RepeatButton></Track.DecreaseRepeatButton>" +
                "            <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Background='Transparent'>" + rptTpl + "</RepeatButton></Track.IncreaseRepeatButton>" +
                "            <Track.Thumb>" +
                "              <Thumb>" +
                "                <Thumb.Template><ControlTemplate TargetType='Thumb'>" +
                "                  <Grid Width='16' Height='16'>" +
                "                    <Ellipse Fill='{DynamicResource CardBg}' Stroke='{DynamicResource CardBorder}' StrokeThickness='1'/>" +
                "                    <Ellipse x:Name='Inner' Width='8' Height='8' Fill='{DynamicResource AccentBrush}'/>" +
                "                  </Grid>" +
                "                  <ControlTemplate.Triggers>" +
                "                    <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Inner' Property='Width' Value='10'/><Setter TargetName='Inner' Property='Height' Value='10'/></Trigger>" +
                "                  </ControlTemplate.Triggers>" +
                "                </ControlTemplate></Thumb.Template>" +
                "              </Thumb>" +
                "            </Track.Thumb>" +
                "          </Track>" +
                "        </Grid>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
            return _sliderStyle;
        }

        private static Style _taskbarPillStyle;
        public static Style CreateTaskbarPillStyle()
        {
            if (_taskbarPillStyle != null) return _taskbarPillStyle;
            _taskbarPillStyle = (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "  <Setter Property='Background' Value='Transparent'/>" +
                "  <Setter Property='BorderBrush' Value='Transparent'/>" +
                "  <Setter Property='BorderThickness' Value='1'/>" +
                "  <Setter Property='Focusable' Value='False'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='6' Padding='{TemplateBinding Padding}'>" +
                "          <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsMouseOver' Value='True'>" +
                "            <Setter TargetName='Bd' Property='Background' Value='{DynamicResource SubtleHoverBg}'/>" +
                "            <Setter TargetName='Bd' Property='BorderBrush' Value='{DynamicResource CardBorder}'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
            return _taskbarPillStyle;
        }

        public static void ApplyLauncherBackdrop(Window w, Panel fallbackPanel, LauncherConfig cfg)
        {
            IntPtr hwnd = new WindowInteropHelper(w).Handle;
            if (hwnd == IntPtr.Zero) return;

            int dark = IsDark ? 1 : 0;
            Native.DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));

            int corner = 2; // DWMWCP_ROUND
            Native.DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));

            string style = LauncherConfig.ResolveBackdropMode(cfg);
            int blurVal = cfg != null ? Math.Max(0, Math.Min(100, cfg.GlassBlur)) : 70;
            int intVal = cfg != null ? Math.Max(0, Math.Min(100, cfg.GlassIntensity)) : 55;
            int opVal = cfg != null ? Math.Max(10, Math.Min(100, cfg.GlassOpacity)) : 72;

            Native.MARGINS margins = new Native.MARGINS { L = -1, R = -1, T = -1, B = -1 };
            Native.DwmExtendFrameIntoClientArea(hwnd, ref margins);

            if (string.Equals(style, "Mica", StringComparison.OrdinalIgnoreCase))
            {
                Native.SetAccentPolicy(hwnd, 0, 0, 0);
                int mica = 2; // DWMSBT_MAINWINDOW
                Native.DwmSetWindowAttribute(hwnd, 38, ref mica, sizeof(int));
            }
            else if (string.Equals(style, "Solid", StringComparison.OrdinalIgnoreCase) || blurVal <= 0)
            {
                int none = 0; // DWMSBT_NONE -> pure unblurred crystal clear glass when blurVal == 0, or opaque matte for Solid
                Native.DwmSetWindowAttribute(hwnd, 38, ref none, sizeof(int));
                Native.SetAccentPolicy(hwnd, 0 /* ACCENT_DISABLED */, 0, 0);
            }
            else if (string.Equals(style, "FrostedAcrylic", StringComparison.OrdinalIgnoreCase))
            {
                int none = 0;
                Native.DwmSetWindowAttribute(hwnd, 38, ref none, sizeof(int));
                double opScale = (opVal / 100.0) * 0.58 + (blurVal / 100.0) * 0.16;
                byte a = ClampByte((int)Math.Round(opScale * 210.0), 10, 220);
                byte rgb = IsDark ? ClampByte((int)Math.Round(34 - 20 * (intVal / 100.0)), 10, 48)
                                  : ClampByte((int)Math.Round(236 + 18 * (intVal / 100.0)), 222, 255);
                uint gradColor = ((uint)a << 24) | ((uint)rgb << 16) | ((uint)rgb << 8) | rgb;
                Native.SetAccentPolicy(hwnd, 4 /* ACCENT_ENABLE_ACRYLICBLURBEHIND */, 2, gradColor);
            }
            else
            {
                // AeroGlass / GlassBlur: avoid broken Win11 SWCA(3) black-crush; use DWMSBT_TRANSIENTWINDOW deep Gaussian blur for >35% blur and light crystal SWCA(4) below that
                if (blurVal > 35)
                {
                    Native.SetAccentPolicy(hwnd, 0, 0, 0);
                    int transient = 3; // DWMSBT_TRANSIENTWINDOW (vivid 25px+ GPU blur, active even when inactive during live preview)
                    Native.DwmSetWindowAttribute(hwnd, 38, ref transient, sizeof(int));
                }
                else
                {
                    int none = 0;
                    Native.DwmSetWindowAttribute(hwnd, 38, ref none, sizeof(int));
                    byte a = ClampByte((int)Math.Round((blurVal / 35.0) * 14.0 + 2.0), 2, 18);
                    byte r = IsDark ? (byte)22 : (byte)245;
                    byte g = IsDark ? (byte)26 : (byte)248;
                    byte b = IsDark ? (byte)34 : (byte)255;
                    uint gradColor = ((uint)a << 24) | ((uint)b << 16) | ((uint)g << 8) | r;
                    Native.SetAccentPolicy(hwnd, 4 /* ACCENT_ENABLE_ACRYLICBLURBEHIND */, 2, gradColor);
                }
            }

            w.Background = System.Windows.Media.Brushes.Transparent;
            if (fallbackPanel != null) fallbackPanel.Background = System.Windows.Media.Brushes.Transparent;
            HwndSource hs = HwndSource.FromHwnd(hwnd);
            if (hs != null && hs.CompositionTarget != null)
            {
                hs.CompositionTarget.BackgroundColor = Colors.Transparent;
            }
        }

        public static void ApplyBackdrop(Window w, Panel fallbackPanel, bool acrylic)
        {
            IntPtr hwnd = new WindowInteropHelper(w).Handle;
            if (hwnd == IntPtr.Zero) return;

            int dark = IsDark ? 1 : 0;
            Native.DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));

            int corner = 2; // DWMWCP_ROUND
            Native.DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));

            int backdrop = acrylic ? 3 : 2; // Acrylic or Mica
            int hr = Native.DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int));
            if (hr == 0)
            {
                w.Background = System.Windows.Media.Brushes.Transparent;
                if (fallbackPanel != null) fallbackPanel.Background = System.Windows.Media.Brushes.Transparent;
                HwndSource hs = HwndSource.FromHwnd(hwnd);
                if (hs != null && hs.CompositionTarget != null)
                {
                    hs.CompositionTarget.BackgroundColor = Colors.Transparent;
                }
            }
            else
            {
                System.Windows.Media.Brush fb = (System.Windows.Media.Brush)Application.Current.Resources["WindowFallbackBg"];
                w.Background = fb;
                if (fallbackPanel != null) fallbackPanel.Background = fb;
                HwndSource hs = HwndSource.FromHwnd(hwnd);
                if (hs != null && hs.CompositionTarget != null)
                {
                    hs.CompositionTarget.BackgroundColor = IsDark ? System.Windows.Media.Color.FromRgb(32, 32, 32) : System.Windows.Media.Color.FromRgb(243, 243, 243);
                }
            }
        }

        public static Style CreateButtonStyle(bool primary)
        {
            string bg = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource SubtleBg}";
            string hv = primary ? "{DynamicResource AccentHoverBrush}" : "{DynamicResource SubtleHoverBg}";
            string fg = primary ? "{DynamicResource AccentTextBrush}" : "{DynamicResource TextPrimary}";
            string bd = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource CardBorder}";

            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "  <Setter Property='Background' Value='" + bg + "'/>" +
                "  <Setter Property='Foreground' Value='" + fg + "'/>" +
                "  <Setter Property='BorderBrush' Value='" + bd + "'/>" +
                "  <Setter Property='BorderThickness' Value='1'/>" +
                "  <Setter Property='Padding' Value='12,6'/>" +
                "  <Setter Property='HorizontalContentAlignment' Value='Center'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}'>" +
                "          <ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Bd' Property='Background' Value='" + hv + "'/></Trigger></ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        public static Style CreateToggleStyle()
        {
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='CheckBox'>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='CheckBox'>" +
                "        <Grid Width='42' Height='22' Background='Transparent'>" +
                "          <Border x:Name='Track' CornerRadius='11' BorderThickness='1' Background='{DynamicResource SubtleBg}' BorderBrush='{DynamicResource TextMuted}'/>" +
                "          <Ellipse x:Name='Thumb' Width='12' Height='12' HorizontalAlignment='Left' VerticalAlignment='Center' Margin='5,0,0,0' Fill='{DynamicResource TextSecondary}'/>" +
                "        </Grid>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsChecked' Value='True'>" +
                "            <Setter TargetName='Track' Property='Background' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Track' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Thumb' Property='HorizontalAlignment' Value='Right'/>" +
                "            <Setter TargetName='Thumb' Property='Margin' Value='0,0,5,0'/>" +
                "            <Setter TargetName='Thumb' Property='Fill' Value='{DynamicResource AccentTextBrush}'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        public static Style CreateTextBoxStyle(bool multiline)
        {
            string pad = multiline ? "9,7" : "10,6";
            string align = multiline ? "Stretch" : "Center";
            string vscroll = multiline ? "Auto" : "Hidden";
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='TextBox'>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='CaretBrush' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='BorderThickness' Value='1,1,1,1.5'/>" +
                "  <Setter Property='Padding' Value='" + pad + "'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='TextBox'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'>" +
                "          <ScrollViewer x:Name='PART_ContentHost' Margin='2,0' VerticalAlignment='" + align + "' VerticalScrollBarVisibility='" + vscroll + "'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Bd' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/></Trigger></ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        public static Style CreateTextBoxStyle()
        {
            return CreateTextBoxStyle(false);
        }

        public static Style CreateComboStyle()
        {
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ComboBox'>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='ItemContainerStyle'>" +
                "    <Setter.Value>" +
                "      <Style TargetType='ComboBoxItem'>" +
                "        <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "        <Setter Property='Background' Value='Transparent'/>" +
                "        <Setter Property='Padding' Value='10,6'/>" +
                "        <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBoxItem'>" +
                "          <Border x:Name='Bd' CornerRadius='4' Margin='3,1' Padding='{TemplateBinding Padding}' Background='{TemplateBinding Background}'><ContentPresenter/></Border>" +
                "          <ControlTemplate.Triggers><Trigger Property='IsHighlighted' Value='True'><Setter TargetName='Bd' Property='Background' Value='{DynamicResource SubtleHoverBg}'/></Trigger></ControlTemplate.Triggers>" +
                "        </ControlTemplate></Setter.Value></Setter>" +
                "      </Style>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='ComboBox'>" +
                "        <Grid>" +
                "          <ToggleButton Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>" +
                "            <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>" +
                "              <Border x:Name='Bd' CornerRadius='5' Background='{DynamicResource InputBg}' BorderBrush='{DynamicResource InputBorder}' BorderThickness='1' Padding='10,6'>" +
                "                <Grid><Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>" +
                "                  <Path Grid.Column='1' Data='M 0,0 L 4,4 L 8,0' Stroke='{DynamicResource TextSecondary}' StrokeThickness='1.5' VerticalAlignment='Center' Margin='8,0,0,0'/>" +
                "                </Grid>" +
                "              </Border>" +
                "              <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Bd' Property='Background' Value='{DynamicResource SubtleHoverBg}'/></Trigger></ControlTemplate.Triggers>" +
                "            </ControlTemplate></ToggleButton.Template>" +
                "          </ToggleButton>" +
                "          <ContentPresenter IsHitTestVisible='False' Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}' Margin='10,6,28,6' VerticalAlignment='Center' HorizontalAlignment='Left'/>" +
                "          <Popup Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}' AllowsTransparency='True' Focusable='False' PopupAnimation='Slide'>" +
                "            <Border MinWidth='{TemplateBinding ActualWidth}' MaxHeight='220' Margin='0,2,0,0' CornerRadius='6' BorderThickness='1' Background='{DynamicResource InputBg}' BorderBrush='{DynamicResource CardBorder}' Padding='2,4'>" +
                "              <ScrollViewer VerticalScrollBarVisibility='Auto'><StackPanel IsItemsHost='True'/></ScrollViewer>" +
                "            </Border>" +
                "          </Popup>" +
                "        </Grid>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        private static bool ReadIsDarkMode()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AppsUseLightTheme");
                        if (v != null) return Convert.ToInt32(v) == 0;
                    }
                }
            }
            catch { }
            return false;
        }

        private static System.Windows.Media.Color ReadAccentColor(bool isDark)
        {
            System.Windows.Media.Color baseColor = System.Windows.Media.Color.FromRgb(0, 120, 212);
            bool found = false;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AccentColor");
                        if (v != null)
                        {
                            uint abgr = unchecked((uint)Convert.ToInt32(v));
                            baseColor = System.Windows.Media.Color.FromRgb((byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
                            found = true;
                        }
                    }
                }
            }
            catch { }

            if (!found)
            {
                try
                {
                    uint argb;
                    bool op;
                    if (Native.DwmGetColorizationColor(out argb, out op) == 0)
                    {
                        baseColor = System.Windows.Media.Color.FromRgb((byte)((argb >> 16) & 0xFF), (byte)((argb >> 8) & 0xFF), (byte)(argb & 0xFF));
                        found = true;
                    }
                }
                catch { }
            }
            if (!found) baseColor = SystemParameters.WindowGlassColor;

            if (isDark)
            {
                double lum = (0.299 * baseColor.R + 0.587 * baseColor.G + 0.114 * baseColor.B) / 255.0;
                if (lum < 0.52) baseColor = Blend(baseColor, Colors.White, 0.38);
            }
            return baseColor;
        }

        private static System.Windows.Media.Color Blend(System.Windows.Media.Color a, System.Windows.Media.Color b, double t)
        {
            return System.Windows.Media.Color.FromRgb(
                (byte)Math.Max(0, Math.Min(255, a.R + (b.R - a.R) * t)),
                (byte)Math.Max(0, Math.Min(255, a.G + (b.G - a.G) * t)),
                (byte)Math.Max(0, Math.Min(255, a.B + (b.B - a.B) * t)));
        }
    }

    internal sealed class QuickActionSpec
    {
        public readonly string Id;
        public readonly string Label;
        public readonly string Glyph;
        public readonly string Command;
        public QuickActionSpec(string id, string label, string glyph, string command)
        {
            Id = id;
            Label = label;
            Glyph = glyph;
            Command = command;
        }
    }

    internal static class QuickActionCatalog
    {
        public static readonly QuickActionSpec[] Builtins = new QuickActionSpec[]
        {
            new QuickActionSpec("Lock", "Lock PC", "\uE72E", ""),
            new QuickActionSpec("DisplayOff", "Turn Off Display", "\uE7F4", ""),
            new QuickActionSpec("Sleep", "Sleep PC", "\uE708", ""),
            new QuickActionSpec("TaskManager", "Task Manager", "\uE9D9", "taskmgr.exe"),
            new QuickActionSpec("Settings", "Windows Settings", "\uE713", "ms-settings:"),
            new QuickActionSpec("Terminal", "Terminal", "\uE756", "wt.exe"),
            new QuickActionSpec("Explorer", "File Explorer", "\uEC50", "explorer.exe"),
            new QuickActionSpec("Screenshot", "Snipping Tool", "\uE722", "ms-screenclip:"),
            new QuickActionSpec("ControlPanel", "Control Panel", "\uE913", "control.exe"),
            new QuickActionSpec("RunDialog", "Run Dialog", "\uE756", "explorer.exe shell:::{2559a1f3-21d7-11d4-bdaf-00c04f60b9f0}"),
            new QuickActionSpec("EmptyRecycleBin", "Empty Recycle Bin", "\uE74D", ""),
            new QuickActionSpec("Restart", "Restart PC", "\uE777", ""),
            new QuickActionSpec("Shutdown", "Shut Down", "\uE7E8", ""),
            new QuickActionSpec("SignOut", "Sign Out", "\uE77B", "")
        };

        public static QuickActionSpec Resolve(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            string t = token.Trim();
            int pipe = t.IndexOf('|');
            if (pipe >= 0)
            {
                string label = t.Substring(0, pipe).Trim();
                string cmd = t.Substring(pipe + 1).Trim();
                if (string.IsNullOrEmpty(cmd)) return null;
                if (string.IsNullOrEmpty(label)) label = cmd;
                return new QuickActionSpec(t, label, "\uE756", cmd);
            }
            for (int i = 0; i < Builtins.Length; i++)
            {
                if (string.Equals(Builtins[i].Id, t, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Builtins[i].Label, t, StringComparison.OrdinalIgnoreCase))
                {
                    return Builtins[i];
                }
            }
            string shortLabel = System.IO.Path.GetFileNameWithoutExtension(t);
            if (string.IsNullOrEmpty(shortLabel)) shortLabel = t;
            return new QuickActionSpec(t, shortLabel, "\uE71D", t);
        }

        public static void Execute(QuickActionSpec spec)
        {
            if (spec == null) return;
            string id = spec.Id ?? "";
            try
            {
                if (string.Equals(id, "Lock", StringComparison.OrdinalIgnoreCase))
                {
                    Native.LockWorkStation();
                }
                else if (string.Equals(id, "DisplayOff", StringComparison.OrdinalIgnoreCase))
                {
                    Native.PostMessage(Native.HWND_BROADCAST, Native.WM_SYSCOMMAND, new IntPtr(Native.SC_MONITORPOWER), new IntPtr(2));
                }
                else if (string.Equals(id, "Sleep", StringComparison.OrdinalIgnoreCase))
                {
                    if (!Native.SetSuspendState(false, false, false))
                    {
                        Process.Start(new ProcessStartInfo { FileName = "rundll32.exe", Arguments = "powrprof.dll,SetSuspendState 0,1,0", UseShellExecute = true });
                    }
                }
                else if (string.Equals(id, "EmptyRecycleBin", StringComparison.OrdinalIgnoreCase))
                {
                    Native.SHEmptyRecycleBin(IntPtr.Zero, null, 0);
                }
                else if (string.Equals(id, "Restart", StringComparison.OrdinalIgnoreCase))
                {
                    if (MessageBox.Show("Restart Windows now?", "Confirm Restart", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = "shutdown.exe", Arguments = "/r /t 0", UseShellExecute = true });
                    }
                }
                else if (string.Equals(id, "Shutdown", StringComparison.OrdinalIgnoreCase))
                {
                    if (MessageBox.Show("Shut down Windows now?", "Confirm Shut Down", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = "shutdown.exe", Arguments = "/s /t 0", UseShellExecute = true });
                    }
                }
                else if (string.Equals(id, "SignOut", StringComparison.OrdinalIgnoreCase))
                {
                    if (MessageBox.Show("Sign out of your Windows session now?", "Confirm Sign Out", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo { FileName = "shutdown.exe", Arguments = "/l", UseShellExecute = true });
                    }
                }
                else if (!string.IsNullOrEmpty(spec.Command))
                {
                    SystemProviders.LaunchTarget(spec.Command);
                }
            }
            catch { }
        }
    }

    internal static class UpdateManager
    {
        public const string VersionUrl = "https://raw.githubusercontent.com/ilickft/windows-tweaks/main/VERSION";
        public const string UpdateScriptUrl = "https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1";
        public static volatile string CachedLatestVersion;
        public static volatile bool CachedUpdateAvailable;

        public static bool TryCheckLatest(out string latestVersion, out bool updateAvailable, out string error)
        {
            latestVersion = "";
            updateAvailable = false;
            error = "";
            try
            {
                try { System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072 | System.Net.SecurityProtocolType.Tls; } catch { }
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    wc.Headers.Add("User-Agent", "windows-tweaks-launcher/" + LauncherConfig.AppVersion);
                    string raw = wc.DownloadString(VersionUrl + "?cb=" + DateTime.UtcNow.Ticks).Trim();
                    string clean = raw.TrimStart('v', 'V');
                    Version remoteV = new Version(clean);
                    Version localV = new Version(LauncherConfig.AppVersion);
                    latestVersion = clean;
                    updateAvailable = remoteV > localV;
                    CachedLatestVersion = clean;
                    CachedUpdateAvailable = updateAvailable;
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static string NormalizeTarget(string target)
        {
            if (string.Equals(target, "launcher", StringComparison.OrdinalIgnoreCase)) return "launcher";
            if (string.Equals(target, "shortcuts", StringComparison.OrdinalIgnoreCase)) return "shortcuts";
            if (string.Equals(target, "workspace", StringComparison.OrdinalIgnoreCase)) return "workspace";
            return "all";
        }

        public static string FindLocalUpdateScript()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string parent = System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, ".."));
                string[] candidates = new string[]
                {
                    System.IO.Path.Combine(baseDir, "update.ps1"),
                    System.IO.Path.Combine(System.IO.Path.Combine(parent, "scripts"), "update.ps1"),
                    System.IO.Path.Combine(parent, "update.ps1"),
                    System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.Combine(parent, "..")), "update.ps1")
                };
                for (int i = 0; i < candidates.Length; i++)
                {
                    if (File.Exists(candidates[i])) return candidates[i];
                }
            }
            catch { }
            return null;
        }

        public static void LaunchUpdater(string target)
        {
            string t = NormalizeTarget(target);
            string localUpd = FindLocalUpdateScript();
            string inner;
            if (!string.IsNullOrEmpty(localUpd))
            {
                inner = "& '" + localUpd.Replace("'", "''") + "' -Tweak " + t;
            }
            else
            {
                inner = "[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12; " +
                        "$c = (Invoke-WebRequest -Uri '" + UpdateScriptUrl + "' -UseBasicParsing).Content; " +
                        "& ([scriptblock]::Create($c)) -Tweak " + t;
            }
            string psCmd = inner + "; Write-Host ''; Read-Host 'Press Enter to close'";
            Process.Start(new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -Command \"" + psCmd.Replace("\"", "\\\"") + "\"",
                UseShellExecute = true
            });
        }
    }

    internal sealed class WidgetPanelHost
    {
        private readonly Border _container;
        private readonly StackPanel _body;
        private TextBlock _clockTime;
        private TextBlock _clockDate;
        private TextBlock _cpuText;
        private TextBlock _ramText;
        private TextBox _noteBox;
        private TextBlock _notePlaceholder;
        private TextBlock _noteStatus;
        private Action<string, bool> _onNoteChanged;
        private bool _suppressNoteEvents;
        private string _kind = "None";

        private ulong _prevIdle, _prevKern, _prevUser;

        public WidgetPanelHost(bool isLeft)
        {
            _container = new Border
            {
                Width = 235,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Stretch,
                Background = System.Windows.Media.Brushes.Transparent,
                Visibility = Visibility.Collapsed
            };

            _body = new StackPanel();
            _container.Child = _body;
        }

        public Border View { get { return _container; } }

        public string CurrentNoteText()
        {
            return _noteBox != null ? (_noteBox.Text ?? "") : null;
        }

        public void SetNoteSaved(bool saved)
        {
            if (_noteStatus == null) return;
            _noteStatus.Text = saved ? "Saved" : "Saving...";
            _noteStatus.SetResourceReference(TextBlock.ForegroundProperty, saved ? "SuccessBrush" : "TextMuted");
        }

        public bool OwnsElement(DependencyObject d)
        {
            if (_noteBox == null || d == null) return false;
            DependencyObject cur = d;
            while (cur != null)
            {
                if (object.ReferenceEquals(cur, _noteBox)) return true;
                DependencyObject parent = null;
                if (cur is Visual) parent = VisualTreeHelper.GetParent(cur);
                if (parent == null) parent = LogicalTreeHelper.GetParent(cur);
                cur = parent;
            }
            return false;
        }

        public void Configure(string kind, LauncherConfig cfg, Action closeLauncher, Action<string, bool> onNoteChanged)
        {
            _kind = kind ?? "None";
            _body.Children.Clear();
            _clockTime = null;
            _clockDate = null;
            _cpuText = null;
            _ramText = null;
            _noteBox = null;
            _notePlaceholder = null;
            _noteStatus = null;
            _onNoteChanged = onNoteChanged;

            if (string.Equals(_kind, "None", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(_kind))
            {
                _container.Visibility = Visibility.Collapsed;
                return;
            }

            _container.Visibility = Visibility.Visible;
            if (_kind == "Clock")
            {
                AddHeader("Clock", "\uE823");
                _clockTime = new TextBlock { FontSize = 26, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 2) };
                _clockTime.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
                _clockDate = new TextBlock { FontSize = 12 };
                _clockDate.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
                _body.Children.Add(_clockTime);
                _body.Children.Add(_clockDate);
            }
            else if (_kind == "SystemStats")
            {
                AddHeader("System", "\uE9D9");
                _cpuText = new TextBlock { FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 4) };
                _cpuText.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
                _ramText = new TextBlock { FontSize = 13 };
                _ramText.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
                _body.Children.Add(_cpuText);
                _body.Children.Add(_ramText);
            }
            else if (_kind == "QuickActions")
            {
                AddHeader("Quick Actions", "\uE713");
                List<string> actions = cfg.QuickActions != null && cfg.QuickActions.Count > 0
                    ? cfg.QuickActions
                    : new List<string> { "Lock", "DisplayOff", "TaskManager", "Settings" };
                for (int i = 0; i < actions.Count; i++)
                {
                    QuickActionSpec spec = QuickActionCatalog.Resolve(actions[i]);
                    if (spec == null) continue;
                    QuickActionSpec captured = spec;
                    AddQuickBtn(captured.Label, captured.Glyph, delegate
                    {
                        closeLauncher();
                        QuickActionCatalog.Execute(captured);
                    });
                }
            }
            else if (_kind == "PinnedApps")
            {
                AddHeader("Pinned", "\uE718");
                for (int i = 0; i < cfg.PinnedApps.Count; i++)
                {
                    AddPinnedQuickBtn(cfg.PinnedApps[i], closeLauncher);
                }
            }
            else if (_kind == "Note")
            {
                Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
                TextBlock ic = new TextBlock { Text = "\uE70B", FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 7, 0) };
                ic.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                TextBlock tb = new TextBlock { Text = "Notes", FontSize = 12, FontWeight = FontWeights.SemiBold };
                tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
                sp.Children.Add(ic);
                sp.Children.Add(tb);
                Grid.SetColumn(sp, 0);
                hdr.Children.Add(sp);

                _noteStatus = new TextBlock { Text = "Saved", FontSize = 10.5, VerticalAlignment = VerticalAlignment.Center };
                _noteStatus.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                Grid.SetColumn(_noteStatus, 1);
                hdr.Children.Add(_noteStatus);
                _body.Children.Add(hdr);

                Grid noteWrap = new Grid { Margin = new Thickness(0, 2, 0, 0) };
                _noteBox = new TextBox
                {
                    Style = WinTheme.CreateTextBoxStyle(true),
                    AcceptsReturn = true,
                    TextWrapping = TextWrapping.Wrap,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    MinHeight = 124,
                    MaxHeight = 250,
                    FontSize = 12.5,
                    VerticalContentAlignment = VerticalAlignment.Top
                };
                _noteBox.SetResourceReference(TextBox.BackgroundProperty, "LauncherNoteBg");
                _notePlaceholder = new TextBlock
                {
                    Text = "Write quick notes here...",
                    FontSize = 12.5,
                    Margin = new Thickness(12, 8, 12, 8),
                    IsHitTestVisible = false,
                    VerticalAlignment = VerticalAlignment.Top
                };
                _notePlaceholder.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");

                _suppressNoteEvents = true;
                _noteBox.Text = cfg.CustomNote ?? "";
                _suppressNoteEvents = false;
                _notePlaceholder.Visibility = string.IsNullOrEmpty(_noteBox.Text) ? Visibility.Visible : Visibility.Collapsed;

                _noteBox.TextChanged += delegate
                {
                    _notePlaceholder.Visibility = string.IsNullOrEmpty(_noteBox.Text) ? Visibility.Visible : Visibility.Collapsed;
                    if (_suppressNoteEvents) return;
                    SetNoteSaved(false);
                    if (_onNoteChanged != null) _onNoteChanged(_noteBox.Text ?? "", false);
                };
                _noteBox.LostKeyboardFocus += delegate
                {
                    if (_onNoteChanged != null) _onNoteChanged(_noteBox.Text ?? "", true);
                };

                noteWrap.Children.Add(_noteBox);
                noteWrap.Children.Add(_notePlaceholder);
                _body.Children.Add(noteWrap);
            }
            UpdateTick();
        }

        public void UpdateTick()
        {
            if (_container.Visibility != Visibility.Visible) return;
            if (_clockTime != null)
            {
                DateTime now = DateTime.Now;
                _clockTime.Text = now.ToString("HH:mm:ss");
                _clockDate.Text = now.ToString("ddd, MMM d");
            }
            if (_cpuText != null)
            {
                _cpuText.Text = string.Format("CPU: {0:0}%", SampleCpuPercent());
                Native.MEMORYSTATUSEX mem = new Native.MEMORYSTATUSEX();
                mem.dwLength = (uint)Marshal.SizeOf(typeof(Native.MEMORYSTATUSEX));
                if (Native.GlobalMemoryStatusEx(ref mem))
                {
                    double usedGb = (mem.ullTotalPhys - mem.ullAvailPhys) / (1024.0 * 1024.0 * 1024.0);
                    double totGb = mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                    _ramText.Text = string.Format("RAM: {0:0.0} / {1:0.0} GB ({2}%)", usedGb, totGb, mem.dwMemoryLoad);
                }
            }
        }

        private double SampleCpuPercent()
        {
            Native.FILETIME ftIdle, ftKern, ftUser;
            if (!Native.GetSystemTimes(out ftIdle, out ftKern, out ftUser)) return 0;
            ulong idle = ((ulong)ftIdle.dwHighDateTime << 32) | ftIdle.dwLowDateTime;
            ulong kern = ((ulong)ftKern.dwHighDateTime << 32) | ftKern.dwLowDateTime;
            ulong user = ((ulong)ftUser.dwHighDateTime << 32) | ftUser.dwLowDateTime;

            ulong dIdle = idle - _prevIdle;
            ulong dSys = (kern - _prevKern) + (user - _prevUser);
            _prevIdle = idle; _prevKern = kern; _prevUser = user;
            if (dSys == 0) return 0;
            double cpu = (double)(dSys - dIdle) * 100.0 / (double)dSys;
            return Math.Max(0, Math.Min(100, cpu));
        }

        private void AddHeader(string title, string glyph)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            TextBlock ic = new TextBlock { Text = glyph, FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 7, 0) };
            ic.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            TextBlock tb = new TextBlock { Text = title, FontSize = 12, FontWeight = FontWeights.SemiBold };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            sp.Children.Add(ic);
            sp.Children.Add(tb);
            _body.Children.Add(sp);
        }

        private void AddPinnedQuickBtn(string appTarget, Action closeLauncher)
        {
            if (string.IsNullOrWhiteSpace(appTarget)) return;
            string label = System.IO.Path.GetFileNameWithoutExtension(appTarget);
            if (string.IsNullOrEmpty(label)) label = appTarget;
            AddQuickBtn(label, "\uE71D", delegate { closeLauncher(); SystemProviders.LaunchTarget(appTarget); });
        }

        private void AddQuickBtn(string text, string glyph, Action onClick)
        {
            Button b = new Button { Style = WinTheme.CreateButtonStyle(false), HorizontalContentAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 5), Padding = new Thickness(10, 6, 10, 6) };
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock ic = new TextBlock { Text = glyph, FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            ic.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            TextBlock tb = new TextBlock { Text = text, FontSize = 12.5 };
            sp.Children.Add(ic);
            sp.Children.Add(tb);
            b.Content = sp;
            b.Click += delegate { onClick(); };
            _body.Children.Add(b);
        }

        private static void SafeStart(string file, string args)
        {
            try { Process.Start(new ProcessStartInfo { FileName = file, Arguments = args, UseShellExecute = true }); }
            catch { }
        }
    }

    internal static class NativeHostsManager
    {
        public sealed class HostTarget
        {
            public readonly string ExeName;
            public readonly string FullPath;
            public readonly string BakPath;
            public readonly string AclBackupName;
            public HostTarget(string exeName, string fullPath, string aclBackupName)
            {
                ExeName = exeName;
                FullPath = fullPath;
                BakPath = fullPath + ".bak";
                AclBackupName = aclBackupName;
            }
        }

        public const string DefaultIfeoSubKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options";
        public const string MarkerSubKeyName = "WindowsTweaksDisabled";

        public static readonly string[] TargetExeNames = new string[]
        {
            "SearchHost.exe",
            "StartMenuExperienceHost.exe"
        };

        public static string DefaultSystemAppsDir()
        {
            return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
        }

        public static HostTarget[] DiscoverTargets()
        {
            return DiscoverTargets(DefaultSystemAppsDir(), true);
        }

        public static HostTarget[] DiscoverTargets(string systemAppsDir, bool includeRunningProcesses)
        {
            List<HostTarget> list = new List<HostTarget>();
            HashSet<string> seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> nameCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            Action<string> tryAdd = delegate(string candidate)
            {
                if (string.IsNullOrWhiteSpace(candidate)) return;
                string full;
                try { full = System.IO.Path.GetFullPath(candidate); }
                catch { return; }
                if (full.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                {
                    full = full.Substring(0, full.Length - 4);
                }
                if (!File.Exists(full) && !File.Exists(full + ".bak")) return;
                if (!seenPaths.Add(full)) return;

                string exeName = System.IO.Path.GetFileName(full);
                int count;
                nameCounts.TryGetValue(exeName, out count);
                nameCounts[exeName] = count + 1;
                string baseName = System.IO.Path.GetFileNameWithoutExtension(exeName);
                string aclName = count == 0 ? (baseName + ".acl") : (baseName + "_" + (count + 1) + ".acl");
                list.Add(new HostTarget(exeName, full, aclName));
            };

            if (!string.IsNullOrEmpty(systemAppsDir) && Directory.Exists(systemAppsDir))
            {
                List<string> searchDirs = new List<string>();
                searchDirs.Add(systemAppsDir);
                try
                {
                    string[] subDirs = Directory.GetDirectories(systemAppsDir);
                    Array.Sort(subDirs, StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < subDirs.Length; i++) searchDirs.Add(subDirs[i]);
                }
                catch { }

                for (int d = 0; d < searchDirs.Count; d++)
                {
                    for (int e = 0; e < TargetExeNames.Length; e++)
                    {
                        string exePath = System.IO.Path.Combine(searchDirs[d], TargetExeNames[e]);
                        tryAdd(exePath);
                    }
                }
            }

            if (includeRunningProcesses)
            {
                int curSession = Process.GetCurrentProcess().SessionId;
                for (int e = 0; e < TargetExeNames.Length; e++)
                {
                    string procName = System.IO.Path.GetFileNameWithoutExtension(TargetExeNames[e]);
                    Process[] procs = Process.GetProcessesByName(procName);
                    for (int j = 0; j < procs.Length; j++)
                    {
                        Process p = procs[j];
                        try
                        {
                            if (p.SessionId != curSession) continue;
                            string exePath = Native.GetProcessExePath((uint)p.Id);
                            tryAdd(exePath);
                        }
                        catch { }
                        finally
                        {
                            try { p.Dispose(); } catch { }
                        }
                    }
                }
            }

            return list.ToArray();
        }

        public static string BackupDir()
        {
            return System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "windows-tweaks",
                "native-hosts-backup");
        }

        public static bool IsAdministrator()
        {
            try
            {
                WindowsPrincipal p = new WindowsPrincipal(WindowsIdentity.GetCurrent());
                return p.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        public static bool IsDisabled()
        {
            return IsDisabledInState(DiscoverTargets(DefaultSystemAppsDir(), false), Registry.LocalMachine, DefaultIfeoSubKey);
        }

        public static bool IsDisabledInState(HostTarget[] targets, RegistryKey ifeoRoot, string ifeoSubKey)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                HostTarget t = targets[i];
                if (File.Exists(t.BakPath) && !File.Exists(t.FullPath)) return true;
                if (ifeoRoot != null)
                {
                    try
                    {
                        using (RegistryKey k = ifeoRoot.OpenSubKey(ifeoSubKey + "\\" + t.ExeName + "\\" + MarkerSubKeyName, false))
                        {
                            if (k != null) return true;
                        }
                    }
                    catch { }
                }
            }
            for (int e = 0; e < TargetExeNames.Length && ifeoRoot != null; e++)
            {
                try
                {
                    using (RegistryKey k = ifeoRoot.OpenSubKey(ifeoSubKey + "\\" + TargetExeNames[e] + "\\" + MarkerSubKeyName, false))
                    {
                        if (k != null) return true;
                    }
                }
                catch { }
            }
            return false;
        }

        private static int RunSystemTool(string exeName, string args)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), exeName);
            psi.Arguments = args;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;
            using (Process p = Process.Start(psi))
            {
                p.StandardOutput.ReadToEnd();
                p.StandardError.ReadToEnd();
                p.WaitForExit();
                return p.ExitCode;
            }
        }

        private static void CleanupLegacyIfeo(RegistryKey root, string ifeoSubKey, HostTarget[] targets)
        {
            if (root == null) return;
            for (int i = 0; i < targets.Length; i++)
            {
                HostTarget t = targets[i];
                string exeRel = ifeoSubKey + "\\" + t.ExeName;
                bool deleteExeKey = false;
                try
                {
                    using (RegistryKey exeKey = root.OpenSubKey(exeRel, true))
                    {
                        if (exeKey == null) continue;
                        exeKey.DeleteSubKeyTree(MarkerSubKeyName, false);
                        if (exeKey.SubKeyCount == 0)
                        {
                            string[] valNames = exeKey.GetValueNames();
                            bool onlyUseFilter = valNames.Length == 0 ||
                                (valNames.Length == 1 && string.Equals(valNames[0], "UseFilter", StringComparison.OrdinalIgnoreCase));
                            if (onlyUseFilter)
                            {
                                exeKey.DeleteValue("UseFilter", false);
                                if (exeKey.ValueCount == 0) deleteExeKey = true;
                            }
                        }
                    }
                    if (deleteExeKey)
                    {
                        using (RegistryKey ifeo = root.OpenSubKey(ifeoSubKey, true))
                        {
                            if (ifeo != null) ifeo.DeleteSubKey(t.ExeName, false);
                        }
                    }
                }
                catch { }
            }
        }

        public static void Disable(HostTarget[] targets, string backupDir, RegistryKey ifeoRoot, string ifeoSubKey, bool isSystemApps)
        {
            if (!IsAdministrator() && isSystemApps)
            {
                throw new UnauthorizedAccessException("Administrator privileges required.");
            }

            CleanupLegacyIfeo(ifeoRoot, ifeoSubKey, targets);
            if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);

            for (int i = 0; i < targets.Length; i++)
            {
                HostTarget t = targets[i];
                if (!File.Exists(t.FullPath) && File.Exists(t.BakPath)) continue;
                if (!File.Exists(t.FullPath)) continue;

                string aclFile = System.IO.Path.Combine(backupDir, t.AclBackupName);
                if (!File.Exists(aclFile))
                {
                    RunSystemTool("icacls.exe", "\"" + t.FullPath + "\" /save \"" + aclFile + "\" /Q");
                }

                if (isSystemApps)
                {
                    int rcOwn = RunSystemTool("takeown.exe", "/f \"" + t.FullPath + "\" /a");
                    int rcGrant = RunSystemTool("icacls.exe", "\"" + t.FullPath + "\" /grant *S-1-5-32-544:(F) /Q");
                    if (rcOwn != 0 && rcGrant != 0)
                    {
                        throw new UnauthorizedAccessException("Failed to grant administrator permissions on " + t.ExeName);
                    }
                }

                // Kill and rename immediately in a retry loop so Explorer cannot relock/respawn between steps
                bool moved = false;
                for (int attempt = 0; attempt < 6 && !moved; attempt++)
                {
                    KillSingleTarget(t);
                    try
                    {
                        if (File.Exists(t.BakPath) && File.Exists(t.FullPath))
                        {
                            File.Delete(t.BakPath);
                        }
                        if (File.Exists(t.FullPath))
                        {
                            File.Move(t.FullPath, t.BakPath);
                        }
                        moved = !File.Exists(t.FullPath) && File.Exists(t.BakPath);
                    }
                    catch
                    {
                        Thread.Sleep(60);
                    }
                }

                if (!moved && File.Exists(t.FullPath))
                {
                    throw new IOException("Could not rename locked binary: " + t.FullPath);
                }
            }
        }

        public static void Enable(HostTarget[] targets, string backupDir, RegistryKey ifeoRoot, string ifeoSubKey, bool isSystemApps)
        {
            if (!IsAdministrator() && isSystemApps)
            {
                throw new UnauthorizedAccessException("Administrator privileges required.");
            }

            CleanupLegacyIfeo(ifeoRoot, ifeoSubKey, targets);

            for (int i = 0; i < targets.Length; i++)
            {
                HostTarget t = targets[i];
                if (File.Exists(t.BakPath))
                {
                    if (!File.Exists(t.FullPath))
                    {
                        File.Move(t.BakPath, t.FullPath);
                    }
                    else
                    {
                        try { File.Delete(t.BakPath); } catch { }
                    }
                }

                if (File.Exists(t.FullPath) && isSystemApps)
                {
                    string aclFile = System.IO.Path.Combine(backupDir, t.AclBackupName);
                    string parentDir = System.IO.Path.GetDirectoryName(t.FullPath);
                    if (File.Exists(aclFile) && !string.IsNullOrEmpty(parentDir))
                    {
                        int rcRestore = RunSystemTool("icacls.exe", "\"" + parentDir + "\" /restore \"" + aclFile + "\" /Q");
                        if (rcRestore != 0)
                        {
                            RestoreFallbackAcls(t.FullPath);
                        }
                        try { File.Delete(aclFile); } catch { }
                    }
                    else
                    {
                        RestoreFallbackAcls(t.FullPath);
                    }
                    RunSystemTool("icacls.exe", "\"" + t.FullPath + "\" /setowner \"NT SERVICE\\TrustedInstaller\" /Q");
                }
            }

            try
            {
                if (Directory.Exists(backupDir) && Directory.GetFiles(backupDir).Length == 0)
                {
                    Directory.Delete(backupDir, false);
                }
            }
            catch { }
        }

        private static void RestoreFallbackAcls(string fullPath)
        {
            RunSystemTool("icacls.exe", "\"" + fullPath + "\" /inheritance:d /Q");
            RunSystemTool("icacls.exe", "\"" + fullPath + "\" /grant \"NT SERVICE\\TrustedInstaller:(F)\" *S-1-5-32-544:(RX) *S-1-5-18:(RX) *S-1-5-32-545:(RX) *S-1-15-2-1:(RX) *S-1-15-2-2:(RX) /Q");
            RunSystemTool("icacls.exe", "\"" + fullPath + "\" /remove:g *S-1-5-32-544 /Q");
            RunSystemTool("icacls.exe", "\"" + fullPath + "\" /grant *S-1-5-32-544:(RX) /Q");
        }

        private static void KillSingleTarget(HostTarget t)
        {
            int curSession = Process.GetCurrentProcess().SessionId;
            string procName = System.IO.Path.GetFileNameWithoutExtension(t.ExeName);
            Process[] procs = Process.GetProcessesByName(procName);
            for (int j = 0; j < procs.Length; j++)
            {
                Process p = procs[j];
                try
                {
                    if (p.SessionId != curSession) continue;
                    string exePath = Native.GetProcessExePath((uint)p.Id);
                    if (string.IsNullOrEmpty(exePath) || string.Equals(exePath, t.FullPath, StringComparison.OrdinalIgnoreCase))
                    {
                        p.Kill();
                        p.WaitForExit(350);
                    }
                }
                catch { }
                finally
                {
                    try { p.Dispose(); } catch { }
                }
            }
        }

        public static bool RunElevatedCommand(string arg)
        {
            if (IsAdministrator())
            {
                try
                {
                    HostTarget[] targets = DiscoverTargets();
                    if (arg == "--disable-native-hosts") Disable(targets, BackupDir(), Registry.LocalMachine, DefaultIfeoSubKey, true);
                    else if (arg == "--enable-native-hosts") Enable(targets, BackupDir(), Registry.LocalMachine, DefaultIfeoSubKey, true);
                    return true;
                }
                catch { return false; }
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Assembly.GetExecutingAssembly().Location;
                psi.Arguments = arg;
                psi.Verb = "runas";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return false;
                    p.WaitForExit();
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }
    }

    internal static class GpuPreferenceManager
    {
        private const string RegPath = @"Software\Microsoft\DirectX\UserGpuPreferences";

        public static void Sync(bool preferDedicated)
        {
            try
            {
                string exe = Assembly.GetExecutingAssembly().Location;
                if (string.IsNullOrEmpty(exe)) return;
                exe = System.IO.Path.GetFullPath(exe);
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RegPath))
                {
                    if (k == null) return;
                    if (preferDedicated)
                        k.SetValue(exe, "GpuPreference=2;", RegistryValueKind.String);
                    else
                        k.DeleteValue(exe, false);
                }
            }
            catch { }
        }
    }

    internal static class AdminTaskManager
    {
        public const string TaskName = "WindowsTweaksLauncher";

        public static bool IsAdminTaskInstalled()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Schedule\TaskCache\Tree\" + TaskName))
                {
                    return k != null;
                }
            }
            catch { return false; }
        }

        public static string BuildCreateTaskArgs(string exePath, string cfgPath)
        {
            string tr = "\\\"" + exePath + "\\\" --daemon \\\"" + cfgPath + "\\\"";
            return "/Create /F /TN \"" + TaskName + "\" /TR \"" + tr + "\" /SC ONLOGON /RL HIGHEST";
        }

        private static bool RunSchtasks(string args)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return false;
                    p.WaitForExit(8000);
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static void InstallAdminTask(string cfgPath)
        {
            if (!NativeHostsManager.IsAdministrator()) throw new UnauthorizedAccessException("Administrator required.");
            string exe = System.IO.Path.GetFullPath(Assembly.GetExecutingAssembly().Location);
            string resolvedCfg = string.IsNullOrEmpty(cfgPath) ? LauncherConfig.DefaultConfigPath() : System.IO.Path.GetFullPath(cfgPath);
            if (!RunSchtasks(BuildCreateTaskArgs(exe, resolvedCfg)))
            {
                throw new InvalidOperationException("Failed to register elevated logon task.");
            }
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (k != null) k.DeleteValue(TaskName, false);
                }
            }
            catch { }
        }

        public static void RemoveAdminTask()
        {
            if (!NativeHostsManager.IsAdministrator()) throw new UnauthorizedAccessException("Administrator required.");
            RunSchtasks("/Delete /TN \"" + TaskName + "\" /F");
        }

        public static bool RunElevatedAction(string flag, string cfgPath)
        {
            if (NativeHostsManager.IsAdministrator())
            {
                try
                {
                    if (flag == "--install-admin-task") InstallAdminTask(cfgPath);
                    else if (flag == "--remove-admin-task") RemoveAdminTask();
                    else if (flag == "--enable-taskbar-admin")
                    {
                        InstallAdminTask(cfgPath);
                        LauncherConfig c = LauncherConfig.LoadOrSeed(cfgPath);
                        c.RunElevated = true;
                        c.ReplaceTaskbarStartButton = true;
                        LauncherConfig.Save(cfgPath, c);
                    }
                    return true;
                }
                catch { return false; }
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Assembly.GetExecutingAssembly().Location;
                psi.Arguments = string.IsNullOrEmpty(cfgPath) ? flag : (flag + " \"" + cfgPath + "\"");
                psi.Verb = "runas";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return false;
                    p.WaitForExit();
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static bool TryRunInstalledTaskNow()
        {
            return RunSchtasks("/Run /TN \"" + TaskName + "\"");
        }
    }

    internal static class StartButtonTracker
    {
        private static volatile Native.RECT[] _trayRects = new Native.RECT[0];
        private static volatile Native.RECT[] _startRects = new Native.RECT[0];
        private static readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private static volatile bool _stopping;
        private static int _started;

        public static void EnsureStarted()
        {
            if (Interlocked.CompareExchange(ref _started, 1, 0) != 0) return;
            Thread t = new Thread(delegate()
            {
                while (!_stopping)
                {
                    try { RefreshNow(); } catch { }
                    _wake.WaitOne();
                }
            });
            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        public static void RequestRefresh()
        {
            EnsureStarted();
            try { _wake.Set(); } catch { }
        }

        public static void Shutdown()
        {
            _stopping = true;
            try { _wake.Set(); } catch { }
        }

        public static void SetCustomRectsForTest(Native.RECT[] trays, Native.RECT[] starts)
        {
            _trayRects = trays ?? new Native.RECT[0];
            _startRects = starts ?? new Native.RECT[0];
        }

        public static bool IsInTray(Native.POINT pt)
        {
            return PointInAnyRect(pt, _trayRects);
        }

        public static bool IsOnStartButton(Native.POINT pt)
        {
            return PointInAnyRect(pt, _startRects);
        }

        public static bool PointInAnyRect(Native.POINT pt, Native.RECT[] rects)
        {
            Native.RECT[] snap = rects;
            if (snap == null) return false;
            for (int i = 0; i < snap.Length; i++)
            {
                Native.RECT r = snap[i];
                if (pt.x >= r.Left && pt.x <= r.Right && pt.y >= r.Top && pt.y <= r.Bottom)
                {
                    return true;
                }
            }
            return false;
        }

        private static void RefreshNow()
        {
            List<IntPtr> trays = new List<IntPtr>();
            IntPtr mainTray = Native.FindWindow("Shell_TrayWnd", null);
            if (mainTray != IntPtr.Zero) trays.Add(mainTray);

            IntPtr sec = IntPtr.Zero;
            while (true)
            {
                sec = Native.FindWindowEx(IntPtr.Zero, sec, "Shell_SecondaryTrayWnd", null);
                if (sec == IntPtr.Zero) break;
                trays.Add(sec);
            }

            List<Native.RECT> tRects = new List<Native.RECT>();
            List<Native.RECT> sRects = new List<Native.RECT>();
            for (int i = 0; i < trays.Count; i++)
            {
                IntPtr tray = trays[i];
                Native.RECT tr;
                if (Native.GetWindowRect(tray, out tr) && tr.Right > tr.Left && tr.Bottom > tr.Top)
                {
                    tRects.Add(tr);
                }

                Native.RECT sr;
                if (TryGetStartRect(tray, out sr))
                {
                    sRects.Add(sr);
                }
            }
            _trayRects = tRects.ToArray();
            _startRects = sRects.ToArray();
        }

        private static bool TryGetStartRect(IntPtr tray, out Native.RECT rect)
        {
            rect = new Native.RECT();
            try
            {
                AutomationElement root = AutomationElement.FromHandle(tray);
                if (root != null)
                {
                    System.Windows.Automation.Condition cond = new OrCondition(
                        new PropertyCondition(AutomationElement.AutomationIdProperty, "StartButton"),
                        new PropertyCondition(AutomationElement.NameProperty, "Start"));
                    AutomationElement el = root.FindFirst(TreeScope.Descendants, cond);
                    if (el != null)
                    {
                        Rect r = el.Current.BoundingRectangle;
                        if (r.Width > 0 && r.Height > 0 && !double.IsNaN(r.Left) && !double.IsInfinity(r.Width))
                        {
                            rect = new Native.RECT
                            {
                                Left = (int)Math.Floor(r.Left),
                                Top = (int)Math.Floor(r.Top),
                                Right = (int)Math.Ceiling(r.Right),
                                Bottom = (int)Math.Ceiling(r.Bottom)
                            };
                            return true;
                        }
                    }
                }
            }
            catch { }

            try
            {
                IntPtr startWnd = Native.FindWindowEx(tray, IntPtr.Zero, "Start", null);
                if (startWnd != IntPtr.Zero && Native.GetWindowRect(startWnd, out rect) && rect.Right > rect.Left && rect.Bottom > rect.Top)
                {
                    return true;
                }
            }
            catch { }
            return false;
        }
    }

    internal sealed class LauncherSettingsWindow : Window
    {
        private readonly string _configPath;
        private readonly LauncherConfig _cfg;
        private readonly Action<LauncherConfig> _onPreview;
        private readonly Action<LauncherConfig> _onShowPreview;
        private readonly Action _onSaved;

        private Grid _rootGrid;
        private CheckBox _replaceStartChk;
        private CheckBox _minWinChk;
        private CheckBox _otherDeskChk;
        private CheckBox _calcChk;
        private CheckBox _shellChk;
        private CheckBox _webChk;
        private CheckBox _settingsSearchChk;
        private CheckBox _animChk;
        private CheckBox _startupChk;
        private CheckBox _disableNativeHostsChk;
        private CheckBox _gpuChk;
        private CheckBox _taskbarRowChk;
        private CheckBox _taskbarStartChk;
        private CheckBox _adminChk;
        private CheckBox _autoUpdateChk;
        private ComboBox _posCombo;
        private ComboBox _backdropCombo;
        private StackPanel _customBasePanel;
        private ComboBox _customBaseCombo;
        private Border _blurCard;
        private Border _intensityCard;
        private Border _opacityCard;
        private Border _reflectionCard;
        private Slider _blurSlider;
        private Slider _intensitySlider;
        private Slider _opacitySlider;
        private Slider _reflectionSlider;
        private ComboBox _leftWidgetCombo;
        private ComboBox _rightWidgetCombo;
        private TextBox _quickActionsBox;
        private readonly Dictionary<string, CheckBox> _quickActionChecks = new Dictionary<string, CheckBox>(StringComparer.OrdinalIgnoreCase);
        private bool _suppressQuickSync;
        private TextBox _pinnedBox;
        private TextBox _noteBox;
        private ComboBox _updateTargetCombo;
        private TextBlock _updateStatusTxt;
        private bool _suppressSync;
        private bool _saved;

        public LauncherSettingsWindow(string configPath, LauncherConfig cfg, Action<LauncherConfig> onPreview, Action<LauncherConfig> onShowPreview, Action onSaved)
        {
            _configPath = configPath;
            _cfg = cfg;
            _onPreview = onPreview;
            _onShowPreview = onShowPreview;
            _onSaved = onSaved;

            Title = "Windows Tweaks - Launcher Settings";
            Width = 620;
            Height = 640;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new System.Windows.Media.FontFamily("Segoe UI Variable Text, Segoe UI");

            BuildUi();
            SourceInitialized += delegate
            {
                WinTheme.ApplyBackdrop(this, _rootGrid, false);
                SystemEvents.UserPreferenceChanged += OnSettingsThemeChanged;
            };
            Closed += delegate
            {
                SystemEvents.UserPreferenceChanged -= OnSettingsThemeChanged;
                if (!_saved && _onPreview != null) _onPreview(null);
            };
        }

        private void OnSettingsThemeChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    WinTheme.Refresh(Application.Current.Resources, BuildWorkingCopy());
                    WinTheme.ApplyBackdrop(this, _rootGrid, false);
                }));
            }
        }

        private void BuildUi()
        {
            _rootGrid = new Grid { Margin = new Thickness(24, 18, 24, 18) };
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ScrollViewer sc = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 0, 6, 0) };
            sc.Content = stack;
            Grid.SetRow(sc, 0);
            _rootGrid.Children.Add(sc);

            BitmapSource memchoArt = CosmicLauncherWindow.LoadEmbeddedPng("OshiNoKo.memcho.png");
            if (memchoArt != null) Icon = memchoArt;

            Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            if (memchoArt != null)
            {
                System.Windows.Controls.Image artImg = new System.Windows.Controls.Image
                {
                    Source = memchoArt,
                    Height = 68,
                    Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 12, 0),
                    IsHitTestVisible = false
                };
                RenderOptions.SetBitmapScalingMode(artImg, BitmapScalingMode.HighQuality);
                Grid.SetColumn(artImg, 0);
                hdr.Children.Add(artImg);
            }
            StackPanel hdrText = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBlock title = new TextBlock { Text = "COSMIC Launcher Settings", FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            title.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock sub = new TextBlock { Text = "Customize Start Menu replacement, open-window shortcuts, and optional left/right widgets.", FontSize = 12, TextWrapping = TextWrapping.Wrap };
            sub.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            hdrText.Children.Add(title);
            hdrText.Children.Add(sub);
            Grid.SetColumn(hdrText, 1);
            hdr.Children.Add(hdrText);
            stack.Children.Add(hdr);

            _replaceStartChk = AddToggleCard(stack, "Replace Windows Start Menu (Win key tap)", "Opens COSMIC Launcher when pressing Win alone while preserving Win+E, Win+1..9, etc.", _cfg.ReplaceStartMenu);
            _minWinChk = AddToggleCard(stack, "Include minimized windows in Ctrl+1..9 list", "Keep minimized apps numbered and switchable when launcher opens.", _cfg.IncludeMinimized);
            _otherDeskChk = AddToggleCard(stack, "Include windows on other Virtual Desktops", "Shows windows from all virtual desktops and switches desktops when activated.", _cfg.IncludeOtherDesktops);
            _animChk = AddToggleCard(stack, "Animate desktop switch", "Uses Windows 11 slide transition when jumping to a window on another desktop.", _cfg.AnimateDesktopSwitch);
            _calcChk = AddToggleCard(stack, "Inline calculator (=expr or math)", "Evaluate math expressions directly in the search bar (Enter copies result).", _cfg.EnableCalculator);
            _shellChk = AddToggleCard(stack, "Shell command prefix (> cmd)", "Run PowerShell commands directly using '>' prefix.", _cfg.EnableShellPrefix);
            _webChk = AddToggleCard(stack, "Web search prefix (? query)", "Search the web in your default browser using '?' prefix.", _cfg.EnableWebSearchPrefix);
            _settingsSearchChk = AddToggleCard(stack, "Browse Windows Settings in search", "Show matching Windows Settings pages (e.g. wifi, display, bluetooth, updates) directly in results.", _cfg.EnableSettingsSearch);
            _taskbarRowChk = AddToggleCard(stack, "Show pinned taskbar apps bar above search", "Displays your pinned Windows 11 taskbar apps as a horizontal strip above the search bar.", _cfg.ShowTaskbarPinnedRow);
            _taskbarRowChk.Checked += delegate { if (!_suppressSync) EmitPreview(); };
            _taskbarRowChk.Unchecked += delegate { if (!_suppressSync) EmitPreview(); };
            _taskbarStartChk = AddToggleCard(stack, "Act as Taskbar Windows Start button", "Left-clicking the Windows Start icon on your taskbar opens COSMIC Launcher (right-click Win+X stays intact).", _cfg.ReplaceTaskbarStartButton);
            _adminChk = AddToggleCard(stack, "Run Launcher as Administrator (works over Admin windows)", "Runs via an elevated logon task so Win key & taskbar Start button work even over Task Manager and Admin apps (requires UAC).", AdminTaskManager.IsAdminTaskInstalled() || NativeHostsManager.IsAdministrator() || _cfg.RunElevated);
            _taskbarStartChk.Checked += delegate
            {
                if (_suppressSync || _adminChk.IsChecked == true || NativeHostsManager.IsAdministrator()) return;
                MessageBoxResult rAdmin = MessageBox.Show(
                    this,
                    "Enable Administrator mode too?\n\n" +
                    "With Admin mode enabled, BOTH the Win key and clicking the Taskbar Windows button will still open COSMIC Launcher even when elevated/Admin windows (Task Manager, Admin Terminal, etc.) are focused.\n\n" +
                    "Click Yes to allow Admin UAC setup on save, or No to replace standard windows only.",
                    "Enable Admin Mode for Windows Button?",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (rAdmin == MessageBoxResult.Yes)
                {
                    _adminChk.IsChecked = true;
                }
            };
            _startupChk = AddToggleCard(stack, "Run Launcher at Windows logon", "Starts hidden at 0% idle CPU so the Win key opens it instantly.", IsStartupInstalled());
            _gpuChk = AddToggleCard(stack, "Prefer dedicated GPU (High performance)", "Sets Windows Graphics High Performance (GpuPreference=2) so DWM & Aero glass shaders render on your discrete GPU.", _cfg.PreferDedicatedGpu);
            _autoUpdateChk = AddToggleCard(stack, "Check for updates on startup", "Checks GitHub once asynchronously on daemon start (0% idle CPU).", _cfg.AutoCheckUpdates);
            _disableNativeHostsChk = AddToggleCard(stack, "Kill & disable SearchHost & StartMenuExperienceHost (Admin)", "Backs up ACLs, kills both, and renames both .exe files to .bak so Windows cannot respawn them; restores on uninstall.", NativeHostsManager.IsDisabled());
            _startupChk.Checked += delegate
            {
                if (_disableNativeHostsChk.IsChecked == true) return;
                MessageBoxResult r = MessageBox.Show(
                    this,
                    "Also kill and disable Windows' SearchHost.exe and StartMenuExperienceHost.exe?\n\n" +
                    "- Requires Administrator (UAC) approval on save.\n" +
                    "- Saves original permissions, kills both processes, and renames both .exe files to .bak so Windows stops respawning them.\n" +
                    "- Restores original names, ACLs, and TrustedInstaller ownership on disable or uninstall.",
                    "Disable Native Start & Search Hosts?",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (r == MessageBoxResult.Yes)
                {
                    _disableNativeHostsChk.IsChecked = true;
                }
            };
            _startupChk.Unchecked += delegate
            {
                if (_disableNativeHostsChk.IsChecked == true)
                {
                    _disableNativeHostsChk.IsChecked = false;
                }
            };

            AddSectionLabel(stack, "Placement");
            _posCombo = new ComboBox { Style = WinTheme.CreateComboStyle(), Margin = new Thickness(0, 0, 0, 12) };
            _posCombo.Items.Add("Top");
            _posCombo.Items.Add("Center");
            _posCombo.SelectedItem = _cfg.Position == "Center" ? "Center" : "Top";
            _posCombo.SelectionChanged += delegate { if (!_suppressSync) EmitPreview(); };
            stack.Children.Add(_posCombo);

            AddSectionLabel(stack, "Backdrop & Aero Crystal Glass");
            _backdropCombo = new ComboBox { Style = WinTheme.CreateComboStyle(), Margin = new Thickness(0, 0, 0, 8) };
            string[] backdropOpts = new string[] { "AeroGlass", "GlassBlur", "FrostedAcrylic", "Mica", "Solid", "Custom" };
            for (int i = 0; i < backdropOpts.Length; i++) _backdropCombo.Items.Add(backdropOpts[i]);
            string initialPreset = Array.IndexOf(backdropOpts, _cfg.BackdropStyle) >= 0 ? _cfg.BackdropStyle : "AeroGlass";

            _customBasePanel = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
            TextBlock baseLbl = new TextBlock { Text = "Base Effect (for Custom preset)", FontSize = 11.5, Margin = new Thickness(0, 0, 0, 4) };
            baseLbl.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            _customBaseCombo = new ComboBox { Style = WinTheme.CreateComboStyle() };
            string[] baseOpts = new string[] { "AeroGlass", "GlassBlur", "FrostedAcrylic", "Mica", "Solid" };
            for (int i = 0; i < baseOpts.Length; i++) _customBaseCombo.Items.Add(baseOpts[i]);
            string initialBase = string.Equals(initialPreset, "Custom", StringComparison.OrdinalIgnoreCase)
                ? LauncherConfig.NormalizeBaseBackdrop(_cfg.CustomBackdropBase)
                : LauncherConfig.NormalizeBaseBackdrop(initialPreset);
            _customBaseCombo.SelectedItem = initialBase;
            _customBasePanel.Children.Add(baseLbl);
            _customBasePanel.Children.Add(_customBaseCombo);

            _suppressSync = true;
            _backdropCombo.SelectedItem = initialPreset;
            stack.Children.Add(_backdropCombo);
            stack.Children.Add(_customBasePanel);

            _blurSlider = AddSliderCard(stack, "Blur (0 = clear crystal)", 0, 100, _cfg.GlassBlur, out _blurCard);
            _intensitySlider = AddSliderCard(stack, "Intensity (frost & glow)", 0, 100, _cfg.GlassIntensity, out _intensityCard);
            _opacitySlider = AddSliderCard(stack, "Opacity", 10, 100, _cfg.GlassOpacity, out _opacityCard);
            _reflectionSlider = AddSliderCard(stack, "Aero reflection (gloss streaks)", 0, 100, _cfg.AeroReflection, out _reflectionCard);
            UpdateBackdropControlsVisibility();
            _suppressSync = false;

            _backdropCombo.SelectionChanged += OnPresetChanged;
            _customBaseCombo.SelectionChanged += delegate
            {
                if (_suppressSync) return;
                UpdateBackdropControlsVisibility();
                EmitPreview();
            };
            AttachBackdropSlider(_blurSlider);
            AttachBackdropSlider(_intensitySlider);
            AttachBackdropSlider(_opacitySlider);
            AttachBackdropSlider(_reflectionSlider);

            AddSectionLabel(stack, "Side Widgets (Off by default)");
            Grid wg = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            wg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            wg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            wg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            string[] widgetOpts = new string[] { "None", "Clock", "SystemStats", "QuickActions", "PinnedApps", "Note" };
            StackPanel lp = new StackPanel();
            AddSectionLabel(lp, "Left Widget");
            _leftWidgetCombo = new ComboBox { Style = WinTheme.CreateComboStyle() };
            for (int i = 0; i < widgetOpts.Length; i++) _leftWidgetCombo.Items.Add(widgetOpts[i]);
            _leftWidgetCombo.SelectedItem = Array.IndexOf(widgetOpts, _cfg.LeftWidget) >= 0 ? _cfg.LeftWidget : "None";
            _leftWidgetCombo.SelectionChanged += delegate { if (!_suppressSync) EmitPreview(); };
            lp.Children.Add(_leftWidgetCombo);
            Grid.SetColumn(lp, 0);

            StackPanel rp = new StackPanel();
            AddSectionLabel(rp, "Right Widget");
            _rightWidgetCombo = new ComboBox { Style = WinTheme.CreateComboStyle() };
            for (int i = 0; i < widgetOpts.Length; i++) _rightWidgetCombo.Items.Add(widgetOpts[i]);
            _rightWidgetCombo.SelectedItem = Array.IndexOf(widgetOpts, _cfg.RightWidget) >= 0 ? _cfg.RightWidget : "None";
            _rightWidgetCombo.SelectionChanged += delegate { if (!_suppressSync) EmitPreview(); };
            rp.Children.Add(_rightWidgetCombo);
            Grid.SetColumn(rp, 2);

            wg.Children.Add(lp);
            wg.Children.Add(rp);
            stack.Children.Add(wg);

            AddSectionLabel(stack, "Custom Quick Actions (for QuickActions widget)");
            Border qaCard = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 12) };
            qaCard.SetResourceReference(Border.BackgroundProperty, "CardBg");
            qaCard.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            StackPanel qaStack = new StackPanel();
            WrapPanel qaWrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 8) };
            _quickActionChecks.Clear();
            for (int i = 0; i < QuickActionCatalog.Builtins.Length; i++)
            {
                QuickActionSpec spc = QuickActionCatalog.Builtins[i];
                CheckBox chk = new CheckBox
                {
                    Content = spc.Label,
                    Margin = new Thickness(0, 0, 14, 6),
                    FontSize = 12
                };
                chk.SetResourceReference(CheckBox.ForegroundProperty, "TextPrimary");
                string capturedId = spc.Id;
                chk.Checked += delegate { if (!_suppressQuickSync) OnQuickCheckChanged(capturedId, true); };
                chk.Unchecked += delegate { if (!_suppressQuickSync) OnQuickCheckChanged(capturedId, false); };
                _quickActionChecks[spc.Id] = chk;
                qaWrap.Children.Add(chk);
            }
            qaStack.Children.Add(qaWrap);
            TextBlock qaHint = new TextBlock { Text = "Tokens or custom 'Label|Command' entries (comma-separated):", FontSize = 11.5, Margin = new Thickness(0, 0, 0, 4) };
            qaHint.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            qaStack.Children.Add(qaHint);
            List<string> initQa = _cfg.QuickActions != null && _cfg.QuickActions.Count > 0
                ? _cfg.QuickActions
                : new List<string> { "Lock", "DisplayOff", "TaskManager", "Settings" };
            _quickActionsBox = new TextBox { Text = string.Join(", ", initQa.ToArray()), Style = WinTheme.CreateTextBoxStyle() };
            SyncQuickChecksFromText(_quickActionsBox.Text);
            _quickActionsBox.TextChanged += delegate
            {
                if (_suppressQuickSync) return;
                SyncQuickChecksFromText(_quickActionsBox.Text);
                if (!_suppressSync) EmitPreview();
            };
            qaStack.Children.Add(_quickActionsBox);
            qaCard.Child = qaStack;
            stack.Children.Add(qaCard);

            AddSectionLabel(stack, "Pinned Apps Widget Items (comma-separated)");
            _pinnedBox = new TextBox { Text = string.Join(", ", _cfg.PinnedApps.ToArray()), Style = WinTheme.CreateTextBoxStyle(), Margin = new Thickness(0, 0, 0, 12) };
            stack.Children.Add(_pinnedBox);

            AddSectionLabel(stack, "Notes Widget Text");
            _noteBox = new TextBox { Text = _cfg.CustomNote ?? "", Style = WinTheme.CreateTextBoxStyle(true), AcceptsReturn = true, Height = 84, TextWrapping = TextWrapping.Wrap, VerticalContentAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 0, 12) };
            stack.Children.Add(_noteBox);

            AddSectionLabel(stack, "Updates");
            Border updCard = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(0, 0, 0, 8) };
            updCard.SetResourceReference(Border.BackgroundProperty, "CardBg");
            updCard.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            Grid updGrid = new Grid();
            updGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            updGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid updTop = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            updTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            updTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock verLbl = new TextBlock { Text = "Installed: v" + LauncherConfig.AppVersion, FontSize = 12.5, FontWeight = FontWeights.SemiBold };
            verLbl.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            Grid.SetColumn(verLbl, 0);
            string initUpdMsg = !string.IsNullOrEmpty(UpdateManager.CachedLatestVersion)
                ? (UpdateManager.CachedUpdateAvailable ? "Update available: v" + UpdateManager.CachedLatestVersion : "Up to date (v" + UpdateManager.CachedLatestVersion + ")")
                : "Check GitHub for newest build";
            _updateStatusTxt = new TextBlock { Text = initUpdMsg, FontSize = 12 };
            _updateStatusTxt.SetResourceReference(TextBlock.ForegroundProperty, UpdateManager.CachedUpdateAvailable ? "AccentBrush" : "TextMuted");
            Grid.SetColumn(_updateStatusTxt, 1);
            updTop.Children.Add(verLbl);
            updTop.Children.Add(_updateStatusTxt);
            Grid.SetRow(updTop, 0);
            updGrid.Children.Add(updTop);

            Grid updRow = new Grid();
            updRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            updRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            updRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            updRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            updRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _updateTargetCombo = new ComboBox { Style = WinTheme.CreateComboStyle() };
            string[] updTargets = new string[] { "all", "launcher", "shortcuts", "workspace" };
            for (int i = 0; i < updTargets.Length; i++) _updateTargetCombo.Items.Add(updTargets[i]);
            _updateTargetCombo.SelectedItem = UpdateManager.NormalizeTarget(_cfg.UpdateTarget);
            Grid.SetColumn(_updateTargetCombo, 0);
            updRow.Children.Add(_updateTargetCombo);

            Button checkUpdBtn = new Button { Content = "Check", Style = WinTheme.CreateButtonStyle(false), MinWidth = 76 };
            checkUpdBtn.Click += delegate
            {
                _updateStatusTxt.Text = "Checking...";
                _updateStatusTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                ThreadPool.QueueUserWorkItem(delegate
                {
                    string latest, err;
                    bool avail;
                    bool ok = UpdateManager.TryCheckLatest(out latest, out avail, out err);
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (!ok)
                        {
                            _updateStatusTxt.Text = "Check failed";
                            _updateStatusTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                        }
                        else if (avail)
                        {
                            _updateStatusTxt.Text = "Update available: v" + latest;
                            _updateStatusTxt.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                        }
                        else
                        {
                            _updateStatusTxt.Text = "Up to date (v" + latest + ")";
                            _updateStatusTxt.SetResourceReference(TextBlock.ForegroundProperty, "SuccessBrush");
                        }
                    }));
                });
            };
            Grid.SetColumn(checkUpdBtn, 2);
            updRow.Children.Add(checkUpdBtn);

            Button runUpdBtn = new Button { Content = "Update to Newest", Style = WinTheme.CreateButtonStyle(true), MinWidth = 128 };
            runUpdBtn.Click += delegate
            {
                string tgt = _updateTargetCombo.SelectedItem != null ? _updateTargetCombo.SelectedItem.ToString() : "all";
                UpdateManager.LaunchUpdater(tgt);
            };
            Grid.SetColumn(runUpdBtn, 4);
            updRow.Children.Add(runUpdBtn);
            Grid.SetRow(updRow, 1);
            updGrid.Children.Add(updRow);
            updCard.Child = updGrid;
            stack.Children.Add(updCard);

            Grid footerGrid = new Grid { Margin = new Thickness(0, 12, 0, 0) };
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetRow(footerGrid, 1);

            Button previewBtn = new Button
            {
                Content = "Preview",
                Style = WinTheme.CreateButtonStyle(false),
                MinWidth = 88,
                ToolTip = "Open launcher to preview unsaved changes (without applying)"
            };
            previewBtn.Click += delegate
            {
                if (_onShowPreview != null) _onShowPreview(BuildWorkingCopy());
            };
            Grid.SetColumn(previewBtn, 0);
            footerGrid.Children.Add(previewBtn);

            StackPanel rightBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            Button cancelBtn = new Button { Content = "Cancel", Style = WinTheme.CreateButtonStyle(false), Margin = new Thickness(0, 0, 8, 0), MinWidth = 88 };
            cancelBtn.Click += delegate { Close(); };
            Button saveBtn = new Button { Content = "Save & Apply", Style = WinTheme.CreateButtonStyle(true), MinWidth = 104 };
            saveBtn.Click += OnSave;
            rightBtns.Children.Add(cancelBtn);
            rightBtns.Children.Add(saveBtn);
            Grid.SetColumn(rightBtns, 2);
            footerGrid.Children.Add(rightBtns);
            _rootGrid.Children.Add(footerGrid);

            Content = _rootGrid;
        }

        private void OnPresetChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressSync || _backdropCombo.SelectedItem == null) return;
            string sel = _backdropCombo.SelectedItem.ToString();
            if (!string.Equals(sel, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                int blur, intensity, opacity, reflection;
                LauncherConfig.GetPresetValues(sel, out blur, out intensity, out opacity, out reflection);
                _suppressSync = true;
                _customBaseCombo.SelectedItem = LauncherConfig.NormalizeBaseBackdrop(sel);
                _blurSlider.Value = blur;
                _intensitySlider.Value = intensity;
                _opacitySlider.Value = opacity;
                _reflectionSlider.Value = reflection;
                _suppressSync = false;
            }
            UpdateBackdropControlsVisibility();
            EmitPreview();
        }

        private void AttachBackdropSlider(Slider slider)
        {
            slider.ValueChanged += delegate
            {
                if (_suppressSync) return;
                string currentPreset = _backdropCombo.SelectedItem != null ? _backdropCombo.SelectedItem.ToString() : "AeroGlass";
                if (!string.Equals(currentPreset, "Custom", StringComparison.OrdinalIgnoreCase))
                {
                    _suppressSync = true;
                    _customBaseCombo.SelectedItem = LauncherConfig.NormalizeBaseBackdrop(currentPreset);
                    _backdropCombo.SelectedItem = "Custom";
                    _suppressSync = false;
                    UpdateBackdropControlsVisibility();
                }
                EmitPreview();
            };
        }

        private void UpdateBackdropControlsVisibility()
        {
            string preset = _backdropCombo.SelectedItem != null ? _backdropCombo.SelectedItem.ToString() : "AeroGlass";
            bool isCustom = string.Equals(preset, "Custom", StringComparison.OrdinalIgnoreCase);
            if (_customBasePanel != null)
            {
                _customBasePanel.Visibility = isCustom ? Visibility.Visible : Visibility.Collapsed;
            }

            string baseMode = isCustom
                ? (_customBaseCombo.SelectedItem != null ? _customBaseCombo.SelectedItem.ToString() : "AeroGlass")
                : preset;
            bool isMica = string.Equals(baseMode, "Mica", StringComparison.OrdinalIgnoreCase);
            bool isSolid = string.Equals(baseMode, "Solid", StringComparison.OrdinalIgnoreCase);
            bool isAero = string.Equals(baseMode, "AeroGlass", StringComparison.OrdinalIgnoreCase);

            bool showBlur = !isMica && !isSolid;
            bool showIntensity = !isMica;
            bool showReflection = !isMica && !isSolid && (isAero || isCustom);
            if (_blurCard != null) _blurCard.Visibility = showBlur ? Visibility.Visible : Visibility.Collapsed;
            if (_intensityCard != null) _intensityCard.Visibility = showIntensity ? Visibility.Visible : Visibility.Collapsed;
            if (_opacityCard != null) _opacityCard.Visibility = Visibility.Visible;
            if (_reflectionCard != null) _reflectionCard.Visibility = showReflection ? Visibility.Visible : Visibility.Collapsed;
        }

        private void EmitPreview()
        {
            if (_onPreview != null) _onPreview(BuildWorkingCopy());
        }

        private LauncherConfig BuildWorkingCopy()
        {
            LauncherConfig copy = _cfg.Clone();
            ApplyFormToConfig(copy);
            return copy;
        }

        private void SyncQuickChecksFromText(string text)
        {
            _suppressQuickSync = true;
            try
            {
                HashSet<string> active = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string[] parts = (text ?? "").Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string t = parts[i].Trim();
                    if (t.Length > 0) active.Add(t);
                }
                foreach (KeyValuePair<string, CheckBox> kv in _quickActionChecks)
                {
                    QuickActionSpec resolved = QuickActionCatalog.Resolve(kv.Key);
                    bool hit = active.Contains(kv.Key) || (resolved != null && active.Contains(resolved.Label));
                    kv.Value.IsChecked = hit;
                }
            }
            finally
            {
                _suppressQuickSync = false;
            }
        }

        private void OnQuickCheckChanged(string id, bool add)
        {
            _suppressQuickSync = true;
            try
            {
                List<string> list = new List<string>();
                string[] parts = (_quickActionsBox.Text ?? "").Split(',');
                QuickActionSpec resolvedTarget = QuickActionCatalog.Resolve(id);
                for (int i = 0; i < parts.Length; i++)
                {
                    string t = parts[i].Trim();
                    if (t.Length == 0) continue;
                    bool matches = string.Equals(t, id, StringComparison.OrdinalIgnoreCase)
                                || (resolvedTarget != null && string.Equals(t, resolvedTarget.Label, StringComparison.OrdinalIgnoreCase));
                    if (!matches) list.Add(t);
                    else if (add && !list.Contains(id)) list.Add(t);
                }
                if (add)
                {
                    bool already = false;
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (string.Equals(list[i], id, StringComparison.OrdinalIgnoreCase)
                            || (resolvedTarget != null && string.Equals(list[i], resolvedTarget.Label, StringComparison.OrdinalIgnoreCase)))
                        {
                            already = true; break;
                        }
                    }
                    if (!already) list.Add(id);
                }
                _quickActionsBox.Text = string.Join(", ", list.ToArray());
            }
            finally
            {
                _suppressQuickSync = false;
            }
            if (!_suppressSync) EmitPreview();
        }

        private void ApplyFormToConfig(LauncherConfig target)
        {
            target.ReplaceStartMenu = _replaceStartChk.IsChecked == true;
            target.IncludeMinimized = _minWinChk.IsChecked == true;
            target.IncludeOtherDesktops = _otherDeskChk.IsChecked == true;
            target.AnimateDesktopSwitch = _animChk.IsChecked == true;
            target.PreferDedicatedGpu = _gpuChk.IsChecked == true;
            target.EnableCalculator = _calcChk.IsChecked == true;
            target.EnableShellPrefix = _shellChk.IsChecked == true;
            target.EnableWebSearchPrefix = _webChk.IsChecked == true;
            target.EnableSettingsSearch = _settingsSearchChk.IsChecked == true;
            target.ShowTaskbarPinnedRow = _taskbarRowChk != null && _taskbarRowChk.IsChecked == true;
            target.ReplaceTaskbarStartButton = _taskbarStartChk != null && _taskbarStartChk.IsChecked == true;
            target.RunElevated = _adminChk != null && _adminChk.IsChecked == true;
            target.AutoCheckUpdates = _autoUpdateChk != null && _autoUpdateChk.IsChecked == true;
            target.UpdateTarget = _updateTargetCombo != null && _updateTargetCombo.SelectedItem != null
                ? UpdateManager.NormalizeTarget(_updateTargetCombo.SelectedItem.ToString())
                : "all";
            target.Position = _posCombo.SelectedItem != null ? _posCombo.SelectedItem.ToString() : "Top";
            target.BackdropStyle = _backdropCombo.SelectedItem != null ? _backdropCombo.SelectedItem.ToString() : "AeroGlass";
            target.CustomBackdropBase = _customBaseCombo.SelectedItem != null
                ? LauncherConfig.NormalizeBaseBackdrop(_customBaseCombo.SelectedItem.ToString())
                : "AeroGlass";
            target.GlassBlur = (int)Math.Round(_blurSlider.Value);
            target.GlassIntensity = (int)Math.Round(_intensitySlider.Value);
            target.GlassOpacity = (int)Math.Round(_opacitySlider.Value);
            target.AeroReflection = (int)Math.Round(_reflectionSlider.Value);
            target.LeftWidget = _leftWidgetCombo.SelectedItem != null ? _leftWidgetCombo.SelectedItem.ToString() : "None";
            target.RightWidget = _rightWidgetCombo.SelectedItem != null ? _rightWidgetCombo.SelectedItem.ToString() : "None";
            target.CustomNote = _noteBox.Text ?? "";

            target.QuickActions.Clear();
            string[] qaParts = (_quickActionsBox != null ? (_quickActionsBox.Text ?? "") : "").Split(',');
            for (int i = 0; i < qaParts.Length; i++)
            {
                string t = qaParts[i].Trim();
                if (t.Length > 0) target.QuickActions.Add(t);
            }

            target.PinnedApps.Clear();
            string[] parts = (_pinnedBox.Text ?? "").Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim();
                if (t.Length > 0) target.PinnedApps.Add(t);
            }
        }

        private void AddSectionLabel(Panel p, string text)
        {
            TextBlock tb = new TextBlock { Text = text, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 2, 0, 5) };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            p.Children.Add(tb);
        }

        private Slider AddSliderCard(Panel parent, string title, int min, int max, int initial, out Border cardOut)
        {
            Border b = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 6) };
            cardOut = b;
            b.SetResourceReference(Border.BackgroundProperty, "CardBg");
            b.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid top = new Grid { Margin = new Thickness(0, 0, 0, 2) };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock lbl = new TextBlock { Text = title, FontSize = 12.5, FontWeight = FontWeights.SemiBold };
            lbl.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            Grid.SetColumn(lbl, 0);
            top.Children.Add(lbl);

            int clamped = Math.Max(min, Math.Min(max, initial));
            TextBlock valTxt = new TextBlock { Text = clamped + "%", FontSize = 12.5, FontWeight = FontWeights.SemiBold };
            valTxt.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            Grid.SetColumn(valTxt, 1);
            top.Children.Add(valTxt);
            Grid.SetRow(top, 0);
            g.Children.Add(top);

            Slider s = new Slider
            {
                Style = WinTheme.CreateFluentSliderStyle(),
                Minimum = min,
                Maximum = max,
                Value = clamped,
                TickFrequency = 1,
                IsSnapToTickEnabled = true
            };
            s.ValueChanged += delegate { valTxt.Text = ((int)Math.Round(s.Value)) + "%"; };
            Grid.SetRow(s, 1);
            g.Children.Add(s);

            b.Child = g;
            parent.Children.Add(b);
            return s;
        }

        private CheckBox AddToggleCard(Panel parent, string title, string desc, bool checkedVal)
        {
            Border b = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 9, 12, 9), Margin = new Thickness(0, 0, 0, 6) };
            b.SetResourceReference(Border.BackgroundProperty, "CardBg");
            b.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel sp = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
            TextBlock t1 = new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold };
            t1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock t2 = new TextBlock { Text = desc, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            t2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            sp.Children.Add(t1);
            sp.Children.Add(t2);
            Grid.SetColumn(sp, 0);

            CheckBox cb = new CheckBox { IsChecked = checkedVal, Style = WinTheme.CreateToggleStyle(), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(cb, 1);

            g.Children.Add(sp);
            g.Children.Add(cb);
            b.Child = g;
            parent.Children.Add(b);
            return cb;
        }

        private static bool IsStartupInstalled()
        {
            if (AdminTaskManager.IsAdminTaskInstalled()) return true;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                {
                    return k != null && k.GetValue("WindowsTweaksLauncher") != null;
                }
            }
            catch { return false; }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            _saved = true;
            ApplyFormToConfig(_cfg);
            GpuPreferenceManager.Sync(_cfg.PreferDedicatedGpu);

            bool wantAdmin = _adminChk != null && _adminChk.IsChecked == true;
            bool hadAdminTask = AdminTaskManager.IsAdminTaskInstalled();
            bool needRestartElevated = false;

            if (wantAdmin)
            {
                bool okAdmin = AdminTaskManager.RunElevatedAction("--install-admin-task", _configPath);
                if (!okAdmin)
                {
                    _cfg.RunElevated = false;
                    MessageBox.Show(
                        this,
                        "Administrator approval was declined or failed; Launcher will continue in standard user mode.",
                        "Administrator Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else
                {
                    _cfg.RunElevated = true;
                    if (!NativeHostsManager.IsAdministrator()) needRestartElevated = true;
                }
            }
            else
            {
                _cfg.RunElevated = false;
                if (hadAdminTask)
                {
                    AdminTaskManager.RunElevatedAction("--remove-admin-task", _configPath);
                }
                try
                {
                    string exe = Assembly.GetExecutingAssembly().Location;
                    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                    {
                        if (k != null)
                        {
                            if (_startupChk.IsChecked == true)
                                k.SetValue("WindowsTweaksLauncher", "\"" + exe + "\" --daemon \"" + _configPath + "\"");
                            else
                                k.DeleteValue("WindowsTweaksLauncher", false);
                        }
                    }
                }
                catch { }
            }

            LauncherStoreSave(_configPath, _cfg);

            bool wantHostsDisabled = _disableNativeHostsChk != null && _disableNativeHostsChk.IsChecked == true;
            bool currentlyDisabled = NativeHostsManager.IsDisabled();
            if (wantHostsDisabled != currentlyDisabled)
            {
                bool ok = NativeHostsManager.RunElevatedCommand(wantHostsDisabled ? "--disable-native-hosts" : "--enable-native-hosts");
                if (!ok)
                {
                    MessageBox.Show(
                        this,
                        "Administrator approval was declined or failed, so SearchHost.exe and StartMenuExperienceHost.exe were not changed.",
                        "Administrator Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }

            if (_onSaved != null) _onSaved();
            Close();
            if (needRestartElevated)
            {
                LauncherApp.RequestRestartElevated();
            }
        }

        private static void LauncherStoreSave(string path, LauncherConfig cfg)
        {
            LauncherConfig.Save(path, cfg);
        }
    }

    internal sealed class CosmicLauncherWindow : Window
    {
        private readonly string _configPath;
        private volatile LauncherConfig _cfg;
        private volatile LauncherConfig _previewCfg;
        private LauncherConfig EffectiveConfig { get { return _previewCfg ?? _cfg; } }
        private readonly List<LauncherItem> _displayed = new List<LauncherItem>();
        private int _selectedIndex;
        private DateTime _lastShownUtc = DateTime.MinValue;
        private bool _closingForExit;

        private Grid _outerGrid;
        private Border _mainFrame;
        private Border _aeroStreakBorder;
        private Border _aeroRimBorder;
        private Border _taskbarRowBorder;
        private StackPanel _taskbarStrip;
        private string _lastTaskbarSignature = "";
        private Border _leftDivider;
        private Border _rightDivider;
        private TextBox _searchBox;
        private TextBlock _placeholder;
        private StackPanel _resultsPanel;
        private ScrollViewer _resultsScroll;
        private Border _resultsDivider;
        private TextBlock _footerHint;
        private WidgetPanelHost _leftWidget;
        private WidgetPanelHost _rightWidget;
        private DispatcherTimer _widgetTimer;
        private DispatcherTimer _noteSaveTimer;
        private bool _noteDirty;
        private LauncherSettingsWindow _settingsWin;

        public CosmicLauncherWindow(string configPath)
        {
            _configPath = configPath;
            _cfg = LauncherConfig.LoadOrSeed(_configPath);

            Title = "Windows Tweaks - COSMIC Launcher";
            BitmapSource memchoArt = LoadEmbeddedPng("OshiNoKo.memcho.png");
            if (memchoArt != null) Icon = memchoArt;
            ShowInTaskbar = false;
            Topmost = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            SizeToContent = SizeToContent.WidthAndHeight;
            ShowActivated = true;
            FontFamily = new System.Windows.Media.FontFamily("Segoe UI Variable Text, Segoe UI");

            WinTheme.Refresh(Application.Current.Resources, _cfg);
            BuildUi();

            _widgetTimer = new DispatcherTimer();
            _widgetTimer.Interval = TimeSpan.FromSeconds(1);
            _widgetTimer.Tick += delegate
            {
                if (IsVisible)
                {
                    _leftWidget.UpdateTick();
                    _rightWidget.UpdateTick();
                }
            };

            _noteSaveTimer = new DispatcherTimer();
            _noteSaveTimer.Interval = TimeSpan.FromMilliseconds(350);
            _noteSaveTimer.Tick += delegate { FlushNoteSave(); };

            SourceInitialized += delegate
            {
                ApplyLauncherVisuals();
                SystemEvents.UserPreferenceChanged += OnThemeChanged;
                SystemEvents.DisplaySettingsChanged += OnDisplayChanged;
                SystemEvents.SessionEnding += OnSessionEnding;
                if (EffectiveConfig.ReplaceTaskbarStartButton) StartButtonTracker.RequestRefresh();
            };
            Activated += delegate
            {
                if (IsVisible)
                {
                    WinTheme.ApplyLauncherBackdrop(this, _outerGrid, EffectiveConfig);
                }
            };
            Deactivated += delegate
            {
                if (_closingForExit) return;
                if ((DateTime.UtcNow - _lastShownUtc).TotalMilliseconds < 180) return;
                if (_settingsWin != null && _settingsWin.IsVisible) return;
                HideLauncher();
            };
            Closing += delegate(object s, System.ComponentModel.CancelEventArgs e)
            {
                if (!_closingForExit)
                {
                    e.Cancel = true;
                    HideLauncher();
                }
            };
            PreviewKeyDown += OnLauncherKeyDown;
        }

        private void ApplyLauncherVisuals()
        {
            LauncherConfig active = EffectiveConfig;
            string style = LauncherConfig.ResolveBackdropMode(active);
            bool hideAero = string.Equals(style, "Mica", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(style, "Solid", StringComparison.OrdinalIgnoreCase);
            if (_aeroStreakBorder != null)
            {
                _aeroStreakBorder.Visibility = (!hideAero && active.AeroReflection > 0) ? Visibility.Visible : Visibility.Collapsed;
            }
            if (_aeroRimBorder != null)
            {
                _aeroRimBorder.Visibility = !hideAero ? Visibility.Visible : Visibility.Collapsed;
            }
            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            Native.StripCaptionButtons(hwnd);
            WinTheme.ApplyLauncherBackdrop(this, _outerGrid, active);
        }

        private void OnThemeChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    WinTheme.Refresh(Application.Current.Resources, EffectiveConfig);
                    ApplyLauncherVisuals();
                }));
            }
        }

        private void OnSessionEnding(object sender, SessionEndingEventArgs e)
        {
            FlushNoteSave();
        }

        private void OnDisplayChanged(object sender, EventArgs e)
        {
            StartButtonTracker.RequestRefresh();
        }

        private void BuildUi()
        {
            _outerGrid = new Grid { Margin = new Thickness(0) };
            _mainFrame = new Border
            {
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1)
            };
            _mainFrame.SetResourceReference(Border.BackgroundProperty, "LauncherSurfaceBg");
            _mainFrame.SetResourceReference(Border.BorderBrushProperty, "LauncherBorderBrush");
            _outerGrid.Children.Add(_mainFrame);

            Grid glassRoot = new Grid { ClipToBounds = true };
            _aeroStreakBorder = new Border
            {
                CornerRadius = new CornerRadius(7),
                IsHitTestVisible = false
            };
            _aeroStreakBorder.SetResourceReference(Border.BackgroundProperty, "LauncherAeroStreakBrush");
            glassRoot.Children.Add(_aeroStreakBorder);

            _aeroRimBorder = new Border
            {
                CornerRadius = new CornerRadius(7),
                BorderThickness = new Thickness(1),
                IsHitTestVisible = false
            };
            _aeroRimBorder.SetResourceReference(Border.BorderBrushProperty, "LauncherInnerRimBrush");
            glassRoot.Children.Add(_aeroRimBorder);

            Grid innerCols = new Grid();
            innerCols.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            innerCols.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            innerCols.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            innerCols.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            innerCols.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            glassRoot.Children.Add(innerCols);
            _mainFrame.Child = glassRoot;

            _leftWidget = new WidgetPanelHost(true);
            Grid.SetColumn(_leftWidget.View, 0);
            innerCols.Children.Add(_leftWidget.View);

            _leftDivider = new Border { Width = 1, Visibility = Visibility.Collapsed };
            _leftDivider.SetResourceReference(Border.BackgroundProperty, "DividerBrush");
            Grid.SetColumn(_leftDivider, 1);
            innerCols.Children.Add(_leftDivider);

            Border mainCard = new Border
            {
                Width = 660,
                Background = System.Windows.Media.Brushes.Transparent
            };
            Grid.SetColumn(mainCard, 2);
            innerCols.Children.Add(mainCard);

            _rightDivider = new Border { Width = 1, Visibility = Visibility.Collapsed };
            _rightDivider.SetResourceReference(Border.BackgroundProperty, "DividerBrush");
            Grid.SetColumn(_rightDivider, 3);
            innerCols.Children.Add(_rightDivider);

            _rightWidget = new WidgetPanelHost(false);
            Grid.SetColumn(_rightWidget.View, 4);
            innerCols.Children.Add(_rightWidget.View);

            StackPanel mainStack = new StackPanel();
            mainCard.Child = mainStack;

            // Pinned Windows Taskbar Apps Horizontal Row (above search bar)
            _taskbarRowBorder = new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(12, 7, 12, 7),
                Visibility = Visibility.Collapsed
            };
            _taskbarRowBorder.SetResourceReference(Border.BorderBrushProperty, "DividerBrush");
            ScrollViewer tbScroll = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            _taskbarStrip = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            tbScroll.Content = _taskbarStrip;
            _taskbarRowBorder.Child = tbScroll;
            mainStack.Children.Add(_taskbarRowBorder);

            // COSMIC-style Top Search Bar
            Grid searchRow = new Grid { Margin = new Thickness(14, 10, 10, 10) };
            searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock searchIcon = new TextBlock
            {
                Text = "\uE721",
                FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                FontSize = 18,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 12, 0)
            };
            searchIcon.SetResourceReference(TextBlock.ForegroundProperty, "LauncherIconBrush");
            Grid.SetColumn(searchIcon, 0);
            searchRow.Children.Add(searchIcon);

            Grid inputGrid = new Grid { VerticalAlignment = VerticalAlignment.Center };
            _searchBox = new TextBox
            {
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FontSize = 16,
                Padding = new Thickness(0, 4, 0, 4),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            _searchBox.SetResourceReference(TextBox.ForegroundProperty, "TextPrimary");
            _searchBox.SetResourceReference(TextBox.CaretBrushProperty, "TextPrimary");

            _placeholder = new TextBlock
            {
                Text = "Search open windows, apps, =math, >cmd, ?web...",
                FontSize = 15,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            _placeholder.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");

            _searchBox.TextChanged += delegate
            {
                _placeholder.Visibility = string.IsNullOrEmpty(_searchBox.Text) ? Visibility.Visible : Visibility.Collapsed;
                RefreshResults();
            };

            inputGrid.Children.Add(_searchBox);
            inputGrid.Children.Add(_placeholder);
            Grid.SetColumn(inputGrid, 1);
            searchRow.Children.Add(inputGrid);

            BitmapSource memchoArt = LoadEmbeddedPng("OshiNoKo.memcho.png");
            if (memchoArt != null)
            {
                System.Windows.Controls.Image artBadge = new System.Windows.Controls.Image
                {
                    Source = memchoArt,
                    Height = 32,
                    Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 0, 0, 0),
                    IsHitTestVisible = false
                };
                RenderOptions.SetBitmapScalingMode(artBadge, BitmapScalingMode.HighQuality);
                Grid.SetColumn(artBadge, 2);
                searchRow.Children.Add(artBadge);
            }

            Button gearBtn = new Button
            {
                Content = "\uE713",
                FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                Style = WinTheme.CreateButtonStyle(false),
                Padding = new Thickness(9, 7, 9, 7),
                ToolTip = "Launcher Settings",
                Margin = new Thickness(8, 0, 0, 0)
            };
            gearBtn.Click += delegate { OpenSettings(); };
            Grid.SetColumn(gearBtn, 3);
            searchRow.Children.Add(gearBtn);

            mainStack.Children.Add(searchRow);

            _resultsDivider = new Border { Height = 1 };
            _resultsDivider.SetResourceReference(Border.BackgroundProperty, "DividerBrush");
            mainStack.Children.Add(_resultsDivider);

            _resultsScroll = new ScrollViewer
            {
                MaxHeight = 420,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Padding = new Thickness(8, 6, 8, 6)
            };
            _resultsPanel = new StackPanel();
            _resultsScroll.Content = _resultsPanel;
            mainStack.Children.Add(_resultsScroll);

            // Subtle COSMIC footer hint bar
            Border footer = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(14, 6, 14, 7) };
            footer.SetResourceReference(Border.BorderBrushProperty, "DividerBrush");
            _footerHint = new TextBlock { FontSize = 11.5 };
            _footerHint.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            footer.Child = _footerHint;
            mainStack.Children.Add(footer);

            Content = _outerGrid;
            ApplyWidgetConfig();
        }

        public static BitmapSource LoadEmbeddedPng(string resourceName)
        {
            try
            {
                using (System.IO.Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                {
                    if (s == null) return null;
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.StreamSource = s;
                    bmp.EndInit();
                    bmp.Freeze();
                    return bmp;
                }
            }
            catch { return null; }
        }

        public void ReloadConfig()
        {
            FlushNoteSave();
            _previewCfg = null;
            _cfg = LauncherConfig.LoadOrSeed(_configPath);
            Topmost = true;
            WinTheme.Refresh(Application.Current.Resources, EffectiveConfig);
            ApplyWidgetConfig();
            ApplyLauncherVisuals();
            if (IsVisible)
            {
                UpdateLayout();
                PositionOnActiveMonitor(true);
                RefreshResults();
            }
            if (_cfg != null && _cfg.ReplaceTaskbarStartButton) StartButtonTracker.RequestRefresh();
        }

        public void ApplyPreviewConfig(LauncherConfig previewCfg)
        {
            _previewCfg = previewCfg;
            LauncherConfig active = EffectiveConfig;
            WinTheme.Refresh(Application.Current.Resources, active);
            ApplyWidgetConfig();
            ApplyLauncherVisuals();
            if (previewCfg == null)
            {
                Topmost = true;
            }
            if (IsVisible)
            {
                UpdateLayout();
                PositionOnActiveMonitor(true);
                RefreshResults();
                Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(delegate
                {
                    if (IsVisible)
                    {
                        WinTheme.ApplyLauncherBackdrop(this, _outerGrid, EffectiveConfig);
                        if (_mainFrame != null) _mainFrame.InvalidateVisual();
                    }
                }));
            }
        }

        private void ApplyWidgetConfig()
        {
            LauncherConfig active = EffectiveConfig;
            _leftWidget.Configure(active.LeftWidget, active, HideLauncher, OnNoteEdited);
            _rightWidget.Configure(active.RightWidget, active, HideLauncher, OnNoteEdited);
            if (_leftDivider != null) _leftDivider.Visibility = _leftWidget.View.Visibility;
            if (_rightDivider != null) _rightDivider.Visibility = _rightWidget.View.Visibility;
            RefreshTaskbarPinnedRow();
        }

        private void RefreshTaskbarPinnedRow()
        {
            if (_taskbarRowBorder == null || _taskbarStrip == null) return;
            LauncherConfig active = EffectiveConfig;
            if (!active.ShowTaskbarPinnedRow)
            {
                _taskbarRowBorder.Visibility = Visibility.Collapsed;
                return;
            }

            List<LauncherItem> pinned = SystemProviders.GetTaskbarPinnedApps();
            if (pinned.Count == 0)
            {
                _taskbarRowBorder.Visibility = Visibility.Collapsed;
                return;
            }

            StringBuilder sig = new StringBuilder();
            for (int i = 0; i < pinned.Count; i++)
            {
                if (i > 0) sig.Append('|');
                sig.Append(pinned[i].Target);
            }
            string sigStr = sig.ToString();
            if (!string.Equals(_lastTaskbarSignature, sigStr, StringComparison.Ordinal))
            {
                _taskbarStrip.Children.Clear();
                for (int i = 0; i < pinned.Count; i++)
                {
                    LauncherItem it = pinned[i];
                    Button btn = new Button
                    {
                        Style = WinTheme.CreateTaskbarPillStyle(),
                        Padding = new Thickness(7, 5, 7, 5),
                        Margin = new Thickness(0, 0, 5, 0),
                        ToolTip = it.Title,
                        Focusable = false,
                        IsTabStop = false
                    };
                    if (it.IconImage != null)
                    {
                        System.Windows.Controls.Image img = new System.Windows.Controls.Image
                        {
                            Source = it.IconImage,
                            Width = 20,
                            Height = 20,
                            Stretch = Stretch.Uniform
                        };
                        RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                        btn.Content = img;
                    }
                    else
                    {
                        TextBlock g = new TextBlock
                        {
                            Text = it.FallbackGlyph,
                            FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                            FontSize = 16
                        };
                        g.SetResourceReference(TextBlock.ForegroundProperty, "LauncherIconBrush");
                        btn.Content = g;
                    }
                    string targetCopy = it.Target;
                    btn.Click += delegate
                    {
                        HideLauncher();
                        SystemProviders.LaunchTarget(targetCopy);
                    };
                    _taskbarStrip.Children.Add(btn);
                }
                _lastTaskbarSignature = sigStr;
            }
            _taskbarRowBorder.Visibility = Visibility.Visible;
        }

        private void OnNoteEdited(string text, bool flushNow)
        {
            if (_previewCfg != null)
            {
                _previewCfg.CustomNote = text ?? "";
                return;
            }
            _cfg.CustomNote = text ?? "";
            _noteDirty = true;
            if (flushNow) FlushNoteSave();
            else
            {
                _noteSaveTimer.Stop();
                _noteSaveTimer.Start();
            }
        }

        private void FlushNoteSave()
        {
            if (_noteSaveTimer != null) _noteSaveTimer.Stop();
            if (_previewCfg != null) return;
            string leftTxt = _leftWidget != null ? _leftWidget.CurrentNoteText() : null;
            string rightTxt = _rightWidget != null ? _rightWidget.CurrentNoteText() : null;
            string latest = leftTxt != null ? leftTxt : rightTxt;
            if (latest != null && !string.Equals(_cfg.CustomNote ?? "", latest, StringComparison.Ordinal))
            {
                _cfg.CustomNote = latest;
                _noteDirty = true;
            }
            if (_noteDirty)
            {
                LauncherConfig.Save(_configPath, _cfg);
                _noteDirty = false;
                if (_leftWidget != null) _leftWidget.SetNoteSaved(true);
                if (_rightWidget != null) _rightWidget.SetNoteSaved(true);
            }
        }

        public void ToggleLauncher()
        {
            if (IsVisible) HideLauncher();
            else ShowLauncher();
        }

        public void ShowLauncher()
        {
            _lastShownUtc = DateTime.UtcNow;
            FlushNoteSave();
            LauncherConfig active = EffectiveConfig;
            WinTheme.Refresh(Application.Current.Resources, active);
            ApplyWidgetConfig();
            _searchBox.Text = "";
            _selectedIndex = 0;
            RefreshResults();

            Topmost = true;
            ApplyLauncherVisuals();
            PositionOnActiveMonitor(false);
            Show();
            UpdateLayout();
            PositionOnActiveMonitor(true);
            ApplyLauncherVisuals();
            Activate();
            Native.SetForegroundWindow(new WindowInteropHelper(this).Handle);
            _searchBox.Focus();
            Keyboard.Focus(_searchBox);

            // Re-assert DWM composition on the first rendered frame so blur never falls back to flat gray after Hide()
            Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(delegate
            {
                if (IsVisible)
                {
                    WinTheme.ApplyLauncherBackdrop(this, _outerGrid, EffectiveConfig);
                    if (_mainFrame != null) _mainFrame.InvalidateVisual();
                }
            }));

            if (_leftWidget.View.Visibility == Visibility.Visible || _rightWidget.View.Visibility == Visibility.Visible)
            {
                _widgetTimer.Start();
            }
        }

        public void HideLauncher()
        {
            FlushNoteSave();
            _widgetTimer.Stop();
            Hide();
            if (!_closingForExit && _settingsWin != null && _settingsWin.IsVisible)
            {
                _settingsWin.Activate();
            }
            Native.TrimWorkingSet();
        }

        public void OpenSettings()
        {
            FlushNoteSave();
            HideLauncher();
            if (_settingsWin != null && _settingsWin.IsVisible)
            {
                _settingsWin.Activate();
                return;
            }
            _settingsWin = new LauncherSettingsWindow(
                _configPath,
                _cfg,
                delegate(LauncherConfig previewCfg) { ApplyPreviewConfig(previewCfg); },
                delegate(LauncherConfig previewCfg) { ApplyPreviewConfig(previewCfg); ShowLauncher(); },
                delegate { ReloadConfig(); });
            _settingsWin.Activated += delegate
            {
                if (IsVisible && Topmost) Topmost = false;
            };
            _settingsWin.Show();
            _settingsWin.Activate();
        }

        public void ShutdownCleanly()
        {
            _closingForExit = true;
            FlushNoteSave();
            _widgetTimer.Stop();
            StartButtonTracker.Shutdown();
            SystemEvents.UserPreferenceChanged -= OnThemeChanged;
            SystemEvents.DisplaySettingsChanged -= OnDisplayChanged;
            SystemEvents.SessionEnding -= OnSessionEnding;
            if (_settingsWin != null && _settingsWin.IsVisible) _settingsWin.Close();
            Close();
        }

        private void PositionOnActiveMonitor(bool preferActual)
        {
            Native.POINT pt;
            Native.GetCursorPos(out pt);
            IntPtr mon = Native.MonitorFromPoint(pt, Native.MONITOR_DEFAULTTONEAREST);
            Native.MONITORINFO mi = new Native.MONITORINFO();
            mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
            if (!Native.GetMonitorInfo(mon, ref mi)) return;

            PresentationSource src = PresentationSource.FromVisual(this);
            double dpiX = 1.0, dpiY = 1.0;
            if (src != null && src.CompositionTarget != null)
            {
                dpiX = src.CompositionTarget.TransformToDevice.M11;
                dpiY = src.CompositionTarget.TransformToDevice.M22;
            }

            double workLeft = mi.rcWork.Left / dpiX;
            double workTop = mi.rcWork.Top / dpiY;
            double workW = (mi.rcWork.Right - mi.rcWork.Left) / dpiX;
            double workH = (mi.rcWork.Bottom - mi.rcWork.Top) / dpiY;

            double w = preferActual && ActualWidth > 0 ? ActualWidth : 0;
            double h = preferActual && ActualHeight > 0 ? ActualHeight : 0;
            if ((w <= 0 || h <= 0) && _outerGrid != null)
            {
                _outerGrid.InvalidateMeasure();
                _outerGrid.Measure(new System.Windows.Size(Math.Max(300, workW), Math.Max(200, workH)));
                if (w <= 0 && _outerGrid.DesiredSize.Width > 0) w = _outerGrid.DesiredSize.Width;
                if (h <= 0 && _outerGrid.DesiredSize.Height > 0) h = _outerGrid.DesiredSize.Height;
            }
            if (w <= 0) w = ActualWidth > 0 ? ActualWidth : 680;
            if (h <= 0) h = ActualHeight > 0 ? ActualHeight : 320;

            double targetLeft = workLeft + Math.Max(0, (workW - w) / 2.0);
            double targetTop = EffectiveConfig.Position == "Center"
                ? workTop + Math.Max(20, (workH - h) / 2.0)
                : workTop + Math.Max(24, workH * 0.14);

            if (double.IsNaN(Left) || Math.Abs(Left - targetLeft) > 0.5) Left = targetLeft;
            if (double.IsNaN(Top) || Math.Abs(Top - targetTop) > 0.5) Top = targetTop;
        }

        private void RefreshResults()
        {
            _displayed.Clear();
            _resultsPanel.Children.Clear();

            IntPtr selfHwnd = new WindowInteropHelper(this).Handle;
            LauncherConfig active = EffectiveConfig;
            string query = (_searchBox.Text ?? "").Trim();
            List<LauncherItem> windows = SystemProviders.GetOpenWindows(active, selfHwnd);

            if (query.Length == 0)
            {
                // Empty search: show open/minimized windows for instant Ctrl+1..9 switching
                for (int i = 0; i < windows.Count && _displayed.Count < active.MaxResults; i++)
                {
                    _displayed.Add(windows[i]);
                }
                _footerHint.Text = windows.Count > 0
                    ? "Open Windows (includes minimized) · Ctrl+1..9 to switch · Enter to activate · Esc to close"
                    : "No open windows · Type to search installed apps, =math, >cmd, or ?web";
            }
            else
            {
                // Calculator (=expr or pure math)
                if (active.EnableCalculator)
                {
                    string mathExpr = query.StartsWith("=") ? query.Substring(1).Trim() : query;
                    double mathVal;
                    if ((query.StartsWith("=") || LooksLikeMath(query)) && MathEvaluator.TryEvaluate(mathExpr, out mathVal))
                    {
                        LauncherItem calc = new LauncherItem();
                        calc.Kind = LauncherItemKind.Calculator;
                        calc.Title = "= " + mathVal.ToString("G15", System.Globalization.CultureInfo.InvariantCulture);
                        calc.Subtitle = "Calculator · Press Enter or Ctrl+1 to copy";
                        calc.Target = mathVal.ToString("G15", System.Globalization.CultureInfo.InvariantCulture);
                        calc.FallbackGlyph = "\uE8EF";
                        calc.Score = 10000;
                        _displayed.Add(calc);
                    }
                }

                // Shell command (> cmd)
                if (active.EnableShellPrefix && query.StartsWith(">") && query.Length > 1)
                {
                    string cmd = query.Substring(1).Trim();
                    LauncherItem sh = new LauncherItem();
                    sh.Kind = LauncherItemKind.ShellCommand;
                    sh.Title = "Run PowerShell: " + cmd;
                    sh.Subtitle = "Execute command in PowerShell";
                    sh.Target = cmd;
                    sh.FallbackGlyph = "\uE756";
                    sh.Score = 9500;
                    _displayed.Add(sh);
                }

                // Web search (? query)
                if (active.EnableWebSearchPrefix && query.StartsWith("?") && query.Length > 1)
                {
                    string q = query.Substring(1).Trim();
                    LauncherItem web = new LauncherItem();
                    web.Kind = LauncherItemKind.WebSearch;
                    web.Title = "Search Web: " + q;
                    web.Subtitle = "Open default browser search";
                    web.Target = "https://www.google.com/search?q=" + Uri.EscapeDataString(q);
                    web.FallbackGlyph = "\uE774";
                    web.Score = 9500;
                    _displayed.Add(web);
                }

                List<LauncherItem> candidates = new List<LauncherItem>();
                for (int i = 0; i < windows.Count; i++)
                {
                    int s = ScoreMatch(windows[i].Title, windows[i].Subtitle, query, 500);
                    if (s > 0)
                    {
                        windows[i].Score = s;
                        candidates.Add(windows[i]);
                    }
                }

                List<LauncherItem> apps = SystemProviders.GetInstalledApps(false);
                for (int i = 0; i < apps.Count; i++)
                {
                    int penalty = apps[i].Title.StartsWith("Uninstall", StringComparison.OrdinalIgnoreCase) ? -120 : 0;
                    int s = ScoreMatch(apps[i].Title, apps[i].Target, query, 200 + penalty);
                    if (s > 0)
                    {
                        apps[i].Score = s;
                        candidates.Add(apps[i]);
                    }
                }

                if (active.EnableSettingsSearch)
                {
                    List<LauncherItem> settingsMatches = SystemProviders.GetMatchingSettings(query);
                    for (int i = 0; i < settingsMatches.Count; i++)
                    {
                        candidates.Add(settingsMatches[i]);
                    }
                }

                candidates.Sort(delegate(LauncherItem a, LauncherItem b) { return b.Score.CompareTo(a.Score); });
                for (int i = 0; i < candidates.Count && _displayed.Count < active.MaxResults; i++)
                {
                    _displayed.Add(candidates[i]);
                }

                _footerHint.Text = "Ctrl+1..9 quick launch · Up/Down navigate · Enter run · Esc close";
            }

            if (_selectedIndex >= _displayed.Count) _selectedIndex = Math.Max(0, _displayed.Count - 1);

            if (_displayed.Count == 0)
            {
                TextBlock empty = new TextBlock
                {
                    Text = query.Length == 0 ? "Start typing to search apps, settings, =math, or >command" : "No matching windows, settings, or applications",
                    FontSize = 13,
                    Margin = new Thickness(12, 16, 12, 16),
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                empty.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                _resultsPanel.Children.Add(empty);
                return;
            }

            for (int i = 0; i < _displayed.Count; i++)
            {
                _resultsPanel.Children.Add(BuildResultRow(_displayed[i], i));
            }
        }

        private static bool LooksLikeMath(string s)
        {
            bool hasDigit = false;
            bool hasOp = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (char.IsDigit(c)) hasDigit = true;
                else if (c == '+' || c == '-' || c == '*' || c == '/' || c == '%' || c == '^') hasOp = true;
                else if (!char.IsWhiteSpace(c) && c != '.' && c != '(' && c != ')') return false;
            }
            return hasDigit && hasOp;
        }

        private static int ScoreMatch(string title, string sub, string query, int baseBias)
        {
            int idxT = title.IndexOf(query, StringComparison.OrdinalIgnoreCase);
            if (idxT == 0) return baseBias + 400 - title.Length;
            if (idxT > 0) return baseBias + 220 - idxT;

            int idxS = (sub ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase);
            if (idxS >= 0) return baseBias + 80;
            return 0;
        }

        private Border BuildResultRow(LauncherItem item, int index)
        {
            bool selected = index == _selectedIndex;
            Border row = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 8, 12, 8),
                Margin = new Thickness(0, 1, 0, 1),
                Cursor = Cursors.Hand
            };
            if (selected) row.SetResourceReference(Border.BackgroundProperty, "SelectedBg");
            else row.Background = System.Windows.Media.Brushes.Transparent;

            row.MouseEnter += delegate
            {
                _selectedIndex = index;
                UpdateSelectionVisuals();
            };
            row.MouseLeftButtonUp += delegate { ActivateIndex(index); };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border accentBar = new Border
            {
                Width = 3,
                Height = 20,
                CornerRadius = new CornerRadius(1.5),
                HorizontalAlignment = HorizontalAlignment.Left,
                Visibility = selected ? Visibility.Visible : Visibility.Collapsed
            };
            accentBar.SetResourceReference(Border.BackgroundProperty, "AccentBrush");
            Grid.SetColumn(accentBar, 0);
            g.Children.Add(accentBar);

            if (item.IconImage != null)
            {
                System.Windows.Controls.Image img = new System.Windows.Controls.Image
                {
                    Source = item.IconImage,
                    Width = 24,
                    Height = 24,
                    VerticalAlignment = VerticalAlignment.Center
                };
                RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                Grid.SetColumn(img, 1);
                g.Children.Add(img);
            }
            else
            {
                TextBlock glyph = new TextBlock
                {
                    Text = item.FallbackGlyph,
                    FontFamily = new System.Windows.Media.FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),
                    FontSize = 18,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                glyph.SetResourceReference(TextBlock.ForegroundProperty, item.Kind == LauncherItemKind.Calculator ? "AccentBrush" : "TextSecondary");
                Grid.SetColumn(glyph, 1);
                g.Children.Add(glyph);
            }

            StackPanel textCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 12, 0) };
            TextBlock t1 = new TextBlock { Text = item.Title, FontSize = 13.5, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            t1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock t2 = new TextBlock { Text = item.Subtitle, FontSize = 11.5, TextTrimming = TextTrimming.CharacterEllipsis };
            t2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            textCol.Children.Add(t1);
            textCol.Children.Add(t2);
            Grid.SetColumn(textCol, 2);
            g.Children.Add(textCol);

            // Ctrl + 1..9 COSMIC shortcut badge!
            if (index < 9)
            {
                StackPanel caps = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                caps.Children.Add(MakeKeycap("Ctrl"));
                TextBlock plus = new TextBlock { Text = "+", FontSize = 10, Margin = new Thickness(3, 0, 3, 0), VerticalAlignment = VerticalAlignment.Center };
                plus.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                caps.Children.Add(plus);
                caps.Children.Add(MakeKeycap((index + 1).ToString()));
                Grid.SetColumn(caps, 3);
                g.Children.Add(caps);
            }

            row.Child = g;
            return row;
        }

        private static Border MakeKeycap(string text)
        {
            Border cap = new Border
            {
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(6, 2, 6, 2),
                BorderThickness = new Thickness(1, 1, 1, 2)
            };
            cap.SetResourceReference(Border.BackgroundProperty, "KeycapBg");
            cap.SetResourceReference(Border.BorderBrushProperty, "KeycapBorder");
            TextBlock tb = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.SemiBold };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            cap.Child = tb;
            return cap;
        }

        private void UpdateSelectionVisuals()
        {
            for (int i = 0; i < _resultsPanel.Children.Count; i++)
            {
                Border row = _resultsPanel.Children[i] as Border;
                if (row == null) continue;
                bool sel = i == _selectedIndex;
                if (sel) row.SetResourceReference(Border.BackgroundProperty, "SelectedBg");
                else row.Background = System.Windows.Media.Brushes.Transparent;

                Grid g = row.Child as Grid;
                if (g != null && g.Children.Count > 0)
                {
                    g.Children[0].Visibility = sel ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private bool IsEditingWidgetNote(DependencyObject origin)
        {
            DependencyObject focus = origin ?? (Keyboard.FocusedElement as DependencyObject);
            return (_leftWidget != null && _leftWidget.OwnsElement(focus)) ||
                   (_rightWidget != null && _rightWidget.OwnsElement(focus));
        }

        private void OnLauncherKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                HideLauncher();
                return;
            }
            bool editingNote = IsEditingWidgetNote(e.OriginalSource as DependencyObject);
            if (!editingNote && e.Key == Key.Down)
            {
                e.Handled = true;
                if (_displayed.Count > 0)
                {
                    _selectedIndex = (_selectedIndex + 1) % _displayed.Count;
                    UpdateSelectionVisuals();
                }
                return;
            }
            if (!editingNote && e.Key == Key.Up)
            {
                e.Handled = true;
                if (_displayed.Count > 0)
                {
                    _selectedIndex = (_selectedIndex - 1 + _displayed.Count) % _displayed.Count;
                    UpdateSelectionVisuals();
                }
                return;
            }
            if (!editingNote && e.Key == Key.Enter)
            {
                e.Handled = true;
                ActivateIndex(_selectedIndex);
                return;
            }

            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
            {
                int num = -1;
                if (e.Key >= Key.D1 && e.Key <= Key.D9) num = (int)(e.Key - Key.D1);
                else if (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9) num = (int)(e.Key - Key.NumPad1);
                if (num >= 0 && num < _displayed.Count)
                {
                    e.Handled = true;
                    ActivateIndex(num);
                }
            }
        }

        private void ActivateIndex(int index)
        {
            if (index < 0 || index >= _displayed.Count) return;
            LauncherItem item = _displayed[index];
            bool anim = EffectiveConfig.AnimateDesktopSwitch;
            HideLauncher();

            try
            {
                if (item.Kind == LauncherItemKind.OpenWindow)
                {
                    DesktopBridge.ActivateWindow(item.WindowHandle, anim);
                }
                else if (item.Kind == LauncherItemKind.InstalledApp)
                {
                    if (File.Exists(item.Target) || item.Target.Contains("://"))
                    {
                        Process.Start(new ProcessStartInfo { FileName = item.Target, UseShellExecute = true });
                    }
                    else
                    {
                        Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = "shell:AppsFolder\\" + item.Target, UseShellExecute = true });
                    }
                }
                else if (item.Kind == LauncherItemKind.WindowsSetting)
                {
                    int spIdx = item.Target.IndexOf(' ');
                    if (!item.Target.StartsWith("ms-settings:", StringComparison.OrdinalIgnoreCase) && spIdx > 0)
                    {
                        string file = item.Target.Substring(0, spIdx);
                        string args = item.Target.Substring(spIdx + 1);
                        Process.Start(new ProcessStartInfo { FileName = file, Arguments = args, UseShellExecute = true });
                    }
                    else
                    {
                        Process.Start(new ProcessStartInfo { FileName = item.Target, UseShellExecute = true });
                    }
                }
                else if (item.Kind == LauncherItemKind.Calculator)
                {
                    Clipboard.SetText(item.Target);
                }
                else if (item.Kind == LauncherItemKind.ShellCommand)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-NoExit -NoProfile -ExecutionPolicy Bypass -Command \"" + item.Target.Replace("\"", "\\\"") + "\"",
                        UseShellExecute = true
                    });
                }
                else if (item.Kind == LauncherItemKind.WebSearch)
                {
                    Process.Start(new ProcessStartInfo { FileName = item.Target, UseShellExecute = true });
                }
            }
            catch { }
        }

        public LauncherConfig CurrentConfig { get { return EffectiveConfig; } }
    }

    internal static class LauncherApp
    {
        public const string MutexName = "Local\\WindowsTweaksLauncherDaemon";
        public const string StopEventName = "Local\\WindowsTweaksLauncherStop";
        public const string ReloadEventName = "Local\\WindowsTweaksLauncherReload";
        public const string ToggleEventName = "Local\\WindowsTweaksLauncherToggle";
        public const string SettingsEventName = "Local\\WindowsTweaksLauncherSettings";

        private static CosmicLauncherWindow _launcher;
        private static Dispatcher _uiDispatcher;
        private static uint _hookThreadId;
        private static IntPtr _kbdHook = IntPtr.Zero;
        private static IntPtr _mouseHook = IntPtr.Zero;
        private static Native.HookProc _kbdProcDelegate;
        private static Native.HookProc _mouseProcDelegate;
        private static volatile bool _restartElevatedAfterExit;

        // Hook thread state
        private static bool _lWinDown, _rWinDown;
        private static bool _winShortcutUsed;
        private static int _winDownTick;
        private static bool _wasInTray;
        private static int _lastTrayRefreshTick;
        private static bool _swallowStartMouseUp;

        public static void RequestRestartElevated()
        {
            _restartElevatedAfterExit = true;
            if (_uiDispatcher != null)
            {
                _uiDispatcher.BeginInvoke(new Action(delegate
                {
                    if (_launcher != null) _launcher.ShutdownCleanly();
                    if (Application.Current != null) Application.Current.Shutdown();
                }));
            }
        }

        private static EventWaitHandle CreateUserEvent(string name)
        {
            try
            {
                SecurityIdentifier userSid = WindowsIdentity.GetCurrent().User;
                EventWaitHandleSecurity sec = new EventWaitHandleSecurity();
                sec.AddAccessRule(new EventWaitHandleAccessRule(userSid, EventWaitHandleRights.FullControl, AccessControlType.Allow));
                bool dummy;
                return new EventWaitHandle(false, EventResetMode.AutoReset, name, out dummy, sec);
            }
            catch { return new EventWaitHandle(false, EventResetMode.AutoReset, name); }
        }

        public static int RunDaemon(string configPath, bool openSettingsFirst)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    if (openSettingsFirst) SignalEvent(SettingsEventName);
                    return 0;
                }

                string cfgPath = string.IsNullOrEmpty(configPath) ? LauncherConfig.DefaultConfigPath() : configPath;
                LauncherConfig earlyCfg = LauncherConfig.LoadOrSeed(cfgPath);
                GpuPreferenceManager.Sync(earlyCfg.PreferDedicatedGpu);
                try { RenderOptions.ProcessRenderMode = RenderMode.Default; } catch { }
                Application app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                _launcher = new CosmicLauncherWindow(cfgPath);
                // Force HWND creation while keeping window hidden so first Show() is instant
                WindowInteropHelper helper = new WindowInteropHelper(_launcher);
                helper.EnsureHandle();
                _uiDispatcher = _launcher.Dispatcher;

                // Pre-index installed apps asynchronously at startup, then trim RAM
                Thread idxThread = new Thread(delegate()
                {
                    SystemProviders.GetInstalledApps(true);
                    SystemProviders.GetTaskbarPinnedApps();
                    if (earlyCfg.ReplaceTaskbarStartButton) StartButtonTracker.RequestRefresh();
                    if (earlyCfg.AutoCheckUpdates)
                    {
                        string lVer, err;
                        bool avail;
                        UpdateManager.TryCheckLatest(out lVer, out avail, out err);
                    }
                    Native.TrimWorkingSet();
                });
                idxThread.IsBackground = true;
                idxThread.SetApartmentState(ApartmentState.STA);
                idxThread.Start();

                ManualResetEvent hookReady = new ManualResetEvent(false);
                Thread hookThread = new Thread(delegate()
                {
                    _hookThreadId = Native.GetCurrentThreadId();
                    Native.MSG qInit;
                    Native.PeekMessage(out qInit, IntPtr.Zero, 0, 0, 0);

                    _kbdProcDelegate = KeyboardHookCallback;
                    _kbdHook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, _kbdProcDelegate, Native.GetModuleHandle(null), 0);
                    _mouseProcDelegate = MouseHookCallback;
                    _mouseHook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _mouseProcDelegate, Native.GetModuleHandle(null), 0);
                    hookReady.Set();

                    Native.MSG msg;
                    while (Native.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
                    {
                        Native.TranslateMessage(ref msg);
                        Native.DispatchMessage(ref msg);
                    }
                    if (_kbdHook != IntPtr.Zero)
                    {
                        Native.UnhookWindowsHookEx(_kbdHook);
                        _kbdHook = IntPtr.Zero;
                    }
                    if (_mouseHook != IntPtr.Zero)
                    {
                        Native.UnhookWindowsHookEx(_mouseHook);
                        _mouseHook = IntPtr.Zero;
                    }
                });
                hookThread.IsBackground = true;
                hookThread.Start();
                hookReady.WaitOne();

                EventWaitHandle stopEvent = CreateUserEvent(StopEventName);
                EventWaitHandle reloadEvent = CreateUserEvent(ReloadEventName);
                EventWaitHandle toggleEvent = CreateUserEvent(ToggleEventName);
                EventWaitHandle settingsEvent = CreateUserEvent(SettingsEventName);

                // Dedicated IPC waiter thread sleeping in WaitHandle.WaitAny (0% CPU)
                Thread ipcThread = new Thread(delegate()
                {
                    WaitHandle[] handles = new WaitHandle[] { stopEvent, reloadEvent, toggleEvent, settingsEvent };
                    while (true)
                    {
                        int hit = WaitHandle.WaitAny(handles);
                        if (hit == 0)
                        {
                            _uiDispatcher.BeginInvoke(new Action(delegate
                            {
                                _launcher.ShutdownCleanly();
                                app.Shutdown();
                            }));
                            break;
                        }
                        if (hit == 1)
                        {
                            _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.ReloadConfig(); }));
                        }
                        else if (hit == 2)
                        {
                            _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.ToggleLauncher(); }));
                        }
                        else if (hit == 3)
                        {
                            _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.OpenSettings(); }));
                        }
                    }
                });
                ipcThread.IsBackground = true;
                ipcThread.Start();

                if (openSettingsFirst)
                {
                    _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.OpenSettings(); }));
                }

                Native.TrimWorkingSet();
                app.Run();

                if (_hookThreadId != 0)
                {
                    Native.PostThreadMessage(_hookThreadId, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
                    hookThread.Join(800);
                }
            }
            if (_restartElevatedAfterExit)
            {
                _restartElevatedAfterExit = false;
                AdminTaskManager.TryRunInstalledTaskNow();
            }
            return 0;
        }

        private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && _launcher != null && _launcher.CurrentConfig.ReplaceTaskbarStartButton)
            {
                Native.MSLLHOOKSTRUCT ms = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                if ((ms.flags & 1) == 0)
                {
                    int msg = wParam.ToInt32();
                    if (msg == Native.WM_MOUSEMOVE)
                    {
                        bool inTray = StartButtonTracker.IsInTray(ms.pt);
                        if (!inTray)
                        {
                            _wasInTray = false;
                        }
                        else if (!_wasInTray || Math.Abs(Environment.TickCount - _lastTrayRefreshTick) > 450)
                        {
                            _wasInTray = true;
                            _lastTrayRefreshTick = Environment.TickCount;
                            StartButtonTracker.RequestRefresh();
                        }
                    }
                    else if (msg == Native.WM_LBUTTONDOWN)
                    {
                        if (StartButtonTracker.IsOnStartButton(ms.pt))
                        {
                            _swallowStartMouseUp = true;
                            StartButtonTracker.RequestRefresh();
                            if (_uiDispatcher != null)
                            {
                                _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.ToggleLauncher(); }));
                            }
                            return (IntPtr)1;
                        }
                        if (StartButtonTracker.IsInTray(ms.pt))
                        {
                            StartButtonTracker.RequestRefresh();
                        }
                    }
                    else if (msg == Native.WM_LBUTTONUP && _swallowStartMouseUp)
                    {
                        _swallowStartMouseUp = false;
                        return (IntPtr)1;
                    }
                }
            }
            return Native.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        private static void SendMaskAndWinUp(ushort winVk)
        {
            Native.INPUT[] arr = new Native.INPUT[3];
            arr[0].type = Native.INPUT_KEYBOARD;
            arr[0].u.ki.wVk = Native.VK_MASK;
            arr[0].u.ki.dwFlags = 0;
            arr[0].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            arr[1].type = Native.INPUT_KEYBOARD;
            arr[1].u.ki.wVk = Native.VK_MASK;
            arr[1].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            arr[1].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            arr[2].type = Native.INPUT_KEYBOARD;
            arr[2].u.ki.wVk = winVk;
            arr[2].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            arr[2].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            Native.SendInput(3, arr, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        private static void TriggerPanicMode()
        {
            PanicMode.TriggerAsync(null);
        }

        private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                Native.KBDLLHOOKSTRUCT kb = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
                if (kb.dwExtraInfo == Native.MY_EXTRA_INFO)
                {
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }

                int msg = wParam.ToInt32();
                bool isDown = (msg == Native.WM_KEYDOWN || msg == Native.WM_SYSKEYDOWN);
                bool isUp = (msg == Native.WM_KEYUP || msg == Native.WM_SYSKEYUP);
                uint vk = kb.vkCode;

                bool replaceStart = _launcher != null && _launcher.CurrentConfig.ReplaceStartMenu;

                if (vk == Native.VK_LWIN || vk == Native.VK_RWIN)
                {
                    if (isDown)
                    {
                        if (_lWinDown && (Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) == 0) _lWinDown = false;
                        if (_rWinDown && (Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) == 0) _rWinDown = false;
                        bool anyDown = _lWinDown || _rWinDown;
                        if (vk == Native.VK_LWIN) _lWinDown = true;
                        else _rWinDown = true;
                        if (!anyDown)
                        {
                            _winShortcutUsed = false;
                            _winDownTick = Environment.TickCount;
                        }
                    }
                    else if (isUp)
                    {
                        bool wasAlone = !_winShortcutUsed;
                        if (vk == Native.VK_LWIN) _lWinDown = false;
                        else _rWinDown = false;

                        if (replaceStart && wasAlone && !_lWinDown && !_rWinDown)
                        {
                            bool heldTooLong = unchecked(Environment.TickCount - _winDownTick) > 650;
                            if (!heldTooLong)
                            {
                                SendMaskAndWinUp((ushort)vk);
                                if (_uiDispatcher != null)
                                {
                                    _uiDispatcher.BeginInvoke(new Action(delegate { _launcher.ToggleLauncher(); }));
                                }
                                return new IntPtr(1);
                            }
                        }
                    }
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }

                // Panic Mode: Ctrl + Alt + Shift + Backspace
                if (isDown && vk == Native.VK_BACK &&
                    ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0) &&
                    ((Native.GetAsyncKeyState(Native.VK_MENU) & 0x8000) != 0) &&
                    ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0))
                {
                    TriggerPanicMode();
                    return new IntPtr(1);
                }

                // Any other key (including 0xFF mask injected by workspace/shortcuts tweaks!) invalidates solo-Win tap
                if (isDown && (_lWinDown || _rWinDown))
                {
                    _winShortcutUsed = true;
                }
            }
            return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
        }

        public static bool IsDaemonRunning()
        {
            try { using (Mutex m = Mutex.OpenExisting(MutexName)) { return m != null; } }
            catch (WaitHandleCannotBeOpenedException) { return false; }
            catch (UnauthorizedAccessException) { return true; }
        }

        public static bool SignalEvent(string name)
        {
            try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting(name)) { ev.Set(); return true; } }
            catch { return false; }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }

            if (args.Length == 0) return LauncherApp.RunDaemon(null, false);

            string cmd = args[0].ToLowerInvariant();
            if (cmd == "--daemon")
            {
                return LauncherApp.RunDaemon(args.Length > 1 ? args[1] : null, false);
            }
            if (cmd == "--settings")
            {
                if (LauncherApp.IsDaemonRunning())
                {
                    LauncherApp.SignalEvent(LauncherApp.SettingsEventName);
                    return 0;
                }
                return LauncherApp.RunDaemon(args.Length > 1 ? args[1] : null, true);
            }
            if (cmd == "--toggle")
            {
                return LauncherApp.SignalEvent(LauncherApp.ToggleEventName) ? 0 : 1;
            }
            if (cmd == "--reload")
            {
                return LauncherApp.SignalEvent(LauncherApp.ReloadEventName) ? 0 : 1;
            }
            if (cmd == "--stop")
            {
                if (!LauncherApp.SignalEvent(LauncherApp.StopEventName)) return 1;
                for (int i = 0; i < 30; i++)
                {
                    if (!LauncherApp.IsDaemonRunning()) return 0;
                    Thread.Sleep(50);
                }
                return 0;
            }
            if (cmd == "--disable-native-hosts")
            {
                try
                {
                    NativeHostsManager.Disable(NativeHostsManager.DiscoverTargets(), NativeHostsManager.BackupDir(), Registry.LocalMachine, NativeHostsManager.DefaultIfeoSubKey, true);
                    return 0;
                }
                catch (UnauthorizedAccessException) { return 5; }
                catch (System.Security.SecurityException) { return 5; }
                catch { return 1; }
            }
            if (cmd == "--enable-native-hosts")
            {
                try
                {
                    NativeHostsManager.Enable(NativeHostsManager.DiscoverTargets(), NativeHostsManager.BackupDir(), Registry.LocalMachine, NativeHostsManager.DefaultIfeoSubKey, true);
                    return 0;
                }
                catch (UnauthorizedAccessException) { return 5; }
                catch (System.Security.SecurityException) { return 5; }
                catch { return 1; }
            }
            if (cmd == "--install-admin-task")
            {
                try
                {
                    AdminTaskManager.InstallAdminTask(args.Length > 1 ? args[1] : null);
                    return 0;
                }
                catch (UnauthorizedAccessException) { return 5; }
                catch { return 1; }
            }
            if (cmd == "--remove-admin-task")
            {
                try
                {
                    AdminTaskManager.RemoveAdminTask();
                    return 0;
                }
                catch (UnauthorizedAccessException) { return 5; }
                catch { return 1; }
            }
            if (cmd == "--enable-taskbar-admin")
            {
                try
                {
                    string cPath = args.Length > 1 ? args[1] : LauncherConfig.DefaultConfigPath();
                    AdminTaskManager.InstallAdminTask(cPath);
                    LauncherConfig c = LauncherConfig.LoadOrSeed(cPath);
                    c.RunElevated = true;
                    c.ReplaceTaskbarStartButton = true;
                    LauncherConfig.Save(cPath, c);
                    return 0;
                }
                catch (UnauthorizedAccessException) { return 5; }
                catch { return 1; }
            }
            if (cmd == "--check-update")
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                string latest, err;
                bool avail;
                if (!UpdateManager.TryCheckLatest(out latest, out avail, out err))
                {
                    Console.WriteLine("Update check failed: " + err);
                    return 1;
                }
                Console.WriteLine(string.Format("current={0};newest={1};updateAvailable={2}", LauncherConfig.AppVersion, latest, avail));
                return avail ? 10 : 0;
            }
            if (cmd == "--update")
            {
                string tgt = args.Length > 1 ? UpdateManager.NormalizeTarget(args[1]) : "all";
                UpdateManager.LaunchUpdater(tgt);
                return 0;
            }
            if (cmd == "--status")
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                bool running = LauncherApp.IsDaemonRunning();
                string cfgPath = args.Length > 1 ? args[1] : LauncherConfig.DefaultConfigPath();
                LauncherConfig cfg = LauncherConfig.LoadOrSeed(cfgPath);
                bool hostsDisabled = NativeHostsManager.IsDisabled();
                Console.WriteLine(string.Format("running={0};replaceStart={1};taskbarBtn={2};admin={3};leftWidget={4};rightWidget={5};hostsDisabled={6};gpuPref={7};config={8}",
                    running, cfg.ReplaceStartMenu, cfg.ReplaceTaskbarStartButton, NativeHostsManager.IsAdministrator(), cfg.LeftWidget, cfg.RightWidget, hostsDisabled, cfg.PreferDedicatedGpu, cfgPath));
                return running ? 0 : 1;
            }
            if (cmd == "--panic")
            {
                PanicMode.RunInteractive(null, false);
                return 0;
            }
            if (cmd == "--panic-run")
            {
                PanicMode.ExecuteImmediate(null, false);
                return 0;
            }
            return 2;
        }
    }

    internal static class PanicMode
    {
        private const string PanicMutexName = "Local\\KarioWindowsTweaksPanic";
        public static int ConfirmDelaySeconds = 5;
        private static int _triggered;
        private static int _promptApproved;
        private static int _secondsLeft;
        private static bool _alreadyAdmin;
        private static bool _isDarkTheme;
        private static int _dpi = 96;
        private static IntPtr _dlgHwnd;
        private static IntPtr _yesBtnHwnd;
        private static IntPtr _cancelBtnHwnd;
        private static IntPtr _fontTitle;
        private static IntPtr _fontBody;
        private static IntPtr _fontBold;
        private static IntPtr _shieldIcon;
        private static PanicNative.WndProc _wndProcRef;

        private static readonly string[] StopEventNames = new string[]
        {
            "Local\\KarioAnimetaStop",
            "Local\\KarioWorkspaceStop",
            "Local\\WindowsTweaksShortcutsStop",
            "Local\\WindowsTweaksLauncherStop"
        };

        private static readonly string[] TweakProcessNames = new string[]
        {
            "animeta",
            "workspace",
            "shortcuts",
            "shortcuts-ui",
            "launcher"
        };

        private static readonly string[] StartupNames = new string[]
        {
            "WindowsTweaksWorkspace",
            "WindowsTweaksShortcuts",
            "WindowsTweaksLauncher",
            "WindowsTweaksAnimeta",
            "KarioWorkspace"
        };

        public static void TriggerAsync(Action localCleanup)
        {
            if (Interlocked.CompareExchange(ref _triggered, 1, 0) != 0) return;
            Thread t = new Thread(delegate()
            {
                RunInteractive(localCleanup, true);
            });
            t.IsBackground = false;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        public static void RunInteractive(Action localCleanup, bool exitProcessWhenDone)
        {
            bool createdNew = false;
            Mutex gate = null;
            bool approved = false;
            try
            {
                gate = new Mutex(true, PanicMutexName, out createdNew);
                if (!createdNew)
                {
                    Thread.Sleep(350);
                    return;
                }

                bool isAdmin = NativeHostsManager.IsAdministrator();
                approved = ShowConfirmPrompt(isAdmin);
                if (!approved) return;

                if (!isAdmin)
                {
                    string selfExe = Process.GetCurrentProcess().MainModule.FileName;
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo
                        {
                            FileName = selfExe,
                            Arguments = "--panic-run",
                            WindowStyle = ProcessWindowStyle.Hidden,
                            UseShellExecute = true,
                            Verb = "runas"
                        };
                        using (Process p = Process.Start(psi))
                        {
                            if (p != null) p.WaitForExit(30000);
                        }
                        if (exitProcessWhenDone) Environment.Exit(0);
                        return;
                    }
                    catch
                    {
                        ExecuteCore(localCleanup, false, exitProcessWhenDone);
                        return;
                    }
                }

                ExecuteCore(localCleanup, true, exitProcessWhenDone);
            }
            catch { }
            finally
            {
                if (gate != null)
                {
                    if (createdNew) { try { gate.ReleaseMutex(); } catch { } }
                    gate.Dispose();
                }
                if (!approved)
                {
                    Interlocked.Exchange(ref _triggered, 0);
                }
            }
        }

        public static void ExecuteImmediate(Action localCleanup, bool exitProcessWhenDone)
        {
            ExecuteCore(localCleanup, NativeHostsManager.IsAdministrator(), exitProcessWhenDone);
        }

        private static void ExecuteCore(Action localCleanup, bool canElevate, bool exitProcessWhenDone)
        {
            try
            {
                try { if (localCleanup != null) localCleanup(); } catch { }

                DisableTweaksStartupAndConfigs(canElevate);
                RestoreNativeStartHosts(canElevate);
                StopAllOtherTweakProcesses(canElevate);
                UncloakAndUnhideStuckWindows();
                RestoreVisualDefaultsInline();

                try
                {
                    PanicNative.Beep(880, 70);
                    PanicNative.Beep(587, 110);
                }
                catch { }
            }
            catch { }
            finally
            {
                if (exitProcessWhenDone)
                {
                    Environment.Exit(0);
                }
            }
        }

        public static bool ShowConfirmPrompt(bool alreadyAdmin)
        {
            _alreadyAdmin = alreadyAdmin;
            _promptApproved = 0;
            _secondsLeft = Math.Max(1, ConfirmDelaySeconds);
            _isDarkTheme = DetectDarkTheme();

            IntPtr screenDc = PanicNative.GetDC(IntPtr.Zero);
            _dpi = screenDc != IntPtr.Zero ? PanicNative.GetDeviceCaps(screenDc, 90) : 96;
            if (_dpi <= 0) _dpi = 96;
            if (screenDc != IntPtr.Zero) PanicNative.ReleaseDC(IntPtr.Zero, screenDc);

            string clsName = "WTPanicDlg_" + Process.GetCurrentProcess().Id + "_" + Environment.TickCount;
            IntPtr hInst = PanicNative.GetModuleHandle(null);
            _wndProcRef = new PanicNative.WndProc(DlgWndProc);

            PanicNative.PN_WNDCLASSEX wc = new PanicNative.PN_WNDCLASSEX();
            wc.cbSize = Marshal.SizeOf(typeof(PanicNative.PN_WNDCLASSEX));
            wc.style = 0x0003;
            wc.lpfnWndProc = _wndProcRef;
            wc.hInstance = hInst;
            wc.hCursor = PanicNative.LoadCursor(IntPtr.Zero, new IntPtr(32512));
            wc.lpszClassName = clsName;

            if (PanicNative.RegisterClassEx(ref wc) == 0) return false;

            _fontTitle = CreateUiFont(S(20), 600);
            _fontBody = CreateUiFont(S(14), 400);
            _fontBold = CreateUiFont(S(14), 600);
            _shieldIcon = PanicNative.LoadImage(IntPtr.Zero, new IntPtr(32518), 1, S(16), S(16), 0x8000);

            try
            {
                uint exStyle = 0x00000008u | 0x00040000u;
                uint style = 0x80000000u | 0x00C00000u | 0x00080000u;

                int clientW = S(460);
                int clientH = S(196);
                PanicNative.PN_RECT wr = new PanicNative.PN_RECT { Left = 0, Top = 0, Right = clientW, Bottom = clientH };
                PanicNative.AdjustWindowRectEx(ref wr, style, false, exStyle);
                int winW = wr.Right - wr.Left;
                int winH = wr.Bottom - wr.Top;

                PanicNative.PN_RECT wa;
                PanicNative.SystemParametersInfoRect(0x0030, 0, out wa, 0);
                int x = wa.Left + Math.Max(0, (wa.Right - wa.Left - winW) / 2);
                int y = wa.Top + Math.Max(0, (wa.Bottom - wa.Top - winH) / 2);

                _dlgHwnd = PanicNative.CreateWindowEx(
                    exStyle, clsName, "Windows Tweaks - Emergency Panic", style,
                    x, y, winW, winH, IntPtr.Zero, IntPtr.Zero, hInst, IntPtr.Zero);

                if (_dlgHwnd == IntPtr.Zero) return false;

                int darkAttr = _isDarkTheme ? 1 : 0;
                PanicNative.DwmSetWindowAttribute(_dlgHwnd, 20, ref darkAttr, 4);
                int corner = 2;
                PanicNative.DwmSetWindowAttribute(_dlgHwnd, 33, ref corner, 4);

                int btnH = S(34);
                int cancelW = S(108);
                int yesW = S(214);
                int pad = S(20);
                int btnY = clientH - S(16) - btnH;
                int cancelX = clientW - pad - cancelW;
                int yesX = cancelX - S(10) - yesW;

                _yesBtnHwnd = PanicNative.CreateWindowEx(
                    0, "BUTTON", "", 0x5001000Bu,
                    yesX, btnY, yesW, btnH, _dlgHwnd, new IntPtr(101), hInst, IntPtr.Zero);
                _cancelBtnHwnd = PanicNative.CreateWindowEx(
                    0, "BUTTON", "", 0x5001000Bu,
                    cancelX, btnY, cancelW, btnH, _dlgHwnd, new IntPtr(102), hInst, IntPtr.Zero);

                PanicNative.AllowSetForegroundWindow(0xFFFFFFFFu);
                PanicNative.SetWindowPos(_dlgHwnd, new IntPtr(-1), x, y, winW, winH, 0x0040);
                PanicNative.ShowWindow(_dlgHwnd, 5);
                PanicNative.SetForegroundWindow(_dlgHwnd);
                PanicNative.SetFocus(_yesBtnHwnd);
                PanicNative.SetTimer(_dlgHwnd, new IntPtr(1), 1000, IntPtr.Zero);

                PanicNative.PN_MSG msg;
                while (PanicNative.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
                {
                    if (msg.message == 0x0100)
                    {
                        int vk = msg.wParam.ToInt32();
                        if (vk == 0x1B || vk == 0x4E)
                        {
                            _promptApproved = 0;
                            PanicNative.KillTimer(_dlgHwnd, new IntPtr(1));
                            PanicNative.DestroyWindow(_dlgHwnd);
                            continue;
                        }
                        if (vk == 0x0D || vk == 0x59)
                        {
                            _promptApproved = 1;
                            PanicNative.KillTimer(_dlgHwnd, new IntPtr(1));
                            PanicNative.DestroyWindow(_dlgHwnd);
                            continue;
                        }
                        if (vk == 0x09)
                        {
                            IntPtr cur = PanicNative.GetFocus();
                            PanicNative.SetFocus(cur == _yesBtnHwnd ? _cancelBtnHwnd : _yesBtnHwnd);
                            PanicNative.InvalidateRect(_yesBtnHwnd, IntPtr.Zero, false);
                            PanicNative.InvalidateRect(_cancelBtnHwnd, IntPtr.Zero, false);
                            continue;
                        }
                    }
                    PanicNative.TranslateMessage(ref msg);
                    PanicNative.DispatchMessage(ref msg);
                }

                return _promptApproved != 0;
            }
            finally
            {
                _dlgHwnd = IntPtr.Zero;
                _yesBtnHwnd = IntPtr.Zero;
                _cancelBtnHwnd = IntPtr.Zero;
                if (_fontTitle != IntPtr.Zero) { PanicNative.DeleteObject(_fontTitle); _fontTitle = IntPtr.Zero; }
                if (_fontBody != IntPtr.Zero) { PanicNative.DeleteObject(_fontBody); _fontBody = IntPtr.Zero; }
                if (_fontBold != IntPtr.Zero) { PanicNative.DeleteObject(_fontBold); _fontBold = IntPtr.Zero; }
                PanicNative.UnregisterClass(clsName, hInst);
            }
        }

        private static IntPtr DlgWndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case 0x0014:
                    return new IntPtr(1);

                case 0x000F:
                {
                    PanicNative.PN_PAINTSTRUCT ps;
                    IntPtr hdc = PanicNative.BeginPaint(hwnd, out ps);
                    if (hdc != IntPtr.Zero)
                    {
                        try
                        {
                            PanicNative.PN_RECT rc;
                            PanicNative.GetClientRect(hwnd, out rc);
                            uint bgCol = _isDarkTheme ? 0x00202020u : 0x00F3F3F3u;
                            uint footCol = _isDarkTheme ? 0x00171717u : 0x00E8E8E8u;
                            uint titleCol = _isDarkTheme ? 0x00F5F5F5u : 0x001A1A1Au;
                            uint bodyCol = _isDarkTheme ? 0x00C8C8C8u : 0x00454545u;
                            uint countCol = _isDarkTheme ? 0x0078B8FFu : 0x00B82818u;

                            IntPtr bgBrush = PanicNative.CreateSolidBrush(bgCol);
                            IntPtr footBrush = PanicNative.CreateSolidBrush(footCol);
                            int footTop = rc.Bottom - S(64);
                            PanicNative.PN_RECT topRc = new PanicNative.PN_RECT { Left = 0, Top = 0, Right = rc.Right, Bottom = footTop };
                            PanicNative.PN_RECT botRc = new PanicNative.PN_RECT { Left = 0, Top = footTop, Right = rc.Right, Bottom = rc.Bottom };
                            PanicNative.FillRect(hdc, ref topRc, bgBrush);
                            PanicNative.FillRect(hdc, ref botRc, footBrush);
                            PanicNative.DeleteObject(bgBrush);
                            PanicNative.DeleteObject(footBrush);

                            PanicNative.SetBkMode(hdc, 1);
                            IntPtr oldFont = PanicNative.SelectObject(hdc, _fontTitle);
                            PanicNative.SetTextColor(hdc, titleCol);
                            PanicNative.PN_RECT tr = new PanicNative.PN_RECT { Left = S(20), Top = S(18), Right = rc.Right - S(20), Bottom = S(48) };
                            PanicNative.DrawText(hdc, "Disable All Tweaks & Restore Windows?", -1, ref tr, 0x0010);

                            PanicNative.SelectObject(hdc, _fontBody);
                            PanicNative.SetTextColor(hdc, bodyCol);
                            PanicNative.PN_RECT br = new PanicNative.PN_RECT { Left = S(20), Top = S(50), Right = rc.Right - S(20), Bottom = S(104) };
                            PanicNative.DrawText(hdc,
                                "Stops running tweaks, disables startup tasks, unlocks stuck windows, and restores native Windows defaults.",
                                -1, ref br, 0x0010);

                            PanicNative.SelectObject(hdc, _fontBold);
                            PanicNative.SetTextColor(hdc, countCol);
                            string sub = _alreadyAdmin
                                ? "Auto-confirming in " + _secondsLeft + "s  (Enter = Now, Esc = Cancel)"
                                : "Requests Administrator permission after " + _secondsLeft + "s  (Esc = Cancel)";
                            PanicNative.PN_RECT sr = new PanicNative.PN_RECT { Left = S(20), Top = S(102), Right = rc.Right - S(20), Bottom = footTop - S(4) };
                            PanicNative.DrawText(hdc, sub, -1, ref sr, 0x0010);
                            PanicNative.SelectObject(hdc, oldFont);
                        }
                        finally
                        {
                            PanicNative.EndPaint(hwnd, ref ps);
                        }
                    }
                    return IntPtr.Zero;
                }

                case 0x002B:
                {
                    PanicNative.PN_DRAWITEMSTRUCT dis = (PanicNative.PN_DRAWITEMSTRUCT)Marshal.PtrToStructure(lParam, typeof(PanicNative.PN_DRAWITEMSTRUCT));
                    DrawDialogButton(dis);
                    return new IntPtr(1);
                }

                case 0x0113:
                {
                    if (wParam.ToInt32() == 1)
                    {
                        _secondsLeft--;
                        if (_secondsLeft <= 0)
                        {
                            _promptApproved = 1;
                            PanicNative.KillTimer(hwnd, new IntPtr(1));
                            PanicNative.DestroyWindow(hwnd);
                        }
                        else
                        {
                            if (_yesBtnHwnd != IntPtr.Zero) PanicNative.InvalidateRect(_yesBtnHwnd, IntPtr.Zero, false);
                            PanicNative.PN_RECT sr = new PanicNative.PN_RECT { Left = S(20), Top = S(100), Right = S(440), Bottom = S(130) };
                            PanicNative.InvalidateRect(hwnd, ref sr, false);
                        }
                    }
                    return IntPtr.Zero;
                }

                case 0x0111:
                {
                    int id = wParam.ToInt32() & 0xFFFF;
                    if (id == 101 || id == 102)
                    {
                        _promptApproved = (id == 101) ? 1 : 0;
                        PanicNative.KillTimer(hwnd, new IntPtr(1));
                        PanicNative.DestroyWindow(hwnd);
                    }
                    return IntPtr.Zero;
                }

                case 0x0010:
                {
                    _promptApproved = 0;
                    PanicNative.KillTimer(hwnd, new IntPtr(1));
                    PanicNative.DestroyWindow(hwnd);
                    return IntPtr.Zero;
                }

                case 0x0002:
                {
                    PanicNative.PostQuitMessage(0);
                    return IntPtr.Zero;
                }
            }
            return PanicNative.DefWindowProc(hwnd, msg, wParam, lParam);
        }

        private static void DrawDialogButton(PanicNative.PN_DRAWITEMSTRUCT dis)
        {
            bool isYes = dis.CtlID == 101;
            bool pressed = (dis.itemState & 0x0001) != 0;
            bool focused = (dis.itemState & 0x0010) != 0;

            uint fillCol, borderCol, textCol;
            if (isYes)
            {
                fillCol = pressed ? 0x0018229Au : 0x001C2BC4u;
                borderCol = focused ? 0x00FFFFFFu : 0x003040E0u;
                textCol = 0x00FFFFFFu;
            }
            else
            {
                fillCol = _isDarkTheme ? (pressed ? 0x003D3D3Du : 0x002F2F2Fu) : (pressed ? 0x00E0E0E0u : 0x00FFFFFFu);
                borderCol = focused ? (_isDarkTheme ? 0x00D0D0D0u : 0x00303030u) : (_isDarkTheme ? 0x004A4A4Au : 0x00C8C8C8u);
                textCol = _isDarkTheme ? 0x00F2F2F2u : 0x001A1A1Au;
            }

            IntPtr pen = PanicNative.CreatePen(0, 1, borderCol);
            IntPtr brush = PanicNative.CreateSolidBrush(fillCol);
            IntPtr oldPen = PanicNative.SelectObject(dis.hDC, pen);
            IntPtr oldBrush = PanicNative.SelectObject(dis.hDC, brush);
            IntPtr oldFont = PanicNative.SelectObject(dis.hDC, isYes ? _fontBold : _fontBody);

            PanicNative.RoundRect(dis.hDC, dis.rcItem.Left, dis.rcItem.Top, dis.rcItem.Right, dis.rcItem.Bottom, S(6), S(6));
            PanicNative.SetBkMode(dis.hDC, 1);
            PanicNative.SetTextColor(dis.hDC, textCol);

            PanicNative.PN_RECT tr = dis.rcItem;
            string label;
            if (isYes)
            {
                label = (_alreadyAdmin ? "Restore Defaults \u00B7 " : "Restore (Admin) \u00B7 ") + _secondsLeft + "s";
                if (!_alreadyAdmin && _shieldIcon != IntPtr.Zero)
                {
                    int iconSz = S(16);
                    int ix = dis.rcItem.Left + S(14);
                    int iy = dis.rcItem.Top + Math.Max(0, (dis.rcItem.Bottom - dis.rcItem.Top - iconSz) / 2);
                    PanicNative.DrawIconEx(dis.hDC, ix, iy, _shieldIcon, iconSz, iconSz, 0, IntPtr.Zero, 0x0003);
                    tr.Left += S(22);
                }
            }
            else
            {
                label = "Cancel (Esc)";
            }

            PanicNative.DrawText(dis.hDC, label, -1, ref tr, 0x0001 | 0x0004 | 0x0020);
            PanicNative.SelectObject(dis.hDC, oldFont);
            PanicNative.SelectObject(dis.hDC, oldBrush);
            PanicNative.SelectObject(dis.hDC, oldPen);
            PanicNative.DeleteObject(brush);
            PanicNative.DeleteObject(pen);
        }

        private static int S(int px)
        {
            return (int)Math.Round(px * _dpi / 96.0);
        }

        private static IntPtr CreateUiFont(int height, int weight)
        {
            return PanicNative.CreateFont(-height, 0, 0, 0, weight, 0, 0, 0, 1, 0, 0, 5, 0, "Segoe UI");
        }

        private static bool DetectDarkTheme()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AppsUseLightTheme");
                        if (v != null) return Convert.ToInt32(v) == 0;
                    }
                }
            }
            catch { }
            return true;
        }

        public static void DisableConfigsInDir(string cfgDir)
        {
            if (string.IsNullOrEmpty(cfgDir) || !Directory.Exists(cfgDir)) return;
            try
            {
                string animetaCfg = System.IO.Path.Combine(cfgDir, "animeta.json");
                if (File.Exists(animetaCfg))
                {
                    string raw = File.ReadAllText(animetaCfg, Encoding.UTF8);
                    string next = System.Text.RegularExpressions.Regex.Replace(
                        raw,
                        @"(""enabled""\s*:\s*)true\b",
                        "${1}false",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (!string.Equals(raw, next, StringComparison.Ordinal))
                        File.WriteAllText(animetaCfg, next, Encoding.UTF8);
                }
            }
            catch { }

            try
            {
                string launcherCfg = System.IO.Path.Combine(cfgDir, "launcher.json");
                if (File.Exists(launcherCfg))
                {
                    string raw = File.ReadAllText(launcherCfg, Encoding.UTF8);
                    string next = System.Text.RegularExpressions.Regex.Replace(
                        raw,
                        @"(""(?:replaceStartMenu|replaceTaskbarStartButton)""\s*:\s*)true\b",
                        "${1}false",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (!string.Equals(raw, next, StringComparison.Ordinal))
                        File.WriteAllText(launcherCfg, next, Encoding.UTF8);
                }
            }
            catch { }
        }

        private static void DisableTweaksStartupAndConfigs(bool canElevate)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (k != null)
                    {
                        for (int i = 0; i < StartupNames.Length; i++)
                        {
                            try { k.DeleteValue(StartupNames[i], false); } catch { }
                        }
                    }
                }
            }
            catch { }

            for (int i = 0; i < StartupNames.Length; i++)
            {
                try
                {
                    if (RunHiddenTool("schtasks.exe", "/Query /TN \"" + StartupNames[i] + "\"", 3000, false) != 0) continue;
                    int rc = RunHiddenTool("schtasks.exe", "/Delete /TN \"" + StartupNames[i] + "\" /F", 5000, false);
                    if (rc != 0 && canElevate && !NativeHostsManager.IsAdministrator())
                    {
                        RunHiddenTool("schtasks.exe", "/Delete /TN \"" + StartupNames[i] + "\" /F", 8000, true);
                    }
                }
                catch { }
            }

            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                HashSet<string> dirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                dirs.Add(System.IO.Path.Combine(baseDir, "config"));
                dirs.Add(System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, "..", "config")));
                dirs.Add(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "config"));
                foreach (string d in dirs) DisableConfigsInDir(d);
            }
            catch { }
        }

        private static int RunHiddenTool(string exe, string args, int timeoutMs, bool runAs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = args,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    UseShellExecute = runAs,
                    CreateNoWindow = !runAs
                };
                if (runAs) psi.Verb = "runas";
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return -1;
                    if (!p.WaitForExit(timeoutMs)) return -1;
                    return p.ExitCode;
                }
            }
            catch { return -1; }
        }

        private static void UncloakAndUnhideStuckWindows()
        {
            try
            {
                PanicNative.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                {
                    if (hwnd == IntPtr.Zero || !PanicNative.IsWindow(hwnd)) return true;
                    StringBuilder sb = new StringBuilder(64);
                    PanicNative.GetClassName(hwnd, sb, sb.Capacity);
                    string cls = sb.ToString();
                    if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                        cls == "Progman" || cls == "WorkerW" || cls == "AnimetaOverlayWnd" ||
                        cls == "AnimetaPreviewOverlay")
                    {
                        return true;
                    }

                    int zero = 0;
                    PanicNative.DwmSetWindowAttribute(hwnd, 3, ref zero, sizeof(int));

                    int cloaked = 0;
                    if (PanicNative.DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && (cloaked & 1) != 0)
                    {
                        PanicNative.DwmSetWindowAttribute(hwnd, 13, ref zero, sizeof(int));
                    }

                    long ex = PanicNative.GetWindowLongPtr(hwnd, -20);
                    if ((ex & 0x00080000L) != 0 && PanicNative.IsWindowVisible(hwnd))
                    {
                        uint key; byte alpha; uint flags;
                        if (PanicNative.GetLayeredWindowAttributes(hwnd, out key, out alpha, out flags) &&
                            (flags & 2) != 0 && alpha == 0)
                        {
                            PanicNative.SetLayeredWindowAttributes(hwnd, 0, 255, 2);
                            PanicNative.RedrawWindow(hwnd, IntPtr.Zero, IntPtr.Zero, 0x0001 | 0x0004 | 0x0080 | 0x0400);
                        }
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
        }

        private static void RestoreVisualDefaultsInline()
        {
            try
            {
                PanicNative.PN_ANIMATIONINFO ai = new PanicNative.PN_ANIMATIONINFO();
                ai.cbSize = (uint)Marshal.SizeOf(typeof(PanicNative.PN_ANIMATIONINFO));
                ai.iMinAnimate = 1;
                PanicNative.SystemParametersInfoAnim(0x0049, ai.cbSize, ref ai, 0x0003);

                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Control Panel\Desktop\WindowMetrics"))
                {
                    if (k != null) k.SetValue("MinAnimate", "1", RegistryValueKind.String);
                }
                SetDefaultApplied(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects\AnimateMinMax", 1);

                PanicNative.SystemParametersInfoPtr(0x1025, 0, new IntPtr(1), 0x0003);
                SetDefaultApplied(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects\DropShadow", 1);

                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\WindowsTweaks\Animeta", true))
                {
                    if (k != null)
                    {
                        try { k.DeleteValue("SavedMinAnimate", false); } catch { }
                        try { k.DeleteValue("SavedDropShadow", false); } catch { }
                    }
                }
            }
            catch { }
        }

        private static void SetDefaultApplied(string regPath, int val)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(regPath))
                {
                    if (k != null) k.SetValue("DefaultApplied", val, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        private static void RestoreNativeStartHosts(bool canElevate)
        {
            try
            {
                if (!NativeHostsManager.IsDisabled()) return;
                if (NativeHostsManager.IsAdministrator())
                {
                    NativeHostsManager.Enable(NativeHostsManager.DiscoverTargets(), NativeHostsManager.BackupDir(), Registry.LocalMachine, NativeHostsManager.DefaultIfeoSubKey, true);
                }
                else if (canElevate)
                {
                    string selfExe = Process.GetCurrentProcess().MainModule.FileName;
                    RunHiddenTool(selfExe, "--enable-native-hosts", 15000, true);
                }
            }
            catch { }
        }

        private static void StopAllOtherTweakProcesses(bool canElevate)
        {
            for (int i = 0; i < StopEventNames.Length; i++)
            {
                try
                {
                    using (EventWaitHandle ev = EventWaitHandle.OpenExisting(StopEventNames[i]))
                    {
                        ev.Set();
                    }
                }
                catch { }
            }

            Thread.Sleep(350);

            int selfPid = Process.GetCurrentProcess().Id;
            List<int> elevatedPids = new List<int>();
            for (int i = 0; i < TweakProcessNames.Length; i++)
            {
                Process[] procs = new Process[0];
                try { procs = Process.GetProcessesByName(TweakProcessNames[i]); } catch { }
                for (int j = 0; j < procs.Length; j++)
                {
                    Process p = procs[j];
                    try
                    {
                        if (p.Id == selfPid) continue;
                        p.Kill();
                        p.WaitForExit(500);
                    }
                    catch
                    {
                        try { if (p.Id != selfPid) elevatedPids.Add(p.Id); } catch { }
                    }
                }
            }

            if (elevatedPids.Count > 0 && canElevate && !NativeHostsManager.IsAdministrator())
            {
                try
                {
                    StringBuilder sb = new StringBuilder("/F");
                    for (int i = 0; i < elevatedPids.Count; i++) sb.Append(" /PID ").Append(elevatedPids[i]);
                    RunHiddenTool("taskkill.exe", sb.ToString(), 5000, true);
                }
                catch { }
            }
        }

        private static class PanicNative
        {
            public delegate IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
            public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

            [StructLayout(LayoutKind.Sequential)] public struct PN_RECT { public int Left, Top, Right, Bottom; }
            [StructLayout(LayoutKind.Sequential)] public struct PN_POINT { public int X, Y; }
            [StructLayout(LayoutKind.Sequential)] public struct PN_MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public PN_POINT pt; }
            [StructLayout(LayoutKind.Sequential)] public struct PN_ANIMATIONINFO { public uint cbSize; public int iMinAnimate; }

            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
            public struct PN_WNDCLASSEX
            {
                public int cbSize;
                public uint style;
                public WndProc lpfnWndProc;
                public int cbClsExtra;
                public int cbWndExtra;
                public IntPtr hInstance;
                public IntPtr hIcon;
                public IntPtr hCursor;
                public IntPtr hbrBackground;
                public string lpszMenuName;
                public string lpszClassName;
                public IntPtr hIconSm;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct PN_PAINTSTRUCT
            {
                public IntPtr hdc;
                public int fErase;
                public PN_RECT rcPaint;
                public int fRestore;
                public int fIncUpdate;
                public int r0, r1, r2, r3, r4, r5, r6, r7;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct PN_DRAWITEMSTRUCT
            {
                public uint CtlType;
                public uint CtlID;
                public uint itemID;
                public uint itemAction;
                public uint itemState;
                public IntPtr hwndItem;
                public IntPtr hDC;
                public PN_RECT rcItem;
                public IntPtr itemData;
            }

            [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string lpModuleName);
            [DllImport("kernel32.dll")] public static extern bool Beep(uint dwFreq, uint dwDuration);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern ushort RegisterClassEx(ref PN_WNDCLASSEX lpwcx);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool UnregisterClass(string lpClassName, IntPtr hInstance);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int X, int Y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);
            [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern void PostQuitMessage(int nExitCode);
            [DllImport("user32.dll")] public static extern int GetMessage(out PN_MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);
            [DllImport("user32.dll")] public static extern bool TranslateMessage(ref PN_MSG lpMsg);
            [DllImport("user32.dll")] public static extern IntPtr DispatchMessage(ref PN_MSG lpMsg);
            [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
            [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern bool AllowSetForegroundWindow(uint dwProcessId);
            [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
            [DllImport("user32.dll")] public static extern IntPtr SetFocus(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern IntPtr GetFocus();
            [DllImport("user32.dll")] public static extern IntPtr SetTimer(IntPtr hWnd, IntPtr nIDEvent, uint uElapse, IntPtr lpTimerFunc);
            [DllImport("user32.dll")] public static extern bool KillTimer(IntPtr hWnd, IntPtr uIDEvent);
            [DllImport("user32.dll")] public static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);
            [DllImport("user32.dll")] public static extern bool InvalidateRect(IntPtr hWnd, ref PN_RECT lpRect, bool bErase);
            [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr hWnd, out PN_RECT lpRect);
            [DllImport("user32.dll")] public static extern bool AdjustWindowRectEx(ref PN_RECT lpRect, uint dwStyle, bool bMenu, uint dwExStyle);
            [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")] public static extern bool SystemParametersInfoRect(uint uiAction, uint uiParam, out PN_RECT pvParam, uint fWinIni);
            [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")] public static extern bool SystemParametersInfoAnim(uint uiAction, uint uiParam, ref PN_ANIMATIONINFO pvParam, uint fWinIni);
            [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")] public static extern bool SystemParametersInfoPtr(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadImage(IntPtr hInst, IntPtr lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);
            [DllImport("user32.dll")] public static extern bool DrawIconEx(IntPtr hdc, int xLeft, int yTop, IntPtr hIcon, int cxWidth, int cyWidth, uint istepIfAniCur, IntPtr hbrFlickerFreeDraw, uint diFlags);
            [DllImport("user32.dll")] public static extern IntPtr BeginPaint(IntPtr hwnd, out PN_PAINTSTRUCT lpPaint);
            [DllImport("user32.dll")] public static extern bool EndPaint(IntPtr hWnd, ref PN_PAINTSTRUCT lpPaint);
            [DllImport("user32.dll")] public static extern int FillRect(IntPtr hDC, ref PN_RECT lprc, IntPtr hbr);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int DrawText(IntPtr hDC, string lpchText, int nCount, ref PN_RECT lpRect, uint uFormat);
            [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
            [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
            [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);
            [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
            [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
            public static long GetWindowLongPtr(IntPtr hWnd, int nIndex) { return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex).ToInt64() : GetWindowLong32(hWnd, nIndex); }
            [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);
            [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);
            [DllImport("user32.dll")] public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
            [DllImport("gdi32.dll")] public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateSolidBrush(uint crColor);
            [DllImport("gdi32.dll")] public static extern IntPtr CreatePen(int fnPenStyle, int nWidth, uint crColor);
            [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
            [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);
            [DllImport("gdi32.dll")] public static extern bool RoundRect(IntPtr hdc, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidth, int nHeight);
            [DllImport("gdi32.dll")] public static extern int SetBkMode(IntPtr hdc, int iBkMode);
            [DllImport("gdi32.dll")] public static extern uint SetTextColor(IntPtr hdc, uint crColor);
            [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateFont(int nHeight, int nWidth, int nEscapement, int nOrientation, int fnWeight, uint fdwItalic, uint fdwUnderline, uint fdwStrikeOut, uint fdwCharSet, uint fdwOutputPrecision, uint fdwClipPrecision, uint fdwQuality, uint fdwPitchAndFamily, string lpszFace);
            [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);
            [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);
        }
    }
}
