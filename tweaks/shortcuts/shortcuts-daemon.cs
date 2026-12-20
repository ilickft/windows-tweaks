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

                    if (vk == Native.VK_BACK && ctrl && alt && shift)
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
