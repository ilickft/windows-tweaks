using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace WindowsTweaks.Animeta
{
    internal static class Native
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;

        public const int WM_DESTROY = 0x0002;
        public const int WM_TIMER = 0x0113;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_QUIT = 0x0012;
        public const int WM_APP = 0x8000;

        public const int WM_APP_PRECAPTURE = WM_APP + 1;
        public const int WM_APP_WINEVENT = WM_APP + 2;
        public const int WM_APP_PREVIEW = WM_APP + 3;
        public const int WM_APP_PREP_OPEN = WM_APP + 4;
        public const int WM_APP_PLAY_OPEN = WM_APP + 5;
        public const int WM_APP_WAKE = WM_APP + 6;

        public const uint PM_REMOVE = 0x0001;
        public const uint INFINITE = 0xFFFFFFFF;
        public const uint QS_ALLINPUT = 0x04FF;
        public const uint MWMO_INPUTAVAILABLE = 0x0004;

        public const int VK_BACK = 0x08;
        public const int VK_RETURN = 0x0D;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_ESCAPE = 0x1B;
        public const int VK_SPACE = 0x20;
        public const int VK_DOWN = 0x28;
        public const int VK_F4 = 0x73;
        public const int VK_F11 = 0x7A;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;

        public const int QUNS_BUSY = 2;
        public const int QUNS_RUNNING_D3D_FULL_SCREEN = 3;
        public const int QUNS_PRESENTATION_MODE = 4;

        public const uint LLKHF_ALTDOWN = 0x20;

        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_SYSTEM_MOVESIZEEND = 0x000B;
        public const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
        public const uint EVENT_SYSTEM_MINIMIZEEND = 0x0017;
        public const uint EVENT_OBJECT_CREATE = 0x8000;
        public const uint EVENT_OBJECT_DESTROY = 0x8001;
        public const uint EVENT_OBJECT_SHOW = 0x8002;
        public const uint EVENT_OBJECT_HIDE = 0x8003;
        public const int OBJID_WINDOW = 0;
        public const int CHILDID_SELF = 0;

        public const int GWL_STYLE = -16;
        public const int GWL_EXSTYLE = -20;
        public const long WS_CHILD = 0x40000000L;
        public const long WS_CAPTION = 0x00C00000L;
        public const long WS_THICKFRAME = 0x00040000L;
        public const long WS_POPUP = 0x80000000L;
        public const long WS_EX_TOPMOST = 0x00000008L;
        public const long WS_EX_TRANSPARENT = 0x00000020L;
        public const long WS_EX_TOOLWINDOW = 0x00000080L;
        public const long WS_EX_LAYERED = 0x00080000L;
        public const long WS_EX_APPWINDOW = 0x00040000L;
        public const long WS_EX_NOACTIVATE = 0x08000000L;
        public const long WS_EX_NOREDIRECTIONBITMAP = 0x00200000L;

        public const uint GW_OWNER = 4;
        public const uint GA_ROOT = 2;

        public const uint LWA_ALPHA = 0x00000002;
        public const uint ULW_ALPHA = 0x00000002;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;
        public const uint PW_RENDERFULLCONTENT = 0x00000002;

        public const int SW_HIDE = 0;
        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_RESTORE = 9;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_FRAMECHANGED = 0x0020;

        public const uint RDW_INVALIDATE = 0x0001;
        public const uint RDW_ERASE = 0x0004;
        public const uint RDW_ALLCHILDREN = 0x0080;
        public const uint RDW_UPDATENOW = 0x0100;
        public const uint RDW_FRAME = 0x0400;

        public const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;
        public const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        public const int DWMWA_CLOAK = 13;
        public const int DWMWA_CLOAKED = 14;
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

        public const uint SPI_GETANIMATION = 0x0048;
        public const uint SPI_SETANIMATION = 0x0049;
        public const uint SPI_GETDROPSHADOW = 0x1024;
        public const uint SPI_SETDROPSHADOW = 0x1025;
        public const uint SPIF_UPDATEINIFILE = 0x0001;
        public const uint SPIF_SENDCHANGE = 0x0002;

        public const uint MONITOR_DEFAULTTONEAREST = 2;
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;
        public const uint SRCCOPY = 0x00CC0020;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx; public int cy; }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }
        }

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
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public uint bmiColors;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ANIMATIONINFO
        {
            public uint cbSize;
            public int iMinAnimate;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct MONITORINFO
        {
            public uint cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct WNDCLASSEX
        {
            public uint cbSize;
            public uint style;
            public WndProcDelegate lpfnWndProc;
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
        public struct PROPERTYKEY
        {
            public Guid fmtid;
            public uint pid;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct PROPVARIANT
        {
            [FieldOffset(0)] public ushort vt;
            [FieldOffset(8)] public IntPtr pwszVal;
        }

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

        public static readonly PROPERTYKEY PKEY_AppUserModel_ID = new PROPERTYKEY
        {
            fmtid = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"),
            pid = 5
        };

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
        public interface IPropertyStore
        {
            int GetCount(out uint cProps);
            int GetAt(uint iProp, out PROPERTYKEY pkey);
            [PreserveSig]
            int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);
            int SetValue(ref PROPERTYKEY key, ref PROPVARIANT pv);
            int Commit();
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B")]
        public interface IVirtualDesktopManager
        {
            [PreserveSig]
            int IsWindowOnCurrentVirtualDesktop(IntPtr topLevelWindow, [MarshalAs(UnmanagedType.Bool)] out bool onCurrentDesktop);
            [PreserveSig]
            int GetWindowDesktopId(IntPtr topLevelWindow, out Guid desktopId);
            [PreserveSig]
            int MoveWindowToDesktop(IntPtr topLevelWindow, ref Guid desktopId);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
        public interface IServiceProvider10
        {
            [PreserveSig]
            int QueryService(ref Guid guidService, ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObject);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIInspectable), Guid("372E1D3B-38D3-42E4-A15B-8AB2B178F513")]
        public interface IApplicationView
        {
            [PreserveSig] int SetFocus();
            [PreserveSig] int SwitchTo();
            [PreserveSig] int TryInvokeBack(IntPtr callback);
            [PreserveSig] int GetThumbnailWindow(out IntPtr hwnd);
            [PreserveSig] int GetMonitor(out IntPtr immersiveMonitor);
            [PreserveSig] int GetVisibility(out int visibility);
            [PreserveSig] int SetCloak(int cloakType, int unknown);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
        public interface IApplicationViewCollection
        {
            int GetViews(out IntPtr array);
            int GetViewsByZOrder(out IntPtr array);
            int GetViewsByAppUserModelId(string id, out IntPtr array);
            [PreserveSig]
            int GetViewForHwnd(IntPtr hwnd, out IApplicationView view);
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        public static extern uint GetCurrentThreadId();

        [DllImport("kernel32.dll")]
        public static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AttachConsole(uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool QueryFullProcessImageName(IntPtr hProcess, uint dwFlags, StringBuilder lpExeName, ref int lpdwSize);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        public static extern bool PeekMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax, uint wRemoveMsg);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostThreadMessage(uint idThread, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint MsgWaitForMultipleObjectsEx(uint nCount, IntPtr[] pHandles, uint dwMilliseconds, uint dwWakeMask, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

        public static long GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex).ToInt64() : GetWindowLong32(hWnd, nIndex);
        }

        public static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, long dwNewLong)
        {
            return IntPtr.Size == 8
                ? SetWindowLongPtr64(hWnd, nIndex, new IntPtr(dwNewLong))
                : new IntPtr(SetWindowLong32(hWnd, nIndex, unchecked((int)dwNewLong)));
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hWnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, uint crKey, ref BLENDFUNCTION pblend, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT Point);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromRect(ref RECT lprc, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref ANIMATIONINFO pvParam, uint fWinIni);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, out int pvParam, uint fWinIni);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle,
            int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);

        [DllImport("gdi32.dll")]
        public static extern bool GdiFlush();

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int attrValue, int attrSize);

        [DllImport("shell32.dll")]
        public static extern int SHGetPropertyStoreForWindow(IntPtr hwnd, ref Guid iid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

        [DllImport("shell32.dll")]
        public static extern int SHQueryUserNotificationState(out int pquns);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SHGetFileInfo(IntPtr pidl, uint dwFileAttributes, ref SHFILEINFOW psfi, uint cbSizeFileInfo, uint uFlags);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern int SHGetNameFromIDList(IntPtr pidl, int sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);

        [DllImport("ole32.dll")]
        public static extern int PropVariantClear(ref PROPVARIANT pvar);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uMilliseconds);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uMilliseconds);

        public static string GetProcessExePath(uint pid)
        {
            if (pid == 0) return string.Empty;
            IntPtr h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (h == IntPtr.Zero) return string.Empty;
            try
            {
                StringBuilder sb = new StringBuilder(512);
                int cap = sb.Capacity;
                if (QueryFullProcessImageName(h, 0, sb, ref cap))
                {
                    return sb.ToString();
                }
            }
            catch { }
            finally
            {
                CloseHandle(h);
            }
            return string.Empty;
        }

        public static string GetWindowAumid(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return string.Empty;
            try
            {
                Guid iid = new Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99");
                object storeObj;
                if (SHGetPropertyStoreForWindow(hwnd, ref iid, out storeObj) == 0 && storeObj is IPropertyStore)
                {
                    IPropertyStore store = (IPropertyStore)storeObj;
                    PROPERTYKEY key = PKEY_AppUserModel_ID;
                    PROPVARIANT pv;
                    if (store.GetValue(ref key, out pv) == 0)
                    {
                        try
                        {
                            if (pv.vt == 31 && pv.pwszVal != IntPtr.Zero) // VT_LPWSTR
                            {
                                return Marshal.PtrToStringUni(pv.pwszVal) ?? string.Empty;
                            }
                        }
                        finally
                        {
                            PropVariantClear(ref pv);
                        }
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        public static bool GetExtendedFrameBounds(IntPtr hwnd, out RECT rect)
        {
            rect = new RECT();
            try
            {
                if (DwmGetWindowAttribute(hwnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rect, Marshal.SizeOf(typeof(RECT))) == 0 &&
                    rect.Width > 0 && rect.Height > 0)
                {
                    return true;
                }
            }
            catch { }
            return GetWindowRect(hwnd, out rect) && rect.Width > 0 && rect.Height > 0;
        }

        public static bool TryGetMinAnimate(out bool enabled)
        {
            enabled = true;
            ANIMATIONINFO ai = new ANIMATIONINFO();
            ai.cbSize = (uint)Marshal.SizeOf(typeof(ANIMATIONINFO));
            if (SystemParametersInfo(SPI_GETANIMATION, ai.cbSize, ref ai, 0))
            {
                enabled = ai.iMinAnimate != 0;
                return true;
            }
            return false;
        }

        public static bool SetMinAnimate(bool enabled)
        {
            ANIMATIONINFO ai = new ANIMATIONINFO();
            ai.cbSize = (uint)Marshal.SizeOf(typeof(ANIMATIONINFO));
            ai.iMinAnimate = enabled ? 1 : 0;
            return SystemParametersInfo(SPI_SETANIMATION, ai.cbSize, ref ai, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
        }

        public static bool TryGetDropShadow(out bool enabled)
        {
            enabled = true;
            int val = 0;
            if (SystemParametersInfo(SPI_GETDROPSHADOW, 0, out val, 0))
            {
                enabled = val != 0;
                return true;
            }
            return false;
        }

        public static bool SetDropShadow(bool enabled)
        {
            return SystemParametersInfo(
                SPI_SETDROPSHADOW,
                0,
                enabled ? new IntPtr(1) : IntPtr.Zero,
                SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
        }

        public static void TrimWorkingSet()
        {
            try
            {
                SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1));
            }
            catch { }
        }
    }

    internal enum AnimationSlot
    {
        Open = 0,
        Minimize = 1,
        CloseTaskbar = 2,
        CloseDestroy = 3
    }

    internal sealed class AnimationPresetSpec
    {
        public string Id;
        public string DisplayName;
        public string Description;
        public string Badge;

        public AnimationPresetSpec(string id, string name, string desc, string badge)
        {
            Id = id;
            DisplayName = name;
            Description = desc;
            Badge = badge;
        }
    }

    internal static class AnimationCatalog
    {
        public static readonly AnimationPresetSpec[] OpenPresets = new AnimationPresetSpec[]
        {
            new AnimationPresetSpec("Genie", "Genie Open", "Smooth Linux-style curved Genie emergence from the app's taskbar icon.", "Default"),
            new AnimationPresetSpec("SpringPop", "Spring Pop", "Snappy Hyprland/COSMIC spring scale + gentle lift from taskbar direction.", "Extra"),
            new AnimationPresetSpec("None", "Disabled", "Instant window open with no overlay animation.", "Off")
        };

        public static readonly AnimationPresetSpec[] MinimizePresets = new AnimationPresetSpec[]
        {
            new AnimationPresetSpec("Genie", "Genie Minimize", "Liquid S-curve funnel sucking the window down into its taskbar button.", "Default"),
            new AnimationPresetSpec("None", "Disabled", "Instant minimize with no overlay animation.", "Off")
        };

        public static readonly AnimationPresetSpec[] CloseTaskbarPresets = new AnimationPresetSpec[]
        {
            new AnimationPresetSpec("Genie", "Genie Close (to Taskbar)", "When pinned or other windows remain, glides into the app's taskbar position.", "Default"),
            new AnimationPresetSpec("None", "Disabled", "No closing animation when app remains on taskbar.", "Off")
        };

        public static readonly AnimationPresetSpec[] CloseDestroyPresets = new AnimationPresetSpec[]
        {
            new AnimationPresetSpec("Shred", "Kinetic Shred (Unique)", "Fast micro-sliced vertical shredder ribbons with luminous seams when app leaves taskbar.", "Default"),
            new AnimationPresetSpec("Shatter", "Crystal Shatter", "Crisp geometric shard burst disintegrating rapidly in place.", "Unique"),
            new AnimationPresetSpec("Vaporize", "Scanline Vaporize", "High-speed glowing scanline sweep dissolving the window into sparks.", "Unique"),
            new AnimationPresetSpec("None", "Disabled", "No destroy animation when app disappears from taskbar.", "Off")
        };

        public static string Normalize(string value, AnimationPresetSpec[] allowed, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                string trimmed = value.Trim();
                for (int i = 0; i < allowed.Length; i++)
                {
                    if (string.Equals(allowed[i].Id, trimmed, StringComparison.OrdinalIgnoreCase))
                        return allowed[i].Id;
                }
            }
            return fallback;
        }
    }

    internal sealed class AnimetaConfig
    {
        public bool Enabled = true;
        public string OpenAnimation = "Genie";
        public string MinimizeAnimation = "Genie";
        public string CloseTaskbarAnimation = "Genie";
        public string CloseDestroyAnimation = "Shred";

        public const int DefaultDurationMs = 400;
        public const int UiMinDurationMs = 300;
        public const int UiMaxDurationMs = 600;
        public const int CustomMinDurationMs = 20;
        public const int CustomMaxDurationMs = 5000;

        public int OpenDurationMs = DefaultDurationMs;
        public int MinimizeDurationMs = DefaultDurationMs;
        public int CloseDurationMs = DefaultDurationMs;
        public int DestroyDurationMs = DefaultDurationMs;

        public int GenieCurveStrength = 82;
        public int ShredStrips = 22;
        public int TargetFps = 120;

        public bool SuppressNativeMinAnimate = true;
        public bool DisableWindowShadows = true;
        public bool SkipFullscreen = true;
        public bool PreferDedicatedGpu = true;
        public bool RunElevated = false;
        public bool AutoCheckUpdates = false;
        public List<string> ExcludedApps = new List<string>
        {
            "launcher.exe",
            "ScreenClippingHost.exe",
            "SnippingTool.exe",
            "RobloxPlayerBeta.exe",
            "RobloxPlayerLauncher.exe",
            "RobloxStudioBeta.exe",
            "Bloxstrap.exe",
            "Fishstrap.exe",
            "obs64.exe",
            "Moonlight.exe"
        };

        public static string DefaultConfigPath()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string sibling = Path.Combine(exeDir, "animeta.json");
            if (File.Exists(sibling)) return sibling;
            string cfgSub = Path.Combine(exeDir, "config\\animeta.json");
            if (Directory.Exists(Path.GetDirectoryName(cfgSub))) return cfgSub;
            string parentCfg = Path.GetFullPath(Path.Combine(exeDir, "..\\config\\animeta.json"));
            if (Directory.Exists(Path.GetDirectoryName(parentCfg))) return parentCfg;
            return sibling;
        }

        public AnimetaConfig Clone()
        {
            AnimetaConfig c = new AnimetaConfig
            {
                Enabled = Enabled,
                OpenAnimation = OpenAnimation,
                MinimizeAnimation = MinimizeAnimation,
                CloseTaskbarAnimation = CloseTaskbarAnimation,
                CloseDestroyAnimation = CloseDestroyAnimation,
                OpenDurationMs = OpenDurationMs,
                MinimizeDurationMs = MinimizeDurationMs,
                CloseDurationMs = CloseDurationMs,
                DestroyDurationMs = DestroyDurationMs,
                GenieCurveStrength = GenieCurveStrength,
                ShredStrips = ShredStrips,
                TargetFps = TargetFps,
                SuppressNativeMinAnimate = SuppressNativeMinAnimate,
                DisableWindowShadows = DisableWindowShadows,
                SkipFullscreen = SkipFullscreen,
                PreferDedicatedGpu = PreferDedicatedGpu,
                RunElevated = RunElevated,
                AutoCheckUpdates = AutoCheckUpdates,
                ExcludedApps = new List<string>(ExcludedApps ?? new List<string>())
            };
            return c;
        }

        public static AnimetaConfig Load(string path)
        {
            AnimetaConfig cfg = new AnimetaConfig();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return cfg;
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                Dictionary<string, object> map = MiniJson.ParseObject(json);
                if (map == null) return cfg;

                cfg.Enabled = GetBool(map, "enabled", cfg.Enabled);
                cfg.OpenAnimation = AnimationCatalog.Normalize(GetStr(map, "openAnimation", cfg.OpenAnimation), AnimationCatalog.OpenPresets, "Genie");
                cfg.MinimizeAnimation = AnimationCatalog.Normalize(GetStr(map, "minimizeAnimation", cfg.MinimizeAnimation), AnimationCatalog.MinimizePresets, "Genie");
                cfg.CloseTaskbarAnimation = AnimationCatalog.Normalize(GetStr(map, "closeTaskbarAnimation", cfg.CloseTaskbarAnimation), AnimationCatalog.CloseTaskbarPresets, "Genie");
                cfg.CloseDestroyAnimation = AnimationCatalog.Normalize(GetStr(map, "closeDestroyAnimation", cfg.CloseDestroyAnimation), AnimationCatalog.CloseDestroyPresets, "Shred");

                cfg.OpenDurationMs = ClampCustomDuration(GetInt(map, "openDurationMs", cfg.OpenDurationMs));
                cfg.MinimizeDurationMs = ClampCustomDuration(GetInt(map, "minimizeDurationMs", cfg.MinimizeDurationMs));
                cfg.CloseDurationMs = ClampCustomDuration(GetInt(map, "closeDurationMs", cfg.CloseDurationMs));
                cfg.DestroyDurationMs = ClampCustomDuration(GetInt(map, "destroyDurationMs", cfg.DestroyDurationMs));

                cfg.GenieCurveStrength = Clamp(GetInt(map, "genieCurveStrength", cfg.GenieCurveStrength), 20, 100);
                cfg.ShredStrips = Clamp(GetInt(map, "shredStrips", cfg.ShredStrips), 8, 48);
                cfg.TargetFps = Clamp(GetInt(map, "targetFps", cfg.TargetFps), 60, 144);

                cfg.SuppressNativeMinAnimate = GetBool(map, "suppressNativeMinAnimate", cfg.SuppressNativeMinAnimate);
                cfg.DisableWindowShadows = GetBool(map, "disableWindowShadows", cfg.DisableWindowShadows);
                cfg.SkipFullscreen = GetBool(map, "skipFullscreen", cfg.SkipFullscreen);
                cfg.PreferDedicatedGpu = GetBool(map, "preferDedicatedGpu", cfg.PreferDedicatedGpu);
                cfg.RunElevated = GetBool(map, "runElevated", cfg.RunElevated);
                cfg.AutoCheckUpdates = GetBool(map, "autoCheckUpdates", cfg.AutoCheckUpdates);

                object exObj;
                if (map.TryGetValue("excludedApps", out exObj) && exObj is List<object>)
                {
                    List<object> arr = (List<object>)exObj;
                    List<string> ex = new List<string>();
                    for (int i = 0; i < arr.Count; i++)
                    {
                        string s = arr[i] as string;
                        if (!string.IsNullOrWhiteSpace(s)) ex.Add(s.Trim());
                    }
                    cfg.ExcludedApps = ex;
                }
            }
            catch { }
            return cfg;
        }

        public void Save(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendFormat("  \"enabled\": {0},\r\n", Enabled ? "true" : "false");
            sb.AppendFormat("  \"openAnimation\": \"{0}\",\r\n", EscapeJson(OpenAnimation));
            sb.AppendFormat("  \"minimizeAnimation\": \"{0}\",\r\n", EscapeJson(MinimizeAnimation));
            sb.AppendFormat("  \"closeTaskbarAnimation\": \"{0}\",\r\n", EscapeJson(CloseTaskbarAnimation));
            sb.AppendFormat("  \"closeDestroyAnimation\": \"{0}\",\r\n", EscapeJson(CloseDestroyAnimation));
            sb.AppendFormat("  \"openDurationMs\": {0},\r\n", OpenDurationMs);
            sb.AppendFormat("  \"minimizeDurationMs\": {0},\r\n", MinimizeDurationMs);
            sb.AppendFormat("  \"closeDurationMs\": {0},\r\n", CloseDurationMs);
            sb.AppendFormat("  \"destroyDurationMs\": {0},\r\n", DestroyDurationMs);
            sb.AppendFormat("  \"genieCurveStrength\": {0},\r\n", GenieCurveStrength);
            sb.AppendFormat("  \"shredStrips\": {0},\r\n", ShredStrips);
            sb.AppendFormat("  \"targetFps\": {0},\r\n", TargetFps);
            sb.AppendFormat("  \"suppressNativeMinAnimate\": {0},\r\n", SuppressNativeMinAnimate ? "true" : "false");
            sb.AppendFormat("  \"disableWindowShadows\": {0},\r\n", DisableWindowShadows ? "true" : "false");
            sb.AppendFormat("  \"skipFullscreen\": {0},\r\n", SkipFullscreen ? "true" : "false");
            sb.AppendFormat("  \"preferDedicatedGpu\": {0},\r\n", PreferDedicatedGpu ? "true" : "false");
            sb.AppendFormat("  \"runElevated\": {0},\r\n", RunElevated ? "true" : "false");
            sb.AppendFormat("  \"autoCheckUpdates\": {0},\r\n", AutoCheckUpdates ? "true" : "false");
            sb.Append("  \"excludedApps\": [");
            for (int i = 0; i < ExcludedApps.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.AppendFormat("\"{0}\"", EscapeJson(ExcludedApps[i]));
            }
            sb.AppendLine("]");
            sb.AppendLine("}");
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeJson(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        public static int ClampCustomDuration(int ms)
        {
            return Clamp(ms, CustomMinDurationMs, CustomMaxDurationMs);
        }

        private static int Clamp(int v, int min, int max)
        {
            return v < min ? min : (v > max ? max : v);
        }

        private static bool GetBool(Dictionary<string, object> m, string k, bool def)
        {
            object v;
            if (m.TryGetValue(k, out v) && v is bool) return (bool)v;
            return def;
        }

        private static int GetInt(Dictionary<string, object> m, string k, int def)
        {
            object v;
            if (!m.TryGetValue(k, out v) || v == null) return def;
            if (v is double) return (int)Math.Round((double)v);
            if (v is int) return (int)v;
            return def;
        }

        private static string GetStr(Dictionary<string, object> m, string k, string def)
        {
            object v;
            if (m.TryGetValue(k, out v) && v is string) return (string)v;
            return def;
        }
    }

    internal static class MiniJson
    {
        public static Dictionary<string, object> ParseObject(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            int idx = 0;
            object root = ParseValue(s, ref idx);
            return root as Dictionary<string, object>;
        }

        private static void SkipWs(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        private static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) return null;
            char c = s[i];
            if (c == '{') return ParseObj(s, ref i);
            if (c == '[') return ParseArr(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't' && i + 4 <= s.Length && s.Substring(i, 4) == "true") { i += 4; return true; }
            if (c == 'f' && i + 5 <= s.Length && s.Substring(i, 5) == "false") { i += 5; return false; }
            if (c == 'n' && i + 4 <= s.Length && s.Substring(i, 4) == "null") { i += 4; return null; }
            int start = i;
            while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '-' || s[i] == '+' || s[i] == '.' || s[i] == 'e' || s[i] == 'E')) i++;
            double d;
            if (i > start && double.TryParse(s.Substring(start, i - start), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d))
                return d;
            return null;
        }

        private static Dictionary<string, object> ParseObj(string s, ref int i)
        {
            Dictionary<string, object> d = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            i++; // {
            while (i < s.Length)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] == '}') { i++; break; }
                if (s[i] == ',') { i++; continue; }
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                if (i < s.Length && s[i] == ':') i++;
                object val = ParseValue(s, ref i);
                if (key != null) d[key] = val;
            }
            return d;
        }

        private static List<object> ParseArr(string s, ref int i)
        {
            List<object> list = new List<object>();
            i++; // [
            while (i < s.Length)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] == ']') { i++; break; }
                if (s[i] == ',') { i++; continue; }
                list.Add(ParseValue(s, ref i));
            }
            return list;
        }

        private static string ParseString(string s, ref int i)
        {
            if (i >= s.Length || s[i] != '"') return null;
            i++;
            StringBuilder sb = new StringBuilder();
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c == '\\' && i < s.Length)
                {
                    char esc = s[i++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (i + 4 <= s.Length)
                            {
                                int code;
                                if (int.TryParse(s.Substring(i, 4), System.Globalization.NumberStyles.HexNumber, null, out code))
                                    sb.Append((char)code);
                                i += 4;
                            }
                            break;
                        default: sb.Append(esc); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }

    internal static class AnimetaIpc
    {
        public const string MutexName = "Local\\KarioAnimetaDaemon";
        public const string StopEventName = "Local\\KarioAnimetaStop";
        public const string ReloadEventName = "Local\\KarioAnimetaReload";
        public const string GuiMutexName = "Local\\KarioAnimetaGui";
        public const string TaskName = "WindowsTweaksAnimeta";
        public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string RunValueName = "WindowsTweaksAnimeta";

        public static EventWaitHandle CreateUserEvent(string name)
        {
            try
            {
                SecurityIdentifier userSid = WindowsIdentity.GetCurrent().User;
                EventWaitHandleSecurity sec = new EventWaitHandleSecurity();
                sec.AddAccessRule(new EventWaitHandleAccessRule(userSid, EventWaitHandleRights.FullControl, AccessControlType.Allow));
                bool dummy;
                return new EventWaitHandle(false, EventResetMode.AutoReset, name, out dummy, sec);
            }
            catch
            {
                return new EventWaitHandle(false, EventResetMode.AutoReset, name);
            }
        }

        public static bool IsDaemonRunning()
        {
            try
            {
                using (Mutex m = Mutex.OpenExisting(MutexName))
                {
                    return m != null;
                }
            }
            catch (WaitHandleCannotBeOpenedException) { return false; }
            catch (UnauthorizedAccessException) { return true; }
        }

        public static bool SignalStop()
        {
            try
            {
                using (EventWaitHandle ev = EventWaitHandle.OpenExisting(StopEventName))
                {
                    ev.Set();
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool SignalReload()
        {
            try
            {
                using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ReloadEventName))
                {
                    ev.Set();
                    return true;
                }
            }
            catch { return false; }
        }
    }

    internal static class GpuPreferenceManager
    {
        private const string RegPath = @"Software\Microsoft\DirectX\UserGpuPreferences";

        public static void Sync(string exePath, bool preferDedicatedGpu)
        {
            if (string.IsNullOrEmpty(exePath)) return;
            try
            {
                if (preferDedicatedGpu)
                {
                    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RegPath))
                    {
                        if (k != null) k.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                    }
                }
                else
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RegPath, true))
                    {
                        if (k != null) k.DeleteValue(exePath, false);
                    }
                }
            }
            catch { }
        }
    }

    internal static class ShellCloaker
    {
        private static readonly Guid CLSID_ImmersiveShell = new Guid("C2F03A33-21F5-47FA-B4BB-156362A2F239");
        private static readonly Guid CLSID_ApplicationViewCollection = new Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5");
        private static readonly Guid IID_IApplicationViewCollection = new Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5");

        [ThreadStatic]
        private static Native.IApplicationViewCollection _viewCol;
        [ThreadStatic]
        private static int _lastFailTick;

        private static Native.IApplicationViewCollection GetCollection()
        {
            if (_viewCol != null) return _viewCol;
            if (_lastFailTick != 0 && unchecked(Environment.TickCount - _lastFailTick) < 3000) return null;
            try
            {
                Type t = Type.GetTypeFromCLSID(CLSID_ImmersiveShell);
                if (t == null) { _lastFailTick = Environment.TickCount; return null; }
                Native.IServiceProvider10 sp = (Native.IServiceProvider10)Activator.CreateInstance(t);
                Guid svc = CLSID_ApplicationViewCollection;
                Guid iid = IID_IApplicationViewCollection;
                object obj;
                if (sp.QueryService(ref svc, ref iid, out obj) == 0 && obj is Native.IApplicationViewCollection)
                {
                    _viewCol = (Native.IApplicationViewCollection)obj;
                    return _viewCol;
                }
            }
            catch { }
            _lastFailTick = Environment.TickCount;
            return null;
        }

        public static bool TryCloak(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return false;
            if (TransitionGuard.IsProtectedShellWindow(hwnd)) return false;

            int cloakVal = 1;
            if (Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_CLOAK, ref cloakVal, sizeof(int)) == 0)
            {
                int check = 0;
                if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out check, sizeof(int)) == 0 && check != 0)
                    return true;
            }

            // Never fall back to IApplicationView.SetCloak(1, 2) (DWM_CLOAKED_SHELL), which removes taskbar buttons
            return false;
        }

        public static void Uncloak(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return;

            int zero = 0;
            Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_CLOAK, ref zero, sizeof(int));

            int check = 0;
            if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out check, sizeof(int)) == 0 && check == 0)
                return;

            try
            {
                Native.IApplicationViewCollection col = GetCollection();
                if (col == null) return;
                Native.IApplicationView view;
                if (col.GetViewForHwnd(hwnd, out view) == 0 && view != null)
                {
                    try
                    {
                        view.SetCloak(1, 0);
                        view.SetCloak(0, 0);
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(view);
                    }
                }
            }
            catch
            {
                _viewCol = null;
            }
        }
    }

    internal static class TransitionGuard
    {
        private static readonly object LockObj = new object();
        private static readonly HashSet<IntPtr> DisabledHwnds = new HashSet<IntPtr>();
        private static readonly HashSet<string> SkipClasses = new HashSet<string>(StringComparer.Ordinal)
        {
            "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "Progman", "WorkerW",
            "ForegroundStaging", "TaskListThumbnailWnd", "Windows.UI.Core.CoreWindow",
            "ApplicationManager_DesktopShellWindow", "AnimetaOverlayWnd", "AnimetaPreviewOverlay",
            "Windows.UI.Composition.DesktopWindowContentBridge",
            "Windows.UI.Input.InputSite.WindowClass",
            "DesktopWindowXamlSource",
            "XamlExplorerHostIslandWindow",
            "Xaml_WindowedPopupClass",
            "TopLevelWindowForOverflowXamlIsland",
            "Shell_InputSwitchTopLevelWindow",
            "MSTaskListWClass", "MSTaskSwWClass", "ReBarWindow32", "TrayNotifyWnd",
            "LivePreview", "TaskSwitcherWnd", "ThumbnailDeviceHelperWnd", "ControlCenterWindow"
        };

        public static bool IsProtectedShellWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return true;
            long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
            if ((style & Native.WS_CHILD) != 0) return true;
            IntPtr root = Native.GetAncestor(hwnd, Native.GA_ROOT);
            if (root != IntPtr.Zero && root != hwnd) return true;

            StringBuilder sb = new StringBuilder(96);
            Native.GetClassName(hwnd, sb, sb.Capacity);
            string cls = sb.ToString();
            if (SkipClasses.Contains(cls)) return true;

            uint pid = 0;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            if (pid != 0)
            {
                string exePath = Native.GetProcessExePath(pid);
                if (!string.IsNullOrEmpty(exePath) &&
                    string.Equals(Path.GetFileName(exePath), "explorer.exe", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.Equals(cls, "CabinetWClass", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(cls, "ExploreWClass", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static void DisableForWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            lock (LockObj)
            {
                if (DisabledHwnds.Contains(hwnd)) return;
            }
            if (TransitionGuard.IsProtectedShellWindow(hwnd)) return;
            int val = 1;
            if (Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_TRANSITIONS_FORCEDISABLED, ref val, sizeof(int)) == 0)
            {
                lock (LockObj)
                {
                    if (DisabledHwnds.Count > 512)
                    {
                        List<IntPtr> dead = new List<IntPtr>();
                        foreach (IntPtr h in DisabledHwnds) if (!Native.IsWindow(h)) dead.Add(h);
                        for (int i = 0; i < dead.Count; i++) DisabledHwnds.Remove(dead[i]);
                    }
                    DisabledHwnds.Add(hwnd);
                }
            }
        }

        public static void RestoreAllWindows()
        {
            List<IntPtr> tracked;
            lock (LockObj)
            {
                tracked = new List<IntPtr>(DisabledHwnds);
                DisabledHwnds.Clear();
            }

            int zero = 0;
            for (int i = 0; i < tracked.Count; i++)
            {
                IntPtr h = tracked[i];
                if (Native.IsWindow(h))
                {
                    try { Native.DwmSetWindowAttribute(h, Native.DWMWA_TRANSITIONS_FORCEDISABLED, ref zero, sizeof(int)); }
                    catch { }
                }
            }

            // Also reset any existing visible top-level windows touched in prior sessions
            try
            {
                Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                {
                    if (hwnd == IntPtr.Zero || !Native.IsWindowVisible(hwnd)) return true;
                    StringBuilder sb = new StringBuilder(64);
                    Native.GetClassName(hwnd, sb, sb.Capacity);
                    if (SkipClasses.Contains(sb.ToString())) return true;
                    long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                    if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return true;
                    try { Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_TRANSITIONS_FORCEDISABLED, ref zero, sizeof(int)); }
                    catch { }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
        }
    }

    internal static class SystemEffectsGuard
    {
        private const string StateRegPath = @"Software\WindowsTweaks\Animeta";
        private const string SavedMinAnimName = "SavedMinAnimate";
        private const string SavedShadowName = "SavedDropShadow";
        private const string WindowMetricsPath = @"Control Panel\Desktop\WindowMetrics";
        private const string VisualEffectsAnimatePath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects\AnimateMinMax";
        private const string VisualEffectsShadowPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects\DropShadow";

        private static bool _hasMinAnimInMemory;
        private static bool _savedMinAnimValue = true;
        private static bool _hasShadowInMemory;
        private static bool _savedShadowValue = true;

        public static void Sync(AnimetaConfig cfg)
        {
            bool active = (cfg != null && cfg.Enabled);
            SyncMinAnimate(active && cfg.SuppressNativeMinAnimate);
            SyncDropShadow(active && cfg.DisableWindowShadows);
            if (!active)
            {
                TransitionGuard.RestoreAllWindows();
            }
        }

        public static void SyncMinAnimate(bool shouldDisable)
        {
            SyncToggle(
                shouldDisable,
                SavedMinAnimName,
                ref _hasMinAnimInMemory,
                ref _savedMinAnimValue,
                Native.TryGetMinAnimate,
                ApplyMinAnimate);
        }

        public static void SyncDropShadow(bool shouldDisable)
        {
            SyncToggle(
                shouldDisable,
                SavedShadowName,
                ref _hasShadowInMemory,
                ref _savedShadowValue,
                Native.TryGetDropShadow,
                ApplyDropShadow);
        }

        public static void RestoreAll()
        {
            RestoreToggle(SavedMinAnimName, ref _hasMinAnimInMemory, ref _savedMinAnimValue, ApplyMinAnimate);
            RestoreToggle(SavedShadowName, ref _hasShadowInMemory, ref _savedShadowValue, ApplyDropShadow);
            TransitionGuard.RestoreAllWindows();
        }

        public static void ForceDefaultWindows()
        {
            RestoreAll();
            ApplyMinAnimate(true);
            ApplyDropShadow(true);
        }

        private delegate bool TryGetBoolFn(out bool val);

        private static void SyncToggle(
            bool shouldDisable,
            string regValueName,
            ref bool hasInMemory,
            ref bool savedValue,
            TryGetBoolFn getter,
            Action<bool> setter)
        {
            if (!shouldDisable)
            {
                RestoreToggle(regValueName, ref hasInMemory, ref savedValue, setter);
                return;
            }

            bool alreadySaved = false;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(StateRegPath, false))
                {
                    if (k != null && k.GetValue(regValueName) != null)
                    {
                        savedValue = Convert.ToInt32(k.GetValue(regValueName)) != 0;
                        hasInMemory = true;
                        alreadySaved = true;
                    }
                }
            }
            catch { }

            if (!alreadySaved && !hasInMemory)
            {
                bool cur = true;
                if (getter(out cur))
                {
                    savedValue = cur;
                    hasInMemory = true;
                    try
                    {
                        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(StateRegPath))
                        {
                            if (k != null) k.SetValue(regValueName, cur ? 1 : 0, RegistryValueKind.DWord);
                        }
                    }
                    catch { }
                }
            }

            setter(false);
        }

        private static void RestoreToggle(
            string regValueName,
            ref bool hasInMemory,
            ref bool savedValue,
            Action<bool> setter)
        {
            bool targetKnown = hasInMemory;
            bool restoreVal = savedValue;

            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(StateRegPath, true))
                {
                    if (k != null)
                    {
                        object v = k.GetValue(regValueName);
                        if (v != null)
                        {
                            restoreVal = Convert.ToInt32(v) != 0;
                            targetKnown = true;
                            k.DeleteValue(regValueName, false);
                        }
                    }
                }
            }
            catch { }

            if (targetKnown)
            {
                setter(restoreVal);
                hasInMemory = false;
            }
        }

        private static void ApplyMinAnimate(bool enabled)
        {
            Native.SetMinAnimate(enabled);
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(WindowMetricsPath))
                {
                    if (k != null) k.SetValue("MinAnimate", enabled ? "1" : "0", RegistryValueKind.String);
                }
            }
            catch { }
            SetVisualEffectDefaultApplied(VisualEffectsAnimatePath, enabled);
        }

        private static void ApplyDropShadow(bool enabled)
        {
            Native.SetDropShadow(enabled);
            SetVisualEffectDefaultApplied(VisualEffectsShadowPath, enabled);
        }

        private static void SetVisualEffectDefaultApplied(string regPath, bool enabled)
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(regPath))
                {
                    if (k != null) k.SetValue("DefaultApplied", enabled ? 1 : 0, RegistryValueKind.DWord);
                }
            }
            catch { }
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

                bool isAdmin = AdminHelper.IsAdministrator();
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
                        // UAC declined or unavailable: fall back to best-effort non-admin rescue without re-prompting UAC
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
            ExecuteCore(localCleanup, AdminHelper.IsAdministrator(), exitProcessWhenDone);
        }

        public static void Execute(Action localCleanup, bool exitProcessWhenDone)
        {
            RunInteractive(localCleanup, exitProcessWhenDone);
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
                SystemEffectsGuard.ForceDefaultWindows();

                try
                {
                    Native.Beep(880, 70);
                    Native.Beep(587, 110);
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
                uint exStyle = 0x00000008u | 0x00040000u; // WS_EX_TOPMOST | WS_EX_APPWINDOW
                uint style = 0x80000000u | 0x00C00000u | 0x00080000u; // WS_POPUP | WS_CAPTION | WS_SYSMENU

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
                    if (msg.message == 0x0100) // WM_KEYDOWN
                    {
                        int vk = msg.wParam.ToInt32();
                        if (vk == 0x1B || vk == 0x4E) // Esc or N
                        {
                            _promptApproved = 0;
                            PanicNative.KillTimer(_dlgHwnd, new IntPtr(1));
                            PanicNative.DestroyWindow(_dlgHwnd);
                            continue;
                        }
                        if (vk == 0x0D || vk == 0x59) // Enter or Y
                        {
                            _promptApproved = 1;
                            PanicNative.KillTimer(_dlgHwnd, new IntPtr(1));
                            PanicNative.DestroyWindow(_dlgHwnd);
                            continue;
                        }
                        if (vk == 0x09) // Tab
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
                case 0x0014: // WM_ERASEBKGND
                    return new IntPtr(1);

                case 0x000F: // WM_PAINT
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

                case 0x002B: // WM_DRAWITEM
                {
                    PanicNative.PN_DRAWITEMSTRUCT dis = (PanicNative.PN_DRAWITEMSTRUCT)Marshal.PtrToStructure(lParam, typeof(PanicNative.PN_DRAWITEMSTRUCT));
                    DrawDialogButton(dis);
                    return new IntPtr(1);
                }

                case 0x0113: // WM_TIMER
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

                case 0x0111: // WM_COMMAND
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

                case 0x0010: // WM_CLOSE
                {
                    _promptApproved = 0;
                    PanicNative.KillTimer(hwnd, new IntPtr(1));
                    PanicNative.DestroyWindow(hwnd);
                    return IntPtr.Zero;
                }

                case 0x0002: // WM_DESTROY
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
                string animetaCfg = Path.Combine(cfgDir, "animeta.json");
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
                string launcherCfg = Path.Combine(cfgDir, "launcher.json");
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
                    if (!TaskExists(StartupNames[i])) continue;
                    int rc = RunHiddenTool("schtasks.exe", "/Delete /TN \"" + StartupNames[i] + "\" /F", 5000, false);
                    if (rc != 0 && canElevate && !AdminHelper.IsAdministrator())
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
                dirs.Add(Path.Combine(baseDir, "config"));
                dirs.Add(Path.GetFullPath(Path.Combine(baseDir, "..", "config")));
                string localApp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "config");
                dirs.Add(localApp);
                foreach (string d in dirs) DisableConfigsInDir(d);
            }
            catch { }
        }

        private static bool TaskExists(string taskName)
        {
            try
            {
                return RunHiddenTool("schtasks.exe", "/Query /TN \"" + taskName + "\"", 3000, false) == 0;
            }
            catch { return false; }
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
                Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                {
                    if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return true;
                    StringBuilder sb = new StringBuilder(64);
                    Native.GetClassName(hwnd, sb, sb.Capacity);
                    string cls = sb.ToString();
                    if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                        cls == "Progman" || cls == "WorkerW" || cls == "AnimetaOverlayWnd" ||
                        cls == "AnimetaPreviewOverlay")
                    {
                        return true;
                    }

                    int zero = 0;
                    Native.DwmSetWindowAttribute(hwnd, 3, ref zero, sizeof(int));

                    int cloaked = 0;
                    if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 && (cloaked & 1) != 0)
                    {
                        ShellCloaker.Uncloak(hwnd);
                    }

                    long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                    if ((ex & Native.WS_EX_LAYERED) != 0 && Native.IsWindowVisible(hwnd))
                    {
                        uint key;
                        byte alpha;
                        uint flags;
                        if (Native.GetLayeredWindowAttributes(hwnd, out key, out alpha, out flags) &&
                            (flags & Native.LWA_ALPHA) != 0 && alpha == 0)
                        {
                            Native.SetLayeredWindowAttributes(hwnd, 0, 255, Native.LWA_ALPHA);
                            Native.RedrawWindow(hwnd, IntPtr.Zero, IntPtr.Zero,
                                Native.RDW_INVALIDATE | Native.RDW_ERASE | Native.RDW_ALLCHILDREN | Native.RDW_FRAME);
                        }
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
        }

        private static string FindLauncherExe()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string cand1 = Path.Combine(baseDir, "launcher.exe");
            if (File.Exists(cand1)) return cand1;
            string cand2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "apps", "launcher.exe");
            if (File.Exists(cand2)) return cand2;
            return null;
        }

        private static bool NeedsNativeHostRestore()
        {
            try
            {
                string sysApps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                if (Directory.Exists(sysApps))
                {
                    string[] dirs = Directory.GetDirectories(sysApps);
                    for (int i = 0; i < dirs.Length; i++)
                    {
                        if (File.Exists(Path.Combine(dirs[i], "SearchHost.exe.bak")) ||
                            File.Exists(Path.Combine(dirs[i], "StartMenuExperienceHost.exe.bak")))
                        {
                            return true;
                        }
                    }
                }
            }
            catch { }

            string[] hostNames = new string[] { "SearchHost.exe", "StartMenuExperienceHost.exe" };
            for (int i = 0; i < hostNames.Length; i++)
            {
                try
                {
                    using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + hostNames[i] + @"\WindowsTweaksDisabled", false))
                    {
                        if (rk != null) return true;
                    }
                }
                catch { }
            }
            return false;
        }

        private static void RestoreNativeStartHosts(bool canElevate)
        {
            try
            {
                if (!NeedsNativeHostRestore()) return;

                string launcherExe = FindLauncherExe();
                if (!string.IsNullOrEmpty(launcherExe))
                {
                    if (AdminHelper.IsAdministrator() || canElevate)
                    {
                        int rc = RunHiddenTool(launcherExe, "--enable-native-hosts", 15000, !AdminHelper.IsAdministrator());
                        if (rc == 0 && !NeedsNativeHostRestore()) return;
                    }
                }

                if (!AdminHelper.IsAdministrator()) return;

                // Direct inline Admin fallback if launcher.exe is missing or failed
                string[] hostNames = new string[] { "SearchHost.exe", "StartMenuExperienceHost.exe" };
                for (int i = 0; i < hostNames.Length; i++)
                {
                    string ifeoPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + hostNames[i];
                    try
                    {
                        using (RegistryKey ifeo = Registry.LocalMachine.OpenSubKey(ifeoPath, true))
                        {
                            if (ifeo != null && ifeo.OpenSubKey("WindowsTweaksDisabled", false) != null)
                            {
                                try { ifeo.DeleteValue("Debugger", false); } catch { }
                                try { ifeo.DeleteSubKeyTree("WindowsTweaksDisabled"); } catch { }
                            }
                        }
                    }
                    catch { }
                }

                string sysApps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                string backupDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "launcher-acl-backups");
                if (Directory.Exists(sysApps))
                {
                    string[] dirs = Directory.GetDirectories(sysApps);
                    for (int i = 0; i < dirs.Length; i++)
                    {
                        for (int j = 0; j < hostNames.Length; j++)
                        {
                            string cur = Path.Combine(dirs[i], hostNames[j]);
                            string bak = cur + ".bak";
                            if (File.Exists(bak))
                            {
                                try
                                {
                                    if (!File.Exists(cur)) File.Move(bak, cur);
                                    else File.Delete(bak);
                                }
                                catch { }
                            }
                            if (File.Exists(cur))
                            {
                                string aclName = (hostNames[j].StartsWith("SearchHost", StringComparison.OrdinalIgnoreCase) ? "SearchHost" : "StartMenuExperienceHost") + ".acl";
                                string aclFile = Path.Combine(backupDir, aclName);
                                if (File.Exists(aclFile))
                                {
                                    int rc = RunHiddenTool("icacls.exe", "\"" + dirs[i] + "\" /restore \"" + aclFile + "\" /Q", 5000, false);
                                    if (rc != 0) RestoreHostFallbackAcls(cur);
                                    try { File.Delete(aclFile); } catch { }
                                }
                                else
                                {
                                    RestoreHostFallbackAcls(cur);
                                }
                                RunHiddenTool("icacls.exe", "\"" + cur + "\" /setowner \"NT SERVICE\\TrustedInstaller\" /Q", 5000, false);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static void RestoreHostFallbackAcls(string fullPath)
        {
            RunHiddenTool("icacls.exe", "\"" + fullPath + "\" /inheritance:d /Q", 5000, false);
            RunHiddenTool("icacls.exe", "\"" + fullPath + "\" /grant \"NT SERVICE\\TrustedInstaller:(F)\" *S-1-5-32-544:(RX) *S-1-5-18:(RX) *S-1-5-32-545:(RX) *S-1-15-2-1:(RX) *S-1-15-2-2:(RX) /Q", 5000, false);
            RunHiddenTool("icacls.exe", "\"" + fullPath + "\" /remove:g *S-1-5-32-544 /Q", 5000, false);
            RunHiddenTool("icacls.exe", "\"" + fullPath + "\" /grant *S-1-5-32-544:(RX) /Q", 5000, false);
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

            if (elevatedPids.Count > 0 && canElevate && !AdminHelper.IsAdministrator())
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

            [StructLayout(LayoutKind.Sequential)]
            public struct PN_RECT { public int Left, Top, Right, Bottom; }

            [StructLayout(LayoutKind.Sequential)]
            public struct PN_POINT { public int X, Y; }

            [StructLayout(LayoutKind.Sequential)]
            public struct PN_MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public PN_POINT pt; }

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
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadImage(IntPtr hInst, IntPtr lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);
            [DllImport("user32.dll")] public static extern bool DrawIconEx(IntPtr hdc, int xLeft, int yTop, IntPtr hIcon, int cxWidth, int cyWidth, uint istepIfAniCur, IntPtr hbrFlickerFreeDraw, uint diFlags);
            [DllImport("user32.dll")] public static extern IntPtr BeginPaint(IntPtr hwnd, out PN_PAINTSTRUCT lpPaint);
            [DllImport("user32.dll")] public static extern bool EndPaint(IntPtr hWnd, ref PN_PAINTSTRUCT lpPaint);
            [DllImport("user32.dll")] public static extern int FillRect(IntPtr hDC, ref PN_RECT lprc, IntPtr hbr);
            [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int DrawText(IntPtr hDC, string lpchText, int nCount, ref PN_RECT lpRect, uint uFormat);
            [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
            [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
            [DllImport("gdi32.dll")] public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);
            [DllImport("gdi32.dll")] public static extern IntPtr CreateSolidBrush(uint crColor);
            [DllImport("gdi32.dll")] public static extern IntPtr CreatePen(int fnPenStyle, int nWidth, uint crColor);
            [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);
            [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);
            [DllImport("gdi32.dll")] public static extern bool RoundRect(IntPtr hdc, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidth, int nHeight);
            [DllImport("gdi32.dll")] public static extern int SetBkMode(IntPtr hdc, int iBkMode);
            [DllImport("gdi32.dll")] public static extern uint SetTextColor(IntPtr hdc, uint crColor);
            [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateFont(int nHeight, int nWidth, int nEscapement, int nOrientation, int fnWeight, uint fdwItalic, uint fdwUnderline, uint fdwStrikeOut, uint fdwCharSet, uint fdwOutputPrecision, uint fdwClipPrecision, uint fdwQuality, uint fdwPitchAndFamily, string lpszFace);
            [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);
        }
    }

    internal static class AdminHelper
    {
        public static bool IsAdministrator()
        {
            try
            {
                using (WindowsIdentity id = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal p = new WindowsPrincipal(id);
                    return p.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch { return false; }
        }

        public static bool IsAdminTaskInstalled()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Query /TN \"" + AnimetaIpc.TaskName + "\" /XML",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (Process p = Process.Start(psi))
                {
                    string outXml = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    return p.ExitCode == 0 && outXml.IndexOf("HighestAvailable", StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        public static bool IsStartupInstalled()
        {
            if (IsAdminTaskInstalled()) return true;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AnimetaIpc.RunKeyPath, false))
                {
                    if (k != null && k.GetValue(AnimetaIpc.RunValueName) != null) return true;
                }
            }
            catch { }
            return false;
        }
    }
}
