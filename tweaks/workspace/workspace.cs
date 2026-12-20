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

namespace WorkspaceManager
{
    internal static class Native
    {
        public const int WH_KEYBOARD_LL = 13;
        public const int WH_MOUSE_LL = 14;

        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_QUIT = 0x0012;
        public const int WM_APP = 0x8000;

        public const int WM_APP_ACTION = WM_APP + 1;
        public const int WM_APP_HOOK_MOUSE = WM_APP + 2;
        public const int WM_APP_UNHOOK_MOUSE = WM_APP + 3;

        public const int SM_SWAPBUTTON = 23;
        public const uint GUI_INMOVESIZE = 0x00000002;
        public const uint GA_ROOT = 2;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint CURSOR_SHOWING = 0x00000001;
        public const int IDC_SIZENWSE = 32642;
        public const int IDC_SIZENESW = 32643;
        public const int IDC_SIZEWE = 32644;
        public const int IDC_SIZENS = 32645;

        public const uint PM_REMOVE = 0x0001;
        public const uint INFINITE = 0xFFFFFFFF;
        public const uint QS_ALLINPUT = 0x04FF;
        public const uint MWMO_INPUTAVAILABLE = 0x0004;

        public const int VK_LBUTTON = 0x01;
        public const int VK_RBUTTON = 0x02;
        public const int VK_BACK = 0x08;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_PRIOR = 0x21; // PageUp
        public const int VK_NEXT = 0x22;  // PageDown
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const int VK_LSHIFT = 0xA0;
        public const int VK_RSHIFT = 0xA1;
        public const int VK_LCONTROL = 0xA2;
        public const int VK_RCONTROL = 0xA3;
        public const int VK_LMENU = 0xA4;
        public const int VK_RMENU = 0xA5;
        public const int VK_OEM_3 = 0xC0; // Backtick / Tilde
        public const ushort VK_MASK = 0xE8; // Non-modifier mask key recognized by Win11 Start cancellation

        public const uint LLKHF_EXTENDED = 0x01;
        public const uint LLKHF_INJECTED = 0x10;
        public const uint LLKHF_ALTDOWN = 0x20;
        public const uint LLKHF_UP = 0x80;

        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOOLWINDOW = 0x00000080L;
        public const long WS_EX_APPWINDOW = 0x00040000L;
        public const long WS_EX_NOACTIVATE = 0x08000000L;
        public const uint GW_OWNER = 4;
        public const int DWMWA_CLOAKED = 14;
        public const uint SW_RESTORE = 9;
        public const uint ASFW_ANY = 0xFFFFFFFF;
        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;

        public static readonly IntPtr MY_EXTRA_INFO = new IntPtr(0x4B575350); // "KWSP"

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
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
        public struct GUITHREADINFO
        {
            public int cbSize;
            public uint flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public RECT rcCaret;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CURSORINFO
        {
            public int cbSize;
            public uint flags;
            public IntPtr hCursor;
            public POINT ptScreenPos;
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
            [FieldOffset(0)] public long padding0;
            [FieldOffset(8)] public long padding1;
            [FieldOffset(16)] public long padding2;
            [FieldOffset(24)] public long padding3;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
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
        public static extern int RtlGetVersion(ref OSVERSIONINFOEXW lpVersionInformation);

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

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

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

        [DllImport("user32.dll")]
        public static extern uint MsgWaitForMultipleObjectsEx(uint nCount, IntPtr[] pHandles, uint dwMilliseconds, uint dwWakeMask, uint dwFlags);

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
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        public static long GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex).ToInt64() : GetWindowLong32(hWnd, nIndex);
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll")]
        public static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

        [DllImport("user32.dll")]
        public static extern bool GetCursorInfo(out CURSORINFO pci);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int attrValue, int attrSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        [DllImport("user32.dll")]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);

        [DllImport("user32.dll")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("combase.dll", CharSet = CharSet.Unicode)]
        public static extern int WindowsCreateString(string sourceString, int length, out IntPtr hstring);

        [DllImport("combase.dll")]
        public static extern int WindowsDeleteString(IntPtr hstring);

        [DllImport("combase.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr WindowsGetStringRawBuffer(IntPtr hstring, out uint length);

        public static uint GetWindowsBuildNumber()
        {
            OSVERSIONINFOEXW osvi = new OSVERSIONINFOEXW();
            osvi.dwOSVersionInfoSize = (uint)Marshal.SizeOf(typeof(OSVERSIONINFOEXW));
            if (RtlGetVersion(ref osvi) == 0)
                return osvi.dwBuildNumber;
            return (uint)Environment.OSVersion.Version.Build;
        }

        public static void TrimWorkingSet()
        {
            try
            {
                SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1));
            }
            catch { }
        }

        public static string HStringToString(IntPtr hstring)
        {
            if (hstring == IntPtr.Zero) return string.Empty;
            try
            {
                uint len;
                IntPtr ptr = WindowsGetStringRawBuffer(hstring, out len);
                if (ptr == IntPtr.Zero || len == 0) return string.Empty;
                return Marshal.PtrToStringUni(ptr, (int)len);
            }
            finally
            {
                WindowsDeleteString(hstring);
            }
        }
    }

    internal static class Guids
    {
        public static readonly Guid CLSID_ImmersiveShell = new Guid("C2F03A33-21F5-47FA-B4BB-156362A2F239");
        public static readonly Guid CLSID_VirtualDesktopManagerInternal = new Guid("C5E0CDCA-7B6E-41B2-9FC4-D93975CC467B");
        public static readonly Guid CLSID_ApplicationViewCollection = new Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5");
        public static readonly Guid CLSID_VirtualDesktopPinnedApps = new Guid("B5A399E7-1C87-46B8-88E9-FC5747B171BD");
        public static readonly Guid CLSID_VirtualDesktopManager = new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A");

        public static readonly Guid IID_IServiceProvider = new Guid("6D5140C1-7436-11CE-8034-00AA006009FA");
        public static readonly Guid IID_IObjectArray = new Guid("92CA9DCD-5622-4BBA-A805-5E9F541BD8C9");
        public static readonly Guid IID_IApplicationViewCollection = new Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5");
        public static readonly Guid IID_IVirtualDesktopPinnedApps = new Guid("4CE81583-1E4C-4632-A621-07A53543148F");
        public static readonly Guid IID_IVirtualDesktopManager = new Guid("A5CD92FF-29BE-454C-8D04-D82879FB3F1B");

        // Windows 11 22H2 / 23H2 / 24H2 / 25H2 / 26H2
        public static readonly Guid IID_IVirtualDesktop_Win11_23H2 = new Guid("3F07F4BE-B107-441A-AF0F-39D82529072C");
        public static readonly Guid IID_IVirtualDesktopMgrInternal_Win11_23H2 = new Guid("53F5CA0B-158F-4124-900C-057158060B27");

