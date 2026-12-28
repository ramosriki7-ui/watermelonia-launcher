using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WatermeloniaLauncher
{
    public static class ThemeColors
    {
        public static readonly string BgDeepHex = "#0C1013";
        public static readonly string SidebarHex = "#0F1418";
        public static readonly string SurfaceHex = "#141B20";
        public static readonly string SurfaceElevatedHex = "#192228";
        public static readonly string BorderHex = "#233038";
        public static readonly string BorderHoverHex = "#344A54";
        public static readonly string PrimaryHex = "#34D399";
        public static readonly string PrimaryDarkHex = "#132F25";
        public static readonly string AccentHex = "#F06478";
        public static readonly string AccentDarkHex = "#341C23";
        public static readonly string TextHex = "#EEF4F6";
        public static readonly string MutedHex = "#8DA1AC";
        public static readonly string WarningHex = "#F2B84B";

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
        public static ResourceDictionary CreateDictionary()
        {
            string xaml = @"
<ResourceDictionary xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                    xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">

  <SolidColorBrush x:Key=""WmBg"" Color=""#0C1013""/>
  <SolidColorBrush x:Key=""WmSidebar"" Color=""#0F1418""/>
  <SolidColorBrush x:Key=""WmSurface"" Color=""#141B20""/>
  <SolidColorBrush x:Key=""WmElevated"" Color=""#192228""/>
  <SolidColorBrush x:Key=""WmBorder"" Color=""#233038""/>
  <SolidColorBrush x:Key=""WmPrimary"" Color=""#34D399""/>
  <SolidColorBrush x:Key=""WmPrimaryHover"" Color=""#4ADE80""/>
  <SolidColorBrush x:Key=""WmAccent"" Color=""#F06478""/>
  <SolidColorBrush x:Key=""WmText"" Color=""#EEF4F6""/>
  <SolidColorBrush x:Key=""WmMuted"" Color=""#8DA1AC""/>

  <Style TargetType=""{x:Type ToolTip}"">
    <Setter Property=""Background"" Value=""#152A20""/>
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
    <Setter Property=""BorderBrush"" Value=""#2F5C45""/>
    <Setter Property=""BorderThickness"" Value=""1""/>
    <Setter Property=""Padding"" Value=""8,5""/>
    <Setter Property=""FontSize"" Value=""12""/>
  </Style>

  <Style TargetType=""{x:Type TextBox}"">
    <Setter Property=""Background"" Value=""#0D1B14""/>
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
    <Setter Property=""CaretBrush"" Value=""#2ECC71""/>
    <Setter Property=""SelectionBrush"" Value=""#2ECC71""/>
    <Setter Property=""BorderBrush"" Value=""#1F3D2E""/>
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
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#2F5C45""/>
            </Trigger>
            <Trigger Property=""IsKeyboardFocused"" Value=""True"">
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#2ECC71""/>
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
    <Setter Property=""Background"" Value=""#2ECC71""/>
    <Setter Property=""Foreground"" Value=""#072012""/>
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
              <Setter TargetName=""bd"" Property=""Background"" Value=""#3AE080""/>
            </Trigger>
            <Trigger Property=""IsPressed"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""#24B15F""/>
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
    <Setter Property=""Background"" Value=""#152A20""/>
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
    <Setter Property=""BorderBrush"" Value=""#244937""/>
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
              <Setter TargetName=""bd"" Property=""Background"" Value=""#1C3629""/>
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#2ECC71""/>
            </Trigger>
            <Trigger Property=""IsPressed"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""#12241B""/>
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
    <Setter Property=""Background"" Value=""#311820""/>
    <Setter Property=""Foreground"" Value=""#F47A8B""/>
    <Setter Property=""BorderBrush"" Value=""#5B2635""/>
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
              <Setter TargetName=""bd"" Property=""Background"" Value=""#F0546A""/>
              <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#F0546A""/>
              <Setter Property=""Foreground"" Value=""#FFFFFF""/>
            </Trigger>
            <Trigger Property=""IsPressed"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""#D94158""/>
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
            <Border Height=""6"" CornerRadius=""3"" Background=""#1D382B"" VerticalAlignment=""Center""/>
            <Track x:Name=""PART_Track"">
              <Track.DecreaseRepeatButton>
                <RepeatButton Command=""Slider.DecreaseLarge"" Focusable=""False"">
                  <RepeatButton.Template>
                    <ControlTemplate TargetType=""{x:Type RepeatButton}"">
                      <Border Height=""6"" CornerRadius=""3"" Background=""#2ECC71"" VerticalAlignment=""Center""/>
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
                        <Ellipse Fill=""#2ECC71"" Stroke=""#0B1611"" StrokeThickness=""2.5""/>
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
    <Setter Property=""Background"" Value=""#11221A""/>
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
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
              <Setter TargetName=""bd"" Property=""Background"" Value=""#1C3B2B""/>
            </Trigger>
            <Trigger Property=""IsSelected"" Value=""True"">
              <Setter TargetName=""bd"" Property=""Background"" Value=""#173E29""/>
              <Setter Property=""Foreground"" Value=""#2ECC71""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType=""{x:Type ComboBox}"">
    <Setter Property=""Background"" Value=""#0D1B14""/>
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
    <Setter Property=""BorderBrush"" Value=""#1F3D2E""/>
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
                  <Border x:Name=""bd"" Background=""#0D1B14"" BorderBrush=""#1F3D2E"" BorderThickness=""1""
                          CornerRadius=""7"" SnapsToDevicePixels=""True"">
                    <Grid>
                      <Grid.ColumnDefinitions>
                        <ColumnDefinition Width=""*""/>
                        <ColumnDefinition Width=""28""/>
                      </Grid.ColumnDefinitions>
                      <Path Grid.Column=""1"" Data=""M 0 0 L 4.5 5 L 9 0 Z"" Fill=""#8FB2A0""
                            HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
                    </Grid>
                  </Border>
                  <ControlTemplate.Triggers>
                    <Trigger Property=""IsMouseOver"" Value=""True"">
                      <Setter TargetName=""bd"" Property=""BorderBrush"" Value=""#2ECC71""/>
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
              <Border Margin=""0,3,0,0"" MinWidth=""{TemplateBinding ActualWidth}"" MaxHeight=""260""
                      Background=""#11221A"" BorderBrush=""#2F5C45"" BorderThickness=""1"" CornerRadius=""7"">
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
                          <Border Background=""#264A38"" CornerRadius=""4"" Margin=""1,2""/>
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
                          <Border Background=""#264A38"" CornerRadius=""4"" Margin=""2,1""/>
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
    <Setter Property=""Foreground"" Value=""#ECF7F1""/>
    <Setter Property=""Cursor"" Value=""Hand""/>
    <Setter Property=""Template"">
      <Setter.Value>
        <ControlTemplate TargetType=""{x:Type CheckBox}"">
          <StackPanel Orientation=""Horizontal"" VerticalAlignment=""Center"">
            <Border x:Name=""box"" Width=""16"" Height=""16"" CornerRadius=""4""
                    Background=""#0D1B14"" BorderBrush=""#2F5C45"" BorderThickness=""1""
                    VerticalAlignment=""Center"" Margin=""0,0,8,0"">
              <Path x:Name=""mark"" Data=""M 3 8 L 6.5 11.5 L 13 4.5"" Stroke=""#072012""
                    StrokeThickness=""2"" StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round""
                    Visibility=""Collapsed""/>
            </Border>
            <ContentPresenter VerticalAlignment=""Center""/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property=""IsChecked"" Value=""True"">
              <Setter TargetName=""box"" Property=""Background"" Value=""#2ECC71""/>
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""#2ECC71""/>
              <Setter TargetName=""mark"" Property=""Visibility"" Value=""Visible""/>
            </Trigger>
            <Trigger Property=""IsMouseOver"" Value=""True"">
              <Setter TargetName=""box"" Property=""BorderBrush"" Value=""#2ECC71""/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

</ResourceDictionary>";

            return (ResourceDictionary)XamlReader.Parse(xaml);
        }

        public static BitmapImage LoadBackdropImage()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("AlpineBg.jpg"))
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
                Path.Combine(SettingsService.BaseDir, "watermelonia-icon.png"),
                Path.Combine(SettingsService.BaseDir, @"..\assets\watermelonia-icon.png")
            };

            for (int i = 0; i < paths.Length; i++)
            {
                try
                {
                    string full = Path.GetFullPath(paths[i]);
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
