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

namespace WindowsTweaks.Shortcuts
{
    internal static class Native
    {
        public const int WH_KEYBOARD_LL = 13;

        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const int WM_SYSCOMMAND = 0x0112;
        public const int WM_QUIT = 0x0012;
        public const int WM_APP = 0x8000;
        public const int WM_APP_TRIGGER = WM_APP + 1;
        public const int WM_APP_KEYUP_REMAP = WM_APP + 2;

        public const uint PM_REMOVE = 0x0001;
        public const uint INFINITE = 0xFFFFFFFF;
        public const uint QS_ALLINPUT = 0x04FF;
        public const uint MWMO_INPUTAVAILABLE = 0x0004;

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

        public const uint LLKHF_ALTDOWN = 0x20;
        public const uint INPUT_KEYBOARD = 1;
        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const int GWL_EXSTYLE = -20;
        public const long WS_EX_TOPMOST = 0x00000008L;

        public const int SW_MINIMIZE = 6;
        public const int SW_MAXIMIZE = 3;
        public const int SW_RESTORE = 9;

        public const int SC_CLOSE = 0xF060;
        public const int SC_MONITORPOWER = 0xF170;

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint MONITOR_DEFAULTTONEAREST = 2;
        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
        public static readonly IntPtr MY_EXTRA_INFO = new IntPtr(0x57545343); // "WTSC"

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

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
        public struct MONITORINFO
        {
            public uint cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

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
        public static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        public static extern bool PeekMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max, uint remove);

