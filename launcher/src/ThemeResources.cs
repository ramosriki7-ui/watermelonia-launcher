using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WatermeloniaLauncher
{
    public class ThemePalette
    {
        public string Id;
        public string DisplayName;
        public string Subtitle;
        public string BgDeep;
        public string Sidebar;
        public string Surface;
        public string SurfaceElevated;
        public string InputBg;
        public string Border;
        public string BorderHover;
        public string Primary;
        public string PrimaryHover;
        public string PrimaryPressed;
        public string PrimarySubtle;
        public string PrimaryFg;
        public string Accent;
        public string AccentSubtle;
        public string Warning;
        public string WarningSubtle;
        public string Text;
        public string Muted;
        public string Subtle;
    }

    public static class ThemeColors
    {
        public static string BgDeepHex = "#0B0F14";
        public static string SidebarHex = "#0E131A";
        public static string SurfaceHex = "#131A22";
        public static string SurfaceElevatedHex = "#18212B";
        public static string InputHex = "#0F151C";
        public static string BorderHex = "#222E3A";
        public static string BorderHoverHex = "#334556";
        public static string PrimaryHex = "#34D399";
        public static string PrimaryDarkHex = "#122B24";
        public static string PrimaryFgHex = "#051B11";
        public static string AccentHex = "#F43F5E";
        public static string AccentDarkHex = "#31151E";
        public static string TextHex = "#EEF4F8";
        public static string MutedHex = "#93A6B4";
        public static string SubtleHex = "#627685";
        public static string WarningHex = "#F59E0B";
        public static string WarningDarkHex = "#2D2110";

        public static SolidColorBrush Brush(string hex)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hex);
            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }

    public static class ThemeResources
    {
        private static readonly Dictionary<string, BitmapImage> BackdropCache =
            new Dictionary<string, BitmapImage>(StringComparer.OrdinalIgnoreCase);

        public static List<ThemePalette> GetPresets()
        {
            List<ThemePalette> list = new List<ThemePalette>();

            list.Add(new ThemePalette
            {
                Id = "emerald",
                DisplayName = "Sovereign Emerald",
                Subtitle = "Obsidian slate & emerald",
                BgDeep = "#0B0F14",
                Sidebar = "#0E131A",
                Surface = "#131A22",
                SurfaceElevated = "#18212B",
                InputBg = "#0D1319",
                Border = "#222E3A",
                BorderHover = "#35485A",
                Primary = "#34D399",
                PrimaryHover = "#4ADE80",
                PrimaryPressed = "#10B981",
                PrimarySubtle = "#122D25",
                PrimaryFg = "#041E13",
                Accent = "#F43F5E",
                AccentSubtle = "#321620",
                Warning = "#F59E0B",
                WarningSubtle = "#2E2210",
                Text = "#EEF4F8",
                Muted = "#94A7B5",
                Subtle = "#627685"
            });

            list.Add(new ThemePalette
            {
                Id = "crimson",
                DisplayName = "Watermelon Rose",
                Subtitle = "Dark charcoal & crimson pulp",
                BgDeep = "#0D0B10",
                Sidebar = "#120F17",
                Surface = "#18141F",
                SurfaceElevated = "#201B29",
                InputBg = "#110E16",
                Border = "#2C2438",
                BorderHover = "#433654",
                Primary = "#FB7185",
                PrimaryHover = "#FDA4AF",
                PrimaryPressed = "#F43F5E",
                PrimarySubtle = "#351724",
                PrimaryFg = "#230610",
                Accent = "#F43F5E",
                AccentSubtle = "#361621",
                Warning = "#FBBF24",
                WarningSubtle = "#2F2411",
                Text = "#F6F1F5",
                Muted = "#AEA1B8",
                Subtle = "#786B84"
            });

            list.Add(new ThemePalette
            {
                Id = "alpine",
                DisplayName = "Alpine Glacier",
                Subtitle = "Deep midnight & frost cyan",
                BgDeep = "#090E16",
                Sidebar = "#0C131E",
                Surface = "#111B29",
                SurfaceElevated = "#162334",
                InputBg = "#0B121C",
                Border = "#1F3044",
                BorderHover = "#2F4866",
                Primary = "#38BDF8",
                PrimaryHover = "#7DD3FC",
                PrimaryPressed = "#0284C7",
                PrimarySubtle = "#11293D",
                PrimaryFg = "#041827",
                Accent = "#FB7185",
                AccentSubtle = "#331722",
                Warning = "#FBBF24",
                WarningSubtle = "#2D2311",
                Text = "#EFF6FC",
                Muted = "#93ACC4",
                Subtle = "#607991"
            });

            list.Add(new ThemePalette
            {
                Id = "brass",
                DisplayName = "Create Foundry",
                Subtitle = "Forged iron & Create brass",
                BgDeep = "#100E0C",
                Sidebar = "#15120F",
                Surface = "#1C1814",
                SurfaceElevated = "#241F1A",
                InputBg = "#13100D",
                Border = "#332B22",
                BorderHover = "#4D4032",
                Primary = "#F59E0B",
                PrimaryHover = "#FBBF24",
                PrimaryPressed = "#D97706",
                PrimarySubtle = "#33240F",
                PrimaryFg = "#211202",
                Accent = "#EF4444",
                AccentSubtle = "#331616",
                Warning = "#F59E0B",
                WarningSubtle = "#302310",
                Text = "#F7F3EE",
                Muted = "#B2A596",
                Subtle = "#7D7062"
            });

            list.Add(new ThemePalette
            {
                Id = "graphite",
                DisplayName = "Minimal Graphite",
                Subtitle = "Clean neutral monochrome",
                BgDeep = "#0B0B0D",
                Sidebar = "#101013",
                Surface = "#16161A",
                SurfaceElevated = "#1E1E24",
                InputBg = "#101014",
                Border = "#282830",
                BorderHover = "#3D3D4A",
                Primary = "#E4E4E7",
                PrimaryHover = "#FAFAFA",
                PrimaryPressed = "#A1A1AA",
                PrimarySubtle = "#27272F",
                PrimaryFg = "#09090B",
                Accent = "#F43F5E",
                AccentSubtle = "#321620",
                Warning = "#F59E0B",
                WarningSubtle = "#2E2210",
                Text = "#F4F4F5",
                Muted = "#A1A1AA",
                Subtle = "#71717A"
            });

            return list;
        }

        public static ThemePalette ResolvePalette(string presetId, string customAccentHex)
        {
            List<ThemePalette> presets = GetPresets();
            ThemePalette chosen = presets[0];
            for (int i = 0; i < presets.Count; i++)
            {
                if (string.Equals(presets[i].Id, presetId, StringComparison.OrdinalIgnoreCase))
                {
                    chosen = presets[i];
                    break;
                }
            }

            if (SettingsService.IsValidHexColor(customAccentHex))
            {
                Color c = (Color)ColorConverter.ConvertFromString(customAccentHex.Trim());
                chosen.Primary = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
                chosen.PrimaryHover = LightenHex(c, 0.22);
                chosen.PrimaryPressed = DarkenHex(c, 0.18);
                chosen.PrimarySubtle = BlendWithBgHex(c, (Color)ColorConverter.ConvertFromString(chosen.Surface), 0.20);
                double lum = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
                chosen.PrimaryFg = lum > 0.52 ? "#081014" : "#FFFFFF";
            }

            return chosen;
        }

        private static string LightenHex(Color c, double amount)
        {
            byte r = (byte)Math.Min(255, Math.Round(c.R + (255 - c.R) * amount));
            byte g = (byte)Math.Min(255, Math.Round(c.G + (255 - c.G) * amount));
            byte b = (byte)Math.Min(255, Math.Round(c.B + (255 - c.B) * amount));
            return string.Format("#{0:X2}{1:X2}{2:X2}", r, g, b);
        }

        private static string DarkenHex(Color c, double amount)
        {
            byte r = (byte)Math.Max(0, Math.Round(c.R * (1.0 - amount)));
            byte g = (byte)Math.Max(0, Math.Round(c.G * (1.0 - amount)));
            byte b = (byte)Math.Max(0, Math.Round(c.B * (1.0 - amount)));
            return string.Format("#{0:X2}{1:X2}{2:X2}", r, g, b);
        }

        private static string BlendWithBgHex(Color fg, Color bg, double fgWeight)
        {
            byte r = (byte)Math.Max(0, Math.Min(255, Math.Round(bg.R * (1.0 - fgWeight) + fg.R * fgWeight)));
            byte g = (byte)Math.Max(0, Math.Min(255, Math.Round(bg.G * (1.0 - fgWeight) + fg.G * fgWeight)));
            byte b = (byte)Math.Max(0, Math.Min(255, Math.Round(bg.B * (1.0 - fgWeight) + fg.B * fgWeight)));
            return string.Format("#{0:X2}{1:X2}{2:X2}", r, g, b);
        }

        public static void ApplyPalette(ResourceDictionary dict, string presetId, string customAccentHex)
        {
            ThemePalette p = ResolvePalette(presetId, customAccentHex);

            ThemeColors.BgDeepHex = p.BgDeep;
            ThemeColors.SidebarHex = p.Sidebar;
            ThemeColors.SurfaceHex = p.Surface;
            ThemeColors.SurfaceElevatedHex = p.SurfaceElevated;
            ThemeColors.InputHex = p.InputBg;
            ThemeColors.BorderHex = p.Border;
            ThemeColors.BorderHoverHex = p.BorderHover;
            ThemeColors.PrimaryHex = p.Primary;
            ThemeColors.PrimaryDarkHex = p.PrimarySubtle;
            ThemeColors.PrimaryFgHex = p.PrimaryFg;
            ThemeColors.AccentHex = p.Accent;
            ThemeColors.AccentDarkHex = p.AccentSubtle;
            ThemeColors.WarningHex = p.Warning;
            ThemeColors.WarningDarkHex = p.WarningSubtle;
            ThemeColors.TextHex = p.Text;
            ThemeColors.MutedHex = p.Muted;
            ThemeColors.SubtleHex = p.Subtle;

            if (dict == null) return;

            dict["WmBg"] = ThemeColors.Brush(p.BgDeep);
            dict["WmSidebar"] = ThemeColors.Brush(p.Sidebar);
            dict["WmSurface"] = ThemeColors.Brush(p.Surface);
            dict["WmElevated"] = ThemeColors.Brush(p.SurfaceElevated);
            dict["WmInput"] = ThemeColors.Brush(p.InputBg);
            dict["WmBorder"] = ThemeColors.Brush(p.Border);
            dict["WmBorderHover"] = ThemeColors.Brush(p.BorderHover);
            dict["WmPrimary"] = ThemeColors.Brush(p.Primary);
            dict["WmPrimaryHover"] = ThemeColors.Brush(p.PrimaryHover);
            dict["WmPrimaryPressed"] = ThemeColors.Brush(p.PrimaryPressed);
            dict["WmPrimarySubtle"] = ThemeColors.Brush(p.PrimarySubtle);
            dict["WmPrimaryFg"] = ThemeColors.Brush(p.PrimaryFg);
            dict["WmAccent"] = ThemeColors.Brush(p.Accent);
            dict["WmAccentSubtle"] = ThemeColors.Brush(p.AccentSubtle);
            dict["WmWarning"] = ThemeColors.Brush(p.Warning);
            dict["WmWarningSubtle"] = ThemeColors.Brush(p.WarningSubtle);
            dict["WmText"] = ThemeColors.Brush(p.Text);
            dict["WmMuted"] = ThemeColors.Brush(p.Muted);
            dict["WmSubtle"] = ThemeColors.Brush(p.Subtle);

            Color bgCol = (Color)ColorConverter.ConvertFromString(p.BgDeep);
            LinearGradientBrush heroShade = new LinearGradientBrush();
            heroShade.StartPoint = new Point(0, 0);
            heroShade.EndPoint = new Point(0, 1);
            heroShade.GradientStops.Add(new GradientStop(Color.FromArgb(0x66, bgCol.R, bgCol.G, bgCol.B), 0.0));
            heroShade.GradientStops.Add(new GradientStop(Color.FromArgb(0xCC, bgCol.R, bgCol.G, bgCol.B), 0.52));
            heroShade.GradientStops.Add(new GradientStop(Color.FromArgb(0xFA, bgCol.R, bgCol.G, bgCol.B), 1.0));
            heroShade.Freeze();
            dict["WmBackdropShade"] = heroShade;
        }

        public static void BindBg(Border b, string key)
        {
            if (b != null) b.SetResourceReference(Border.BackgroundProperty, key);
        }

        public static void BindBorder(Border b, string key)
        {
            if (b != null) b.SetResourceReference(Border.BorderBrushProperty, key);
        }

        public static void BindFg(TextBlock tb, string key)
        {
            if (tb != null) tb.SetResourceReference(TextBlock.ForegroundProperty, key);
        }

        public static void BindShapeFill(Shape s, string key)
        {
            if (s != null) s.SetResourceReference(Shape.FillProperty, key);
        }

        public static void BindShapeStroke(Shape s, string key)
        {
            if (s != null) s.SetResourceReference(Shape.StrokeProperty, key);
        }

        public static ResourceDictionary CreateDictionary()
        {
            string xaml = @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                    xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">

  <SolidColorBrush x:Key=""WmBg"" Color=""#0B0F14""/>
  <SolidColorBrush x:Key=""WmSidebar"" Color=""#0E131A""/>
  <SolidColorBrush x:Key=""WmSurface"" Color=""#131A22""/>
  <SolidColorBrush x:Key=""WmElevated"" Color=""#18212B""/>
  <SolidColorBrush x:Key=""WmInput"" Color=""#0D1319""/>
  <SolidColorBrush x:Key=""WmBorder"" Color=""#222E3A""/>
  <SolidColorBrush x:Key=""WmBorderHover"" Color=""#35485A""/>
  <SolidColorBrush x:Key=""WmPrimary"" Color=""#34D399""/>
  <SolidColorBrush x:Key=""WmPrimaryHover"" Color=""#4ADE80""/>
  <SolidColorBrush x:Key=""WmPrimaryPressed"" Color=""#10B981""/>
  <SolidColorBrush x:Key=""WmPrimarySubtle"" Color=""#122D25""/>
  <SolidColorBrush x:Key=""WmPrimaryFg"" Color=""#041E13""/>
  <SolidColorBrush x:Key=""WmAccent"" Color=""#F43F5E""/>
  <SolidColorBrush x:Key=""WmAccentSubtle"" Color=""#321620""/>
  <SolidColorBrush x:Key=""WmWarning"" Color=""#F59E0B""/>
  <SolidColorBrush x:Key=""WmWarningSubtle"" Color=""#2E2210""/>
  <SolidColorBrush x:Key=""WmText"" Color=""#EEF4F8""/>
  <SolidColorBrush x:Key=""WmMuted"" Color=""#94A7B5""/>
  <SolidColorBrush x:Key=""WmSubtle"" Color=""#627685""/>

  <Style TargetType=""{x:Type ToolTip}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmElevated}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""BorderBrush"" Value=""{DynamicResource WmBorderHover}""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""9,6""/>
    <Setter Property=""FontSize"" Value=""12""/>
  </Style>

  <Style TargetType=""{x:Type TextBox}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmInput}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""CaretBrush"" Value=""{DynamicResource WmPrimary}""/>
    <Setter Property=""SelectionBrush"" Value=""{DynamicResource WmPrimary}""/>
    <Setter Property=""BorderBrush"" Value=""{DynamicResource WmBorder}""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""10,7""/>
    <Setter Property=""FontSize"" Value=""13""/>
    <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type TextBox}"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""
                  CornerRadius=""7"" SnapsToDevicePixels=""True"">
            <ScrollViewer x:Name=""PART_ContentHost"" Margin=""0"" Focusable=""False""
                          HorizontalScrollBarVisibility=""Hidden""
                          VerticalScrollBarVisibility=""Auto""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""{DynamicResource WmBorderHover}""/>
            </Trigger>
            <Trigger Property=""IsKeyboardFocused"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""{DynamicResource WmPrimary}""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter Property=""Opacity"" Value=""0.55""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key=""WmPrimaryButton"" TargetType=""{x:Type Button}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmPrimary}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmPrimaryFg}""/>
    <Setter Property=""BorderThickness"" Value=""0""/>
    <Setter Property=""Padding"" Value=""16,9""/>
    <Setter Property=""FontSize"" Value=""13""/>
    <Setter Property=""FontWeight"" Value=""SemiBold""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type Button}"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}""
                  CornerRadius=""8"" Padding=""{TemplateBinding Padding}"" SnapsToDevicePixels=""True"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmPrimaryHover}""/>
            </Trigger>
            <Trigger Property=""IsPressed"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmPrimaryPressed}""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter Property=""Opacity"" Value=""0.5""/>
              <Setter Property=""Cursor"" Value=""Arrow""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key=""WmSecondaryButton"" TargetType=""{x:Type Button}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmElevated}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""BorderBrush"" Value=""{DynamicResource WmBorder}""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""13,7""/>
    <Setter Property=""FontSize"" Value=""12.5""/>
    <Setter Property=""FontWeight"" Value=""Medium""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type Button}"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""
                  CornerRadius=""7"" Padding=""{TemplateBinding Padding}"" SnapsToDevicePixels=""True"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""{DynamicResource WmPrimary}""/>
            </Trigger>
            <Trigger Property=""IsPressed"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmSurface}""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter Property=""Opacity"" Value=""0.45""/>
              <Setter Property=""Cursor"" Value=""Arrow""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key=""WmDangerButton"" TargetType=""{x:Type Button}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmAccentSubtle}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmAccent}""/>
    <Setter Property=""BorderBrush"" Value=""{DynamicResource WmBorder}""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""11,6""/>
    <Setter Property=""FontSize"" Value=""12""/>
    <Setter Property=""FontWeight"" Value=""Medium""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type Button}"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""
                  CornerRadius=""7"" Padding=""{TemplateBinding Padding}"" SnapsToDevicePixels=""True"">
            <ContentPresenter HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmAccent}""/>
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""{DynamicResource WmAccent}""/>
              <Setter Property=""Foreground"" Value=""#FFFFFF""/>
            </Trigger>
            <Trigger Property=""IsEnabled"" Value=""False"">
              <Setter Property=""Opacity"" Value=""0.45""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""{x:Type Slider}"">
    <Setter Property=""SnapsToDevicePixels"" Value=""True""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type Slider}"">
          <Grid VerticalAlignment=""Center"" Height=""24"">
            <Border Height=""6"" CornerRadius=""3"" Background=""{DynamicResource WmBorder}"" VerticalAlignment=""Center""/>
            <Track x:Name=""PART_Track"">
              <Track.DecreaseRepeatButton>
                <RepeatButton Command=""Slider.DecreaseLarge"" Focusable=""False"">
                  <RepeatButton.Template>
                    <ControlTemplate TargetType=""{x:Type RepeatButton}"">
                      <Border Height=""6"" CornerRadius=""3"" Background=""{DynamicResource WmPrimary}"" VerticalAlignment=""Center""/>
                    </ControlTemplate>
                  </RepeatButton.Template>
                </RepeatButton>
              </Track.DecreaseRepeatButton>
              <Track.IncreaseRepeatButton>
                <RepeatButton Command=""Slider.IncreaseLarge"" Focusable=""False"">
                  <RepeatButton.Template>
                    <ControlTemplate TargetType=""{x:Type RepeatButton}"">
                      <Border Height=""6"" Background=""Transparent"" VerticalAlignment=""Center""/>
                    </ControlTemplate>
                  </RepeatButton.Template>
                </RepeatButton>
              </Track.IncreaseRepeatButton>
              <Track.Thumb>
                <Thumb Focusable=""False"">
                  <Thumb.Template>
                    <ControlTemplate TargetType=""{x:Type Thumb}"">
                      <Grid Width=""18"" Height=""18"">
                        <Ellipse Fill=""{DynamicResource WmPrimary}"" Stroke=""{DynamicResource WmBg}"" StrokeThickness=""2.5""/>
                      </Grid>
                    </ControlTemplate>
                  </Thumb.Template>
                </Thumb>
              </Track.Thumb>
            </Track>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""{x:Type ComboBoxItem}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmSurface}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""Padding"" Value=""10,7""/>
    <Setter Property=""FontSize"" Value=""12.5""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type ComboBoxItem}"">
          <Border x:Name=""bd"" Background=""{TemplateBinding Background}"" Padding=""{TemplateBinding Padding}"">
            <ContentPresenter/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsHighlighted"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmElevated}""/>
            </Trigger>
            <Trigger Property=""IsSelected"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""{DynamicResource WmPrimarySubtle}""/>
              <Setter Property=""Foreground"" Value=""{DynamicResource WmPrimary}""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""{x:Type ComboBox}"">
    <Setter Property=""Background"" Value=""{DynamicResource WmInput}""/>
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""BorderBrush"" Value=""{DynamicResource WmBorder}""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""10,7""/>
    <Setter Property=""FontSize"" Value=""12.5""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type ComboBox}"">
          <Grid>
            <ToggleButton Focusable=""False"" ClickMode=""Press""
                          IsChecked=""{Binding Path=IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}"">
              <ToggleButton.Template>
                <ControlTemplate TargetType=""{x:Type ToggleButton}"">
                  <Border x:Name=""bd"" Background=""{DynamicResource WmInput}"" BorderBrush=""{DynamicResource WmBorder}"" BorderThickness=""1""
                          CornerRadius=""7"" SnapsToDevicePixels=""True"">
                    <Grid>
                      <Grid.ColumnDefinitions>
                        <ColumnDefinition Width=""*""/>
                        <ColumnDefinition Width=""28""/>
                      </Grid.ColumnDefinitions>
                      <Path Grid.Column=""1"" Data=""M 0 0 L 4.5 5 L 9 0 Z"" Fill=""{DynamicResource WmMuted}""
                            HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
                    </Grid>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property=""IsMouseOver"" Value=""True"">
                      <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""{DynamicResource WmPrimary}""/>
                    </Trigger>
                  </ControlTemplate.Triggers>
                </ControlTemplate>
              </ToggleButton.Template>
            </ToggleButton>
            <ContentPresenter IsHitTestVisible=""False""
                              Content=""{TemplateBinding SelectionBoxItem}""
                              ContentTemplate=""{TemplateBinding SelectionBoxItemTemplate}""
                              Margin=""11,0,30,0"" VerticalAlignment=""Center"" HorizontalAlignment=""Left""/>
            <Popup IsOpen=""{TemplateBinding IsDropDownOpen}"" Placement=""Bottom""
                   AllowsTransparency=""True"" Focusable=""False"" PopupAnimation=""Fade"">
              <Border Margin=""0,3,0,0"" MinWidth=""{TemplateBinding ActualWidth}"" MaxHeight=""270""
                      Background=""{DynamicResource WmSurface}"" BorderBrush=""{DynamicResource WmBorderHover}"" BorderThickness=""1"" CornerRadius=""7"">
                <ScrollViewer VerticalScrollBarVisibility=""Auto"">
                  <StackPanel IsItemsHost=""True"" KeyboardNavigation.DirectionalNavigation=""Contained""/>
                </ScrollViewer>
              </Border>
            </Popup>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""{x:Type ScrollBar}"">
    <Setter Property=""Background"" Value=""Transparent""/>
    <Style.Triggers>
      <Trigger Property=""Orientation"" Value=""Vertical"">
        <Setter Property=""Width"" Value=""8""/>
        <Setter Property=""MinWidth"" Value=""8""/>
        <Setter Property=""Template"">
          <Setter.Value>
            <ControlTemplate TargetType=""{x:Type ScrollBar}"">
              <Grid Background=""Transparent"">
                <Track x:Name=""PART_Track"" IsDirectionReversed=""True"">
                  <Track.Thumb>
                    <Thumb>
                      <Thumb.Template>
                        <ControlTemplate TargetType=""{x:Type Thumb}"">
                          <Border Background=""{DynamicResource WmBorderHover}"" CornerRadius=""4"" Margin=""1,2""/>
                        </ControlTemplate>
                      </Thumb.Template>
                    </Thumb>
                  </Track.Thumb>
                </Track>
              </Grid>
            </ControlTemplate>
          </Setter.Value>
        </Setter>
      </Trigger>
      <Trigger Property=""Orientation"" Value=""Horizontal"">
        <Setter Property=""Height"" Value=""8""/>
        <Setter Property=""MinHeight"" Value=""8""/>
        <Setter Property=""Template"">
          <Setter.Value>
            <ControlTemplate TargetType=""{x:Type ScrollBar}"">
              <Grid Background=""Transparent"">
                <Track x:Name=""PART_Track"" IsDirectionReversed=""False"">
                  <Track.Thumb>
                    <Thumb>
                      <Thumb.Template>
                        <ControlTemplate TargetType=""{x:Type Thumb}"">
                          <Border Background=""{DynamicResource WmBorderHover}"" CornerRadius=""4"" Margin=""2,1""/>
                        </ControlTemplate>
                      </Thumb.Template>
                    </Thumb>
                  </Track.Thumb>
                </Track>
              </Grid>
            </ControlTemplate>
          </Setter.Value>
        </Setter>
      </Trigger>
    </Style.Triggers>
  </Style>

  <Style TargetType=""{x:Type CheckBox}"">
    <Setter Property=""Foreground"" Value=""{DynamicResource WmText}""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type CheckBox}"">
          <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
            <Border x:Name=""box"" Width=""16"" Height=""16"" CornerRadius=""4""
                    Background=""{DynamicResource WmInput}"" BorderBrush=""{DynamicResource WmBorderHover}"" BorderThickness=""1""
                    VerticalAlignment=""Center"" Margin=""0,0,8,0"">
              <Path x:Name=""mark"" Data=""M 3 8 L 6.5 11.5 L 13 4.5"" Stroke=""{DynamicResource WmPrimaryFg}""
                    StrokeThickness=""2"" StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round""
                    Visibility=""Collapsed""/>
            </Border>
            <ContentPresenter VerticalAlignment=""Center""/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsChecked"" Value=""True"">
              <Setter TargetName=""box"" Property=""Background"" Value=""{DynamicResource WmPrimary}""/>
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""{DynamicResource WmPrimary}""/>
              <Setter TargetName=""mark"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""{DynamicResource WmPrimary}""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

