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
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace WindowsTweaks.Shortcuts
{
    internal static class WinTheme
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetColorizationColor(out uint pcrColorization, [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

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
                res["ContentBg"] = new SolidColorBrush(Color.FromArgb(180, 39, 39, 39));
                res["CardBg"] = new SolidColorBrush(Color.FromArgb(220, 45, 45, 45));
                res["CardHoverBg"] = new SolidColorBrush(Color.FromArgb(235, 55, 55, 55));
                res["CardBorder"] = new SolidColorBrush(Color.FromArgb(180, 66, 66, 66));
                res["SubtleBg"] = new SolidColorBrush(Color.FromArgb(180, 56, 56, 56));
                res["SubtleHoverBg"] = new SolidColorBrush(Color.FromArgb(215, 68, 68, 68));
                res["InputBg"] = new SolidColorBrush(Color.FromRgb(45, 45, 45));
                res["InputBorder"] = new SolidColorBrush(Color.FromRgb(78, 78, 78));
                res["KeycapBg"] = new SolidColorBrush(Color.FromRgb(56, 56, 56));
                res["KeycapBorder"] = new SolidColorBrush(Color.FromRgb(82, 82, 82));
                res["NavHoverBg"] = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255));
                res["NavSelectedBg"] = new SolidColorBrush(Color.FromArgb(55, 255, 255, 255));
                res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(200, 200, 200));
                res["TextMuted"] = new SolidColorBrush(Color.FromRgb(148, 148, 148));
                res["DividerBrush"] = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255));
                res["BadgeNeutralBg"] = new SolidColorBrush(Color.FromRgb(64, 64, 64));
                res["WarningBg"] = new SolidColorBrush(Color.FromArgb(55, 252, 185, 0));
                res["WarningBorder"] = new SolidColorBrush(Color.FromRgb(210, 155, 20));
                res["WarningText"] = new SolidColorBrush(Color.FromRgb(255, 224, 130));
                res["DangerText"] = new SolidColorBrush(Color.FromRgb(255, 135, 135));
                res["SuccessBrush"] = new SolidColorBrush(Color.FromRgb(108, 203, 95));
                res["ScrollbarThumbBg"] = new SolidColorBrush(Color.FromArgb(105, 255, 255, 255));
                res["ScrollbarThumbHoverBg"] = new SolidColorBrush(Color.FromArgb(165, 255, 255, 255));
                res["ScrollbarTrackHoverBg"] = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255));
            }
            else
            {
                res["WindowFallbackBg"] = new SolidColorBrush(Color.FromRgb(243, 243, 243));
                res["ContentBg"] = new SolidColorBrush(Color.FromArgb(200, 249, 249, 249));
                res["CardBg"] = new SolidColorBrush(Color.FromArgb(245, 255, 255, 255));
                res["CardHoverBg"] = new SolidColorBrush(Color.FromRgb(246, 246, 246));
                res["CardBorder"] = new SolidColorBrush(Color.FromRgb(229, 229, 229));
                res["SubtleBg"] = new SolidColorBrush(Color.FromRgb(245, 245, 245));
                res["SubtleHoverBg"] = new SolidColorBrush(Color.FromRgb(234, 234, 234));
                res["InputBg"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                res["InputBorder"] = new SolidColorBrush(Color.FromRgb(204, 204, 204));
                res["KeycapBg"] = new SolidColorBrush(Color.FromRgb(243, 243, 243));
                res["KeycapBorder"] = new SolidColorBrush(Color.FromRgb(210, 210, 210));
                res["NavHoverBg"] = new SolidColorBrush(Color.FromArgb(24, 0, 0, 0));
                res["NavSelectedBg"] = new SolidColorBrush(Color.FromArgb(36, 0, 0, 0));
                res["TextPrimary"] = new SolidColorBrush(Color.FromRgb(26, 26, 26));
                res["TextSecondary"] = new SolidColorBrush(Color.FromRgb(92, 92, 92));
                res["TextMuted"] = new SolidColorBrush(Color.FromRgb(122, 122, 122));
                res["DividerBrush"] = new SolidColorBrush(Color.FromArgb(36, 0, 0, 0));
                res["BadgeNeutralBg"] = new SolidColorBrush(Color.FromRgb(237, 237, 237));
                res["WarningBg"] = new SolidColorBrush(Color.FromRgb(255, 244, 206));
                res["WarningBorder"] = new SolidColorBrush(Color.FromRgb(216, 165, 20));
                res["WarningText"] = new SolidColorBrush(Color.FromRgb(125, 86, 0));
                res["DangerText"] = new SolidColorBrush(Color.FromRgb(196, 43, 28));
                res["SuccessBrush"] = new SolidColorBrush(Color.FromRgb(15, 123, 15));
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

        public static void ApplyWindowBackdrop(Window w, Panel rootFallbackTarget)
        {
            IntPtr hwnd = new WindowInteropHelper(w).Handle;
            if (hwnd == IntPtr.Zero) return;

            int dark = IsDark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE

            int corner = 2; // DWMWCP_ROUND
            DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));

            int mica = 2; // DWMSBT_MAINWINDOW
            int hr = DwmSetWindowAttribute(hwnd, 38, ref mica, sizeof(int));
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
                HwndSource hs = HwndSource.FromHwnd(hwnd);
                if (hs != null && hs.CompositionTarget != null) hs.CompositionTarget.BackgroundColor = IsDark ? Color.FromRgb(32, 32, 32) : Color.FromRgb(243, 243, 243);
            }
        }

        public static Style CreateToggleSwitchStyle()
        {
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='CheckBox'>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='CheckBox'>" +
                "        <Grid Width='42' Height='22' Background='Transparent'>" +
                "          <Border x:Name='Track' CornerRadius='11' BorderThickness='1' " +
                "                  Background='{DynamicResource SubtleBg}' BorderBrush='{DynamicResource TextMuted}'/>" +
                "          <Ellipse x:Name='Thumb' Width='12' Height='12' HorizontalAlignment='Left' VerticalAlignment='Center' " +
                "                   Margin='5,0,0,0' Fill='{DynamicResource TextSecondary}'/>" +
                "        </Grid>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsMouseOver' Value='True'>" +
                "            <Setter TargetName='Track' Property='Background' Value='{DynamicResource SubtleHoverBg}'/>" +
                "          </Trigger>" +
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
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style CreateFluentButtonStyle(bool primary)
        {
            string bg = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource SubtleBg}";
            string hoverBg = primary ? "{DynamicResource AccentHoverBrush}" : "{DynamicResource SubtleHoverBg}";
            string fg = primary ? "{DynamicResource AccentTextBrush}" : "{DynamicResource TextPrimary}";
            string border = primary ? "{DynamicResource AccentBrush}" : "{DynamicResource CardBorder}";

            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "  <Setter Property='Background' Value='" + bg + "'/>" +
                "  <Setter Property='Foreground' Value='" + fg + "'/>" +
                "  <Setter Property='BorderBrush' Value='" + border + "'/>" +
                "  <Setter Property='BorderThickness' Value='1'/>" +
                "  <Setter Property='Padding' Value='12,6'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' " +
                "                BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' " +
                "                Padding='{TemplateBinding Padding}'>" +
                "          <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsMouseOver' Value='True'>" +
                "            <Setter TargetName='Bd' Property='Background' Value='" + hoverBg + "'/>" +
                "          </Trigger>" +
                "          <Trigger Property='IsEnabled' Value='False'>" +
                "            <Setter TargetName='Bd' Property='Opacity' Value='0.45'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style CreateFluentTextBoxStyle()
        {
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='TextBox'>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='CaretBrush' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='BorderThickness' Value='1,1,1,1.5'/>" +
                "  <Setter Property='Padding' Value='10,6'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='TextBox'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' " +
                "                BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'>" +
                "          <ScrollViewer x:Name='PART_ContentHost' Margin='2,0' VerticalAlignment='Center'/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsKeyboardFocused' Value='True'>" +
                "            <Setter TargetName='Bd' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Bd' Property='BorderThickness' Value='1,1,1,2'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style CreateFluentCheckBoxStyle()
        {
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='CheckBox'>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='CheckBox'>" +
                "        <StackPanel Orientation='Horizontal' Background='Transparent'>" +
                "          <Border x:Name='Box' Width='18' Height='18' CornerRadius='4' BorderThickness='1' " +
                "                  BorderBrush='{DynamicResource TextMuted}' Background='{DynamicResource InputBg}' VerticalAlignment='Center'>" +
                "            <Path x:Name='Tick' Data='M 3,9 L 7,13 L 14,5' Stroke='{DynamicResource AccentTextBrush}' StrokeThickness='2' Visibility='Collapsed'/>" +
                "          </Border>" +
                "          <ContentPresenter Margin='8,0,0,0' VerticalAlignment='Center'/>" +
                "        </StackPanel>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsChecked' Value='True'>" +
                "            <Setter TargetName='Box' Property='Background' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Box' Property='BorderBrush' Value='{DynamicResource AccentBrush}'/>" +
                "            <Setter TargetName='Tick' Property='Visibility' Value='Visible'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        public static Style CreateFluentComboBoxStyle()
        {
            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ComboBox'>" +
                "  <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "  <Setter Property='Background' Value='{DynamicResource InputBg}'/>" +
                "  <Setter Property='BorderBrush' Value='{DynamicResource InputBorder}'/>" +
                "  <Setter Property='BorderThickness' Value='1'/>" +
                "  <Setter Property='Padding' Value='10,6'/>" +
                "  <Setter Property='FontSize' Value='13'/>" +
                "  <Setter Property='Cursor' Value='Hand'/>" +
                "  <Setter Property='ItemContainerStyle'>" +
                "    <Setter.Value>" +
                "      <Style TargetType='ComboBoxItem'>" +
                "        <Setter Property='Foreground' Value='{DynamicResource TextPrimary}'/>" +
                "        <Setter Property='Background' Value='Transparent'/>" +
                "        <Setter Property='Padding' Value='10,6'/>" +
                "        <Setter Property='Template'>" +
                "          <Setter.Value>" +
                "            <ControlTemplate TargetType='ComboBoxItem'>" +
                "              <Border x:Name='Bd' CornerRadius='4' Margin='3,1' Padding='{TemplateBinding Padding}' Background='{TemplateBinding Background}'>" +
                "                <ContentPresenter/>" +
                "              </Border>" +
                "              <ControlTemplate.Triggers>" +
                "                <Trigger Property='IsHighlighted' Value='True'>" +
                "                  <Setter TargetName='Bd' Property='Background' Value='{DynamicResource SubtleHoverBg}'/>" +
                "                </Trigger>" +
                "                <Trigger Property='IsSelected' Value='True'>" +
                "                  <Setter TargetName='Bd' Property='Background' Value='{DynamicResource NavSelectedBg}'/>" +
                "                </Trigger>" +
                "              </ControlTemplate.Triggers>" +
                "            </ControlTemplate>" +
                "          </Setter.Value>" +
                "        </Setter>" +
                "      </Style>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='ComboBox'>" +
                "        <Grid>" +
                "          <ToggleButton x:Name='ToggleButton' Focusable='False' ClickMode='Press' " +
                "                        IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>" +
                "            <ToggleButton.Template>" +
                "              <ControlTemplate TargetType='ToggleButton'>" +
                "                <Border x:Name='Bd' CornerRadius='5' Background='{DynamicResource InputBg}' BorderBrush='{DynamicResource InputBorder}' BorderThickness='1' Padding='10,6'>" +
                "                  <Grid>" +
                "                    <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>" +
                "                    <Path Grid.Column='1' Data='M 0,0 L 4,4 L 8,0' Stroke='{DynamicResource TextSecondary}' StrokeThickness='1.5' VerticalAlignment='Center' Margin='8,0,0,0'/>" +
                "                  </Grid>" +
                "                </Border>" +
                "                <ControlTemplate.Triggers>" +
                "                  <Trigger Property='IsMouseOver' Value='True'>" +
                "                    <Setter TargetName='Bd' Property='Background' Value='{DynamicResource SubtleHoverBg}'/>" +
                "                  </Trigger>" +
                "                </ControlTemplate.Triggers>" +
                "              </ControlTemplate>" +
                "            </ToggleButton.Template>" +
                "          </ToggleButton>" +
                "          <ContentPresenter IsHitTestVisible='False' Content='{TemplateBinding SelectionBoxItem}' " +
                "                            ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}' " +
                "                            Margin='10,6,28,6' VerticalAlignment='Center' HorizontalAlignment='Left'/>" +
                "          <Popup x:Name='Popup' Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}' AllowsTransparency='True' Focusable='False' PopupAnimation='Slide'>\n" +
                "            <Border MinWidth='{TemplateBinding ActualWidth}' MaxHeight='240' Margin='0,2,0,0' CornerRadius='6' BorderThickness='1' \n" +
                "                    Background='{DynamicResource InputBg}' BorderBrush='{DynamicResource CardBorder}' Padding='2,4'>" +
                "              <ScrollViewer VerticalScrollBarVisibility='Auto'>" +
                "                <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Contained'/>" +
                "              </ScrollViewer>" +
                "            </Border>" +
                "          </Popup>" +
                "        </Grid>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>";
            return (Style)XamlReader.Parse(xaml);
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
                            baseColor = Color.FromRgb((byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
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
                    bool opaque;
                    if (DwmGetColorizationColor(out argb, out opaque) == 0)
                    {
                        baseColor = Color.FromRgb((byte)((argb >> 16) & 0xFF), (byte)((argb >> 8) & 0xFF), (byte)(argb & 0xFF));
                        found = true;
                    }
                }
                catch { }
            }

            if (!found)
            {
                baseColor = SystemParameters.WindowGlassColor;
            }

            if (isDark)
            {
                double lum = (0.299 * baseColor.R + 0.587 * baseColor.G + 0.114 * baseColor.B) / 255.0;
                if (lum < 0.52)
                {
                    baseColor = Blend(baseColor, Colors.White, 0.38);
                }
            }
            return baseColor;
        }

        private static Color Blend(Color a, Color b, double t)
        {
            return Color.FromRgb(
                (byte)Math.Max(0, Math.Min(255, a.R + (b.R - a.R) * t)),
                (byte)Math.Max(0, Math.Min(255, a.G + (b.G - a.G) * t)),
                (byte)Math.Max(0, Math.Min(255, a.B + (b.B - a.B) * t)));
        }
    }

    internal sealed class KeyRecorderHook : IDisposable
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public long p0;
            [FieldOffset(8)] public long p1;
            [FieldOffset(16)] public long p2;
            [FieldOffset(24)] public long p3;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint SendInput(uint nInputs, [MarshalAs(UnmanagedType.LPArray), In] INPUT[] pInputs, int cbSize);

        private static void SendMaskKey()
        {
            INPUT[] arr = new INPUT[2];
            arr[0].type = 1;
            arr[0].u.ki.wVk = 0xFF;
            arr[0].u.ki.dwFlags = 0;
            arr[1].type = 1;
            arr[1].u.ki.wVk = 0xFF;
            arr[1].u.ki.dwFlags = 2;
            SendInput(2, arr, Marshal.SizeOf(typeof(INPUT)));
        }

        private IntPtr _hook = IntPtr.Zero;
        private HookProc _proc;
        private bool _win, _ctrl, _alt, _shift;
        private uint _capturedVk;

        public event Action<string, bool> Recorded;

        public void Start()
        {
            if (_hook != IntPtr.Zero) return;
            _win = _ctrl = _alt = _shift = false;
            _capturedVk = 0;
            _proc = Callback;
            _hook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(null), 0);
        }

        public void Stop()
        {
            if (_hook != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hook);
                _hook = IntPtr.Zero;
            }
        }

        private IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                KBDLLHOOKSTRUCT kb = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                int m = wParam.ToInt32();
                bool isDown = (m == WM_KEYDOWN || m == WM_SYSKEYDOWN);
                bool isUp = (m == WM_KEYUP || m == WM_SYSKEYUP);
                uint vk = kb.vkCode;

                if (vk == 0x5B || vk == 0x5C)
                {
                    _win = isDown;
                    RaisePreview(false);
                    return new IntPtr(1);
                }
                if (vk == 0x11 || vk == 0xA2 || vk == 0xA3)
                {
                    _ctrl = isDown;
                    RaisePreview(false);
                    return new IntPtr(1);
                }
                if (vk == 0x12 || vk == 0xA4 || vk == 0xA5)
                {
                    _alt = isDown;
                    RaisePreview(false);
                    return new IntPtr(1);
                }
                if (vk == 0x10 || vk == 0xA0 || vk == 0xA1)
                {
                    _shift = isDown;
                    RaisePreview(false);
                    return new IntPtr(1);
                }

                if (isDown)
                {
                    if (_win || _alt) SendMaskKey();
                    if (vk == 0x1B && !_win && !_ctrl && !_alt && !_shift)
                    {
                        Stop();
                        if (Recorded != null) Recorded("", true);
                        return new IntPtr(1);
                    }
                    _capturedVk = vk;
                    string combo = HotkeyHelper.Format(_win, _ctrl, _alt, _shift, vk);
                    Stop();
                    if (Recorded != null) Recorded(combo, true);
                    return new IntPtr(1);
                }
                if (isUp && _capturedVk == vk)
                {
                    return new IntPtr(1);
                }
            }
            return CallNextHookEx(_hook, nCode, wParam, lParam);
        }

        private void RaisePreview(bool done)
        {
            List<string> mods = new List<string>();
            if (_win) mods.Add("Win");
            if (_ctrl) mods.Add("Ctrl");
            if (_alt) mods.Add("Alt");
            if (_shift) mods.Add("Shift");
            if (Recorded != null) Recorded(string.Join("+", mods.ToArray()), done);
        }

        public void Dispose()
        {
            Stop();
        }
    }

    internal static class UiHelpers
    {
        public static FontFamily IconFont
        {
            get { return new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"); }
        }

        public static FontFamily TextFont
        {
            get { return new FontFamily("Segoe UI Variable Text, Segoe UI"); }
        }

        public static UIElement BuildKeycaps(string hotkey)
        {
            StackPanel sp = new StackPanel();
            sp.Orientation = Orientation.Horizontal;
            sp.VerticalAlignment = VerticalAlignment.Center;

            string[] caps = HotkeyHelper.SplitKeycaps(hotkey);
            if (caps.Length == 0)
            {
                TextBlock none = new TextBlock();
                none.Text = "None";
                none.FontSize = 12;
                none.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                sp.Children.Add(none);
                return sp;
            }

            for (int i = 0; i < caps.Length; i++)
            {
                if (i > 0)
                {
                    TextBlock plus = new TextBlock();
                    plus.Text = "+";
                    plus.Margin = new Thickness(4, 0, 4, 0);
                    plus.VerticalAlignment = VerticalAlignment.Center;
                    plus.FontSize = 11;
                    plus.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                    sp.Children.Add(plus);
                }

                Border cap = new Border();
                cap.CornerRadius = new CornerRadius(4);
                cap.Padding = new Thickness(8, 3, 8, 3);
                cap.BorderThickness = new Thickness(1, 1, 1, 2);
                cap.SetResourceReference(Border.BackgroundProperty, "KeycapBg");
                cap.SetResourceReference(Border.BorderBrushProperty, "KeycapBorder");

                TextBlock txt = new TextBlock();
                txt.Text = caps[i];
                txt.FontSize = 12;
                txt.FontWeight = FontWeights.SemiBold;
                txt.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
                cap.Child = txt;
                sp.Children.Add(cap);
            }
            return sp;
        }

        public static Border BuildBadge(string text, string bgResource, string fgResource)
        {
            Border b = new Border();
            b.CornerRadius = new CornerRadius(4);
            b.Padding = new Thickness(7, 2, 7, 2);
            b.Margin = new Thickness(8, 0, 0, 0);
            b.VerticalAlignment = VerticalAlignment.Center;
            b.SetResourceReference(Border.BackgroundProperty, bgResource);

            TextBlock t = new TextBlock();
            t.Text = text;
            t.FontSize = 11;
            t.FontWeight = FontWeights.SemiBold;
            t.SetResourceReference(TextBlock.ForegroundProperty, fgResource);
            b.Child = t;
            return b;
        }

        public static string DescribeAction(ShortcutEntry e)
        {
            if (!e.Enabled) return "Disabled";
            if (string.Equals(e.ActionType, ShortcutActionType.BuiltIn, StringComparison.OrdinalIgnoreCase))
            {
                if (e.IsBuiltIn && string.Equals(HotkeyHelper.Normalize(e.Hotkey), HotkeyHelper.Normalize(e.DefaultHotkey), StringComparison.OrdinalIgnoreCase))
                    return "Windows Default";
                return "Trigger " + e.ActionValue;
            }
            if (string.Equals(e.ActionType, ShortcutActionType.LaunchApp, StringComparison.OrdinalIgnoreCase))
            {
                string file = string.IsNullOrEmpty(e.ActionValue) ? "" : System.IO.Path.GetFileName(e.ActionValue);
                if (string.IsNullOrEmpty(file)) file = e.ActionValue;
                return "App: " + file;
            }
            if (string.Equals(e.ActionType, ShortcutActionType.RunCommand, StringComparison.OrdinalIgnoreCase))
            {
                string s = (e.ActionValue ?? "").Trim();
                if (s.Length > 28) s = s.Substring(0, 28) + "...";
                return "Cmd: " + s;
            }
            if (string.Equals(e.ActionType, ShortcutActionType.SendKeys, StringComparison.OrdinalIgnoreCase))
            {
                return "Keys: " + e.ActionValue;
            }
            if (string.Equals(e.ActionType, ShortcutActionType.WindowAction, StringComparison.OrdinalIgnoreCase))
            {
                return "Window: " + e.ActionValue;
            }
            if (string.Equals(e.ActionType, ShortcutActionType.SystemAction, StringComparison.OrdinalIgnoreCase))
            {
                return "System: " + e.ActionValue;
            }
            return e.ActionType;
        }
    }

    internal sealed class ShortcutEditorDialog : Window
    {
        private readonly ShortcutEntry _working;
        private readonly List<ShortcutEntry> _allEntries;
        private readonly KeyRecorderHook _triggerRecorder = new KeyRecorderHook();
        private readonly KeyRecorderHook _targetRecorder = new KeyRecorderHook();
        private bool _recordingTrigger;
        private bool _recordingTarget;

        private Grid _rootGrid;
        private TextBox _nameBox;
        private ComboBox _categoryBox;
        private ContentControl _hotkeyPreview;
        private Button _recordTriggerBtn;
        private ComboBox _actionTypeBox;
        private StackPanel _actionDetailsPanel;
        private TextBox _appPathBox;
        private TextBox _appArgsBox;
        private TextBox _cmdBox;
        private ContentControl _targetKeyPreview;
        private Button _recordTargetBtn;
        private ComboBox _presetActionBox;
        private CheckBox _adminCheck;
        private CheckBox _hiddenCheck;
        private CheckBox _suppressOrigCheck;
        private Border _warningBanner;
        private TextBlock _warningText;
        private Button _saveBtn;

        public ShortcutEntry Result { get; private set; }

        public ShortcutEditorDialog(ShortcutEntry source, List<ShortcutEntry> allEntries, Window owner)
        {
            _working = source != null ? source.Clone() : new ShortcutEntry();
            _allEntries = allEntries;

            Owner = owner;
            Title = source != null ? "Edit Shortcut" : "Add Shortcut";
            Width = 540;
            Height = 610;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            FontFamily = UiHelpers.TextFont;

            BuildUi();
            SourceInitialized += delegate { WinTheme.ApplyWindowBackdrop(this, _rootGrid); };
            Closed += delegate { _triggerRecorder.Dispose(); _targetRecorder.Dispose(); };
            _triggerRecorder.Recorded += OnTriggerRecorded;
            _targetRecorder.Recorded += OnTargetRecorded;
        }

        private void BuildUi()
        {
            _rootGrid = new Grid();
            _rootGrid.Margin = new Thickness(22, 18, 22, 18);
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ScrollViewer scroll = new ScrollViewer();
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            Grid.SetRow(scroll, 0);

            StackPanel stack = new StackPanel();
            scroll.Content = stack;
            _rootGrid.Children.Add(scroll);

            TextBlock heading = new TextBlock();
            heading.Text = string.IsNullOrEmpty(_working.Id) ? "Add Custom Shortcut" : "Customize Shortcut";
            heading.FontSize = 20;
            heading.FontWeight = FontWeights.SemiBold;
            heading.Margin = new Thickness(0, 0, 0, 14);
            heading.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            stack.Children.Add(heading);

            stack.Children.Add(MakeLabel("Name"));
            _nameBox = new TextBox { Text = _working.Name, Style = WinTheme.CreateFluentTextBoxStyle(), Margin = new Thickness(0, 0, 0, 12) };
            stack.Children.Add(_nameBox);

            stack.Children.Add(MakeLabel("Category"));
            _categoryBox = new ComboBox { Style = WinTheme.CreateFluentComboBoxStyle(), Margin = new Thickness(0, 0, 0, 12) };
            string[] cats = new string[] { "Custom", "System & Shell", "Window Management", "Virtual Desktops", "Capture & Access", "Taskbar" };
            for (int i = 0; i < cats.Length; i++) _categoryBox.Items.Add(cats[i]);
            _categoryBox.SelectedItem = Array.IndexOf(cats, _working.Category) >= 0 ? _working.Category : "Custom";
            stack.Children.Add(_categoryBox);

            stack.Children.Add(MakeLabel("Trigger Hotkey"));
            Border hkCard = MakeFieldCard();
            Grid hkGrid = new Grid();
            hkGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hkGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _hotkeyPreview = new ContentControl { Content = UiHelpers.BuildKeycaps(_working.Hotkey), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(_hotkeyPreview, 0);
            _recordTriggerBtn = new Button { Content = "Record shortcut", Style = WinTheme.CreateFluentButtonStyle(false) };
            _recordTriggerBtn.Click += delegate { ToggleTriggerRecording(); };
            Grid.SetColumn(_recordTriggerBtn, 1);
            hkGrid.Children.Add(_hotkeyPreview);
            hkGrid.Children.Add(_recordTriggerBtn);
            hkCard.Child = hkGrid;
            stack.Children.Add(hkCard);

            stack.Children.Add(MakeLabel("Action"));
            _actionTypeBox = new ComboBox { Style = WinTheme.CreateFluentComboBoxStyle(), Margin = new Thickness(0, 0, 0, 10) };
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "Built-in Windows Action", Tag = ShortcutActionType.BuiltIn });
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "Launch App / File / URL", Tag = ShortcutActionType.LaunchApp });
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "Run PowerShell Command", Tag = ShortcutActionType.RunCommand });
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "Send Key Combo (Remap)", Tag = ShortcutActionType.SendKeys });
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "Window Control", Tag = ShortcutActionType.WindowAction });
            _actionTypeBox.Items.Add(new ComboBoxItem { Content = "System / Media Action", Tag = ShortcutActionType.SystemAction });
            SelectActionType(_working.ActionType);
            _actionTypeBox.SelectionChanged += delegate { RebuildActionDetails(); ValidateState(); };
            stack.Children.Add(_actionTypeBox);

            _actionDetailsPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
            stack.Children.Add(_actionDetailsPanel);

            if (_working.IsBuiltIn)
            {
                _suppressOrigCheck = new CheckBox
                {
                    Content = "Disable original Windows shortcut (" + _working.DefaultHotkey + ") when remapped",
                    IsChecked = _working.SuppressOriginalOnRemap,
                    Style = WinTheme.CreateFluentCheckBoxStyle(),
                    Margin = new Thickness(0, 4, 0, 10)
                };
                stack.Children.Add(_suppressOrigCheck);
            }

            _warningBanner = new Border
            {
                CornerRadius = new CornerRadius(5),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 4, 0, 8),
                Visibility = Visibility.Collapsed
            };
            _warningBanner.SetResourceReference(Border.BackgroundProperty, "WarningBg");
            _warningBanner.SetResourceReference(Border.BorderBrushProperty, "WarningBorder");
            _warningText = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 12 };
            _warningText.SetResourceReference(TextBlock.ForegroundProperty, "WarningText");
            _warningBanner.Child = _warningText;
            stack.Children.Add(_warningBanner);

            // Footer buttons
            StackPanel footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            Grid.SetRow(footer, 1);

            Button cancelBtn = new Button { Content = "Cancel", Style = WinTheme.CreateFluentButtonStyle(false), Margin = new Thickness(0, 0, 8, 0), MinWidth = 88 };
            cancelBtn.Click += delegate { DialogResult = false; Close(); };
            _saveBtn = new Button { Content = "Save", Style = WinTheme.CreateFluentButtonStyle(true), MinWidth = 88 };
            _saveBtn.Click += OnSaveClicked;
            footer.Children.Add(cancelBtn);
            footer.Children.Add(_saveBtn);
            _rootGrid.Children.Add(footer);

            Content = _rootGrid;
            RebuildActionDetails();
            ValidateState();
        }

        private TextBlock MakeLabel(string text)
        {
            TextBlock tb = new TextBlock { Text = text, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 5) };
            tb.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            return tb;
        }

        private Border MakeFieldCard()
        {
            Border b = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 12) };
            b.SetResourceReference(Border.BackgroundProperty, "CardBg");
            b.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            return b;
        }

        private void SelectActionType(string type)
        {
            for (int i = 0; i < _actionTypeBox.Items.Count; i++)
            {
                ComboBoxItem item = (ComboBoxItem)_actionTypeBox.Items[i];
                if (string.Equals((string)item.Tag, type, StringComparison.OrdinalIgnoreCase))
                {
                    _actionTypeBox.SelectedIndex = i;
                    return;
                }
            }
            _actionTypeBox.SelectedIndex = 1;
        }

        private string CurrentActionType
        {
            get
            {
                ComboBoxItem item = _actionTypeBox.SelectedItem as ComboBoxItem;
                return item != null ? (string)item.Tag : ShortcutActionType.LaunchApp;
            }
        }

        private void RebuildActionDetails()
        {
            _actionDetailsPanel.Children.Clear();
            string type = CurrentActionType;

            if (type == ShortcutActionType.BuiltIn || type == ShortcutActionType.SendKeys)
            {
                _actionDetailsPanel.Children.Add(MakeLabel(type == ShortcutActionType.BuiltIn ? "Target Windows Shortcut to Trigger" : "Target Key Combo to Send"));
                Border c = MakeFieldCard();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                string val = string.IsNullOrEmpty(_working.ActionValue) && _working.IsBuiltIn ? _working.DefaultHotkey : _working.ActionValue;
                _targetKeyPreview = new ContentControl { Content = UiHelpers.BuildKeycaps(val), VerticalAlignment = VerticalAlignment.Center };
                _working.ActionValue = val;
                _recordTargetBtn = new Button { Content = "Record keys", Style = WinTheme.CreateFluentButtonStyle(false) };
                _recordTargetBtn.Click += delegate { ToggleTargetRecording(); };
                Grid.SetColumn(_targetKeyPreview, 0);
                Grid.SetColumn(_recordTargetBtn, 1);
                g.Children.Add(_targetKeyPreview);
                g.Children.Add(_recordTargetBtn);
                c.Child = g;
                _actionDetailsPanel.Children.Add(c);
            }
            else if (type == ShortcutActionType.LaunchApp)
            {
                _actionDetailsPanel.Children.Add(MakeLabel("Application Path, File, or URL"));
                Grid row = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                _appPathBox = new TextBox { Text = _working.ActionType == ShortcutActionType.LaunchApp ? _working.ActionValue : "", Style = WinTheme.CreateFluentTextBoxStyle(), Margin = new Thickness(0, 0, 8, 0) };
                Button browse = new Button { Content = "Browse...", Style = WinTheme.CreateFluentButtonStyle(false) };
                browse.Click += delegate
                {
                    OpenFileDialog dlg = new OpenFileDialog { Filter = "Programs & Scripts|*.exe;*.bat;*.cmd;*.ps1;*.lnk|All Files|*.*" };
                    if (dlg.ShowDialog(this) == true) _appPathBox.Text = dlg.FileName;
                };
                Grid.SetColumn(_appPathBox, 0);
                Grid.SetColumn(browse, 1);
                row.Children.Add(_appPathBox);
                row.Children.Add(browse);
                _actionDetailsPanel.Children.Add(row);

                _actionDetailsPanel.Children.Add(MakeLabel("Arguments (optional)"));
                _appArgsBox = new TextBox { Text = _working.ActionArgs ?? "", Style = WinTheme.CreateFluentTextBoxStyle(), Margin = new Thickness(0, 0, 0, 10) };
                _actionDetailsPanel.Children.Add(_appArgsBox);

                _adminCheck = new CheckBox { Content = "Run as Administrator", IsChecked = _working.RunAsAdmin, Style = WinTheme.CreateFluentCheckBoxStyle(), Margin = new Thickness(0, 0, 0, 6) };
                _hiddenCheck = new CheckBox { Content = "Start hidden", IsChecked = _working.RunHidden, Style = WinTheme.CreateFluentCheckBoxStyle() };
                _actionDetailsPanel.Children.Add(_adminCheck);
                _actionDetailsPanel.Children.Add(_hiddenCheck);
            }
            else if (type == ShortcutActionType.RunCommand)
            {
                _actionDetailsPanel.Children.Add(MakeLabel("PowerShell Command"));
                _cmdBox = new TextBox { Text = _working.ActionType == ShortcutActionType.RunCommand ? _working.ActionValue : "", Style = WinTheme.CreateFluentTextBoxStyle(), Margin = new Thickness(0, 0, 0, 10) };
                _actionDetailsPanel.Children.Add(_cmdBox);

                _hiddenCheck = new CheckBox { Content = "Run hidden (no terminal window)", IsChecked = _working.RunHidden, Style = WinTheme.CreateFluentCheckBoxStyle(), Margin = new Thickness(0, 0, 0, 6) };
                _adminCheck = new CheckBox { Content = "Run as Administrator", IsChecked = _working.RunAsAdmin, Style = WinTheme.CreateFluentCheckBoxStyle() };
                _actionDetailsPanel.Children.Add(_hiddenCheck);
                _actionDetailsPanel.Children.Add(_adminCheck);
            }
            else if (type == ShortcutActionType.WindowAction)
            {
                _actionDetailsPanel.Children.Add(MakeLabel("Window Action"));
                _presetActionBox = new ComboBox { Style = WinTheme.CreateFluentComboBoxStyle() };
                string[,] items = new string[,]
                {
                    { "CloseWindow", "Close Active Window" },
                    { "MinimizeWindow", "Minimize Active Window" },
                    { "ToggleMaximize", "Maximize / Restore Active Window" },
                    { "ToggleAlwaysOnTop", "Toggle Always on Top" },
                    { "CenterWindow", "Center Active Window on Monitor" }
                };
                PopulatePresetBox(items);
                _actionDetailsPanel.Children.Add(_presetActionBox);
            }
            else if (type == ShortcutActionType.SystemAction)
            {
                _actionDetailsPanel.Children.Add(MakeLabel("System / Media Action"));
                _presetActionBox = new ComboBox { Style = WinTheme.CreateFluentComboBoxStyle() };
                string[,] items = new string[,]
                {
                    { "VolumeUp", "Volume Up" },
                    { "VolumeDown", "Volume Down" },
                    { "VolumeMute", "Mute / Unmute Audio" },
                    { "MediaPlayPause", "Media Play / Pause" },
                    { "MediaNext", "Media Next Track" },
                    { "MediaPrev", "Media Previous Track" },
                    { "LockPC", "Lock PC" },
                    { "SleepDisplay", "Turn Off Display" },
                    { "RestartExplorer", "Restart Windows Explorer" }
                };
                PopulatePresetBox(items);
                _actionDetailsPanel.Children.Add(_presetActionBox);
            }
        }

        private void PopulatePresetBox(string[,] items)
        {
            int sel = 0;
            for (int i = 0; i < items.GetLength(0); i++)
            {
                _presetActionBox.Items.Add(new ComboBoxItem { Tag = items[i, 0], Content = items[i, 1] });
                if (string.Equals(items[i, 0], _working.ActionValue, StringComparison.OrdinalIgnoreCase)) sel = i;
            }
            _presetActionBox.SelectedIndex = sel;
        }

        private void ToggleTriggerRecording()
        {
            if (_recordingTarget) StopTargetRecording();
            if (_recordingTrigger)
            {
                _recordingTrigger = false;
                _triggerRecorder.Stop();
                _recordTriggerBtn.Content = "Record shortcut";
                _hotkeyPreview.Content = UiHelpers.BuildKeycaps(_working.Hotkey);
            }
            else
            {
                _recordingTrigger = true;
                _recordTriggerBtn.Content = "Press keys... (Esc cancel)";
                _triggerRecorder.Start();
            }
        }

        private void StopTargetRecording()
        {
            _recordingTarget = false;
            _targetRecorder.Stop();
            if (_recordTargetBtn != null) _recordTargetBtn.Content = "Record keys";
        }

        private void ToggleTargetRecording()
        {
            if (_recordingTrigger) ToggleTriggerRecording();
            if (_recordingTarget)
            {
                StopTargetRecording();
                if (_targetKeyPreview != null) _targetKeyPreview.Content = UiHelpers.BuildKeycaps(_working.ActionValue);
            }
            else
            {
                _recordingTarget = true;
                _recordTargetBtn.Content = "Press keys...";
                _targetRecorder.Start();
            }
        }

        private void OnTriggerRecorded(string combo, bool done)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (!done)
                {
                    TextBlock tb = new TextBlock { Text = string.IsNullOrEmpty(combo) ? "Listening..." : combo + "+...", FontSize = 12 };
                    tb.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                    _hotkeyPreview.Content = tb;
                    return;
                }
                _recordingTrigger = false;
                _recordTriggerBtn.Content = "Record shortcut";
                if (!string.IsNullOrEmpty(combo)) _working.Hotkey = combo;
                _hotkeyPreview.Content = UiHelpers.BuildKeycaps(_working.Hotkey);
                ValidateState();
            }));
        }

        private void OnTargetRecorded(string combo, bool done)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (!done)
                {
                    TextBlock tb = new TextBlock { Text = string.IsNullOrEmpty(combo) ? "Listening..." : combo + "+...", FontSize = 12 };
                    tb.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                    if (_targetKeyPreview != null) _targetKeyPreview.Content = tb;
                    return;
                }
                _recordingTarget = false;
                if (_recordTargetBtn != null) _recordTargetBtn.Content = "Record keys";
                if (!string.IsNullOrEmpty(combo)) _working.ActionValue = combo;
                if (_targetKeyPreview != null) _targetKeyPreview.Content = UiHelpers.BuildKeycaps(_working.ActionValue);
                ValidateState();
            }));
        }

        private bool ValidateState()
        {
            List<string> warnings = new List<string>();
            bool blocked = false;
            string norm = HotkeyHelper.Normalize(_working.Hotkey);

            if (!string.IsNullOrEmpty(norm) && (_working.Enabled || string.IsNullOrEmpty(_working.Id)))
            {
                string conflictMsg = ShortcutStore.GetBlockingConflictMessage(_allEntries, norm, _working.Id, MainWindow.IsWorkspaceDaemonRunning());
                if (!string.IsNullOrEmpty(conflictMsg))
                {
                    warnings.Add("Blocked: " + conflictMsg);
                    blocked = true;
                }
            }

            if (_working.Protected && (!string.Equals(norm, HotkeyHelper.Normalize(_working.DefaultHotkey), StringComparison.OrdinalIgnoreCase) || CurrentActionType != ShortcutActionType.BuiltIn))
            {
                warnings.Add("Protected system shortcut: overriding " + _working.DefaultHotkey + " can change core Windows behavior.");
            }

            if (warnings.Count > 0)
            {
                _warningText.Text = string.Join(" ", warnings.ToArray());
                _warningBanner.Visibility = Visibility.Visible;
            }
            else
            {
                _warningBanner.Visibility = Visibility.Collapsed;
            }

            if (_saveBtn != null) _saveBtn.IsEnabled = !blocked;
            return !blocked;
        }

        private void OnSaveClicked(object sender, RoutedEventArgs e)
        {
            string name = (_nameBox.Text ?? "").Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "Please enter a shortcut name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ParsedHotkey trig = HotkeyHelper.Parse(_working.Hotkey);
            if (trig == null)
            {
                MessageBox.Show(this, "Please record a valid trigger hotkey (modifier + non-modifier key, or a single non-modifier key).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_working.Enabled || string.IsNullOrEmpty(_working.Id))
            {
                string conflictMsg = ShortcutStore.GetBlockingConflictMessage(_allEntries, trig.Normalized, _working.Id, MainWindow.IsWorkspaceDaemonRunning());
                if (!string.IsNullOrEmpty(conflictMsg))
                {
                    MessageBox.Show(this, conflictMsg, "Shortcut Conflict", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            string type = CurrentActionType;
            _working.Name = name;
            _working.Category = _categoryBox.SelectedItem != null ? _categoryBox.SelectedItem.ToString() : "Custom";
            _working.Hotkey = trig.Normalized;
            _working.ActionType = type;

            if (type == ShortcutActionType.BuiltIn || type == ShortcutActionType.SendKeys)
            {
                ParsedHotkey tgt = HotkeyHelper.Parse(_working.ActionValue);
                if (tgt == null)
                {
                    MessageBox.Show(this, "Please record a valid target key combination.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _working.ActionValue = tgt.Normalized;
                _working.ActionArgs = "";
            }
            else if (type == ShortcutActionType.LaunchApp)
            {
                string path = (_appPathBox.Text ?? "").Trim();
                if (path.Length == 0)
                {
                    MessageBox.Show(this, "Please enter or browse to an application, file, or URL.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _working.ActionValue = path;
                _working.ActionArgs = (_appArgsBox.Text ?? "").Trim();
                _working.RunAsAdmin = _adminCheck.IsChecked == true;
                _working.RunHidden = _hiddenCheck.IsChecked == true;
            }
            else if (type == ShortcutActionType.RunCommand)
            {
                string cmd = (_cmdBox.Text ?? "").Trim();
                if (cmd.Length == 0)
                {
                    MessageBox.Show(this, "Please enter a PowerShell command.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _working.ActionValue = cmd;
                _working.ActionArgs = "";
                _working.RunHidden = _hiddenCheck.IsChecked == true;
                _working.RunAsAdmin = _adminCheck.IsChecked == true;
            }
            else if (type == ShortcutActionType.WindowAction || type == ShortcutActionType.SystemAction)
            {
                ComboBoxItem item = _presetActionBox.SelectedItem as ComboBoxItem;
                _working.ActionValue = item != null ? (string)item.Tag : "";
                _working.ActionArgs = "";
            }

            if (_working.IsBuiltIn && _suppressOrigCheck != null)
            {
                _working.SuppressOriginalOnRemap = _suppressOrigCheck.IsChecked == true;
            }
            if (string.IsNullOrEmpty(_working.Id))
            {
                _working.Id = "custom." + Guid.NewGuid().ToString("N").Substring(0, 12);
                _working.IsBuiltIn = false;
                _working.Enabled = true;
                _working.Description = UiHelpers.DescribeAction(_working);
            }

            Result = _working;
            DialogResult = true;
            Close();
        }
    }

    internal sealed class MainWindow : Window
    {
        private readonly string _configPath;
        private readonly string _daemonExePath;
        private List<ShortcutEntry> _entries;
        private string _selectedCategory = "All Shortcuts";

        private Grid _rootGrid;
        private TextBox _searchBox;
        private StackPanel _navPanel;
        private StackPanel _cardsPanel;
        private TextBlock _pageTitle;
        private TextBlock _pageSubtitle;
        private Ellipse _daemonDot;
        private TextBlock _daemonStatusText;
        private TextBlock _daemonSubText;
        private Button _daemonToggleBtn;
        private Border _workspaceNotice;
        private CheckBox _startupToggle;
        private bool _suppressStartupEvent;

        private readonly List<Button> _navButtons = new List<Button>();

        public MainWindow(string configPath, string daemonExePath)
        {
            _configPath = configPath;
            _daemonExePath = daemonExePath;
            _entries = ShortcutStore.LoadOrSeed(_configPath);

            Title = "Windows Tweaks - Keyboard Shortcuts";
            BitmapSource akaneIcon = LoadEmbeddedPng("OshiNoKo.akane.png");
            if (akaneIcon != null) Icon = akaneIcon;
            Width = 1040;
            Height = 700;
            MinWidth = 820;
            MinHeight = 540;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = UiHelpers.TextFont;

            WinTheme.Refresh(Application.Current.Resources);
            BuildLayout();

            SourceInitialized += delegate
            {
                WinTheme.ApplyWindowBackdrop(this, _rootGrid);
                SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
            };
            Closed += delegate
            {
                SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            };

            RefreshCards();
            RefreshDaemonStatus();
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

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    WinTheme.Refresh(Application.Current.Resources);
                    WinTheme.ApplyWindowBackdrop(this, _rootGrid);
                }));
            }
        }

        private void BuildLayout()
        {
            _rootGrid = new Grid();
            _rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(255) });
            _rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Left Navigation Sidebar (over Mica!)
            Grid sidebar = new Grid { Margin = new Thickness(12, 14, 6, 14) };
            sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetColumn(sidebar, 0);
            _rootGrid.Children.Add(sidebar);

            // Brand header
            StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 2, 8, 14) };
            TextBlock brandIcon = new TextBlock { Text = "\uE765", FontFamily = UiHelpers.IconFont, FontSize = 22, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            brandIcon.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            StackPanel brandTxt = new StackPanel();
            TextBlock bt1 = new TextBlock { Text = "Shortcuts", FontSize = 16, FontWeight = FontWeights.SemiBold };
            bt1.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            TextBlock bt2 = new TextBlock { Text = "Windows Tweaks", FontSize = 11 };
            bt2.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            brandTxt.Children.Add(bt1);
            brandTxt.Children.Add(bt2);
            brand.Children.Add(brandIcon);
            brand.Children.Add(brandTxt);
            Grid.SetRow(brand, 0);
            sidebar.Children.Add(brand);

            // Search Box
            Grid searchGrid = new Grid { Margin = new Thickness(4, 0, 4, 12) };
            _searchBox = new TextBox { Style = WinTheme.CreateFluentTextBoxStyle(), Padding = new Thickness(28, 6, 10, 6) };
            _searchBox.TextChanged += delegate { RefreshCards(); };
            TextBlock searchGlyph = new TextBlock { Text = "\uE721", FontFamily = UiHelpers.IconFont, FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0), IsHitTestVisible = false };
            searchGlyph.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            TextBlock placeholder = new TextBlock { Text = "Find a shortcut", FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(30, 0, 0, 0), IsHitTestVisible = false };
            placeholder.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            _searchBox.TextChanged += delegate { placeholder.Visibility = string.IsNullOrEmpty(_searchBox.Text) ? Visibility.Visible : Visibility.Collapsed; };
            searchGrid.Children.Add(_searchBox);
            searchGrid.Children.Add(searchGlyph);
            searchGrid.Children.Add(placeholder);
            Grid.SetRow(searchGrid, 1);
            sidebar.Children.Add(searchGrid);

            // Navigation items
            ScrollViewer navScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _navPanel = new StackPanel();
            navScroll.Content = _navPanel;
            Grid.SetRow(navScroll, 2);
            sidebar.Children.Add(navScroll);

            AddNavItem("All Shortcuts", "\uE71D");
            AddNavItem("Custom Shortcuts", "\uE710");
            AddNavItem("Modified", "\uE70F");
            AddNavDivider();
            AddNavItem("System & Shell", "\uE770");
            AddNavItem("Window Management", "\uE737");
            AddNavItem("Virtual Desktops", "\uE7F4");
            AddNavItem("Capture & Access", "\uE722");
            AddNavItem("Taskbar", "\uE75B");

            BitmapSource akaneArt = LoadEmbeddedPng("OshiNoKo.akane.png");
            if (akaneArt != null)
            {
                Image akaneImg = new Image
                {
                    Source = akaneArt,
                    Height = 122,
                    Stretch = Stretch.Uniform,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 6, 0, 2),
                    IsHitTestVisible = false
                };
                RenderOptions.SetBitmapScalingMode(akaneImg, BitmapScalingMode.HighQuality);
                Grid.SetRow(akaneImg, 3);
                sidebar.Children.Add(akaneImg);
            }

            // Bottom Background Service Card
            Border svcCard = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 10, 12, 10), Margin = new Thickness(4, 8, 4, 0) };
            svcCard.SetResourceReference(Border.BackgroundProperty, "CardBg");
            svcCard.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            StackPanel svcStack = new StackPanel();

            StackPanel statusRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            _daemonDot = new Ellipse { Width = 8, Height = 8, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            _daemonStatusText = new TextBlock { FontSize = 12.5, FontWeight = FontWeights.SemiBold };
            _daemonStatusText.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            statusRow.Children.Add(_daemonDot);
            statusRow.Children.Add(_daemonStatusText);
            svcStack.Children.Add(statusRow);

            _daemonSubText = new TextBlock { FontSize = 11, Margin = new Thickness(16, 0, 0, 8) };
            _daemonSubText.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            svcStack.Children.Add(_daemonSubText);

            _daemonToggleBtn = new Button { Style = WinTheme.CreateFluentButtonStyle(false), Margin = new Thickness(0, 0, 0, 8) };
            _daemonToggleBtn.Click += OnDaemonToggleClicked;
            svcStack.Children.Add(_daemonToggleBtn);

            _startupToggle = new CheckBox { Content = "Run at Windows logon", Style = WinTheme.CreateFluentCheckBoxStyle(), IsChecked = IsStartupInstalled() };
            _startupToggle.Checked += OnStartupToggleChanged;
            _startupToggle.Unchecked += OnStartupToggleChanged;
            svcStack.Children.Add(_startupToggle);

            svcCard.Child = svcStack;
            Grid.SetRow(svcCard, 4);
            sidebar.Children.Add(svcCard);

            // Right Main Content Area
            Border contentHost = new Border { CornerRadius = new CornerRadius(8, 0, 0, 0), BorderThickness = new Thickness(1, 1, 0, 0), Margin = new Thickness(0, 6, 0, 0), Padding = new Thickness(28, 22, 28, 16) };
            contentHost.SetResourceReference(Border.BackgroundProperty, "ContentBg");
            contentHost.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            Grid.SetColumn(contentHost, 1);
            _rootGrid.Children.Add(contentHost);

            Grid rightGrid = new Grid();
            rightGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            contentHost.Child = rightGrid;

            // Header bar
            Grid headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleStack = new StackPanel();
            _pageTitle = new TextBlock { FontSize = 26, FontWeight = FontWeights.SemiBold };
            _pageTitle.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            _pageSubtitle = new TextBlock { FontSize = 12.5, Margin = new Thickness(0, 2, 0, 0) };
            _pageSubtitle.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            titleStack.Children.Add(_pageTitle);
            titleStack.Children.Add(_pageSubtitle);
            Grid.SetColumn(titleStack, 0);

            StackPanel actionBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button resetAllBtn = new Button { Content = "Reset defaults", Style = WinTheme.CreateFluentButtonStyle(false), Margin = new Thickness(0, 0, 8, 0) };
            resetAllBtn.Click += OnResetAllClicked;
            Button addBtn = new Button { Content = "+ Add shortcut", Style = WinTheme.CreateFluentButtonStyle(true) };
            addBtn.Click += OnAddShortcutClicked;
            actionBtns.Children.Add(resetAllBtn);
            actionBtns.Children.Add(addBtn);
            Grid.SetColumn(actionBtns, 1);

            headerGrid.Children.Add(titleStack);
            headerGrid.Children.Add(actionBtns);
            Grid.SetRow(headerGrid, 0);
            rightGrid.Children.Add(headerGrid);

            // Workspace tweak info banner
            _workspaceNotice = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 0, 12), Visibility = Visibility.Collapsed };
            _workspaceNotice.SetResourceReference(Border.BackgroundProperty, "CardBg");
            _workspaceNotice.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            TextBlock wsNoticeTxt = new TextBlock { Text = "Workspace tweak is running: Win + 1..9 and Win + Shift + 1..9 are currently handled by Workspace unless customized here.", FontSize = 12, TextWrapping = TextWrapping.Wrap };
            wsNoticeTxt.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondary");
            _workspaceNotice.Child = wsNoticeTxt;
            Grid.SetRow(_workspaceNotice, 1);
            rightGrid.Children.Add(_workspaceNotice);

            // Scrollable cards list
            ScrollViewer cardsScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _cardsPanel = new StackPanel { Margin = new Thickness(0, 0, 8, 10) };
            cardsScroll.Content = _cardsPanel;
            Grid.SetRow(cardsScroll, 2);
            rightGrid.Children.Add(cardsScroll);

            Content = _rootGrid;
            UpdateNavSelectionStyles();
        }

        private void AddNavDivider()
        {
            Border div = new Border { Height = 1, Margin = new Thickness(10, 6, 10, 6) };
            div.SetResourceReference(Border.BackgroundProperty, "DividerBrush");
            _navPanel.Children.Add(div);
        }

        private void AddNavItem(string category, string glyph)
        {
            Button btn = new Button { Tag = category, HorizontalContentAlignment = HorizontalAlignment.Stretch, Cursor = Cursors.Hand, Margin = new Thickness(2, 1, 2, 1) };

            string xaml =
                "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
                "       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
                "  <Setter Property='Background' Value='Transparent'/>" +
                "  <Setter Property='BorderThickness' Value='0'/>" +
                "  <Setter Property='Template'>" +
                "    <Setter.Value>" +
                "      <ControlTemplate TargetType='Button'>" +
                "        <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' Padding='8,7'>" +
                "          <ContentPresenter/>" +
                "        </Border>" +
                "        <ControlTemplate.Triggers>" +
                "          <Trigger Property='IsMouseOver' Value='True'>" +
                "            <Setter TargetName='Bd' Property='Background' Value='{DynamicResource NavHoverBg}'/>" +
                "          </Trigger>" +
                "        </ControlTemplate.Triggers>" +
                "      </ControlTemplate>" +
                "    </Setter.Value>" +
                "  </Setter>" +
                "</Style>";
            btn.Style = (Style)XamlReader.Parse(xaml);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border indicator = new Border { Name = "Ind", Width = 3, Height = 16, CornerRadius = new CornerRadius(1.5), HorizontalAlignment = HorizontalAlignment.Left, Visibility = Visibility.Collapsed };
            indicator.SetResourceReference(Border.BackgroundProperty, "AccentBrush");
            Grid.SetColumn(indicator, 0);

            TextBlock icon = new TextBlock { Text = glyph, FontFamily = UiHelpers.IconFont, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
            icon.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            Grid.SetColumn(icon, 1);

            TextBlock label = new TextBlock { Text = category, FontSize = 13, VerticalAlignment = VerticalAlignment.Center };
            label.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimary");
            Grid.SetColumn(label, 2);

            g.Children.Add(indicator);
            g.Children.Add(icon);
            g.Children.Add(label);
            btn.Content = g;

            btn.Click += delegate
            {
                _selectedCategory = category;
                UpdateNavSelectionStyles();
                RefreshCards();
            };

            _navButtons.Add(btn);
            _navPanel.Children.Add(btn);
        }

        private void UpdateNavSelectionStyles()
        {
            for (int i = 0; i < _navButtons.Count; i++)
            {
                Button b = _navButtons[i];
                bool sel = string.Equals((string)b.Tag, _selectedCategory, StringComparison.OrdinalIgnoreCase);
                if (sel) b.SetResourceReference(Button.BackgroundProperty, "NavSelectedBg");
                else b.Background = Brushes.Transparent;

                Grid g = b.Content as Grid;
                if (g != null && g.Children.Count > 0)
                {
                    g.Children[0].Visibility = sel ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private bool MatchesFilter(ShortcutEntry e, string query)
        {
            if (_selectedCategory == "Custom Shortcuts" && e.IsBuiltIn) return false;
            if (_selectedCategory == "Modified" && (!e.IsBuiltIn || !e.IsModifiedBuiltIn())) return false;
            if (_selectedCategory != "All Shortcuts" && _selectedCategory != "Custom Shortcuts" && _selectedCategory != "Modified")
            {
                if (!string.Equals(e.Category, _selectedCategory, StringComparison.OrdinalIgnoreCase)) return false;
            }

            if (string.IsNullOrEmpty(query)) return true;
            return (e.Name ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   (e.Description ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   (e.Hotkey ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   (e.Category ?? "").IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   UiHelpers.DescribeAction(e).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void RefreshCards()
        {
            _cardsPanel.Children.Clear();
            string query = (_searchBox != null ? _searchBox.Text : "").Trim();
            bool workspaceRunning = IsWorkspaceDaemonRunning();
            _workspaceNotice.Visibility = (workspaceRunning && (_selectedCategory == "All Shortcuts" || _selectedCategory == "Taskbar")) ? Visibility.Visible : Visibility.Collapsed;

            List<ShortcutEntry> filtered = new List<ShortcutEntry>();
            int modifiedCount = 0;
            int customCount = 0;
            for (int i = 0; i < _entries.Count; i++)
            {
                ShortcutEntry e = _entries[i];
                if (!e.IsBuiltIn) customCount++;
                else if (e.IsModifiedBuiltIn()) modifiedCount++;

                if (MatchesFilter(e, query)) filtered.Add(e);
            }

            _pageTitle.Text = _selectedCategory;
            _pageSubtitle.Text = string.Format("{0} shown · {1} custom · {2} built-in modified", filtered.Count, customCount, modifiedCount);

            if (filtered.Count == 0)
            {
                Border empty = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(24), Margin = new Thickness(0, 8, 0, 0) };
                empty.SetResourceReference(Border.BackgroundProperty, "CardBg");
                empty.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
                TextBlock et = new TextBlock { Text = "No shortcuts match your filter. Click '+ Add shortcut' to create a new one.", FontSize = 13, HorizontalAlignment = HorizontalAlignment.Center };
                et.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                empty.Child = et;
                _cardsPanel.Children.Add(empty);
                return;
            }

            for (int i = 0; i < filtered.Count; i++)
            {
                _cardsPanel.Children.Add(BuildShortcutCard(filtered[i]));
            }
        }

        private Border BuildShortcutCard(ShortcutEntry entry)
        {
            Border card = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Padding = new Thickness(16, 11, 16, 11), Margin = new Thickness(0, 0, 0, 6) };
            card.SetResourceReference(Border.BackgroundProperty, "CardBg");
            card.SetResourceReference(Border.BorderBrushProperty, "CardBorder");
            card.MouseEnter += delegate { card.SetResourceReference(Border.BackgroundProperty, "CardHoverBg"); };
            card.MouseLeave += delegate { card.SetResourceReference(Border.BackgroundProperty, "CardBg"); };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            card.Child = g;

            TextBlock icon = new TextBlock { Text = CategoryIcon(entry.Category), FontFamily = UiHelpers.IconFont, FontSize = 16, VerticalAlignment = VerticalAlignment.Center };
            icon.SetResourceReference(TextBlock.ForegroundProperty, entry.Enabled ? "TextPrimary" : "TextMuted");
            Grid.SetColumn(icon, 0);
            g.Children.Add(icon);

            // Title + badges + description
            StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 12, 0) };
            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock nameTb = new TextBlock { Text = entry.Name, FontSize = 13.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
            nameTb.SetResourceReference(TextBlock.ForegroundProperty, entry.Enabled ? "TextPrimary" : "TextMuted");
            titleRow.Children.Add(nameTb);

            if (!entry.IsBuiltIn) titleRow.Children.Add(UiHelpers.BuildBadge("Custom", "AccentBrush", "AccentTextBrush"));
            else if (entry.IsModifiedBuiltIn()) titleRow.Children.Add(UiHelpers.BuildBadge("Modified", "WarningBg", "WarningText"));
            if (!entry.Enabled) titleRow.Children.Add(UiHelpers.BuildBadge("Disabled", "BadgeNeutralBg", "TextMuted"));
            if (entry.Protected) titleRow.Children.Add(UiHelpers.BuildBadge("Protected", "BadgeNeutralBg", "TextSecondary"));

            TextBlock descTb = new TextBlock { Text = entry.Description, FontSize = 11.5, Margin = new Thickness(0, 2, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
            descTb.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
            info.Children.Add(titleRow);
            info.Children.Add(descTb);
            Grid.SetColumn(info, 1);
            g.Children.Add(info);

            // Hotkey + target summary
            StackPanel hkBox = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            hkBox.Children.Add(UiHelpers.BuildKeycaps(entry.Hotkey));

            if (!entry.IsBuiltIn || entry.IsModifiedBuiltIn())
            {
                TextBlock arrow = new TextBlock { Text = " \u2192 ", FontSize = 12, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 2, 0) };
                arrow.SetResourceReference(TextBlock.ForegroundProperty, "TextMuted");
                hkBox.Children.Add(arrow);
                hkBox.Children.Add(UiHelpers.BuildBadge(UiHelpers.DescribeAction(entry), "BadgeNeutralBg", "TextSecondary"));
            }
            Grid.SetColumn(hkBox, 2);
            g.Children.Add(hkBox);

            // Controls (Reset / Edit / Delete / Toggle)
            StackPanel controls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            if (entry.IsModifiedBuiltIn())
            {
                Button resetBtn = new Button { Content = "Reset", Style = WinTheme.CreateFluentButtonStyle(false), Padding = new Thickness(9, 4, 9, 4), Margin = new Thickness(0, 0, 6, 0) };
                resetBtn.Click += delegate
                {
                    string conflictMsg = ShortcutStore.GetBlockingConflictMessage(_entries, entry.DefaultHotkey, entry.Id, IsWorkspaceDaemonRunning());
                    if (!string.IsNullOrEmpty(conflictMsg))
                    {
                        MessageBox.Show(this, "Cannot reset '" + entry.Name + "': " + conflictMsg, "Shortcut Conflict", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    entry.Hotkey = entry.DefaultHotkey;
                    entry.ActionType = ShortcutActionType.BuiltIn;
                    entry.ActionValue = entry.DefaultHotkey;
                    entry.ActionArgs = "";
                    entry.Enabled = true;
                    entry.RunAsAdmin = false;
                    entry.RunHidden = false;
                    SaveAndReload();
                };
                controls.Children.Add(resetBtn);
            }

            Button editBtn = new Button { Content = "Edit", Style = WinTheme.CreateFluentButtonStyle(false), Padding = new Thickness(10, 4, 10, 4), Margin = new Thickness(0, 0, 8, 0) };
            editBtn.Click += delegate { EditShortcut(entry); };
            controls.Children.Add(editBtn);

            if (!entry.IsBuiltIn)
            {
                Button delBtn = new Button { Content = "\uE74D", FontFamily = UiHelpers.IconFont, Style = WinTheme.CreateFluentButtonStyle(false), Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 8, 0), ToolTip = "Delete shortcut" };
                delBtn.SetResourceReference(Button.ForegroundProperty, "DangerText");
                delBtn.Click += delegate
                {
                    _entries.Remove(entry);
                    SaveAndReload();
                };
                controls.Children.Add(delBtn);
            }

            CheckBox toggle = new CheckBox { IsChecked = entry.Enabled, Style = WinTheme.CreateToggleSwitchStyle(), VerticalAlignment = VerticalAlignment.Center };
            toggle.Click += delegate
            {
                bool next = toggle.IsChecked == true;
                if (next)
                {
                    string conflictMsg = ShortcutStore.GetBlockingConflictMessage(_entries, entry.Hotkey, entry.Id, IsWorkspaceDaemonRunning());
                    if (!string.IsNullOrEmpty(conflictMsg))
                    {
                        toggle.IsChecked = false;
                        MessageBox.Show(this, "Cannot enable '" + entry.Name + "': " + conflictMsg, "Shortcut Conflict", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                if (entry.Protected && !next)
                {
                    MessageBoxResult r = MessageBox.Show(this,
                        "'" + entry.Name + "' (" + entry.Hotkey + ") is a protected Windows shortcut. Disable it anyway?",
                        "Confirm Disable", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (r != MessageBoxResult.Yes)
                    {
                        toggle.IsChecked = true;
                        return;
                    }
                }
                entry.Enabled = next;
                SaveAndReload();
            };
            controls.Children.Add(toggle);

            Grid.SetColumn(controls, 3);
            g.Children.Add(controls);

            return card;
        }

        private static string CategoryIcon(string cat)
        {
            switch (cat)
            {
                case "System & Shell": return "\uE770";
                case "Window Management": return "\uE737";
                case "Virtual Desktops": return "\uE7F4";
                case "Capture & Access": return "\uE722";
                case "Taskbar": return "\uE75B";
                default: return "\uE765";
            }
        }

        private void OnAddShortcutClicked(object sender, RoutedEventArgs e)
        {
            ShortcutEditorDialog dlg = new ShortcutEditorDialog(null, _entries, this);
            if (dlg.ShowDialog() == true && dlg.Result != null)
            {
                _entries.Insert(0, dlg.Result);
                SaveAndReload();
            }
        }

        private void EditShortcut(ShortcutEntry entry)
        {
            ShortcutEditorDialog dlg = new ShortcutEditorDialog(entry, _entries, this);
            if (dlg.ShowDialog() == true && dlg.Result != null)
            {
                int idx = _entries.IndexOf(entry);
                if (idx >= 0) _entries[idx] = dlg.Result;
                SaveAndReload();
            }
        }

        private void OnResetAllClicked(object sender, RoutedEventArgs e)
        {
            MessageBoxResult r = MessageBox.Show(this,
                "Reset all built-in Windows shortcuts back to their unmodified defaults? Your custom shortcuts will be kept.",
                "Reset Built-in Shortcuts", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            List<ShortcutEntry> defaults = BuiltInCatalog.CreateDefaults();
            Dictionary<string, ShortcutEntry> defMap = new Dictionary<string, ShortcutEntry>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < defaults.Count; i++) defMap[defaults[i].Id] = defaults[i];

            List<string> skipped = new List<string>();
            for (int i = 0; i < _entries.Count; i++)
            {
                ShortcutEntry cur = _entries[i];
                ShortcutEntry def;
                if (cur.IsBuiltIn && defMap.TryGetValue(cur.Id, out def))
                {
                    string conflictMsg = ShortcutStore.GetBlockingConflictMessage(_entries, def.DefaultHotkey, cur.Id, IsWorkspaceDaemonRunning());
                    if (!string.IsNullOrEmpty(conflictMsg))
                    {
                        skipped.Add(cur.Name + " (" + def.DefaultHotkey + ")");
                        continue;
                    }
                    _entries[i] = def.Clone();
                }
            }
            SaveAndReload();
            if (skipped.Count > 0)
            {
                MessageBox.Show(this,
                    "Skipped resetting " + skipped.Count + " built-in shortcut(s) that conflict with active shortcuts:\n- " + string.Join("\n- ", skipped.ToArray()),
                    "Some Shortcuts Kept", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveAndReload()
        {
            ShortcutStore.Save(_configPath, _entries);
            SignalDaemonReload();
            RefreshCards();
            RefreshDaemonStatus();
        }

        public static bool IsWorkspaceDaemonRunning()
        {
            try { using (Mutex m = Mutex.OpenExisting("Local\\KarioWorkspaceDaemon")) { return m != null; } }
            catch (UnauthorizedAccessException) { return true; }
            catch { return false; }
        }

        private static bool IsShortcutsDaemonRunning()
        {
            try { using (Mutex m = Mutex.OpenExisting("Local\\WindowsTweaksShortcutsDaemon")) { return m != null; } }
            catch (UnauthorizedAccessException) { return true; }
            catch { return false; }
        }

        private static void SignalDaemonReload()
        {
            try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting("Local\\WindowsTweaksShortcutsReload")) ev.Set(); }
            catch { }
        }

        private static void SignalDaemonStop()
        {
            try { using (EventWaitHandle ev = EventWaitHandle.OpenExisting("Local\\WindowsTweaksShortcutsStop")) ev.Set(); }
            catch { }
        }

        private void RefreshDaemonStatus()
        {
            bool running = IsShortcutsDaemonRunning();
            int hookCount = 0;
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].IsBuiltIn && _entries[i].IsModifiedBuiltIn()) hookCount++;
                else if (!_entries[i].IsBuiltIn && _entries[i].Enabled) hookCount++;
            }

            if (running)
            {
                _daemonDot.SetResourceReference(Ellipse.FillProperty, "SuccessBrush");
                _daemonStatusText.Text = "Background service active";
                _daemonToggleBtn.Content = "Stop service";
            }
            else
            {
                _daemonDot.SetResourceReference(Ellipse.FillProperty, "WarningBorder");
                _daemonStatusText.Text = "Background service stopped";
                _daemonToggleBtn.Content = "Start service";
            }
            _daemonSubText.Text = string.Format("{0} active override(s) · 0% idle CPU", hookCount);
        }

        private void OnDaemonToggleClicked(object sender, RoutedEventArgs e)
        {
            if (IsShortcutsDaemonRunning())
            {
                SignalDaemonStop();
                for (int i = 0; i < 20; i++)
                {
                    if (!IsShortcutsDaemonRunning()) break;
                    Thread.Sleep(40);
                }
            }
            else
            {
                if (File.Exists(_daemonExePath))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = _daemonExePath;
                    psi.Arguments = "--daemon \"" + _configPath + "\"";
                    psi.WindowStyle = ProcessWindowStyle.Hidden;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                    for (int i = 0; i < 20; i++)
                    {
                        if (IsShortcutsDaemonRunning()) break;
                        Thread.Sleep(40);
                    }
                }
                else
                {
                    MessageBox.Show(this, "Could not find daemon binary at:\n" + _daemonExePath, "Missing Binary", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            RefreshDaemonStatus();
        }

        private bool IsStartupInstalled()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                {
                    if (k != null && k.GetValue("WindowsTweaksShortcuts") != null) return true;
                }
            }
            catch { }
            return false;
        }

        private void OnStartupToggleChanged(object sender, RoutedEventArgs e)
        {
            if (_suppressStartupEvent) return;
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                {
                    if (k != null)
                    {
                        if (_startupToggle.IsChecked == true)
                        {
                            k.SetValue("WindowsTweaksShortcuts", "\"" + _daemonExePath + "\" --daemon \"" + _configPath + "\"");
                        }
                        else
                        {
                            k.DeleteValue("WindowsTweaksShortcuts", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _suppressStartupEvent = true;
                _startupToggle.IsChecked = !_startupToggle.IsChecked;
                _suppressStartupEvent = false;
                MessageBox.Show(this, "Could not update startup setting: " + ex.Message, "Startup", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    internal static class GuiProgram
    {
        [STAThread]
        private static void Main(string[] args)
        {
            try { WinTheme.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }

            string cfgPath = args.Length > 0 ? args[0] : ShortcutStore.DefaultConfigPath();
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string daemonExe = System.IO.Path.Combine(exeDir, "shortcuts.exe");

            Application app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;
            MainWindow win = new MainWindow(cfgPath, daemonExe);
            app.Run(win);
        }
    }
}
