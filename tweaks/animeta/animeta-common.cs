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

            int cloakVal = 1;
            if (Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_CLOAK, ref cloakVal, sizeof(int)) == 0)
            {
                int check = 0;
                if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out check, sizeof(int)) == 0 && check != 0)
                    return true;
            }

            try
            {
                Native.IApplicationViewCollection col = GetCollection();
                if (col == null) return false;
                Native.IApplicationView view;
                if (col.GetViewForHwnd(hwnd, out view) == 0 && view != null)
                {
                    try
                    {
                        view.SetCloak(1, 2);
                        int check = 0;
                        if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out check, sizeof(int)) == 0 && check != 0)
                            return true;
                        view.SetCloak(1, 1);
                        if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out check, sizeof(int)) == 0 && check != 0)
                            return true;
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
            return false;
        }

        public static void Uncloak(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return;

            int zero = 0;
            Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_CLOAK, ref zero, sizeof(int));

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
            "ApplicationManager_DesktopShellWindow", "AnimetaOverlayWnd", "AnimetaPreviewOverlay"
        };

        public static void DisableForWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return;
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
        private static int _triggered;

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

        public static void TriggerAsync(Action localCleanup, bool exitProcessWhenDone)
        {
            if (Interlocked.CompareExchange(ref _triggered, 1, 0) != 0) return;
            Thread t = new Thread(delegate()
            {
                Execute(localCleanup, exitProcessWhenDone);
            });
            t.IsBackground = false;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        public static void Execute(Action localCleanup, bool exitProcessWhenDone)
        {
            bool createdNew = false;
            Mutex gate = null;
            try
            {
                gate = new Mutex(true, PanicMutexName, out createdNew);
                if (!createdNew) return;

                try { if (localCleanup != null) localCleanup(); } catch { }

                UncloakAndUnhideStuckWindows();
                SystemEffectsGuard.ForceDefaultWindows();
                RestoreNativeStartHostsIfDisabled();
                StopAllTweakProcesses();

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
                if (gate != null)
                {
                    if (createdNew) { try { gate.ReleaseMutex(); } catch { } }
                    gate.Dispose();
                }
                if (exitProcessWhenDone)
                {
                    Environment.Exit(0);
                }
            }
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
                        cls == "Progman" || cls == "WorkerW" || cls == "AnimetaOverlayWnd")
                    {
                        return true;
                    }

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

        private static void RestoreNativeStartHostsIfDisabled()
        {
            try
            {
                string sysApps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                bool disabled = false;
                if (Directory.Exists(sysApps))
                {
                    string[] dirs = Directory.GetDirectories(sysApps);
                    for (int i = 0; i < dirs.Length && !disabled; i++)
                    {
                        if (File.Exists(Path.Combine(dirs[i], "SearchHost.exe.bak")) ||
                            File.Exists(Path.Combine(dirs[i], "StartMenuExperienceHost.exe.bak")))
                        {
                            disabled = true;
                        }
                    }
                }
                if (!disabled)
                {
                    string[] hostNames = new string[] { "SearchHost.exe", "StartMenuExperienceHost.exe" };
                    for (int i = 0; i < hostNames.Length && !disabled; i++)
                    {
                        try
                        {
                            using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + hostNames[i] + @"\WindowsTweaksDisabled", false))
                            {
                                if (rk != null) disabled = true;
                            }
                        }
                        catch { }
                    }
                }
                if (!disabled) return;

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string launcherExe = Path.Combine(baseDir, "launcher.exe");
                if (!File.Exists(launcherExe)) return;

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = launcherExe,
                    Arguments = "--enable-native-hosts",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    UseShellExecute = true
                };
                if (!AdminHelper.IsAdministrator()) psi.Verb = "runas";
                using (Process p = Process.Start(psi))
                {
                    if (p != null) p.WaitForExit(6000);
                }
            }
            catch { }
        }

        private static void StopAllTweakProcesses()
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

            Thread.Sleep(250);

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

            if (elevatedPids.Count > 0)
            {
                try
                {
                    StringBuilder sb = new StringBuilder("/F");
                    for (int i = 0; i < elevatedPids.Count; i++) sb.Append(" /PID ").Append(elevatedPids[i]);
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = "taskkill.exe",
                        Arguments = sb.ToString(),
                        WindowStyle = ProcessWindowStyle.Hidden,
                        UseShellExecute = true,
                        Verb = "runas"
                    };
                    using (Process kp = Process.Start(psi))
                    {
                        if (kp != null) kp.WaitForExit(4000);
                    }
                }
                catch { }
            }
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
