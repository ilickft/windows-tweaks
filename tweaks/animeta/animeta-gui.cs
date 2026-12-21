using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace WindowsTweaks.Animeta
{
    internal static class WinTheme
    {
        public static bool IsDark { get; private set; }
        public static Color AccentColor { get; private set; }
        public static Color AccentHoverColor { get; private set; }
        public static Color AccentTextColor { get; private set; }
        private static Style _scrollBarStyle;

        public static void Refresh(ResourceDictionary res)
        {
            IsDark = ReadIsDarkMode();
            AccentColor = ReadAccentColor(IsDark);
            AccentHoverColor = Blend(AccentColor, IsDark ? Colors.Black : Colors.White, 0.14);
            double lum = (0.299 * AccentColor.R + 0.587 * AccentColor.G + 0.114 * AccentColor.B) / 255.0;
            AccentTextColor = lum > 0.58 ? Color.FromRgb(16, 16, 16) : Colors.White;

            if (IsDark)
            {
                res["WindowFallbackBg"] = new SolidColorBrush(Color.FromRgb(32, 32, 32));
                res["CardBg"] = new SolidColorBrush(Color.FromArgb(220, 45, 45, 45));
                res["CardHoverBg"] = new SolidColorBrush(Color.FromArgb(235, 55, 55, 55));
                res["CardBorder"] = new SolidColorBrush(Color.FromArgb(180, 66, 66, 66));
                res["SubtleBg"] = new SolidColorBrush(Color.FromArgb(180, 56, 56, 56));
                res["SubtleHoverBg"] = new SolidColorBrush(Color.FromArgb(215, 68, 68, 68));
                res["InputBg"] = new SolidColorBrush(Color.FromRgb(45, 45, 45));
                res["InputBorder"] = new SolidColorBrush(Color.FromRgb(78, 78, 78));
                res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(200, 200, 200));
                res["TextMuted"] = new SolidColorBrush(Color.FromRgb(148, 148, 148));
                res["DividerBrush"] = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255));
                res["SuccessBrush"] = new SolidColorBrush(Color.FromRgb(108, 203, 95));
                res["WarningText"] = new SolidColorBrush(Color.FromRgb(255, 210, 100));
                res["StageBg"] = new SolidColorBrush(Color.FromRgb(20, 26, 38));
                res["StageBorder"] = new SolidColorBrush(Color.FromRgb(62, 72, 92));
                res["ScrollbarThumbBg"] = new SolidColorBrush(Color.FromArgb(105, 255, 255, 255));
                res["ScrollbarThumbHoverBg"] = new SolidColorBrush(Color.FromArgb(165, 255, 255, 255));
                res["ScrollbarTrackHoverBg"] = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
            }
            else
            {
                res["WindowFallbackBg"] = new SolidColorBrush(Color.FromRgb(243, 243, 243));
                res["CardBg"] = new SolidColorBrush(Color.FromArgb(245, 255, 255, 255));
                res["CardHoverBg"] = new SolidColorBrush(Color.FromRgb(246, 246, 246));
                res["CardBorder"] = new SolidColorBrush(Color.FromRgb(229, 229, 229));
                res["SubtleBg"] = new SolidColorBrush(Color.FromRgb(245, 245, 245));
                res["SubtleHoverBg"] = new SolidColorBrush(Color.FromRgb(234, 234, 234));
                res["InputBg"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                res["InputBorder"] = new SolidColorBrush(Color.FromRgb(204, 204, 204));
                res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(26, 26, 26));
                res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(92, 92, 92));
                res["TextMuted"] = new SolidColorBrush(Color.FromRgb(122, 122, 122));
                res["DividerBrush"] = new SolidColorBrush(Color.FromArgb(36, 0, 0, 0));
                res["SuccessBrush"] = new SolidColorBrush(Color.FromRgb(15, 123, 15));
                res["WarningText"] = new SolidColorBrush(Color.FromRgb(145, 95, 0));
                res["StageBg"] = new SolidColorBrush(Color.FromRgb(28, 36, 52));
                res["StageBorder"] = new SolidColorBrush(Color.FromRgb(190, 200, 215));
                res["ScrollbarThumbBg"] = new SolidColorBrush(Color.FromArgb(95, 0, 0, 0));
                res["ScrollbarThumbHoverBg"] = new SolidColorBrush(Color.FromArgb(155, 0, 0, 0));
                res["ScrollbarTrackHoverBg"] = new SolidColorBrush(Color.FromArgb(16, 0, 0, 0));
            }

            res["AccentBrush"] = new SolidColorBrush(AccentColor);
            res["AccentHoverBrush"] = new SolidColorBrush(AccentHoverColor);
            res["AccentTextBrush"] = new SolidColorBrush(AccentTextColor);
            if (_scrollBarStyle == null) _scrollBarStyle = CreateFluentScrollBarStyle();
            res[typeof(ScrollBar)] = _scrollBarStyle;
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

        private static Color ReadAccentColor(bool isDark)
        {
            Color baseColor = Color.FromRgb(0, 120, 212);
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
                            baseColor = Color.FromRgb((byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
                        }
                    }
                }
            }
            catch { }
            return isDark ? Blend(baseColor, Colors.White, 0.22) : baseColor;
        }

        private static Color Blend(Color c1, Color c2, double amt)
        {
            byte r = (byte)Math.Round(c1.R + (c2.R - c1.R) * amt);
            byte g = (byte)Math.Round(c1.G + (c2.G - c1.G) * amt);
            byte b = (byte)Math.Round(c1.B + (c2.B - c1.B) * amt);
            return Color.FromRgb(r, g, b);
        }

        public static void ApplyMicaBackdrop(Window w, Panel rootFallbackTarget)
        {
            IntPtr hwnd = new WindowInteropHelper(w).Handle;
            if (hwnd == IntPtr.Zero) return;

            int dark = IsDark ? 1 : 0;
            Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

            int corner = 2; // DWMWCP_ROUND
            Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));

            int mica = 2; // DWMSBT_MAINWINDOW
            int hr = Native.DwmSetWindowAttribute(hwnd, Native.DWMWA_SYSTEMBACKDROP_TYPE, ref mica, sizeof(int));
            if (hr == 0)
            {
                w.Background = Brushes.Transparent;
                if (rootFallbackTarget != null) rootFallbackTarget.Background = Brushes.Transparent;
                HwndSource hs = HwndSource.FromHwnd(hwnd);
                if (hs != null && hs.CompositionTarget != null) hs.CompositionTarget.BackgroundColor = Colors.Transparent;
            }
            else
            {
                Brush fallback = (Brush)Application.Current.Resources["WindowFallbackBg"];
                w.Background = fallback;
                if (rootFallbackTarget != null) rootFallbackTarget.Background = fallback;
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
                "  <Setter Property='Padding' Value='14,7'/>" +
                "  <Setter Property='FontSize' Value='12.5'/>" +
                "  <Setter Property='FontWeight' Value='SemiBold'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}'>" +
                "          <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>" +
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

        public static Style CreateComboStyle()
        {
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ComboBox'>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='FontSize' Value='12.5'/>" +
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

        public static Style CreateTextBoxStyle()
        {
            return (Style)XamlReader.Parse(
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='TextBox'>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='CaretBrush' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='BorderThickness' Value='1,1,1,1.5'/>" +
                "  <Setter Property='Padding' Value='10,7'/>" +
                "  <Setter Property='FontSize' Value='12.5'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='TextBox'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'>" +
                "          <ScrollViewer x:Name='PART_ContentHost' Margin='2,0' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Bd' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/></Trigger></ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>");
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
                "  </Style.Triggers>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }
    }

    internal unsafe sealed class LiveMiniPreviewStage
    {
        private const int StageW = 540;
        private const int StageH = 164;

        private readonly Image _image;
        private readonly WriteableBitmap _wb;
        private readonly WindowSnapshot _demoSnap;
        private readonly Native.RECT _iconRect;
        private readonly Native.RECT _surfaceRect;
        private readonly uint[] _stageBuffer = new uint[StageW * StageH];

        private IFrameRenderer _activeRenderer;
        private AnimationSlot _currentSlot = AnimationSlot.Open;
        private AnimetaConfig _previewCfg;
        private long _animStartTs;
        private int _animDurationMs = AnimetaConfig.DefaultDurationMs;
        private bool _isPlaying;
        private bool _showStaticOpenWindow = true;
        private bool _showTaskbarIcon = true;

        public LiveMiniPreviewStage(Image targetImage, AnimetaConfig initialCfg)
        {
            _image = targetImage;
            _previewCfg = initialCfg.Clone();
            _wb = new WriteableBitmap(StageW, StageH, 96, 96, PixelFormats.Pbgra32, null);
            _image.Source = _wb;

            Native.RECT mon = new Native.RECT { Left = 0, Top = 0, Right = StageW, Bottom = StageH };
            Native.RECT winRect = new Native.RECT { Left = 172, Top = 18, Right = 368, Bottom = 122 };
            _iconRect = new Native.RECT { Left = 256, Top = 134, Right = 284, Bottom = 158 };
            _surfaceRect = mon;
            _demoSnap = AnimetaEngine.BuildSyntheticPreviewSnapshot(winRect.Width, winRect.Height, winRect, mon);

            CompositionTarget.Rendering += OnRenderFrame;
            RenderStaticFrame();
        }

        public void Detach()
        {
            CompositionTarget.Rendering -= OnRenderFrame;
        }

        public void UpdateConfig(AnimetaConfig cfg)
        {
            _previewCfg = cfg.Clone();
        }

        public void Play(AnimationSlot slot, AnimetaConfig cfg)
        {
            _previewCfg = cfg.Clone();
            string preset = slot == AnimationSlot.Open ? _previewCfg.OpenAnimation
                : (slot == AnimationSlot.Minimize ? _previewCfg.MinimizeAnimation
                : (slot == AnimationSlot.CloseTaskbar ? _previewCfg.CloseTaskbarAnimation : _previewCfg.CloseDestroyAnimation));
            _animDurationMs = slot == AnimationSlot.Open ? _previewCfg.OpenDurationMs
                : (slot == AnimationSlot.Minimize ? _previewCfg.MinimizeDurationMs
                : (slot == AnimationSlot.CloseTaskbar ? _previewCfg.CloseDurationMs : _previewCfg.DestroyDurationMs));

            _currentSlot = slot;
            _activeRenderer = AnimationRendererFactory.Create(slot, preset);
            _showTaskbarIcon = (slot != AnimationSlot.CloseDestroy);
            if (_activeRenderer == null)
            {
                _isPlaying = false;
                _showStaticOpenWindow = (slot == AnimationSlot.Open);
                RenderStaticFrame();
                return;
            }

            _animStartTs = Stopwatch.GetTimestamp();
            _isPlaying = true;
            _showStaticOpenWindow = false;
        }

        private void OnRenderFrame(object sender, EventArgs e)
        {
            if (!_isPlaying) return;
            double elapsedMs = (Stopwatch.GetTimestamp() - _animStartTs) * 1000.0 / Stopwatch.Frequency;
            double t = AnimMath.Clamp01(elapsedMs / Math.Max(80.0, _animDurationMs * 1.45));

            DrawStageBase();
            fixed (uint* pDst = _stageBuffer)
            {
                _activeRenderer.RenderFrame(_demoSnap, _iconRect, _surfaceRect, t, _previewCfg, pDst, StageW, StageH);
            }
            DrawTaskbarOverlay();
            FlushToBitmap();

            if (t >= 1.0)
            {
                _isPlaying = false;
                _showStaticOpenWindow = (_currentSlot == AnimationSlot.Open);
                RenderStaticFrame();
            }
        }

        public void RenderIdleAfter(bool openVisible)
        {
            _isPlaying = false;
            _showStaticOpenWindow = openVisible;
            _showTaskbarIcon = true;
            RenderStaticFrame();
        }

        private void RenderStaticFrame()
        {
            DrawStageBase();
            if (_showStaticOpenWindow)
            {
                fixed (uint* pDst = _stageBuffer)
                {
                    GenieRenderer r = new GenieRenderer(true);
                    r.RenderFrame(_demoSnap, _iconRect, _surfaceRect, 1.0, _previewCfg, pDst, StageW, StageH);
                }
            }
            DrawTaskbarOverlay();
            FlushToBitmap();
        }

        private void DrawStageBase()
        {
            // Clean wallpaper gradient + bottom taskbar strip
            for (int y = 0; y < StageH; y++)
            {
                double fy = (double)y / StageH;
                uint r = (uint)(16 + fy * 16);
                uint g = (uint)(24 + fy * 22);
                uint b = (uint)(42 + fy * 34);
                uint col = 0xFF000000u | (r << 16) | (g << 8) | b;
                int row = y * StageW;
                for (int x = 0; x < StageW; x++) _stageBuffer[row + x] = col;
            }
        }

        private void DrawTaskbarOverlay()
        {
            int barTop = StageH - 34;
            for (int y = barTop; y < StageH; y++)
            {
                int row = y * StageW;
                for (int x = 0; x < StageW; x++)
                {
                    _stageBuffer[row + x] = y == barTop ? 0xFF3E4C66u : 0xFF1A202Cu;
                }
            }

            // Start orb & dummy neighbor icons
            DrawMiniIcon(198, barTop + 7, 20, 0xFF4A5872u);
            DrawMiniIcon(226, barTop + 7, 20, 0xFF566888u);
            if (_showTaskbarIcon)
            {
                DrawMiniIcon(260, barTop + 7, 20, 0xFF3A8DF5u);
                // Active indicator pill
                for (int x = 266; x <= 274; x++) _stageBuffer[(StageH - 5) * StageW + x] = 0xFF75B8FFu;
            }
            DrawMiniIcon(294, barTop + 7, 20, 0xFF526480u);
        }

        private void DrawMiniIcon(int x0, int y0, int size, uint color)
        {
            for (int y = y0; y < y0 + size && y < StageH; y++)
            {
                for (int x = x0; x < x0 + size && x < StageW; x++)
                {
                    if ((x == x0 || x == x0 + size - 1) && (y == y0 || y == y0 + size - 1)) continue;
                    _stageBuffer[y * StageW + x] = color;
                }
            }
        }

        private void FlushToBitmap()
        {
            _wb.Lock();
            try
            {
                fixed (uint* pSrc = _stageBuffer)
                {
                    Buffer.MemoryCopy(pSrc, _wb.BackBuffer.ToPointer(), StageW * StageH * 4L, StageW * StageH * 4L);
                }
                _wb.AddDirtyRect(new Int32Rect(0, 0, StageW, StageH));
            }
            finally
            {
                _wb.Unlock();
            }
        }
    }

    internal sealed class AnimetaSettingsWindow : Window
    {
        private readonly string _configPath;
        private readonly AnimetaConfig _cfg;

        private Grid _rootGrid;
        private Border _statusDot;
        private TextBlock _statusLabel;
        private Button _toggleEngineBtn;
        private LiveMiniPreviewStage _previewStage;
        private TextBlock _previewCaption;

        private CheckBox _enabledChk;
        private sealed class DurationSliderControl
        {
            public Slider Slider;
            public TextBlock ValueText;
            public int? CustomValue;
            public bool Updating;
            public bool ModifiedByUser;

            public int GetEffectiveValue()
            {
                return CustomValue.HasValue ? CustomValue.Value : (int)Math.Round(Slider.Value);
            }

            public void SetFromConfig(int ms)
            {
                Updating = true;
                ModifiedByUser = false;
                try
                {
                    if (ms < AnimetaConfig.UiMinDurationMs || ms > AnimetaConfig.UiMaxDurationMs)
                    {
                        CustomValue = AnimetaConfig.ClampCustomDuration(ms);
                        Slider.Value = Math.Max(AnimetaConfig.UiMinDurationMs, Math.Min(AnimetaConfig.UiMaxDurationMs, ms));
                        ValueText.Text = CustomValue.Value + "ms (custom)";
                    }
                    else
                    {
                        CustomValue = null;
                        Slider.Value = ms;
                        ValueText.Text = ms + "ms";
                    }
                }
                finally
                {
                    Updating = false;
                }
            }
        }

        private ComboBox _openCombo;
        private ComboBox _minCombo;
        private ComboBox _closeTbCombo;
        private ComboBox _closeDestroyCombo;
        private DurationSliderControl _openMsCtrl;
        private DurationSliderControl _minMsCtrl;
        private DurationSliderControl _destroyMsCtrl;
        private Slider _curveSlider;
        private Slider _stripsSlider;

        private CheckBox _startupChk;
        private CheckBox _adminChk;
        private CheckBox _suppressNativeChk;
        private CheckBox _disableShadowsChk;
        private CheckBox _skipFsChk;
        private CheckBox _gpuChk;
        private CheckBox _autoUpdateChk;
        private TextBox _excludedBox;

        private bool _suppressUi;

        public AnimetaSettingsWindow(string configPath)
        {
            _configPath = string.IsNullOrEmpty(configPath) ? AnimetaConfig.DefaultConfigPath() : configPath;
            _cfg = AnimetaConfig.Load(_configPath);

            Title = "Windows Tweaks - Animeta";
            BitmapSource aiIcon = LoadEmbeddedPng("OshiNoKo.ai.png");
            if (aiIcon != null) Icon = aiIcon;
            Width = 650;
            Height = 720;
            ResizeMode = ResizeMode.CanMinimize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");

            BuildUi();

            SourceInitialized += delegate
            {
                WinTheme.ApplyMicaBackdrop(this, _rootGrid);
                SystemEvents.UserPreferenceChanged += OnThemeChanged;
            };
            Closed += delegate
            {
                SystemEvents.UserPreferenceChanged -= OnThemeChanged;
                if (_previewStage != null) _previewStage.Detach();
            };
        }

        private static BitmapSource LoadEmbeddedPng(string resourceName)
        {
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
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

        private void BuildUi()
        {
            _rootGrid = new Grid { Margin = new Thickness(24, 18, 24, 18) };
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ScrollViewer sc = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel stack = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
            sc.Content = stack;
            Grid.SetRow(sc, 0);
            _rootGrid.Children.Add(sc);

            // Header + Status pill
            Grid hdr = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            BitmapSource aiArt = LoadEmbeddedPng("OshiNoKo.ai.png");
            if (aiArt != null)
            {
                Image aiImg = new Image
                {
                    Source = aiArt,
                    Height = 72,
                    Stretch = Stretch.Uniform,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 12, 0),
                    IsHitTestVisible = false
                };
                RenderOptions.SetBitmapScalingMode(aiImg, BitmapScalingMode.HighQuality);
                Grid.SetColumn(aiImg, 0);
                hdr.Children.Add(aiImg);
            }

            StackPanel titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            TextBlock title = new TextBlock { Text = "Animeta", FontSize = 24, FontWeight = FontWeights.SemiBold };
            title.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock sub = new TextBlock
            {
                Text = "Linux-style Genie open/minimize animations, taskbar-aware close, and unique close-destroy effects.",
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 12, 0)
            };
            sub.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            titleStack.Children.Add(title);
            titleStack.Children.Add(sub);
            Grid.SetColumn(titleStack, 1);
            hdr.Children.Add(titleStack);

            Border statusCard = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 6, 10, 6),
                VerticalAlignment = VerticalAlignment.Center
            };
            statusCard.SetResourceReference(Border.BackgroundProperty, "CardBg");
            statusCard.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            StackPanel stRow = new StackPanel { Orientation = Orientation.Horizontal };
            _statusDot = new Border { Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            _statusLabel = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            _statusLabel.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            _toggleEngineBtn = new Button { Style = WinTheme.CreateButtonStyle(false), Padding = new Thickness(10, 4, 10, 4), FontSize = 11.5 };
            _toggleEngineBtn.Click += OnToggleEngineClicked;
            stRow.Children.Add(_statusDot);
            stRow.Children.Add(_statusLabel);
            stRow.Children.Add(_toggleEngineBtn);
            statusCard.Child = stRow;
            Grid.SetColumn(statusCard, 2);
            hdr.Children.Add(statusCard);
            stack.Children.Add(hdr);

            // Live Interactive Preview Card
            Border previewCard = new Border
            {
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 14)
            };
            previewCard.SetResourceReference(Border.BackgroundProperty, "CardBg");
            previewCard.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            StackPanel pStack = new StackPanel();

            Border stageFrame = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                ClipToBounds = true,
                Height = 164
            };
            stageFrame.SetResourceReference(Border.BackgroundProperty, "StageBg");
            stageFrame.SetResourceReference(Border.BorderBrushProperty, "StageBorder");
            Image stageImg = new Image { Stretch = Stretch.Fill };
            stageFrame.Child = stageImg;
            _previewStage = new LiveMiniPreviewStage(stageImg, _cfg);
            pStack.Children.Add(stageFrame);

            _previewCaption = new TextBlock
            {
                Text = "Click any button below to preview how windows open, minimize, sink into the taskbar, or shred when closed.",
                FontSize = 11.5,
                Margin = new Thickness(0, 8, 0, 8),
                TextWrapping = TextWrapping.Wrap
            };
            _previewCaption.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            pStack.Children.Add(_previewCaption);

            WrapPanel pBtns = new WrapPanel();
            pBtns.Children.Add(MakePreviewBtn("Preview Genie Open", AnimationSlot.Open, "Showing Open animation from taskbar icon..."));
            pBtns.Children.Add(MakePreviewBtn("Preview Minimize", AnimationSlot.Minimize, "Showing Genie Minimize into taskbar icon..."));
            pBtns.Children.Add(MakePreviewBtn("Preview Taskbar Close", AnimationSlot.CloseTaskbar, "App stays on taskbar -> gliding into taskbar slot..."));
            pBtns.Children.Add(MakePreviewBtn("Preview Destroy (Unique)", AnimationSlot.CloseDestroy, "App disappears from taskbar -> Shred/Destroy effect..."));

            Button desktopTestBtn = new Button
            {
                Content = "Test on Screen",
                Style = WinTheme.CreateButtonStyle(true),
                Margin = new Thickness(0, 4, 0, 0),
                Padding = new Thickness(12, 5, 12, 5),
                FontSize = 11.5
            };
            desktopTestBtn.Click += delegate { PlayRealScreenSequence(); };
            pBtns.Children.Add(desktopTestBtn);
            pStack.Children.Add(pBtns);

            previewCard.Child = pStack;
            stack.Children.Add(previewCard);

            // Master enable toggle
            _enabledChk = AddToggleCard(stack, "Enable Animeta window animations", "Animate opening, minimizing, and closing windows across Windows 11.", _cfg.Enabled);

            AddSectionLabel(stack, "Animation Styles");
            _suppressUi = true;
            _openCombo = AddPresetCard(stack, "Window Open (from Taskbar)", "Used when opening or unminimizing an app window.", AnimationCatalog.OpenPresets, _cfg.OpenAnimation, AnimationSlot.Open);
            _minCombo = AddPresetCard(stack, "Minimize to Taskbar", "Sinks the window smoothly into its taskbar button.", AnimationCatalog.MinimizePresets, _cfg.MinimizeAnimation, AnimationSlot.Minimize);
            _closeTbCombo = AddPresetCard(stack, "Close (App stays on Taskbar)", "Plays when closing a window of a pinned app or multi-window app.", AnimationCatalog.CloseTaskbarPresets, _cfg.CloseTaskbarAnimation, AnimationSlot.CloseTaskbar);
            _closeDestroyCombo = AddPresetCard(stack, "Close & Destroy (App leaves Taskbar)", "Unique fast destroy animation when closing the last unpinned window.", AnimationCatalog.CloseDestroyPresets, _cfg.CloseDestroyAnimation, AnimationSlot.CloseDestroy);
            _suppressUi = false;

            AddSectionLabel(stack, "Timing & Feel");
            _openMsCtrl = AddDurationSliderCard(stack, "Open duration (UI 300-600ms; custom via CLI/JSON)", _cfg.OpenDurationMs);
            _minMsCtrl = AddDurationSliderCard(stack, "Minimize / Taskbar close duration (UI 300-600ms)", _cfg.MinimizeDurationMs);
            _destroyMsCtrl = AddDurationSliderCard(stack, "Destroy / Shred duration (UI 300-600ms)", _cfg.DestroyDurationMs);
            _curveSlider = AddSliderCard(stack, "Genie funnel curve", "%", 20, 100, _cfg.GenieCurveStrength, delegate { _previewStage.Play(AnimationSlot.Minimize, ReadWorkingConfig()); });
            _stripsSlider = AddSliderCard(stack, "Shred slice count", " slices", 8, 44, _cfg.ShredStrips, delegate { _previewStage.Play(AnimationSlot.CloseDestroy, ReadWorkingConfig()); });

            AddSectionLabel(stack, "Startup & Behavior");
            _startupChk = AddToggleCard(stack, "Run Animeta at Windows startup", "Starts silently at logon with 0% idle CPU.", AdminHelper.IsStartupInstalled());
            _adminChk = AddToggleCard(stack, "Run as Administrator (works over Admin windows)", "Animates elevated apps like Task Manager or Admin Terminal (requires UAC on save).", AdminHelper.IsAdminTaskInstalled() || _cfg.RunElevated);
            _suppressNativeChk = AddToggleCard(stack, "Suppress Windows built-in minimize animation", "Prevents double fade/zoom animations while Animeta is active (cleanly restored on stop).", _cfg.SuppressNativeMinAnimate);
            _disableShadowsChk = AddToggleCard(stack, "Disable Windows window shadows while Animeta is active", "Removes heavy Windows drop shadows while Animeta runs for cleaner animations (restored automatically on stop/uninstall).", _cfg.DisableWindowShadows);
            _skipFsChk = AddToggleCard(stack, "Skip fullscreen games & videos", "Automatically leaves borderless/fullscreen apps untouched.", _cfg.SkipFullscreen);
            _gpuChk = AddToggleCard(stack, "Prefer dedicated GPU (High performance)", "Sets DirectX High Performance preference for animeta.exe.", _cfg.PreferDedicatedGpu);
            _autoUpdateChk = AddToggleCard(stack, "Check for updates on startup", "Keeps Animeta up to date with windows-tweaks.", _cfg.AutoCheckUpdates);

            AddSectionLabel(stack, "Excluded Apps (comma-separated .exe names)");
            _excludedBox = new TextBox
            {
                Style = WinTheme.CreateTextBoxStyle(),
                Text = string.Join(", ", _cfg.ExcludedApps.ToArray()),
                Margin = new Thickness(0, 0, 0, 10)
            };
            stack.Children.Add(_excludedBox);

            TextBlock panicNote = new TextBlock
            {
                Text = "Emergency Panic Shortcut: Ctrl + Alt + Shift + Backspace shows a 5s auto-confirm prompt, requests Admin permission, disables tweaks/startup, and restores Windows defaults.",
                FontSize = 11.5,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 14)
            };
            panicNote.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            stack.Children.Add(panicNote);

            // Footer buttons
            Grid footer = new Grid { Margin = new Thickness(0, 12, 0, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Button resetBtn = new Button { Content = "Reset Defaults", Style = WinTheme.CreateButtonStyle(false) };
            resetBtn.Click += OnResetDefaults;
            Grid.SetColumn(resetBtn, 0);

            Button saveBtn = new Button { Content = "Apply & Save", Style = WinTheme.CreateButtonStyle(true) };
            saveBtn.Click += OnSaveClicked;
            Grid.SetColumn(saveBtn, 2);

            Button closeBtn = new Button { Content = "Close", Style = WinTheme.CreateButtonStyle(false) };
            closeBtn.Click += delegate { Close(); };
            Grid.SetColumn(closeBtn, 4);

            footer.Children.Add(resetBtn);
            footer.Children.Add(saveBtn);
            footer.Children.Add(closeBtn);
            Grid.SetRow(footer, 1);
            _rootGrid.Children.Add(footer);

            Content = _rootGrid;
            RefreshEngineStatusBadge();
        }

        private Button MakePreviewBtn(string label, AnimationSlot slot, string caption)
        {
            Button b = new Button
            {
                Content = label,
                Style = WinTheme.CreateButtonStyle(false),
                Margin = new Thickness(0, 4, 6, 0),
                Padding = new Thickness(10, 5, 10, 5),
                FontSize = 11.5
            };
            b.Click += delegate
            {
                _previewCaption.Text = caption;
                _previewStage.Play(slot, ReadWorkingConfig());
            };
            return b;
        }

        private void PlayRealScreenSequence()
        {
            SaveConfigOnly();
            if (!AnimetaIpc.IsDaemonRunning()) StartEngineProcess(_adminChk.IsChecked == true);
            else AnimetaIpc.SignalReload();

            Thread t = new Thread(delegate()
            {
                try
                {
                    AnimetaConfig cur = ReadWorkingConfigFromValues();
                    Native.RECT mon, frame, icon;
                    BuildPreviewGeometry(out mon, out frame, out icon);
                    WindowSnapshot snap = AnimetaEngine.BuildSyntheticPreviewSnapshot(frame.Width, frame.Height, frame, mon);

                    RunSingleOverlayPreview(snap, icon, AnimationSlot.Open, cur.OpenAnimation, cur.OpenDurationMs, cur);
                    Thread.Sleep(180);
                    RunSingleOverlayPreview(snap, icon, AnimationSlot.CloseDestroy, cur.CloseDestroyAnimation, cur.DestroyDurationMs, cur);
                }
                catch { }
            });
            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        public static void BuildPreviewGeometry(out Native.RECT mon, out Native.RECT frame, out Native.RECT icon)
        {
            mon = new Native.RECT { Left = 0, Top = 0, Right = 1920, Bottom = 1080 };
            IntPtr refHwnd = Native.GetForegroundWindow();
            if (refHwnd == IntPtr.Zero) refHwnd = Native.FindWindow("Shell_TrayWnd", null);
            IntPtr hMon = refHwnd != IntPtr.Zero ? Native.MonitorFromWindow(refHwnd, Native.MONITOR_DEFAULTTONEAREST) : IntPtr.Zero;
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
            frame = new Native.RECT { Left = left, Top = top, Right = left + w, Bottom = top + h };
            icon = new Native.RECT
            {
                Left = mon.Left + mon.Width / 2 - 22,
                Top = mon.Bottom - 46,
                Right = mon.Left + mon.Width / 2 + 22,
                Bottom = mon.Bottom - 2
            };
        }

        private static bool _previewClassRegistered;
        private static Native.WndProcDelegate _previewWndProc;

        public static void RunSingleOverlayPreview(WindowSnapshot snap, Native.RECT icon, AnimationSlot slot, string preset, int durMs, AnimetaConfig cfg)
        {
            IFrameRenderer r = AnimationRendererFactory.Create(slot, preset);
            if (r == null) return;

            string cls = "AnimetaPreviewOverlay";
            if (!_previewClassRegistered)
            {
                _previewWndProc = delegate(IntPtr h, uint m, IntPtr w, IntPtr l) { return Native.DefWindowProc(h, m, w, l); };
                Native.WNDCLASSEX wc = new Native.WNDCLASSEX
                {
                    cbSize = (uint)Marshal.SizeOf(typeof(Native.WNDCLASSEX)),
                    lpfnWndProc = _previewWndProc,
                    hInstance = Native.GetModuleHandle(null),
                    lpszClassName = cls
                };
                Native.RegisterClassEx(ref wc);
                _previewClassRegistered = true;
            }

            using (ActiveOverlaySession sess = new ActiveOverlaySession
            {
                TargetHwnd = IntPtr.Zero,
                Snapshot = snap,
                IconRect = icon,
                Renderer = r,
                Config = cfg,
                DurationMs = durMs,
                StartTimestamp = Stopwatch.GetTimestamp(),
                HidTargetWindow = false
            })
            {
                if (!sess.Initialize(cls)) return;
                Native.timeBeginPeriod(1);
                try
                {
                    while (!sess.Step(Stopwatch.GetTimestamp()))
                    {
                        Thread.Sleep(8);
                    }
                }
                finally
                {
                    Native.timeEndPeriod(1);
                }
            }
        }

        private void AddSectionLabel(StackPanel parent, string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 8, 0, 8)
            };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            parent.Children.Add(tb);
        }

        private CheckBox AddToggleCard(StackPanel parent, string title, string desc, bool initial)
        {
            Border card = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 8)
            };
            card.SetResourceReference(Border.BackgroundProperty, "CardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel txt = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            TextBlock t1 = new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold };
            t1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock t2 = new TextBlock { Text = desc, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            t2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            txt.Children.Add(t1);
            txt.Children.Add(t2);
            Grid.SetColumn(txt, 0);

            CheckBox chk = new CheckBox { Style = WinTheme.CreateToggleStyle(), IsChecked = initial, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(chk, 1);

            g.Children.Add(txt);
            g.Children.Add(chk);
            card.Child = g;
            parent.Children.Add(card);
            return chk;
        }

        private ComboBox AddPresetCard(StackPanel parent, string title, string desc, AnimationPresetSpec[] specs, string selectedId, AnimationSlot previewSlot)
        {
            Border card = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 8)
            };
            card.SetResourceReference(Border.BackgroundProperty, "CardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });

            StackPanel txt = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
            TextBlock t1 = new TextBlock { Text = title, FontSize = 13, FontWeight = FontWeights.SemiBold };
            t1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock t2 = new TextBlock { Text = desc, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) };
            t2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            txt.Children.Add(t1);
            txt.Children.Add(t2);
            Grid.SetColumn(txt, 0);

            ComboBox cb = new ComboBox { Style = WinTheme.CreateComboStyle(), VerticalAlignment = VerticalAlignment.Center };
            int selIdx = 0;
            for (int i = 0; i < specs.Length; i++)
            {
                ComboBoxItem item = new ComboBoxItem
                {
                    Content = specs[i].DisplayName,
                    Tag = specs[i].Id,
                    ToolTip = specs[i].Description
                };
                cb.Items.Add(item);
                if (string.Equals(specs[i].Id, selectedId, StringComparison.OrdinalIgnoreCase)) selIdx = i;
            }
            cb.SelectedIndex = selIdx;
            cb.SelectionChanged += delegate
            {
                if (_suppressUi) return;
                _previewStage.Play(previewSlot, ReadWorkingConfig());
            };
            Grid.SetColumn(cb, 1);

            g.Children.Add(txt);
            g.Children.Add(cb);
            card.Child = g;
            parent.Children.Add(card);
            return cb;
        }

        private Slider AddSliderCard(StackPanel parent, string label, string unit, int min, int max, int initial, Action onReleased)
        {
            TextBlock dummy;
            return BuildSliderCard(parent, label, unit, min, max, initial, onReleased, out dummy);
        }

        private DurationSliderControl AddDurationSliderCard(StackPanel parent, string label, int initialMs)
        {
            DurationSliderControl ctrl = new DurationSliderControl();
            int clamped = Math.Max(AnimetaConfig.UiMinDurationMs, Math.Min(AnimetaConfig.UiMaxDurationMs, initialMs));
            TextBlock valTxt;
            Slider sl = BuildSliderCard(parent, label, "ms", AnimetaConfig.UiMinDurationMs, AnimetaConfig.UiMaxDurationMs, clamped, null, out valTxt);
            ctrl.Slider = sl;
            ctrl.ValueText = valTxt;
            ctrl.SetFromConfig(initialMs);
            sl.ValueChanged += delegate
            {
                if (ctrl.Updating || _suppressUi) return;
                ctrl.CustomValue = null;
                ctrl.ModifiedByUser = true;
                valTxt.Text = ((int)Math.Round(sl.Value)) + "ms";
            };
            return ctrl;
        }

        private Slider BuildSliderCard(StackPanel parent, string label, string unit, int min, int max, int initial, Action onReleased, out TextBlock valOut)
        {
            Border card = new Border
            {
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 9, 14, 9),
                Margin = new Thickness(0, 0, 0, 8)
            };
            card.SetResourceReference(Border.BackgroundProperty, "CardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock lbl = new TextBlock { Text = label, FontSize = 12.5, FontWeight = FontWeights.SemiBold };
            lbl.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock val = new TextBlock { Text = initial + unit, FontSize = 12 };
            val.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            valOut = val;
            Grid.SetColumn(lbl, 0);
            Grid.SetColumn(val, 1);
            top.Children.Add(lbl);
            top.Children.Add(val);
            Grid.SetRow(top, 0);

            int clamped = Math.Max(min, Math.Min(max, initial));
            Slider sl = new Slider
            {
                Minimum = min,
                Maximum = max,
                Value = clamped,
                TickFrequency = 5,
                IsSnapToTickEnabled = true,
                Margin = new Thickness(0, 6, 0, 0)
            };
            sl.ValueChanged += delegate { val.Text = ((int)Math.Round(sl.Value)) + unit; };
            if (onReleased != null)
            {
                sl.PreviewMouseUp += delegate { onReleased(); };
            }
            Grid.SetRow(sl, 1);

            g.Children.Add(top);
            g.Children.Add(sl);
            card.Child = g;
            parent.Children.Add(card);
            return sl;
        }

        private static string SelectedTag(ComboBox cb, string fallback)
        {
            ComboBoxItem item = cb.SelectedItem as ComboBoxItem;
            return (item != null && item.Tag is string) ? (string)item.Tag : fallback;
        }

        private AnimetaConfig ReadWorkingConfig()
        {
            AnimetaConfig c = _cfg.Clone();
            c.Enabled = _enabledChk.IsChecked == true;
            c.OpenAnimation = SelectedTag(_openCombo, "Genie");
            c.MinimizeAnimation = SelectedTag(_minCombo, "Genie");
            c.CloseTaskbarAnimation = SelectedTag(_closeTbCombo, "Genie");
            c.CloseDestroyAnimation = SelectedTag(_closeDestroyCombo, "Shred");

            c.OpenDurationMs = _openMsCtrl.GetEffectiveValue();
            c.MinimizeDurationMs = _minMsCtrl.GetEffectiveValue();
            c.CloseDurationMs = _minMsCtrl.ModifiedByUser ? c.MinimizeDurationMs : _cfg.CloseDurationMs;
            c.DestroyDurationMs = _destroyMsCtrl.GetEffectiveValue();
            c.GenieCurveStrength = (int)Math.Round(_curveSlider.Value);
            c.ShredStrips = (int)Math.Round(_stripsSlider.Value);

            c.SuppressNativeMinAnimate = _suppressNativeChk.IsChecked == true;
            c.DisableWindowShadows = _disableShadowsChk.IsChecked == true;
            c.SkipFullscreen = _skipFsChk.IsChecked == true;
            c.PreferDedicatedGpu = _gpuChk.IsChecked == true;
            c.RunElevated = _adminChk.IsChecked == true;
            c.AutoCheckUpdates = _autoUpdateChk.IsChecked == true;

            List<string> ex = new List<string>();
            string[] parts = (_excludedBox.Text ?? "").Split(new char[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string t = parts[i].Trim();
                if (!string.IsNullOrEmpty(t)) ex.Add(t);
            }
            c.ExcludedApps = ex;
            return c;
        }

        private AnimetaConfig ReadWorkingConfigFromValues()
        {
            AnimetaConfig result = null;
            Dispatcher.Invoke(new Action(delegate { result = ReadWorkingConfig(); }));
            return result;
        }

        private void SaveConfigOnly()
        {
            AnimetaConfig next = ReadWorkingConfig();
            next.Save(_configPath);
            _cfg.MinimizeDurationMs = next.MinimizeDurationMs;
            _cfg.CloseDurationMs = next.CloseDurationMs;
            _minMsCtrl.ModifiedByUser = false;
            GpuPreferenceManager.Sync(Process.GetCurrentProcess().MainModule.FileName, next.PreferDedicatedGpu);
        }

        private void RefreshEngineStatusBadge()
        {
            bool running = AnimetaIpc.IsDaemonRunning();
            if (running)
            {
                _statusDot.Background = (Brush)Application.Current.Resources["SuccessBrush"];
                _statusLabel.Text = AdminHelper.IsAdministrator() ? "Running (Admin)" : "Engine Running";
                _toggleEngineBtn.Content = "Stop Engine";
            }
            else
            {
                _statusDot.Background = (Brush)Application.Current.Resources["WarningText"];
                _statusLabel.Text = "Engine Stopped";
                _toggleEngineBtn.Content = "Start Engine";
            }
        }

        private void OnToggleEngineClicked(object sender, RoutedEventArgs e)
        {
            if (AnimetaIpc.IsDaemonRunning())
            {
                AnimetaIpc.SignalStop();
                for (int i = 0; i < 25 && AnimetaIpc.IsDaemonRunning(); i++) Thread.Sleep(50);
                SystemEffectsGuard.RestoreAll();
            }
            else
            {
                SaveConfigOnly();
                StartEngineProcess(_adminChk.IsChecked == true);
                for (int i = 0; i < 20 && !AnimetaIpc.IsDaemonRunning(); i++) Thread.Sleep(50);
            }
            RefreshEngineStatusBadge();
        }

        private void StartEngineProcess(bool elevated)
        {
            string exe = Process.GetCurrentProcess().MainModule.FileName;
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = "--daemon \"" + _configPath + "\"",
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = true
            };
            if (elevated && !AdminHelper.IsAdministrator()) psi.Verb = "runas";
            try { Process.Start(psi); } catch { }
        }

        private void OnResetDefaults(object sender, RoutedEventArgs e)
        {
            AnimetaConfig def = new AnimetaConfig();
            _suppressUi = true;
            _enabledChk.IsChecked = def.Enabled;
            SelectComboById(_openCombo, def.OpenAnimation);
            SelectComboById(_minCombo, def.MinimizeAnimation);
            SelectComboById(_closeTbCombo, def.CloseTaskbarAnimation);
            SelectComboById(_closeDestroyCombo, def.CloseDestroyAnimation);
            _openMsCtrl.SetFromConfig(def.OpenDurationMs);
            _minMsCtrl.SetFromConfig(def.MinimizeDurationMs);
            _destroyMsCtrl.SetFromConfig(def.DestroyDurationMs);
            _cfg.CloseDurationMs = def.CloseDurationMs;
            _curveSlider.Value = def.GenieCurveStrength;
            _stripsSlider.Value = def.ShredStrips;
            _suppressNativeChk.IsChecked = def.SuppressNativeMinAnimate;
            _disableShadowsChk.IsChecked = def.DisableWindowShadows;
            _skipFsChk.IsChecked = def.SkipFullscreen;
            _gpuChk.IsChecked = def.PreferDedicatedGpu;
            _autoUpdateChk.IsChecked = def.AutoCheckUpdates;
            _excludedBox.Text = string.Join(", ", def.ExcludedApps.ToArray());
            _suppressUi = false;
            _previewStage.Play(AnimationSlot.Open, ReadWorkingConfig());
        }

        private static void SelectComboById(ComboBox cb, string id)
        {
            for (int i = 0; i < cb.Items.Count; i++)
            {
                ComboBoxItem it = cb.Items[i] as ComboBoxItem;
                if (it != null && string.Equals(it.Tag as string, id, StringComparison.OrdinalIgnoreCase))
                {
                    cb.SelectedIndex = i;
                    return;
                }
            }
        }

        private void OnSaveClicked(object sender, RoutedEventArgs e)
        {
            SaveConfigOnly();
            bool wantStartup = _startupChk.IsChecked == true;
            bool wantElevated = _adminChk.IsChecked == true;
            SyncStartupRegistration(wantStartup, wantElevated);

            bool wantActive = (_enabledChk.IsChecked == true);
            if (!wantActive)
            {
                SystemEffectsGuard.RestoreAll();
            }
            else
            {
                if (!(_suppressNativeChk.IsChecked == true)) SystemEffectsGuard.SyncMinAnimate(false);
                if (!(_disableShadowsChk.IsChecked == true)) SystemEffectsGuard.SyncDropShadow(false);
            }

            bool wasRunning = AnimetaIpc.IsDaemonRunning();
            if (wantElevated != AdminHelper.IsAdministrator() && wasRunning)
            {
                AnimetaIpc.SignalStop();
                for (int i = 0; i < 20 && AnimetaIpc.IsDaemonRunning(); i++) Thread.Sleep(50);
                StartEngineProcess(wantElevated);
            }
            else if (wasRunning)
            {
                AnimetaIpc.SignalReload();
            }
            else if (_enabledChk.IsChecked == true)
            {
                StartEngineProcess(wantElevated);
            }

            RefreshEngineStatusBadge();
            MessageBox.Show(this, "Animeta settings saved and applied!", "Animeta", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SyncStartupRegistration(bool enableStartup, bool elevated)
        {
            string exe = Process.GetCurrentProcess().MainModule.FileName;
            string cmd = "\"" + exe + "\" --daemon \"" + _configPath + "\"";
            try
            {
                if (!enableStartup)
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AnimetaIpc.RunKeyPath, true))
                    {
                        if (k != null) k.DeleteValue(AnimetaIpc.RunValueName, false);
                    }
                    RunProcessHidden("schtasks.exe", "/Delete /TN \"" + AnimetaIpc.TaskName + "\" /F", false);
                    return;
                }

                if (elevated)
                {
                    using (RegistryKey k = Registry.CurrentUser.OpenSubKey(AnimetaIpc.RunKeyPath, true))
                    {
                        if (k != null) k.DeleteValue(AnimetaIpc.RunValueName, false);
                    }
                    string args = "/Create /TN \"" + AnimetaIpc.TaskName + "\" /TR \"" + cmd.Replace("\"", "\\\"") + "\" /SC ONLOGON /RL HIGHEST /F";
                    RunProcessHidden("schtasks.exe", args, !AdminHelper.IsAdministrator());
                }
                else
                {
                    RunProcessHidden("schtasks.exe", "/Delete /TN \"" + AnimetaIpc.TaskName + "\" /F", false);
                    using (RegistryKey k = Registry.CurrentUser.CreateSubKey(AnimetaIpc.RunKeyPath))
                    {
                        if (k != null) k.SetValue(AnimetaIpc.RunValueName, cmd, RegistryValueKind.String);
                    }
                }
            }
            catch { }
        }

        private static void RunProcessHidden(string file, string args, bool runAs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = file,
                    Arguments = args,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    UseShellExecute = true
                };
                if (runAs) psi.Verb = "runas";
                using (Process p = Process.Start(psi))
                {
                    if (p != null) p.WaitForExit(5000);
                }
            }
            catch { }
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Native.SetProcessDpiAwarenessContext(Native.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);

            string cmd = args.Length > 0 ? args[0].ToLowerInvariant() : "";
            string cfgArg = args.Length > 1 ? args[1] : null;

            if (cmd == "--daemon")
            {
                AnimetaEngine engine = new AnimetaEngine(cfgArg);
                return engine.RunDaemon();
            }

            if (cmd == "--stop")
            {
                if (!AnimetaIpc.SignalStop())
                {
                    SystemEffectsGuard.RestoreAll();
                    return 1;
                }
                for (int i = 0; i < 30; i++)
                {
                    if (!AnimetaIpc.IsDaemonRunning()) break;
                    Thread.Sleep(50);
                }
                SystemEffectsGuard.RestoreAll();
                return 0;
            }

            if (cmd == "--reload")
            {
                return AnimetaIpc.SignalReload() ? 0 : 1;
            }

            if (cmd == "--restore-system")
            {
                SystemEffectsGuard.RestoreAll();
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

            if (cmd == "--preview")
            {
                string mode = args.Length > 1 ? args[1].ToLowerInvariant() : "open";
                string pCfgPath = args.Length > 2 ? args[2] : AnimetaConfig.DefaultConfigPath();
                AnimetaConfig cur = AnimetaConfig.Load(pCfgPath);
                AnimationSlot slot = AnimationSlot.Open;
                string preset = cur.OpenAnimation;
                int dur = cur.OpenDurationMs;
                if (mode == "minimize" || mode == "min") { slot = AnimationSlot.Minimize; preset = cur.MinimizeAnimation; dur = cur.MinimizeDurationMs; }
                else if (mode == "close" || mode == "closetaskbar") { slot = AnimationSlot.CloseTaskbar; preset = cur.CloseTaskbarAnimation; dur = cur.CloseDurationMs; }
                else if (mode == "destroy" || mode == "shred") { slot = AnimationSlot.CloseDestroy; preset = cur.CloseDestroyAnimation; dur = cur.DestroyDurationMs; }

                Native.RECT mon, frame, icon;
                AnimetaSettingsWindow.BuildPreviewGeometry(out mon, out frame, out icon);
                WindowSnapshot snap = AnimetaEngine.BuildSyntheticPreviewSnapshot(frame.Width, frame.Height, frame, mon);
                AnimetaSettingsWindow.RunSingleOverlayPreview(snap, icon, slot, preset, dur, cur);
                return 0;
            }

            if (cmd == "--speed" || cmd == "--duration")
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                int ms = -1;
                string slot = "all";
                string sCfgPath = AnimetaConfig.DefaultConfigPath();
                for (int i = 1; i < args.Length; i++)
                {
                    string tok = (args[i] ?? "").Trim();
                    if (tok.Length == 0) continue;
                    int parsed;
                    if (tok.EndsWith(".json", StringComparison.OrdinalIgnoreCase) || File.Exists(tok) || tok.IndexOf('\\') >= 0 || tok.IndexOf('/') >= 0)
                    {
                        sCfgPath = tok;
                    }
                    else if (string.Equals(tok, "default", StringComparison.OrdinalIgnoreCase) || string.Equals(tok, "reset", StringComparison.OrdinalIgnoreCase))
                    {
                        ms = AnimetaConfig.DefaultDurationMs;
                    }
                    else if (int.TryParse(tok, out parsed))
                    {
                        ms = AnimetaConfig.ClampCustomDuration(parsed);
                    }
                    else
                    {
                        slot = tok.ToLowerInvariant();
                    }
                }

                if (ms < 0)
                {
                    Console.WriteLine("Usage: animeta --speed <ms|default> [all|open|minimize|close|destroy] [configPath]");
                    return 2;
                }

                AnimetaConfig cfg = AnimetaConfig.Load(sCfgPath);
                if (slot == "all")
                {
                    cfg.OpenDurationMs = ms;
                    cfg.MinimizeDurationMs = ms;
                    cfg.CloseDurationMs = ms;
                    cfg.DestroyDurationMs = ms;
                }
                else if (slot == "open") cfg.OpenDurationMs = ms;
                else if (slot == "minimize" || slot == "min") cfg.MinimizeDurationMs = ms;
                else if (slot == "close" || slot == "closetaskbar") cfg.CloseDurationMs = ms;
                else if (slot == "destroy" || slot == "shred") cfg.DestroyDurationMs = ms;
                else
                {
                    Console.WriteLine("Unknown animation slot '" + slot + "'. Use: all, open, minimize, close, destroy.");
                    return 2;
                }

                cfg.Save(sCfgPath);
                bool reloaded = AnimetaIpc.IsDaemonRunning() && AnimetaIpc.SignalReload();
                Console.WriteLine(string.Format("Updated {0} animation speed to {1}ms in {2}{3}",
                    slot, ms, sCfgPath, reloaded ? " (reloaded running engine)" : ""));
                return 0;
            }

            if (cmd == "--status")
            {
                if (!Console.IsOutputRedirected) Native.AttachConsole(Native.ATTACH_PARENT_PROCESS);
                string cfgPath = string.IsNullOrEmpty(cfgArg) ? AnimetaConfig.DefaultConfigPath() : cfgArg;
                AnimetaConfig cfg = AnimetaConfig.Load(cfgPath);
                bool running = AnimetaIpc.IsDaemonRunning();
                Console.WriteLine(string.Format(
                    "running={0};enabled={1};open={2};minimize={3};closeTaskbar={4};closeDestroy={5};disableShadows={6};startup={7};elevated={8};openMs={9};minMs={10};closeMs={11};destroyMs={12}",
                    running,
                    cfg.Enabled,
                    cfg.OpenAnimation,
                    cfg.MinimizeAnimation,
                    cfg.CloseTaskbarAnimation,
                    cfg.CloseDestroyAnimation,
                    cfg.DisableWindowShadows,
                    AdminHelper.IsStartupInstalled(),
                    AdminHelper.IsAdminTaskInstalled() || cfg.RunElevated,
                    cfg.OpenDurationMs,
                    cfg.MinimizeDurationMs,
                    cfg.CloseDurationMs,
                    cfg.DestroyDurationMs));
                return 0;
            }

            // Default (double-click animeta.exe) or --gui / --settings -> start daemon if needed and open non-nerd GUI
            string guiCfgPath = string.IsNullOrEmpty(cfgArg) ? AnimetaConfig.DefaultConfigPath() : cfgArg;
            if (!AnimetaIpc.IsDaemonRunning())
            {
                try
                {
                    AnimetaConfig cur = AnimetaConfig.Load(guiCfgPath);
                    if (cur.Enabled)
                    {
                        ProcessStartInfo psi = new ProcessStartInfo
                        {
                            FileName = Process.GetCurrentProcess().MainModule.FileName,
                            Arguments = "--daemon \"" + guiCfgPath + "\"",
                            WindowStyle = ProcessWindowStyle.Hidden,
                            UseShellExecute = true
                        };
                        if (cur.RunElevated && !AdminHelper.IsAdministrator()) psi.Verb = "runas";
                        Process.Start(psi);
                    }
                }
                catch { }
            }

            bool createdGui;
            using (Mutex guiMutex = new Mutex(true, AnimetaIpc.GuiMutexName, out createdGui))
            {
                if (!createdGui) return 0;

                Application app = new Application();
                WinTheme.Refresh(app.Resources);
                AnimetaSettingsWindow win = new AnimetaSettingsWindow(guiCfgPath);
                app.Run(win);
            }
            return 0;
        }
    }
}