        [DllImport("user32.dll")]
        public static extern int GetMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        public static extern bool PostThreadMessage(uint idThread, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint MsgWaitForMultipleObjectsEx(uint nCount, IntPtr[] pHandles, uint dwMilliseconds, uint dwWakeMask, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr GetShellWindow();

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        public static long GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            return IntPtr.Size == 8 ? GetWindowLongPtr64(hWnd, nIndex).ToInt64() : GetWindowLong32(hWnd, nIndex);
        }

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")]
        public static extern bool LockWorkStation();

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetLayeredWindowAttributes(IntPtr hWnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);

        [DllImport("user32.dll")]
        public static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        public static void TrimWorkingSet()
        {
            try
            {
                SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1));
            }
            catch { }
        }
    }

    internal sealed class CompiledRule
    {
        public int Index;
        public ParsedHotkey Trigger;
        public bool SuppressOnly;
        public bool IsOneToOneRemap;
        public bool AllowRepeat;
        public ShortcutEntry Entry;
        public ParsedHotkey TargetCombo;
    }

    internal sealed class RuleTable
    {
        public readonly Dictionary<int, CompiledRule> Map = new Dictionary<int, CompiledRule>();
        public readonly List<CompiledRule> List = new List<CompiledRule>();

        public static RuleTable Build(List<ShortcutEntry> entries)
        {
            RuleTable tbl = new RuleTable();
            HashSet<int> activeKeys = new HashSet<int>();

            // First pass: register active customized / disabled-or-rebound triggers
            for (int i = 0; i < entries.Count; i++)
            {
                ShortcutEntry e = entries[i];
                if (e.IsBuiltIn)
                {
                    if (!e.IsModifiedBuiltIn()) continue;

                    ParsedHotkey trig = HotkeyHelper.Parse(e.Hotkey);
                    if (trig == null) continue;

                    CompiledRule r = new CompiledRule();
                    r.Index = tbl.List.Count;
                    r.Trigger = trig;
                    r.Entry = e;

                    if (!e.Enabled)
                    {
                        r.SuppressOnly = true;
                    }
                    else if (string.Equals(e.ActionType, ShortcutActionType.BuiltIn, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(e.ActionType, ShortcutActionType.SendKeys, StringComparison.OrdinalIgnoreCase))
                    {
                        r.TargetCombo = HotkeyHelper.Parse(e.ActionValue);
                        if (r.TargetCombo == null)
                        {
                            r.SuppressOnly = true;
                        }
                        else
                        {
                            r.IsOneToOneRemap = (!trig.Win && !trig.Ctrl && !trig.Alt && !trig.Shift) &&
                                                (!r.TargetCombo.Win && !r.TargetCombo.Ctrl && !r.TargetCombo.Alt && !r.TargetCombo.Shift);
                            r.AllowRepeat = string.Equals(e.ActionType, ShortcutActionType.SendKeys, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                    else if (string.Equals(e.ActionType, ShortcutActionType.SystemAction, StringComparison.OrdinalIgnoreCase))
                    {
                        r.AllowRepeat = e.ActionValue == "VolumeUp" || e.ActionValue == "VolumeDown";
                    }

                    if (tbl.Map.ContainsKey(trig.KeyMask)) continue;
                    tbl.List.Add(r);
                    tbl.Map[trig.KeyMask] = r;
                    activeKeys.Add(trig.KeyMask);
                }
                else
                {
                    if (!e.Enabled) continue;
                    ParsedHotkey trig = HotkeyHelper.Parse(e.Hotkey);
                    if (trig == null) continue;
                    if (tbl.Map.ContainsKey(trig.KeyMask)) continue;

                    CompiledRule r = new CompiledRule();
                    r.Index = tbl.List.Count;
                    r.Trigger = trig;
                    r.Entry = e;

                    if (string.Equals(e.ActionType, ShortcutActionType.BuiltIn, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(e.ActionType, ShortcutActionType.SendKeys, StringComparison.OrdinalIgnoreCase))
                    {
                        r.TargetCombo = HotkeyHelper.Parse(e.ActionValue);
                        if (r.TargetCombo == null) continue;
                        r.IsOneToOneRemap = (!trig.Win && !trig.Ctrl && !trig.Alt && !trig.Shift) &&
                                            (!r.TargetCombo.Win && !r.TargetCombo.Ctrl && !r.TargetCombo.Alt && !r.TargetCombo.Shift);
                        r.AllowRepeat = true;
                    }
                    else if (string.Equals(e.ActionType, ShortcutActionType.SystemAction, StringComparison.OrdinalIgnoreCase))
                    {
                        r.AllowRepeat = e.ActionValue == "VolumeUp" || e.ActionValue == "VolumeDown";
                    }

                    tbl.List.Add(r);
                    tbl.Map[trig.KeyMask] = r;
                    activeKeys.Add(trig.KeyMask);
                }
            }

            // Second pass: suppress original defaultHotkey for rebound built-ins if requested and unclaimed
            for (int i = 0; i < entries.Count; i++)
            {
                ShortcutEntry e = entries[i];
                if (!e.IsBuiltIn || !e.SuppressOriginalOnRemap) continue;
                if (string.Equals(HotkeyHelper.Normalize(e.Hotkey), HotkeyHelper.Normalize(e.DefaultHotkey), StringComparison.OrdinalIgnoreCase))
                    continue;

                ParsedHotkey defTrig = HotkeyHelper.Parse(e.DefaultHotkey);
                if (defTrig == null || activeKeys.Contains(defTrig.KeyMask)) continue;

                CompiledRule sup = new CompiledRule();
                sup.Index = tbl.List.Count;
                sup.Trigger = defTrig;
                sup.SuppressOnly = true;
                sup.Entry = e;
                tbl.List.Add(sup);
                tbl.Map[defTrig.KeyMask] = sup;
                activeKeys.Add(defTrig.KeyMask);
            }

            return tbl;
        }
    }

    internal static class ActionExecutor
    {
        private static bool IsShellWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return true;
            if (hwnd == Native.GetShellWindow()) return true;
            StringBuilder sb = new StringBuilder(64);
            Native.GetClassName(hwnd, sb, sb.Capacity);
            string cls = sb.ToString();
            return cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                   cls == "Progman" || cls == "WorkerW";
        }

        private static Native.INPUT MakeKeyInput(ushort vk, bool keyUp)
        {
            Native.INPUT inp = new Native.INPUT();
            inp.type = Native.INPUT_KEYBOARD;
            inp.u.ki.wVk = vk;
            inp.u.ki.wScan = (ushort)Native.MapVirtualKey(vk, 0);
            uint flags = keyUp ? Native.KEYEVENTF_KEYUP : 0;
            if (HotkeyHelper.IsExtendedVk(vk)) flags |= Native.KEYEVENTF_EXTENDEDKEY;
            inp.u.ki.dwFlags = flags;
            inp.u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;
            return inp;
        }

        public static void SendSingleKey(uint vk, bool keyUp)
        {
            Native.INPUT[] arr = new Native.INPUT[] { MakeKeyInput((ushort)vk, keyUp) };
            Native.SendInput((uint)arr.Length, arr, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        public static void SendKeyCombo(ParsedHotkey target)
        {
            if (target == null || target.VkCode == 0) return;

            List<Native.INPUT> inputs = new List<Native.INPUT>();

            // Release any currently down modifiers so trigger modifiers don't leak into target combo
            int[] mods = new int[]
            {
                Native.VK_LWIN, Native.VK_RWIN,
                Native.VK_LCONTROL, Native.VK_RCONTROL,
                Native.VK_LMENU, Native.VK_RMENU,
                Native.VK_LSHIFT, Native.VK_RSHIFT
            };
            for (int i = 0; i < mods.Length; i++)
            {
                if ((Native.GetAsyncKeyState(mods[i]) & 0x8000) != 0)
                {
                    inputs.Add(MakeKeyInput((ushort)mods[i], true));
                }
            }

            if (target.Win) inputs.Add(MakeKeyInput(Native.VK_LWIN, false));
            if (target.Ctrl) inputs.Add(MakeKeyInput(Native.VK_LCONTROL, false));
            if (target.Alt) inputs.Add(MakeKeyInput(Native.VK_LMENU, false));
            if (target.Shift) inputs.Add(MakeKeyInput(Native.VK_LSHIFT, false));

            inputs.Add(MakeKeyInput((ushort)target.VkCode, false));
            inputs.Add(MakeKeyInput((ushort)target.VkCode, true));

            if (target.Shift) inputs.Add(MakeKeyInput(Native.VK_LSHIFT, true));
            if (target.Alt) inputs.Add(MakeKeyInput(Native.VK_LMENU, true));
            if (target.Ctrl) inputs.Add(MakeKeyInput(Native.VK_LCONTROL, true));
            if (target.Win) inputs.Add(MakeKeyInput(Native.VK_LWIN, true));

            Native.INPUT[] arr = inputs.ToArray();
            Native.SendInput((uint)arr.Length, arr, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        public static void Execute(CompiledRule rule)
        {
            if (rule == null || rule.SuppressOnly) return;
            ShortcutEntry e = rule.Entry;

            try
            {
                if (string.Equals(e.ActionType, ShortcutActionType.BuiltIn, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(e.ActionType, ShortcutActionType.SendKeys, StringComparison.OrdinalIgnoreCase))
                {
                    if (rule.IsOneToOneRemap)
                    {
                        SendSingleKey(rule.TargetCombo.VkCode, false);
                    }
                    else
                    {
                        SendKeyCombo(rule.TargetCombo);
                    }
                }
                else if (string.Equals(e.ActionType, ShortcutActionType.LaunchApp, StringComparison.OrdinalIgnoreCase))
                {
                    string target = Environment.ExpandEnvironmentVariables(e.ActionValue ?? "").Trim();
                    if (target.Length == 0) return;

                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = target;
                    psi.Arguments = Environment.ExpandEnvironmentVariables(e.ActionArgs ?? "");
                    psi.UseShellExecute = true;
                    if (e.RunAsAdmin) psi.Verb = "runas";
                    if (e.RunHidden) psi.WindowStyle = ProcessWindowStyle.Hidden;
                    Process.Start(psi);
                }
                else if (string.Equals(e.ActionType, ShortcutActionType.RunCommand, StringComparison.OrdinalIgnoreCase))
                {
                    string cmd = e.ActionValue ?? "";
                    if (cmd.Trim().Length == 0) return;

                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "powershell.exe";
                    string escaped = cmd.Replace("\"", "\\\"");
                    psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -Command \"" + escaped + "\"";
                    psi.UseShellExecute = true;
                    if (e.RunAsAdmin) psi.Verb = "runas";
                    if (e.RunHidden) psi.WindowStyle = ProcessWindowStyle.Hidden;
                    Process.Start(psi);
                }
                else if (string.Equals(e.ActionType, ShortcutActionType.WindowAction, StringComparison.OrdinalIgnoreCase))
                {
                    ExecuteWindowAction(e.ActionValue);
                }
                else if (string.Equals(e.ActionType, ShortcutActionType.SystemAction, StringComparison.OrdinalIgnoreCase))
                {
                    ExecuteSystemAction(e.ActionValue);
                }
            }
            catch { }
        }

        private static void ExecuteWindowAction(string action)
        {
            IntPtr fg = Native.GetForegroundWindow();
            if (IsShellWindow(fg)) return;

            switch (action)
            {
                case "CloseWindow":
                    Native.PostMessage(fg, Native.WM_SYSCOMMAND, new IntPtr(Native.SC_CLOSE), IntPtr.Zero);
                    break;
                case "MinimizeWindow":
                    Native.ShowWindow(fg, Native.SW_MINIMIZE);
                    break;
                case "ToggleMaximize":
                    Native.ShowWindow(fg, Native.IsZoomed(fg) ? Native.SW_RESTORE : Native.SW_MAXIMIZE);
                    break;
                case "ToggleAlwaysOnTop":
                    long ex = Native.GetWindowLongPtr(fg, Native.GWL_EXSTYLE);
                    bool isTop = (ex & Native.WS_EX_TOPMOST) != 0;
                    Native.SetWindowPos(fg, isTop ? Native.HWND_NOTOPMOST : Native.HWND_TOPMOST, 0, 0, 0, 0,
                        Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                    break;
                case "CenterWindow":
                    if (Native.IsZoomed(fg)) return;
                    IntPtr mon = Native.MonitorFromWindow(fg, Native.MONITOR_DEFAULTTONEAREST);
                    Native.MONITORINFO mi = new Native.MONITORINFO();
                    mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
                    Native.RECT wr;
                    if (Native.GetMonitorInfo(mon, ref mi) && Native.GetWindowRect(fg, out wr))
                    {
                        int w = wr.Right - wr.Left;
                        int h = wr.Bottom - wr.Top;
                        int cx = mi.rcWork.Left + ((mi.rcWork.Right - mi.rcWork.Left) - w) / 2;
                        int cy = mi.rcWork.Top + ((mi.rcWork.Bottom - mi.rcWork.Top) - h) / 2;
                        Native.SetWindowPos(fg, IntPtr.Zero, cx, cy, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
                    }
                    break;
            }
        }

        private static void ExecuteSystemAction(string action)
        {
            switch (action)
            {
                case "VolumeMute": TapKey(0xAD); break;
                case "VolumeDown": TapKey(0xAE); break;
                case "VolumeUp": TapKey(0xAF); break;
                case "MediaNext": TapKey(0xB0); break;
                case "MediaPrev": TapKey(0xB1); break;
                case "MediaPlayPause": TapKey(0xB3); break;
                case "LockPC":
                    Native.LockWorkStation();
                    break;
                case "SleepDisplay":
                    Native.PostMessage(Native.HWND_BROADCAST, Native.WM_SYSCOMMAND, new IntPtr(Native.SC_MONITORPOWER), new IntPtr(2));
                    break;
                case "RestartExplorer":
                    Process[] exps = Process.GetProcessesByName("explorer");
                    for (int i = 0; i < exps.Length; i++)
                    {
                        try { exps[i].Kill(); } catch { }
                    }
                    Thread.Sleep(250);
                    Process.Start("explorer.exe");
                    break;
            }
        }

        private static void TapKey(uint vk)
        {
            SendSingleKey(vk, false);
            SendSingleKey(vk, true);
        }
    }

    internal static class DaemonApp
    {
        public const string MutexName = "Local\\WindowsTweaksShortcutsDaemon";
        public const string StopEventName = "Local\\WindowsTweaksShortcutsStop";
        public const string ReloadEventName = "Local\\WindowsTweaksShortcutsReload";

        private static volatile RuleTable _rules;
        private static string _cfgPath;
        private static uint _workerThreadId;
        private static uint _hookThreadId;
        private static IntPtr _kbdHook = IntPtr.Zero;
        private static Native.HookProc _kbdProcDelegate;

        // HookThread local state
        private static bool _lWinDown, _rWinDown;
        private static bool _lCtrlDown, _rCtrlDown;
        private static bool _lAltDown, _rAltDown;
        private static bool _lShiftDown, _rShiftDown;
        private static int _winDownTick;
        private static bool _maskSentThisChord;
        private static readonly bool[] _suppressedKeys = new bool[256];
        private static readonly CompiledRule[] _activeOneToOneUp = new CompiledRule[256];
        private static int _panicTriggered;

        private static void TriggerPanicMode()
        {
            if (Interlocked.CompareExchange(ref _panicTriggered, 1, 0) != 0) return;
            Thread t = new Thread(delegate()
            {
                bool createdNew = false;
                Mutex gate = null;
                try
                {
                    gate = new Mutex(true, "Local\\KarioWindowsTweaksPanic", out createdNew);
                    if (!createdNew) return;

                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string animetaExe = Path.Combine(baseDir, "animeta.exe");
                    if (File.Exists(animetaExe))
                    {
                        try
                        {
                            ProcessStartInfo psi = new ProcessStartInfo
                            {
                                FileName = animetaExe,
                                Arguments = "--restore-system",
                                WindowStyle = ProcessWindowStyle.Hidden,
                                UseShellExecute = false,
                                CreateNoWindow = true
                            };
                            using (Process p = Process.Start(psi))
                            {
                                if (p != null) p.WaitForExit(3000);
                            }
                        }
                        catch { }
                    }

                    try
                    {
                        int zero = 0;
                        Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                        {
                            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return true;
                            Native.DwmSetWindowAttribute(hwnd, 3, ref zero, sizeof(int));
                            int cloaked = 0;
                            if (Native.DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && (cloaked & 1) != 0)
                                Native.DwmSetWindowAttribute(hwnd, 13, ref zero, sizeof(int));
                            long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                            if ((ex & 0x00080000L) != 0 && Native.IsWindowVisible(hwnd))
                            {
                                uint key; byte alpha; uint flags;
                                if (Native.GetLayeredWindowAttributes(hwnd, out key, out alpha, out flags) && (flags & 2) != 0 && alpha == 0)
                                    Native.SetLayeredWindowAttributes(hwnd, 0, 255, 2);
                            }
                            return true;
                        }, IntPtr.Zero);
                        Native.SystemParametersInfo(0x1025, 0, new IntPtr(1), 3);
                        try
                        {
                            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Control Panel\Desktop\WindowMetrics"))
                            {
                                if (k != null) k.SetValue("MinAnimate", "1", RegistryValueKind.String);
                            }
                        }
                        catch { }
                    }
                    catch { }

                    string launcherExe = Path.Combine(baseDir, "launcher.exe");
                    if (File.Exists(launcherExe))
                    {
                        try
                        {
                            string sysApps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps");
                            bool needRestore = false;
                            if (Directory.Exists(sysApps))
                            {
                                string[] dirs = Directory.GetDirectories(sysApps);
                                for (int i = 0; i < dirs.Length && !needRestore; i++)
                                {
                                    if (File.Exists(Path.Combine(dirs[i], "SearchHost.exe.bak")) ||
                                        File.Exists(Path.Combine(dirs[i], "StartMenuExperienceHost.exe.bak")))
                                        needRestore = true;
                                }
                            }
                            if (!needRestore)
                            {
                                string[] hostNames = new string[] { "SearchHost.exe", "StartMenuExperienceHost.exe" };
                                for (int i = 0; i < hostNames.Length && !needRestore; i++)
                                {
                                    try
                                    {
                                        using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + hostNames[i] + @"\WindowsTweaksDisabled", false))
                                        {
                                            if (rk != null) needRestore = true;
                                        }
                                    }
                                    catch { }
                                }
                            }
                            if (needRestore)
                            {
                                ProcessStartInfo lpsi = new ProcessStartInfo
                                {
                                    FileName = launcherExe,
                                    Arguments = "--enable-native-hosts",
                                    WindowStyle = ProcessWindowStyle.Hidden,
                                    UseShellExecute = true,
                                    Verb = "runas"
                                };
                                using (Process lp = Process.Start(lpsi)) { if (lp != null) lp.WaitForExit(5000); }
                            }
                        }
                        catch { }
                    }

                    string[] stops = new string[]
                    {
                        "Local\\KarioAnimetaStop",
                        "Local\\KarioWorkspaceStop",
                        "Local\\WindowsTweaksShortcutsStop",
                        "Local\\WindowsTweaksLauncherStop"
                    };
                    for (int i = 0; i < stops.Length; i++)
                    {
                        try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting(stops[i])) ev.Set(); } catch { }
                    }
                    Thread.Sleep(250);

                    int selfPid = Process.GetCurrentProcess().Id;
                    string[] names = new string[] { "animeta", "workspace", "shortcuts", "shortcuts-ui", "launcher" };
                    for (int i = 0; i < names.Length; i++)
                    {
                        Process[] ps = new Process[0];
                        try { ps = Process.GetProcessesByName(names[i]); } catch { }
                        for (int j = 0; j < ps.Length; j++)
                        {
                            try { if (ps[j].Id != selfPid) ps[j].Kill(); } catch { }
                        }
                    }

                    try { Native.Beep(880, 70); Native.Beep(587, 110); } catch { }
                }
                catch { }
                finally
                {
                    if (gate != null)
                    {
                        if (createdNew) { try { gate.ReleaseMutex(); } catch { } }
                        gate.Dispose();
                    }
                    Environment.Exit(0);
                }
            });
            t.IsBackground = false;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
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
                if (!createdNew) return 0;

                using (EventWaitHandle stopEvent = CreateUserEvent(StopEventName))
                using (EventWaitHandle reloadEvent = CreateUserEvent(ReloadEventName))
                {
                    _cfgPath = string.IsNullOrEmpty(configPath) ? ShortcutStore.DefaultConfigPath() : configPath;
                    _rules = RuleTable.Build(ShortcutStore.LoadOrSeed(_cfgPath));

                    _workerThreadId = Native.GetCurrentThreadId();
                    Native.MSG qInit;
                    Native.PeekMessage(out qInit, IntPtr.Zero, 0, 0, 0);

                    ManualResetEvent hookReady = new ManualResetEvent(false);
                    Thread hookThread = new Thread(delegate()
                    {
                        _hookThreadId = Native.GetCurrentThreadId();
                        Native.MSG hInit;
                        Native.PeekMessage(out hInit, IntPtr.Zero, 0, 0, 0);

                        _kbdProcDelegate = KeyboardHookCallback;
                        _kbdHook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, _kbdProcDelegate, Native.GetModuleHandle(null), 0);
                        hookReady.Set();

                        Native.MSG hmsg;
                        while (Native.GetMessage(out hmsg, IntPtr.Zero, 0, 0) > 0)
                        {
                            Native.TranslateMessage(ref hmsg);
                            Native.DispatchMessage(ref hmsg);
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

                    if (_kbdHook == IntPtr.Zero) return 2;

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
                            if (msg.message == Native.WM_APP_TRIGGER)
                            {
                                int idx = msg.wParam.ToInt32();
                                RuleTable tbl = _rules;
                                if (idx >= 0 && idx < tbl.List.Count)
                                {
                                    ActionExecutor.Execute(tbl.List[idx]);
                                }
                                Native.TrimWorkingSet();
                            }
                            else if (msg.message == Native.WM_APP_KEYUP_REMAP)
                            {
                                uint targetVk = (uint)msg.wParam.ToInt32();
                                ActionExecutor.SendSingleKey(targetVk, true);
                            }
                            else
                            {
                                Native.TranslateMessage(ref msg);
                                Native.DispatchMessage(ref msg);
                            }
                        }

                        if (!running) break;

                        uint waitRes = Native.MsgWaitForMultipleObjectsEx(
                            (uint)waitHandles.Length,
                            waitHandles,
                            Native.INFINITE,
                            Native.QS_ALLINPUT,
                            Native.MWMO_INPUTAVAILABLE);

                        if (waitRes == 0)
                        {
                            break;
                        }
                        if (waitRes == 1)
                        {
                            _rules = RuleTable.Build(ShortcutStore.LoadOrSeed(_cfgPath));
                            Native.TrimWorkingSet();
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

        private static void SendMaskKey()
        {
            Native.INPUT[] arr = new Native.INPUT[2];
            arr[0].type = Native.INPUT_KEYBOARD;
            arr[0].u.ki.wVk = Native.VK_MASK;
            arr[0].u.ki.dwFlags = 0;
            arr[0].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            arr[1].type = Native.INPUT_KEYBOARD;
            arr[1].u.ki.wVk = Native.VK_MASK;
            arr[1].u.ki.dwFlags = Native.KEYEVENTF_KEYUP;
            arr[1].u.ki.dwExtraInfo = Native.MY_EXTRA_INFO;

            Native.SendInput(2, arr, Marshal.SizeOf(typeof(Native.INPUT)));
        }

        private static void ReconcileModifiers()
        {
            int now = Environment.TickCount;
            if ((_lWinDown || _rWinDown) && unchecked(now - _winDownTick) > 120)
            {
                if ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) == 0) _lWinDown = false;
                if ((Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) == 0) _rWinDown = false;
                if (!_lWinDown && !_rWinDown) _maskSentThisChord = false;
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

                if (vk == Native.VK_LWIN)
                {
                    if (isDown) { if (!_lWinDown) { _lWinDown = true; _winDownTick = Environment.TickCount; _maskSentThisChord = false; } }
                    else if (isUp) { _lWinDown = false; if (!_rWinDown && !_lAltDown && !_rAltDown) _maskSentThisChord = false; }
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }
                if (vk == Native.VK_RWIN)
                {
                    if (isDown) { if (!_rWinDown) { _rWinDown = true; _winDownTick = Environment.TickCount; _maskSentThisChord = false; } }
                    else if (isUp) { _rWinDown = false; if (!_lWinDown && !_lAltDown && !_rAltDown) _maskSentThisChord = false; }
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }
                if (vk == Native.VK_LSHIFT) { _lShiftDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_RSHIFT) { _rShiftDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_LCONTROL) { _lCtrlDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_RCONTROL) { _rCtrlDown = isDown; return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam); }
                if (vk == Native.VK_LMENU)
                {
                    _lAltDown = isDown;
                    if (isUp && !_lWinDown && !_rWinDown && !_rAltDown) _maskSentThisChord = false;
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }
                if (vk == Native.VK_RMENU)
                {
                    _rAltDown = isDown;
                    if (isUp && !_lWinDown && !_rWinDown && !_lAltDown) _maskSentThisChord = false;
                    return Native.CallNextHookEx(_kbdHook, nCode, wParam, lParam);
                }

                if (isUp && vk < 256)
                {
                    if (_activeOneToOneUp[vk] != null)
                    {
                        CompiledRule remap = _activeOneToOneUp[vk];
                        _activeOneToOneUp[vk] = null;
                        _suppressedKeys[vk] = false;
                        Native.PostThreadMessage(_workerThreadId, Native.WM_APP_KEYUP_REMAP, new IntPtr((int)remap.TargetCombo.VkCode), IntPtr.Zero);
                        return new IntPtr(1);
                    }
                    if (_suppressedKeys[vk])
                    {
                        _suppressedKeys[vk] = false;
                        return new IntPtr(1);
                    }
                }

                if (isDown)
                {
                    ReconcileModifiers();
                    bool win = _lWinDown || _rWinDown;
                    bool ctrl = _lCtrlDown || _rCtrlDown || ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0);
                    bool alt = _lAltDown || _rAltDown || ((kb.flags & Native.LLKHF_ALTDOWN) != 0);
                    bool shift = _lShiftDown || _rShiftDown || ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0);

                    if (vk == Native.VK_BACK && !win && ctrl && alt && shift)
                    {
                        TriggerPanicMode();
                        return new IntPtr(1);
                    }

                    int modMask = (win ? 1 : 0) | (ctrl ? 2 : 0) | (alt ? 4 : 0) | (shift ? 8 : 0);
                    int keyMask = (modMask << 16) | (int)(vk & 0xFFFF);

                    RuleTable tbl = _rules;
                    CompiledRule rule;
                    if (tbl.Map.TryGetValue(keyMask, out rule))
                    {
                        if ((win || alt) && !_maskSentThisChord)
                        {
                            _maskSentThisChord = true;
                            SendMaskKey();
                        }

                        bool isRepeat = vk < 256 && _suppressedKeys[vk];
                        if (vk < 256)
                        {
                            _suppressedKeys[vk] = true;
                            if (rule.IsOneToOneRemap && rule.TargetCombo != null)
                            {
                                _activeOneToOneUp[vk] = rule;
                            }
                        }

                        if (!rule.SuppressOnly && (!isRepeat || rule.AllowRepeat))
                        {
                            Native.PostThreadMessage(_workerThreadId, Native.WM_APP_TRIGGER, new IntPtr(rule.Index), IntPtr.Zero);
                        }
                        return new IntPtr(1);
                    }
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

        public static bool SignalStop()
        {
            try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting(StopEventName)) { ev.Set(); return true; } }
            catch { return false; }
        }

        public static bool SignalReload()
        {
            try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ReloadEventName)) { ev.Set(); return true; } }
            catch { return false; }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 0) return DaemonApp.RunDaemon(null);

            string cmd = args[0].ToLowerInvariant();
            if (cmd == "--daemon")
            {
                return DaemonApp.RunDaemon(args.Length > 1 ? args[1] : null);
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
                string cfgPath = args.Length > 1 ? args[1] : ShortcutStore.DefaultConfigPath();
                List<ShortcutEntry> list = ShortcutStore.LoadOrSeed(cfgPath);
                RuleTable tbl = RuleTable.Build(list);
                Console.WriteLine(string.Format("running={0};total={1};activeHooks={2};config={3}",
                    running, list.Count, tbl.List.Count, cfgPath));
                return running ? 0 : 1;
            }
            return 2;
        }
    }
}