</ResourceDictionary>";

            return (ResourceDictionary)XamlReader.Parse(xaml);
        }

        public static BitmapImage LoadBackdropImage(string mode, string customPath)
        {
            if (string.Equals(mode, "none", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (string.Equals(mode, "custom", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(customPath))
            {
                try
                {
                    if (File.Exists(customPath))
                    {
                        BitmapImage customImg = new BitmapImage();
                        customImg.BeginInit();
                        customImg.CacheOption = BitmapCacheOption.OnLoad;
                        customImg.DecodePixelWidth = 1440;
                        customImg.UriSource = new Uri(System.IO.Path.GetFullPath(customPath), UriKind.Absolute);
                        customImg.EndInit();
                        customImg.Freeze();
                        return customImg;
                    }
                }
                catch { }
            }

            string resName = "SpawnCitadelBg.jpg";
            if (string.Equals(mode, "tower", StringComparison.OrdinalIgnoreCase))
            {
                resName = "SkyDocksBg.jpg";
            }
            else if (string.Equals(mode, "alpine", StringComparison.OrdinalIgnoreCase))
            {
                resName = "AlpineBg.jpg";
            }

            return LoadEmbeddedBackdropByResourceName(resName);
        }

        public static BitmapImage LoadEmbeddedBackdropByResourceName(string resourceName)
        {
            if (BackdropCache.ContainsKey(resourceName))
            {
                return BackdropCache[resourceName];
            }

            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream(resourceName))
                {
                    if (stream == null) return null;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        byte[] buf = new byte[16384];
                        int n;
                        while ((n = stream.Read(buf, 0, buf.Length)) > 0) ms.Write(buf, 0, n);
                        ms.Position = 0;
                        BitmapImage bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = ms;
                        bmp.EndInit();
                        bmp.Freeze();
                        BackdropCache[resourceName] = bmp;
                        return bmp;
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public static BitmapImage LoadBrandIcon()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream res = asm.GetManifestResourceStream("WatermeloniaIcon.png"))
                {
                    if (res != null)
                    {
                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.StreamSource = res;
                        img.EndInit();
                        img.Freeze();
                        return img;
                    }
                }
            }
            catch
            {
                // Fallback to disk below.
            }

            string[] paths = new string[]
            {
                System.IO.Path.Combine(SettingsService.BaseDir, "watermelonia-icon.png"),
                System.IO.Path.Combine(SettingsService.BaseDir, @"..\assets\watermelonia-icon.png")
            };

            for (int i = 0; i < paths.Length; i++)
            {
                try
                {
                    string full = System.IO.Path.GetFullPath(paths[i]);
                    if (File.Exists(full))
                    {
                        BitmapImage img = new BitmapImage();
                        img.BeginInit();
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.UriSource = new Uri(full, UriKind.Absolute);
                        img.EndInit();
                        img.Freeze();
                        return img;
                    }
                }
                catch
                {
                    // Try next fallback path.
                }
            }

            return null;
        }
    }
}
