using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace WindowsTweaks.Manager
{
    internal static class Native
    {
        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        public const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint PROCESS_TERMINATE = 0x0001;
        public const uint SYNCHRONIZE = 0x00100000;
        public const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int val, int size);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [StructLayout(LayoutKind.Sequential)]
        public struct SECURITY_ATTRIBUTES
        {
            public int nLength;
            public IntPtr lpSecurityDescriptor;
            public int bInheritHandle;
        }

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(
            string StringSecurityDescriptor,
            uint StringSDRevision,
            out IntPtr SecurityDescriptor,
            out UIntPtr SecurityDescriptorSize);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern SafePipeHandle CreateNamedPipe(
            string lpName,
            uint dwOpenMode,
            uint dwPipeMode,
            uint nMaxInstances,
            uint nOutBufferSize,
            uint nInBufferSize,
            uint nDefaultTimeOut,
            ref SECURITY_ATTRIBUTES lpSecurityAttributes);

        [DllImport("kernel32.dll")]
        public static extern IntPtr LocalFree(IntPtr hMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool AttachConsole(uint dwProcessId);
    }

    internal static class WinTheme
    {
        public static bool IsDark { get; private set; }
        public static Color AccentColor { get; private set; }

        public static void Refresh(ResourceDictionary rd)
        {
            IsDark = DetectDarkTheme();
            AccentColor = DetectAccentColor();

            Color cardBg = IsDark ? Color.FromArgb(200, 44, 44, 48) : Color.FromArgb(230, 255, 255, 255);
            Color cardHover = IsDark ? Color.FromArgb(225, 54, 54, 60) : Color.FromArgb(250, 248, 249, 252);
            Color cardBorder = IsDark ? Color.FromArgb(95, 255, 255, 255) : Color.FromArgb(38, 0, 0, 0);
            Color fallbackBg = IsDark ? Color.FromRgb(28, 28, 32) : Color.FromRgb(243, 245, 249);
            Color textPrimary = IsDark ? Color.FromRgb(246, 246, 250) : Color.FromRgb(22, 24, 28);
            Color textMuted = IsDark ? Color.FromRgb(175, 178, 188) : Color.FromRgb(95, 102, 114);
            Color subtleBg = IsDark ? Color.FromArgb(90, 255, 255, 255) : Color.FromArgb(26, 0, 0, 0);
            Color subtleHover = IsDark ? Color.FromArgb(125, 255, 255, 255) : Color.FromArgb(44, 0, 0, 0);
            Color subtleBorder = IsDark ? Color.FromArgb(55, 255, 255, 255) : Color.FromArgb(48, 0, 0, 0);
            Color inputBg = IsDark ? Color.FromArgb(215, 34, 34, 38) : Color.FromRgb(255, 255, 255);

            Color accentLight = Color.FromRgb(
                (byte)Math.Min(255, AccentColor.R + 42),
                (byte)Math.Min(255, AccentColor.G + 42),
                (byte)Math.Min(255, AccentColor.B + 42));
            Color useAccent = IsDark ? accentLight : AccentColor;
            double lum = (0.299 * useAccent.R + 0.587 * useAccent.G + 0.114 * useAccent.B) / 255.0;
            Color accentFg = lum > 0.62 ? Colors.Black : Colors.White;

            rd["CardBg"] = new SolidColorBrush(cardBg);
            rd["CardHoverBg"] = new SolidColorBrush(cardHover);
            rd["CardBorder"] = new SolidColorBrush(cardBorder);
            rd["FallbackBg"] = new SolidColorBrush(fallbackBg);
            rd["TextPrimary"] = new SolidColorBrush(textPrimary);
            rd["TextMuted"] = new SolidColorBrush(textMuted);
            rd["SubtleBg"] = new SolidColorBrush(subtleBg);
            rd["SubtleHoverBg"] = new SolidColorBrush(subtleHover);
            rd["SubtleBorder"] = new SolidColorBrush(subtleBorder);
            rd["InputBg"] = new SolidColorBrush(inputBg);
            rd["AccentBrush"] = new SolidColorBrush(useAccent);
            rd["AccentFg"] = new SolidColorBrush(accentFg);
            rd["SuccessBrush"] = new SolidColorBrush(IsDark ? Color.FromRgb(88, 214, 141) : Color.FromRgb(16, 124, 65));
            rd["AdminBrush"] = new SolidColorBrush(IsDark ? Color.FromRgb(255, 200, 96) : Color.FromRgb(168, 96, 0));
            rd["AdminBg"] = new SolidColorBrush(IsDark ? Color.FromArgb(46, 255, 190, 70) : Color.FromArgb(30, 185, 105, 0));
            rd["OffDot"] = new SolidColorBrush(IsDark ? Color.FromRgb(120, 122, 132) : Color.FromRgb(160, 164, 174));
        }

        public static void ApplyMicaBackdrop(Window win, FrameworkElement root)
        {
            IntPtr hwnd = new WindowInteropHelper(win).Handle;
            if (hwnd == IntPtr.Zero) return;
            int dark = IsDark ? 1 : 0;
            Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, 4);

            int mica = 2; // DWMSBT_MAINWINDOW
            if (Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_SYSTEMBACKDROP_TYPE, ref mica, 4) == 0)
            {
                win.Background = Brushes.Transparent;
                if (root is Panel) ((Panel)root).Background = Brushes.Transparent;
                else if (root is Control) ((Control)root).Background = Brushes.Transparent;
                HwndSource hs = HwndSource.FromHwnd(hwnd);
                if (hs != null && hs.CompositionTarget != null) hs.CompositionTarget.BackgroundColor = Colors.Transparent;
            }
            else
            {
                win.SetResourceReference(Control.BackgroundProperty, "FallbackBg");
            }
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

        private static Color DetectAccentColor()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM", false))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("AccentColor");
                        if (v != null)
                        {
                            uint abgr = unchecked((uint)Convert.ToInt32(v));
                            return Color.FromRgb((byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
                        }
                    }
                }
            }
            catch { }
            return Color.FromRgb(0, 120, 212);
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
                "        <Grid Width='46' Height='24' Background='Transparent'>" +
                "          <Border x:Name='Track' CornerRadius='12' BorderThickness='1' Background='{DynamicResource SubtleBg}' BorderBrush='{DynamicResource TextMuted}'/>" +
                "          <Ellipse x:Name='Thumb' Width='14' Height='14' HorizontalAlignment='Left' VerticalAlignment='Center' Margin='5,0,0,0' Fill='{DynamicResource TextPrimary}'/>" +
                "        </Grid>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsChecked' Value='True'>" +
                "            <Setter TargetName='Track' Property='Background' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Track' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Thumb' Property='HorizontalAlignment' Value='Right'/>" +
                "            <Setter TargetName='Thumb' Property='Margin' Value='0,0,5,0'/>" +
                "            <Setter TargetName='Thumb' Property='Fill' Value='{DynamicResource AccentFg}'/>" +
                "          </Trigger>" +
                "          <Trigger Property='IsEnabled' Value='False'>" +
                "            <Setter TargetName='Track' Property='Opacity' Value='0.5'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        public static Style CreateButtonStyle(bool primary)
        {
            string bg = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource SubtleBg}";
            string fg = primary ? "{DynamicResource AccentFg}" : "{DynamicResource TextPrimary}";
            string bd = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource SubtleBorder}";
            string hoverBg = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource SubtleHoverBg}";
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Foreground' Value='" + fg + "'/>" +
                "  <Setter Property='Background' Value='" + bg + "'/>" +
                "  <Setter Property='BorderBrush' Value='" + bd + "'/>" +
                "  <Setter Property='Padding' Value='12,6'/>" +
                "  <Setter Property='FontSize' Value='12.5'/>" +
                "  <Setter Property='FontWeight' Value='SemiBold'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' CornerRadius='6' BorderThickness='1' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' Padding='{TemplateBinding Padding}'>" +
                "          <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsMouseOver' Value='True'>" +
                "            <Setter TargetName='Bd' Property='Background' Value='" + hoverBg + "'/>" +
                (primary ? "            <Setter TargetName='Bd' Property='Opacity' Value='0.9'/>" : "") +
                "          </Trigger>" +
                "          <Trigger Property='IsPressed' Value='True'>" +
                "            <Setter TargetName='Bd' Property='Opacity' Value='0.78'/>" +
                "          </Trigger>" +
                "          <Trigger Property='IsEnabled' Value='False'>" +
                "            <Setter TargetName='Bd' Property='Opacity' Value='0.45'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
        }

        public static Style CreateComboStyle()
        {
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ComboBox'>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource SubtleBorder}'/>" +
                "  <Setter Property='BorderThickness' Value='1'/>" +
                "  <Setter Property='Padding' Value='10,5'/>" +
                "  <Setter Property='MinWidth' Value='140'/>" +
                "  <Setter Property='FontSize' Value='12.5'/>" +
                "</Style>");
        }
    }

    internal static class AnimeAssets
    {
        public static BitmapSource LoadPng(string resourceName, string fileName, bool cropUpperPortrait)
        {
            BitmapImage raw = LoadBitmapImage(resourceName, fileName);
            if (raw == null) return null;
            if (!cropUpperPortrait || raw.PixelHeight <= (int)(raw.PixelWidth * 1.35))
            {
                return raw;
            }
            try
            {
                int cropW = raw.PixelWidth;
                int cropH = Math.Min(raw.PixelHeight, (int)(raw.PixelWidth * 1.15));
                CroppedBitmap cb = new CroppedBitmap(raw, new Int32Rect(0, 0, cropW, cropH));
                cb.Freeze();
                return cb;
            }
            catch
            {
                return raw;
            }
        }

        private static BitmapImage LoadBitmapImage(string resourceName, string fileName)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(resourceName))
                {
                    if (s != null) return FromStream(s);
                }
            }
            catch { }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new string[]
            {
                System.IO.Path.Combine(baseDir, "assets\\anime\\" + fileName),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, "..\\assets\\anime\\" + fileName)),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, "..\\..\\..\\assets\\anime\\" + fileName))
            };
            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    try
                    {
                        using (FileStream fs = File.OpenRead(candidates[i]))
                        {
                            return FromStream(fs);
                        }
                    }
                    catch { }
                }
            }
            return null;
        }

        private static BitmapImage FromStream(Stream s)
        {
            MemoryStream ms = new MemoryStream();
            s.CopyTo(ms);
            ms.Position = 0;
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.StreamSource = ms;
            bi.EndInit();
            bi.Freeze();
            return bi;
        }
    }

    internal sealed class TweakSpec
    {
        public string Id;
        public string DisplayName;
        public string Description;
        public string CharacterName;
        public string ResourceId;
        public string AssetFile;
        public bool CropPortrait;

        public string ExePath;
        public string UiExePath;
        public string ScriptPath;
        public string ConfigPath;
        public string ProcName;
        public string UiProcName;
        public string MutexName;
        public string StopEventName;
        public string TaskName;
    }

    internal static class TweakCatalog
    {
        public static string ResolveInstallRoot()
        {
            string cur = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
            for (int depth = 0; depth < 4; depth++)
            {
                string parent = System.IO.Path.GetDirectoryName(cur);
                if (string.IsNullOrEmpty(parent)) break;
                if (depth == 0 && (Directory.Exists(System.IO.Path.Combine(parent, "scripts")) ||
                                   Directory.Exists(System.IO.Path.Combine(parent, "config")) ||
                                   File.Exists(System.IO.Path.Combine(parent, "VERSION"))))
                {
                    return parent;
                }
                if (Directory.Exists(System.IO.Path.Combine(parent, "tweaks")) &&
                    File.Exists(System.IO.Path.Combine(parent, "install.ps1")))
                {
                    return parent;
                }
                cur = parent;
            }
            string local = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "windows-tweaks");
            return local;
        }

        public static List<TweakSpec> BuildAll(string rootDir)
        {
            bool isRepo = Directory.Exists(System.IO.Path.Combine(rootDir, "tweaks"));
            string appsDir = System.IO.Path.Combine(rootDir, "apps");
            string scriptsDir = System.IO.Path.Combine(rootDir, "scripts");
            string cfgDir = System.IO.Path.Combine(rootDir, "config");

            List<TweakSpec> list = new List<TweakSpec>();

            list.Add(new TweakSpec
            {
                Id = "workspace",
                DisplayName = "Workspace",
                Description = "Linux-style Win+1..9 virtual desktops, swipe transitions & drag-follow.",
                CharacterName = "Aqua Hoshino",
                ResourceId = "OshiNoKo.aqua.png",
                AssetFile = "aqua.png",
                CropPortrait = true,
                ExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\workspace\\bin\\workspace.exe") : System.IO.Path.Combine(appsDir, "workspace.exe"),
                UiExePath = "",
                ScriptPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\workspace\\workspace.ps1") : System.IO.Path.Combine(scriptsDir, "workspace.ps1"),
                ConfigPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\workspace\\workspace.ini") : System.IO.Path.Combine(cfgDir, "workspace.ini"),
                ProcName = "workspace",
                UiProcName = "",
                MutexName = "Local\\KarioWorkspaceDaemon",
                StopEventName = "Local\\KarioWorkspaceStop",
                TaskName = "WindowsTweaksWorkspace"
            });

            list.Add(new TweakSpec
            {
                Id = "shortcuts",
                DisplayName = "Shortcuts",
                Description = "Custom hotkeys & 55 Windows shortcut remaps in Windows 11 Settings UI.",
                CharacterName = "Akane Kurokawa",
                ResourceId = "OshiNoKo.akane.png",
                AssetFile = "akane.png",
                CropPortrait = true,
                ExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\shortcuts\\bin\\shortcuts.exe") : System.IO.Path.Combine(appsDir, "shortcuts.exe"),
                UiExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\shortcuts\\bin\\shortcuts-ui.exe") : System.IO.Path.Combine(appsDir, "shortcuts-ui.exe"),
                ScriptPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\shortcuts\\shortcuts.ps1") : System.IO.Path.Combine(scriptsDir, "shortcuts.ps1"),
                ConfigPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\shortcuts\\config\\shortcuts.json") : System.IO.Path.Combine(cfgDir, "shortcuts.json"),
                ProcName = "shortcuts",
                UiProcName = "shortcuts-ui",
                MutexName = "Local\\WindowsTweaksShortcutsDaemon",
                StopEventName = "Local\\WindowsTweaksShortcutsStop",
                TaskName = "WindowsTweaksShortcuts"
            });

            list.Add(new TweakSpec
            {
                Id = "launcher",
                DisplayName = "COSMIC Launcher",
                Description = "Replaces Win-key Start menu with app/window search, Ctrl+1..9 & widgets.",
                CharacterName = "MEM-cho",
                ResourceId = "OshiNoKo.memcho.png",
                AssetFile = "memcho.png",
                CropPortrait = true,
                ExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\launcher\\bin\\launcher.exe") : System.IO.Path.Combine(appsDir, "launcher.exe"),
                UiExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\launcher\\bin\\launcher.exe") : System.IO.Path.Combine(appsDir, "launcher.exe"),
                ScriptPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\launcher\\launcher.ps1") : System.IO.Path.Combine(scriptsDir, "launcher.ps1"),
                ConfigPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\launcher\\launcher.json") : System.IO.Path.Combine(cfgDir, "launcher.json"),
                ProcName = "launcher",
                UiProcName = "",
                MutexName = "Local\\WindowsTweaksLauncherDaemon",
                StopEventName = "Local\\WindowsTweaksLauncherStop",
                TaskName = "WindowsTweaksLauncher"
            });

            list.Add(new TweakSpec
            {
                Id = "animeta",
                DisplayName = "Animeta",
                Description = "Linux Genie open/minimize animations, taskbar close & Kinetic Shred.",
                CharacterName = "Ai Hoshino",
                ResourceId = "OshiNoKo.ai.png",
                AssetFile = "ai.png",
                CropPortrait = true,
                ExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\animeta\\bin\\animeta.exe") : System.IO.Path.Combine(appsDir, "animeta.exe"),
                UiExePath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\animeta\\bin\\animeta.exe") : System.IO.Path.Combine(appsDir, "animeta.exe"),
                ScriptPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\animeta\\animeta.ps1") : System.IO.Path.Combine(scriptsDir, "animeta.ps1"),
                ConfigPath = isRepo ? System.IO.Path.Combine(rootDir, "tweaks\\animeta\\config\\animeta.json") : System.IO.Path.Combine(cfgDir, "animeta.json"),
                ProcName = "animeta",
                UiProcName = "",
                MutexName = "Local\\KarioAnimetaDaemon",
                StopEventName = "Local\\KarioAnimetaStop",
                TaskName = "WindowsTweaksAnimeta"
            });

            return list;
        }
    }

    internal static class TweakController
    {
        public static bool IsAdministrator()
        {
            try
            {
                using (WindowsIdentity id = WindowsIdentity.GetCurrent())
                {
                    return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch { return false; }
        }

        public static bool IsTweakRunning(TweakSpec s)
        {
            try
            {
                using (Mutex m = Mutex.OpenExisting(s.MutexName))
                {
                    if (m != null) return true;
                }
            }
            catch (WaitHandleCannotBeOpenedException) { }
            catch (UnauthorizedAccessException) { return true; }
            catch { }

            try
            {
                Process[] ps = Process.GetProcessesByName(s.ProcName);
                if (ps.Length > 0) return true;
            }
            catch { }
            return false;
        }

        public static bool IsProcessRunningElevated(string procName)
        {
            if (IsAdministrator()) return false;
            try
            {
                Process[] ps = Process.GetProcessesByName(procName);
                for (int i = 0; i < ps.Length; i++)
                {
                    IntPtr h = Native.OpenProcess(Native.PROCESS_TERMINATE | Native.SYNCHRONIZE, false, (uint)ps[i].Id);
                    if (h == IntPtr.Zero)
                    {
                        if (Marshal.GetLastWin32Error() == 5) return true;
                    }
                    else
                    {
                        Native.CloseHandle(h);
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool IsAdminTaskConfigured(string taskName)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Query /TN \"" + taskName + "\" /XML",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (Process p = Process.Start(psi))
                {
                    string xml = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(3000);
                    return p.ExitCode == 0 && xml.IndexOf("HighestAvailable", StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        public static bool ReadConfigRunElevated(TweakSpec s)
        {
            try
            {
                if (string.IsNullOrEmpty(s.ConfigPath) || !File.Exists(s.ConfigPath)) return false;
                if (!s.ConfigPath.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) return false;
                string raw = File.ReadAllText(s.ConfigPath, Encoding.UTF8);
                return Regex.IsMatch(raw, @"""runElevated""\s*:\s*true\b", RegexOptions.IgnoreCase);
            }
            catch { return false; }
        }

        public static bool HasAdminSettingEnabled(TweakSpec s)
        {
            if (ReadConfigRunElevated(s)) return true;
            if (IsAdminTaskConfigured(s.TaskName)) return true;
            return false;
        }

        public static bool NeedsAdminToToggle(TweakSpec s, bool wantOn)
        {
            if (IsAdministrator()) return false;
            if (HasAdminSettingEnabled(s)) return true;
            if (!wantOn && IsProcessRunningElevated(s.ProcName)) return true;
            return false;
        }

        public static void EnsureEnabledInConfig(TweakSpec s)
        {
            try
            {
                if (string.IsNullOrEmpty(s.ConfigPath) || !File.Exists(s.ConfigPath)) return;
                if (s.Id == "animeta")
                {
                    string raw = File.ReadAllText(s.ConfigPath, Encoding.UTF8);
                    string next = Regex.Replace(raw, @"(""enabled""\s*:\s*)false\b", "${1}true", RegexOptions.IgnoreCase);
                    if (!string.Equals(raw, next, StringComparison.Ordinal))
                        File.WriteAllText(s.ConfigPath, next, Encoding.UTF8);
                }
                else if (s.Id == "launcher")
                {
                    string raw = File.ReadAllText(s.ConfigPath, Encoding.UTF8);
                    string next = Regex.Replace(raw, @"(""replaceStartMenu""\s*:\s*)false\b", "${1}true", RegexOptions.IgnoreCase);
                    if (!string.Equals(raw, next, StringComparison.Ordinal))
                        File.WriteAllText(s.ConfigPath, next, Encoding.UTF8);
                }
            }
            catch { }
        }

        public static string StartTweakLocal(TweakSpec s)
        {
            if (!File.Exists(s.ExePath))
            {
                if (File.Exists(s.ScriptPath))
                {
                    ProcessStartInfo bPsi = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + s.ScriptPath + "\" build",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using (Process bp = Process.Start(bPsi)) { if (bp != null) bp.WaitForExit(15000); }
                }
                if (!File.Exists(s.ExePath))
                    return "Executable missing: " + s.ExePath;
            }

            if (IsTweakRunning(s)) return null;

            EnsureEnabledInConfig(s);

            if (IsAdminTaskConfigured(s.TaskName))
            {
                ProcessStartInfo tPsi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/Run /TN \"" + s.TaskName + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using (Process tp = Process.Start(tPsi))
                {
                    if (tp != null) tp.WaitForExit(5000);
                }
            }
            else
            {
                string dir = System.IO.Path.GetDirectoryName(s.ConfigPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = s.ExePath,
                    Arguments = string.IsNullOrEmpty(s.ConfigPath) ? "--daemon" : "--daemon \"" + s.ConfigPath + "\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                Process.Start(psi);
            }

            for (int i = 0; i < 30; i++)
            {
                if (IsTweakRunning(s)) return null;
                Thread.Sleep(60);
            }
            return null;
        }

        public static string StopTweakLocal(TweakSpec s)
        {
            if (s.Id == "animeta" && File.Exists(s.ExePath))
            {
                try
                {
                    ProcessStartInfo rPsi = new ProcessStartInfo
                    {
                        FileName = s.ExePath,
                        Arguments = "--restore-system",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using (Process rp = Process.Start(rPsi)) { if (rp != null) rp.WaitForExit(3000); }
                }
                catch { }
            }

            if (!string.IsNullOrEmpty(s.StopEventName))
            {
                try
                {
                    using (EventWaitHandle ev = EventWaitHandle.OpenExisting(s.StopEventName))
                    {
                        ev.Set();
                    }
                }
                catch { }
            }

            for (int i = 0; i < 20; i++)
            {
                if (!IsTweakRunning(s)) return null;
                Thread.Sleep(50);
            }

            string[] pNames = string.IsNullOrEmpty(s.UiProcName)
                ? new string[] { s.ProcName }
                : new string[] { s.ProcName, s.UiProcName };
            for (int i = 0; i < pNames.Length; i++)
            {
                Process[] ps = new Process[0];
                try { ps = Process.GetProcessesByName(pNames[i]); } catch { }
                for (int j = 0; j < ps.Length; j++)
                {
                    try
                    {
                        ps[j].Kill();
                        ps[j].WaitForExit(1000);
                    }
                    catch (Exception ex)
                    {
                        return ex.Message;
                    }
                }
            }
            return null;
        }
    }

    internal sealed class AdminBrokerClient : IDisposable
    {
        private Process _agentProc;
        private string _pipeName;

        public bool IsConnected
        {
            get { return _agentProc != null && !_agentProc.HasExited && !string.IsNullOrEmpty(_pipeName); }
        }

        public bool EnsureConnected(string rootDir)
        {
            if (IsConnected) return true;

            Dispose();
            int selfPid = Process.GetCurrentProcess().Id;
            string candidatePipe = "WTA_Admin_" + selfPid + "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            string selfExe = Process.GetCurrentProcess().MainModule.FileName;

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = selfExe,
                Arguments = "--admin-agent " + selfPid + " \"" + candidatePipe + "\" \"" + rootDir + "\"",
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            };

            try
            {
                _agentProc = Process.Start(psi);
            }
            catch
            {
                return false;
            }

            if (_agentProc == null) return false;
            _pipeName = candidatePipe;

            for (int i = 0; i < 60; i++)
            {
                if (_agentProc.HasExited)
                {
                    Dispose();
                    return false;
                }
                if (TryPing()) return true;
                Thread.Sleep(50);
            }

            Dispose();
            return false;
        }

        private bool TryPing()
        {
            string resp = SendCommand("PING", 400);
            return resp == "OK";
        }

        public string SendCommand(string command, int timeoutMs)
        {
            if (!IsConnected) return "ERR|Not connected";
            try
            {
                using (NamedPipeClientStream client = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut))
                {
                    client.Connect(timeoutMs);
                    UTF8Encoding utf8 = new UTF8Encoding(false);
                    byte[] payload = utf8.GetBytes(command + "\n");
                    client.Write(payload, 0, payload.Length);
                    client.Flush();

                    using (StreamReader sr = new StreamReader(client, utf8))
                    {
                        string line = sr.ReadLine();
                        return line ?? "ERR|No response";
                    }
                }
            }
            catch (Exception ex)
            {
                return "ERR|" + ex.Message;
            }
        }

        public void Dispose()
        {
            if (!string.IsNullOrEmpty(_pipeName) && _agentProc != null && !_agentProc.HasExited)
            {
                try { SendCommand("QUIT", 300); } catch { }
            }
            if (_agentProc != null)
            {
                try
                {
                    if (!_agentProc.HasExited)
                    {
                        if (!_agentProc.WaitForExit(800))
                        {
                            _agentProc.Kill();
                        }
                    }
                }
                catch { }
                _agentProc.Dispose();
                _agentProc = null;
            }
            _pipeName = null;
        }
    }

    internal static class AdminAgentServer
    {
        public static int Run(int parentPid, string pipeName, string rootDir)
        {
            List<TweakSpec> catalog = TweakCatalog.BuildAll(rootDir);
            Dictionary<string, TweakSpec> map = new Dictionary<string, TweakSpec>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < catalog.Count; i++) map[catalog[i].Id] = catalog[i];

            bool stopping = false;

            Thread parentWatch = new Thread(delegate()
            {
                try
                {
                    using (Process parent = Process.GetProcessById(parentPid))
                    {
                        parent.WaitForExit();
                    }
                }
                catch { }
                Environment.Exit(0);
            });
            parentWatch.IsBackground = true;
            parentWatch.Start();

            PipeSecurity ps = null;
            if (TweakController.IsAdministrator())
            {
                ps = new PipeSecurity();
                try
                {
                    SecurityIdentifier userSid = WindowsIdentity.GetCurrent().User;
                    ps.AddAccessRule(new PipeAccessRule(userSid, PipeAccessRights.FullControl, AccessControlType.Allow));
                }
                catch { }
            }

            while (!stopping)
            {
                try
                {
                    using (NamedPipeServerStream server = CreateAgentPipeServer(pipeName, ps))
                    {
                        server.WaitForConnection();
                        UTF8Encoding utf8 = new UTF8Encoding(false);
                        using (StreamReader sr = new StreamReader(server, utf8, false, 1024, true))
                        using (StreamWriter sw = new StreamWriter(server, utf8, 1024, true))
                        {
                            string line = sr.ReadLine();
                            string resp = "ERR|Empty";
                            if (!string.IsNullOrEmpty(line))
                            {
                                if (line == "PING")
                                {
                                    resp = "OK";
                                }
                                else if (line == "QUIT")
                                {
                                    resp = "OK";
                                    stopping = true;
                                }
                                else if (line.StartsWith("START|", StringComparison.Ordinal))
                                {
                                    string id = line.Substring(6).Trim();
                                    TweakSpec sp;
                                    if (map.TryGetValue(id, out sp))
                                    {
                                        string err = TweakController.StartTweakLocal(sp);
                                        resp = string.IsNullOrEmpty(err) ? "OK" : "ERR|" + err;
                                    }
                                    else resp = "ERR|Unknown tweak";
                                }
                                else if (line.StartsWith("STOP|", StringComparison.Ordinal))
                                {
                                    string id = line.Substring(5).Trim();
                                    TweakSpec sp;
                                    if (map.TryGetValue(id, out sp))
                                    {
                                        string err = TweakController.StopTweakLocal(sp);
                                        resp = string.IsNullOrEmpty(err) ? "OK" : "ERR|" + err;
                                    }
                                    else resp = "ERR|Unknown tweak";
                                }
                            }
                            sw.WriteLine(resp);
                            sw.Flush();
                            server.WaitForPipeDrain();
                        }
                    }
                }
                catch
                {
                    Thread.Sleep(50);
                }
            }
            return 0;
        }

        private static NamedPipeServerStream CreateAgentPipeServer(string pipeName, PipeSecurity fallbackSecurity)
        {
            if (TweakController.IsAdministrator())
            {
                try
                {
                    SecurityIdentifier userSid = WindowsIdentity.GetCurrent().User;
                    if (userSid != null)
                    {
                        // Grant user SID + Admins full access and stamp Medium Mandatory Label (NO_WRITE_UP)
                        // so Medium-IL Manager GUI can communicate over the elevated pipe without UAC repeats.
                        string sddl = "D:(A;;GA;;;" + userSid.Value + ")(A;;GA;;;BA)S:(ML;;NW;;;ME)";
                        IntPtr sd;
                        UIntPtr sz;
                        if (Native.ConvertStringSecurityDescriptorToSecurityDescriptor(sddl, 1, out sd, out sz))
                        {
                            try
                            {
                                Native.SECURITY_ATTRIBUTES sa = new Native.SECURITY_ATTRIBUTES
                                {
                                    nLength = Marshal.SizeOf(typeof(Native.SECURITY_ATTRIBUTES)),
                                    lpSecurityDescriptor = sd,
                                    bInheritHandle = 0
                                };
                                // PIPE_ACCESS_DUPLEX=3, PIPE_TYPE_BYTE|PIPE_READMODE_BYTE|PIPE_WAIT=0
                                SafePipeHandle h = Native.CreateNamedPipe(@"\\.\pipe\" + pipeName, 3, 0, 1, 4096, 4096, 0, ref sa);
                                if (!h.IsInvalid)
                                {
                                    return new NamedPipeServerStream(PipeDirection.InOut, false, false, h);
                                }
                                h.Dispose();
                            }
                            finally
                            {
                                Native.LocalFree(sd);
                            }
                        }
                    }
                }
                catch { }
            }

            if (fallbackSecurity != null)
            {
                return new NamedPipeServerStream(
                    pipeName,
                    PipeDirection.InOut,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.None,
                    4096,
                    4096,
                    fallbackSecurity);
            }

            return new NamedPipeServerStream(
                pipeName,
                PipeDirection.InOut,
                1,
                PipeTransmissionMode.Byte,
                PipeOptions.None);
        }
    }

    internal sealed class WorkspaceIniConfig
    {
        public bool Animate = true;
        public bool FollowOnMove = true;
        public bool DragFollow = true;
        public bool AltSilentMove = true;
        public bool AutoBackAndForth = false;
        public bool BacktickToggle = true;
        public bool PageScroll = true;
        public bool WheelScroll = true;
        public bool WrapAround = true;
        public string PruneEmpty = "auto";
        public bool FocusRestore = true;
        public bool NameWorkspaces = false;
        public int MaxWorkspaces = 9;

        public static WorkspaceIniConfig Load(string path)
        {
            WorkspaceIniConfig c = new WorkspaceIniConfig();
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return c;
            try
            {
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string ln = lines[i].Trim();
                    if (ln.Length == 0 || ln.StartsWith("#") || ln.StartsWith(";") || ln.StartsWith("[")) continue;
                    int eq = ln.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = ln.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = ln.Substring(eq + 1).Trim().ToLowerInvariant();
                    switch (k)
                    {
                        case "animate": c.Animate = (v == "true" || v == "1"); break;
                        case "follow_on_move": c.FollowOnMove = (v == "true" || v == "1"); break;
                        case "drag_follow": c.DragFollow = (v == "true" || v == "1"); break;
                        case "alt_silent_move": c.AltSilentMove = (v == "true" || v == "1"); break;
                        case "auto_back_and_forth": c.AutoBackAndForth = (v == "true" || v == "1"); break;
                        case "backtick_toggle": c.BacktickToggle = (v == "true" || v == "1"); break;
                        case "page_scroll": c.PageScroll = (v == "true" || v == "1"); break;
                        case "wheel_scroll": c.WheelScroll = (v == "true" || v == "1"); break;
                        case "wrap_around": c.WrapAround = (v == "true" || v == "1"); break;
                        case "prune_empty":
                            if (v == "auto" || v == "true" || v == "false") c.PruneEmpty = v;
                            break;
                        case "focus_restore": c.FocusRestore = (v == "true" || v == "1"); break;
                        case "name_workspaces": c.NameWorkspaces = (v == "true" || v == "1"); break;
                        case "max_workspaces":
                            int m;
                            if (int.TryParse(v, out m)) c.MaxWorkspaces = Math.Max(1, Math.Min(9, m));
                            break;
                    }
                }
            }
            catch { }
            return c;
        }

        public void Save(string path)
        {
            string dir = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Linux-style Virtual Workspace configuration for Windows");
            sb.AppendLine("# After editing, run: workspace reload");
            sb.AppendLine();
            sb.AppendLine("[behavior]");
            sb.AppendLine("animate = " + (Animate ? "true" : "false"));
            sb.AppendLine("follow_on_move = " + (FollowOnMove ? "true" : "false"));
            sb.AppendLine("drag_follow = " + (DragFollow ? "true" : "false"));
            sb.AppendLine("alt_silent_move = " + (AltSilentMove ? "true" : "false"));
            sb.AppendLine("auto_back_and_forth = " + (AutoBackAndForth ? "true" : "false"));
            sb.AppendLine("backtick_toggle = " + (BacktickToggle ? "true" : "false"));
            sb.AppendLine("page_scroll = " + (PageScroll ? "true" : "false"));
            sb.AppendLine("wheel_scroll = " + (WheelScroll ? "true" : "false"));
            sb.AppendLine("wrap_around = " + (WrapAround ? "true" : "false"));
            sb.AppendLine("prune_empty = " + PruneEmpty);
            sb.AppendLine("focus_restore = " + (FocusRestore ? "true" : "false"));
            sb.AppendLine("name_workspaces = " + (NameWorkspaces ? "true" : "false"));
            sb.AppendLine("max_workspaces = " + MaxWorkspaces);
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }
    }

    internal sealed class WorkspaceSettingsWindow : Window
    {
        private readonly TweakSpec _spec;
        private readonly WorkspaceIniConfig _cfg;
        private Grid _rootGrid;

        private CheckBox _animateChk, _followMoveChk, _dragFollowChk, _altSilentChk, _autoBackChk,
                         _backtickChk, _pageScrollChk, _wheelScrollChk, _wrapChk, _focusRestoreChk, _nameWsChk;
        private ComboBox _pruneCombo;
        private Slider _maxWsSlider;
        private TextBlock _maxWsText;

        public WorkspaceSettingsWindow(TweakSpec spec)
        {
            _spec = spec;
            _cfg = WorkspaceIniConfig.Load(spec.ConfigPath);

            Title = "Workspace Settings";
            Width = 560;
            Height = 620;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");

            BitmapSource icon = AnimeAssets.LoadPng(spec.ResourceId, spec.AssetFile, true);
            if (icon != null) Icon = icon;

            BuildUi(icon);
            SourceInitialized += delegate { WinTheme.ApplyMicaBackdrop(this, _rootGrid); };
        }

        private void BuildUi(BitmapSource aquaArt)
        {
            _rootGrid = new Grid { Margin = new Thickness(22, 16, 22, 16) };
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ScrollViewer sc = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
            sc.Content = stack;
            Grid.SetRow(sc, 0);
            _rootGrid.Children.Add(sc);

            Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBlock t = new TextBlock { Text = "Workspace Settings", FontSize = 22, FontWeight = FontWeights.SemiBold };
            t.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock sub = new TextBlock { Text = "Virtual desktop switching, swipe animations, focus & carry-drag behavior.", FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 12, 0) };
            sub.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            titleStack.Children.Add(t);
            titleStack.Children.Add(sub);
            Grid.SetColumn(titleStack, 0);
            hdr.Children.Add(titleStack);

            if (aquaArt != null)
            {
                Image charImg = new Image
                {
                    Source = aquaArt,
                    Width = 68,
                    Height = 76,
                    Stretch = Stretch.Uniform,
                    ToolTip = "Aqua Hoshino"
                };
                RenderOptions.SetBitmapScalingMode(charImg, BitmapScalingMode.HighQuality);
                Grid.SetColumn(charImg, 1);
                hdr.Children.Add(charImg);
            }
            stack.Children.Add(hdr);

            _animateChk = AddToggle(stack, "Slide animation on workspace switch", "Use Windows gallery-style horizontal swipe transition.", _cfg.Animate);
            _dragFollowChk = AddToggle(stack, "Carry dragged window across workspaces", "Keep holding the dragged titlebar while pressing Win+1..9 or Win+Scroll.", _cfg.DragFollow);
            _followMoveChk = AddToggle(stack, "Follow moved window (Win + Shift + 1..9)", "Switch to the target workspace after moving the focused window.", _cfg.FollowOnMove);
            _altSilentChk = AddToggle(stack, "Silent move (Win + Alt + 1..9)", "Move the focused window without switching your current workspace.", _cfg.AltSilentMove);
            _wheelScrollChk = AddToggle(stack, "Win + Mouse Wheel workspace scroll", "Scroll mouse wheel while holding Win to step left/right.", _cfg.WheelScroll);
            _pageScrollChk = AddToggle(stack, "Win + PageUp / PageDown workspace scroll", "Step between adjacent workspaces with PageUp / PageDown.", _cfg.PageScroll);
            _backtickChk = AddToggle(stack, "Win + ` back-and-forth toggle", "Toggle cleanly between current and previous workspace.", _cfg.BacktickToggle);
            _autoBackChk = AddToggle(stack, "Auto back-and-forth on Win + N", "Pressing the active workspace number toggles back to previous workspace.", _cfg.AutoBackAndForth);
            _wrapChk = AddToggle(stack, "Wrap around ends (1 <-> N)", "Stepping past first/last workspace wraps around.", _cfg.WrapAround);
            _focusRestoreChk = AddToggle(stack, "Restore focus to open windows on target desktop", "Skips minimized windows so they never pop open unexpectedly.", _cfg.FocusRestore);
            _nameWsChk = AddToggle(stack, "Auto-name new desktops (Workspace 1..9)", "Assigns Workspace N names to newly created desktops.", _cfg.NameWorkspaces);

            Border pruneCard = MakeCard();
            Grid pg = new Grid();
            pg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel pt = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            TextBlock pt1 = new TextBlock { Text = "Auto-prune empty trailing workspaces", FontSize = 13, FontWeight = FontWeights.SemiBold };
            pt1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock pt2 = new TextBlock { Text = "Removes unused empty desktops on leave.", FontSize = 11.5 };
            pt2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            pt.Children.Add(pt1); pt.Children.Add(pt2);
            _pruneCombo = new ComboBox { Style = WinTheme.CreateComboStyle(), VerticalAlignment = VerticalAlignment.Center };
            _pruneCombo.Items.Add(new ComboBoxItem { Content = "Auto (only created)", Tag = "auto" });
            _pruneCombo.Items.Add(new ComboBoxItem { Content = "Always prune trailing", Tag = "true" });
            _pruneCombo.Items.Add(new ComboBoxItem { Content = "Keep all desktops", Tag = "false" });
            _pruneCombo.SelectedIndex = _cfg.PruneEmpty == "true" ? 1 : (_cfg.PruneEmpty == "false" ? 2 : 0);
            Grid.SetColumn(pt, 0); Grid.SetColumn(_pruneCombo, 1);
            pg.Children.Add(pt); pg.Children.Add(_pruneCombo);
            pruneCard.Child = pg;
            stack.Children.Add(pruneCard);

            Border maxCard = MakeCard();
            Grid mg = new Grid();
            mg.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mg.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid mTop = new Grid();
            mTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            mTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock ml = new TextBlock { Text = "Maximum workspaces (Win + 1..N)", FontSize = 13, FontWeight = FontWeights.SemiBold };
            ml.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            _maxWsText = new TextBlock { Text = _cfg.MaxWorkspaces.ToString(), FontSize = 12.5 };
            _maxWsText.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            Grid.SetColumn(ml, 0); Grid.SetColumn(_maxWsText, 1);
            mTop.Children.Add(ml); mTop.Children.Add(_maxWsText);
            _maxWsSlider = new Slider { Minimum = 2, Maximum = 9, Value = _cfg.MaxWorkspaces, TickFrequency = 1, IsSnapToTickEnabled = true, Margin = new Thickness(0, 6, 0, 0) };
            _maxWsSlider.ValueChanged += delegate { _maxWsText.Text = ((int)Math.Round(_maxWsSlider.Value)).ToString(); };
            Grid.SetRow(mTop, 0); Grid.SetRow(_maxWsSlider, 1);
            mg.Children.Add(mTop); mg.Children.Add(_maxWsSlider);
            maxCard.Child = mg;
            stack.Children.Add(maxCard);

            Grid footer = new Grid { Margin = new Thickness(0, 12, 0, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Button saveBtn = new Button { Content = "Save & Reload", Style = WinTheme.CreateButtonStyle(true) };
            saveBtn.Click += delegate { SaveAndReload(); };
            Button closeBtn = new Button { Content = "Close", Style = WinTheme.CreateButtonStyle(false) };
            closeBtn.Click += delegate { Close(); };
            Grid.SetColumn(saveBtn, 1);
            Grid.SetColumn(closeBtn, 3);
            footer.Children.Add(saveBtn);
            footer.Children.Add(closeBtn);
            Grid.SetRow(footer, 1);
            _rootGrid.Children.Add(footer);

            Content = _rootGrid;
        }

        private Border MakeCard()
        {
            Border b = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(0, 0, 0, 8)
            };
            b.SetResourceReference(Border.BackgroundProperty, "CardBg");
            b.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            return b;
        }

        private CheckBox AddToggle(StackPanel parent, string title, string desc, bool val)
        {
            Border card = MakeCard();
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel st = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            TextBlock t1 = new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold };
            t1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock t2 = new TextBlock { Text = desc, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            t2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            st.Children.Add(t1); st.Children.Add(t2);
            CheckBox chk = new CheckBox { Style = WinTheme.CreateToggleStyle(), IsChecked = val, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(st, 0); Grid.SetColumn(chk, 1);
            g.Children.Add(st); g.Children.Add(chk);
            card.Child = g;
            parent.Children.Add(card);
            return chk;
        }

        private void SaveAndReload()
        {
            _cfg.Animate = _animateChk.IsChecked == true;
            _cfg.DragFollow = _dragFollowChk.IsChecked == true;
            _cfg.FollowOnMove = _followMoveChk.IsChecked == true;
            _cfg.AltSilentMove = _altSilentChk.IsChecked == true;
            _cfg.WheelScroll = _wheelScrollChk.IsChecked == true;
            _cfg.PageScroll = _pageScrollChk.IsChecked == true;
            _cfg.BacktickToggle = _backtickChk.IsChecked == true;
            _cfg.AutoBackAndForth = _autoBackChk.IsChecked == true;
            _cfg.WrapAround = _wrapChk.IsChecked == true;
            _cfg.FocusRestore = _focusRestoreChk.IsChecked == true;
            _cfg.NameWorkspaces = _nameWsChk.IsChecked == true;
            ComboBoxItem sel = _pruneCombo.SelectedItem as ComboBoxItem;
            _cfg.PruneEmpty = (sel != null && sel.Tag is string) ? (string)sel.Tag : "auto";
            _cfg.MaxWorkspaces = (int)Math.Round(_maxWsSlider.Value);
            _cfg.Save(_spec.ConfigPath);

            if (File.Exists(_spec.ExePath) && TweakController.IsTweakRunning(_spec))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = _spec.ExePath,
                        Arguments = "--reload",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    using (Process p = Process.Start(psi)) { if (p != null) p.WaitForExit(3000); }
                }
                catch { }
            }
            MessageBox.Show(this, "Workspace configuration saved and applied!", "Workspace Settings", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    internal sealed class ManagerCardWidgets
    {
        public TweakSpec Spec;
        public Border StatusDot;
        public TextBlock StatusText;
        public Border AdminBadge;
        public CheckBox Toggle;
        public Button SettingsBtn;
        public bool Busy;
    }

    internal sealed class ManagerWindow : Window
    {
        private readonly string _rootDir;
        private readonly List<TweakSpec> _specs;
        private readonly AdminBrokerClient _adminBroker = new AdminBrokerClient();
        private readonly Dictionary<string, ManagerCardWidgets> _cards = new Dictionary<string, ManagerCardWidgets>(StringComparer.OrdinalIgnoreCase);

        private Grid _rootGrid;
        private TextBlock _summaryTxt;
        private TextBlock _adminSessionTxt;
        private Border _adminPill;
        private DispatcherTimer _pollTimer;
        private bool _suppressToggle;
        private bool _shuttingDown;

        public ManagerWindow(string rootDir)
        {
            _rootDir = rootDir;
            _specs = TweakCatalog.BuildAll(rootDir);

            Title = "Windows Tweaks Manager";
            Width = 820;
            Height = 560;
            MinWidth = 740;
            MinHeight = 500;
            ResizeMode = ResizeMode.CanMinimize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");

            BitmapSource appIcon = AnimeAssets.LoadPng("OshiNoKo.ai-chibi.png", "ai-chibi.png", false);
            if (appIcon != null) Icon = appIcon;

            BuildUi(appIcon);

            SourceInitialized += delegate
            {
                WinTheme.ApplyMicaBackdrop(this, _rootGrid);
                SystemEvents.UserPreferenceChanged += OnThemeChanged;
            };
            Closing += delegate { ShutdownManagerCompletely(); };
            Closed += delegate { ShutdownManagerCompletely(); };

            _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
            _pollTimer.Tick += delegate { RefreshAllStatuses(); };
            _pollTimer.Start();

            RefreshAllStatuses();
        }

        private void OnThemeChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    WinTheme.Refresh(Application.Current.Resources);
                    WinTheme.ApplyMicaBackdrop(this, _rootGrid);
                }));
            }
        }

        private void BuildUi(BitmapSource headerMascot)
        {
            _rootGrid = new Grid { Margin = new Thickness(24, 18, 24, 16) };
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Header bar with Ai Hoshino chibi mascot + All On / All Off / Update controls
            Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            if (headerMascot != null)
            {
                Image mascot = new Image
                {
                    Source = headerMascot,
                    Width = 56,
                    Height = 68,
                    Stretch = Stretch.Uniform,
                    Margin = new Thickness(0, 0, 12, 0),
                    ToolTip = "Ai Hoshino — Windows Tweaks Manager"
                };
                RenderOptions.SetBitmapScalingMode(mascot, BitmapScalingMode.HighQuality);
                Grid.SetColumn(mascot, 0);
                hdr.Children.Add(mascot);
            }

            StackPanel titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBlock title = new TextBlock { Text = "Windows Tweaks Manager", FontSize = 24, FontWeight = FontWeights.SemiBold };
            title.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            _summaryTxt = new TextBlock { Text = "Checking active tweaks...", FontSize = 12.5, Margin = new Thickness(0, 2, 0, 0) };
            _summaryTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            titleStack.Children.Add(title);
            titleStack.Children.Add(_summaryTxt);
            Grid.SetColumn(titleStack, 1);
            hdr.Children.Add(titleStack);

            StackPanel topActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button allOnBtn = new Button { Content = "Enable All", Style = WinTheme.CreateButtonStyle(true), Margin = new Thickness(0, 0, 8, 0) };
            allOnBtn.Click += delegate { ToggleAll(true); };
            Button allOffBtn = new Button { Content = "Disable All", Style = WinTheme.CreateButtonStyle(false), Margin = new Thickness(0, 0, 8, 0) };
            allOffBtn.Click += delegate { ToggleAll(false); };
            Button updBtn = new Button { Content = "Update", Style = WinTheme.CreateButtonStyle(false) };
            updBtn.Click += delegate { LaunchUpdater(); };
            topActions.Children.Add(allOnBtn);
            topActions.Children.Add(allOffBtn);
            topActions.Children.Add(updBtn);
            Grid.SetColumn(topActions, 2);
            hdr.Children.Add(topActions);

            Grid.SetRow(hdr, 0);
            _rootGrid.Children.Add(hdr);

            // 2x2 Cards Grid
            Grid cardsGrid = new Grid();
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            cardsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(14) });
            cardsGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < _specs.Count; i++)
            {
                Border card = BuildTweakCard(_specs[i]);
                Grid.SetRow(card, (i / 2) * 2);
                Grid.SetColumn(card, (i % 2) * 2);
                cardsGrid.Children.Add(card);
            }

            Grid.SetRow(cardsGrid, 1);
            _rootGrid.Children.Add(cardsGrid);

            // Footer bar
            Grid footer = new Grid { Margin = new Thickness(0, 14, 0, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _adminPill = new Border
            {
                CornerRadius = new CornerRadius(5),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 5, 10, 5),
                VerticalAlignment = VerticalAlignment.Center
            };
            _adminPill.SetResourceReference(Border.BackgroundProperty, "CardBg");
            _adminPill.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            _adminSessionTxt = new TextBlock { FontSize = 11.5 };
            _adminSessionTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            _adminPill.Child = _adminSessionTxt;
            Grid.SetColumn(_adminPill, 0);
            footer.Children.Add(_adminPill);

            TextBlock exitHint = new TextBlock
            {
                Text = "Closing this window completely shuts down Manager.",
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 12, 0)
            };
            exitHint.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            Grid.SetColumn(exitHint, 1);
            footer.Children.Add(exitHint);

            StackPanel fBtns = new StackPanel { Orientation = Orientation.Horizontal };
            Button refreshBtn = new Button { Content = "Refresh", Style = WinTheme.CreateButtonStyle(false), Margin = new Thickness(0, 0, 8, 0) };
            refreshBtn.Click += delegate { RefreshAllStatuses(); };
            Button closeBtn = new Button { Content = "Close Manager", Style = WinTheme.CreateButtonStyle(false) };
            closeBtn.Click += delegate { Close(); };
            fBtns.Children.Add(refreshBtn);
            fBtns.Children.Add(closeBtn);
            Grid.SetColumn(fBtns, 2);
            footer.Children.Add(fBtns);

            Grid.SetRow(footer, 2);
            _rootGrid.Children.Add(footer);

            Content = _rootGrid;
        }

        private Border BuildTweakCard(TweakSpec spec)
        {
            Border card = new Border
            {
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(16, 14, 10, 14),
                ClipToBounds = true
            };
            card.SetResourceReference(Border.BackgroundProperty, "CardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(108) });

            // Left content
            Grid left = new Grid();
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock nameTxt = new TextBlock { Text = spec.DisplayName, FontSize = 16.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
            nameTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            titleRow.Children.Add(nameTxt);

            Border adminBadge = new Border
            {
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Collapsed
            };
            adminBadge.SetResourceReference(Border.BackgroundProperty, "AdminBg");
            TextBlock adminTxt = new TextBlock { Text = "Admin", FontSize = 10.5, FontWeight = FontWeights.SemiBold };
            adminTxt.SetResourceReference(TextBlock.ForegroundProperty, "AdminBrush");
            adminBadge.Child = adminTxt;
            titleRow.Children.Add(adminBadge);
            Grid.SetRow(titleRow, 0);
            left.Children.Add(titleRow);

            StackPanel statusRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 6) };
            Border dot = new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
            TextBlock statusTxt = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
            statusTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            statusRow.Children.Add(dot);
            statusRow.Children.Add(statusTxt);
            Grid.SetRow(statusRow, 1);
            left.Children.Add(statusRow);

            TextBlock descTxt = new TextBlock
            {
                Text = spec.Description,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 6, 10)
            };
            descTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            Grid.SetRow(descTxt, 2);
            left.Children.Add(descTxt);

            // Bottom action row: Toggle + Open Settings
            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Bottom };
            CheckBox toggle = new CheckBox { Style = WinTheme.CreateToggleStyle(), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            Button settingsBtn = new Button { Content = "Open Settings", Style = WinTheme.CreateButtonStyle(false), Padding = new Thickness(11, 5, 11, 5), FontSize = 12 };
            actions.Children.Add(toggle);
            actions.Children.Add(settingsBtn);
            Grid.SetRow(actions, 3);
            left.Children.Add(actions);

            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            // Right anime render portrait
            BitmapSource charImgSrc = AnimeAssets.LoadPng(spec.ResourceId, spec.AssetFile, spec.CropPortrait);
            if (charImgSrc != null)
            {
                Image charImg = new Image
                {
                    Source = charImgSrc,
                    Width = 104,
                    Height = 126,
                    Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Bottom,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(4, 0, -2, -6),
                    ToolTip = spec.CharacterName
                };
                RenderOptions.SetBitmapScalingMode(charImg, BitmapScalingMode.HighQuality);
                Grid.SetColumn(charImg, 1);
                g.Children.Add(charImg);
            }

            ManagerCardWidgets cw = new ManagerCardWidgets
            {
                Spec = spec,
                StatusDot = dot,
                StatusText = statusTxt,
                AdminBadge = adminBadge,
                Toggle = toggle,
                SettingsBtn = settingsBtn
            };
            _cards[spec.Id] = cw;

            toggle.Click += delegate { OnCardToggled(cw); };
            settingsBtn.Click += delegate { OpenTweakSettings(spec); };

            card.Child = g;
            return card;
        }

        private void RefreshAllStatuses()
        {
            if (_shuttingDown) return;
            _suppressToggle = true;
            int activeCount = 0;
            try
            {
                for (int i = 0; i < _specs.Count; i++)
                {
                    TweakSpec sp = _specs[i];
                    ManagerCardWidgets cw = _cards[sp.Id];
                    bool running = TweakController.IsTweakRunning(sp);
                    bool hasAdmin = TweakController.HasAdminSettingEnabled(sp) || TweakController.IsProcessRunningElevated(sp.ProcName);
                    if (running) activeCount++;

                    if (!cw.Busy)
                    {
                        cw.Toggle.IsChecked = running;
                    }
                    cw.AdminBadge.Visibility = hasAdmin ? Visibility.Visible : Visibility.Collapsed;
                    if (running)
                    {
                        cw.StatusDot.SetResourceReference(Border.BackgroundProperty, "SuccessBrush");
                        cw.StatusText.Text = hasAdmin ? "Running (Admin)" : "Running";
                    }
                    else
                    {
                        cw.StatusDot.SetResourceReference(Border.BackgroundProperty, "OffDot");
                        cw.StatusText.Text = "Stopped";
                    }
                }
            }
            finally
            {
                _suppressToggle = false;
            }

            _summaryTxt.Text = string.Format("{0} of {1} tweaks running \u00b7 One-click toggle & instant settings", activeCount, _specs.Count);

            if (TweakController.IsAdministrator())
            {
                _adminSessionTxt.Text = "Running as Administrator (no UAC prompts needed)";
                _adminSessionTxt.SetResourceReference(TextBlock.ForegroundProperty, "AdminBrush");
            }
            else if (_adminBroker.IsConnected)
            {
                _adminSessionTxt.Text = "Admin permission unlocked for next toggles (until closed)";
                _adminSessionTxt.SetResourceReference(TextBlock.ForegroundProperty, "SuccessBrush");
            }
            else
            {
                _adminSessionTxt.Text = "Standard mode \u00b7 Admin requested once if an Admin toggle is clicked";
                _adminSessionTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            }
        }

        private void OnCardToggled(ManagerCardWidgets cw)
        {
            if (_suppressToggle || cw.Busy) return;
            bool wantOn = cw.Toggle.IsChecked == true;
            ExecuteTogglesAsync(new List<TweakSpec> { cw.Spec }, wantOn);
        }

        private void ToggleAll(bool wantOn)
        {
            ExecuteTogglesAsync(_specs, wantOn);
        }

        private void ExecuteTogglesAsync(List<TweakSpec> targets, bool wantOn)
        {
            bool needAdmin = false;
            for (int i = 0; i < targets.Count; i++)
            {
                if (TweakController.NeedsAdminToToggle(targets[i], wantOn))
                {
                    needAdmin = true;
                    break;
                }
            }

            if (needAdmin && !_adminBroker.IsConnected)
            {
                if (!_adminBroker.EnsureConnected(_rootDir))
                {
                    RefreshAllStatuses();
                    MessageBox.Show(this,
                        "Administrator approval is required to toggle tweaks configured with Admin mode.",
                        "Administrator Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            for (int i = 0; i < targets.Count; i++)
            {
                ManagerCardWidgets cw = _cards[targets[i].Id];
                cw.Busy = true;
                cw.Toggle.IsEnabled = false;
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                List<string> errors = new List<string>();
                for (int i = 0; i < targets.Count; i++)
                {
                    TweakSpec sp = targets[i];
                    bool useAdmin = TweakController.NeedsAdminToToggle(sp, wantOn);
                    string err = null;
                    if (useAdmin && _adminBroker.IsConnected)
                    {
                        string cmd = (wantOn ? "START|" : "STOP|") + sp.Id;
                        string resp = _adminBroker.SendCommand(cmd, 15000);
                        if (!resp.StartsWith("OK", StringComparison.Ordinal))
                        {
                            err = sp.DisplayName + ": " + (resp.StartsWith("ERR|", StringComparison.Ordinal) ? resp.Substring(4) : resp);
                        }
                    }
                    else
                    {
                        err = wantOn ? TweakController.StartTweakLocal(sp) : TweakController.StopTweakLocal(sp);
                        if (!string.IsNullOrEmpty(err))
                        {
                            // Retry with admin broker if user-level control lacked permissions
                            bool okAdmin = false;
                            Dispatcher.Invoke(new Action(delegate { okAdmin = _adminBroker.EnsureConnected(_rootDir); }));
                            if (okAdmin)
                            {
                                string resp = _adminBroker.SendCommand((wantOn ? "START|" : "STOP|") + sp.Id, 15000);
                                if (resp.StartsWith("OK", StringComparison.Ordinal)) err = null;
                                else err = sp.DisplayName + ": " + resp;
                            }
                            else
                            {
                                err = sp.DisplayName + ": " + err;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(err)) errors.Add(err);
                }

                Dispatcher.BeginInvoke(new Action(delegate
                {
                    for (int i = 0; i < targets.Count; i++)
                    {
                        ManagerCardWidgets cw = _cards[targets[i].Id];
                        cw.Busy = false;
                        cw.Toggle.IsEnabled = true;
                    }
                    RefreshAllStatuses();
                    if (errors.Count > 0)
                    {
                        MessageBox.Show(this, string.Join("\n", errors.ToArray()), "Toggle Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            });
        }

        private void OpenTweakSettings(TweakSpec spec)
        {
            if (spec.Id == "workspace")
            {
                WorkspaceSettingsWindow wsWin = new WorkspaceSettingsWindow(spec);
                wsWin.Owner = this;
                wsWin.Show();
                wsWin.Activate();
                return;
            }

            if (spec.Id == "shortcuts")
            {
                if (File.Exists(spec.UiExePath))
                {
                    Process.Start(new ProcessStartInfo { FileName = spec.UiExePath, Arguments = "\"" + spec.ConfigPath + "\"", UseShellExecute = true });
                    return;
                }
                if (File.Exists(spec.ScriptPath))
                {
                    Process.Start(new ProcessStartInfo { FileName = "powershell.exe", Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + spec.ScriptPath + "\" gui", UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden });
                    return;
                }
            }

            if (spec.Id == "launcher")
            {
                if (File.Exists(spec.ExePath))
                {
                    Process.Start(new ProcessStartInfo { FileName = spec.ExePath, Arguments = "--settings \"" + spec.ConfigPath + "\"", UseShellExecute = true });
                    return;
                }
            }

            if (spec.Id == "animeta")
            {
                if (File.Exists(spec.ExePath))
                {
                    Process.Start(new ProcessStartInfo { FileName = spec.ExePath, Arguments = "--gui \"" + spec.ConfigPath + "\"", UseShellExecute = true });
                    return;
                }
            }

            if (File.Exists(spec.ScriptPath))
            {
                Process.Start(new ProcessStartInfo { FileName = "powershell.exe", Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + spec.ScriptPath + "\" gui", UseShellExecute = true, WindowStyle = ProcessWindowStyle.Hidden });
            }
            else
            {
                MessageBox.Show(this, "Could not locate settings executable or script for " + spec.DisplayName + ".", "Settings Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LaunchUpdater()
        {
            string updLocal = System.IO.Path.Combine(_rootDir, "scripts\\update.ps1");
            string updRepo = System.IO.Path.Combine(_rootDir, "update.ps1");
            string targetScript = File.Exists(updLocal) ? updLocal : (File.Exists(updRepo) ? updRepo : null);
            if (targetScript != null)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoExit -NoProfile -ExecutionPolicy Bypass -File \"" + targetScript + "\"",
                    UseShellExecute = true
                });
            }
            else
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoExit -NoProfile -ExecutionPolicy Bypass -Command \"irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1 | iex\"",
                    UseShellExecute = true
                });
            }
        }

        private void ShutdownManagerCompletely()
        {
            if (_shuttingDown) return;
            _shuttingDown = true;
            try { if (_pollTimer != null) _pollTimer.Stop(); } catch { }
            try { _adminBroker.Dispose(); } catch { }
            try { if (Application.Current != null) Application.Current.Shutdown(); } catch { }
            Environment.Exit(0);
        }
    }

    internal sealed class ManagerApp : Application
    {
        [STAThread]
        private static int Main(string[] args)
        {
            try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }

            if (args.Length >= 3 && args[0].Equals("--admin-agent", StringComparison.OrdinalIgnoreCase))
            {
                int parentPid;
                if (!int.TryParse(args[1], out parentPid)) return 2;
                string pipeName = args[2];
                string rootDir = args.Length > 3 ? args[3] : TweakCatalog.ResolveInstallRoot();
                return AdminAgentServer.Run(parentPid, pipeName, rootDir);
            }

            if (args.Length >= 1 && args[0].Equals("--status", StringComparison.OrdinalIgnoreCase))
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                string r = TweakCatalog.ResolveInstallRoot();
                List<TweakSpec> list = TweakCatalog.BuildAll(r);
                int runCount = 0;
                List<string> parts = new List<string>();
                for (int i = 0; i < list.Count; i++)
                {
                    bool up = TweakController.IsTweakRunning(list[i]);
                    if (up) runCount++;
                    parts.Add(list[i].Id + "=" + up);
                }
                Console.WriteLine(string.Format("tweaks={0};running={1};{2};root={3}",
                    list.Count, runCount, string.Join(";", parts.ToArray()), r));
                return 0;
            }

            bool createdNew;
            using (Mutex single = new Mutex(true, "Local\\WindowsTweaksManagerGui", out createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        Process self = Process.GetCurrentProcess();
                        Process[] ps = Process.GetProcessesByName(self.ProcessName);
                        for (int i = 0; i < ps.Length; i++)
                        {
                            if (ps[i].Id != self.Id && ps[i].MainWindowHandle != IntPtr.Zero)
                            {
                                Native.ShowWindow(ps[i].MainWindowHandle, 9);
                                Native.SetForegroundWindow(ps[i].MainWindowHandle);
                                break;
                            }
                        }
                    }
                    catch { }
                    return 0;
                }

                ManagerApp app = new ManagerApp();
                app.ShutdownMode = ShutdownMode.OnMainWindowClose;
                WinTheme.Refresh(app.Resources);
                string root = TweakCatalog.ResolveInstallRoot();

                if (args.Length >= 1 && args[0].Equals("--workspace-settings", StringComparison.OrdinalIgnoreCase))
                {
                    List<TweakSpec> specs = TweakCatalog.BuildAll(root);
                    WorkspaceSettingsWindow ws = new WorkspaceSettingsWindow(specs[0]);
                    ws.Closed += delegate { app.Shutdown(); Environment.Exit(0); };
                    return app.Run(ws);
                }

                ManagerWindow mw = new ManagerWindow(root);
                return app.Run(mw);
            }
        }
    }
}