        // Windows 11 21H2 / early 22H2 (build 22000 - 22620)
        public static readonly Guid IID_IVirtualDesktop_Win11_21H2 = new Guid("536D3495-B208-4CC9-AE26-DE8111275BF8");
        public static readonly Guid IID_IVirtualDesktopMgrInternal_Win11_21H2 = new Guid("B2F925B9-5A0F-4D2E-9F4D-2B1507593C10");
        public static readonly Guid IID_IVirtualDesktopMgrInternal_Win11_22H2_Alt = new Guid("A3175F2D-239C-4BD2-8AA0-EEBA8B0B138E");
    }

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

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("372E1D3B-38D3-42E4-A15B-8AB2B178F513")]
    internal interface IApplicationView
    {
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
    internal interface IApplicationViewCollection
    {
        int GetViews(out IObjectArray array);
        int GetViewsByZOrder(out IObjectArray array);
        int GetViewsByAppUserModelId(string id, out IObjectArray array);
        [PreserveSig]
        int GetViewForHwnd(IntPtr hwnd, out IApplicationView view);
    }

    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("4CE81583-1E4C-4632-A621-07A53543148F")]
    internal interface IVirtualDesktopPinnedApps
    {
        bool IsAppIdPinned([MarshalAs(UnmanagedType.LPWStr)] string appId);
        void PinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
        void UnpinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
        bool IsViewPinned(IApplicationView applicationView);
        void PinView(IApplicationView applicationView);
        void UnpinView(IApplicationView applicationView);
    }

    // Win11 23H2+ (22631 / 26100 / 26200 / 26300) IVirtualDesktop (7 slots)
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("3F07F4BE-B107-441A-AF0F-39D82529072C")]
    internal interface IVirtualDesktop24H2
    {
        bool IsViewVisible(IApplicationView view);
        Guid GetId();
        IntPtr GetName();
        IntPtr GetWallpaperPath();
    }

    // Win11 24H2+ / 26100+ / 26300 IVirtualDesktopManagerInternal (25 slots verified via actxprxy.dll)
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("53F5CA0B-158F-4124-900C-057158060B27")]
    internal interface IVirtualDesktopManagerInternal24H2
    {
        int GetCount();
        void MoveViewToDesktop(IApplicationView view, IVirtualDesktop24H2 desktop);
        bool CanViewMoveDesktops(IApplicationView view);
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
        void GetDesktopSwitchIncludeExcludeViews(IVirtualDesktop24H2 desktop, out IObjectArray unknown1, out IObjectArray unknown2);
        void SetDesktopName(IVirtualDesktop24H2 desktop, IntPtr name);
        void SetDesktopWallpaper(IVirtualDesktop24H2 desktop, IntPtr path);
        void UpdateWallpaperPathForAllDesktops(IntPtr path);
        void CopyDesktopState(IApplicationView view0, IApplicationView view1);
        void CreateRemoteDesktop(IntPtr path, out IVirtualDesktop24H2 desktop);
        void SwitchRemoteDesktop(IVirtualDesktop24H2 desktop, int switchType);
        void SwitchDesktopWithAnimation(IVirtualDesktop24H2 desktop);
        void GetLastActiveDesktop(out IVirtualDesktop24H2 desktop);
        void WaitForAnimationToComplete();
    }

    // Win11 22H2 / 23H2 (22621..26099) IVirtualDesktopManagerInternal (24 slots - CreateDesktop at slot 10)
    [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("53F5CA0B-158F-4124-900C-057158060B27")]
    internal interface IVirtualDesktopManagerInternal23H2
    {
        int GetCount();
        void MoveViewToDesktop(IApplicationView view, IVirtualDesktop24H2 desktop);
        bool CanViewMoveDesktops(IApplicationView view);
        IVirtualDesktop24H2 GetCurrentDesktop();
        void GetDesktops(out IObjectArray desktops);
        [PreserveSig]
        int GetAdjacentDesktop(IVirtualDesktop24H2 from, int direction, out IVirtualDesktop24H2 desktop);
        void SwitchDesktop(IVirtualDesktop24H2 desktop);
        IVirtualDesktop24H2 CreateDesktop();
        void MoveDesktop(IVirtualDesktop24H2 desktop, int nIndex);
        void RemoveDesktop(IVirtualDesktop24H2 desktop, IVirtualDesktop24H2 fallback);
        IVirtualDesktop24H2 FindDesktop(ref Guid desktopId);
        void GetDesktopSwitchIncludeExcludeViews(IVirtualDesktop24H2 desktop, out IObjectArray unknown1, out IObjectArray unknown2);
        void SetDesktopName(IVirtualDesktop24H2 desktop, IntPtr name);
        void SetDesktopWallpaper(IVirtualDesktop24H2 desktop, IntPtr path);
        void UpdateWallpaperPathForAllDesktops(IntPtr path);
        void CopyDesktopState(IApplicationView view0, IApplicationView view1);
        void CreateRemoteDesktop(IntPtr path, out IVirtualDesktop24H2 desktop);
        void SwitchRemoteDesktop(IVirtualDesktop24H2 desktop, int switchType);
        void SwitchDesktopWithAnimation(IVirtualDesktop24H2 desktop);
        void GetLastActiveDesktop(out IVirtualDesktop24H2 desktop);
        void WaitForAnimationToComplete();
    }

    internal sealed class WorkspaceConfig
    {
        public bool Animate = false;
        public bool FollowOnMove = true;
        public bool AltSilentMove = true;
        public bool AutoBackAndForth = false;
        public bool BacktickToggle = true;
        public bool PageScroll = true;
        public bool WheelScroll = true;
        public bool WrapAround = true;
        public string PruneEmpty = "auto"; // auto | true | false
        public bool FocusRestore = true;
        public bool NameWorkspaces = false;
        public bool DragFollow = true;
        public int MaxWorkspaces = 9;

        public static string DefaultConfigPath()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string sibling = Path.Combine(exeDir, "workspace.ini");
            if (File.Exists(sibling)) return sibling;
            string parentIni = Path.GetFullPath(Path.Combine(exeDir, "..\\workspace.ini"));
            if (File.Exists(parentIni)) return parentIni;
            string parentCfgDir = Path.GetFullPath(Path.Combine(exeDir, "..\\config"));
            if (Directory.Exists(parentCfgDir)) return Path.Combine(parentCfgDir, "workspace.ini");
            return sibling;
        }

        public static WorkspaceConfig Load(string path)
        {
            WorkspaceConfig cfg = new WorkspaceConfig();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return cfg;

            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == '#' || line[0] == ';' || line[0] == '[') continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;

                    string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = line.Substring(eq + 1).Trim();
                    int commentIdx = v.IndexOf('#');
                    if (commentIdx >= 0) v = v.Substring(0, commentIdx).Trim();

                    switch (k)
                    {
                        case "animate": cfg.Animate = ParseBool(v, cfg.Animate); break;
                        case "follow_on_move": cfg.FollowOnMove = ParseBool(v, cfg.FollowOnMove); break;
                        case "alt_silent_move": cfg.AltSilentMove = ParseBool(v, cfg.AltSilentMove); break;
                        case "auto_back_and_forth": cfg.AutoBackAndForth = ParseBool(v, cfg.AutoBackAndForth); break;
                        case "backtick_toggle": cfg.BacktickToggle = ParseBool(v, cfg.BacktickToggle); break;
                        case "page_scroll": cfg.PageScroll = ParseBool(v, cfg.PageScroll); break;
                        case "wheel_scroll": cfg.WheelScroll = ParseBool(v, cfg.WheelScroll); break;
                        case "wrap_around": cfg.WrapAround = ParseBool(v, cfg.WrapAround); break;
                        case "prune_empty":
                            string lv = v.ToLowerInvariant();
                            if (lv == "auto" || lv == "true" || lv == "false") cfg.PruneEmpty = lv;
                            break;
                        case "focus_restore": cfg.FocusRestore = ParseBool(v, cfg.FocusRestore); break;
                        case "name_workspaces": cfg.NameWorkspaces = ParseBool(v, cfg.NameWorkspaces); break;
                        case "drag_follow": cfg.DragFollow = ParseBool(v, cfg.DragFollow); break;
                        case "max_workspaces":
                            int m;
                            if (int.TryParse(v, out m) && m >= 1 && m <= 9) cfg.MaxWorkspaces = m;
                            break;
                    }
                }
            }
            catch { }
            return cfg;
        }

        private static bool ParseBool(string s, bool fallback)
        {
            string l = s.ToLowerInvariant();
            if (l == "1" || l == "true" || l == "yes" || l == "on") return true;
            if (l == "0" || l == "false" || l == "no" || l == "off") return false;
            return fallback;
        }
    }

    internal sealed class VirtualDesktopController
    {
        private readonly uint _build;
        private readonly bool _is24H2Plus;

        private IServiceProvider10 _shell;
        private object _vdMgrRaw;
        private IApplicationViewCollection _appViewCollection;
        private IVirtualDesktopPinnedApps _pinnedApps;
        private IVirtualDesktopManager _publicVdMgr;

        private readonly HashSet<Guid> _autoCreatedIds = new HashSet<Guid>();
        private readonly Dictionary<Guid, IntPtr> _lastFocusedByDesktop = new Dictionary<Guid, IntPtr>();
        private Guid _previousDesktopId = Guid.Empty;

        private IntPtr _activeDragHwnd = IntPtr.Zero;
        private int _activeDragBtnVk;
        private int _activeDragOffsetX;
        private int _activeDragOffsetY;
        private int _activeDragLastX;
        private int _activeDragLastY;
        private bool _activeDragManual;

        public bool IsActiveDragRunning
        {
            get { return _activeDragHwnd != IntPtr.Zero; }
        }

        public VirtualDesktopController()
        {
            _build = Native.GetWindowsBuildNumber();
            _is24H2Plus = _build >= 26100;
        }

        private void EnsureConnected()
        {
            if (_shell != null && _vdMgrRaw != null) return;

            Type shellType = Type.GetTypeFromCLSID(Guids.CLSID_ImmersiveShell);
            _shell = (IServiceProvider10)Activator.CreateInstance(shellType);

            Guid svcVd = Guids.CLSID_VirtualDesktopManagerInternal;
            Guid iidVd = Guids.IID_IVirtualDesktopMgrInternal_Win11_23H2;
            object mgr;
            int hr = _shell.QueryService(ref svcVd, ref iidVd, out mgr);
            if (hr != 0 || mgr == null)
            {
                Guid alt = Guids.IID_IVirtualDesktopMgrInternal_Win11_22H2_Alt;
                hr = _shell.QueryService(ref svcVd, ref alt, out mgr);
            }
            if (hr != 0 || mgr == null)
            {
                Marshal.ThrowExceptionForHR(hr);
            }
            _vdMgrRaw = mgr;

            Guid svcAv = Guids.CLSID_ApplicationViewCollection;
            Guid iidAv = Guids.IID_IApplicationViewCollection;
            object av;
            if (_shell.QueryService(ref svcAv, ref iidAv, out av) == 0 && av != null)
            {
                _appViewCollection = (IApplicationViewCollection)av;
            }

            Guid svcPin = Guids.CLSID_VirtualDesktopPinnedApps;
            Guid iidPin = Guids.IID_IVirtualDesktopPinnedApps;
            object pin;
            if (_shell.QueryService(ref svcPin, ref iidPin, out pin) == 0 && pin != null)
            {
                _pinnedApps = (IVirtualDesktopPinnedApps)pin;
            }

            try
            {
                Type pubType = Type.GetTypeFromCLSID(Guids.CLSID_VirtualDesktopManager);
                _publicVdMgr = (IVirtualDesktopManager)Activator.CreateInstance(pubType);
            }
            catch { }
        }

        private void ResetConnection()
        {
            _shell = null;
            _vdMgrRaw = null;
            _appViewCollection = null;
            _pinnedApps = null;
            _publicVdMgr = null;
        }

        private IVirtualDesktopManagerInternal24H2 Mgr24
        {
            get { return (IVirtualDesktopManagerInternal24H2)_vdMgrRaw; }
        }

        private IVirtualDesktopManagerInternal23H2 Mgr23
        {
            get { return (IVirtualDesktopManagerInternal23H2)_vdMgrRaw; }
        }

        private int GetCountInternal()
        {
            return _is24H2Plus ? Mgr24.GetCount() : Mgr23.GetCount();
        }

        private IVirtualDesktop24H2 GetCurrentDesktopInternal()
        {
            return _is24H2Plus ? Mgr24.GetCurrentDesktop() : Mgr23.GetCurrentDesktop();
        }

        private void GetDesktopsInternal(out IObjectArray arr)
        {
            if (_is24H2Plus) Mgr24.GetDesktops(out arr);
            else Mgr23.GetDesktops(out arr);
        }

        private void SwitchDesktopInternal(IVirtualDesktop24H2 desktop, bool animate)
        {
            if (_is24H2Plus)
            {
                if (animate) Mgr24.SwitchDesktopWithAnimation(desktop);
                else Mgr24.SwitchDesktop(desktop);
            }
            else
            {
                if (animate) Mgr23.SwitchDesktopWithAnimation(desktop);
                else Mgr23.SwitchDesktop(desktop);
            }
        }

        private IVirtualDesktop24H2 CreateDesktopInternal()
        {
            return _is24H2Plus ? Mgr24.CreateDesktop() : Mgr23.CreateDesktop();
        }

        private void RemoveDesktopInternal(IVirtualDesktop24H2 desktop, IVirtualDesktop24H2 fallback)
        {
            if (_is24H2Plus) Mgr24.RemoveDesktop(desktop, fallback);
            else Mgr23.RemoveDesktop(desktop, fallback);
        }

        private void MoveViewToDesktopInternal(IApplicationView view, IVirtualDesktop24H2 desktop)
        {
            if (_is24H2Plus) Mgr24.MoveViewToDesktop(view, desktop);
            else Mgr23.MoveViewToDesktop(view, desktop);
        }

        private bool CanViewMoveInternal(IApplicationView view)
        {
            return _is24H2Plus ? Mgr24.CanViewMoveDesktops(view) : Mgr23.CanViewMoveDesktops(view);
        }

        private void SetDesktopNameInternal(IVirtualDesktop24H2 desktop, string name)
        {
            IntPtr hstr = IntPtr.Zero;
            try
            {
                if (Native.WindowsCreateString(name, name.Length, out hstr) == 0 && hstr != IntPtr.Zero)
                {
                    if (_is24H2Plus) Mgr24.SetDesktopName(desktop, hstr);
                    else Mgr23.SetDesktopName(desktop, hstr);
                }
            }
            finally
            {
                if (hstr != IntPtr.Zero) Native.WindowsDeleteString(hstr);
            }
        }

        private List<IVirtualDesktop24H2> GetDesktopList()
        {
            IObjectArray arr = null;
            List<IVirtualDesktop24H2> list = new List<IVirtualDesktop24H2>();
            try
            {
                GetDesktopsInternal(out arr);
                if (arr == null) return list;

                uint count;
                arr.GetCount(out count);
                Guid iid = Guids.IID_IVirtualDesktop_Win11_23H2;
                for (uint i = 0; i < count; i++)
                {
                    object obj;
                    if (arr.GetAt(i, ref iid, out obj) == 0 && obj != null)
                    {
                        list.Add((IVirtualDesktop24H2)obj);
                    }
                }
                return list;
            }
            finally
            {
                if (arr != null) Marshal.ReleaseComObject(arr);
            }
        }

        private int IndexOfDesktop(List<IVirtualDesktop24H2> list, Guid id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].GetId() == id) return i;
            }
            return -1;
        }

        private List<IVirtualDesktop24H2> EnsureDesktopCount(int targetCount, bool nameWorkspaces, bool animate)
        {
            List<IVirtualDesktop24H2> list = GetDesktopList();
            bool createdAny = false;
            while (list.Count < targetCount)
            {
                IVirtualDesktop24H2 created = CreateDesktopInternal();
                if (created == null) break;
                createdAny = true;
                Guid newId = created.GetId();
                _autoCreatedIds.Add(newId);
                if (nameWorkspaces)
                {
                    SetDesktopNameInternal(created, "Workspace " + (list.Count + 1));
                }
                list.Add(created);
            }
            if (createdAny && animate)
            {
                Thread.Sleep(30);
            }
            return list;
        }

        private void RecordCurrentFocus(Guid currentId)
        {
            IntPtr fg = Native.GetForegroundWindow();
            if (fg == IntPtr.Zero || Native.IsIconic(fg) || IsShellOrIgnoredWindow(fg)) return;
            if (_publicVdMgr != null)
            {
                Guid wDesk;
                if (_publicVdMgr.GetWindowDesktopId(fg, out wDesk) == 0 && wDesk == currentId)
                {
                    _lastFocusedByDesktop[currentId] = fg;
                }
            }
            else
            {
                _lastFocusedByDesktop[currentId] = fg;
            }
        }

        private bool IsShellOrIgnoredWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return true;
            IntPtr shell = Native.GetShellWindow();
            if (hwnd == shell) return true;

            StringBuilder sb = new StringBuilder(64);
            Native.GetClassName(hwnd, sb, sb.Capacity);
            string cls = sb.ToString();
            if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                cls == "Progman" || cls == "WorkerW" || cls == "ForegroundStaging" ||
                cls == "Windows.UI.Core.CoreWindow" || cls == "ApplicationManager_DesktopShellWindow")
            {
                return true;
            }
            return false;
        }

        private bool IsTrackableAppWindow(IntPtr hwnd)
        {
            if (!Native.IsWindowVisible(hwnd)) return false;
            if (IsShellOrIgnoredWindow(hwnd)) return false;

            long exStyle = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
            if ((exStyle & Native.WS_EX_TOOLWINDOW) != 0 && (exStyle & Native.WS_EX_APPWINDOW) == 0)
                return false;
            if ((exStyle & Native.WS_EX_NOACTIVATE) != 0)
                return false;

            IntPtr owner = Native.GetWindow(hwnd, Native.GW_OWNER);
            if (owner != IntPtr.Zero && (exStyle & Native.WS_EX_APPWINDOW) == 0)
                return false;

            Native.RECT r;
            if (Native.GetWindowRect(hwnd, out r))
            {
                if ((r.Right - r.Left) <= 1 || (r.Bottom - r.Top) <= 1) return false;
            }

            if (Native.GetWindowTextLength(hwnd) == 0)
            {
                StringBuilder sb = new StringBuilder(64);
                Native.GetClassName(hwnd, sb, sb.Capacity);
                if (sb.ToString() != "ApplicationFrameWindow") return false;
            }

            if (_pinnedApps != null && _appViewCollection != null)
            {
                IApplicationView view;
                if (_appViewCollection.GetViewForHwnd(hwnd, out view) == 0 && view != null)
                {
                    try
                    {
                        if (_pinnedApps.IsViewPinned(view)) return false;
                    }
                    catch { }
                }
            }

            return true;
        }

        private bool IsUserWindowOnDesktop(IntPtr hwnd, Guid desktopId)
        {
            if (!IsTrackableAppWindow(hwnd)) return false;

            if (_publicVdMgr != null)
            {
                Guid wDesk;
                if (_publicVdMgr.GetWindowDesktopId(hwnd, out wDesk) == 0)
                {
                    return wDesk == desktopId;
                }
            }
            return false;
        }

        private HashSet<Guid> GetOccupiedDesktopIds()
        {
            HashSet<Guid> occupied = new HashSet<Guid>();
            Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
            {
                if (!IsTrackableAppWindow(hwnd)) return true;

                if (_publicVdMgr != null)
                {
                    Guid dId;
                    if (_publicVdMgr.GetWindowDesktopId(hwnd, out dId) == 0 && dId != Guid.Empty)
                    {
                        occupied.Add(dId);
                    }
                }
                return true;
            }, IntPtr.Zero);
            return occupied;
        }

        private void PruneTrailingEmpty(List<IVirtualDesktop24H2> list, Guid currentId, WorkspaceConfig cfg)
        {
            if (cfg.PruneEmpty == "false") return;
            if (list.Count <= 1) return;

            HashSet<Guid> occupied = GetOccupiedDesktopIds();
            IVirtualDesktop24H2 currentDesktop = null;
            int currentIdx = IndexOfDesktop(list, currentId);
            if (currentIdx >= 0) currentDesktop = list[currentIdx];

            for (int i = list.Count - 1; i >= 1; i--)
            {
                IVirtualDesktop24H2 d = list[i];
                Guid id = d.GetId();
                if (id == currentId) break;
                if (occupied.Contains(id)) break;

                if (cfg.PruneEmpty == "auto")
                {
                    if (!_autoCreatedIds.Contains(id)) break;
                    string name = Native.HStringToString(d.GetName());
                    if (!string.IsNullOrEmpty(name) && !name.StartsWith("Workspace ")) break;
                }

                if (currentDesktop != null)
                {
                    try
                    {
                        RemoveDesktopInternal(d, currentDesktop);
                        _autoCreatedIds.Remove(id);
                        _lastFocusedByDesktop.Remove(id);
                    }
                    catch { }
                }
            }
        }

        private bool IsFocusableUserWindowOnDesktop(IntPtr hwnd, Guid desktopId)
        {
            if (!IsUserWindowOnDesktop(hwnd, desktopId)) return false;
            if (Native.IsIconic(hwnd)) return false;

            int cloaked = 0;
            if (Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 &&
                (cloaked & 1) != 0)
            {
                return false;
            }
            return true;
        }

        private void RestoreFocusOnDesktop(Guid targetId, IntPtr preferredHwnd)
        {
            IntPtr candidate = IntPtr.Zero;

            if (preferredHwnd != IntPtr.Zero && IsFocusableUserWindowOnDesktop(preferredHwnd, targetId))
            {
                candidate = preferredHwnd;
            }
            else
            {
                IntPtr lastHwnd;
                if (_lastFocusedByDesktop.TryGetValue(targetId, out lastHwnd) &&
                    IsFocusableUserWindowOnDesktop(lastHwnd, targetId))
                {
                    candidate = lastHwnd;
                }
            }

            if (candidate == IntPtr.Zero)
            {
                Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                {
                    if (IsFocusableUserWindowOnDesktop(hwnd, targetId))
                    {
                        candidate = hwnd;
                        return false;
                    }
                    return true;
                }, IntPtr.Zero);
            }

            if (candidate != IntPtr.Zero)
            {
                ForceForeground(candidate);
            }
            else
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (fg != IntPtr.Zero && !IsShellOrIgnoredWindow(fg))
                {
                    IntPtr shell = Native.GetShellWindow();
                    if (shell != IntPtr.Zero) ForceForeground(shell);
                }
            }
        }

        private static void ForceForeground(IntPtr targetHwnd)
        {
            if (targetHwnd == IntPtr.Zero || !Native.IsWindow(targetHwnd)) return;

            // Never un-minimize user-minimized windows during desktop switch focus restore
            if (Native.IsIconic(targetHwnd)) return;

            IntPtr fg = Native.GetForegroundWindow();
            if (fg == targetHwnd) return;

            uint fgPid;
            uint fgTid = fg != IntPtr.Zero ? Native.GetWindowThreadProcessId(fg, out fgPid) : 0;
            uint curTid = Native.GetCurrentThreadId();
            bool attached = false;

            try
            {
                if (fgTid != 0 && fgTid != curTid)
                {
                    attached = Native.AttachThreadInput(curTid, fgTid, true);
                }
                Native.AllowSetForegroundWindow(Native.ASFW_ANY);
                Native.BringWindowToTop(targetHwnd);
                Native.SetForegroundWindow(targetHwnd);
            }
            finally
            {
                if (attached) Native.AttachThreadInput(curTid, fgTid, false);
            }
        }

        public void ExecuteWithRetry(Action action)
        {
            try
            {
                EnsureConnected();
                action();
            }
            catch (COMException)
            {
                ResetConnection();
                EnsureConnected();
                action();
            }
            catch (InvalidCastException)
            {
                ResetConnection();
                EnsureConnected();
                action();
            }
        }

        private bool ResolveMovableView(IntPtr hwnd, out IntPtr resolvedHwnd, out IApplicationView view)
        {
            resolvedHwnd = hwnd;
            view = null;
            if (_appViewCollection == null || hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return false;

            int hr = _appViewCollection.GetViewForHwnd(hwnd, out view);
            if (hr != 0 || view == null)
            {
                IntPtr root = Native.GetAncestor(hwnd, Native.GA_ROOT);
                if (root != IntPtr.Zero && root != hwnd)
                {
                    hr = _appViewCollection.GetViewForHwnd(root, out view);
                    if (hr == 0 && view != null) resolvedHwnd = root;
                }
            }
            if (hr != 0 || view == null)
            {
                IntPtr owner = Native.GetWindow(hwnd, Native.GW_OWNER);
                if (owner != IntPtr.Zero)
                {
                    hr = _appViewCollection.GetViewForHwnd(owner, out view);
                    if (hr == 0 && view != null) resolvedHwnd = owner;
                }
            }
            if (hr != 0 || view == null) return false;
            try
            {
                return CanViewMoveInternal(view);
            }
            catch
            {
                return true;
            }
        }

        public static int GetPrimaryMouseButtonVk()
        {
            return Native.GetSystemMetrics(Native.SM_SWAPBUTTON) != 0 ? Native.VK_RBUTTON : Native.VK_LBUTTON;
        }

        public static bool IsMouseButtonDown(int vk)
        {
            return (Native.GetAsyncKeyState(vk) & 0x8000) != 0;
        }

        private static bool IsResizeCursor()
        {
            Native.CURSORINFO ci = new Native.CURSORINFO();
            ci.cbSize = Marshal.SizeOf(typeof(Native.CURSORINFO));
            if (!Native.GetCursorInfo(out ci) || (ci.flags & Native.CURSOR_SHOWING) == 0 || ci.hCursor == IntPtr.Zero)
                return false;

            return ci.hCursor == Native.LoadCursor(IntPtr.Zero, new IntPtr(Native.IDC_SIZENWSE)) ||
                   ci.hCursor == Native.LoadCursor(IntPtr.Zero, new IntPtr(Native.IDC_SIZENESW)) ||
                   ci.hCursor == Native.LoadCursor(IntPtr.Zero, new IntPtr(Native.IDC_SIZEWE)) ||
                   ci.hCursor == Native.LoadCursor(IntPtr.Zero, new IntPtr(Native.IDC_SIZENS));
        }

        private static bool IsWindowInNativeMove(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return false;

            Native.GUITHREADINFO gti = new Native.GUITHREADINFO();
            gti.cbSize = Marshal.SizeOf(typeof(Native.GUITHREADINFO));
            if (Native.GetGUIThreadInfo(0, ref gti) && (gti.flags & Native.GUI_INMOVESIZE) != 0 && gti.hwndMoveSize != IntPtr.Zero)
            {
                if (gti.hwndMoveSize == hwnd || Native.GetAncestor(gti.hwndMoveSize, Native.GA_ROOT) == hwnd)
                    return true;
            }

            uint pid;
            uint tid = Native.GetWindowThreadProcessId(hwnd, out pid);
            if (tid != 0)
            {
                Native.GUITHREADINFO tgti = new Native.GUITHREADINFO();
                tgti.cbSize = Marshal.SizeOf(typeof(Native.GUITHREADINFO));
                if (Native.GetGUIThreadInfo(tid, ref tgti) && (tgti.flags & Native.GUI_INMOVESIZE) != 0 && tgti.hwndMoveSize != IntPtr.Zero)
                {
                    if (tgti.hwndMoveSize == hwnd || Native.GetAncestor(tgti.hwndMoveSize, Native.GA_ROOT) == hwnd)
                        return true;
                }
            }
            return false;
        }

        private IntPtr DetectDraggedWindow(IntPtr customDragHint, out int btnVk, out Native.RECT winRect, out Native.POINT cursorPt)
        {
            winRect = new Native.RECT();
            cursorPt = new Native.POINT();
            btnVk = GetPrimaryMouseButtonVk();
            if (!IsMouseButtonDown(btnVk))
            {
                _activeDragHwnd = IntPtr.Zero;
                _activeDragManual = false;
                return IntPtr.Zero;
            }

            if (_activeDragHwnd != IntPtr.Zero && Native.IsWindow(_activeDragHwnd) && !IsShellOrIgnoredWindow(_activeDragHwnd))
            {
                if (Native.GetWindowRect(_activeDragHwnd, out winRect) && Native.GetCursorPos(out cursorPt))
                    return _activeDragHwnd;
            }

            Native.GUITHREADINFO gti = new Native.GUITHREADINFO();
            gti.cbSize = Marshal.SizeOf(typeof(Native.GUITHREADINFO));
            IntPtr moveHwnd = IntPtr.Zero;
            if (Native.GetGUIThreadInfo(0, ref gti) && (gti.flags & Native.GUI_INMOVESIZE) != 0 && gti.hwndMoveSize != IntPtr.Zero)
            {
                moveHwnd = gti.hwndMoveSize;
            }
            else
            {
                IntPtr fg = Native.GetForegroundWindow();
                if (fg != IntPtr.Zero)
                {
                    uint pid;
                    uint tid = Native.GetWindowThreadProcessId(fg, out pid);
                    if (tid != 0 && Native.GetGUIThreadInfo(tid, ref gti) && (gti.flags & Native.GUI_INMOVESIZE) != 0 && gti.hwndMoveSize != IntPtr.Zero)
                    {
                        moveHwnd = gti.hwndMoveSize;
                    }
                }
            }

            if (moveHwnd != IntPtr.Zero && !IsResizeCursor())
            {
                IntPtr root = Native.GetAncestor(moveHwnd, Native.GA_ROOT);
                IntPtr cand = (root != IntPtr.Zero) ? root : moveHwnd;
                if (!IsShellOrIgnoredWindow(cand) && Native.GetWindowRect(cand, out winRect) && Native.GetCursorPos(out cursorPt))
                    return cand;
            }

            if (customDragHint != IntPtr.Zero && Native.IsWindow(customDragHint) && !IsShellOrIgnoredWindow(customDragHint))
            {
                if (Native.GetWindowRect(customDragHint, out winRect) && Native.GetCursorPos(out cursorPt))
                    return customDragHint;
            }

            return IntPtr.Zero;
        }

        public void TickActiveDrag()
        {
            if (_activeDragHwnd == IntPtr.Zero) return;
            if (!Native.IsWindow(_activeDragHwnd) || !IsMouseButtonDown(_activeDragBtnVk))
            {
                _activeDragHwnd = IntPtr.Zero;
                _activeDragManual = false;
                return;
            }

            if (_activeDragManual)
            {
                if (IsWindowInNativeMove(_activeDragHwnd))
                {
                    _activeDragManual = false;
                    return;
                }
                Native.POINT pt;
                if (Native.GetCursorPos(out pt) && (pt.x != _activeDragLastX || pt.y != _activeDragLastY))
                {
                    _activeDragLastX = pt.x;
                    _activeDragLastY = pt.y;
                    Native.SetWindowPos(
                        _activeDragHwnd,
                        IntPtr.Zero,
                        pt.x - _activeDragOffsetX,
                        pt.y - _activeDragOffsetY,
                        0,
                        0,
                        Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
                }
            }
        }

        private void CompleteSwitch(List<IVirtualDesktop24H2> list, Guid curId, IVirtualDesktop24H2 target, Guid targetId, IntPtr preferredHwnd, WorkspaceConfig cfg)
        {
            if (preferredHwnd == IntPtr.Zero)
            {
                RecordCurrentFocus(curId);
            }
            _previousDesktopId = curId;

            SwitchDesktopInternal(target, cfg.Animate);
            if (cfg.Animate)
            {
                Thread.Sleep(240);
            }
            else if (cfg.FocusRestore)
            {
                Thread.Sleep(15);
            }

            if (cfg.FocusRestore)
            {
                RestoreFocusOnDesktop(targetId, preferredHwnd);
            }
            PruneTrailingEmpty(list, targetId, cfg);
        }

        private void SwitchAndCarryDraggedWindow(List<IVirtualDesktop24H2> list, Guid curId, IVirtualDesktop24H2 target, Guid targetId, IntPtr dragHwnd, int btnVk, Native.RECT startRect, Native.POINT startCursor, WorkspaceConfig cfg)
        {
            IntPtr resolvedHwnd;
            IApplicationView view;
            if (!ResolveMovableView(dragHwnd, out resolvedHwnd, out view))
            {
                CompleteSwitch(list, curId, target, targetId, IntPtr.Zero, cfg);
                return;
            }
            if (targetId == curId) return;

            int offsetX;
            int offsetY;
            if (_activeDragHwnd == resolvedHwnd)
            {
                offsetX = _activeDragOffsetX;
                offsetY = _activeDragOffsetY;
            }
            else
            {
                Native.RECT r = startRect;
                if (resolvedHwnd != dragHwnd) Native.GetWindowRect(resolvedHwnd, out r);
                offsetX = startCursor.x - r.Left;
                offsetY = startCursor.y - r.Top;
            }

            MoveViewToDesktopInternal(view, target);
            _lastFocusedByDesktop[targetId] = resolvedHwnd;
            _previousDesktopId = curId;

            SwitchDesktopInternal(target, cfg.Animate);

            int waitMs = cfg.Animate ? 240 : 15;
            int elapsed = 0;
            bool manual = false;
            Native.POINT lastPt = startCursor;
            while (elapsed < waitMs)
            {
                int slice = Math.Min(12, waitMs - elapsed);
                Thread.Sleep(slice);
                elapsed += slice;

                if (!IsMouseButtonDown(btnVk)) break;
                if (!manual && !IsWindowInNativeMove(resolvedHwnd))
                {
                    manual = true;
                }
                if (manual)
                {
                    Native.POINT curPt;
                    if (Native.GetCursorPos(out curPt) && (curPt.x != lastPt.x || curPt.y != lastPt.y))
                    {
                        lastPt = curPt;
                        Native.SetWindowPos(
                            resolvedHwnd,
                            IntPtr.Zero,
                            curPt.x - offsetX,
                            curPt.y - offsetY,
                            0,
                            0,
                            Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
                    }
                }
            }

            if (IsMouseButtonDown(btnVk))
            {
                Native.POINT curPt;
                Native.GetCursorPos(out curPt);
                _activeDragHwnd = resolvedHwnd;
                _activeDragBtnVk = btnVk;
                _activeDragOffsetX = offsetX;
                _activeDragOffsetY = offsetY;
                _activeDragLastX = curPt.x;
                _activeDragLastY = curPt.y;
                _activeDragManual = !IsWindowInNativeMove(resolvedHwnd);
                if (_activeDragManual)
                {
                    Native.SetWindowPos(
                        resolvedHwnd,
                        IntPtr.Zero,
                        curPt.x - offsetX,
                        curPt.y - offsetY,
                        0,
                        0,
                        Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
                }
            }
            else
            {
                _activeDragHwnd = IntPtr.Zero;
                _activeDragManual = false;
            }

            if (cfg.FocusRestore && Native.GetForegroundWindow() != resolvedHwnd)
            {
                ForceForeground(resolvedHwnd);
            }
            PruneTrailingEmpty(list, targetId, cfg);
        }

        public void SwitchToWorkspace(int number1Based, WorkspaceConfig cfg, IntPtr customDragHint = default(IntPtr))
        {
            if (number1Based < 1 || number1Based > cfg.MaxWorkspaces) return;

            ExecuteWithRetry(delegate
            {
                int dragBtnVk = 0;
                Native.RECT dragRect = new Native.RECT();
                Native.POINT dragCursor = new Native.POINT();
                IntPtr dragHwnd = cfg.DragFollow
                    ? DetectDraggedWindow(customDragHint, out dragBtnVk, out dragRect, out dragCursor)
                    : IntPtr.Zero;

                IVirtualDesktop24H2 cur = GetCurrentDesktopInternal();
                Guid curId = cur.GetId();
                List<IVirtualDesktop24H2> list = EnsureDesktopCount(number1Based, cfg.NameWorkspaces, cfg.Animate);

                int targetIdx = number1Based - 1;
                if (targetIdx >= list.Count) return;

                IVirtualDesktop24H2 target = list[targetIdx];
                Guid targetId = target.GetId();

                if (dragHwnd != IntPtr.Zero)
                {
                    SwitchAndCarryDraggedWindow(list, curId, target, targetId, dragHwnd, dragBtnVk, dragRect, dragCursor, cfg);
                    return;
                }

                if (targetId == curId)
                {
                    if (cfg.AutoBackAndForth && _previousDesktopId != Guid.Empty && _previousDesktopId != curId)
                    {
                        int prevIdx = IndexOfDesktop(list, _previousDesktopId);
                        if (prevIdx >= 0)
                        {
                            target = list[prevIdx];
                            targetId = _previousDesktopId;
                        }
                        else return;
                    }
                    else
                    {
                        return;
                    }
                }

                CompleteSwitch(list, curId, target, targetId, IntPtr.Zero, cfg);
            });
        }

        public void ToggleBackAndForth(WorkspaceConfig cfg)
        {
            if (_previousDesktopId == Guid.Empty) return;

            ExecuteWithRetry(delegate
            {
                IVirtualDesktop24H2 cur = GetCurrentDesktopInternal();
                Guid curId = cur.GetId();
                if (_previousDesktopId == curId) return;

                List<IVirtualDesktop24H2> list = GetDesktopList();
                int idx = IndexOfDesktop(list, _previousDesktopId);
                if (idx < 0) return;

                IVirtualDesktop24H2 target = list[idx];
                Guid targetId = _previousDesktopId;

                CompleteSwitch(list, curId, target, targetId, IntPtr.Zero, cfg);
            });
        }

        public void StepWorkspace(int delta, WorkspaceConfig cfg, IntPtr customDragHint = default(IntPtr))
        {
            ExecuteWithRetry(delegate
            {
                int dragBtnVk = 0;
                Native.RECT dragRect = new Native.RECT();
                Native.POINT dragCursor = new Native.POINT();
                IntPtr dragHwnd = cfg.DragFollow
                    ? DetectDraggedWindow(customDragHint, out dragBtnVk, out dragRect, out dragCursor)
                    : IntPtr.Zero;

                IVirtualDesktop24H2 cur = GetCurrentDesktopInternal();
                Guid curId = cur.GetId();
                List<IVirtualDesktop24H2> list = GetDesktopList();
                if (list.Count <= 1) return;

                int curIdx = IndexOfDesktop(list, curId);
                if (curIdx < 0) return;

                int nextIdx = curIdx + delta;
                if (nextIdx < 0)
                {
                    if (!cfg.WrapAround) return;
                    nextIdx = list.Count - 1;
                }
                else if (nextIdx >= list.Count)
                {
                    if (!cfg.WrapAround) return;
                    nextIdx = 0;
                }

                if (nextIdx == curIdx) return;

                IVirtualDesktop24H2 target = list[nextIdx];
                Guid targetId = target.GetId();

                if (dragHwnd != IntPtr.Zero)
                {
                    SwitchAndCarryDraggedWindow(list, curId, target, targetId, dragHwnd, dragBtnVk, dragRect, dragCursor, cfg);
                    return;
                }

                CompleteSwitch(list, curId, target, targetId, IntPtr.Zero, cfg);
            });
        }

        public void MoveActiveWindowToWorkspace(int number1Based, bool follow, WorkspaceConfig cfg)
        {
            if (number1Based < 1 || number1Based > cfg.MaxWorkspaces) return;

            IntPtr rawHwnd = Native.GetForegroundWindow();
            if (rawHwnd == IntPtr.Zero || IsShellOrIgnoredWindow(rawHwnd)) return;

            ExecuteWithRetry(delegate
            {
                IntPtr hwnd;
                IApplicationView view;
                if (!ResolveMovableView(rawHwnd, out hwnd, out view)) return;

                IVirtualDesktop24H2 cur = GetCurrentDesktopInternal();
                Guid curId = cur.GetId();
                List<IVirtualDesktop24H2> list = EnsureDesktopCount(number1Based, cfg.NameWorkspaces, cfg.Animate);

                int targetIdx = number1Based - 1;
                if (targetIdx >= list.Count) return;

                IVirtualDesktop24H2 target = list[targetIdx];
                Guid targetId = target.GetId();

                if (targetId != curId)
                {
                    MoveViewToDesktopInternal(view, target);
                    _lastFocusedByDesktop[targetId] = hwnd;
                }

                if (follow && targetId != curId)
                {
                    CompleteSwitch(list, curId, target, targetId, hwnd, cfg);
                }
                else if (!follow && cfg.FocusRestore)
                {
                    RestoreFocusOnDesktop(curId, IntPtr.Zero);
                }
            });
        }

        public void GetStatus(out int currentIndex1Based, out int totalCount, out string currentName)
        {
            int idxOut = 1;
            int cntOut = 1;
            string nameOut = "Desktop 1";
            ExecuteWithRetry(delegate
            {
                IVirtualDesktop24H2 cur = GetCurrentDesktopInternal();
                Guid curId = cur.GetId();
                List<IVirtualDesktop24H2> list = GetDesktopList();
                cntOut = list.Count;
                int idx = IndexOfDesktop(list, curId);
                idxOut = idx >= 0 ? idx + 1 : 1;
                nameOut = Native.HStringToString(cur.GetName());
                if (string.IsNullOrEmpty(nameOut)) nameOut = "Desktop " + idxOut;
            });
            currentIndex1Based = idxOut;
            totalCount = cntOut;
            currentName = nameOut;
        }
    }

    internal static class DaemonApp
    {
        private const string MutexName = "Local\\KarioWorkspaceDaemon";
        private const string StopEventName = "Local\\KarioWorkspaceStop";
        private const string ReloadEventName = "Local\\KarioWorkspaceReload";

        private const int ACT_SWITCH = 1;
        private const int ACT_MOVE_FOLLOW = 2;
        private const int ACT_MOVE_SILENT = 3;
        private const int ACT_STEP = 4;
        private const int ACT_BACK_FORTH = 5;

        private static volatile WorkspaceConfig _cfg;
        private static string _cfgPath;
        private static VirtualDesktopController _controller;

        private static uint _hookThreadId;
        private static uint _workerThreadId;
        private static IntPtr _kbdHook = IntPtr.Zero;
        private static IntPtr _mouseHook = IntPtr.Zero;

        // Hook thread state (only accessed on HookThread)
        private static bool _lWinDown;
        private static bool _rWinDown;
        private static int _winDownTick;
        private static bool _winUsedForWorkspace;
        private static bool _lShiftDown;
        private static bool _rShiftDown;
        private static bool _lCtrlDown;
        private static bool _rCtrlDown;
        private static bool _lAltDown;
        private static bool _rAltDown;
        private static readonly bool[] _suppressedKeys = new bool[256];

        private static Native.HookProc _kbdProcDelegate;
        private static Native.HookProc _mouseProcDelegate;

        private static IntPtr _dragProbeHwnd = IntPtr.Zero;
        private static Native.RECT _dragProbeRect;
        private static Native.POINT _dragProbeCursor;
        private static IntPtr _customDragHwnd = IntPtr.Zero;
        private static void TriggerPanicMode()
        {
            PanicMode.TriggerAsync(null);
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
            catch
            {
                return new EventWaitHandle(false, EventResetMode.AutoReset, name);
            }
        }

        public static int RunDaemon(string configPath)
        {
            bool createdNew;
            using (Mutex mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    return 0;
                }

                using (EventWaitHandle stopEvent = CreateUserEvent(StopEventName))
                using (EventWaitHandle reloadEvent = CreateUserEvent(ReloadEventName))
                {
                    _cfgPath = string.IsNullOrEmpty(configPath) ? WorkspaceConfig.DefaultConfigPath() : configPath;
                    _cfg = WorkspaceConfig.Load(_cfgPath);
                    _controller = new VirtualDesktopController();

                    _workerThreadId = Native.GetCurrentThreadId();
                    Native.MSG qWorkerInit;
                    Native.PeekMessage(out qWorkerInit, IntPtr.Zero, 0, 0, 0);

                    ManualResetEvent hookReady = new ManualResetEvent(false);
                    Thread hookThread = new Thread(delegate()
                    {
                        _hookThreadId = Native.GetCurrentThreadId();
                        Native.MSG qInit;
                        Native.PeekMessage(out qInit, IntPtr.Zero, 0, 0, 0);
                        _kbdProcDelegate = KeyboardHookCallback;
                        _mouseProcDelegate = MouseHookCallback;
                        IntPtr hMod = Native.GetModuleHandle(null);
                        _kbdHook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, _kbdProcDelegate, hMod, 0);
                        hookReady.Set();

                        Native.MSG hmsg;
                        while (Native.GetMessage(out hmsg, IntPtr.Zero, 0, 0) > 0)
                        {
                            if (hmsg.message == Native.WM_APP_HOOK_MOUSE)
                            {
                                if (_mouseHook == IntPtr.Zero && (_cfg.WheelScroll || _cfg.DragFollow))
                                {
                                    _mouseHook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _mouseProcDelegate, hMod, 0);
                                }
                            }
                            else if (hmsg.message == Native.WM_APP_UNHOOK_MOUSE)
                            {
                                if (_mouseHook != IntPtr.Zero)
                                {
                                    Native.UnhookWindowsHookEx(_mouseHook);
                                    _mouseHook = IntPtr.Zero;
                                }
                            }
                            else
                            {
                                Native.TranslateMessage(ref hmsg);
                                Native.DispatchMessage(ref hmsg);
                            }
                        }

                        if (_mouseHook != IntPtr.Zero)
                        {
                            Native.UnhookWindowsHookEx(_mouseHook);
                            _mouseHook = IntPtr.Zero;
                        }
                        if (_kbdHook != IntPtr.Zero)
                        {
                            Native.UnhookWindowsHookEx(_kbdHook);
                            _kbdHook = IntPtr.Zero;
                        }
                    });
                    hookThread.IsBackground = true;
                    hookThread.Start();
                    hookReady.WaitOne();

                    if (_kbdHook == IntPtr.Zero)
                    {
                        return 2;
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    Native.TrimWorkingSet();

                    IntPtr[] waitHandles = new IntPtr[]
                    {
                        stopEvent.SafeWaitHandle.DangerousGetHandle(),
                        reloadEvent.SafeWaitHandle.DangerousGetHandle()
                    };

                    bool running = true;
                    while (running)
                    {
                        Native.MSG msg;
                        while (Native.PeekMessage(out msg, IntPtr.Zero, 0, 0, Native.PM_REMOVE))
                        {
                            if (msg.message == Native.WM_QUIT)
                            {
                                running = false;
                                break;
                            }
                            if (msg.message == Native.WM_APP_ACTION)
                            {
                                HandleAction(msg.wParam.ToInt32(), msg.lParam.ToInt32());
                                Native.TrimWorkingSet();
                            }
                            else
                            {
                                Native.TranslateMessage(ref msg);
                                Native.DispatchMessage(ref msg);
                            }
                        }

                        if (!running) break;

                        uint waitTimeout = _controller.IsActiveDragRunning ? 8u : Native.INFINITE;
                        uint waitRes = Native.MsgWaitForMultipleObjectsEx(
                            (uint)waitHandles.Length,
                            waitHandles,
                            waitTimeout,
                            Native.QS_ALLINPUT,
                            Native.MWMO_INPUTAVAILABLE);

                        if (waitRes == 0)
                        {
                            break;
                        }
                        else if (waitRes == 1)
                        {
                            _cfg = WorkspaceConfig.Load(_cfgPath);
                            Native.TrimWorkingSet();
                        }
                        else if (waitRes == 0x00000102)
                        {
                            _controller.TickActiveDrag();
                        }
                    }

                    if (_hookThreadId != 0)
                    {
                        Native.PostThreadMessage(_hookThreadId, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
                        hookThread.Join(1000);
                    }
                    return 0;
                }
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
            catch (WaitHandleCannotBeOpenedException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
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
            catch
            {
                return false;
            }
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
            catch
            {
                return false;
            }
        }

        private static void HandleAction(int action, int arg)
        {
            try
            {
                switch (action)
                {
                    case ACT_SWITCH:
                        _controller.SwitchToWorkspace(arg, _cfg, _customDragHwnd);
                        _customDragHwnd = IntPtr.Zero;
                        break;
                    case ACT_MOVE_FOLLOW:
                        _controller.MoveActiveWindowToWorkspace(arg, true, _cfg);
                        break;
                    case ACT_MOVE_SILENT:
                        _controller.MoveActiveWindowToWorkspace(arg, false, _cfg);
                        break;
                    case ACT_STEP:
                        _controller.StepWorkspace(arg, _cfg, _customDragHwnd);
                        _customDragHwnd = IntPtr.Zero;
                        break;
                    case ACT_BACK_FORTH:
                        _controller.ToggleBackAndForth(_cfg);
                        break;
                }
            }
            catch { }
        }

        private static void BeginDragProbe()
        {
            _customDragHwnd = IntPtr.Zero;
            _dragProbeHwnd = IntPtr.Zero;
            if (!_cfg.DragFollow) return;
            int btnVk = VirtualDesktopController.GetPrimaryMouseButtonVk();
            if (!VirtualDesktopController.IsMouseButtonDown(btnVk)) return;

            IntPtr fg = Native.GetForegroundWindow();
            if (fg == IntPtr.Zero) return;
            IntPtr root = Native.GetAncestor(fg, Native.GA_ROOT);
            IntPtr cand = root != IntPtr.Zero ? root : fg;
            if (Native.GetWindowRect(cand, out _dragProbeRect) && Native.GetCursorPos(out _dragProbeCursor))
            {
                _dragProbeHwnd = cand;
            }
        }

        private static void HookMouseInline()
        {
            if (_mouseHook == IntPtr.Zero && (_cfg.WheelScroll || _cfg.DragFollow))
            {
                _mouseHook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _mouseProcDelegate, Native.GetModuleHandle(null), 0);
            }
        }

        private static void UnhookMouseInline()
        {
            _dragProbeHwnd = IntPtr.Zero;
            if (_mouseHook != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(_mouseHook);
                _mouseHook = IntPtr.Zero;
            }
        }

        private static void SendMaskKey()
        {
            Native.INPUT[] inputs = new Native.INPUT[2];
            inputs[0].type = Native.INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = Native.VK_MASK;
            inputs[0].u.ki.dwFlags = 0;
            inputs[0].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            inputs[1].type = Native.INPUT_KEYBOARD;
            inputs[1].u.ki.wVk = Native.VK_MASK;
            inputs[1].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            inputs[1].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            Native.SendInput(2, inputs, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        private static void SendMaskAndWinUp(ushort winVk)
        {
            Native.INPUT[] inputs = new Native.INPUT[3];
            inputs[0].type = Native.INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = Native.VK_MASK;
            inputs[0].u.ki.dwFlags = 0;
            inputs[0].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            inputs[1].type = Native.INPUT_KEYBOARD;
            inputs[1].u.ki.wVk = Native.VK_MASK;
            inputs[1].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            inputs[1].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            inputs[2].type = Native.INPUT_KEYBOARD;
            inputs[2].u.ki.wVk = winVk;
            inputs[2].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            inputs[2].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            Native.SendInput(3, inputs, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        private static void ReconcileModifiers()
        {
            int now = Environment.TickCount;
            if ((_lWinDown || _rWinDown) && unchecked(now - _winDownTick) > 120)
            {
                if ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) == 0) _lWinDown = false;
                if ((Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) == 0) _rWinDown = false;
                if (!_lWinDown && !_rWinDown)
                {
                    _winUsedForWorkspace = false;
                    if (_mouseHook != IntPtr.Zero)
                    {
                        Native.PostThreadMessage(_hookThreadId, Native.WM_APP_UNHOOK_MOUSE, IntPtr.Zero, IntPtr.Zero);
                    }
                }
            }
            if (_lShiftDown && (Native.GetAsyncKeyState(Native.VK_LSHIFT) & 0x8000) == 0) _lShiftDown = false;
            if (_rShiftDown && (Native.GetAsyncKeyState(Native.VK_RSHIFT) & 0x8000) == 0) _rShiftDown = false;
            if (_lCtrlDown && (Native.GetAsyncKeyState(Native.VK_LCONTROL) & 0x8000) == 0) _lCtrlDown = false;
            if (_rCtrlDown && (Native.GetAsyncKeyState(Native.VK_RCONTROL) & 0x8000) == 0) _rCtrlDown = false;
            if (_lAltDown && (Native.GetAsyncKeyState(Native.VK_LMENU) & 0x8000) == 0) _lAltDown = false;
            if (_rAltDown && (Native.GetAsyncKeyState(Native.VK_RMENU) & 0x8000) == 0) _rAltDown = false;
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

                if (vk == Native.VK_LWIN || vk == Native.VK_RWIN)
                {
                    if (isDown)
                    {
                        bool alreadyDown = (vk == Native.VK_LWIN) ? _lWinDown : _rWinDown;
                        if (!alreadyDown)
                        {
                            if (vk == Native.VK_LWIN) _lWinDown = true;
                            else _rWinDown = true;
                            _winDownTick = Environment.TickCount;
                            _winUsedForWorkspace = false;
                            BeginDragProbe();
                            HookMouseInline();
                        }
                    }
                    else if (isUp)
                    {
                        bool wasUsed = _winUsedForWorkspace;
                        if (vk == Native.VK_LWIN) _lWinDown = false;
                        else _rWinDown = false;
                        if (!_lWinDown && !_rWinDown)
                        {
                            _winUsedForWorkspace = false;
                            UnhookMouseInline();
                            if (wasUsed)
                            {
                                // Mask hardware Win-up so Start Menu never opens after Win+Scroll or Win+1..9
                                SendMaskAndWinUp((ushort)vk);
                                return new IntPtr(1);
                            }
                        }
                    }
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }

                if (vk == Native.VK_LSHIFT) { _lShiftDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_RSHIFT) { _rShiftDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_LCONTROL) { _lCtrlDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_RCONTROL) { _rCtrlDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_LMENU) { _lAltDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_RMENU) { _rAltDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }

                if (isUp && vk < 256 && _suppressedKeys[vk])
                {
                    _suppressedKeys[vk] = false;
                    return new IntPtr(1);
                }

                if (isDown)
                {
                    ReconcileModifiers();
                    bool shiftAll = _lShiftDown || _rShiftDown || ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0);
                    bool ctrlAll = _lCtrlDown || _rCtrlDown || ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0);
                    bool altAll = _lAltDown || _rAltDown || ((kb.flags & Native.LLKHF_ALTDOWN) != 0);

                    if (vk == Native.VK_BACK && ctrlAll && altAll && shiftAll)
                    {
                        _suppressedKeys[vk] = true;
                        TriggerPanicMode();
                        return new IntPtr(1);
                    }

                    bool winDown = _lWinDown || _rWinDown;
                    if (winDown)
                    {
                        bool shiftDown = _lShiftDown || _rShiftDown || ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0);
                        bool ctrlDown = _lCtrlDown || _rCtrlDown || ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0);
                        bool altDown = _lAltDown || _rAltDown || ((kb.flags & Native.LLKHF_ALTDOWN) != 0);

                        if (vk >= 0x31 && vk <= 0x39 && !ctrlDown)
                        {
                            int num = (int)(vk - 0x30);
                            if (num <= _cfg.MaxWorkspaces)
                            {
                                if (!shiftDown && !altDown)
                                {
                                    if (!_suppressedKeys[vk])
                                        TriggerWorkspaceAction(ACT_SWITCH, num, vk);
                                    return new IntPtr(1);
                                }
                                if (shiftDown && !altDown)
                                {
                                    if (!_suppressedKeys[vk])
                                        TriggerWorkspaceAction(_cfg.FollowOnMove ? ACT_MOVE_FOLLOW : ACT_MOVE_SILENT, num, vk);
                                    return new IntPtr(1);
                                }
                                if (altDown && !shiftDown && _cfg.AltSilentMove)
                                {
                                    if (!_suppressedKeys[vk])
                                        TriggerWorkspaceAction(ACT_MOVE_SILENT, num, vk);
                                    return new IntPtr(1);
                                }
                            }
                        }
                        else if (_cfg.PageScroll && !ctrlDown && !altDown && !shiftDown && (vk == Native.VK_PRIOR || vk == Native.VK_NEXT))
                        {
                            int delta = (vk == Native.VK_PRIOR) ? -1 : 1;
                            TriggerWorkspaceAction(ACT_STEP, delta, vk);
                            return new IntPtr(1);
                        }
                        else if (_cfg.BacktickToggle && !ctrlDown && !altDown && !shiftDown && vk == Native.VK_OEM_3)
                        {
                            if (!_suppressedKeys[vk])
                                TriggerWorkspaceAction(ACT_BACK_FORTH, 0, vk);
                            return new IntPtr(1);
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
        }

        private static void TriggerWorkspaceAction(int action, int arg, uint vkToSuppress)
        {
            if (!_winUsedForWorkspace)
            {
                _winUsedForWorkspace = true;
                SendMaskKey();
            }
            if (vkToSuppress > 0 && vkToSuppress < 256)
            {
                _suppressedKeys[vkToSuppress] = true;
            }
            Native.PostThreadMessage(_workerThreadId, Native.WM_APP_ACTION, new IntPtr(action), new IntPtr(arg));
        }

        private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == Native.WM_MOUSEMOVE && _cfg.DragFollow && _dragProbeHwnd != IntPtr.Zero && _customDragHwnd == IntPtr.Zero)
                {
                    int btnVk = VirtualDesktopController.GetPrimaryMouseButtonVk();
                    if (VirtualDesktopController.IsMouseButtonDown(btnVk))
                    {
                        Native.MSLLHOOKSTRUCT msMove = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                        int curDx = msMove.pt.x - _dragProbeCursor.x;
                        int curDy = msMove.pt.y - _dragProbeCursor.y;
                        if (Math.Abs(curDx) >= 2 || Math.Abs(curDy) >= 2)
                        {
                            Native.RECT curRect;
                            if (Native.GetWindowRect(_dragProbeHwnd, out curRect))
                            {
                                int winDx = curRect.Left - _dragProbeRect.Left;
                                int winDy = curRect.Top - _dragProbeRect.Top;
                                int oldW = _dragProbeRect.Right - _dragProbeRect.Left;
                                int oldH = _dragProbeRect.Bottom - _dragProbeRect.Top;
                                int newW = curRect.Right - curRect.Left;
                                int newH = curRect.Bottom - curRect.Top;
                                if (oldW == newW && oldH == newH && Math.Abs(winDx - curDx) <= 4 && Math.Abs(winDy - curDy) <= 4)
                                {
                                    _customDragHwnd = _dragProbeHwnd;
                                }
                            }
                        }
                    }
                    else
                    {
                        _dragProbeHwnd = IntPtr.Zero;
                    }
                }
                else if (msg == Native.WM_MOUSEWHEEL)
                {
                    bool winDown = _lWinDown || _rWinDown ||
                        ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) != 0) ||
                        ((Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) != 0);
                    if (winDown && _cfg.WheelScroll)
                    {
                        Native.MSLLHOOKSTRUCT ms = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                        short wheelDelta = (short)((ms.mouseData >> 16) & 0xFFFF);
                        if (wheelDelta != 0)
                        {
                            if (!_winUsedForWorkspace)
                            {
                                _winUsedForWorkspace = true;
                                SendMaskKey();
                            }
                            int step = wheelDelta > 0 ? -1 : 1;
                            Native.PostThreadMessage(_workerThreadId, Native.WM_APP_ACTION, new IntPtr(ACT_STEP), new IntPtr(step));
                            return new IntPtr(1);
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                return DaemonApp.RunDaemon(null);
            }

            string cmd = args[0].ToLowerInvariant();
            if (cmd == "--daemon")
            {
                string cfgPath = args.Length > 1 ? args[1] : null;
                return DaemonApp.RunDaemon(cfgPath);
            }

            if (cmd == "--stop")
            {
                if (!DaemonApp.SignalStop()) return 1;
                for (int i = 0; i < 30; i++)
                {
                    if (!DaemonApp.IsDaemonRunning()) return 0;
                    Thread.Sleep(50);
                }
                return 0;
            }

            if (cmd == "--reload")
            {
                return DaemonApp.SignalReload() ? 0 : 1;
            }

            if (cmd == "--status")
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                bool running = DaemonApp.IsDaemonRunning();
                try
                {
                    VirtualDesktopController ctl = new VirtualDesktopController();
                    int cur, total;
                    string name;
                    ctl.GetStatus(out cur, out total, out name);
                    Console.WriteLine(string.Format("running={0};current={1};total={2};name={3}", running, cur, total, name));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format("running={0};shell={1}", running, ex.Message));
                }
                return running ? 0 : 1;
            }

            if (cmd == "--switch" && args.Length > 1)
            {
                int n;
                if (!int.TryParse(args[1], out n)) return 2;
                WorkspaceConfig cfg = WorkspaceConfig.Load(WorkspaceConfig.DefaultConfigPath());
                VirtualDesktopController ctl = new VirtualDesktopController();
                ctl.SwitchToWorkspace(n, cfg);
                return 0;
            }

            if (cmd == "--move" && args.Length > 1)
            {
                int n;
                if (!int.TryParse(args[1], out n)) return 2;
                WorkspaceConfig cfg = WorkspaceConfig.Load(WorkspaceConfig.DefaultConfigPath());
                VirtualDesktopController ctl = new VirtualDesktopController();
                ctl.MoveActiveWindowToWorkspace(n, cfg.FollowOnMove, cfg);
                return 0;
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

                bool isAdmin = IsAdministrator();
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
            ExecuteCore(localCleanup, IsAdministrator(), exitProcessWhenDone);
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
                    if (rc != 0 && canElevate && !IsAdministrator())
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

        private static string FindLauncherExe()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string cand1 = System.IO.Path.Combine(baseDir, "launcher.exe");
            if (File.Exists(cand1)) return cand1;
            string cand2 = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "apps", "launcher.exe");
            if (File.Exists(cand2)) return cand2;
            return null;
        }

        private static bool NeedsNativeHostRestore()
        {
            try
            {
                string sysApps = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                if (Directory.Exists(sysApps))
                {
                    string[] dirs = Directory.GetDirectories(sysApps);
                    for (int i = 0; i < dirs.Length; i++)
                    {
                        if (File.Exists(System.IO.Path.Combine(dirs[i], "SearchHost.exe.bak")) ||
                            File.Exists(System.IO.Path.Combine(dirs[i], "StartMenuExperienceHost.exe.bak")))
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
                if (!string.IsNullOrEmpty(launcherExe) && (IsAdministrator() || canElevate))
                {
                    int rc = RunHiddenTool(launcherExe, "--enable-native-hosts", 15000, !IsAdministrator());
                    if (rc == 0 && !NeedsNativeHostRestore()) return;
                }

                if (!IsAdministrator()) return;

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

                string sysApps = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                string backupDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks", "launcher-acl-backups");
                if (Directory.Exists(sysApps))
                {
                    string[] dirs = Directory.GetDirectories(sysApps);
                    for (int i = 0; i < dirs.Length; i++)
                    {
                        for (int j = 0; j < hostNames.Length; j++)
                        {
                            string cur = System.IO.Path.Combine(dirs[i], hostNames[j]);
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
                                string aclFile = System.IO.Path.Combine(backupDir, aclName);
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

            if (elevatedPids.Count > 0 && canElevate && !IsAdministrator())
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
