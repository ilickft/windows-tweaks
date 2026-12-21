using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using Microsoft.Win32;

namespace WindowsTweaks.Animeta
{
    internal sealed class WindowMeta
    {
        public IntPtr Hwnd;
        public uint Pid;
        public string ExePath = "";
        public string ExeName = "";
        public string Title = "";
        public string ClassName = "";
        public string Aumid = "";
        public Native.RECT FrameRect;
        public Native.RECT MonitorRect;
        public Native.RECT WorkRect;
        public IntPtr MonitorHandle;
    }

    internal sealed class WindowSnapshot
    {
        public IntPtr Hwnd;
        public WindowMeta Meta;
        public int Width;
        public int Height;
        public int[] PremulBgra;
        public Native.RECT LastTaskbarButtonRect;
        public Native.RECT LastTrayRect;
        public int CapturedTick;
    }

    internal sealed class TaskbarButtonInfo
    {
        public string AutomationId = "";
        public string AppId = "";
        public string Name = "";
        public Native.RECT Rect;
        public Native.RECT TrayRect;
        public IntPtr MonitorHandle;
    }

    internal static class TaskbarTracker
    {
        private static readonly object SyncLock = new object();
        private static List<TaskbarButtonInfo> _buttons = new List<TaskbarButtonInfo>();
        private static List<Native.RECT> _trayRects = new List<Native.RECT>();
        private static HashSet<string> _pinnedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static HashSet<string> _pinnedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static HashSet<string> _pinnedAumids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static int _lastFavoritesChanges = int.MinValue;
        private static bool _pinnedCacheValid;
        private static int _lastUiaRefreshTick;
        private static int _lastUiaRequestTick;

        private static readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private static volatile bool _stopping;
        private static int _started;

        private static readonly string[] IgnoredAutoIds = new string[]
        {
            "StartButton", "SearchButton", "TaskViewButton", "WidgetsButton",
            "SystemTrayIcon", "OverflowButton", "ShowDesktopButton", "ClockButton"
        };

        public static void EnsureStarted()
        {
            if (Interlocked.CompareExchange(ref _started, 1, 0) != 0) return;
            Thread t = new Thread(delegate()
            {
                while (!_stopping)
                {
                    try
                    {
                        RefreshPinnedApps();
                        RefreshTaskbarButtons();
                    }
                    catch { }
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
            int now = Environment.TickCount;
            if (unchecked(now - _lastUiaRequestTick) < 450) return;
            _lastUiaRequestTick = now;
            try { _wake.Set(); } catch { }
        }

        public static void Shutdown()
        {
            _stopping = true;
            try { _wake.Set(); } catch { }
        }

        public static void RefreshNowSyncIfStale(int maxAgeMs)
        {
            int now = Environment.TickCount;
            if (unchecked(now - _lastUiaRefreshTick) < maxAgeMs) return;
            try
            {
                RefreshPinnedApps();
                RefreshTaskbarButtons();
            }
            catch { }
        }

        public static bool FindTaskbarButtonForWindow(WindowMeta meta, out Native.RECT buttonRect, out Native.RECT trayRect)
        {
            buttonRect = new Native.RECT();
            trayRect = new Native.RECT();
            if (meta == null) return false;

            List<TaskbarButtonInfo> btns;
            List<Native.RECT> trays;
            lock (SyncLock)
            {
                btns = new List<TaskbarButtonInfo>(_buttons);
                trays = new List<Native.RECT>(_trayRects);
            }

            string exeNoExt = string.IsNullOrEmpty(meta.ExeName) ? "" : Path.GetFileNameWithoutExtension(meta.ExeName);
            TaskbarButtonInfo best = null;
            int bestScore = 0;

            for (int i = 0; i < btns.Count; i++)
            {
                TaskbarButtonInfo b = btns[i];
                if (b.Rect.Width <= 0 || b.Rect.Height <= 0) continue;

                int score = 0;
                if (!string.IsNullOrEmpty(meta.Aumid) && !string.IsNullOrEmpty(b.AppId))
                {
                    if (string.Equals(meta.Aumid, b.AppId, StringComparison.OrdinalIgnoreCase))
                        score = 120;
                    else if (b.AppId.IndexOf(meta.Aumid, StringComparison.OrdinalIgnoreCase) >= 0 ||
                             meta.Aumid.IndexOf(b.AppId, StringComparison.OrdinalIgnoreCase) >= 0)
                        score = 100;
                }

                if (score == 0 && !string.IsNullOrEmpty(meta.ExePath) && !string.IsNullOrEmpty(b.AppId))
                {
                    if (string.Equals(meta.ExePath, b.AppId, StringComparison.OrdinalIgnoreCase) ||
                        b.AppId.EndsWith("\\" + meta.ExeName, StringComparison.OrdinalIgnoreCase))
                        score = 95;
                }

                if (score < 90 && !string.IsNullOrEmpty(meta.Title) && !string.IsNullOrEmpty(b.Name))
                {
                    if (string.Equals(b.Name, meta.Title, StringComparison.OrdinalIgnoreCase))
                        score = Math.Max(score, 92);
                    else if (b.Name.IndexOf(meta.Title, StringComparison.OrdinalIgnoreCase) >= 0 ||
                             meta.Title.IndexOf(b.Name, StringComparison.OrdinalIgnoreCase) >= 0)
                        score = Math.Max(score, 82);
                }

                if (score < 70 && !string.IsNullOrEmpty(exeNoExt))
                {
                    if ((!string.IsNullOrEmpty(b.Name) && b.Name.IndexOf(exeNoExt, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(b.AppId) && b.AppId.IndexOf(exeNoExt, StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        score = Math.Max(score, 72);
                    }
                }

                if (score > 0)
                {
                    if (meta.MonitorHandle != IntPtr.Zero && b.MonitorHandle == meta.MonitorHandle)
                        score += 15;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = b;
                    }
                }
            }

            if (best != null)
            {
                buttonRect = best.Rect;
                trayRect = best.TrayRect;
                return true;
            }

            // Fallback to the monitor's taskbar center strip so animation always aims cleanly at the taskbar
            Native.RECT chosenTray = new Native.RECT();
            for (int i = 0; i < trays.Count; i++)
            {
                Native.RECT tr = trays[i];
                IntPtr hMon = Native.MonitorFromRect(ref tr, Native.MONITOR_DEFAULTTONEAREST);
                if (meta.MonitorHandle != IntPtr.Zero && hMon == meta.MonitorHandle)
                {
                    chosenTray = tr;
                    break;
                }
                if (chosenTray.Width == 0) chosenTray = tr;
            }

            if (chosenTray.Width > 0 && chosenTray.Height > 0)
            {
                trayRect = chosenTray;
                if (chosenTray.Width >= chosenTray.Height)
                {
                    int cx = (chosenTray.Left + chosenTray.Right) / 2;
                    buttonRect = new Native.RECT
                    {
                        Left = cx - 22,
                        Top = chosenTray.Top + 4,
                        Right = cx + 22,
                        Bottom = chosenTray.Bottom - 4
                    };
                }
                else
                {
                    int cy = (chosenTray.Top + chosenTray.Bottom) / 2;
                    buttonRect = new Native.RECT
                    {
                        Left = chosenTray.Left + 4,
                        Top = cy - 22,
                        Right = chosenTray.Right - 4,
                        Bottom = cy + 22
                    };
                }
                return false;
            }

            // Absolute fallback to bottom center of window's monitor
            Native.RECT mon = meta.MonitorRect;
            int mcx = (mon.Left + mon.Right) / 2;
            buttonRect = new Native.RECT { Left = mcx - 22, Top = mon.Bottom - 48, Right = mcx + 22, Bottom = mon.Bottom };
            trayRect = new Native.RECT { Left = mon.Left, Top = mon.Bottom - 48, Right = mon.Right, Bottom = mon.Bottom };
            return false;
        }

        public static bool WillAppStayOnTaskbarAfterClose(IntPtr closedHwnd, WindowMeta meta)
        {
            if (meta == null) return false;

            // 1. Check if any OTHER visible trackable window of the same app remains open
            bool foundSiblingWindow = false;
            Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
            {
                if (hwnd == closedHwnd || !WindowFilter.IsTrackableWindow(hwnd, IntPtr.Zero, 0)) return true;

                if (!string.IsNullOrEmpty(meta.Aumid))
                {
                    string otherAumid = Native.GetWindowAumid(hwnd);
                    if (!string.IsNullOrEmpty(otherAumid) &&
                        string.Equals(otherAumid, meta.Aumid, StringComparison.OrdinalIgnoreCase))
                    {
                        foundSiblingWindow = true;
                        return false;
                    }
                }

                uint pid;
                Native.GetWindowThreadProcessId(hwnd, out pid);
                string otherExe = Native.GetProcessExePath(pid);
                if (!string.IsNullOrEmpty(meta.ExePath) && !string.IsNullOrEmpty(otherExe) &&
                    string.Equals(otherExe, meta.ExePath, StringComparison.OrdinalIgnoreCase))
                {
                    foundSiblingWindow = true;
                    return false;
                }
                return true;
            }, IntPtr.Zero);

            if (foundSiblingWindow) return true;

            // 2. Check if the app is pinned to the taskbar (via Taskband Favorites + User Pinned shortcuts)
            RefreshPinnedApps();
            return IsAppPinned(meta);
        }

        private static bool IsAppPinned(WindowMeta meta)
        {
            lock (SyncLock)
            {
                if (!string.IsNullOrEmpty(meta.Aumid) && _pinnedAumids.Contains(meta.Aumid))
                    return true;
                if (!string.IsNullOrEmpty(meta.ExePath) && _pinnedPaths.Contains(meta.ExePath))
                    return true;
                if (!string.IsNullOrEmpty(meta.ExeName) && _pinnedNames.Contains(meta.ExeName))
                    return true;
                string noExt = string.IsNullOrEmpty(meta.ExeName) ? "" : Path.GetFileNameWithoutExtension(meta.ExeName);
                if (!string.IsNullOrEmpty(noExt) && _pinnedNames.Contains(noExt))
                    return true;
                if (!string.IsNullOrEmpty(meta.ExePath) && File.Exists(meta.ExePath))
                {
                    try
                    {
                        FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(meta.ExePath);
                        if (!string.IsNullOrWhiteSpace(fvi.FileDescription) && _pinnedNames.Contains(fvi.FileDescription.Trim()))
                            return true;
                        if (!string.IsNullOrWhiteSpace(fvi.ProductName) && _pinnedNames.Contains(fvi.ProductName.Trim()))
                            return true;
                    }
                    catch { }
                }
                if (string.Equals(meta.ExeName, "explorer.exe", StringComparison.OrdinalIgnoreCase) &&
                    (_pinnedAumids.Contains("Microsoft.Windows.Explorer") || _pinnedNames.Contains("File Explorer")))
                    return true;
            }
            return false;
        }

        private static void RefreshPinnedApps()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Taskband"))
                {
                    int changes = 0;
                    if (k != null)
                    {
                        object chObj = k.GetValue("FavoritesChanges");
                        if (chObj is int) changes = (int)chObj;
                        lock (SyncLock)
                        {
                            if (_pinnedCacheValid && changes == _lastFavoritesChanges)
                                return;
                        }
                    }

                    HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    HashSet<string> aumids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    if (k != null)
                    {
                        byte[] data = k.GetValue("Favorites") as byte[];
                        if (data != null && data.Length > 5)
                        {
                            int p = 0;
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
                                    Native.SHGetFileInfo(pidl, 0, ref shfi, (uint)Marshal.SizeOf(typeof(Native.SHFILEINFOW)), 0x8 | 0x200);
                                    if (!string.IsNullOrWhiteSpace(shfi.szDisplayName))
                                        names.Add(shfi.szDisplayName.Trim());

                                    string parseName = "";
                                    try { Native.SHGetNameFromIDList(pidl, unchecked((int)0x80028000), out parseName); }
                                    catch { }

                                    if (!string.IsNullOrWhiteSpace(parseName))
                                    {
                                        string t = parseName.Trim();
                                        if (t.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) && File.Exists(t))
                                        {
                                            string resolved = ResolveShortcutTarget(t);
                                            if (!string.IsNullOrEmpty(resolved))
                                            {
                                                paths.Add(resolved);
                                                names.Add(Path.GetFileName(resolved));
                                                names.Add(Path.GetFileNameWithoutExtension(resolved));
                                            }
                                            names.Add(Path.GetFileNameWithoutExtension(t));
                                        }
                                        else if (t.IndexOf('!') >= 0 || t.IndexOf('.') >= 0)
                                        {
                                            aumids.Add(t);
                                            if (File.Exists(t))
                                            {
                                                paths.Add(t);
                                                names.Add(Path.GetFileName(t));
                                                names.Add(Path.GetFileNameWithoutExtension(t));
                                            }
                                        }
                                    }
                                }
                                finally
                                {
                                    Marshal.FreeHGlobal(pidl);
                                }
                                p += 5 + len;
                            }
                        }
                    }

                    string tbDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
                    if (Directory.Exists(tbDir))
                    {
                        string[] lnks = Directory.GetFiles(tbDir, "*.lnk");
                        for (int i = 0; i < lnks.Length; i++)
                        {
                            names.Add(Path.GetFileNameWithoutExtension(lnks[i]));
                            string target = ResolveShortcutTarget(lnks[i]);
                            if (!string.IsNullOrEmpty(target))
                            {
                                paths.Add(target);
                                names.Add(Path.GetFileName(target));
                                names.Add(Path.GetFileNameWithoutExtension(target));
                            }
                        }
                    }

                    lock (SyncLock)
                    {
                        _pinnedNames = names;
                        _pinnedPaths = paths;
                        _pinnedAumids = aumids;
                        _lastFavoritesChanges = changes;
                        _pinnedCacheValid = true;
                    }
                }
            }
            catch { }
        }

