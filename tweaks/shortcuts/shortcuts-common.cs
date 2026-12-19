using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WindowsTweaks.Shortcuts
{
    public static class ShortcutActionType
    {
        public const string BuiltIn = "BuiltIn";
        public const string LaunchApp = "LaunchApp";
        public const string RunCommand = "RunCommand";
        public const string SendKeys = "SendKeys";
        public const string WindowAction = "WindowAction";
        public const string SystemAction = "SystemAction";
    }

    public sealed class ShortcutEntry
    {
        public string Id = "";
        public string Category = "Custom";
        public string Name = "";
        public string Description = "";
        public bool IsBuiltIn = false;
        public bool Protected = false;
        public string DefaultHotkey = "";
        public string Hotkey = "";
        public bool Enabled = true;
        public string ActionType = ShortcutActionType.LaunchApp;
        public string ActionValue = "";
        public string ActionArgs = "";
        public bool RunAsAdmin = false;
        public bool RunHidden = false;
        public bool SuppressOriginalOnRemap = true;

        public bool IsModifiedBuiltIn()
        {
            if (!IsBuiltIn) return false;
            if (!Enabled) return true;
            if (!string.Equals(HotkeyHelper.Normalize(Hotkey), HotkeyHelper.Normalize(DefaultHotkey), StringComparison.OrdinalIgnoreCase))
                return true;
            if (!string.Equals(ActionType, ShortcutActionType.BuiltIn, StringComparison.OrdinalIgnoreCase))
                return true;
            if (!string.Equals(HotkeyHelper.Normalize(ActionValue), HotkeyHelper.Normalize(DefaultHotkey), StringComparison.OrdinalIgnoreCase))
                return true;
            return false;
        }

        public ShortcutEntry Clone()
        {
            ShortcutEntry c = new ShortcutEntry();
            c.Id = Id;
            c.Category = Category;
            c.Name = Name;
            c.Description = Description;
            c.IsBuiltIn = IsBuiltIn;
            c.Protected = Protected;
            c.DefaultHotkey = DefaultHotkey;
            c.Hotkey = Hotkey;
            c.Enabled = Enabled;
            c.ActionType = ActionType;
            c.ActionValue = ActionValue;
            c.ActionArgs = ActionArgs;
            c.RunAsAdmin = RunAsAdmin;
            c.RunHidden = RunHidden;
            c.SuppressOriginalOnRemap = SuppressOriginalOnRemap;
            return c;
        }
    }

    public sealed class ParsedHotkey
    {
        public bool Win;
        public bool Ctrl;
        public bool Alt;
        public bool Shift;
        public uint VkCode;
        public string Normalized = "";

        public int KeyMask
        {
            get
            {
                int m = 0;
                if (Win) m |= 1;
                if (Ctrl) m |= 2;
                if (Alt) m |= 4;
                if (Shift) m |= 8;
                return (m << 16) | (int)(VkCode & 0xFFFF);
            }
        }

        public bool IsModifierOnly
        {
            get { return HotkeyHelper.IsModifierVk(VkCode); }
        }
    }

    public static class HotkeyHelper
    {
        private static readonly Dictionary<string, uint> NameToVk = new Dictionary<string, uint>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<uint, string> VkToName = new Dictionary<uint, string>();

        static HotkeyHelper()
        {
            for (uint c = 0x41; c <= 0x5A; c++)
            {
                AddMapping(((char)c).ToString(), c);
            }
            for (uint d = 0x30; d <= 0x39; d++)
            {
                AddMapping(((char)d).ToString(), d);
            }
            for (uint f = 1; f <= 24; f++)
            {
                AddMapping("F" + f, 0x6F + f);
            }
            for (uint n = 0; n <= 9; n++)
            {
                AddMapping("Numpad" + n, 0x60 + n);
            }

            AddMapping("Backspace", 0x08);
            AddMapping("Tab", 0x09);
            AddMapping("Enter", 0x0D);
            AddMapping("Pause", 0x13);
            AddMapping("CapsLock", 0x14);
            AddMapping("Esc", 0x1B);
            AddMapping("Space", 0x20);
            AddMapping("PageUp", 0x21);
            AddMapping("PageDown", 0x22);
            AddMapping("End", 0x23);
            AddMapping("Home", 0x24);
            AddMapping("Left", 0x25);
            AddMapping("Up", 0x26);
            AddMapping("Right", 0x27);
            AddMapping("Down", 0x28);
            AddMapping("PrtScn", 0x2C);
            AddMapping("Insert", 0x2D);
            AddMapping("Delete", 0x2E);
            AddMapping("Apps", 0x5D);
            AddMapping("NumMul", 0x6A);
            AddMapping("NumAdd", 0x6B);
            AddMapping("NumSub", 0x6D);
            AddMapping("NumDec", 0x6E);
            AddMapping("NumDiv", 0x6F);

            AddMapping("VolumeMute", 0xAD);
            AddMapping("VolumeDown", 0xAE);
            AddMapping("VolumeUp", 0xAF);
            AddMapping("MediaNext", 0xB0);
            AddMapping("MediaPrev", 0xB1);
            AddMapping("MediaStop", 0xB2);
            AddMapping("MediaPlayPause", 0xB3);

            AddMapping(";", 0xBA);
            AddMapping("+", 0xBB);
            AddMapping(",", 0xBC);
            AddMapping("-", 0xBD);
            AddMapping(".", 0xBE);
            AddMapping("/", 0xBF);
            AddMapping("`", 0xC0);
            AddMapping("[", 0xDB);
            AddMapping("\\", 0xDC);
            AddMapping("]", 0xDD);
            AddMapping("'", 0xDE);

            // Friendly aliases
            NameToVk["Return"] = 0x0D;
            NameToVk["Escape"] = 0x1B;
            NameToVk["Spacebar"] = 0x20;
            NameToVk["PgUp"] = 0x21;
            NameToVk["PgDn"] = 0x22;
            NameToVk["PrintScreen"] = 0x2C;
            NameToVk["Del"] = 0x2E;
            NameToVk["Ins"] = 0x2D;
            NameToVk["Back"] = 0x08;
            NameToVk["Plus"] = 0xBB;
            NameToVk["OemPlus"] = 0xBB;
            NameToVk["Equals"] = 0xBB;
            NameToVk["Minus"] = 0xBD;
            NameToVk["OemMinus"] = 0xBD;
            NameToVk["Comma"] = 0xBC;
            NameToVk["OemComma"] = 0xBC;
            NameToVk["Period"] = 0xBE;
            NameToVk["OemPeriod"] = 0xBE;
            NameToVk["Backtick"] = 0xC0;
            NameToVk["Tilde"] = 0xC0;
            NameToVk["Oem3"] = 0xC0;
            NameToVk["Semicolon"] = 0xBA;
            NameToVk["Slash"] = 0xBF;
        }

        private static void AddMapping(string name, uint vk)
        {
            NameToVk[name] = vk;
            if (!VkToName.ContainsKey(vk)) VkToName[vk] = name;
        }

        public static bool IsModifierVk(uint vk)
        {
            return vk == 0x10 || vk == 0x11 || vk == 0x12 ||
                   vk == 0x5B || vk == 0x5C ||
                   (vk >= 0xA0 && vk <= 0xA5);
        }

        public static bool IsExtendedVk(uint vk)
        {
            if (vk >= 0x21 && vk <= 0x28) return true; // PgUp..Down
            if (vk >= 0x2C && vk <= 0x2E) return true; // PrtScn, Ins, Del
            if (vk == 0x5B || vk == 0x5C || vk == 0x5D) return true; // LWin, RWin, Apps
            if (vk == 0x6F || vk == 0xA3 || vk == 0xA5) return true; // NumDiv, RCtrl, RAlt
            if (vk >= 0xAD && vk <= 0xB3) return true; // Media/Volume
            return false;
        }

        public static string VkToKeyName(uint vk)
        {
            string name;
            if (VkToName.TryGetValue(vk, out name)) return name;
            return string.Format("VK_{0:X2}", vk);
        }

        public static string Format(bool win, bool ctrl, bool alt, bool shift, uint vk)
        {
            if (vk == 0 || IsModifierVk(vk)) return "";
            List<string> parts = new List<string>();
            if (win) parts.Add("Win");
            if (ctrl) parts.Add("Ctrl");
            if (alt) parts.Add("Alt");
            if (shift) parts.Add("Shift");
            parts.Add(VkToKeyName(vk));
            return string.Join("+", parts.ToArray());
        }

        public static ParsedHotkey Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            bool win = false, ctrl = false, alt = false, shift = false;
            uint vk = 0;

            string[] tokens = text.Split('+');
            for (int i = 0; i < tokens.Length; i++)
            {
                string tok = tokens[i].Trim();
                if (tok.Length == 0)
                {
                    // Handles trailing "+" like "Win++" where "+" itself was split
                    if (i == tokens.Length - 1 && i > 0 && tokens[i - 1].Length == 0)
                    {
                        vk = 0xBB;
                    }
                    continue;
                }

                if (string.Equals(tok, "Win", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tok, "Super", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tok, "LWin", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tok, "RWin", StringComparison.OrdinalIgnoreCase))
                {
                    win = true;
                }
                else if (string.Equals(tok, "Ctrl", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(tok, "Control", StringComparison.OrdinalIgnoreCase))
                {
                    ctrl = true;
                }
                else if (string.Equals(tok, "Alt", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(tok, "Menu", StringComparison.OrdinalIgnoreCase))
                {
                    alt = true;
                }
                else if (string.Equals(tok, "Shift", StringComparison.OrdinalIgnoreCase))
                {
                    shift = true;
                }
                else
                {
                    uint parsedVk;
                    if (NameToVk.TryGetValue(tok, out parsedVk))
                    {
                        vk = parsedVk;
                    }
                    else if (tok.StartsWith("VK_", StringComparison.OrdinalIgnoreCase))
                    {
                        uint hex;
                        if (uint.TryParse(tok.Substring(3), System.Globalization.NumberStyles.HexNumber, null, out hex))
                        {
                            vk = hex;
                        }
                    }
                }
            }

            if (vk == 0 && text.EndsWith("++")) vk = 0xBB;
            if (vk == 0 || IsModifierVk(vk)) return null;

            ParsedHotkey p = new ParsedHotkey();
            p.Win = win;
            p.Ctrl = ctrl;
            p.Alt = alt;
            p.Shift = shift;
            p.VkCode = vk;
            p.Normalized = Format(win, ctrl, alt, shift, vk);
            return p;
        }

        public static string Normalize(string text)
        {
            ParsedHotkey p = Parse(text);
            return p != null ? p.Normalized : "";
        }

        public static string[] SplitKeycaps(string hotkey)
        {
            ParsedHotkey p = Parse(hotkey);
            if (p == null) return new string[0];
            List<string> list = new List<string>();
            if (p.Win) list.Add("Win");
            if (p.Ctrl) list.Add("Ctrl");
            if (p.Alt) list.Add("Alt");
            if (p.Shift) list.Add("Shift");
            list.Add(VkToKeyName(p.VkCode));
            return list.ToArray();
        }
    }

    public static class BuiltInCatalog
    {
        public static List<ShortcutEntry> CreateDefaults()
        {
            List<ShortcutEntry> list = new List<ShortcutEntry>();

            // System & Shell
            Add(list, "builtin.explorer", "System & Shell", "Open File Explorer", "Opens a new File Explorer window", "Win+E", false);
            Add(list, "builtin.settings", "System & Shell", "Open Windows Settings", "Launches the Windows Settings app", "Win+I", false);
            Add(list, "builtin.run", "System & Shell", "Open Run Dialog", "Opens the Run command prompt (Win+R)", "Win+R", false);
            Add(list, "builtin.search", "System & Shell", "Open Windows Search", "Opens Windows Search panel", "Win+S", false);
            Add(list, "builtin.search_q", "System & Shell", "Search (Alternate)", "Alternate Windows Search shortcut", "Win+Q", false);
            Add(list, "builtin.quicklink", "System & Shell", "Open Quick Link Menu", "Opens the Power User menu (Start right-click)", "Win+X", false);
            Add(list, "builtin.quicksettings", "System & Shell", "Open Quick Settings", "Opens Wi-Fi, Bluetooth, Volume, and Brightness", "Win+A", false);
            Add(list, "builtin.notifications", "System & Shell", "Notification Center & Calendar", "Opens Notification Center and Calendar flyout", "Win+N", false);
            Add(list, "builtin.clipboard", "System & Shell", "Clipboard History", "Opens the Windows Clipboard history picker", "Win+V", false);
            Add(list, "builtin.emoji", "System & Shell", "Emoji & Symbols Panel", "Opens the Emoji, GIF, and symbol picker", "Win+.", false);
            Add(list, "builtin.voicetyping", "System & Shell", "Voice Typing", "Launches Windows speech-to-text dictation", "Win+H", false);
            Add(list, "builtin.gamebar", "System & Shell", "Xbox Game Bar", "Opens the Xbox Game Bar overlay", "Win+G", false);
            Add(list, "builtin.widgets", "System & Shell", "Open Widgets Board", "Opens the Windows 11 Widgets board", "Win+W", false);
            Add(list, "builtin.copilot", "System & Shell", "Open Copilot", "Opens Copilot (or chat flyout on older builds)", "Win+C", false);
            Add(list, "builtin.feedback", "System & Shell", "Open Feedback Hub", "Launches Windows Feedback Hub", "Win+F", false);
            Add(list, "builtin.cast", "System & Shell", "Open Cast Flyout", "Opens wireless display / audio casting", "Win+K", false);
            Add(list, "builtin.project", "System & Shell", "Project Display Mode", "Switches PC screen / duplicate / extend modes", "Win+P", false);
            Add(list, "builtin.lock", "System & Shell", "Lock PC", "Locks your Windows session immediately", "Win+L", true);
            Add(list, "builtin.taskmgr", "System & Shell", "Open Task Manager", "Opens Windows Task Manager directly", "Ctrl+Shift+Esc", false);

            // Window Management & Snap
            Add(list, "builtin.alttab", "Window Management", "Switch Open Apps", "Cycles through open windows (Alt+Tab)", "Alt+Tab", true);
            Add(list, "builtin.altf4", "Window Management", "Close Active Window", "Closes the currently focused application window", "Alt+F4", false);
            Add(list, "builtin.altspace", "Window Management", "Window System Menu", "Opens Restore/Move/Size/Close menu for active window", "Alt+Space", false);
            Add(list, "builtin.showdesktop", "Window Management", "Show or Hide Desktop", "Toggles minimizing all windows to reveal desktop", "Win+D", false);
            Add(list, "builtin.minimizeall", "Window Management", "Minimize All Windows", "Minimizes every open application window", "Win+M", false);
            Add(list, "builtin.restoreall", "Window Management", "Restore Minimized Windows", "Restores windows minimized with Win+M", "Win+Shift+M", false);
            Add(list, "builtin.peekdesktop", "Window Management", "Peek at Desktop", "Temporarily makes windows transparent to view desktop", "Win+,", false);
            Add(list, "builtin.maximize", "Window Management", "Maximize Active Window", "Maximizes or restores upward", "Win+Up", false);
            Add(list, "builtin.minimize", "Window Management", "Minimize / Restore Window", "Restores maximized window or minimizes it", "Win+Down", false);
            Add(list, "builtin.snapleft", "Window Management", "Snap Window Left", "Snaps active window to the left half of screen", "Win+Left", false);
            Add(list, "builtin.snapright", "Window Management", "Snap Window Right", "Snaps active window to the right half of screen", "Win+Right", false);
            Add(list, "builtin.snaplayouts", "Window Management", "Open Snap Layouts", "Opens Windows 11 Snap Layouts picker", "Win+Z", false);
            Add(list, "builtin.monleft", "Window Management", "Move Window to Left Monitor", "Moves active window to the display on the left", "Win+Shift+Left", false);
            Add(list, "builtin.monright", "Window Management", "Move Window to Right Monitor", "Moves active window to the display on the right", "Win+Shift+Right", false);
            Add(list, "builtin.minothers", "Window Management", "Minimize Inactive Windows", "Minimizes all windows except the active window", "Win+Home", false);

            // Virtual Desktops
            Add(list, "builtin.taskview", "Virtual Desktops", "Open Task View", "Shows all open windows and virtual desktops", "Win+Tab", false);
            Add(list, "builtin.vdnew", "Virtual Desktops", "New Virtual Desktop", "Creates a new virtual desktop and switches to it", "Win+Ctrl+D", false);
            Add(list, "builtin.vdleft", "Virtual Desktops", "Previous Virtual Desktop", "Switches to the virtual desktop on the left", "Win+Ctrl+Left", false);
            Add(list, "builtin.vdright", "Virtual Desktops", "Next Virtual Desktop", "Switches to the virtual desktop on the right", "Win+Ctrl+Right", false);
            Add(list, "builtin.vdclose", "Virtual Desktops", "Close Current Virtual Desktop", "Closes the current virtual desktop", "Win+Ctrl+F4", false);

            // Capture & Accessibility
            Add(list, "builtin.snip", "Capture & Access", "Snipping Tool Capture", "Opens screen snipping overlay", "Win+Shift+S", false);
            Add(list, "builtin.prtscn", "Capture & Access", "Save Full Screenshot", "Saves full-screen capture to Pictures\\Screenshots", "Win+PrtScn", false);
            Add(list, "builtin.record", "Capture & Access", "Record Screen (Game Bar)", "Starts or stops Game Bar screen recording", "Win+Alt+R", false);
            Add(list, "builtin.magnifier", "Capture & Access", "Magnifier Zoom In", "Opens Magnifier and zooms in", "Win++", false);
            Add(list, "builtin.narrator", "Capture & Access", "Toggle Narrator", "Starts or stops Windows Narrator", "Win+Ctrl+Enter", false);
            Add(list, "builtin.colorfilter", "Capture & Access", "Toggle Color Filters", "Toggles Windows accessibility color filters", "Win+Ctrl+C", false);

            // Taskbar
            Add(list, "builtin.tbcycle", "Taskbar", "Cycle Taskbar Apps", "Moves focus across pinned/running taskbar icons", "Win+T", false);
            for (int i = 1; i <= 9; i++)
            {
                Add(list, "builtin.tb" + i, "Taskbar", "Open Taskbar App #" + i,
                    "Launches or focuses the #" + i + " app on the taskbar (overridden if Workspace tweak is running)",
                    "Win+" + i, false);
            }

            return list;
        }

        private static void Add(List<ShortcutEntry> list, string id, string cat, string name, string desc, string hotkey, bool isProtected)
        {
            ShortcutEntry e = new ShortcutEntry();
            e.Id = id;
            e.Category = cat;
            e.Name = name;
            e.Description = desc;
            e.IsBuiltIn = true;
            e.Protected = isProtected;
            e.DefaultHotkey = hotkey;
            e.Hotkey = hotkey;
            e.Enabled = true;
            e.ActionType = ShortcutActionType.BuiltIn;
            e.ActionValue = hotkey;
            e.SuppressOriginalOnRemap = true;
            list.Add(e);
        }
    }

    public static class ShortcutStore
    {
        public static string DefaultConfigPath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string sibling = Path.Combine(baseDir, "shortcuts.json");
            if (File.Exists(sibling)) return sibling;

            string parent = Path.GetFullPath(Path.Combine(baseDir, ".."));
            string parentCfg = Path.Combine(parent, "config");
            if (Directory.Exists(parentCfg)) return Path.Combine(parentCfg, "shortcuts.json");

            string localCfg = Path.Combine(baseDir, "config");
            if (Directory.Exists(localCfg)) return Path.Combine(localCfg, "shortcuts.json");

            return sibling;
        }

        public static ShortcutEntry FindConflict(List<ShortcutEntry> entries, string candidateHotkey, string selfId)
        {
            string norm = HotkeyHelper.Normalize(candidateHotkey);
            if (string.IsNullOrEmpty(norm) || entries == null) return null;

            for (int i = 0; i < entries.Count; i++)
            {
                ShortcutEntry other = entries[i];
                if (!other.Enabled) continue;
                if (!string.IsNullOrEmpty(selfId) && string.Equals(other.Id, selfId, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (string.Equals(HotkeyHelper.Normalize(other.Hotkey), norm, StringComparison.OrdinalIgnoreCase))
                    return other;
            }
            return null;
        }

        public static string FindWorkspaceConflict(string candidateHotkey, bool workspaceRunning)
        {
            if (!workspaceRunning) return null;
            ParsedHotkey p = HotkeyHelper.Parse(candidateHotkey);
            if (p == null) return null;

            if (p.Win && !p.Ctrl && !p.Alt && !p.Shift)
            {
                if (p.VkCode >= 0x31 && p.VkCode <= 0x39) return "Workspace tweak (switch workspace)";
                if (p.VkCode == 0x21 || p.VkCode == 0x22) return "Workspace tweak (step workspace)";
                if (p.VkCode == 0xC0) return "Workspace tweak (previous workspace)";
            }
            if (p.Win && p.Shift && !p.Ctrl && !p.Alt && p.VkCode >= 0x31 && p.VkCode <= 0x39)
            {
                return "Workspace tweak (move window to workspace)";
            }
            if (p.Win && p.Alt && !p.Ctrl && !p.Shift && p.VkCode >= 0x31 && p.VkCode <= 0x39)
            {
                return "Workspace tweak (silent move to workspace)";
            }
            return null;
        }

        public static string GetBlockingConflictMessage(List<ShortcutEntry> entries, string candidateHotkey, string selfId, bool workspaceRunning)
        {
            ShortcutEntry conflict = FindConflict(entries, candidateHotkey, selfId);
            if (conflict != null)
            {
                return string.Format("'{0}' is already assigned to '{1}'. Disable or edit '{1}' first, or pick a different hotkey.",
                    HotkeyHelper.Normalize(candidateHotkey), conflict.Name);
            }
            string wsConflict = FindWorkspaceConflict(candidateHotkey, workspaceRunning);
            if (!string.IsNullOrEmpty(wsConflict))
            {
                return string.Format("'{0}' is currently handled by {1}. Stop Workspace or pick a different hotkey.",
                    HotkeyHelper.Normalize(candidateHotkey), wsConflict);
            }
            return null;
        }

        public static List<ShortcutEntry> LoadOrSeed(string path)
        {
            List<ShortcutEntry> defaults = BuiltInCatalog.CreateDefaults();
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Save(path, defaults);
                return defaults;
            }

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                List<ShortcutEntry> loaded = ParseJsonArray(json);
                if (loaded == null || loaded.Count == 0)
                {
                    Save(path, defaults);
                    return defaults;
                }

                // Merge any newly added built-in entries without disturbing existing user config
                HashSet<string> existingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < loaded.Count; i++)
                {
                    if (!string.IsNullOrEmpty(loaded[i].Id)) existingIds.Add(loaded[i].Id);
                }

                bool added = false;
                for (int i = 0; i < defaults.Count; i++)
                {
                    if (!existingIds.Contains(defaults[i].Id))
                    {
                        loaded.Add(defaults[i]);
                        added = true;
                    }
                }
                if (added) Save(path, loaded);
                return loaded;
            }
            catch
            {
                return defaults;
            }
        }

        public static void Save(string path, List<ShortcutEntry> items)
        {
            if (string.IsNullOrEmpty(path)) return;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[");
            for (int i = 0; i < items.Count; i++)
            {
                ShortcutEntry e = items[i];
                sb.AppendLine("  {");
                AppendProp(sb, "id", e.Id, true);
                AppendProp(sb, "category", e.Category, true);
                AppendProp(sb, "name", e.Name, true);
                AppendProp(sb, "description", e.Description, true);
                AppendPropBool(sb, "isBuiltIn", e.IsBuiltIn, true);
                AppendPropBool(sb, "protected", e.Protected, true);
                AppendProp(sb, "defaultHotkey", e.DefaultHotkey, true);
                AppendProp(sb, "hotkey", e.Hotkey, true);
                AppendPropBool(sb, "enabled", e.Enabled, true);
                AppendProp(sb, "actionType", e.ActionType, true);
                AppendProp(sb, "actionValue", e.ActionValue, true);
                AppendProp(sb, "actionArgs", e.ActionArgs, true);
                AppendPropBool(sb, "runAsAdmin", e.RunAsAdmin, true);
                AppendPropBool(sb, "runHidden", e.RunHidden, true);
                AppendPropBool(sb, "suppressOriginalOnRemap", e.SuppressOriginalOnRemap, false);
                sb.Append(i < items.Count - 1 ? "  }," : "  }");
                sb.AppendLine();
            }
            sb.AppendLine("]");

            string tmp = path + ".tmp";
            File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        private static void AppendProp(StringBuilder sb, string k, string v, bool comma)
        {
            sb.Append("    \"").Append(Escape(k)).Append("\": \"").Append(Escape(v ?? "")).Append('"');
            if (comma) sb.Append(',');
            sb.AppendLine();
        }

        private static void AppendPropBool(StringBuilder sb, string k, bool v, bool comma)
        {
            sb.Append("    \"").Append(Escape(k)).Append("\": ").Append(v ? "true" : "false");
            if (comma) sb.Append(',');
            sb.AppendLine();
        }

        private static string Escape(string s)
        {
            StringBuilder b = new StringBuilder(s.Length + 4);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '\\': b.Append("\\\\"); break;
                    case '"': b.Append("\\\""); break;
                    case '\r': b.Append("\\r"); break;
                    case '\n': b.Append("\\n"); break;
                    case '\t': b.Append("\\t"); break;
                    default: b.Append(c); break;
                }
            }
            return b.ToString();
        }

        private static List<ShortcutEntry> ParseJsonArray(string json)
        {
            List<ShortcutEntry> list = new List<ShortcutEntry>();
            int idx = 0;
            SkipWs(json, ref idx);
            if (idx >= json.Length || json[idx] != '[') return list;
            idx++;

            while (idx < json.Length)
            {
                SkipWs(json, ref idx);
                if (idx >= json.Length) break;
                if (json[idx] == ']') break;
                if (json[idx] == ',') { idx++; continue; }
                if (json[idx] != '{') break;
                idx++;

                ShortcutEntry item = new ShortcutEntry();
                while (idx < json.Length)
                {
                    SkipWs(json, ref idx);
                    if (idx >= json.Length) break;
                    if (json[idx] == '}') { idx++; break; }
                    if (json[idx] == ',') { idx++; continue; }

                    string key = ReadString(json, ref idx);
                    SkipWs(json, ref idx);
                    if (idx < json.Length && json[idx] == ':') idx++;
                    SkipWs(json, ref idx);

                    if (idx < json.Length && json[idx] == '"')
                    {
                        string val = ReadString(json, ref idx);
                        ApplyStringField(item, key, val);
                    }
                    else
                    {
                        bool bval = ReadBool(json, ref idx);
                        ApplyBoolField(item, key, bval);
                    }
                }
                list.Add(item);
            }
            return list;
        }

        private static void ApplyStringField(ShortcutEntry item, string key, string val)
        {
            switch (key)
            {
                case "id": item.Id = val; break;
                case "category": item.Category = val; break;
                case "name": item.Name = val; break;
                case "description": item.Description = val; break;
                case "defaultHotkey": item.DefaultHotkey = val; break;
                case "hotkey": item.Hotkey = val; break;
                case "actionType": item.ActionType = val; break;
                case "actionValue": item.ActionValue = val; break;
                case "actionArgs": item.ActionArgs = val; break;
            }
        }

        private static void ApplyBoolField(ShortcutEntry item, string key, bool val)
        {
            switch (key)
            {
                case "isBuiltIn": item.IsBuiltIn = val; break;
                case "protected": item.Protected = val; break;
                case "enabled": item.Enabled = val; break;
                case "runAsAdmin": item.RunAsAdmin = val; break;
                case "runHidden": item.RunHidden = val; break;
                case "suppressOriginalOnRemap": item.SuppressOriginalOnRemap = val; break;
            }
        }

        private static void SkipWs(string s, ref int idx)
        {
            while (idx < s.Length && char.IsWhiteSpace(s[idx])) idx++;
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
                    switch (n)
                    {
                        case '\\': sb.Append('\\'); break;
                        case '"': sb.Append('"'); break;
                        case 'r': sb.Append('\r'); break;
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (idx + 4 <= s.Length)
                            {
                                int code;
                                if (int.TryParse(s.Substring(idx, 4), System.Globalization.NumberStyles.HexNumber, null, out code))
                                {
                                    sb.Append((char)code);
                                    idx += 4;
                                }
                            }
                            break;
                        default: sb.Append(n); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static bool ReadBool(string s, ref int idx)
        {
            int start = idx;
            while (idx < s.Length && s[idx] != ',' && s[idx] != '}' && !char.IsWhiteSpace(s[idx])) idx++;
            string tok = s.Substring(start, idx - start);
            return string.Equals(tok, "true", StringComparison.OrdinalIgnoreCase);
        }
    }
}