        private static string ResolveShortcutTarget(string lnkPath)
        {
            object sh = null;
            object sc = null;
            try
            {
                Type shType = Type.GetTypeFromProgID("WScript.Shell");
                if (shType == null) return "";
                sh = Activator.CreateInstance(shType);
                sc = shType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, sh, new object[] { lnkPath });
                string tp = (string)sc.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.GetProperty, null, sc, null);
                return tp ?? "";
            }
            catch { return ""; }
            finally
            {
                if (sc != null && Marshal.IsComObject(sc)) { try { Marshal.ReleaseComObject(sc); } catch { } }
                if (sh != null && Marshal.IsComObject(sh)) { try { Marshal.ReleaseComObject(sh); } catch { } }
            }
        }

        private static void RefreshTaskbarButtons()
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

            List<TaskbarButtonInfo> foundBtns = new List<TaskbarButtonInfo>();
            List<Native.RECT> foundTrays = new List<Native.RECT>();

            for (int i = 0; i < trays.Count; i++)
            {
                IntPtr tray = trays[i];
                Native.RECT tr;
                if (!Native.GetWindowRect(tray, out tr) || tr.Width <= 0 || tr.Height <= 0) continue;
                foundTrays.Add(tr);
                IntPtr mon = Native.MonitorFromRect(ref tr, Native.MONITOR_DEFAULTTONEAREST);

                try
                {
                    AutomationElement root = AutomationElement.FromHandle(tray);
                    if (root == null) continue;
                    AutomationElementCollection buttons = root.FindAll(
                        TreeScope.Descendants,
                        new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
                    if (buttons == null) continue;

                    for (int j = 0; j < buttons.Count; j++)
                    {
                        try
                        {
                            AutomationElement el = buttons[j];
                            AutomationElement.AutomationElementInformation info = el.Current;
                            string autoId = info.AutomationId ?? "";
                            string cls = info.ClassName ?? "";
                            string name = info.Name ?? "";

                            bool skip = false;
                            for (int k = 0; k < IgnoredAutoIds.Length; k++)
                            {
                                if (string.Equals(autoId, IgnoredAutoIds[k], StringComparison.OrdinalIgnoreCase))
                                {
                                    skip = true;
                                    break;
                                }
                            }
                            if (skip) continue;

                            bool isAppBtn = autoId.StartsWith("Appid:", StringComparison.OrdinalIgnoreCase) ||
                                            cls.IndexOf("TaskListButton", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                            cls.IndexOf("Taskbar", StringComparison.OrdinalIgnoreCase) >= 0;
                            if (!isAppBtn) continue;

                            Rect r = info.BoundingRectangle;
                            if (r.IsEmpty || r.Width <= 2 || r.Height <= 2 || r.Width > 400 || r.Height > 200 || double.IsNaN(r.Left) || double.IsInfinity(r.Left))
                                continue;

                            string appId = autoId.StartsWith("Appid:", StringComparison.OrdinalIgnoreCase)
                                ? autoId.Substring(6).Trim()
                                : autoId;

                            foundBtns.Add(new TaskbarButtonInfo
                            {
                                AutomationId = autoId,
                                AppId = appId,
                                Name = name,
                                Rect = new Native.RECT
                                {
                                    Left = (int)Math.Floor(r.Left),
                                    Top = (int)Math.Floor(r.Top),
                                    Right = (int)Math.Ceiling(r.Right),
                                    Bottom = (int)Math.Ceiling(r.Bottom)
                                },
                                TrayRect = tr,
                                MonitorHandle = mon
                            });
                        }
                        catch { }
                    }
                }
                catch { }
            }

            lock (SyncLock)
            {
                _buttons = foundBtns;
                _trayRects = foundTrays;
                _lastUiaRefreshTick = Environment.TickCount;
            }
        }
    }

    internal static class WindowFilter
    {
        private static readonly HashSet<string> IgnoredClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            "Progman",
            "WorkerW",
            "ForegroundStaging",
            "TaskListThumbnailWnd",
            "XamlExplorerHostIslandWindow",
            "Windows.UI.Core.CoreWindow",
            "ApplicationManager_DesktopShellWindow",
            "NotifyIconOverflowWindow",
            "MultitaskingViewFrame",
            "EdgeUiInputTopWndClass",
            "EdgeUiInputWndClass",
            "ImmersiveLauncher",
            "ImmersiveSwitchList",
            "Windows.UI.Composition.DesktopWindowContentBridge",
            "Windows.UI.Input.InputSite.WindowClass",
            "DesktopWindowXamlSource",
            "Xaml_WindowedPopupClass",
            "TopLevelWindowForOverflowXamlIsland",
            "Shell_InputSwitchTopLevelWindow",
            "MSTaskListWClass",
            "MSTaskSwWClass",
            "ReBarWindow32",
            "TrayNotifyWnd",
            "LivePreview",
            "TaskSwitcherWnd",
            "ThumbnailDeviceHelperWnd",
            "ControlCenterWindow",
            "SysShadow",
            "#32768",
            "tooltips_class32",
            "AnimetaOverlayWnd",
            "AnimetaPreviewOverlay",
            "WINDOWSCLIENT",
            "UnityWndClass",
            "UnrealWindow",
            "SDL_app",
            "GLFW30",
            "LWJGL",
            "Valve001",
            "CryENGINE",
            "RiotWindowClass"
        };

        private static bool IsExplorerNonFolderWindow(uint pid, string cls)
        {
            if (pid == 0) return false;
            string exePath = Native.GetProcessExePath(pid);
            if (string.IsNullOrEmpty(exePath)) return false;
            if (!string.Equals(Path.GetFileName(exePath), "explorer.exe", StringComparison.OrdinalIgnoreCase))
                return false;
            return !string.Equals(cls, "CabinetWClass", StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(cls, "ExploreWClass", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsIgnoredClass(string cls)
        {
            if (string.IsNullOrEmpty(cls)) return false;
            if (IgnoredClasses.Contains(cls)) return true;
            return cls.StartsWith("Roblox", StringComparison.OrdinalIgnoreCase) ||
                   cls.StartsWith("Unity", StringComparison.OrdinalIgnoreCase) ||
                   cls.StartsWith("Unreal", StringComparison.OrdinalIgnoreCase) ||
                   cls.StartsWith("GLFW", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsExcludedPid(uint pid, AnimetaConfig cfg)
        {
            if (pid == 0 || cfg == null || cfg.ExcludedApps == null || cfg.ExcludedApps.Count == 0)
                return false;
            string exePath = Native.GetProcessExePath(pid);
            if (string.IsNullOrEmpty(exePath)) return false;
            string exeName = Path.GetFileName(exePath);
            for (int i = 0; i < cfg.ExcludedApps.Count; i++)
            {
                string ex = cfg.ExcludedApps[i];
                if (string.IsNullOrWhiteSpace(ex)) continue;
                if (string.Equals(ex, exeName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ex + ".exe", exeName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ex, exePath, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsCandidateForPreHide(IntPtr hwnd, uint selfPid, AnimetaConfig cfg)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return false;
            long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
            if ((style & Native.WS_CHILD) != 0) return false;
            IntPtr root = Native.GetAncestor(hwnd, Native.GA_ROOT);
            if (root != IntPtr.Zero && root != hwnd) return false;

            long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
            if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return false;
            if ((ex & Native.WS_EX_NOACTIVATE) != 0) return false;

            uint pid = 0;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            if (selfPid != 0 && pid == selfPid) return false;
            if (IsExcludedPid(pid, cfg)) return false;

            StringBuilder clsSb = new StringBuilder(96);
            Native.GetClassName(hwnd, clsSb, clsSb.Capacity);
            string cls = clsSb.ToString();
            if (IsIgnoredClass(cls) || IsExplorerNonFolderWindow(pid, cls)) return false;

            if (IsFullscreenContext(hwnd, cfg)) return false;

            return ((style & Native.WS_CAPTION) == Native.WS_CAPTION) || cls == "ApplicationFrameWindow";
        }

        public static bool IsFastOpenCandidate(IntPtr hwnd, IntPtr selfGuiHwnd, uint selfPid, AnimetaConfig cfg)
        {
            if (hwnd == IntPtr.Zero || hwnd == selfGuiHwnd || !Native.IsWindow(hwnd)) return false;
            if (!Native.IsWindowVisible(hwnd) || Native.IsIconic(hwnd)) return false;
            if (hwnd == Native.GetShellWindow()) return false;

            long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
            if ((style & Native.WS_CHILD) != 0) return false;
            IntPtr root = Native.GetAncestor(hwnd, Native.GA_ROOT);
            if (root != IntPtr.Zero && root != hwnd) return false;

            uint pid = 0;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            if (selfPid != 0 && pid == selfPid) return false;
            if (IsExcludedPid(pid, cfg)) return false;

            StringBuilder clsSb = new StringBuilder(96);
            Native.GetClassName(hwnd, clsSb, clsSb.Capacity);
            string cls = clsSb.ToString();
            if (IsIgnoredClass(cls) || IsExplorerNonFolderWindow(pid, cls)) return false;

            if (((style & Native.WS_CAPTION) != Native.WS_CAPTION) &&
                ((style & Native.WS_THICKFRAME) == 0) &&
                cls != "ApplicationFrameWindow")
                return false;

            long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
            if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return false;
            if ((ex & Native.WS_EX_NOACTIVATE) != 0) return false;

            IntPtr owner = Native.GetWindow(hwnd, Native.GW_OWNER);
            if (owner != IntPtr.Zero && (ex & Native.WS_EX_APPWINDOW) == 0) return false;

            int cloaked = 0;
            Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, 4);
            if (cloaked != 0 && !TempWindowHideGuard.IsHiddenByUs(hwnd)) return false;

            Native.RECT r;
            if (!Native.GetWindowRect(hwnd, out r) || r.Width < 100 || r.Height < 60) return false;

            if (IsFullscreenContext(hwnd, cfg)) return false;

            return true;
        }

        public static bool IsTrackableWindow(IntPtr hwnd, IntPtr selfGuiHwnd, uint selfPid)
        {
            if (hwnd == IntPtr.Zero || hwnd == selfGuiHwnd || !Native.IsWindow(hwnd)) return false;
            if (!Native.IsWindowVisible(hwnd) || Native.IsIconic(hwnd)) return false;
            if (hwnd == Native.GetShellWindow()) return false;

            long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
            if ((style & Native.WS_CHILD) != 0) return false;
            IntPtr root = Native.GetAncestor(hwnd, Native.GA_ROOT);
            if (root != IntPtr.Zero && root != hwnd) return false;

            uint pid = 0;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            if (selfPid != 0 && pid == selfPid) return false;

            StringBuilder clsSb = new StringBuilder(96);
            Native.GetClassName(hwnd, clsSb, clsSb.Capacity);
            string cls = clsSb.ToString();
            if (IsIgnoredClass(cls) || IsExplorerNonFolderWindow(pid, cls)) return false;

            long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
            if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return false;
            if ((ex & Native.WS_EX_NOACTIVATE) != 0) return false;

            IntPtr owner = Native.GetWindow(hwnd, Native.GW_OWNER);
            if (owner != IntPtr.Zero && (ex & Native.WS_EX_APPWINDOW) == 0) return false;

            int cloaked = 0;
            Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, 4);
            if (cloaked != 0 && !TempWindowHideGuard.IsHiddenByUs(hwnd)) return false;

            Native.RECT r;
            if (!Native.GetExtendedFrameBounds(hwnd, out r)) return false;
            if (r.Width < 120 || r.Height < 80) return false;

            if (Native.GetWindowTextLength(hwnd) == 0 && cls != "ApplicationFrameWindow")
                return false;

            return true;
        }

        public static bool IsFullscreenWindow(IntPtr hwnd, Native.RECT frameRect, Native.RECT monitorRect)
        {
            return IsFullscreenWindow(hwnd, frameRect, monitorRect, default(Native.RECT));
        }

        public static bool IsFullscreenWindow(IntPtr hwnd, Native.RECT frameRect, Native.RECT monitorRect, Native.RECT workRect)
        {
            if (monitorRect.Width <= 0 || monitorRect.Height <= 0) return false;
            long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
            bool hasCaption = (style & Native.WS_CAPTION) == Native.WS_CAPTION;
            bool coversMonitor = frameRect.Left <= monitorRect.Left + 2 &&
                                 frameRect.Top <= monitorRect.Top + 2 &&
                                 frameRect.Right >= monitorRect.Right - 2 &&
                                 frameRect.Bottom >= monitorRect.Bottom - 2;
            if (!coversMonitor) return false;
            if (!hasCaption || !Native.IsZoomed(hwnd)) return true;

            bool hasTaskbarInset = workRect.Width > 0 && workRect.Height > 0 &&
                                   (workRect.Width < monitorRect.Width - 16 || workRect.Height < monitorRect.Height - 16);
            return hasTaskbarInset;
        }

        private static bool IsShellDesktopClass(string cls)
        {
            return string.Equals(cls, "Progman", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(cls, "WorkerW", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(cls, "Shell_TrayWnd", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(cls, "Shell_SecondaryTrayWnd", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsActiveD3DFullscreenForMonitor(IntPtr hwnd, IntPtr targetMonitor, AnimetaConfig cfg)
        {
            if (cfg != null && !cfg.SkipFullscreen) return false;
            try
            {
                int state;
                if (Native.SHQueryUserNotificationState(out state) == 0)
                {
                    if (state == Native.QUNS_RUNNING_D3D_FULL_SCREEN || state == Native.QUNS_PRESENTATION_MODE)
                        return true;
                    if (state == Native.QUNS_BUSY)
                    {
                        IntPtr fg = Native.GetForegroundWindow();
                        if (fg != IntPtr.Zero && fg != Native.GetShellWindow() && Native.IsWindow(fg) && !Native.IsIconic(fg))
                        {
                            StringBuilder sb = new StringBuilder(64);
                            Native.GetClassName(fg, sb, sb.Capacity);
                            if (!IsShellDesktopClass(sb.ToString()))
                            {
                                IntPtr mon = targetMonitor != IntPtr.Zero
                                    ? targetMonitor
                                    : (hwnd != IntPtr.Zero ? Native.MonitorFromWindow(hwnd, Native.MONITOR_DEFAULTTONEAREST) : IntPtr.Zero);
                                IntPtr fgMon = Native.MonitorFromWindow(fg, Native.MONITOR_DEFAULTTONEAREST);
                                if (fg == hwnd || (mon != IntPtr.Zero && fgMon == mon))
                                    return true;
                            }
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool IsFullscreenContext(IntPtr hwnd, AnimetaConfig cfg)
        {
            if (cfg != null && !cfg.SkipFullscreen) return false;
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return false;

            Native.RECT r;
            bool gotRect = Native.GetExtendedFrameBounds(hwnd, out r);
            if (!gotRect) gotRect = Native.GetWindowRect(hwnd, out r);

            Native.RECT rawRect;
            bool gotRaw = Native.GetWindowRect(hwnd, out rawRect);

            IntPtr hMon = gotRect && r.Width > 0 && r.Height > 0
                ? Native.MonitorFromRect(ref r, Native.MONITOR_DEFAULTTONEAREST)
                : Native.MonitorFromWindow(hwnd, Native.MONITOR_DEFAULTTONEAREST);

            if (hMon != IntPtr.Zero)
            {
                Native.MONITORINFO mi = new Native.MONITORINFO();
                mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
                if (Native.GetMonitorInfo(hMon, ref mi))
                {
                    if ((gotRect && r.Width >= 200 && r.Height >= 150 && IsFullscreenWindow(hwnd, r, mi.rcMonitor, mi.rcWork)) ||
                        (gotRaw && rawRect.Width >= 200 && rawRect.Height >= 150 && IsFullscreenWindow(hwnd, rawRect, mi.rcMonitor, mi.rcWork)))
                    {
                        return true;
                    }
                }
            }

            return IsActiveD3DFullscreenForMonitor(hwnd, hMon, cfg);
        }

        public static WindowMeta CollectMeta(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd)) return null;
            Native.RECT frame;
            if (!Native.GetExtendedFrameBounds(hwnd, out frame)) return null;

            uint pid;
            Native.GetWindowThreadProcessId(hwnd, out pid);
            string exePath = Native.GetProcessExePath(pid);
            string exeName = string.IsNullOrEmpty(exePath) ? "" : Path.GetFileName(exePath);

            StringBuilder clsSb = new StringBuilder(64);
            Native.GetClassName(hwnd, clsSb, clsSb.Capacity);

            int tLen = Native.GetWindowTextLength(hwnd);
            string title = "";
            if (tLen > 0)
            {
                StringBuilder tSb = new StringBuilder(Math.Min(tLen + 2, 260));
                Native.GetWindowText(hwnd, tSb, tSb.Capacity);
                title = tSb.ToString().Trim();
            }

            IntPtr hMon = Native.MonitorFromWindow(hwnd, Native.MONITOR_DEFAULTTONEAREST);
            Native.MONITORINFO mi = new Native.MONITORINFO();
            mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
            Native.RECT monRect = frame;
            Native.RECT workRect = frame;
            if (hMon != IntPtr.Zero && Native.GetMonitorInfo(hMon, ref mi))
            {
                monRect = mi.rcMonitor;
                workRect = mi.rcWork;
            }

            return new WindowMeta
            {
                Hwnd = hwnd,
                Pid = pid,
                ExePath = exePath,
                ExeName = exeName,
                Title = title,
                ClassName = clsSb.ToString(),
                Aumid = Native.GetWindowAumid(hwnd),
                FrameRect = frame,
                MonitorRect = monRect,
                WorkRect = workRect,
                MonitorHandle = hMon
            };
        }

        public static bool IsExcluded(WindowMeta meta, AnimetaConfig cfg)
        {
            if (meta == null || cfg == null) return true;
            if (cfg.SkipFullscreen)
            {
                Native.RECT workRect = default(Native.RECT);
                if (meta.MonitorHandle != IntPtr.Zero)
                {
                    Native.MONITORINFO mi = new Native.MONITORINFO();
                    mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
                    if (Native.GetMonitorInfo(meta.MonitorHandle, ref mi))
                        workRect = mi.rcWork;
                }
                Native.RECT rawRect;
                bool rawFs = meta.Hwnd != IntPtr.Zero && Native.IsWindow(meta.Hwnd) &&
                             Native.GetWindowRect(meta.Hwnd, out rawRect) &&
                             IsFullscreenWindow(meta.Hwnd, rawRect, meta.MonitorRect, workRect);
                if (rawFs ||
                    IsFullscreenWindow(meta.Hwnd, meta.FrameRect, meta.MonitorRect, workRect) ||
                    IsActiveD3DFullscreenForMonitor(meta.Hwnd, meta.MonitorHandle, cfg))
                {
                    return true;
                }
            }
            if (cfg.ExcludedApps == null || cfg.ExcludedApps.Count == 0) return false;
            for (int i = 0; i < cfg.ExcludedApps.Count; i++)
            {
                string ex = cfg.ExcludedApps[i];
                if (string.IsNullOrWhiteSpace(ex)) continue;
                if (string.Equals(ex, meta.ExeName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ex + ".exe", meta.ExeName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ex, meta.ExePath, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }

    internal static unsafe class SnapshotCapturer
    {
        private const uint SENTINEL = 0x00FE01FD;

        public static WindowSnapshot Capture(IntPtr hwnd, WindowMeta meta)
        {
            return Capture(hwnd, meta, false);
        }

        public static WindowSnapshot Capture(IntPtr hwnd, WindowMeta meta, bool requirePaintedContent)
        {
            if (hwnd == IntPtr.Zero || !Native.IsWindow(hwnd) || Native.IsIconic(hwnd)) return null;

            Native.RECT winRect;
            if (!Native.GetWindowRect(hwnd, out winRect) || winRect.Width <= 0 || winRect.Height <= 0)
                return null;

            Native.RECT frameRect = meta != null && meta.FrameRect.Width > 0 ? meta.FrameRect : winRect;
            if (!Native.GetExtendedFrameBounds(hwnd, out frameRect)) frameRect = winRect;

            int capW = winRect.Width;
            int capH = winRect.Height;
            if (capW <= 0 || capH <= 0 || capW > 8192 || capH > 8192) return null;

            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            if (screenDc == IntPtr.Zero) return null;
            IntPtr memDc = Native.CreateCompatibleDC(screenDc);
            if (memDc == IntPtr.Zero) { Native.ReleaseDC(IntPtr.Zero, screenDc); return null; }

            IntPtr hBmp = IntPtr.Zero;
            IntPtr oldBmp = IntPtr.Zero;
            try
            {
                Native.BITMAPINFO bmi = new Native.BITMAPINFO();
                bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER));
                bmi.bmiHeader.biWidth = capW;
                bmi.bmiHeader.biHeight = -capH; // top-down
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0;

                IntPtr bitsPtr;
                hBmp = Native.CreateDIBSection(screenDc, ref bmi, 0, out bitsPtr, IntPtr.Zero, 0);
                if (hBmp == IntPtr.Zero || bitsPtr == IntPtr.Zero) return null;

                oldBmp = Native.SelectObject(memDc, hBmp);
                uint* pSrc = (uint*)bitsPtr.ToPointer();
                int totalCap = capW * capH;
                for (int i = 0; i < totalCap; i++) pSrc[i] = SENTINEL;

                bool ok = Native.PrintWindow(hwnd, memDc, Native.PW_RENDERFULLCONTENT);
                if (!ok)
                {
                    Native.BitBlt(memDc, 0, 0, capW, capH, screenDc, winRect.Left, winRect.Top, Native.SRCCOPY);
                }
                Native.GdiFlush();

                int offX = Math.Max(0, frameRect.Left - winRect.Left);
                int offY = Math.Max(0, frameRect.Top - winRect.Top);
                int cropW = Math.Min(frameRect.Width, capW - offX);
                int cropH = Math.Min(frameRect.Height, capH - offY);
                if (cropW < 16 || cropH < 16)
                {
                    offX = 0; offY = 0; cropW = capW; cropH = capH;
                    frameRect = winRect;
                }

                // Cap internal texture dimensions for ultra-fast 120 FPS animation even on 4K displays
                int dstW = cropW;
                int dstH = cropH;
                int maxDim = Math.Max(cropW, cropH);
                if (maxDim > 1440)
                {
                    double scale = 1440.0 / maxDim;
                    dstW = Math.Max(32, (int)Math.Round(cropW * scale));
                    dstH = Math.Max(32, (int)Math.Round(cropH * scale));
                }

                int[] outPx = new int[dstW * dstH];
                int nonBlankCount = 0;
                uint firstColor = 0;
                bool hasColorVariance = false;

                fixed (int* pDstBase = outPx)
                {
                    for (int y = 0; y < dstH; y++)
                    {
                        int sy = offY + (y * cropH) / dstH;
                        uint* rowSrc = pSrc + sy * capW;
                        int* rowDst = pDstBase + y * dstW;
                        bool inCornerY = (y < 10 || y >= dstH - 10);

                        for (int x = 0; x < dstW; x++)
                        {
                            int sx = offX + (x * cropW) / dstW;
                            uint raw = rowSrc[sx];
                            if (raw == SENTINEL)
                            {
                                rowDst[x] = 0;
                                continue;
                            }

                            nonBlankCount++;
                            uint a = (raw >> 24) & 0xFF;
                            uint r = (raw >> 16) & 0xFF;
                            uint g = (raw >> 8) & 0xFF;
                            uint b = raw & 0xFF;

                            if (a == 0)
                            {
                                a = 255;
                            }
                            else if (a < 255)
                            {
                                bool inCorner = inCornerY && (x < 10 || x >= dstW - 10);
                                if (!inCorner && a > 220)
                                {
                                    a = 255;
                                }
                                else
                                {
                                    r = (r * a + 127) / 255;
                                    g = (g * a + 127) / 255;
                                    b = (b * a + 127) / 255;
                                }
                            }

                            uint premul = (a << 24) | (r << 16) | (g << 8) | b;
                            rowDst[x] = unchecked((int)premul);

                            if (!hasColorVariance)
                            {
                                if (nonBlankCount == 1) firstColor = premul;
                                else if (premul != firstColor) hasColorVariance = true;
                            }
                        }
                    }
                }

                if (nonBlankCount < (dstW * dstH) / 8)
                    return null;
                if (requirePaintedContent && !hasColorVariance)
                    return null;

                if (meta != null) meta.FrameRect = frameRect;
                return new WindowSnapshot
                {
                    Hwnd = hwnd,
                    Meta = meta,
                    Width = dstW,
                    Height = dstH,
                    PremulBgra = outPx,
                    CapturedTick = Environment.TickCount
                };
            }
            catch
            {
                return null;
            }
            finally
            {
                if (oldBmp != IntPtr.Zero) Native.SelectObject(memDc, oldBmp);
                if (hBmp != IntPtr.Zero) Native.DeleteObject(hBmp);
                Native.DeleteDC(memDc);
                Native.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }
    }

    internal static class AnimMath
    {
        public static double Clamp01(double v) { return v < 0.0 ? 0.0 : (v > 1.0 ? 1.0 : v); }
        public static double Lerp(double a, double b, double t) { return a + (b - a) * t; }
        public static double SmoothStep(double edge0, double edge1, double x)
        {
            double t = Clamp01((x - edge0) / Math.Max(1e-6, edge1 - edge0));
            return t * t * (3.0 - 2.0 * t);
        }
        public static double EaseInQuad(double t) { t = Clamp01(t); return t * t; }
        public static double EaseInCubic(double t) { t = Clamp01(t); return t * t * t; }
        public static double EaseOutCubic(double t) { t = 1.0 - Clamp01(t); return 1.0 - t * t * t; }
        public static double EaseInOutCubic(double t)
        {
            t = Clamp01(t);
            return t < 0.5 ? 4.0 * t * t * t : 1.0 - Math.Pow(-2.0 * t + 2.0, 3.0) / 2.0;
        }
        public static void ClampWorkBounds(WindowSnapshot snap, Native.RECT monitorRect, int left, int top, int right, int bottom, out Native.RECT surfaceRect)
        {
            Native.RECT work = (snap != null && snap.Meta != null && snap.Meta.WorkRect.Width > 0) ? snap.Meta.WorkRect : monitorRect;
            if (work.Width > 0 && work.Height > 0)
            {
                left = Math.Max(work.Left, left);
                top = Math.Max(work.Top + 1, top);
                right = Math.Min(work.Right, right);
                bottom = Math.Min(work.Bottom, bottom);
            }
            surfaceRect = new Native.RECT
            {
                Left = left,
                Top = top,
                Right = Math.Max(left + 32, right),
                Bottom = Math.Max(top + 32, bottom)
            };
        }
    }

    internal unsafe interface IFrameRenderer
    {
        void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect);
        void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH);
    }

    internal unsafe sealed class GenieRenderer : IFrameRenderer
    {
        private readonly bool _isOpening;

        public GenieRenderer(bool isOpening)
        {
            _isOpening = isOpening;
        }

        private enum Edge { Bottom, Top, Left, Right }

        private static Edge GetDockEdge(Native.RECT winRect, Native.RECT iconRect)
        {
            int wCx = (winRect.Left + winRect.Right) / 2;
            int wCy = (winRect.Top + winRect.Bottom) / 2;
            int iCx = (iconRect.Left + iconRect.Right) / 2;
            int iCy = (iconRect.Top + iconRect.Bottom) / 2;

            if (iconRect.Height > iconRect.Width * 1.3)
            {
                return iCx < wCx ? Edge.Left : Edge.Right;
            }
            return iCy < wCy ? Edge.Top : Edge.Bottom;
        }

        public void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect)
        {
            Native.RECT w = snap.Meta.FrameRect;
            Edge edge = GetDockEdge(w, iconRect);

            int left = Math.Min(w.Left, iconRect.Left) - 8;
            int top = Math.Min(w.Top, iconRect.Top) - 8;
            int right = Math.Max(w.Right, iconRect.Right) + 8;
            int bottom = Math.Max(w.Bottom, iconRect.Bottom) + 8;

            // Never span over the taskbar app buttons or cover full rcMonitor (prevents taskbar occlusion / flicker)
            if (monitorRect.Width > 0 && monitorRect.Height > 0)
            {
                if (edge == Edge.Bottom)
                {
                    bottom = Math.Min(monitorRect.Bottom - 2, Math.Max(w.Bottom + 4, iconRect.Top + 8));
                    top = Math.Max(monitorRect.Top + 1, top);
                }
                else if (edge == Edge.Top)
                {
                    top = Math.Max(monitorRect.Top + 2, Math.Min(w.Top - 4, iconRect.Bottom - 8));
                    bottom = Math.Min(monitorRect.Bottom - 1, bottom);
                }
                else if (edge == Edge.Left)
                {
                    left = Math.Max(monitorRect.Left + 2, Math.Min(w.Left - 4, iconRect.Right - 8));
                    right = Math.Min(monitorRect.Right - 1, right);
                }
                else
                {
                    right = Math.Min(monitorRect.Right - 2, Math.Max(w.Right + 4, iconRect.Left + 8));
                    left = Math.Max(monitorRect.Left + 1, left);
                }
                if (right < left + 32) right = left + 32;
                if (bottom < top + 32) bottom = top + 32;
            }
            surfaceRect = new Native.RECT { Left = left, Top = top, Right = right, Bottom = bottom };
        }

        public void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH)
        {
            double u = _isOpening ? (1.0 - AnimMath.EaseOutCubic(t)) : AnimMath.EaseInOutCubic(t);
            double curveWeight = 0.55 + 0.45 * (cfg.GenieCurveStrength / 100.0);

            Native.RECT w = snap.Meta.FrameRect;
            Edge edge = GetDockEdge(w, iconRect);
            double globalAlpha = u > 0.80 ? (1.0 - AnimMath.SmoothStep(0.80, 1.0, u)) : 1.0;

            fixed (int* pSrcBase = snap.PremulBgra)
            {
                uint* src = (uint*)pSrcBase;
                int srcW = snap.Width;
                int srcH = snap.Height;

                if (edge == Edge.Bottom || edge == Edge.Top)
                {
                    bool bottom = (edge == Edge.Bottom);
                    double wy0 = w.Top - surfaceRect.Top;
                    double wy1 = w.Bottom - surfaceRect.Top;
                    double wx0 = w.Left - surfaceRect.Left;
                    double wx1 = w.Right - surfaceRect.Left;

                    double ix0 = iconRect.Left - surfaceRect.Left;
                    double ix1 = iconRect.Right - surfaceRect.Left;
                    double iyAnchor = bottom
                        ? Math.Max(wy1, iconRect.Top - surfaceRect.Top + 4)
                        : Math.Min(wy0, iconRect.Bottom - surfaceRect.Top - 4);

                    double reach = AnimMath.SmoothStep(0.0, 0.44, u);
                    double lead = AnimMath.EaseInCubic(AnimMath.Clamp01((u - 0.10) / 0.90));
                    double funnelMix = AnimMath.SmoothStep(0.02, 0.58, u) * curveWeight;
                    double topPinch = AnimMath.EaseInQuad(AnimMath.Clamp01((u - 0.46) / 0.54));

                    double curTop = bottom ? AnimMath.Lerp(wy0, iyAnchor - 2.0, lead) : AnimMath.Lerp(wy0, iyAnchor, reach);
                    double curBot = bottom ? AnimMath.Lerp(wy1, iyAnchor, reach) : AnimMath.Lerp(wy1, iyAnchor + 2.0, lead);

                    int yStart = Math.Max(0, (int)Math.Floor(curTop));
                    int yEnd = Math.Min(dstH - 1, (int)Math.Ceiling(curBot));
                    double curSpan = Math.Max(1.0, curBot - curTop);
                    double totalSpan = bottom ? Math.Max(1.0, iyAnchor - wy0) : Math.Max(1.0, wy1 - iyAnchor);

                    for (int y = yStart; y <= yEnd; y++)
                    {
                        double v = AnimMath.Clamp01((y - curTop) / curSpan);
                        int sy = Math.Min(srcH - 1, Math.Max(0, (int)(v * (srcH - 1))));
                        uint* srcRow = src + sy * srcW;

                        double s = bottom
                            ? AnimMath.Clamp01((y - wy0) / totalSpan)
                            : AnimMath.Clamp01((wy1 - y) / totalSpan);
                        double sCurve = AnimMath.SmoothStep(0.0, 1.0, Math.Pow(s, 0.90));
                        double blend = AnimMath.Clamp01(AnimMath.Lerp(topPinch, 1.0, sCurve) * funnelMix + topPinch * (1.0 - sCurve));

                        double rowLeft = AnimMath.Lerp(wx0, ix0, blend);
                        double rowRight = AnimMath.Lerp(wx1, ix1, blend);
                        double rowWidth = Math.Max(1.0, rowRight - rowLeft);

                        int xStart = Math.Max(0, (int)Math.Floor(rowLeft));
                        int xEnd = Math.Min(dstW - 1, (int)Math.Ceiling(rowRight));
                        uint* dstRow = dst + y * dstW;

                        for (int x = xStart; x <= xEnd; x++)
                        {
                            double edgeCov = 1.0;
                            if (x < rowLeft) edgeCov = AnimMath.Clamp01(1.0 - (rowLeft - x));
                            else if (x > rowRight) edgeCov = AnimMath.Clamp01(1.0 - (x - rowRight));

                            double nu = AnimMath.Clamp01((x - rowLeft) / rowWidth);
                            int sx = Math.Min(srcW - 1, Math.Max(0, (int)(nu * (srcW - 1))));
                            uint px = srcRow[sx];
                            double aScale = globalAlpha * edgeCov;
                            dstRow[x] = ScalePremul(px, aScale);
                        }
                    }
                }
                else
                {
                    bool rightEdge = (edge == Edge.Right);
                    double wy0 = w.Top - surfaceRect.Top;
                    double wy1 = w.Bottom - surfaceRect.Top;
                    double wx0 = w.Left - surfaceRect.Left;
                    double wx1 = w.Right - surfaceRect.Left;

                    double iy0 = iconRect.Top - surfaceRect.Top;
                    double iy1 = iconRect.Bottom - surfaceRect.Top;
                    double ixAnchor = rightEdge
                        ? Math.Max(wx1, iconRect.Left - surfaceRect.Left + 4)
                        : Math.Min(wx0, iconRect.Right - surfaceRect.Left - 4);

                    double reach = AnimMath.SmoothStep(0.0, 0.44, u);
                    double lead = AnimMath.EaseInCubic(AnimMath.Clamp01((u - 0.10) / 0.90));
                    double funnelMix = AnimMath.SmoothStep(0.02, 0.58, u) * curveWeight;
                    double pinch = AnimMath.EaseInQuad(AnimMath.Clamp01((u - 0.46) / 0.54));

                    double curLeft = rightEdge ? AnimMath.Lerp(wx0, ixAnchor - 2.0, lead) : AnimMath.Lerp(wx0, ixAnchor, reach);
                    double curRight = rightEdge ? AnimMath.Lerp(wx1, ixAnchor, reach) : AnimMath.Lerp(wx1, ixAnchor + 2.0, lead);

                    int xStart = Math.Max(0, (int)Math.Floor(curLeft));
                    int xEnd = Math.Min(dstW - 1, (int)Math.Ceiling(curRight));
                    double curSpan = Math.Max(1.0, curRight - curLeft);
                    double totalSpan = rightEdge ? Math.Max(1.0, ixAnchor - wx0) : Math.Max(1.0, wx1 - ixAnchor);

                    for (int x = xStart; x <= xEnd; x++)
                    {
                        double nu = AnimMath.Clamp01((x - curLeft) / curSpan);
                        int sx = Math.Min(srcW - 1, Math.Max(0, (int)(nu * (srcW - 1))));

                        double s = rightEdge
                            ? AnimMath.Clamp01((x - wx0) / totalSpan)
                            : AnimMath.Clamp01((wx1 - x) / totalSpan);
                        double sCurve = AnimMath.SmoothStep(0.0, 1.0, Math.Pow(s, 0.90));
                        double blend = AnimMath.Clamp01(AnimMath.Lerp(pinch, 1.0, sCurve) * funnelMix + pinch * (1.0 - sCurve));

                        double colTop = AnimMath.Lerp(wy0, iy0, blend);
                        double colBot = AnimMath.Lerp(wy1, iy1, blend);
                        double colHeight = Math.Max(1.0, colBot - colTop);

                        int yStart = Math.Max(0, (int)Math.Floor(colTop));
                        int yEnd = Math.Min(dstH - 1, (int)Math.Ceiling(colBot));

                        for (int y = yStart; y <= yEnd; y++)
                        {
                            double edgeCov = 1.0;
                            if (y < colTop) edgeCov = AnimMath.Clamp01(1.0 - (colTop - y));
                            else if (y > colBot) edgeCov = AnimMath.Clamp01(1.0 - (y - colBot));

                            double v = AnimMath.Clamp01((y - colTop) / colHeight);
                            int sy = Math.Min(srcH - 1, Math.Max(0, (int)(v * (srcH - 1))));
                            uint px = src[sy * srcW + sx];
                            dst[y * dstW + x] = ScalePremul(px, globalAlpha * edgeCov);
                        }
                    }
                }
            }
        }

        internal static uint ScalePremul(uint px, double scale)
        {
            if (scale <= 0.002 || px == 0) return 0;
            if (scale >= 0.998) return px;
            uint s = (uint)(scale * 256.0);
            uint a = (((px >> 24) & 0xFF) * s) >> 8;
            uint r = (((px >> 16) & 0xFF) * s) >> 8;
            uint g = (((px >> 8) & 0xFF) * s) >> 8;
            uint b = ((px & 0xFF) * s) >> 8;
            return (a << 24) | (r << 16) | (g << 8) | b;
        }
    }

    internal unsafe sealed class SpringPopRenderer : IFrameRenderer
    {
        public void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect)
        {
            Native.RECT w = snap.Meta.FrameRect;
            int padX = Math.Max(24, w.Width / 16);
            int padY = Math.Max(24, w.Height / 16);
            AnimMath.ClampWorkBounds(snap, monitorRect, w.Left - padX, w.Top - padY, w.Right + padX, w.Bottom + padY, out surfaceRect);
        }

        public void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH)
        {
            double ease = AnimMath.EaseOutCubic(t);
            double overshoot = 1.0 + 0.028 * Math.Sin(t * Math.PI * 1.35) * (1.0 - t);
            double scale = AnimMath.Lerp(0.84, 1.0, ease) * overshoot;
            double alpha = AnimMath.SmoothStep(0.0, 0.48, t);

            Native.RECT w = snap.Meta.FrameRect;
            double cx = (w.Left + w.Right) * 0.5 - surfaceRect.Left;
            double cy = (w.Top + w.Bottom) * 0.5 - surfaceRect.Top;
            double icx = (iconRect.Left + iconRect.Right) * 0.5 - surfaceRect.Left;
            double icy = (iconRect.Top + iconRect.Bottom) * 0.5 - surfaceRect.Top;

            double curCx = AnimMath.Lerp(AnimMath.Lerp(cx, icx, 0.18), cx, ease);
            double curCy = AnimMath.Lerp(AnimMath.Lerp(cy, icy, 0.18), cy, ease);
            double curW = w.Width * scale;
            double curH = w.Height * scale;

            double left = curCx - curW * 0.5;
            double right = curCx + curW * 0.5;
            double top = curCy - curH * 0.5;
            double bot = curCy + curH * 0.5;

            int xStart = Math.Max(0, (int)Math.Floor(left));
            int xEnd = Math.Min(dstW - 1, (int)Math.Ceiling(right));
            int yStart = Math.Max(0, (int)Math.Floor(top));
            int yEnd = Math.Min(dstH - 1, (int)Math.Ceiling(bot));

            fixed (int* pSrcBase = snap.PremulBgra)
            {
                uint* src = (uint*)pSrcBase;
                int srcW = snap.Width;
                int srcH = snap.Height;

                for (int y = yStart; y <= yEnd; y++)
                {
                    double v = AnimMath.Clamp01((y - top) / Math.Max(1.0, curH));
                    int sy = Math.Min(srcH - 1, Math.Max(0, (int)(v * (srcH - 1))));
                    uint* srcRow = src + sy * srcW;
                    uint* dstRow = dst + y * dstW;
                    for (int x = xStart; x <= xEnd; x++)
                    {
                        double nu = AnimMath.Clamp01((x - left) / Math.Max(1.0, curW));
                        int sx = Math.Min(srcW - 1, Math.Max(0, (int)(nu * (srcW - 1))));
                        dstRow[x] = GenieRenderer.ScalePremul(srcRow[sx], alpha);
                    }
                }
            }
        }
    }

    internal unsafe sealed class ShredRenderer : IFrameRenderer
    {
        public void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect)
        {
            Native.RECT w = snap.Meta.FrameRect;
            int dropExtra = Math.Min(360, Math.Max(140, (int)(w.Height * 0.65)));
            AnimMath.ClampWorkBounds(snap, monitorRect, w.Left - 24, w.Top - 16, w.Right + 24, w.Bottom + dropExtra, out surfaceRect);
        }

        public void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH)
        {
            Native.RECT w = snap.Meta.FrameRect;
            int strips = Math.Max(8, Math.Min(48, cfg.ShredStrips));
            double winLeft = w.Left - surfaceRect.Left;
            double winTop = w.Top - surfaceRect.Top;
            double winW = w.Width;
            double winH = w.Height;
            double dropDist = Math.Max(120.0, Math.Min(340.0, winH * 0.60));
            double mid = (strips - 1) * 0.5;

            fixed (int* pSrcBase = snap.PremulBgra)
            {
                uint* src = (uint*)pSrcBase;
                int srcW = snap.Width;
                int srcH = snap.Height;

                double slicePhase = AnimMath.Clamp01(t / 0.22);
                double seamGlow = Math.Sin(slicePhase * Math.PI);

                for (int i = 0; i < strips; i++)
                {
                    double sxNorm0 = (double)i / strips;
                    double sxNorm1 = (double)(i + 1) / strips;
                    double dstOrigL = winLeft + sxNorm0 * winW;
                    double dstOrigR = winLeft + sxNorm1 * winW;
                    double stripOrigW = Math.Max(1.0, dstOrigR - dstOrigL);
                    double stripCenterX = (dstOrigL + dstOrigR) * 0.5;

                    double edgeFactor = mid > 0 ? Math.Abs(i - mid) / mid : 0.0;
                    double delay = edgeFactor * 0.22 + ((i & 1) == 1 ? 0.09 : 0.0);
                    double lt = AnimMath.Clamp01((t - delay) / 0.69);

                    double snapKick = (t < 0.24) ? ((i & 1) == 0 ? -3.5 : 3.5) * Math.Sin((t / 0.24) * Math.PI) : 0.0;
                    double speedJitter = 0.78 + (((i * 37) % 100) / 100.0) * 0.45;
                    double dy = snapKick + dropDist * speedJitter * AnimMath.EaseInQuad(lt);
                    double dx = ((i & 1) == 0 ? -1.0 : 1.0) * (4.0 + (i % 5) * 1.4) * lt;

                    double scaleX = AnimMath.Lerp(1.0, 0.08, lt * lt);
                    double alpha = 1.0 - AnimMath.EaseInCubic(lt);
                    if (alpha <= 0.01) continue;

                    double curW = Math.Max(1.0, stripOrigW * scaleX);
                    double curL = stripCenterX + dx - curW * 0.5;
                    double curR = stripCenterX + dx + curW * 0.5;
                    double curT = winTop + dy;
                    double curB = curT + winH * AnimMath.Lerp(1.0, 0.74, lt);

                    int x0 = Math.Max(0, (int)Math.Floor(curL));
                    int x1 = Math.Min(dstW - 1, (int)Math.Ceiling(curR));
                    int y0 = Math.Max(0, (int)Math.Floor(curT));
                    int y1 = Math.Min(dstH - 1, (int)Math.Ceiling(curB));
                    int srcStripStart = (int)Math.Floor(sxNorm0 * srcW);
                    int srcStripSpan = Math.Max(1, (int)Math.Ceiling(sxNorm1 * srcW) - srcStripStart);

                    for (int y = y0; y <= y1; y++)
                    {
                        double v = AnimMath.Clamp01((y - curT) / Math.Max(1.0, curB - curT));
                        int sy = Math.Min(srcH - 1, Math.Max(0, (int)(v * (srcH - 1))));
                        uint* srcRow = src + sy * srcW;
                        uint* dstRow = dst + y * dstW;

                        for (int x = x0; x <= x1; x++)
                        {
                            double nu = AnimMath.Clamp01((x - curL) / curW);
                            int sx = Math.Min(srcW - 1, srcStripStart + (int)(nu * (srcStripSpan - 1)));
                            uint px = srcRow[sx];
                            if (px == 0) continue;

                            if (seamGlow > 0.05 && (x == x0 || x == x1) && lt < 0.25)
                            {
                                uint glowAlpha = (uint)(210 * seamGlow * alpha);
                                uint r = Math.Min(255u, ((px >> 16) & 0xFF) + glowAlpha / 2);
                                uint g = Math.Min(255u, ((px >> 8) & 0xFF) + glowAlpha);
                                uint b = Math.Min(255u, (px & 0xFF) + glowAlpha);
                                uint a = Math.Min(255u, (px >> 24) & 0xFF);
                                px = (a << 24) | (r << 16) | (g << 8) | b;
                            }

                            dstRow[x] = GenieRenderer.ScalePremul(px, alpha);
                        }
                    }
                }
            }
        }
    }

    internal unsafe sealed class ShatterRenderer : IFrameRenderer
    {
        public void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect)
        {
            Native.RECT w = snap.Meta.FrameRect;
            AnimMath.ClampWorkBounds(snap, monitorRect, w.Left - 80, w.Top - 60, w.Right + 80, w.Bottom + 160, out surfaceRect);
        }

        public void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH)
        {
            const int cols = 7;
            const int rows = 5;
            Native.RECT w = snap.Meta.FrameRect;
            double winLeft = w.Left - surfaceRect.Left;
            double winTop = w.Top - surfaceRect.Top;
            double winW = w.Width;
            double winH = w.Height;
            double ease = AnimMath.EaseInCubic(t);

            fixed (int* pSrcBase = snap.PremulBgra)
            {
                uint* src = (uint*)pSrcBase;
                int srcW = snap.Width;
                int srcH = snap.Height;

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        double nx = (c + 0.5) / cols - 0.5;
                        double ny = (r + 0.5) / rows - 0.5;
                        int hash = ((r * 31 + c * 17) * 265443576) & 0xFF;
                        double delay = (hash / 255.0) * 0.16;
                        double lt = AnimMath.Clamp01((t - delay) / 0.84);
                        double alpha = 1.0 - AnimMath.EaseInCubic(lt);
                        if (alpha <= 0.01) continue;

                        double scale = AnimMath.Lerp(1.0, 0.35, lt);
                        double dx = nx * 130.0 * lt + ((hash & 1) == 0 ? 12 : -12) * lt;
                        double dy = ny * 80.0 * lt + 140.0 * ease * lt;

                        double origL = winLeft + (c * winW) / cols;
                        double origR = winLeft + ((c + 1) * winW) / cols;
                        double origT = winTop + (r * winH) / rows;
                        double origB = winTop + ((r + 1) * winH) / rows;

                        double cx = (origL + origR) * 0.5 + dx;
                        double cy = (origT + origB) * 0.5 + dy;
                        double cw = Math.Max(1.0, (origR - origL) * scale);
                        double ch = Math.Max(1.0, (origB - origT) * scale);

                        int x0 = Math.Max(0, (int)Math.Floor(cx - cw * 0.5));
                        int x1 = Math.Min(dstW - 1, (int)Math.Ceiling(cx + cw * 0.5));
                        int y0 = Math.Max(0, (int)Math.Floor(cy - ch * 0.5));
                        int y1 = Math.Min(dstH - 1, (int)Math.Ceiling(cy + ch * 0.5));

                        int sX0 = (c * srcW) / cols;
                        int sX1 = ((c + 1) * srcW) / cols;
                        int sY0 = (r * srcH) / rows;
                        int sY1 = ((r + 1) * srcH) / rows;

                        for (int y = y0; y <= y1; y++)
                        {
                            double vy = AnimMath.Clamp01((y - (cy - ch * 0.5)) / ch);
                            int sy = Math.Min(srcH - 1, sY0 + (int)(vy * Math.Max(1, sY1 - sY0 - 1)));
                            uint* srcRow = src + sy * srcW;
                            uint* dstRow = dst + y * dstW;
                            for (int x = x0; x <= x1; x++)
                            {
                                double vx = AnimMath.Clamp01((x - (cx - cw * 0.5)) / cw);
                                int sx = Math.Min(srcW - 1, sX0 + (int)(vx * Math.Max(1, sX1 - sX0 - 1)));
                                uint px = srcRow[sx];
                                if (px != 0) dstRow[x] = GenieRenderer.ScalePremul(px, alpha);
                            }
                        }
                    }
                }
            }
        }
    }

    internal unsafe sealed class VaporizeRenderer : IFrameRenderer
    {
        public void ComputeBounds(WindowSnapshot snap, Native.RECT iconRect, Native.RECT monitorRect, out Native.RECT surfaceRect)
        {
            Native.RECT w = snap.Meta.FrameRect;
            AnimMath.ClampWorkBounds(snap, monitorRect, w.Left - 36, w.Top - 16, w.Right + 36, w.Bottom + 16, out surfaceRect);
        }

        public void RenderFrame(WindowSnapshot snap, Native.RECT iconRect, Native.RECT surfaceRect, double t, AnimetaConfig cfg, uint* dst, int dstW, int dstH)
        {
            Native.RECT w = snap.Meta.FrameRect;
            double winLeft = w.Left - surfaceRect.Left;
            double winTop = w.Top - surfaceRect.Top;
            double winW = w.Width;
            double winH = w.Height;

            double sweepY = winTop + winH * AnimMath.EaseInOutCubic(t);
            double bandH = Math.Max(22.0, winH * 0.16);

            fixed (int* pSrcBase = snap.PremulBgra)
            {
                uint* src = (uint*)pSrcBase;
                int srcW = snap.Width;
                int srcH = snap.Height;

                int x0 = Math.Max(0, (int)Math.Floor(winLeft));
                int x1 = Math.Min(dstW - 1, (int)Math.Ceiling(winLeft + winW));
                int y0 = Math.Max(0, (int)Math.Floor(winTop));
                int y1 = Math.Min(dstH - 1, (int)Math.Ceiling(winTop + winH));

                for (int y = y0; y <= y1; y++)
                {
                    if (y < sweepY - bandH) continue;
                    double v = AnimMath.Clamp01((y - winTop) / Math.Max(1.0, winH));
                    int sy = Math.Min(srcH - 1, Math.Max(0, (int)(v * (srcH - 1))));
                    uint* srcRow = src + sy * srcW;
                    uint* dstRow = dst + y * dstW;

                    double distAbove = sweepY - y;
                    if (distAbove <= 0)
                    {
                        for (int x = x0; x <= x1; x++)
                        {
                            double nu = AnimMath.Clamp01((x - winLeft) / Math.Max(1.0, winW));
                            int sx = Math.Min(srcW - 1, Math.Max(0, (int)(nu * (srcW - 1))));
                            dstRow[x] = srcRow[sx];
                        }
                    }
                    else
                    {
                        double decay = AnimMath.Clamp01(distAbove / bandH);
                        double alpha = 1.0 - AnimMath.EaseInCubic(decay);
                        int shift = (((y / 3) & 1) == 0 ? 1 : -1) * (int)(26.0 * decay);
                        bool isLaser = distAbove < 4.0;
                        for (int x = x0; x <= x1; x++)
                        {
                            int dx = x + shift;
                            if (dx < 0 || dx >= dstW) continue;
                            double nu = AnimMath.Clamp01((x - winLeft) / Math.Max(1.0, winW));
                            int sx = Math.Min(srcW - 1, Math.Max(0, (int)(nu * (srcW - 1))));
                            uint px = srcRow[sx];
                            if (px == 0) continue;
                            if (isLaser)
                            {
                                uint a = (px >> 24) & 0xFF;
                                px = (a << 24) | 0x00B8F4FF;
                            }
                            dstRow[dx] = GenieRenderer.ScalePremul(px, alpha);
                        }
                    }
                }
            }
        }
    }

    internal static class AnimationRendererFactory
    {
        public static IFrameRenderer Create(AnimationSlot slot, string presetId)
        {
            if (string.Equals(presetId, "None", StringComparison.OrdinalIgnoreCase)) return null;
            switch (slot)
            {
                case AnimationSlot.Open:
                    if (string.Equals(presetId, "SpringPop", StringComparison.OrdinalIgnoreCase))
                        return new SpringPopRenderer();
                    return new GenieRenderer(true);
                case AnimationSlot.Minimize:
                case AnimationSlot.CloseTaskbar:
                    return new GenieRenderer(false);
                case AnimationSlot.CloseDestroy:
                    if (string.Equals(presetId, "Shatter", StringComparison.OrdinalIgnoreCase))
                        return new ShatterRenderer();
                    if (string.Equals(presetId, "Vaporize", StringComparison.OrdinalIgnoreCase))
                        return new VaporizeRenderer();
                    return new ShredRenderer();
                default:
                    return null;
            }
        }
    }

    internal sealed class TempWindowHideGuard
    {
        private sealed class HiddenState
        {
            public long OrigExStyle;
            public bool HadLayered;
            public bool UsedShellCloak;
            public bool IsAnimating;
            public bool IsMinimizedPreHide;
            public uint OrigCrKey;
            public byte OrigAlpha;
            public uint OrigFlags;
            public int HiddenTick;
        }

        private static readonly object GuardLock = new object();
        private static readonly Dictionary<IntPtr, HiddenState> HiddenWindows = new Dictionary<IntPtr, HiddenState>();
        private static uint _engineThreadId;

        public static void SetEngineThreadId(uint tid)
        {
            _engineThreadId = tid;
        }

        private static void WakeEngineSweep()
        {
            uint tid = _engineThreadId;
            if (tid != 0) Native.PostThreadMessage(tid, Native.WM_APP_WAKE, IntPtr.Zero, IntPtr.Zero);
        }

        public static bool IsHiddenByUs(IntPtr hwnd)
        {
            lock (GuardLock) { return HiddenWindows.ContainsKey(hwnd); }
        }

        public static bool IsAnimating(IntPtr hwnd)
        {
            lock (GuardLock)
            {
                HiddenState st;
                return HiddenWindows.TryGetValue(hwnd, out st) && st.IsAnimating;
            }
        }

        public static bool HasPendingUnanimated()
        {
            lock (GuardLock)
            {
                foreach (KeyValuePair<IntPtr, HiddenState> kv in HiddenWindows)
                {
                    if (kv.Value.IsAnimating) continue;
                    if (kv.Value.IsMinimizedPreHide && Native.IsIconic(kv.Key)) continue;
                    return true;
                }
                return false;
            }
        }

        public static void SetAnimating(IntPtr hwnd, bool animating)
        {
            lock (GuardLock)
            {
                HiddenState st;
                if (HiddenWindows.TryGetValue(hwnd, out st))
                {
                    st.IsAnimating = animating;
                    st.IsMinimizedPreHide = false;
                    st.HiddenTick = Environment.TickCount;
                }
            }
        }

        public static bool PreHideMinimized(IntPtr hwnd)
        {
            return TryHideInternal(hwnd, false, true);
        }

        public static bool TryHide(IntPtr hwnd)
        {
            return TryHideInternal(hwnd, false, false);
        }

        public static bool TryHide(IntPtr hwnd, bool preferCloak)
        {
            return TryHideInternal(hwnd, preferCloak, false);
        }

        private static bool TryHideInternal(IntPtr hwnd, bool preferCloak, bool minimizedPreHide)
        {
            if (TransitionGuard.IsProtectedShellWindow(hwnd)) return false;
            lock (GuardLock)
            {
                HiddenState existing;
                if (HiddenWindows.TryGetValue(hwnd, out existing))
                {
                    existing.HiddenTick = Environment.TickCount;
                    if (!minimizedPreHide)
                    {
                        existing.IsMinimizedPreHide = false;
                        WakeEngineSweep();
                    }
                    if (existing.UsedShellCloak)
                        ShellCloaker.TryCloak(hwnd);
                    else
                    {
                        long curEx = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                        if ((curEx & Native.WS_EX_LAYERED) == 0)
                            Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, curEx | Native.WS_EX_LAYERED);
                        Native.SetLayeredWindowAttributes(hwnd, 0, 0, Native.LWA_ALPHA);
                    }
                    return true;
                }

                TransitionGuard.DisableForWindow(hwnd);

                long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                HiddenState st = new HiddenState
                {
                    OrigExStyle = ex,
                    HadLayered = (ex & Native.WS_EX_LAYERED) != 0,
                    IsMinimizedPreHide = minimizedPreHide,
                    HiddenTick = Environment.TickCount
                };

                // Keep minimized pre-hide using LWA_ALPHA=0 (DWMWA_CLOAKED stays 0 for Alt+Tab/Taskbar/workspace),
                // and try DWMWA_CLOAK first on active non-minimized restores if supported.
                if (!minimizedPreHide && preferCloak && ShellCloaker.TryCloak(hwnd))
                {
                    st.UsedShellCloak = true;
                    HiddenWindows[hwnd] = st;
                    WakeEngineSweep();
                    return true;
                }

                bool alphaOk = false;
                if ((ex & Native.WS_EX_NOREDIRECTIONBITMAP) == 0)
                {
                    if (st.HadLayered)
                    {
                        if (Native.GetLayeredWindowAttributes(hwnd, out st.OrigCrKey, out st.OrigAlpha, out st.OrigFlags))
                        {
                            alphaOk = Native.SetLayeredWindowAttributes(hwnd, 0, 0, Native.LWA_ALPHA);
                        }
                    }
                    else
                    {
                        Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, ex | Native.WS_EX_LAYERED);
                        if (Native.SetLayeredWindowAttributes(hwnd, 0, 0, Native.LWA_ALPHA))
                        {
                            alphaOk = true;
                        }
                        else
                        {
                            Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, ex);
                        }
                    }
                }

                if (!alphaOk)
                {
                    if (!minimizedPreHide && ShellCloaker.TryCloak(hwnd))
                    {
                        st.UsedShellCloak = true;
                        HiddenWindows[hwnd] = st;
                        WakeEngineSweep();
                        return true;
                    }
                    return false;
                }

                HiddenWindows[hwnd] = st;
                if (!minimizedPreHide) WakeEngineSweep();
                return true;
            }
        }

        public static void Restore(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            HiddenState st;
            lock (GuardLock)
            {
                if (!HiddenWindows.TryGetValue(hwnd, out st)) return;
                HiddenWindows.Remove(hwnd);
            }

            if (Native.IsWindow(hwnd))
            {
                try
                {
                    if (st.UsedShellCloak)
                    {
                        ShellCloaker.Uncloak(hwnd);
                    }
                    else
                    {
                        if (st.HadLayered)
                        {
                            uint flags = st.OrigFlags != 0 ? st.OrigFlags : Native.LWA_ALPHA;
                            byte alpha = (flags & Native.LWA_ALPHA) != 0 ? st.OrigAlpha : (byte)255;
                            Native.SetLayeredWindowAttributes(hwnd, st.OrigCrKey, alpha, flags);
                        }
                        else
                        {
                            Native.SetLayeredWindowAttributes(hwnd, 0, 255, Native.LWA_ALPHA);
                            Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, st.OrigExStyle);
                        }
                        Native.RedrawWindow(hwnd, IntPtr.Zero, IntPtr.Zero,
                            Native.RDW_INVALIDATE | Native.RDW_ERASE | Native.RDW_ALLCHILDREN | Native.RDW_FRAME);
                    }
                }
                catch { }
            }
        }

        public static void DropIfDestroyed(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            lock (GuardLock)
            {
                HiddenWindows.Remove(hwnd);
            }
        }

        public static void SweepStale(int maxAgeMs)
        {
            List<IntPtr> stale = null;
            List<IntPtr> dead = null;
            int now = Environment.TickCount;
            lock (GuardLock)
            {
                foreach (KeyValuePair<IntPtr, HiddenState> kv in HiddenWindows)
                {
                    if (!Native.IsWindow(kv.Key))
                    {
                        if (dead == null) dead = new List<IntPtr>();
                        dead.Add(kv.Key);
                        continue;
                    }
                    if (kv.Value.IsAnimating) continue;
                    if (kv.Value.IsMinimizedPreHide && Native.IsIconic(kv.Key))
                    {
                        kv.Value.HiddenTick = now;
                        continue;
                    }
                    if (unchecked(now - kv.Value.HiddenTick) > maxAgeMs)
                    {
                        if (stale == null) stale = new List<IntPtr>();
                        stale.Add(kv.Key);
                    }
                }
                if (dead != null)
                {
                    for (int i = 0; i < dead.Count; i++) HiddenWindows.Remove(dead[i]);
                }
            }
            if (stale != null)
            {
                for (int i = 0; i < stale.Count; i++) Restore(stale[i]);
            }
        }

        public static void RestoreAll()
        {
            List<IntPtr> keys;
            lock (GuardLock)
            {
                keys = new List<IntPtr>(HiddenWindows.Keys);
            }
            for (int i = 0; i < keys.Count; i++) Restore(keys[i]);
        }
    }

    internal unsafe sealed class ActiveOverlaySession : IDisposable
    {
        public IntPtr TargetHwnd;
        public IntPtr OverlayHwnd;
        public WindowSnapshot Snapshot;
        public Native.RECT IconRect;
        public Native.RECT SurfaceRect;
        public IFrameRenderer Renderer;
        public AnimetaConfig Config;
        public int DurationMs;
        public long StartTimestamp;
        public bool HidTargetWindow;

        private IntPtr _memDc;
        private IntPtr _hBmp;
        private IntPtr _oldBmp;
        private IntPtr _bitsPtr;
        private int _bufW;
        private int _bufH;

        public bool Initialize(string className)
        {
            Renderer.ComputeBounds(Snapshot, IconRect, Snapshot.Meta.MonitorRect, out SurfaceRect);
            _bufW = Math.Max(32, SurfaceRect.Width);
            _bufH = Math.Max(32, SurfaceRect.Height);

            IntPtr screenDc = Native.GetDC(IntPtr.Zero);
            if (screenDc == IntPtr.Zero) return false;
            try
            {
                _memDc = Native.CreateCompatibleDC(screenDc);
                if (_memDc == IntPtr.Zero) return false;

                Native.BITMAPINFO bmi = new Native.BITMAPINFO();
                bmi.bmiHeader.biSize = (uint)Marshal.SizeOf(typeof(Native.BITMAPINFOHEADER));
                bmi.bmiHeader.biWidth = _bufW;
                bmi.bmiHeader.biHeight = -_bufH;
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0;

                _hBmp = Native.CreateDIBSection(screenDc, ref bmi, 0, out _bitsPtr, IntPtr.Zero, 0);
                if (_hBmp == IntPtr.Zero || _bitsPtr == IntPtr.Zero) return false;

                _oldBmp = Native.SelectObject(_memDc, _hBmp);
                uint exStyle = (uint)(Native.WS_EX_LAYERED | Native.WS_EX_TRANSPARENT | Native.WS_EX_TOOLWINDOW | Native.WS_EX_TOPMOST | Native.WS_EX_NOACTIVATE);
                OverlayHwnd = Native.CreateWindowEx(
                    exStyle,
                    className,
                    "AnimetaOverlay",
                    unchecked((uint)Native.WS_POPUP),
                    SurfaceRect.Left,
                    SurfaceRect.Top,
                    _bufW,
                    _bufH,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    Native.GetModuleHandle(null),
                    IntPtr.Zero);

                if (OverlayHwnd == IntPtr.Zero) return false;
                // Render frame 0 before revealing overlay window so it never flashes empty
                Step(StartTimestamp);
                Native.ShowWindow(OverlayHwnd, Native.SW_SHOWNOACTIVATE);
                return true;
            }
            finally
            {
                Native.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        public bool Step(long nowTimestamp)
        {
            double elapsedMs = (nowTimestamp - StartTimestamp) * 1000.0 / Stopwatch.Frequency;
            double t = AnimMath.Clamp01(elapsedMs / Math.Max(20.0, DurationMs));

            uint* pBuf = (uint*)_bitsPtr.ToPointer();
            int total = _bufW * _bufH;
            // Fast 64-bit zero clear
            ulong* p64 = (ulong*)pBuf;
            int qCount = total >> 1;
            for (int i = 0; i < qCount; i++) p64[i] = 0;
            if ((total & 1) != 0) pBuf[total - 1] = 0;

            Renderer.RenderFrame(Snapshot, IconRect, SurfaceRect, t, Config, pBuf, _bufW, _bufH);
            Native.GdiFlush();

            Native.POINT ptDst = new Native.POINT { x = SurfaceRect.Left, y = SurfaceRect.Top };
            Native.SIZE size = new Native.SIZE { cx = _bufW, cy = _bufH };
            Native.POINT ptSrc = new Native.POINT { x = 0, y = 0 };
            Native.BLENDFUNCTION blend = new Native.BLENDFUNCTION
            {
                BlendOp = Native.AC_SRC_OVER,
                BlendFlags = 0,
                SourceConstantAlpha = 255,
                AlphaFormat = Native.AC_SRC_ALPHA
            };

            Native.UpdateLayeredWindow(OverlayHwnd, IntPtr.Zero, ref ptDst, ref size, _memDc, ref ptSrc, 0, ref blend, Native.ULW_ALPHA);
            return t >= 1.0;
        }

        public void Dispose()
        {
            if (HidTargetWindow)
            {
                TempWindowHideGuard.Restore(TargetHwnd);
                HidTargetWindow = false;
            }
            if (OverlayHwnd != IntPtr.Zero)
            {
                Native.DestroyWindow(OverlayHwnd);
                OverlayHwnd = IntPtr.Zero;
            }
            if (_oldBmp != IntPtr.Zero && _memDc != IntPtr.Zero)
            {
                Native.SelectObject(_memDc, _oldBmp);
                _oldBmp = IntPtr.Zero;
            }
            if (_hBmp != IntPtr.Zero)
            {
                Native.DeleteObject(_hBmp);
                _hBmp = IntPtr.Zero;
            }
            if (_memDc != IntPtr.Zero)
            {
                Native.DeleteDC(_memDc);
                _memDc = IntPtr.Zero;
            }
            _bitsPtr = IntPtr.Zero;
        }
    }

    internal sealed class AnimetaEngine
    {
        private const int MAX_SNAPSHOT_CACHE = 24;
        private const string OverlayClassName = "AnimetaOverlayWnd";

        private volatile AnimetaConfig _cfg;
        private readonly string _cfgPath;
        private readonly uint _selfPid = (uint)Process.GetCurrentProcess().Id;
        private IntPtr _selfGuiHwnd = IntPtr.Zero;

        private sealed class PendingOpenJob
        {
            public IntPtr Hwnd;
            public WindowSnapshot Snap;
            public Native.RECT IconRect;
            public bool HidTarget;
        }

        private readonly Dictionary<IntPtr, WindowSnapshot> _cache = new Dictionary<IntPtr, WindowSnapshot>();
        private readonly LinkedList<IntPtr> _cacheOrder = new LinkedList<IntPtr>();
        private readonly Dictionary<IntPtr, int> _recentAnimTicks = new Dictionary<IntPtr, int>();
        private readonly Dictionary<IntPtr, int> _openPipelineTicks = new Dictionary<IntPtr, int>();
        private readonly object _openPipelineLock = new object();
        private readonly HashSet<IntPtr> _minimizedHwnds = new HashSet<IntPtr>();
        private readonly object _minLock = new object();
        private readonly Queue<PendingOpenJob> _pendingOpenJobs = new Queue<PendingOpenJob>();
        private readonly object _openQueueLock = new object();
        private readonly List<ActiveOverlaySession> _activeSessions = new List<ActiveOverlaySession>();

        private uint _engineThreadId;
        private uint _captureThreadId;
        private uint _hookThreadId;

        private Native.WinEventDelegate _winEventProc;
        private Native.HookProc _mouseProc;
        private Native.HookProc _kbdProc;
        private Native.WndProcDelegate _overlayWndProc;

        private IntPtr _hEvForeground;
        private IntPtr _hEvMinimize;
        private IntPtr _hEvObject;
        private IntPtr _hEvMoveEnd;
        private IntPtr _hMouseHook;
        private IntPtr _hKbdHook;

        private Native.IVirtualDesktopManager _vdMgr;
        private Guid _lastDesktopId = Guid.Empty;
        private int _lastDesktopSwitchTick = Environment.TickCount - 5000;

        private bool _highResTimerActive;

        public AnimetaEngine(string cfgPath)
        {
            _cfgPath = string.IsNullOrEmpty(cfgPath) ? AnimetaConfig.DefaultConfigPath() : cfgPath;
            _cfg = AnimetaConfig.Load(_cfgPath);
        }

        public void SetSelfGuiHwnd(IntPtr hwnd) { _selfGuiHwnd = hwnd; }

        public int RunDaemon()
        {
            Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);

            bool createdNew;
            using (Mutex mutex = new Mutex(true, AnimetaIpc.MutexName, out createdNew))
            {
                if (!createdNew) return 0;

                using (EventWaitHandle stopEvent = AnimetaIpc.CreateUserEvent(AnimetaIpc.StopEventName))
                using (EventWaitHandle reloadEvent = AnimetaIpc.CreateUserEvent(AnimetaIpc.ReloadEventName))
                {
                    GpuPreferenceManager.Sync(Process.GetCurrentProcess().MainModule.FileName, _cfg.PreferDedicatedGpu);
                    ApplySystemEffects(_cfg);

                    try
                    {
                        Type vdType = Type.GetTypeFromCLSID(new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A"));
                        if (vdType != null) _vdMgr = (Native.IVirtualDesktopManager)Activator.CreateInstance(vdType);
                    }
                    catch { }

                    TaskbarTracker.EnsureStarted();
                    TaskbarTracker.RequestRefresh();

                    _engineThreadId = Native.GetCurrentThreadId();
                    TempWindowHideGuard.SetEngineThreadId(_engineThreadId);
                    Native.MSG dummy;
                    Native.PeekMessage(out dummy, IntPtr.Zero, 0, 0, 0);

                    RegisterOverlayClass();

                    ManualResetEvent capReady = new ManualResetEvent(false);
                    Thread capThread = new Thread(delegate() { RunCaptureThread(capReady); });
                    capThread.IsBackground = true;
                    capThread.SetApartmentState(ApartmentState.STA);
                    capThread.Start();
                    capReady.WaitOne();

                    ManualResetEvent hookReady = new ManualResetEvent(false);
                    Thread hookThread = new Thread(delegate() { RunHookThread(hookReady); });
                    hookThread.IsBackground = true;
                    hookThread.SetApartmentState(ApartmentState.STA);
                    hookThread.Priority = ThreadPriority.Highest;
                    hookThread.Start();
                    hookReady.WaitOne();

                    SeedExistingWindows();
                    if (_captureThreadId != 0)
                    {
                        Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PRECAPTURE, Native.GetForegroundWindow(), IntPtr.Zero);
                    }

                    AppDomain.CurrentDomain.ProcessExit += delegate
                    {
                        CleanupOnExit();
                    };

                    if (_cfg.AutoCheckUpdates)
                    {
                        ThreadPool.QueueUserWorkItem(delegate { TryAutoCheckUpdateSilent(); });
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
                            if (msg.message == Native.WM_APP_WINEVENT)
                            {
                                uint evType = (uint)msg.wParam.ToInt64();
                                IntPtr target = msg.lParam;
                                HandleWinEventAsync(evType, target);
                            }
                            else if (msg.message == Native.WM_APP_PLAY_OPEN)
                            {
                                DrainPendingOpenJobs();
                            }
                            else if (msg.message == Native.WM_APP_PREVIEW)
                            {
                                PlayStandalonePreview((AnimationSlot)msg.wParam.ToInt32());
                            }
                            else if (msg.message == Native.WM_APP_WAKE)
                            {
                                // Wakes MsgWaitForMultipleObjectsEx so SweepStale watchdog arms 350ms timer
                            }
                            else
                            {
                                Native.TranslateMessage(ref msg);
                                Native.DispatchMessage(ref msg);
                            }
                        }

                        if (!running) break;

                        if (_activeSessions.Count > 0)
                        {
                            StepAllAnimations();
                        }

                        uint timeout = Native.INFINITE;
                        if (_activeSessions.Count > 0)
                        {
                            int fps = Math.Max(60, Math.Min(144, _cfg.TargetFps));
                            timeout = (uint)Math.Max(4, 1000 / fps);
                        }
                        else if (TempWindowHideGuard.HasPendingUnanimated())
                        {
                            timeout = 350;
                        }

                        uint waitRes = Native.MsgWaitForMultipleObjectsEx(
                            (uint)waitHandles.Length,
                            waitHandles,
                            timeout,
                            Native.QS_ALLINPUT,
                            Native.MWMO_INPUTAVAILABLE);

                        if (waitRes == 0)
                        {
                            break;
                        }
                        else if (waitRes == 1)
                        {
                            _cfg = AnimetaConfig.Load(_cfgPath);
                            GpuPreferenceManager.Sync(Process.GetCurrentProcess().MainModule.FileName, _cfg.PreferDedicatedGpu);
                            ApplySystemEffects(_cfg);
                            if (!_cfg.Enabled || _cfg.OpenAnimation == "None")
                                TempWindowHideGuard.RestoreAll();
                            Native.TrimWorkingSet();
                        }
                        else if (waitRes == 0x00000102 && _activeSessions.Count == 0)
                        {
                            TempWindowHideGuard.SweepStale(650);
                        }
                    }

                    CleanupOnExit();
                    if (_hookThreadId != 0)
                    {
                        Native.PostThreadMessage(_hookThreadId, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
                        hookThread.Join(800);
                    }
                    if (_captureThreadId != 0)
                    {
                        Native.PostThreadMessage(_captureThreadId, Native.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
                        capThread.Join(800);
                    }
                    return 0;
                }
            }
        }

        private void CleanupOnExit()
        {
            try
            {
                for (int i = 0; i < _activeSessions.Count; i++) _activeSessions[i].Dispose();
                _activeSessions.Clear();
                if (_highResTimerActive)
                {
                    Native.timeEndPeriod(1);
                    _highResTimerActive = false;
                }
                TempWindowHideGuard.RestoreAll();
                TempWindowHideGuard.SetEngineThreadId(0);
                SystemEffectsGuard.RestoreAll();
                UninstallWinEvents();
                TaskbarTracker.Shutdown();
            }
            catch { }
        }

        private void ApplySystemEffects(AnimetaConfig cfg)
        {
            try
            {
                SystemEffectsGuard.Sync(cfg);
            }
            catch { }
        }

        private void RegisterOverlayClass()
        {
            _overlayWndProc = delegate(IntPtr h, uint m, IntPtr w, IntPtr l)
            {
                return Native.DefWindowProc(h, m, w, l);
            };

            Native.WNDCLASSEX wc = new Native.WNDCLASSEX
            {
                cbSize = (uint)Marshal.SizeOf(typeof(Native.WNDCLASSEX)),
                lpfnWndProc = _overlayWndProc,
                hInstance = Native.GetModuleHandle(null),
                lpszClassName = OverlayClassName
            };
            Native.RegisterClassEx(ref wc);
        }

        private void InstallWinEvents()
        {
            _winEventProc = WinEventCallback;
            uint flags = Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS;
            _hEvForeground = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _winEventProc, 0, 0, flags);
            _hEvMoveEnd = Native.SetWinEventHook(Native.EVENT_SYSTEM_MOVESIZEEND, Native.EVENT_SYSTEM_MOVESIZEEND, IntPtr.Zero, _winEventProc, 0, 0, flags);
            _hEvMinimize = Native.SetWinEventHook(Native.EVENT_SYSTEM_MINIMIZESTART, Native.EVENT_SYSTEM_MINIMIZEEND, IntPtr.Zero, _winEventProc, 0, 0, flags);
            _hEvObject = Native.SetWinEventHook(Native.EVENT_OBJECT_CREATE, Native.EVENT_OBJECT_HIDE, IntPtr.Zero, _winEventProc, 0, 0, flags);
        }

        private void UninstallWinEvents()
        {
            if (_hEvForeground != IntPtr.Zero) { Native.UnhookWinEvent(_hEvForeground); _hEvForeground = IntPtr.Zero; }
            if (_hEvMoveEnd != IntPtr.Zero) { Native.UnhookWinEvent(_hEvMoveEnd); _hEvMoveEnd = IntPtr.Zero; }
            if (_hEvMinimize != IntPtr.Zero) { Native.UnhookWinEvent(_hEvMinimize); _hEvMinimize = IntPtr.Zero; }
            if (_hEvObject != IntPtr.Zero) { Native.UnhookWinEvent(_hEvObject); _hEvObject = IntPtr.Zero; }
        }

        private void RunHookThread(ManualResetEvent ready)
        {
            _hookThreadId = Native.GetCurrentThreadId();
            Native.MSG qInit;
            Native.PeekMessage(out qInit, IntPtr.Zero, 0, 0, 0);

            _mouseProc = MouseHookCallback;
            _kbdProc = KeyboardHookCallback;
            IntPtr hMod = Native.GetModuleHandle(null);
            _hMouseHook = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _mouseProc, hMod, 0);
            _hKbdHook = Native.SetWindowsHookEx(Native.WH_KEYBOARD_LL, _kbdProc, hMod, 0);
            InstallWinEvents();
            ready.Set();

            Native.MSG msg;
            while (Native.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
            {
                Native.TranslateMessage(ref msg);
                Native.DispatchMessage(ref msg);
            }

            UninstallWinEvents();
            if (_hMouseHook != IntPtr.Zero) { Native.UnhookWindowsHookEx(_hMouseHook); _hMouseHook = IntPtr.Zero; }
            if (_hKbdHook != IntPtr.Zero) { Native.UnhookWindowsHookEx(_hKbdHook); _hKbdHook = IntPtr.Zero; }
        }

        private void RunCaptureThread(ManualResetEvent ready)
        {
            _captureThreadId = Native.GetCurrentThreadId();
            Native.MSG qInit;
            Native.PeekMessage(out qInit, IntPtr.Zero, 0, 0, 0);

            Native.IVirtualDesktopManager capVdMgr = null;
            try
            {
                Type vdType = Type.GetTypeFromCLSID(new Guid("AA509086-5CA9-4C25-8F95-589D3C07B48A"));
                if (vdType != null) capVdMgr = (Native.IVirtualDesktopManager)Activator.CreateInstance(vdType);
            }
            catch { }

            ready.Set();

            int lastPreCapTick = 0;
            Native.MSG msg;
            while (Native.GetMessage(out msg, IntPtr.Zero, 0, 0) > 0)
            {
                if (msg.message == Native.WM_APP_PRECAPTURE)
                {
                    Native.MSG pendingOpen;
                    if (Native.PeekMessage(out pendingOpen, IntPtr.Zero, Native.WM_APP_PREP_OPEN, Native.WM_APP_PREP_OPEN, 0))
                        continue;

                    int now = Environment.TickCount;
                    if (unchecked(now - lastPreCapTick) < 35) continue;
                    lastPreCapTick = now;

                    IntPtr target = msg.wParam;
                    if (target == IntPtr.Zero) target = Native.GetForegroundWindow();
                    if (target != IntPtr.Zero)
                    {
                        CaptureAndStore(target);
                        TaskbarTracker.RequestRefresh();
                    }
                }
                else if (msg.message == Native.WM_APP_PREP_OPEN)
                {
                    IntPtr hwnd = msg.wParam;
                    long packed = msg.lParam.ToInt64();
                    uint evType = (uint)(packed >> 2);
                    bool hidReal = (packed & 1L) != 0;
                    bool wasMin = (packed & 2L) != 0;
                    PrepareOpenAnimation(hwnd, evType, hidReal, wasMin, capVdMgr);
                }
            }
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && _cfg.Enabled)
            {
                int msg = wParam.ToInt32();
                if (msg == Native.WM_LBUTTONDOWN || msg == Native.WM_MBUTTONDOWN || msg == Native.WM_RBUTTONDOWN)
                {
                    if (_captureThreadId != 0)
                    {
                        IntPtr fg = Native.GetForegroundWindow();
                        Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PRECAPTURE, fg, IntPtr.Zero);
                    }
                }
            }
            return Native.CallNextHookEx(_hMouseHook, nCode, wParam, lParam);
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == Native.WM_KEYDOWN || msg == Native.WM_SYSKEYDOWN)
                {
                    Native.KBDLLHOOKSTRUCT kb = (Native.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.KBDLLHOOKSTRUCT));
                    uint vk = kb.vkCode;
                    bool altDown = ((kb.flags & Native.LLKHF_ALTDOWN) != 0) || ((Native.GetAsyncKeyState(Native.VK_MENU) & 0x8000) != 0);
                    bool ctrlDown = ((Native.GetAsyncKeyState(Native.VK_CONTROL) & 0x8000) != 0);
                    bool shiftDown = ((Native.GetAsyncKeyState(Native.VK_SHIFT) & 0x8000) != 0);
                    bool winDown = ((Native.GetAsyncKeyState(Native.VK_LWIN) & 0x8000) != 0) || ((Native.GetAsyncKeyState(Native.VK_RWIN) & 0x8000) != 0);

                    if (vk == Native.VK_BACK && ctrlDown && altDown && shiftDown)
                    {
                        PanicMode.TriggerAsync(delegate
                        {
                            CleanupOnExit();
                        });
                        return new IntPtr(1);
                    }

                    if (_cfg.Enabled && ((altDown && vk == Native.VK_F4) ||
                        (altDown && vk == Native.VK_RETURN) ||
                        (ctrlDown && (vk == 0x57 || vk == 0x51)) ||
                        (winDown && vk == Native.VK_DOWN) ||
                        vk == Native.VK_F11 ||
                        vk == Native.VK_ESCAPE))
                    {
                        if (_captureThreadId != 0)
                        {
                            Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PRECAPTURE, Native.GetForegroundWindow(), IntPtr.Zero);
                        }
                    }
                }
            }
            return Native.CallNextHookEx(_hKbdHook, nCode, wParam, lParam);
        }

        private void WinEventCallback(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (idObject != Native.OBJID_WINDOW || idChild != Native.CHILDID_SELF || hwnd == IntPtr.Zero) return;
            if (!_cfg.Enabled) return;

            if (eventType == Native.EVENT_OBJECT_CREATE)
            {
                if (_cfg.OpenAnimation != "None" && WindowFilter.IsCandidateForPreHide(hwnd, _selfPid, _cfg))
                {
                    // Pre-hide at creation BEFORE ShowWindow runs so Frame 0 never flashes
                    TempWindowHideGuard.TryHide(hwnd, false);
                }
                return;
            }

            if (eventType == Native.EVENT_SYSTEM_FOREGROUND)
            {
                bool trackedMin;
                lock (_minLock) { trackedMin = _minimizedHwnds.Contains(hwnd); }
                if (trackedMin && _cfg.OpenAnimation != "None" && !Native.IsIconic(hwnd))
                {
                    if (!IsInOpenPipeline(hwnd, 450) &&
                        !TempWindowHideGuard.IsAnimating(hwnd) &&
                        !IsRecentlyAnimated(hwnd, 280) &&
                        WindowFilter.IsFastOpenCandidate(hwnd, _selfGuiHwnd, _selfPid, _cfg) &&
                        TryClaimOpenPipeline(hwnd, 450))
                    {
                        lock (_minLock) { _minimizedHwnds.Remove(hwnd); }
                        bool hidReal = TempWindowHideGuard.TryHide(hwnd, true);
                        long packed = (((long)eventType) << 2) | 2L | (hidReal ? 1L : 0L);
                        if (_captureThreadId != 0)
                        {
                            Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PREP_OPEN, hwnd, new IntPtr(packed));
                        }
                        else
                        {
                            ReleaseOpenPipeline(hwnd);
                            if (hidReal) TempWindowHideGuard.Restore(hwnd);
                        }
                        if (_engineThreadId != 0)
                            Native.PostThreadMessage(_engineThreadId, Native.WM_APP_WINEVENT, new IntPtr((long)eventType), hwnd);
                        return;
                    }
                }

                if (_captureThreadId != 0)
                    Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PRECAPTURE, hwnd, IntPtr.Zero);
                if (_engineThreadId != 0)
                    Native.PostThreadMessage(_engineThreadId, Native.WM_APP_WINEVENT, new IntPtr((long)eventType), hwnd);
                return;
            }

            if (eventType == Native.EVENT_SYSTEM_MOVESIZEEND)
            {
                if (_captureThreadId != 0)
                    Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PRECAPTURE, hwnd, IntPtr.Zero);
                return;
            }

            if (eventType == Native.EVENT_OBJECT_SHOW || eventType == Native.EVENT_SYSTEM_MINIMIZEEND)
            {
                if (_cfg.OpenAnimation == "None")
                {
                    if (eventType == Native.EVENT_SYSTEM_MINIMIZEEND)
                    {
                        lock (_minLock) { _minimizedHwnds.Remove(hwnd); }
                    }
                    if (!IsInOpenPipeline(hwnd, 450) && !TempWindowHideGuard.IsAnimating(hwnd))
                        TempWindowHideGuard.Restore(hwnd);
                    return;
                }

                // If a foreground/minimize-end event already claimed this restore or an animation is active,
                // never unhide the target window early on a trailing EVENT_OBJECT_SHOW.
                if (IsInOpenPipeline(hwnd, 450) ||
                    TempWindowHideGuard.IsAnimating(hwnd) ||
                    IsRecentlyAnimated(hwnd, 280))
                {
                    if (eventType == Native.EVENT_SYSTEM_MINIMIZEEND)
                    {
                        lock (_minLock) { _minimizedHwnds.Remove(hwnd); }
                    }
                    return;
                }

                bool wasMin = (eventType == Native.EVENT_SYSTEM_MINIMIZEEND);
                if (!Native.IsIconic(hwnd))
                {
                    lock (_minLock)
                    {
                        if (_minimizedHwnds.Remove(hwnd)) wasMin = true;
                    }
                }

                if ((eventType == Native.EVENT_OBJECT_SHOW && IsRecentDesktopSwitch()) ||
                    (eventType == Native.EVENT_OBJECT_SHOW && !wasMin && GetCachedSnapshot(hwnd) != null) ||
                    !WindowFilter.IsFastOpenCandidate(hwnd, _selfGuiHwnd, _selfPid, _cfg))
                {
                    TempWindowHideGuard.Restore(hwnd);
                    return;
                }

                if (!TryClaimOpenPipeline(hwnd, 450))
                    return;

                // Prefer DWM cloaking for restores/already-created windows so DirectComposition/Chromium
                // swapchains hide atomically with zero WS_EX_LAYERED flicker.
                bool preferCloak = wasMin || !TempWindowHideGuard.IsHiddenByUs(hwnd);
                bool hidReal = TempWindowHideGuard.TryHide(hwnd, preferCloak);
                long packed = (((long)eventType) << 2) | (wasMin ? 2L : 0L) | (hidReal ? 1L : 0L);
                if (_captureThreadId != 0)
                {
                    Native.PostThreadMessage(_captureThreadId, Native.WM_APP_PREP_OPEN, hwnd, new IntPtr(packed));
                }
                else
                {
                    ReleaseOpenPipeline(hwnd);
                    if (hidReal) TempWindowHideGuard.Restore(hwnd);
                }
                return;
            }

            if (eventType == Native.EVENT_SYSTEM_MINIMIZESTART ||
                eventType == Native.EVENT_OBJECT_HIDE ||
                eventType == Native.EVENT_OBJECT_DESTROY)
            {
                if (Native.IsWindow(hwnd) && WindowFilter.IsFullscreenContext(hwnd, _cfg))
                {
                    if (eventType == Native.EVENT_SYSTEM_MINIMIZESTART)
                    {
                        lock (_minLock) { _minimizedHwnds.Add(hwnd); }
                    }
                    else if (eventType == Native.EVENT_OBJECT_DESTROY)
                    {
                        TempWindowHideGuard.DropIfDestroyed(hwnd);
                        lock (_minLock) { _minimizedHwnds.Remove(hwnd); }
                    }
                    RemoveCachedSnapshot(hwnd);
                    TempWindowHideGuard.Restore(hwnd);
                    return;
                }
                if (_engineThreadId != 0)
                    Native.PostThreadMessage(_engineThreadId, Native.WM_APP_WINEVENT, new IntPtr((long)eventType), hwnd);
            }
        }

        private void SeedExistingWindows()
        {
            if (!_cfg.Enabled) return;
            try
            {
                Native.EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
                {
                    if (hwnd == IntPtr.Zero || hwnd == _selfGuiHwnd || !Native.IsWindow(hwnd) || !Native.IsWindowVisible(hwnd))
                        return true;
                    if (TransitionGuard.IsProtectedShellWindow(hwnd)) return true;

                    uint pid = 0;
                    Native.GetWindowThreadProcessId(hwnd, out pid);
                    if (_selfPid != 0 && pid == _selfPid) return true;
                    if (WindowFilter.IsExcludedPid(pid, _cfg)) return true;

                    long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE);
                    if ((ex & Native.WS_EX_TOOLWINDOW) != 0 && (ex & Native.WS_EX_APPWINDOW) == 0) return true;
                    if ((ex & Native.WS_EX_NOACTIVATE) != 0) return true;

                    long style = Native.GetWindowLongPtr(hwnd, Native.GWL_STYLE);
                    if (((style & Native.WS_CAPTION) != Native.WS_CAPTION) && ((style & Native.WS_THICKFRAME) == 0))
                    {
                        StringBuilder clsSb = new StringBuilder(64);
                        Native.GetClassName(hwnd, clsSb, clsSb.Capacity);
                        if (clsSb.ToString() != "ApplicationFrameWindow") return true;
                    }

                    TransitionGuard.DisableForWindow(hwnd);
                    if (Native.IsIconic(hwnd))
                    {
                        lock (_minLock) { _minimizedHwnds.Add(hwnd); }
                        if (_cfg.OpenAnimation != "None")
                            TempWindowHideGuard.PreHideMinimized(hwnd);
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
        }

        private void CaptureAndStore(IntPtr hwnd)
        {
            if (TempWindowHideGuard.IsHiddenByUs(hwnd) || IsInOpenPipeline(hwnd, 450)) return;
            if (!WindowFilter.IsTrackableWindow(hwnd, _selfGuiHwnd, _selfPid)) return;
            WindowMeta meta = WindowFilter.CollectMeta(hwnd);
            if (meta == null) return;
            if (WindowFilter.IsExcluded(meta, _cfg))
            {
                RemoveCachedSnapshot(hwnd);
                TempWindowHideGuard.Restore(hwnd);
                return;
            }
            TransitionGuard.DisableForWindow(hwnd);

            WindowSnapshot snap = SnapshotCapturer.Capture(hwnd, meta);
            if (snap == null) return;

            Native.RECT btn, tray;
            TaskbarTracker.FindTaskbarButtonForWindow(meta, out btn, out tray);
            snap.LastTaskbarButtonRect = btn;
            snap.LastTrayRect = tray;

            lock (_cache)
            {
                if (_cache.ContainsKey(hwnd))
                {
                    _cache[hwnd] = snap;
                    _cacheOrder.Remove(hwnd);
                    _cacheOrder.AddLast(hwnd);
                }
                else
                {
                    _cache[hwnd] = snap;
                    _cacheOrder.AddLast(hwnd);
                    while (_cacheOrder.Count > MAX_SNAPSHOT_CACHE)
                    {
                        IntPtr oldest = _cacheOrder.First.Value;
                        _cacheOrder.RemoveFirst();
                        _cache.Remove(oldest);
                    }
                }
            }
        }

        private WindowSnapshot GetCachedSnapshot(IntPtr hwnd)
        {
            lock (_cache)
            {
                WindowSnapshot s;
                return _cache.TryGetValue(hwnd, out s) ? s : null;
            }
        }

        private void RemoveCachedSnapshot(IntPtr hwnd)
        {
            lock (_cache)
            {
                _cache.Remove(hwnd);
                _cacheOrder.Remove(hwnd);
            }
        }

        private void UpdateVirtualDesktopTracker(IntPtr hwnd)
        {
            if (_vdMgr == null || hwnd == IntPtr.Zero) return;
            try
            {
                Guid d;
                if (_vdMgr.GetWindowDesktopId(hwnd, out d) == 0 && d != Guid.Empty)
                {
                    if (_lastDesktopId != Guid.Empty && d != _lastDesktopId)
                    {
                        _lastDesktopSwitchTick = Environment.TickCount;
                    }
                    _lastDesktopId = d;
                }
            }
            catch { }
        }

        private bool IsRecentDesktopSwitch()
        {
            return unchecked(Environment.TickCount - _lastDesktopSwitchTick) < 380;
        }

        private bool IsInOpenPipeline(IntPtr hwnd, int windowMs)
        {
            lock (_openPipelineLock)
            {
                int tick;
                if (_openPipelineTicks.TryGetValue(hwnd, out tick))
                {
                    if (unchecked(Environment.TickCount - tick) < windowMs) return true;
                    _openPipelineTicks.Remove(hwnd);
                }
                return false;
            }
        }

        private bool TryClaimOpenPipeline(IntPtr hwnd, int windowMs)
        {
            lock (_openPipelineLock)
            {
                int now = Environment.TickCount;
                int existing;
                if (_openPipelineTicks.TryGetValue(hwnd, out existing) && unchecked(now - existing) < windowMs)
                    return false;
                _openPipelineTicks[hwnd] = now;
                if (_openPipelineTicks.Count > 32)
                {
                    List<IntPtr> stale = new List<IntPtr>();
                    foreach (KeyValuePair<IntPtr, int> kv in _openPipelineTicks)
                    {
                        if (unchecked(now - kv.Value) > 1200) stale.Add(kv.Key);
                    }
                    for (int i = 0; i < stale.Count; i++) _openPipelineTicks.Remove(stale[i]);
                }
                return true;
            }
        }

        private void ReleaseOpenPipeline(IntPtr hwnd)
        {
            lock (_openPipelineLock)
            {
                _openPipelineTicks.Remove(hwnd);
            }
        }

        private bool IsRecentlyAnimated(IntPtr hwnd, int cooldownMs)
        {
            lock (_recentAnimTicks)
            {
                int tick;
                if (_recentAnimTicks.TryGetValue(hwnd, out tick))
                {
                    if (unchecked(Environment.TickCount - tick) < cooldownMs) return true;
                }
                return false;
            }
        }

        private void MarkAnimated(IntPtr hwnd)
        {
            lock (_recentAnimTicks)
            {
                _recentAnimTicks[hwnd] = Environment.TickCount;
                if (_recentAnimTicks.Count > 64)
                {
                    int now = Environment.TickCount;
                    List<IntPtr> stale = new List<IntPtr>();
                    foreach (KeyValuePair<IntPtr, int> kv in _recentAnimTicks)
                    {
                        if (unchecked(now - kv.Value) > 5000) stale.Add(kv.Key);
                    }
                    for (int i = 0; i < stale.Count; i++) _recentAnimTicks.Remove(stale[i]);
                }
            }
        }

        private void HandleWinEventAsync(uint evType, IntPtr hwnd)
        {
            if (!_cfg.Enabled) return;

            if (evType == Native.EVENT_SYSTEM_FOREGROUND)
            {
                UpdateVirtualDesktopTracker(hwnd);
                TaskbarTracker.RequestRefresh();
                return;
            }

            if (evType == Native.EVENT_SYSTEM_MINIMIZESTART)
            {
                HandleMinimize(hwnd);
                return;
            }

            if (evType == Native.EVENT_OBJECT_HIDE || evType == Native.EVENT_OBJECT_DESTROY)
            {
                HandleCloseOrHide(evType, hwnd);
            }
        }

        private void PrepareOpenAnimation(IntPtr hwnd, uint evType, bool hidReal, bool wasMinimized, Native.IVirtualDesktopManager capVdMgr)
        {
            bool handedOff = false;
            try
            {
                if (!_cfg.Enabled || _cfg.OpenAnimation == "None") return;
                if (!WindowFilter.IsTrackableWindow(hwnd, _selfGuiHwnd, _selfPid)) return;

                if (capVdMgr != null)
                {
                    try
                    {
                        bool onCur;
                        if (capVdMgr.IsWindowOnCurrentVirtualDesktop(hwnd, out onCur) == 0 && !onCur) return;
                    }
                    catch { }
                }

                WindowMeta meta = WindowFilter.CollectMeta(hwnd);
                if (meta == null || WindowFilter.IsExcluded(meta, _cfg)) return;

                WindowSnapshot snap = null;
                bool isRestore = (evType == Native.EVENT_SYSTEM_MINIMIZEEND || evType == Native.EVENT_SYSTEM_FOREGROUND || wasMinimized);
                if (isRestore)
                {
                    snap = GetCachedSnapshot(hwnd);
                    if (snap != null) snap.Meta = meta;
                }

                if (snap == null)
                {
                    int attempts = isRestore ? 2 : 4;
                    for (int i = 0; i < attempts; i++)
                    {
                        if (!Native.IsWindow(hwnd) || Native.IsIconic(hwnd)) break;
                        // Require painted content on new opens so blank solid-white frames never animate
                        bool reqPainted = !isRestore || (i < attempts - 1);
                        snap = SnapshotCapturer.Capture(hwnd, meta, reqPainted);
                        if (snap != null) break;
                        Thread.Sleep(12);
                    }
                }

                if (snap == null && isRestore)
                {
                    snap = GetCachedSnapshot(hwnd);
                    if (snap != null) snap.Meta = meta;
                }
                if (snap == null) return;

                Native.RECT btn, tray;
                if (!TaskbarTracker.FindTaskbarButtonForWindow(meta, out btn, out tray))
                {
                    TaskbarTracker.RequestRefresh();
                }
                snap.LastTaskbarButtonRect = btn;
                snap.LastTrayRect = tray;

                lock (_cache)
                {
                    _cache[hwnd] = snap;
                    _cacheOrder.Remove(hwnd);
                    _cacheOrder.AddLast(hwnd);
                }

                MarkAnimated(hwnd);
                lock (_openQueueLock)
                {
                    _pendingOpenJobs.Enqueue(new PendingOpenJob
                    {
                        Hwnd = hwnd,
                        Snap = snap,
                        IconRect = btn,
                        HidTarget = hidReal
                    });
                }
                if (_engineThreadId != 0 && Native.PostThreadMessage(_engineThreadId, Native.WM_APP_PLAY_OPEN, IntPtr.Zero, IntPtr.Zero))
                {
                    handedOff = true;
                }
            }
            finally
            {
                ReleaseOpenPipeline(hwnd);
                if (!handedOff && hidReal)
                {
                    TempWindowHideGuard.Restore(hwnd);
                }
            }
        }

        private void DrainPendingOpenJobs()
        {
            while (true)
            {
                PendingOpenJob job = null;
                lock (_openQueueLock)
                {
                    if (_pendingOpenJobs.Count > 0) job = _pendingOpenJobs.Dequeue();
                }
                if (job == null) break;
                StartAnimation(job.Hwnd, job.Snap, job.IconRect, AnimationSlot.Open, _cfg.OpenAnimation, _cfg.OpenDurationMs, job.HidTarget);
            }
        }

        private void HandleMinimize(IntPtr hwnd)
        {
            uint minPid = 0;
            Native.GetWindowThreadProcessId(hwnd, out minPid);
            if ((_selfPid != 0 && minPid == _selfPid) || WindowFilter.IsExcludedPid(minPid, _cfg))
            {
                RemoveCachedSnapshot(hwnd);
                return;
            }

            lock (_minLock) { _minimizedHwnds.Add(hwnd); }
            TransitionGuard.DisableForWindow(hwnd);

            bool shouldPreHideOpen = (_cfg.OpenAnimation != "None") && !WindowFilter.IsFullscreenContext(hwnd, _cfg);

            if (IsRecentlyAnimated(hwnd, 260))
            {
                if (shouldPreHideOpen) TempWindowHideGuard.PreHideMinimized(hwnd);
                return;
            }
            if (_cfg.MinimizeAnimation == "None")
            {
                if (shouldPreHideOpen) TempWindowHideGuard.PreHideMinimized(hwnd);
                return;
            }

            WindowMeta liveMeta = Native.IsWindow(hwnd) ? WindowFilter.CollectMeta(hwnd) : null;
            if ((liveMeta != null && WindowFilter.IsExcluded(liveMeta, _cfg)) ||
                WindowFilter.IsFullscreenContext(hwnd, _cfg))
            {
                RemoveCachedSnapshot(hwnd);
                return;
            }

            WindowSnapshot snap = null;
            if (liveMeta != null && !Native.IsIconic(hwnd))
            {
                snap = SnapshotCapturer.Capture(hwnd, liveMeta);
            }
            if (snap == null) snap = GetCachedSnapshot(hwnd);

            // Pre-hide minimized window with LWA_ALPHA=0 so Frame 0 on future restore never flashes
            if (shouldPreHideOpen)
            {
                TempWindowHideGuard.PreHideMinimized(hwnd);
            }

            if (snap == null || snap.Meta == null || WindowFilter.IsExcluded(snap.Meta, _cfg)) return;

            Native.RECT btn = snap.LastTaskbarButtonRect;
            Native.RECT tray = snap.LastTrayRect;
            if (btn.Width <= 0)
                TaskbarTracker.FindTaskbarButtonForWindow(snap.Meta, out btn, out tray);

            MarkAnimated(hwnd);
            StartAnimation(hwnd, snap, btn, AnimationSlot.Minimize, _cfg.MinimizeAnimation, _cfg.MinimizeDurationMs, false);
        }

        private void HandleCloseOrHide(uint evType, IntPtr hwnd)
        {
            if (evType == Native.EVENT_OBJECT_DESTROY) TempWindowHideGuard.DropIfDestroyed(hwnd);
            bool wasMin;
            lock (_minLock)
            {
                wasMin = _minimizedHwnds.Contains(hwnd);
                if (evType == Native.EVENT_OBJECT_DESTROY) _minimizedHwnds.Remove(hwnd);
            }
            if (wasMin) return;

            if (IsRecentlyAnimated(hwnd, 260)) return;
            if (IsRecentDesktopSwitch()) return;

            if (Native.IsWindow(hwnd))
            {
                if (WindowFilter.IsFullscreenContext(hwnd, _cfg))
                {
                    RemoveCachedSnapshot(hwnd);
                    return;
                }
                WindowMeta liveMeta = WindowFilter.CollectMeta(hwnd);
                if (liveMeta != null && WindowFilter.IsExcluded(liveMeta, _cfg))
                {
                    RemoveCachedSnapshot(hwnd);
                    return;
                }
            }

            WindowSnapshot snap = GetCachedSnapshot(hwnd);
            if (snap == null || snap.Meta == null) return;
            if (WindowFilter.IsExcluded(snap.Meta, _cfg))
            {
                RemoveCachedSnapshot(hwnd);
                return;
            }

            // If window is merely minimized, MINIMIZESTART handles it - skip HIDE
            if (Native.IsWindow(hwnd))
            {
                if (Native.IsIconic(hwnd)) return;

                // If window is just on another virtual desktop (or cloaked by desktop switch), do NOT treat as close
                int cloaked = 0;
                Native.DwmGetWindowAttribute(hwnd, Native.DWMWA_CLOAKED, out cloaked, 4);
                if (cloaked != 0) return;

                if (_vdMgr != null)
                {
                    try
                    {
                        bool onCur;
                        if (_vdMgr.IsWindowOnCurrentVirtualDesktop(hwnd, out onCur) == 0 && !onCur) return;
                    }
                    catch { }
                }

                // If it's still visible, it didn't close
                if (evType == Native.EVENT_OBJECT_HIDE && Native.IsWindowVisible(hwnd)) return;
            }

            bool staysOnTaskbar = TaskbarTracker.WillAppStayOnTaskbarAfterClose(hwnd, snap.Meta);
            RemoveCachedSnapshot(hwnd);

            if (staysOnTaskbar)
            {
                if (_cfg.CloseTaskbarAnimation == "None") return;
                Native.RECT btn = snap.LastTaskbarButtonRect;
                Native.RECT tray = snap.LastTrayRect;
                if (btn.Width <= 0) TaskbarTracker.FindTaskbarButtonForWindow(snap.Meta, out btn, out tray);
                MarkAnimated(hwnd);
                StartAnimation(hwnd, snap, btn, AnimationSlot.CloseTaskbar, _cfg.CloseTaskbarAnimation, _cfg.CloseDurationMs, false);
            }
            else
            {
                if (_cfg.CloseDestroyAnimation == "None") return;
                MarkAnimated(hwnd);
                StartAnimation(hwnd, snap, snap.LastTaskbarButtonRect, AnimationSlot.CloseDestroy, _cfg.CloseDestroyAnimation, _cfg.DestroyDurationMs, false);
            }
        }

        private void StartAnimation(IntPtr targetHwnd, WindowSnapshot snap, Native.RECT iconRect, AnimationSlot slot, string presetId, int durationMs, bool hidTarget)
        {
            if (_cfg.SkipFullscreen &&
                WindowFilter.IsActiveD3DFullscreenForMonitor(targetHwnd, snap != null && snap.Meta != null ? snap.Meta.MonitorHandle : IntPtr.Zero, _cfg))
            {
                if (hidTarget) TempWindowHideGuard.Restore(targetHwnd);
                return;
            }

            IFrameRenderer renderer = AnimationRendererFactory.Create(slot, presetId);
            if (renderer == null)
            {
                if (hidTarget) TempWindowHideGuard.Restore(targetHwnd);
                return;
            }

            // Replace any existing animation running for the same HWND cleanly
            for (int i = _activeSessions.Count - 1; i >= 0; i--)
            {
                if (_activeSessions[i].TargetHwnd == targetHwnd)
                {
                    _activeSessions[i].Dispose();
                    _activeSessions.RemoveAt(i);
                }
            }

            ActiveOverlaySession sess = new ActiveOverlaySession
            {
                TargetHwnd = targetHwnd,
                Snapshot = snap,
                IconRect = iconRect,
                Renderer = renderer,
                Config = _cfg,
                DurationMs = durationMs,
                StartTimestamp = Stopwatch.GetTimestamp(),
                HidTargetWindow = hidTarget
            };

            if (!sess.Initialize(OverlayClassName))
            {
                sess.Dispose();
                return;
            }

            if (!_highResTimerActive)
            {
                Native.timeBeginPeriod(1);
                _highResTimerActive = true;
            }

                TempWindowHideGuard.SetAnimating(targetHwnd, hidTarget);
                _activeSessions.Add(sess);
        }

        private void StepAllAnimations()
        {
            long now = Stopwatch.GetTimestamp();
            for (int i = _activeSessions.Count - 1; i >= 0; i--)
            {
                ActiveOverlaySession sess = _activeSessions[i];
                bool done = true;
                try { done = sess.Step(now); } catch { done = true; }
                if (done)
                {
                    sess.Dispose();
                    _activeSessions.RemoveAt(i);
                }
            }

            if (_activeSessions.Count == 0 && _highResTimerActive)
            {
                Native.timeEndPeriod(1);
                _highResTimerActive = false;
                TempWindowHideGuard.SweepStale(650);
                Native.TrimWorkingSet();
            }
        }

        public static WindowSnapshot BuildSyntheticPreviewSnapshot(int w, int h, Native.RECT frameRect, Native.RECT monRect)
        {
            int[] px = new int[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Rounded corner alpha check (radius 10)
                    int cx = x < 10 ? 10 - x : (x >= w - 10 ? x - (w - 11) : 0);
                    int cy = y < 10 ? 10 - y : (y >= h - 10 ? y - (h - 11) : 0);
                    if (cx > 0 && cy > 0 && (cx * cx + cy * cy) > 100)
                    {
                        px[y * w + x] = 0;
                        continue;
                    }

                    uint r, g, b;
                    if (y < 40)
                    {
                        r = 32; g = 38; b = 52;
                        if (y >= 12 && y <= 24 && x >= w - 34 && x <= w - 18) { r = 232; g = 75; b = 85; }
                        else if (y >= 12 && y <= 24 && x >= w - 62 && x <= w - 46) { r = 220; g = 185; b = 70; }
                    }
                    else
                    {
                        double grad = (double)(y - 40) / Math.Max(1, h - 40);
                        r = (uint)(26 + grad * 14);
                        g = (uint)(30 + grad * 22);
                        b = (uint)(42 + grad * 38);
                        if (x >= 24 && x < w - 24 && y >= 64 && y < 120)
                        {
                            r = 45; g = 98; b = 175;
                        }
                        else if (x >= 24 && x < w - 24 && y >= 136 && y < h - 24)
                        {
                            r = 40; g = 46; b = 60;
                        }
                    }

                    if (x <= 1 || y <= 1 || x >= w - 2 || y >= h - 2)
                    {
                        r = 95; g = 140; b = 215;
                    }

                    px[y * w + x] = unchecked((int)(0xFF000000u | (r << 16) | (g << 8) | b));
                }
            }

            return new WindowSnapshot
            {
                Hwnd = IntPtr.Zero,
                Width = w,
                Height = h,
                PremulBgra = px,
                Meta = new WindowMeta
                {
                    ExeName = "PreviewApp.exe",
                    Title = "Animeta Demo Window",
                    FrameRect = frameRect,
                    MonitorRect = monRect,
                    WorkRect = monRect
                }
            };
        }

        private void PlayStandalonePreview(AnimationSlot slot)
        {
            Native.RECT mon = new Native.RECT { Left = 0, Top = 0, Right = 1920, Bottom = 1080 };
            IntPtr hMon = Native.MonitorFromWindow(Native.GetForegroundWindow(), Native.MONITOR_DEFAULTTONEAREST);
            if (hMon != IntPtr.Zero)
            {
                Native.MONITORINFO mi = new Native.MONITORINFO();
                mi.cbSize = (uint)Marshal.SizeOf(typeof(Native.MONITORINFO));
                if (Native.GetMonitorInfo(hMon, ref mi)) mon = mi.rcMonitor;
            }
            int w = 520;
            int h = 340;
            int left = mon.Left + (mon.Width - w) / 2;
            int top = mon.Top + (mon.Height - h) / 2 - 40;
            Native.RECT frame = new Native.RECT { Left = left, Top = top, Right = left + w, Bottom = top + h };
            Native.RECT icon = new Native.RECT
            {
                Left = mon.Left + mon.Width / 2 - 22,
                Top = mon.Bottom - 46,
                Right = mon.Left + mon.Width / 2 + 22,
                Bottom = mon.Bottom - 2
            };

            WindowSnapshot snap = BuildSyntheticPreviewSnapshot(w, h, frame, mon);
            string preset = slot == AnimationSlot.Open ? _cfg.OpenAnimation
                : (slot == AnimationSlot.Minimize ? _cfg.MinimizeAnimation
                : (slot == AnimationSlot.CloseTaskbar ? _cfg.CloseTaskbarAnimation : _cfg.CloseDestroyAnimation));
            int dur = slot == AnimationSlot.Open ? _cfg.OpenDurationMs
                : (slot == AnimationSlot.Minimize ? _cfg.MinimizeDurationMs
                : (slot == AnimationSlot.CloseTaskbar ? _cfg.CloseDurationMs : _cfg.DestroyDurationMs));
            StartAnimation(new IntPtr(-99), snap, icon, slot, preset, dur, false);
        }

        private void TryAutoCheckUpdateSilent()
        {
            // Non-blocking check only; preserves 0% idle CPU
            try
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string verPath = Path.Combine(exeDir, "..\\VERSION");
                if (!File.Exists(verPath)) return;
            }
            catch { }
        }
    }
}
