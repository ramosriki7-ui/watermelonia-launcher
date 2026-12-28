using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WatermeloniaLauncher
{
    public class MainWindow : Window
    {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private LauncherSettings _settings;
        private List<ProfileEntry> _profiles = new List<ProfileEntry>();
        private bool _syncingControls = false;
        private volatile bool _isClosing = false;
        private int _pingInFlight = 0;
        private int _packSyncInFlight = 0;
        private int _launchInFlight = 0;
        private LauncherUpdateInfo _pendingUpdate = null;

        // Self-update banner
        private Border _updateBanner;
        private TextBlock _updateBannerTitle;
        private TextBlock _updateBannerNotes;
        private Button _updateNowBtn;

        // Navigation
        private Dictionary<string, Border> _navButtons = new Dictionary<string, Border>();
        private Dictionary<string, Rectangle> _navBars = new Dictionary<string, Rectangle>();
        private Dictionary<string, TextBlock> _navLabels = new Dictionary<string, TextBlock>();
        private Dictionary<string, System.Windows.Shapes.Path> _navIcons = new Dictionary<string, System.Windows.Shapes.Path>();
        private Dictionary<string, FrameworkElement> _views = new Dictionary<string, FrameworkElement>();
        private string _activeTab = "play";

        // Status / toast bar
        private Border _toastDot;
        private TextBlock _toastText;
        private Border _miniStatusDot;
        private TextBlock _miniServerHost;

        // Play tab controls
        private Border _statusBadge;
        private TextBlock _statusBadgeText;
        private TextBlock _serverAddressTitle;
        private TextBlock _playersValue;
        private TextBlock _latencyValue;
        private TextBlock _versionValue;
        private TextBlock _motdBlock;
        private Button _refreshPingBtn;
        private ComboBox _profileCombo;
        private TextBlock _instancePathHint;
        private Slider _playRamSlider;
        private TextBlock _playRamValue;
        private TextBlock _playRamFlagsPreview;
        private Button _applyRamBtn;
        private Button _launchBtn;
        private Border _playPackSyncDot;
        private TextBlock _playPackSyncText;
        private TextBlock _quickModsCount;
        private TextBlock _quickResourcePacksCount;
        private TextBlock _quickShadersCount;

        // Mods tab controls
        private bool _modsShowBrowser = false;
        private bool _modsBrowserLoaded = false;
        private int _modSearchSeq = 0;
        private Border _modsSubInstalledBtn;
        private Border _modsSubBrowseBtn;
        private TextBlock _modsSubInstalledText;
        private TextBlock _modsSubBrowseText;
        private FrameworkElement _modsInstalledPane;
        private FrameworkElement _modsBrowsePane;
        private TextBlock _modsFolderLabel;
        private TextBlock _modsSummaryBadge;
        private TextBox _modsFilterBox;
        private StackPanel _modsListPanel;
        private List<ModFileItem> _currentMods = new List<ModFileItem>();
        private TextBox _modrinthModQuery;
        private ComboBox _modrinthLoaderCombo;
        private TextBox _modrinthMcVerBox;
        private Button _modrinthModSearchBtn;
        private TextBlock _modrinthModStatus;
        private StackPanel _modrinthModResults;

        // Packs & Shaders tab controls
        private string _activePackSubfolder = "resourcepacks"; // resourcepacks | shaderpacks
        private bool _packsShowBrowser = false;
        private string _packsBrowserLoadedKey = "";
        private int _packSearchSeq = 0;
        private Border _packsTypeResourceBtn;
        private Border _packsTypeShaderBtn;
        private TextBlock _packsTypeResourceText;
        private TextBlock _packsTypeShaderText;
        private Border _packsSubInstalledBtn;
        private Border _packsSubBrowseBtn;
        private TextBlock _packsSubInstalledText;
        private TextBlock _packsSubBrowseText;
        private FrameworkElement _packsInstalledPane;
        private FrameworkElement _packsBrowsePane;
        private TextBlock _packsFolderLabel;
        private TextBlock _packsSummaryBadge;
        private StackPanel _packsListPanel;
        private TextBox _modrinthPackQuery;
        private TextBox _modrinthPackMcVerBox;
        private Button _modrinthPackSearchBtn;
        private TextBlock _modrinthPackStatus;
        private StackPanel _modrinthPackResults;

        // Pack Sync tab controls
        private bool _packSyncLoadedOnce = false;
        private bool _modsLoadedOnce = false;
        private bool _packsLoadedOnce = false;
        private bool _countsLoadedOnce = false;
#if ADMIN_EDITION
        private TextBox _packSourceBox;
#else
        private TextBlock _packSourceReadOnlyText;
#endif
        private TextBlock _packInstalledVerVal;
        private TextBlock _packManifestVerVal;
        private TextBlock _packModsCountVal;
        private TextBlock _packStatusText;
        private StackPanel _packModsListPanel;
        private Button _packPreviewBtn;
        private Button _packSyncBtn;
#if ADMIN_EDITION
        private TextBox _packExportNameBox;
        private TextBox _packExportVerBox;
        private TextBox _packExportMcBox;
        private ComboBox _packExportLoaderCombo;
        private TextBox _packExportBaseUrlBox;
        private CheckBox _packExportLookupCheck;
        private Button _packExportBtn;
#endif

        // Settings tab controls
        private TextBox _settingsHostBox;
        private TextBox _settingsPortBox;
        private TextBox _settingsInstanceBox;
        private TextBox _settingsExeBox;
        private Slider _settingsRamSlider;
        private TextBlock _settingsRamValue;
        private TextBox _settingsJvmBox;
        private ComboBox _settingsLoaderCombo;
        private TextBox _settingsMcVerBox;
        private CheckBox _settingsAutoSyncPackCheck;
#if ADMIN_EDITION
        private TextBox _settingsPackUrlBox;
#endif

        private BitmapImage _brandIcon;

        public MainWindow()
        {
            _settings = SettingsService.Load();
            _brandIcon = ThemeResources.LoadBrandIcon();

            Title = SettingsService.WindowTitle;
            Width = 1120;
            Height = 740;
            MinWidth = 940;
            MinHeight = 640;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = ThemeColors.Brush(ThemeColors.BgDeepHex);
            Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            FontFamily = new FontFamily("Segoe UI");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;

            if (_brandIcon != null)
            {
                Icon = _brandIcon;
            }

            try
            {
                Resources.MergedDictionaries.Add(ThemeResources.CreateDictionary());
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Theme load warning: " + ex.Message, SettingsService.WindowTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            SourceInitialized += OnSourceInitialized;
            Closing += delegate { _isClosing = true; };
            Closed += delegate { _isClosing = true; };
            BuildLayout();
            LoadProfilesIntoUi();
            SyncSettingsControls();
            RefreshInstanceCounts();
            SwitchTab("play");

            Loaded += delegate
            {
                RefreshServerPing();
                CheckPackOnStartupAsync();
                CheckForLauncherUpdateAsync();
                SetStatus("Ready.", ThemeColors.PrimaryHex);
            };
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(this).Handle;
                if (hwnd != IntPtr.Zero)
                {
                    int useDark = 1;
                    // Windows 10 2004+ / Windows 11 = 20, older Windows 10 = 19
                    if (DwmSetWindowAttribute(hwnd, 20, ref useDark, sizeof(int)) != 0)
                    {
                        DwmSetWindowAttribute(hwnd, 19, ref useDark, sizeof(int));
                    }
                }
            }
            catch
            {
                // Non-critical visual enhancement.
            }
        }

        private void BuildLayout()
        {
            Grid root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(228) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Left Sidebar
            Border sidebar = BuildSidebar();
            Grid.SetColumn(sidebar, 0);
            root.Children.Add(sidebar);

            // Right Area (Optional update banner + Content + thin status bar)
            Grid right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(36) });

            _updateBanner = BuildUpdateBanner();
            Grid.SetRow(_updateBanner, 0);
            right.Children.Add(_updateBanner);

            Grid viewHost = new Grid();
            viewHost.Background = ThemeColors.Brush(ThemeColors.BgDeepHex);

            _views["play"] = BuildPlayView();
            _views["packsync"] = BuildPackSyncView();
            _views["mods"] = BuildModsView();
            _views["packs"] = BuildPacksView();
            _views["settings"] = BuildSettingsView();

            foreach (KeyValuePair<string, FrameworkElement> kv in _views)
            {
                kv.Value.Visibility = Visibility.Collapsed;
                viewHost.Children.Add(kv.Value);
            }

            Grid.SetRow(viewHost, 1);
            right.Children.Add(viewHost);

            Border statusBar = BuildStatusBar();
            Grid.SetRow(statusBar, 2);
            right.Children.Add(statusBar);

            Grid.SetColumn(right, 1);
            root.Children.Add(right);

            Content = root;
        }

        private Border BuildSidebar()
        {
            Border shell = new Border();
            shell.Background = ThemeColors.Brush(ThemeColors.SidebarHex);
            shell.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            shell.BorderThickness = new Thickness(0, 0, 1, 0);

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Brand header
            StackPanel brandPanel = new StackPanel();
            brandPanel.Margin = new Thickness(18, 22, 18, 18);

            Grid brandRow = new Grid();
            brandRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            brandRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border iconFrame = new Border();
            iconFrame.Width = 46;
            iconFrame.Height = 46;
            iconFrame.CornerRadius = new CornerRadius(11);
            iconFrame.Background = ThemeColors.Brush("#0B1A12");
            iconFrame.BorderBrush = ThemeColors.Brush("#255A3D");
            iconFrame.BorderThickness = new Thickness(1);
            iconFrame.ClipToBounds = true;
            iconFrame.Effect = new DropShadowEffect
            {
                Color = (Color)ColorConverter.ConvertFromString("#2ECC71"),
                BlurRadius = 14,
                ShadowDepth = 0,
                Opacity = 0.25
            };

            if (_brandIcon != null)
            {
                Image img = new Image();
                img.Source = _brandIcon;
                img.Stretch = Stretch.UniformToFill;
                RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                iconFrame.Child = img;
            }
            else
            {
                TextBlock fallbackGlyph = new TextBlock();
                fallbackGlyph.Text = "W";
                fallbackGlyph.FontSize = 20;
                fallbackGlyph.FontWeight = FontWeights.Bold;
                fallbackGlyph.Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex);
                fallbackGlyph.HorizontalAlignment = HorizontalAlignment.Center;
                fallbackGlyph.VerticalAlignment = VerticalAlignment.Center;
                iconFrame.Child = fallbackGlyph;
            }

            Grid.SetColumn(iconFrame, 0);
            brandRow.Children.Add(iconFrame);

            StackPanel titleStack = new StackPanel();
            titleStack.Margin = new Thickness(12, 0, 0, 0);
            titleStack.VerticalAlignment = VerticalAlignment.Center;

            TextBlock brandTitle = new TextBlock();
            brandTitle.Text = "WATERMELONIA";
            brandTitle.FontSize = 14;
            brandTitle.FontWeight = FontWeights.Bold;
            brandTitle.Foreground = ThemeColors.Brush(ThemeColors.TextHex);

            TextBlock brandSub = new TextBlock();
#if ADMIN_EDITION
            brandSub.Text = "Launcher · Admin";
#else
            brandSub.Text = "Launcher";
#endif
            brandSub.FontSize = 11.5;
            brandSub.Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex);
            brandSub.Margin = new Thickness(0, 2, 0, 0);

            titleStack.Children.Add(brandTitle);
            titleStack.Children.Add(brandSub);
            Grid.SetColumn(titleStack, 1);
            brandRow.Children.Add(titleStack);

            brandPanel.Children.Add(brandRow);

            Border divider = new Border();
            divider.Height = 1;
            divider.Background = ThemeColors.Brush(ThemeColors.BorderHex);
            divider.Margin = new Thickness(0, 18, 0, 0);
            brandPanel.Children.Add(divider);

            Grid.SetRow(brandPanel, 0);
            grid.Children.Add(brandPanel);

            // Nav Items
            StackPanel navList = new StackPanel();
            navList.Margin = new Thickness(12, 2, 12, 0);

            navList.Children.Add(CreateNavItem("play", "Play", "M 5 3 L 19 12 L 5 21 Z"));
            navList.Children.Add(CreateNavItem("packsync", "Watermelonia Pack", "M 12 3 L 20 7.5 L 20 16.5 L 12 21 L 4 16.5 L 4 7.5 Z M 12 12 L 20 7.5 M 12 12 L 4 7.5 M 12 12 L 12 21"));
            navList.Children.Add(CreateNavItem("mods", "Mods", "M 4 8 L 12 4 L 20 8 L 12 12 Z M 4 12 L 12 16 L 20 12 M 4 16 L 12 20 L 20 16"));
            navList.Children.Add(CreateNavItem("packs", "Packs & Shaders", "M 12 3 L 14.5 9.5 L 21 12 L 14.5 14.5 L 12 21 L 9.5 14.5 L 3 12 L 9.5 9.5 Z"));
            navList.Children.Add(CreateNavItem("settings", "Settings", "M 12 8 A 4 4 0 1 0 12 16 A 4 4 0 1 0 12 8 Z M 12 2 L 12 5 M 12 19 L 12 22 M 2 12 L 5 12 M 19 12 L 22 12 M 4.9 4.9 L 7.1 7.1 M 16.9 16.9 L 19.1 19.1 M 19.1 4.9 L 16.9 7.1 M 7.1 16.9 L 4.9 19.1"));

            Grid.SetRow(navList, 1);
            grid.Children.Add(navList);

            // Footer mini status pill
            Border footerCard = new Border();
            footerCard.Margin = new Thickness(14, 12, 14, 16);
            footerCard.Padding = new Thickness(12, 10, 12, 10);
            footerCard.CornerRadius = new CornerRadius(9);
            footerCard.Background = ThemeColors.Brush(ThemeColors.SurfaceHex);
            footerCard.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            footerCard.BorderThickness = new Thickness(1);

            StackPanel footerStack = new StackPanel();
            Grid hostRow = new Grid();
            hostRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hostRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _miniStatusDot = new Border();
            _miniStatusDot.Width = 8;
            _miniStatusDot.Height = 8;
            _miniStatusDot.CornerRadius = new CornerRadius(4);
            _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.WarningHex);
            _miniStatusDot.VerticalAlignment = VerticalAlignment.Center;
            _miniStatusDot.Margin = new Thickness(0, 0, 8, 0);
            Grid.SetColumn(_miniStatusDot, 0);
            hostRow.Children.Add(_miniStatusDot);

            _miniServerHost = new TextBlock();
            _miniServerHost.Text = _settings.ServerHost;
            _miniServerHost.FontSize = 11.5;
            _miniServerHost.FontWeight = FontWeights.SemiBold;
            _miniServerHost.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            _miniServerHost.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(_miniServerHost, 1);
            hostRow.Children.Add(_miniServerHost);

            TextBlock verTag = new TextBlock();
            verTag.Text = "Watermelonia " + SettingsService.VersionLabel;
            verTag.FontSize = 10.5;
            verTag.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            verTag.Margin = new Thickness(0, 5, 0, 0);

            footerStack.Children.Add(hostRow);
            footerStack.Children.Add(verTag);
            footerCard.Child = footerStack;

            Grid.SetRow(footerCard, 2);
            grid.Children.Add(footerCard);

            shell.Child = grid;
            return shell;
        }

        private Border CreateNavItem(string key, string label, string pathData)
        {
            Border item = new Border();
            item.Height = 42;
            item.Margin = new Thickness(0, 0, 0, 6);
            item.CornerRadius = new CornerRadius(8);
            item.Background = Brushes.Transparent;
            item.BorderBrush = Brushes.Transparent;
            item.BorderThickness = new Thickness(1);
            item.Cursor = Cursors.Hand;

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Rectangle bar = new Rectangle();
            bar.Width = 3;
            bar.Height = 20;
            bar.RadiusX = 1.5;
            bar.RadiusY = 1.5;
            bar.Fill = ThemeColors.Brush(ThemeColors.PrimaryHex);
            bar.Visibility = Visibility.Collapsed;
            bar.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(bar, 0);
            g.Children.Add(bar);

            System.Windows.Shapes.Path icon = new System.Windows.Shapes.Path();
            icon.Data = Geometry.Parse(pathData);
            icon.Stroke = ThemeColors.Brush(ThemeColors.MutedHex);
            icon.StrokeThickness = 1.7;
            icon.StrokeStartLineCap = PenLineCap.Round;
            icon.StrokeEndLineCap = PenLineCap.Round;
            icon.StrokeLineJoin = PenLineJoin.Round;
            icon.Width = 16;
            icon.Height = 16;
            icon.Stretch = Stretch.Uniform;
            icon.HorizontalAlignment = HorizontalAlignment.Center;
            icon.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(icon, 1);
            g.Children.Add(icon);

            TextBlock txt = new TextBlock();
            txt.Text = label;
            txt.FontSize = 13;
            txt.FontWeight = FontWeights.Medium;
            txt.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            txt.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(txt, 2);
            g.Children.Add(txt);

            item.Child = g;

            string capturedKey = key;
            item.MouseLeftButtonUp += delegate { SwitchTab(capturedKey); };
            item.MouseEnter += delegate
            {
                if (_activeTab != capturedKey)
                {
                    item.Background = ThemeColors.Brush("#12241B");
                }
            };
            item.MouseLeave += delegate
            {
                if (_activeTab != capturedKey)
                {
                    item.Background = Brushes.Transparent;
                }
            };

            _navButtons[key] = item;
            _navBars[key] = bar;
            _navLabels[key] = txt;
            _navIcons[key] = icon;
            return item;
        }

        private Border BuildStatusBar()
        {
            Border bar = new Border();
            bar.Background = ThemeColors.Brush("#0D1A14");
            bar.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            bar.BorderThickness = new Thickness(0, 1, 0, 0);
            bar.Padding = new Thickness(20, 0, 20, 0);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _toastDot = new Border();
            _toastDot.Width = 7;
            _toastDot.Height = 7;
            _toastDot.CornerRadius = new CornerRadius(3.5);
            _toastDot.Background = ThemeColors.Brush(ThemeColors.PrimaryHex);
            _toastDot.VerticalAlignment = VerticalAlignment.Center;
            _toastDot.Margin = new Thickness(0, 0, 9, 0);
            Grid.SetColumn(_toastDot, 0);
            g.Children.Add(_toastDot);

            _toastText = new TextBlock();
            _toastText.Text = "Ready.";
            _toastText.FontSize = 12;
            _toastText.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            _toastText.VerticalAlignment = VerticalAlignment.Center;
            _toastText.TextTrimming = TextTrimming.CharacterEllipsis;
            Grid.SetColumn(_toastText, 1);
            g.Children.Add(_toastText);

            TextBlock rightInfo = new TextBlock();
            rightInfo.Text = "play.watermelonia.org";
            rightInfo.FontSize = 11;
            rightInfo.Foreground = ThemeColors.Brush("#557565");
            rightInfo.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(rightInfo, 2);
            g.Children.Add(rightInfo);

            bar.Child = g;
            return bar;
        }

        private void SwitchTab(string key)
        {
            _activeTab = key;
            foreach (KeyValuePair<string, FrameworkElement> kv in _views)
            {
                bool active = (kv.Key == key);
                kv.Value.Visibility = active ? Visibility.Visible : Visibility.Collapsed;

                Border btn = _navButtons[kv.Key];
                Rectangle bar = _navBars[kv.Key];
                TextBlock lbl = _navLabels[kv.Key];
                System.Windows.Shapes.Path ico = _navIcons[kv.Key];

                btn.Background = active ? ThemeColors.Brush(ThemeColors.PrimaryDarkHex) : Brushes.Transparent;
                btn.BorderBrush = active ? ThemeColors.Brush("#255A3D") : Brushes.Transparent;
                bar.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                lbl.Foreground = active ? ThemeColors.Brush(ThemeColors.TextHex) : ThemeColors.Brush(ThemeColors.MutedHex);
                lbl.FontWeight = active ? FontWeights.SemiBold : FontWeights.Medium;
                ico.Stroke = active ? ThemeColors.Brush(ThemeColors.PrimaryHex) : ThemeColors.Brush(ThemeColors.MutedHex);
            }

            if (key == "mods")
            {
                if (!_modsLoadedOnce)
                {
                    _modsLoadedOnce = true;
                    RefreshInstalledMods();
                }
                if (_modsShowBrowser && !_modsBrowserLoaded)
                {
                    SearchModrinthMods();
                }
            }
            else if (key == "packs")
            {
                if (!_packsLoadedOnce)
                {
                    _packsLoadedOnce = true;
                    RefreshInstalledPacks();
                }
                if (_packsShowBrowser && _packsBrowserLoadedKey != _activePackSubfolder)
                {
                    SearchModrinthPacks();
                }
            }
            else if (key == "packsync")
            {
                if (!_packSyncLoadedOnce)
                {
                    _packSyncLoadedOnce = true;
                    RefreshPackSyncLocalState();
                    LoadPackManifestPreview();
                }
            }
            else if (key == "play")
            {
                if (!_countsLoadedOnce)
                {
                    _countsLoadedOnce = true;
                    RefreshInstanceCounts();
                }
            }
        }

        // ============================================================
        // PLAY TAB
        // ============================================================
        private FrameworkElement BuildPlayView()
        {
            Grid host = new Grid();
            BitmapImage bg = ThemeResources.LoadBackdropImage();
            if (bg != null)
            {
                Image bgImg = new Image
                {
                    Source = bg,
                    Stretch = Stretch.UniformToFill,
                    Opacity = 0.34,
                    IsHitTestVisible = false
                };
                host.Children.Add(bgImg);

                LinearGradientBrush shade = new LinearGradientBrush();
                shade.StartPoint = new Point(0, 0);
                shade.EndPoint = new Point(0, 1);
                shade.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#700C1013"), 0.0));
                shade.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#CC0C1013"), 0.55));
                shade.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#FA0C1013"), 1.0));
                host.Children.Add(new Rectangle { Fill = shade, IsHitTestVisible = false });
            }

            ScrollViewer scroll = new ScrollViewer();
            scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            host.Children.Add(scroll);

            StackPanel content = new StackPanel();
            content.Margin = new Thickness(30, 26, 30, 26);

            // Header
            content.Children.Add(CreatePageHeader("Play Watermelonia", "Live server status, profiles, and launch."));

            // Hero Server Card
            Border serverCard = CreateCard(new Thickness(22, 20, 22, 20));
            serverCard.CornerRadius = new CornerRadius(12);
            serverCard.BorderBrush = ThemeColors.Brush("#2B4B40");
            serverCard.Margin = new Thickness(0, 0, 0, 18);

            StackPanel scStack = new StackPanel();

            // Top row: icon + title + status badge + buttons
            Grid topRow = new Grid();
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border miniIcon = new Border();
            miniIcon.Width = 52;
            miniIcon.Height = 52;
            miniIcon.CornerRadius = new CornerRadius(10);
            miniIcon.Background = ThemeColors.Brush("#0B1611");
            miniIcon.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            miniIcon.BorderThickness = new Thickness(1);
            miniIcon.ClipToBounds = true;
            if (_brandIcon != null)
            {
                Image si = new Image();
                si.Source = _brandIcon;
                si.Stretch = Stretch.UniformToFill;
                RenderOptions.SetBitmapScalingMode(si, BitmapScalingMode.HighQuality);
                miniIcon.Child = si;
            }
            Grid.SetColumn(miniIcon, 0);
            topRow.Children.Add(miniIcon);

            StackPanel srvMeta = new StackPanel();
            srvMeta.Margin = new Thickness(15, 0, 14, 0);
            srvMeta.VerticalAlignment = VerticalAlignment.Center;

            StackPanel titleRow = new StackPanel();
            titleRow.Orientation = Orientation.Horizontal;

            TextBlock srvName = new TextBlock();
            srvName.Text = "Watermelonia SMP";
            srvName.FontSize = 18;
            srvName.FontWeight = FontWeights.Bold;
            srvName.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            srvName.VerticalAlignment = VerticalAlignment.Center;
            titleRow.Children.Add(srvName);

            _statusBadge = new Border();
            _statusBadge.CornerRadius = new CornerRadius(10);
            _statusBadge.Padding = new Thickness(9, 3, 9, 3);
            _statusBadge.Margin = new Thickness(10, 0, 0, 0);
            _statusBadge.Background = ThemeColors.Brush("#2D2614");
            _statusBadge.BorderBrush = ThemeColors.Brush("#5E4B1E");
            _statusBadge.BorderThickness = new Thickness(1);
            _statusBadge.VerticalAlignment = VerticalAlignment.Center;

            _statusBadgeText = new TextBlock();
            _statusBadgeText.Text = "CHECKING...";
            _statusBadgeText.FontSize = 10.5;
            _statusBadgeText.FontWeight = FontWeights.Bold;
            _statusBadgeText.Foreground = ThemeColors.Brush(ThemeColors.WarningHex);
            _statusBadge.Child = _statusBadgeText;
            titleRow.Children.Add(_statusBadge);

            Button heroPlayBtn = new Button
            {
                Content = "Play",
                Style = (Style)FindResource("WmPrimaryButton"),
                Padding = new Thickness(14, 4, 14, 4),
                FontSize = 11.5,
                Margin = new Thickness(10, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            heroPlayBtn.Click += OnLaunchMinecraftClick;
            titleRow.Children.Add(heroPlayBtn);

            _serverAddressTitle = new TextBlock();
            _serverAddressTitle.Text = FormatServerAddress();
            _serverAddressTitle.FontSize = 12.5;
            _serverAddressTitle.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            _serverAddressTitle.Margin = new Thickness(0, 3, 0, 0);

            srvMeta.Children.Add(titleRow);
            srvMeta.Children.Add(_serverAddressTitle);
            Grid.SetColumn(srvMeta, 1);
            topRow.Children.Add(srvMeta);

            StackPanel btnRow = new StackPanel();
            btnRow.Orientation = Orientation.Horizontal;
            btnRow.VerticalAlignment = VerticalAlignment.Center;

            Button copyIpBtn = CreateSecondaryButton("Copy IP");
            copyIpBtn.Margin = new Thickness(0, 0, 8, 0);
            copyIpBtn.Click += OnCopyIpClick;
            btnRow.Children.Add(copyIpBtn);

            _refreshPingBtn = CreateSecondaryButton("Refresh Ping");
            _refreshPingBtn.Click += delegate { RefreshServerPing(); };
            btnRow.Children.Add(_refreshPingBtn);

            Grid.SetColumn(btnRow, 2);
            topRow.Children.Add(btnRow);

            scStack.Children.Add(topRow);

            // Metrics strip
            Grid metrics = new Grid();
            metrics.Margin = new Thickness(0, 18, 0, 14);
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border playersBox = CreateMetricTile("PLAYERS ONLINE", "-- / --", out _playersValue);
            Grid.SetColumn(playersBox, 0);
            metrics.Children.Add(playersBox);

            Border latencyBox = CreateMetricTile("LATENCY", "-- ms", out _latencyValue);
            Grid.SetColumn(latencyBox, 2);
            metrics.Children.Add(latencyBox);

            Border versionBox = CreateMetricTile("SERVER VERSION", "--", out _versionValue);
            Grid.SetColumn(versionBox, 4);
            metrics.Children.Add(versionBox);

            scStack.Children.Add(metrics);

            // MOTD Box
            Border motdFrame = new Border();
            motdFrame.Background = ThemeColors.Brush("#0B1611");
            motdFrame.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            motdFrame.BorderThickness = new Thickness(1);
            motdFrame.CornerRadius = new CornerRadius(8);
            motdFrame.Padding = new Thickness(14, 11, 14, 11);

            StackPanel motdStack = new StackPanel();
            TextBlock motdLabel = new TextBlock();
            motdLabel.Text = "MESSAGE OF THE DAY";
            motdLabel.FontSize = 10;
            motdLabel.FontWeight = FontWeights.Bold;
            motdLabel.Foreground = ThemeColors.Brush("#5E8070");
            motdLabel.Margin = new Thickness(0, 0, 0, 4);

            _motdBlock = new TextBlock();
            _motdBlock.Text = "Pinging server...";
            _motdBlock.FontSize = 13;
            _motdBlock.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            _motdBlock.TextWrapping = TextWrapping.Wrap;

            motdStack.Children.Add(motdLabel);
            motdStack.Children.Add(_motdBlock);
            motdFrame.Child = motdStack;
            scStack.Children.Add(motdFrame);

            serverCard.Child = scStack;
            content.Children.Add(serverCard);

            // Instance & Launch Card
            Border launchCard = CreateCard(new Thickness(22, 20, 22, 20));
            launchCard.Margin = new Thickness(0, 0, 0, 18);

            StackPanel lcStack = new StackPanel();

            TextBlock sectionTitle = new TextBlock();
            sectionTitle.Text = "Profile & Launch";
            sectionTitle.FontSize = 15.5;
            sectionTitle.FontWeight = FontWeights.SemiBold;
            sectionTitle.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            sectionTitle.Margin = new Thickness(0, 0, 0, 14);
            lcStack.Children.Add(sectionTitle);

            // Profile selector row
            Grid profRow = new Grid();
            profRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            profRow.Margin = new Thickness(0, 0, 0, 6);

            _profileCombo = new ComboBox();
            _profileCombo.Height = 36;
            _profileCombo.SelectionChanged += OnProfileSelectionChanged;
            Grid.SetColumn(_profileCombo, 0);
            profRow.Children.Add(_profileCombo);

            Button openInstanceBtn = CreateSecondaryButton("Open Folder");
            openInstanceBtn.Margin = new Thickness(10, 0, 0, 0);
            openInstanceBtn.Height = 36;
            openInstanceBtn.Click += delegate { OpenExplorerFolder(GetActiveInstanceDir(), true); };
            Grid.SetColumn(openInstanceBtn, 1);
            profRow.Children.Add(openInstanceBtn);

            lcStack.Children.Add(profRow);

            _instancePathHint = new TextBlock();
            _instancePathHint.Text = "";
            _instancePathHint.FontSize = 11.5;
            _instancePathHint.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            _instancePathHint.TextTrimming = TextTrimming.CharacterEllipsis;
            _instancePathHint.Margin = new Thickness(2, 0, 0, 18);
            lcStack.Children.Add(_instancePathHint);

            // RAM slider row
            Grid ramHeader = new Grid();
            ramHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ramHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock ramLbl = new TextBlock();
            ramLbl.Text = "Allocated Memory (RAM)";
            ramLbl.FontSize = 13;
            ramLbl.FontWeight = FontWeights.Medium;
            ramLbl.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
            Grid.SetColumn(ramLbl, 0);
            ramHeader.Children.Add(ramLbl);

            _playRamValue = new TextBlock();
            _playRamValue.Text = _settings.RamGb + " GB";
            _playRamValue.FontSize = 13.5;
            _playRamValue.FontWeight = FontWeights.Bold;
            _playRamValue.Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex);
            Grid.SetColumn(_playRamValue, 1);
            ramHeader.Children.Add(_playRamValue);

            lcStack.Children.Add(ramHeader);

            Grid ramRow = new Grid();
            ramRow.Margin = new Thickness(0, 6, 0, 4);
            ramRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ramRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _playRamSlider = new Slider();
            _playRamSlider.Minimum = 2;
            _playRamSlider.Maximum = 16;
            _playRamSlider.IsSnapToTickEnabled = true;
            _playRamSlider.TickFrequency = 1;
            _playRamSlider.Value = _settings.RamGb;
            _playRamSlider.VerticalAlignment = VerticalAlignment.Center;
            _playRamSlider.ValueChanged += OnPlayRamChanged;
            Grid.SetColumn(_playRamSlider, 0);
            ramRow.Children.Add(_playRamSlider);

            _applyRamBtn = CreateSecondaryButton("Apply RAM to Profile");
            _applyRamBtn.Margin = new Thickness(14, 0, 0, 0);
            _applyRamBtn.ToolTip = "Creates launcher_profiles.json.bak before updating -Xms/-Xmx flags on the selected official profile.";
            _applyRamBtn.Click += OnApplyRamClick;
            Grid.SetColumn(_applyRamBtn, 1);
            ramRow.Children.Add(_applyRamBtn);

            lcStack.Children.Add(ramRow);

            _playRamFlagsPreview = new TextBlock();
            _playRamFlagsPreview.Text = "";
            _playRamFlagsPreview.FontSize = 11.5;
            _playRamFlagsPreview.Foreground = ThemeColors.Brush("#6E9481");
            _playRamFlagsPreview.Margin = new Thickness(0, 0, 0, 20);
            lcStack.Children.Add(_playRamFlagsPreview);

            // Launch Button
            _launchBtn = new Button();
            _launchBtn.Content = "Launch Minecraft";
            _launchBtn.Height = 48;
            _launchBtn.FontSize = 15.5;
            _launchBtn.FontWeight = FontWeights.Bold;
            _launchBtn.Style = (Style)Resources["WmPrimaryButton"];
            _launchBtn.Click += OnLaunchMinecraftClick;
            lcStack.Children.Add(_launchBtn);

            StackPanel packSyncStatusRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            };
            _playPackSyncDot = new Border
            {
                Width = 7,
                Height = 7,
                CornerRadius = new CornerRadius(3.5),
                Background = ThemeColors.Brush(ThemeColors.WarningHex),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 7, 0)
            };
            _playPackSyncText = new TextBlock
            {
                Text = "Checking Watermelonia Pack...",
                FontSize = 11.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                VerticalAlignment = VerticalAlignment.Center
            };
            packSyncStatusRow.Children.Add(_playPackSyncDot);
            packSyncStatusRow.Children.Add(_playPackSyncText);
            lcStack.Children.Add(packSyncStatusRow);

            TextBlock oauthNote = new TextBlock();
            oauthNote.Text = "Uses your official Microsoft login via Minecraft Launcher; direct OAuth login can be added with an Azure Client ID.";
            oauthNote.FontSize = 11.5;
            oauthNote.Foreground = ThemeColors.Brush("#6E9481");
            oauthNote.TextAlignment = TextAlignment.Center;
            oauthNote.TextWrapping = TextWrapping.Wrap;
            oauthNote.Margin = new Thickness(0, 6, 0, 0);
            lcStack.Children.Add(oauthNote);

            launchCard.Child = lcStack;
            content.Children.Add(launchCard);

            // Quick shortcut stats row
            Grid quickRow = new Grid();
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border qMods = CreateQuickJumpCard("INSTALLED MODS", "0", out _quickModsCount, delegate { SwitchTab("mods"); });
            Grid.SetColumn(qMods, 0);
            quickRow.Children.Add(qMods);

            Border qRp = CreateQuickJumpCard("RESOURCE PACKS", "0", out _quickResourcePacksCount, delegate
            {
                _activePackSubfolder = "resourcepacks";
                UpdatePackTypeToggleVisuals();
                SwitchTab("packs");
            });
            Grid.SetColumn(qRp, 2);
            quickRow.Children.Add(qRp);

            Border qSh = CreateQuickJumpCard("SHADER PACKS", "0", out _quickShadersCount, delegate
            {
                _activePackSubfolder = "shaderpacks";
                UpdatePackTypeToggleVisuals();
                SwitchTab("packs");
            });
            Grid.SetColumn(qSh, 4);
            quickRow.Children.Add(qSh);

            content.Children.Add(quickRow);

            scroll.Content = content;
            return host;
        }

        // ============================================================
        // MODS TAB
        // ============================================================
        private FrameworkElement BuildModsView()
        {
            Grid root = new Grid();
            root.Margin = new Thickness(30, 26, 30, 18);
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel header = new StackPanel();
            header.Children.Add(CreatePageHeader("Mods", "Manage local .jar mods or install directly from Modrinth."));
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Top bar: sub-toggle + folder info + quick actions
            Grid bar = new Grid();
            bar.Margin = new Thickness(0, 0, 0, 14);
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border toggleGroup = new Border();
            toggleGroup.Background = ThemeColors.Brush(ThemeColors.SurfaceHex);
            toggleGroup.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            toggleGroup.BorderThickness = new Thickness(1);
            toggleGroup.CornerRadius = new CornerRadius(8);
            toggleGroup.Padding = new Thickness(3);

            StackPanel tgStack = new StackPanel { Orientation = Orientation.Horizontal };
            _modsSubInstalledBtn = CreatePillToggle("Installed Mods", out _modsSubInstalledText, delegate
            {
                _modsShowBrowser = false;
                UpdateModsSubView();
            });
            _modsSubBrowseBtn = CreatePillToggle("Browse Modrinth", out _modsSubBrowseText, delegate
            {
                _modsShowBrowser = true;
                UpdateModsSubView();
                if (!_modsBrowserLoaded)
                {
                    SearchModrinthMods();
                }
            });
            tgStack.Children.Add(_modsSubInstalledBtn);
            tgStack.Children.Add(_modsSubBrowseBtn);
            toggleGroup.Child = tgStack;
            Grid.SetColumn(toggleGroup, 0);
            bar.Children.Add(toggleGroup);

            _modsSummaryBadge = new TextBlock();
            _modsSummaryBadge.Text = "";
            _modsSummaryBadge.FontSize = 12;
            _modsSummaryBadge.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            _modsSummaryBadge.VerticalAlignment = VerticalAlignment.Center;
            _modsSummaryBadge.Margin = new Thickness(14, 0, 10, 0);
            Grid.SetColumn(_modsSummaryBadge, 1);
            bar.Children.Add(_modsSummaryBadge);

            StackPanel rightActions = new StackPanel { Orientation = Orientation.Horizontal };
            Button addJarBtn = CreatePrimaryButton("Add Local .jar");
            addJarBtn.Padding = new Thickness(13, 7, 13, 7);
            addJarBtn.FontSize = 12.5;
            addJarBtn.Margin = new Thickness(0, 0, 8, 0);
            addJarBtn.Click += OnAddLocalModClick;
            rightActions.Children.Add(addJarBtn);

            Button openModsBtn = CreateSecondaryButton("Open Folder");
            openModsBtn.Margin = new Thickness(0, 0, 8, 0);
            openModsBtn.Click += delegate { OpenExplorerFolder(ModService.GetSubFolder(GetActiveInstanceDir(), "mods"), true); };
            rightActions.Children.Add(openModsBtn);

            Button refreshModsBtn = CreateSecondaryButton("Refresh");
            refreshModsBtn.Click += delegate { RefreshInstalledMods(); SetStatus("Mods list refreshed.", ThemeColors.PrimaryHex); };
            rightActions.Children.Add(refreshModsBtn);

            Grid.SetColumn(rightActions, 2);
            bar.Children.Add(rightActions);

            Grid.SetRow(bar, 1);
            root.Children.Add(bar);

            // Content host
            Grid body = new Grid();
            _modsInstalledPane = BuildModsInstalledPane();
            _modsBrowsePane = BuildModsBrowsePane();
            body.Children.Add(_modsInstalledPane);
            body.Children.Add(_modsBrowsePane);
            Grid.SetRow(body, 2);
            root.Children.Add(body);

            UpdateModsSubView();
            return root;
        }

        private FrameworkElement BuildModsInstalledPane()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid filterRow = new Grid();
            filterRow.Margin = new Thickness(0, 0, 0, 12);
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _modsFilterBox = new TextBox();
            _modsFilterBox.Height = 34;
            _modsFilterBox.ToolTip = "Filter installed mods by name or filename";
            _modsFilterBox.TextChanged += delegate { RenderInstalledMods(); };
            Grid filterWrap = WrapWithPlaceholder(_modsFilterBox, "Filter installed mods...");
            Grid.SetColumn(filterWrap, 0);
            filterRow.Children.Add(filterWrap);

            _modsFolderLabel = new TextBlock();
            _modsFolderLabel.FontSize = 11.5;
            _modsFolderLabel.Foreground = ThemeColors.Brush("#6E9481");
            _modsFolderLabel.VerticalAlignment = VerticalAlignment.Center;
            _modsFolderLabel.HorizontalAlignment = HorizontalAlignment.Right;
            _modsFolderLabel.TextTrimming = TextTrimming.CharacterEllipsis;
            _modsFolderLabel.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(_modsFolderLabel, 1);
            filterRow.Children.Add(_modsFolderLabel);

            Grid.SetRow(filterRow, 0);
            g.Children.Add(filterRow);

            Border listCard = CreateCard(new Thickness(10));
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _modsListPanel = new StackPanel();
            sv.Content = _modsListPanel;
            listCard.Child = sv;
            Grid.SetRow(listCard, 1);
            g.Children.Add(listCard);

            return g;
        }

        private FrameworkElement BuildModsBrowsePane()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border searchCard = CreateCard(new Thickness(14, 12, 14, 12));
            searchCard.Margin = new Thickness(0, 0, 0, 10);

            Grid sg = new Grid();
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(122) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(108) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _modrinthModQuery = new TextBox { Height = 35, ToolTip = "Search Modrinth mods (e.g. sodium, lithium, iris)" };
            _modrinthModQuery.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthMods();
            };
            Grid modQueryWrap = WrapWithPlaceholder(_modrinthModQuery, "Search Modrinth mods (e.g. sodium, lithium, iris)...");
            Grid.SetColumn(modQueryWrap, 0);
            sg.Children.Add(modQueryWrap);

            _modrinthLoaderCombo = new ComboBox { Height = 35, ToolTip = "Mod loader" };
            _modrinthLoaderCombo.Items.Add("fabric");
            _modrinthLoaderCombo.Items.Add("neoforge");
            _modrinthLoaderCombo.Items.Add("forge");
            _modrinthLoaderCombo.Items.Add("quilt");
            _modrinthLoaderCombo.Items.Add("any");
            SelectComboString(_modrinthLoaderCombo, _settings.DefaultLoader, "fabric");
            _modrinthLoaderCombo.SelectionChanged += delegate
            {
                if (!_syncingControls && _modsShowBrowser && _activeTab == "mods")
                {
                    SearchModrinthMods();
                }
            };
            Grid.SetColumn(_modrinthLoaderCombo, 2);
            sg.Children.Add(_modrinthLoaderCombo);

            _modrinthMcVerBox = new TextBox
            {
                Height = 35,
                Text = _settings.DefaultMcVersion,
                ToolTip = "Minecraft version (e.g. 1.21.1, 1.21.4, or any)"
            };
            _modrinthMcVerBox.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthMods();
            };
            Grid.SetColumn(_modrinthMcVerBox, 4);
            sg.Children.Add(_modrinthMcVerBox);

            _modrinthModSearchBtn = CreatePrimaryButton("Search");
            _modrinthModSearchBtn.Height = 35;
            _modrinthModSearchBtn.Padding = new Thickness(18, 0, 18, 0);
            _modrinthModSearchBtn.Click += delegate { SearchModrinthMods(); };
            Grid.SetColumn(_modrinthModSearchBtn, 6);
            sg.Children.Add(_modrinthModSearchBtn);

            searchCard.Child = sg;
            Grid.SetRow(searchCard, 0);
            g.Children.Add(searchCard);

            _modrinthModStatus = new TextBlock();
            _modrinthModStatus.Text = "Search Modrinth for mods. Set MC Version to \"any\" if a version has no exact matches yet.";
            _modrinthModStatus.FontSize = 11.5;
            _modrinthModStatus.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);
            _modrinthModStatus.Margin = new Thickness(4, 0, 0, 8);
            Grid.SetRow(_modrinthModStatus, 1);
            g.Children.Add(_modrinthModStatus);

            Border resCard = CreateCard(new Thickness(10));
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _modrinthModResults = new StackPanel();
            sv.Content = _modrinthModResults;
            resCard.Child = sv;
            Grid.SetRow(resCard, 2);
            g.Children.Add(resCard);

            return g;
        }

        // ============================================================
        // PACKS & SHADERS TAB
        // ============================================================
        private FrameworkElement BuildPacksView()
        {
            Grid root = new Grid();
            root.Margin = new Thickness(30, 26, 30, 18);
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel header = new StackPanel();
            header.Children.Add(CreatePageHeader("Packs & Shaders", "Install and manage resource packs and shader packs via local files or Modrinth."));
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Controls bar
            Grid bar = new Grid();
            bar.Margin = new Thickness(0, 0, 0, 14);
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border typeToggle = new Border();
            typeToggle.Background = ThemeColors.Brush(ThemeColors.SurfaceHex);
            typeToggle.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            typeToggle.BorderThickness = new Thickness(1);
            typeToggle.CornerRadius = new CornerRadius(8);
            typeToggle.Padding = new Thickness(3);

            StackPanel typeStack = new StackPanel { Orientation = Orientation.Horizontal };
            _packsTypeResourceBtn = CreatePillToggle("Resource Packs", out _packsTypeResourceText, delegate
            {
                _activePackSubfolder = "resourcepacks";
                UpdatePackTypeToggleVisuals();
                RefreshInstalledPacks();
                if (_packsShowBrowser)
                {
                    SearchModrinthPacks();
                }
                else
                {
                    _modrinthPackResults.Children.Clear();
                    _modrinthPackStatus.Text = "Switch to Browse Modrinth to load popular resource packs.";
                }
            });
            _packsTypeShaderBtn = CreatePillToggle("Shader Packs", out _packsTypeShaderText, delegate
            {
                _activePackSubfolder = "shaderpacks";
                UpdatePackTypeToggleVisuals();
                RefreshInstalledPacks();
                if (_packsShowBrowser)
                {
                    SearchModrinthPacks();
                }
                else
                {
                    _modrinthPackResults.Children.Clear();
                    _modrinthPackStatus.Text = "Switch to Browse Modrinth to load popular shader packs.";
                }
            });
            typeStack.Children.Add(_packsTypeResourceBtn);
            typeStack.Children.Add(_packsTypeShaderBtn);
            typeToggle.Child = typeStack;
            Grid.SetColumn(typeToggle, 0);
            bar.Children.Add(typeToggle);

            Border subToggle = new Border();
            subToggle.Background = ThemeColors.Brush(ThemeColors.SurfaceHex);
            subToggle.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            subToggle.BorderThickness = new Thickness(1);
            subToggle.CornerRadius = new CornerRadius(8);
            subToggle.Padding = new Thickness(3);

            StackPanel subStack = new StackPanel { Orientation = Orientation.Horizontal };
            _packsSubInstalledBtn = CreatePillToggle("Installed", out _packsSubInstalledText, delegate
            {
                _packsShowBrowser = false;
                UpdatePacksSubView();
            });
            _packsSubBrowseBtn = CreatePillToggle("Browse Modrinth", out _packsSubBrowseText, delegate
            {
                _packsShowBrowser = true;
                UpdatePacksSubView();
                if (_packsBrowserLoadedKey != _activePackSubfolder)
                {
                    SearchModrinthPacks();
                }
            });
            subStack.Children.Add(_packsSubInstalledBtn);
            subStack.Children.Add(_packsSubBrowseBtn);
            subToggle.Child = subStack;
            Grid.SetColumn(subToggle, 2);
            bar.Children.Add(subToggle);

            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal };
            Button addFileBtn = CreatePrimaryButton("Add File");
            addFileBtn.Padding = new Thickness(13, 7, 13, 7);
            addFileBtn.FontSize = 12.5;
            addFileBtn.Margin = new Thickness(0, 0, 8, 0);
            addFileBtn.Click += OnAddLocalPackClick;
            actions.Children.Add(addFileBtn);

            Button openDirBtn = CreateSecondaryButton("Open Folder");
            openDirBtn.Margin = new Thickness(0, 0, 8, 0);
            openDirBtn.Click += delegate { OpenExplorerFolder(ModService.GetSubFolder(GetActiveInstanceDir(), _activePackSubfolder), true); };
            actions.Children.Add(openDirBtn);

            Button refreshBtn = CreateSecondaryButton("Refresh");
            refreshBtn.Click += delegate { RefreshInstalledPacks(); SetStatus("Pack list refreshed.", ThemeColors.PrimaryHex); };
            actions.Children.Add(refreshBtn);

            Grid.SetColumn(actions, 4);
            bar.Children.Add(actions);

            Grid.SetRow(bar, 1);
            root.Children.Add(bar);

            Grid body = new Grid();
            _packsInstalledPane = BuildPacksInstalledPane();
            _packsBrowsePane = BuildPacksBrowsePane();
            body.Children.Add(_packsInstalledPane);
            body.Children.Add(_packsBrowsePane);
            Grid.SetRow(body, 2);
            root.Children.Add(body);

            UpdatePackTypeToggleVisuals();
            UpdatePacksSubView();
            return root;
        }

        private FrameworkElement BuildPacksInstalledPane()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid infoRow = new Grid { Margin = new Thickness(2, 0, 2, 10) };
            infoRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            infoRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _packsSummaryBadge = new TextBlock { FontSize = 12, Foreground = ThemeColors.Brush(ThemeColors.MutedHex) };
            Grid.SetColumn(_packsSummaryBadge, 0);
            infoRow.Children.Add(_packsSummaryBadge);

            _packsFolderLabel = new TextBlock
            {
                FontSize = 11.5,
                Foreground = ThemeColors.Brush("#6E9481"),
                HorizontalAlignment = HorizontalAlignment.Right,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(_packsFolderLabel, 1);
            infoRow.Children.Add(_packsFolderLabel);

            Grid.SetRow(infoRow, 0);
            g.Children.Add(infoRow);

            Border listCard = CreateCard(new Thickness(10));
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _packsListPanel = new StackPanel();
            sv.Content = _packsListPanel;
            listCard.Child = sv;
            Grid.SetRow(listCard, 1);
            g.Children.Add(listCard);

            return g;
        }

        private FrameworkElement BuildPacksBrowsePane()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border searchCard = CreateCard(new Thickness(14, 12, 14, 12));
            searchCard.Margin = new Thickness(0, 0, 0, 10);

            Grid sg = new Grid();
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(116) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            sg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _modrinthPackQuery = new TextBox { Height = 35, ToolTip = "Search Modrinth packs or shaders (e.g. complementary, faithful, bsl)" };
            _modrinthPackQuery.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthPacks();
            };
            Grid packQueryWrap = WrapWithPlaceholder(_modrinthPackQuery, "Search Modrinth packs or shaders...");
            Grid.SetColumn(packQueryWrap, 0);
            sg.Children.Add(packQueryWrap);

            _modrinthPackMcVerBox = new TextBox
            {
                Height = 35,
                Text = "any",
                ToolTip = "Minecraft version (usually \"any\" works best for packs & shaders)"
            };
            _modrinthPackMcVerBox.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthPacks();
            };
            Grid.SetColumn(_modrinthPackMcVerBox, 2);
            sg.Children.Add(_modrinthPackMcVerBox);

            _modrinthPackSearchBtn = CreatePrimaryButton("Search");
            _modrinthPackSearchBtn.Height = 35;
            _modrinthPackSearchBtn.Padding = new Thickness(18, 0, 18, 0);
            _modrinthPackSearchBtn.Click += delegate { SearchModrinthPacks(); };
            Grid.SetColumn(_modrinthPackSearchBtn, 4);
            sg.Children.Add(_modrinthPackSearchBtn);

            searchCard.Child = sg;
            Grid.SetRow(searchCard, 0);
            g.Children.Add(searchCard);

            _modrinthPackStatus = new TextBlock
            {
                Text = "Search Modrinth for resource packs or shaders.",
                FontSize = 11.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                Margin = new Thickness(4, 0, 0, 8)
            };
            Grid.SetRow(_modrinthPackStatus, 1);
            g.Children.Add(_modrinthPackStatus);

            Border resCard = CreateCard(new Thickness(10));
            ScrollViewer sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _modrinthPackResults = new StackPanel();
            sv.Content = _modrinthPackResults;
            resCard.Child = sv;
            Grid.SetRow(resCard, 2);
            g.Children.Add(resCard);

            return g;
        }

        // ============================================================
        // SETTINGS TAB
        // ============================================================
        private FrameworkElement BuildSettingsView()
        {
            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            StackPanel content = new StackPanel();
            content.Margin = new Thickness(30, 26, 30, 28);
            content.Children.Add(CreatePageHeader("Settings", "Stored locally in launcher-settings.json."));

            // Server Settings Card
            Border serverCard = CreateCard(new Thickness(20, 18, 20, 18));
            serverCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ss = new StackPanel();
            ss.Children.Add(CreateCardHeading("Default Server"));

            Grid srvGrid = new Grid();
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });

            StackPanel hostCol = new StackPanel();
            hostCol.Children.Add(CreateFieldLabel("Server Host"));
            _settingsHostBox = new TextBox { Height = 36 };
            hostCol.Children.Add(_settingsHostBox);
            Grid.SetColumn(hostCol, 0);
            srvGrid.Children.Add(hostCol);

            StackPanel portCol = new StackPanel();
            portCol.Children.Add(CreateFieldLabel("Port"));
            _settingsPortBox = new TextBox { Height = 36 };
            portCol.Children.Add(_settingsPortBox);
            Grid.SetColumn(portCol, 2);
            srvGrid.Children.Add(portCol);

            ss.Children.Add(srvGrid);
            serverCard.Child = ss;
            content.Children.Add(serverCard);

            // Paths Card
            Border pathsCard = CreateCard(new Thickness(20, 18, 20, 18));
            pathsCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ps = new StackPanel();
            ps.Children.Add(CreateCardHeading("Directories & Launcher"));

            ps.Children.Add(CreateFieldLabel("Active Instance Directory (mods / resourcepacks / shaderpacks)"));
            Grid instRow = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            instRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            instRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            instRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _settingsInstanceBox = new TextBox { Height = 36 };
            Grid.SetColumn(_settingsInstanceBox, 0);
            instRow.Children.Add(_settingsInstanceBox);

            Button browseInstBtn = CreateSecondaryButton("Browse...");
            browseInstBtn.Height = 36;
            browseInstBtn.Margin = new Thickness(8, 0, 0, 0);
            browseInstBtn.Click += OnBrowseInstanceDirClick;
            Grid.SetColumn(browseInstBtn, 1);
            instRow.Children.Add(browseInstBtn);

            Button resetInstBtn = CreateSecondaryButton("Default");
            resetInstBtn.Height = 36;
            resetInstBtn.Margin = new Thickness(8, 0, 0, 0);
            resetInstBtn.Click += delegate { _settingsInstanceBox.Text = SettingsService.GetDefaultMinecraftDir(); };
            Grid.SetColumn(resetInstBtn, 2);
            instRow.Children.Add(resetInstBtn);
            ps.Children.Add(instRow);

            ps.Children.Add(CreateFieldLabel("Minecraft Launcher Executable"));
            Grid exeRow = new Grid();
            exeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            exeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            exeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _settingsExeBox = new TextBox { Height = 36 };
            Grid.SetColumn(_settingsExeBox, 0);
            exeRow.Children.Add(_settingsExeBox);

            Button browseExeBtn = CreateSecondaryButton("Browse...");
            browseExeBtn.Height = 36;
            browseExeBtn.Margin = new Thickness(8, 0, 0, 0);
            browseExeBtn.Click += OnBrowseMinecraftExeClick;
            Grid.SetColumn(browseExeBtn, 1);
            exeRow.Children.Add(browseExeBtn);

            Button detectExeBtn = CreateSecondaryButton("Auto-Detect");
            detectExeBtn.Height = 36;
            detectExeBtn.Margin = new Thickness(8, 0, 0, 0);
            detectExeBtn.Click += delegate
            {
                string detected = SettingsService.DetectDefaultMinecraftExe();
                _settingsExeBox.Text = detected;
                SetStatus("Detected launcher path: " + detected, ThemeColors.PrimaryHex);
            };
            Grid.SetColumn(detectExeBtn, 2);
            exeRow.Children.Add(detectExeBtn);
            ps.Children.Add(exeRow);

            pathsCard.Child = ps;
            content.Children.Add(pathsCard);

            // Java & Memory Card
            Border javaCard = CreateCard(new Thickness(20, 18, 20, 18));
            javaCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel js = new StackPanel();
            js.Children.Add(CreateCardHeading("Java Memory & JVM Flags"));

            Grid ramHead = new Grid();
            ramHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ramHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock rLbl = CreateFieldLabel("Allocated Memory (2–16 GB)");
            Grid.SetColumn(rLbl, 0);
            ramHead.Children.Add(rLbl);
            _settingsRamValue = new TextBlock
            {
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex)
            };
            Grid.SetColumn(_settingsRamValue, 1);
            ramHead.Children.Add(_settingsRamValue);
            js.Children.Add(ramHead);

            _settingsRamSlider = new Slider
            {
                Minimum = 2,
                Maximum = 16,
                IsSnapToTickEnabled = true,
                TickFrequency = 1,
                Margin = new Thickness(0, 0, 0, 14)
            };
            _settingsRamSlider.ValueChanged += OnSettingsRamChanged;
            js.Children.Add(_settingsRamSlider);

            Grid jvmHead = new Grid { Margin = new Thickness(0, 0, 0, 4) };
            jvmHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            jvmHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock jLbl = CreateFieldLabel("Custom JVM Flags (combined with -Xms/-Xmx when applied)");
            jLbl.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(jLbl, 0);
            jvmHead.Children.Add(jLbl);

            Button resetJvmBtn = CreateSecondaryButton("Reset to Recommended G1GC Flags");
            resetJvmBtn.Padding = new Thickness(11, 5, 11, 5);
            resetJvmBtn.FontSize = 11.5;
            resetJvmBtn.Click += delegate
            {
                _settingsJvmBox.Text = SettingsService.RecommendedG1GcFlags;
                SetStatus("JVM flags reset to recommended G1GC defaults.", ThemeColors.PrimaryHex);
            };
            Grid.SetColumn(resetJvmBtn, 1);
            jvmHead.Children.Add(resetJvmBtn);
            js.Children.Add(jvmHead);

            _settingsJvmBox = new TextBox
            {
                Height = 82,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = false,
                VerticalContentAlignment = VerticalAlignment.Top,
                Padding = new Thickness(10, 8, 10, 8),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12
            };
            js.Children.Add(_settingsJvmBox);

            javaCard.Child = js;
            content.Children.Add(javaCard);

            // Modrinth defaults card
            Border modrinthCard = CreateCard(new Thickness(20, 18, 20, 18));
            modrinthCard.Margin = new Thickness(0, 0, 0, 18);
            StackPanel ms = new StackPanel();
            ms.Children.Add(CreateCardHeading("Modrinth Defaults"));

            Grid mGrid = new Grid();
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel lCol = new StackPanel();
            lCol.Children.Add(CreateFieldLabel("Default Mod Loader"));
            _settingsLoaderCombo = new ComboBox { Height = 36 };
            _settingsLoaderCombo.Items.Add("fabric");
            _settingsLoaderCombo.Items.Add("neoforge");
            _settingsLoaderCombo.Items.Add("forge");
            _settingsLoaderCombo.Items.Add("quilt");
            _settingsLoaderCombo.Items.Add("any");
            lCol.Children.Add(_settingsLoaderCombo);
            Grid.SetColumn(lCol, 0);
            mGrid.Children.Add(lCol);

            StackPanel vCol = new StackPanel();
            vCol.Children.Add(CreateFieldLabel("Default MC Version Filter"));
            _settingsMcVerBox = new TextBox { Height = 36 };
            vCol.Children.Add(_settingsMcVerBox);
            Grid.SetColumn(vCol, 2);
            mGrid.Children.Add(vCol);

            ms.Children.Add(mGrid);
            StackPanel packUrlWrap = new StackPanel { Margin = new Thickness(0, 12, 0, 0) };
#if ADMIN_EDITION
            packUrlWrap.Children.Add(CreateFieldLabel("Watermelonia Pack Manifest URL (falls back to local watermelonia-pack.json if unreachable)"));
            _settingsPackUrlBox = new TextBox { Height = 36 };
            packUrlWrap.Children.Add(_settingsPackUrlBox);
#else
            packUrlWrap.Children.Add(CreateFieldLabel("Official Watermelonia Pack Source"));
            Border lockedPackUrlBox = new Border
            {
                Height = 36,
                Background = ThemeColors.Brush("#0E1C15"),
                BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(11, 0, 11, 0)
            };
            Grid lockedPackUrlGrid = new Grid();
            lockedPackUrlGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            lockedPackUrlGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock lockedPackUrlText = new TextBlock
            {
                Text = SettingsService.DefaultPackManifestUrl,
                FontSize = 12.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(lockedPackUrlText, 0);
            lockedPackUrlGrid.Children.Add(lockedPackUrlText);
            Border lockedOfficialTag = CreateSmallTag("OFFICIAL", "#163826", ThemeColors.PrimaryHex);
            Grid.SetColumn(lockedOfficialTag, 1);
            lockedPackUrlGrid.Children.Add(lockedOfficialTag);
            lockedPackUrlBox.Child = lockedPackUrlGrid;
            packUrlWrap.Children.Add(lockedPackUrlBox);
#endif
            ms.Children.Add(packUrlWrap);
            _settingsAutoSyncPackCheck = new CheckBox
            {
                Content = "Auto-sync Watermelonia Pack on launch",
                IsChecked = _settings.AutoSyncPack,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex),
                FontSize = 12.5,
                Margin = new Thickness(0, 14, 0, 0)
            };
            _settingsAutoSyncPackCheck.Checked += delegate
            {
                if (_syncingControls) return;
                _settings.AutoSyncPack = true;
                SaveSettingsSilent();
            };
            _settingsAutoSyncPackCheck.Unchecked += delegate
            {
                if (_syncingControls) return;
                _settings.AutoSyncPack = false;
                SaveSettingsSilent();
            };
            ms.Children.Add(_settingsAutoSyncPackCheck);
            modrinthCard.Child = ms;
            content.Children.Add(modrinthCard);

            // About / Edition card
            Border aboutCard = CreateCard(new Thickness(20, 16, 20, 16));
            aboutCard.Margin = new Thickness(0, 0, 0, 18);
            StackPanel ab = new StackPanel();
            ab.Children.Add(CreateCardHeading("About"));

            StackPanel verRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            verRow.Children.Add(new TextBlock
            {
                Text = SettingsService.AppDisplayTitle,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex),
                VerticalAlignment = VerticalAlignment.Center
            });
#if ADMIN_EDITION
            verRow.Children.Add(CreateSmallTag("ADMIN", "#2D2614", ThemeColors.WarningHex));
#else
            verRow.Children.Add(CreateSmallTag("PLAYER", "#163826", ThemeColors.PrimaryHex));
#endif
            ab.Children.Add(verRow);

            ab.Children.Add(new TextBlock
            {
#if ADMIN_EDITION
                Text = "Server-owner build with Watermelonia Pack manifest authoring and export tools. Keep this executable private.",
#else
                Text = "Official Watermelonia SMP client build. Syncs directly with the official Watermelonia Pack.",
#endif
                FontSize = 12,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                TextWrapping = TextWrapping.Wrap
            });
            aboutCard.Child = ab;
            content.Children.Add(aboutCard);

            // Save button row
            Grid saveRow = new Grid();
            saveRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            saveRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock cfgPathNote = new TextBlock
            {
                Text = "Config file: " + SettingsService.SettingsFilePath,
                FontSize = 11.5,
                Foreground = ThemeColors.Brush("#6E9481"),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 0, 12, 0)
            };
            Grid.SetColumn(cfgPathNote, 0);
            saveRow.Children.Add(cfgPathNote);

            Button saveBtn = CreatePrimaryButton("Save Settings");
            saveBtn.Padding = new Thickness(24, 10, 24, 10);
            saveBtn.Click += OnSaveSettingsClick;
            Grid.SetColumn(saveBtn, 1);
            saveRow.Children.Add(saveBtn);

            content.Children.Add(saveRow);
            scroll.Content = content;
            return scroll;
        }

        // ============================================================
        // LOGIC: PROFILES & SETTINGS
        // ============================================================
        private void LoadProfilesIntoUi()
        {
            _syncingControls = true;
            try
            {
                NeoForgeBootstrap.EnsureWatermeloniaProfile(SettingsService.GetDefaultMinecraftDir(), _settings.RamGb);
                _profiles = ProfileService.LoadProfiles();
                _profileCombo.Items.Clear();

                int selectedIdx = 0;
                int wmIdx = -1;
                bool matchedSaved = false;
                for (int i = 0; i < _profiles.Count; i++)
                {
                    _profileCombo.Items.Add(_profiles[i]);
                    if (string.Equals(_profiles[i].Key, "official:" + NeoForgeBootstrap.PROFILE_KEY, StringComparison.OrdinalIgnoreCase))
                    {
                        wmIdx = i;
                    }
                    if (!string.IsNullOrEmpty(_settings.SelectedProfileKey) &&
                        string.Equals(_profiles[i].Key, _settings.SelectedProfileKey, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIdx = i;
                        matchedSaved = true;
                    }
                }
                if (!matchedSaved && wmIdx >= 0)
                {
                    selectedIdx = wmIdx;
                    _settings.SelectedProfileKey = _profiles[wmIdx].Key;
                }

                if (_profileCombo.Items.Count > 0)
                {
                    _profileCombo.SelectedIndex = selectedIdx;
                }
                UpdateInstanceHintAndRamPreview();
            }
            finally
            {
                _syncingControls = false;
            }
        }

        private ProfileEntry GetSelectedProfile()
        {
            return _profileCombo == null ? null : _profileCombo.SelectedItem as ProfileEntry;
        }

        private string GetActiveInstanceDir()
        {
            if (!string.IsNullOrEmpty(_settings.ActiveInstanceDir))
            {
                return _settings.ActiveInstanceDir;
            }
            ProfileEntry p = GetSelectedProfile();
            if (p != null && !string.IsNullOrEmpty(p.GameDir))
            {
                return p.GameDir;
            }
            return SettingsService.GetDefaultMinecraftDir();
        }

        private void OnProfileSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingControls) return;
            ProfileEntry selected = GetSelectedProfile();
            if (selected == null) return;

            _settings.SelectedProfileKey = selected.Key;
            if (!string.IsNullOrEmpty(selected.GameDir))
            {
                _settings.ActiveInstanceDir = selected.GameDir;
                if (_settingsInstanceBox != null)
                {
                    _settingsInstanceBox.Text = selected.GameDir;
                }
            }
            SaveSettingsSilent();
            UpdateInstanceHintAndRamPreview();
            RefreshInstanceCounts();
            SetStatus("Selected profile: " + selected.Name, ThemeColors.PrimaryHex);
        }

        private void OnPlayRamChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_syncingControls) return;
            int gb = Math.Max(2, Math.Min(16, (int)Math.Round(_playRamSlider.Value)));
            _settings.RamGb = gb;
            _syncingControls = true;
            if (_settingsRamSlider != null) _settingsRamSlider.Value = gb;
            _syncingControls = false;
            UpdateInstanceHintAndRamPreview();
            SaveSettingsSilent();
        }

        private void OnSettingsRamChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_syncingControls) return;
            int gb = Math.Max(2, Math.Min(16, (int)Math.Round(_settingsRamSlider.Value)));
            _settings.RamGb = gb;
            _syncingControls = true;
            if (_playRamSlider != null) _playRamSlider.Value = gb;
            _syncingControls = false;
            UpdateInstanceHintAndRamPreview();
        }

        private void UpdateInstanceHintAndRamPreview()
        {
            int gb = Math.Max(2, Math.Min(16, _settings.RamGb));
            int minGb = Math.Min(gb, Math.Max(2, gb / 2));
            if (_playRamValue != null) _playRamValue.Text = gb + " GB";
            if (_settingsRamValue != null) _settingsRamValue.Text = gb + " GB";
            if (_playRamFlagsPreview != null)
            {
                _playRamFlagsPreview.Text = string.Format("Memory args preview: -Xms{0}G -Xmx{1}G  +  custom G1GC flags", minGb, gb);
            }
            if (_instancePathHint != null)
            {
                _instancePathHint.Text = "Instance folder: " + GetActiveInstanceDir();
            }
            if (_applyRamBtn != null)
            {
                ProfileEntry p = GetSelectedProfile();
                _applyRamBtn.IsEnabled = (p != null && p.IsOfficialProfile);
                _applyRamBtn.ToolTip = (p != null && p.IsOfficialProfile)
                    ? "Creates launcher_profiles.json.bak before updating JVM memory flags."
                    : "Select an official launcher_profiles.json profile to patch its JVM flags (RAM slider is still saved locally).";
            }
        }

        private void SyncSettingsControls()
        {
            _syncingControls = true;
            try
            {
                _settingsHostBox.Text = _settings.ServerHost;
                _settingsPortBox.Text = _settings.ServerPort.ToString();
                _settingsInstanceBox.Text = _settings.ActiveInstanceDir;
                _settingsExeBox.Text = _settings.MinecraftExePath;
                _settingsRamSlider.Value = _settings.RamGb;
                _playRamSlider.Value = _settings.RamGb;
                _settingsJvmBox.Text = _settings.JvmFlags;
                SelectComboString(_settingsLoaderCombo, _settings.DefaultLoader, "fabric");
                _settingsMcVerBox.Text = _settings.DefaultMcVersion;
                if (_settingsAutoSyncPackCheck != null) _settingsAutoSyncPackCheck.IsChecked = _settings.AutoSyncPack;
#if ADMIN_EDITION
                if (_settingsPackUrlBox != null) _settingsPackUrlBox.Text = _settings.PackManifestUrl;
                if (_packSourceBox != null) _packSourceBox.Text = _settings.PackManifestUrl;
#else
                if (_packSourceReadOnlyText != null) _packSourceReadOnlyText.Text = SettingsService.DefaultPackManifestUrl;
#endif
                if (_serverAddressTitle != null) _serverAddressTitle.Text = FormatServerAddress();
                if (_miniServerHost != null) _miniServerHost.Text = _settings.ServerHost;
                UpdateInstanceHintAndRamPreview();
            }
            finally
            {
                _syncingControls = false;
            }
        }

        private void OnSaveSettingsClick(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(_settingsPortBox.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                ShowWarn("Port must be a number between 1 and 65535.");
                return;
            }

            _settings.ServerHost = string.IsNullOrEmpty(_settingsHostBox.Text.Trim()) ? "play.watermelonia.org" : _settingsHostBox.Text.Trim();
            _settings.ServerPort = port;
            _settings.ActiveInstanceDir = string.IsNullOrEmpty(_settingsInstanceBox.Text.Trim()) ? SettingsService.GetDefaultMinecraftDir() : _settingsInstanceBox.Text.Trim();
            _settings.MinecraftExePath = _settingsExeBox.Text.Trim();
            _settings.RamGb = Math.Max(2, Math.Min(16, (int)Math.Round(_settingsRamSlider.Value)));
            _settings.JvmFlags = string.IsNullOrEmpty(_settingsJvmBox.Text.Trim()) ? SettingsService.RecommendedG1GcFlags : _settingsJvmBox.Text.Trim();
            _settings.DefaultLoader = _settingsLoaderCombo.SelectedItem != null ? _settingsLoaderCombo.SelectedItem.ToString() : "fabric";
            _settings.DefaultMcVersion = string.IsNullOrEmpty(_settingsMcVerBox.Text.Trim()) ? "any" : _settingsMcVerBox.Text.Trim();
            if (_settingsAutoSyncPackCheck != null) _settings.AutoSyncPack = (_settingsAutoSyncPackCheck.IsChecked == true);
#if ADMIN_EDITION
            if (_settingsPackUrlBox != null)
            {
                _settings.PackManifestUrl = string.IsNullOrEmpty(_settingsPackUrlBox.Text.Trim())
                    ? SettingsService.DefaultPackManifestUrl
                    : _settingsPackUrlBox.Text.Trim();
            }
#else
            _settings.PackManifestUrl = SettingsService.DefaultPackManifestUrl;
#endif

            try
            {
                SettingsService.Save(_settings);
                _serverAddressTitle.Text = FormatServerAddress();
                _miniServerHost.Text = _settings.ServerHost;
                SelectComboString(_modrinthLoaderCombo, _settings.DefaultLoader, "fabric");
                _modrinthMcVerBox.Text = _settings.DefaultMcVersion;
#if ADMIN_EDITION
                if (_packSourceBox != null) _packSourceBox.Text = _settings.PackManifestUrl;
#endif
                UpdateInstanceHintAndRamPreview();
                RefreshInstanceCounts();
                SetStatus("Settings saved to launcher-settings.json.", ThemeColors.PrimaryHex);
                RefreshServerPing();
            }
            catch (Exception ex)
            {
                ShowError("Failed to save settings: " + ex.Message);
            }
        }

        private void SaveSettingsSilent()
        {
            try
            {
                SettingsService.Save(_settings);
            }
            catch
            {
                // Avoid annoying popups during slider drag.
            }
        }

        private void OnApplyRamClick(object sender, RoutedEventArgs e)
        {
            ProfileEntry p = GetSelectedProfile();
            if (p == null || !p.IsOfficialProfile)
            {
                ShowWarn("Select an official profile loaded from launcher_profiles.json to apply JVM flags.");
                return;
            }

            try
            {
                string backupPath;
                string newArgs = ProfileService.ApplyRamToOfficialProfile(p, _settings.RamGb, _settings.JvmFlags, out backupPath);
                SaveSettingsSilent();
                SetStatus("Updated " + p.Name + " JVM args (backup saved to launcher_profiles.json.bak).", ThemeColors.PrimaryHex);
                MessageBox.Show(
                    "Applied memory flags to profile \"" + p.Name + "\".\n\nBackup:\n" + backupPath + "\n\nNew javaArgs:\n" + newArgs,
                    "RAM Applied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not update launcher_profiles.json:\n" + ex.Message);
            }
        }

        private Border BuildUpdateBanner()
        {
            Border banner = new Border
            {
                Background = ThemeColors.Brush("#123020"),
                BorderBrush = ThemeColors.Brush("#2ECC71"),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(20, 10, 20, 10),
                Visibility = Visibility.Collapsed
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            _updateBannerTitle = new TextBlock
            {
                Text = "Launcher update available",
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex)
            };
            _updateBannerNotes = new TextBlock
            {
                Text = "",
                FontSize = 11.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                TextTrimming = TextTrimming.CharacterEllipsis,
                Visibility = Visibility.Collapsed
            };
            meta.Children.Add(_updateBannerTitle);
            meta.Children.Add(_updateBannerNotes);
            Grid.SetColumn(meta, 0);
            g.Children.Add(meta);

            _updateNowBtn = CreatePrimaryButton("Update");
            _updateNowBtn.Padding = new Thickness(16, 7, 16, 7);
            _updateNowBtn.FontSize = 12.5;
            _updateNowBtn.VerticalAlignment = VerticalAlignment.Center;
            _updateNowBtn.Click += OnApplyLauncherUpdateClick;
            Grid.SetColumn(_updateNowBtn, 1);
            g.Children.Add(_updateNowBtn);

            banner.Child = g;
            return banner;
        }

        private void CheckForLauncherUpdateAsync()
        {
            string currentVer = SettingsService.CURRENT_LAUNCHER_VERSION;
            string updateUrl = SettingsService.LAUNCHER_UPDATE_URL;

            Task.Run(delegate
            {
                try
                {
                    LauncherUpdateInfo info = UpdateService.CheckForUpdate(currentVer, updateUrl);
                    if (info == null) return;

                    RunOnUi(delegate
                    {
                        _pendingUpdate = info;
                        _updateBannerTitle.Text = "New update from Tribe Leader Ricky — v" + info.Version + " (" + SettingsService.EditionName + ")!";
                        if (!string.IsNullOrEmpty(info.Notes))
                        {
                            _updateBannerNotes.Text = info.Notes;
                            _updateBannerNotes.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            _updateBannerNotes.Visibility = Visibility.Collapsed;
                        }
                        _updateNowBtn.Content = "Update to v" + info.Version;
                        _updateBanner.Visibility = Visibility.Visible;
                        MessageBox.Show(
                            this,
                            "Oh! There is a new update from Tribe Leader Ricky (v" + info.Version + " " + SettingsService.EditionName + ")!\n\n" +
                            (string.IsNullOrEmpty(info.Notes) ? "Click Update in the top banner to grab the latest version." : info.Notes),
                            "New " + SettingsService.EditionName + " Update Available",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    });
                }
                catch
                {
                    // Fail silently when offline or update manifest is not published yet.
                }
            });
        }

        private void OnApplyLauncherUpdateClick(object sender, RoutedEventArgs e)
        {
            LauncherUpdateInfo info = _pendingUpdate;
            if (info == null) return;

            string currentExePath = "";
            try
            {
                currentExePath = Process.GetCurrentProcess().MainModule.FileName;
            }
            catch
            {
                currentExePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            }

            if (string.IsNullOrEmpty(currentExePath) || !File.Exists(currentExePath))
            {
                ShowError("Could not determine the running launcher executable path.");
                return;
            }

            int currentPid = Process.GetCurrentProcess().Id;
            _updateNowBtn.IsEnabled = false;
            _updateNowBtn.Content = "Downloading...";
            SetStatus("Downloading launcher update v" + info.Version + "...", ThemeColors.WarningHex);

            Task.Run(delegate
            {
                try
                {
                    int lastPct = -1;
                    string updateExe = UpdateService.DownloadUpdate(info, currentExePath, delegate(long got, long total)
                    {
                        if (total > 0)
                        {
                            int pct = (int)Math.Min(100, (got * 100L) / total);
                            if (pct >= lastPct + 5 || pct == 100)
                            {
                                lastPct = pct;
                                RunOnUi(delegate { _updateNowBtn.Content = "Updating " + pct + "%"; });
                            }
                        }
                    });

                    RunOnUi(delegate
                    {
                        MessageBox.Show(
                            this,
                            "Watermelonia Launcher v" + info.Version + " is ready to install.\n\n" +
                            "When it restarts, if Windows shows a \"Windows protected your PC\" popup, click:\n" +
                            "   More info  ->  Run anyway",
                            "Updating to v" + info.Version,
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        UpdateService.ApplyUpdateAndRelaunch(currentExePath, updateExe, currentPid);
                        SetStatus("Restarting to apply v" + info.Version + "...", ThemeColors.PrimaryHex);
                        Application.Current.Shutdown();
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        _updateNowBtn.IsEnabled = true;
                        _updateNowBtn.Content = "Update to v" + info.Version;
                        ShowError("Launcher update failed:\n" + ex.Message);
                    });
                }
            });
        }

        private void SetPlayPackStatus(string message, string dotHex)
        {
            if (_playPackSyncText != null) _playPackSyncText.Text = message;
            if (_playPackSyncDot != null) _playPackSyncDot.Background = ThemeColors.Brush(dotHex);
        }

        private string GetActivePackSource()
        {
#if ADMIN_EDITION
            return string.IsNullOrEmpty(_settings.PackManifestUrl) ? SettingsService.DefaultPackManifestUrl : _settings.PackManifestUrl;
#else
            return SettingsService.DefaultPackManifestUrl;
#endif
        }

        private void CheckPackOnStartupAsync()
        {
            if (System.Threading.Interlocked.CompareExchange(ref _packSyncInFlight, 1, 0) != 0)
            {
                return;
            }

            string source = GetActivePackSource();
            string instanceDir = GetActiveInstanceDir();
            bool autoSync = _settings.AutoSyncPack;

            Task.Run(delegate
            {
                try
                {
                    string resolved;
                    bool usedFallback;
                    string remoteErr;
                    PackManifest manifest = PackSyncService.LoadManifest(source, out resolved, out usedFallback, out remoteErr);
                    int pending = 0;
                    for (int i = 0; i < manifest.Mods.Count; i++)
                    {
                        string st = PackSyncService.EvaluateModStatus(instanceDir, manifest.Mods[i]);
                        if (st == "Missing" || st == "Outdated")
                        {
                            pending++;
                        }
                    }

                    PackSyncState localState = PackSyncService.LoadLocalState(instanceDir);
                    bool versionDiff = !string.Equals(localState.Version, manifest.Version, StringComparison.OrdinalIgnoreCase);

                    if (pending == 0 && !versionDiff)
                    {
                        RunOnUi(delegate
                        {
                            SetPlayPackStatus("Watermelonia Pack v" + manifest.Version + " up to date", ThemeColors.PrimaryHex);
                        });
                        return;
                    }

                    if (!autoSync)
                    {
                        RunOnUi(delegate
                        {
                            string msg = pending > 0
                                ? string.Format("Pack update available: v{0} ({1} mod(s) pending)", manifest.Version, pending)
                                : string.Format("Pack update available: v{0}", manifest.Version);
                            SetPlayPackStatus(msg, ThemeColors.WarningHex);
                        });
                        return;
                    }

                    RunOnUi(delegate
                    {
                        SetPlayPackStatus("Auto-syncing Watermelonia Pack v" + manifest.Version + "...", ThemeColors.WarningHex);
                    });

                    PackSyncReport report = PackSyncService.SyncPack(source, instanceDir, delegate(string progress)
                    {
                        RunOnUi(delegate
                        {
                            SetPlayPackStatus(progress, ThemeColors.WarningHex);
                            SetStatus(progress, ThemeColors.WarningHex);
                        });
                    });

                    RunOnUi(delegate
                    {
                        _modsLoadedOnce = false;
                        _packsLoadedOnce = false;
                        _countsLoadedOnce = true;
                        RefreshInstanceCounts();
                        RefreshPackSyncLocalState();
                        int changed = report.Downloaded + report.Updated + report.Disabled;
                        if (report.Errors.Count == 0)
                        {
                            string msg = changed > 0
                                ? string.Format("Pack v{0} synced ({1} updated)", report.ManifestVersion, changed)
                                : string.Format("Watermelonia Pack v{0} up to date", report.ManifestVersion);
                            SetPlayPackStatus(msg, ThemeColors.PrimaryHex);
                            if (changed > 0) SetStatus(msg, ThemeColors.PrimaryHex);
                        }
                        else
                        {
                            SetPlayPackStatus(string.Format("Pack v{0} synced with {1} warning(s)", report.ManifestVersion, report.Errors.Count), ThemeColors.WarningHex);
                        }
                    });
                }
                catch
                {
                    RunOnUi(delegate
                    {
                        SetPlayPackStatus("Pack sync offline — using local mods", ThemeColors.MutedHex);
                    });
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _packSyncInFlight, 0);
                }
            });
        }

        private void OnLaunchMinecraftClick(object sender, RoutedEventArgs e)
        {
            if (System.Threading.Interlocked.CompareExchange(ref _launchInFlight, 1, 0) != 0)
            {
                return;
            }

            if (!_settings.AutoSyncPack)
            {
                try
                {
                    SpawnMinecraftLauncher();
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _launchInFlight, 0);
                }
                return;
            }

            string source = GetActivePackSource();
            string instanceDir = GetActiveInstanceDir();

            _launchBtn.IsEnabled = false;
            _launchBtn.Content = "Syncing Pack...";
            SetPlayPackStatus("Checking Watermelonia Pack before launch...", ThemeColors.WarningHex);
            SetStatus("Syncing Watermelonia Pack before launch...", ThemeColors.WarningHex);

            Task.Run(delegate
            {
                string finalStatus = "";
                string finalDot = ThemeColors.PrimaryHex;

                if (System.Threading.Interlocked.CompareExchange(ref _packSyncInFlight, 1, 0) == 0)
                {
                    try
                    {
                        PackSyncReport report = PackSyncService.SyncPack(source, instanceDir, delegate(string progress)
                        {
                            RunOnUi(delegate
                            {
                                SetPlayPackStatus(progress, ThemeColors.WarningHex);
                                SetStatus(progress, ThemeColors.WarningHex);
                            });
                        });

                        int changed = report.Downloaded + report.Updated + report.Disabled;
                        if (report.Errors.Count == 0)
                        {
                            finalStatus = changed > 0
                                ? string.Format("Pack v{0} synced ({1} updated)", report.ManifestVersion, changed)
                                : string.Format("Watermelonia Pack v{0} up to date", report.ManifestVersion);
                            finalDot = ThemeColors.PrimaryHex;
                        }
                        else
                        {
                            finalStatus = string.Format("Pack v{0} synced ({1} warning(s))", report.ManifestVersion, report.Errors.Count);
                            finalDot = ThemeColors.WarningHex;
                        }

                        // Auto-sync recommended shader & resource packs + sensible first-run defaults
                        ExtrasSync.SyncRecommendedPacksAndDefaults(instanceDir, delegate(string progress)
                        {
                            RunOnUi(delegate
                            {
                                SetPlayPackStatus(progress, ThemeColors.WarningHex);
                                SetStatus(progress, ThemeColors.WarningHex);
                            });
                        });

                        // Auto-install NeoForge 21.1.269 + portable Java 21 if missing, and ensure Watermelonia profile
                        string defaultMcDir = SettingsService.GetDefaultMinecraftDir();
                        NeoForgeBootstrap.EnsureWatermeloniaProfile(defaultMcDir, _settings.RamGb);
                        if (!NeoForgeBootstrap.IsNeoForgeInstalled(defaultMcDir))
                        {
                            NeoForgeBootstrap.InstallNeoForgeIfMissing(defaultMcDir, delegate(string progress)
                            {
                                RunOnUi(delegate
                                {
                                    SetPlayPackStatus(progress, ThemeColors.WarningHex);
                                    SetStatus(progress, ThemeColors.WarningHex);
                                });
                            });
                            finalStatus = "NeoForge " + NeoForgeBootstrap.NEOFORGE_VERSION + " ready & " + finalStatus;
                        }
                    }
                    catch (Exception ex)
                    {
                        finalStatus = "Pack sync skipped (" + ex.Message + ")";
                        finalDot = ThemeColors.MutedHex;
                    }
                    finally
                    {
                        System.Threading.Interlocked.Exchange(ref _packSyncInFlight, 0);
                    }
                }
                else
                {
                    finalStatus = "Pack sync already running — launching Minecraft";
                    finalDot = ThemeColors.WarningHex;
                }

                RunOnUi(delegate
                {
                    try
                    {
                        _launchBtn.IsEnabled = true;
                        _launchBtn.Content = "Launch Minecraft";
                        _modsLoadedOnce = false;
                        _packsLoadedOnce = false;
                        _countsLoadedOnce = true;
                        RefreshInstanceCounts();
                        RefreshPackSyncLocalState();
                        SetPlayPackStatus(finalStatus, finalDot);
                        SpawnMinecraftLauncher();
                    }
                    finally
                    {
                        System.Threading.Interlocked.Exchange(ref _launchInFlight, 0);
                    }
                });
            });
        }

        private void SpawnMinecraftLauncher()
        {
            string exe = _settings.MinecraftExePath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe))
            {
                string detected = SettingsService.DetectDefaultMinecraftExe();
                if (File.Exists(detected))
                {
                    exe = detected;
                    _settings.MinecraftExePath = exe;
                    SaveSettingsSilent();
                }
                else
                {
                    ShowWarn("Minecraft Launcher executable was not found:\n" + exe + "\n\nUpdate the path in Settings.");
                    return;
                }
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exe;
                psi.UseShellExecute = true;
                string exeDir = System.IO.Path.GetDirectoryName(exe);
                if (!string.IsNullOrEmpty(exeDir) && Directory.Exists(exeDir))
                {
                    psi.WorkingDirectory = exeDir;
                }
                Process.Start(psi);
                SetStatus("Launched Minecraft Launcher.", ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                ShowError("Failed to launch Minecraft Launcher:\n" + ex.Message);
            }
        }

        private void OnCopyIpClick(object sender, RoutedEventArgs e)
        {
            string addr = FormatServerAddress();
            try
            {
                Clipboard.SetText(addr);
                SetStatus("Copied " + addr + " to clipboard.", ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                ShowError("Could not copy to clipboard: " + ex.Message);
            }
        }

        private string FormatServerAddress()
        {
            if (_settings.ServerPort == 25565)
            {
                return _settings.ServerHost;
            }
            return string.Format("{0}:{1}", _settings.ServerHost, _settings.ServerPort);
        }

        private void OnBrowseInstanceDirClick(object sender, RoutedEventArgs e)
        {
            using (System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog())
            {
                dlg.Description = "Select active Minecraft instance folder (contains mods, resourcepacks, shaderpacks)";
                dlg.SelectedPath = Directory.Exists(_settingsInstanceBox.Text) ? _settingsInstanceBox.Text : SettingsService.GetDefaultMinecraftDir();
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _settingsInstanceBox.Text = dlg.SelectedPath;
                }
            }
        }

        private void OnBrowseMinecraftExeClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Title = "Select Minecraft Launcher Executable";
            dlg.Filter = "Executables (*.exe)|*.exe|All Files (*.*)|*.*";
            if (!string.IsNullOrEmpty(_settingsExeBox.Text) && File.Exists(_settingsExeBox.Text))
            {
                string exeDir = System.IO.Path.GetDirectoryName(_settingsExeBox.Text);
                if (!string.IsNullOrEmpty(exeDir) && Directory.Exists(exeDir))
                {
                    dlg.InitialDirectory = exeDir;
                }
            }
            if (dlg.ShowDialog(this) == true)
            {
                _settingsExeBox.Text = dlg.FileName;
            }
        }

        // ============================================================
        // SERVER PING
        // ============================================================
        private void RunOnUi(Action action)
        {
            if (action == null || _isClosing || Dispatcher.HasShutdownStarted || Dispatcher.HasShutdownFinished)
            {
                return;
            }
            try
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (_isClosing || Dispatcher.HasShutdownStarted || Dispatcher.HasShutdownFinished)
                    {
                        return;
                    }
                    action();
                }));
            }
            catch (InvalidOperationException)
            {
                // Window closed before queued UI callback executed.
            }
            catch (TaskCanceledException)
            {
            }
        }

        private void RefreshServerPing()
        {
            if (System.Threading.Interlocked.CompareExchange(ref _pingInFlight, 1, 0) != 0)
            {
                return;
            }

            string host = _settings.ServerHost;
            int port = _settings.ServerPort;
            _refreshPingBtn.IsEnabled = false;
            _statusBadge.Background = ThemeColors.Brush("#2D2614");
            _statusBadge.BorderBrush = ThemeColors.Brush("#5E4B1E");
            _statusBadgeText.Text = "CHECKING...";
            _statusBadgeText.Foreground = ThemeColors.Brush(ThemeColors.WarningHex);
            _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.WarningHex);

            Task.Run(delegate
            {
                ServerPingResult res = null;
                try
                {
                    res = MinecraftPingClient.Ping(host, port, 4500);
                }
                catch (Exception ex)
                {
                    res = new ServerPingResult();
                    res.Host = host;
                    res.Port = port;
                    res.ErrorMessage = ex.Message;
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _pingInFlight, 0);
                }

                RunOnUi(delegate
                {
                    _refreshPingBtn.IsEnabled = true;
                    ApplyPingResult(res);
                });
            });
        }

        private void ApplyPingResult(ServerPingResult res)
        {
            if (res.Online)
            {
                _statusBadge.Background = ThemeColors.Brush(ThemeColors.PrimaryDarkHex);
                _statusBadge.BorderBrush = ThemeColors.Brush("#2ECC71");
                _statusBadgeText.Text = "ONLINE";
                _statusBadgeText.Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex);
                _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.PrimaryHex);

                _playersValue.Text = string.Format("{0} / {1}", res.PlayersOnline, res.PlayersMax);
                _latencyValue.Text = string.Format("{0} ms", res.LatencyMs);
                _versionValue.Text = string.IsNullOrEmpty(res.VersionName) ? "Online" : res.VersionName;

                _motdBlock.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
                _motdBlock.Inlines.Clear();
                if (res.MotdSegments != null && res.MotdSegments.Count > 0)
                {
                    for (int i = 0; i < res.MotdSegments.Count; i++)
                    {
                        MotdSegment seg = res.MotdSegments[i];
                        Run r = new Run(seg.Text);
                        try
                        {
                            r.Foreground = ThemeColors.Brush(seg.ColorHex);
                        }
                        catch
                        {
                            r.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
                        }
                        if (seg.Bold) r.FontWeight = FontWeights.Bold;
                        if (seg.Italic) r.FontStyle = FontStyles.Italic;
                        _motdBlock.Inlines.Add(r);
                    }
                }
                else
                {
                    _motdBlock.Text = "(No MOTD provided)";
                }

                SetStatus(string.Format("Server online · {0}/{1} players · {2} ms", res.PlayersOnline, res.PlayersMax, res.LatencyMs), ThemeColors.PrimaryHex);
            }
            else
            {
                _statusBadge.Background = ThemeColors.Brush(ThemeColors.AccentDarkHex);
                _statusBadge.BorderBrush = ThemeColors.Brush(ThemeColors.AccentHex);
                _statusBadgeText.Text = "OFFLINE";
                _statusBadgeText.Foreground = ThemeColors.Brush(ThemeColors.AccentHex);
                _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.AccentHex);

                _playersValue.Text = "-- / --";
                _latencyValue.Text = "-- ms";
                _versionValue.Text = "Unreachable";
                _motdBlock.Foreground = ThemeColors.Brush(ThemeColors.TextHex);
                _motdBlock.Inlines.Clear();
                _motdBlock.Text = string.IsNullOrEmpty(res.ErrorMessage) ? "Unable to reach server." : res.ErrorMessage;
                _motdBlock.Foreground = ThemeColors.Brush(ThemeColors.MutedHex);

                SetStatus("Server unreachable: " + res.ErrorMessage, ThemeColors.AccentHex);
            }
        }

        // ============================================================
        // MODS LOGIC
        // ============================================================
        private void UpdateModsSubView()
        {
            StylePill(_modsSubInstalledBtn, _modsSubInstalledText, !_modsShowBrowser);
            StylePill(_modsSubBrowseBtn, _modsSubBrowseText, _modsShowBrowser);
            _modsInstalledPane.Visibility = _modsShowBrowser ? Visibility.Collapsed : Visibility.Visible;
            _modsBrowsePane.Visibility = _modsShowBrowser ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RefreshInstanceCounts()
        {
            string dir = GetActiveInstanceDir();
            if (_quickModsCount != null) _quickModsCount.Text = ModService.CountSafe(dir, "mods", true).ToString();
            if (_quickResourcePacksCount != null) _quickResourcePacksCount.Text = ModService.CountSafe(dir, "resourcepacks", false).ToString();
            if (_quickShadersCount != null) _quickShadersCount.Text = ModService.CountSafe(dir, "shaderpacks", false).ToString();
        }

        private void RefreshInstalledMods()
        {
            string dir = GetActiveInstanceDir();
            string modsDir = ModService.GetSubFolder(dir, "mods");
            _modsFolderLabel.Text = modsDir;
            _currentMods = ModService.ListMods(dir);

            int enabled = 0;
            int disabled = 0;
            for (int i = 0; i < _currentMods.Count; i++)
            {
                if (_currentMods[i].Enabled) enabled++;
                else disabled++;
            }

            _modsSummaryBadge.Text = string.Format("{0} enabled · {1} disabled", enabled, disabled);
            RenderInstalledMods();
            RefreshInstanceCounts();
        }

        private void RenderInstalledMods()
        {
            _modsListPanel.Children.Clear();
            string filter = _modsFilterBox == null ? "" : _modsFilterBox.Text.Trim();

            int shown = 0;
            for (int i = 0; i < _currentMods.Count; i++)
            {
                ModFileItem mod = _currentMods[i];
                if (!string.IsNullOrEmpty(filter))
                {
                    bool hit = mod.DisplayName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                               mod.FileName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!hit) continue;
                }
                _modsListPanel.Children.Add(BuildModRowCard(mod));
                shown++;
            }

            if (shown == 0)
            {
                string msg = _currentMods.Count == 0
                    ? "No mods found in this instance's mods/ folder yet.\nAdd a local .jar or switch to Browse Modrinth to install one."
                    : "No installed mods match your filter.";
                _modsListPanel.Children.Add(CreateEmptyState(msg));
            }
        }

        private Border BuildModRowCard(ModFileItem mod)
        {
            Border row = new Border();
            row.Background = ThemeColors.Brush(mod.Enabled ? ThemeColors.SurfaceElevatedHex : "#111C17");
            row.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            row.BorderThickness = new Thickness(1);
            row.CornerRadius = new CornerRadius(8);
            row.Padding = new Thickness(14, 11, 14, 11);
            row.Margin = new Thickness(0, 0, 0, 7);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border dot = new Border();
            dot.Width = 10;
            dot.Height = 10;
            dot.CornerRadius = new CornerRadius(5);
            dot.Background = ThemeColors.Brush(mod.Enabled ? ThemeColors.PrimaryHex : "#52665C");
            dot.VerticalAlignment = VerticalAlignment.Center;
            dot.Margin = new Thickness(0, 0, 12, 0);
            Grid.SetColumn(dot, 0);
            g.Children.Add(dot);

            StackPanel meta = new StackPanel();
            StackPanel titleLine = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock nameTxt = new TextBlock
            {
                Text = mod.DisplayName,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(mod.Enabled ? ThemeColors.TextHex : ThemeColors.MutedHex)
            };
            titleLine.Children.Add(nameTxt);

            if (!string.IsNullOrEmpty(mod.ModVersion))
            {
                titleLine.Children.Add(CreateSmallTag("v" + mod.ModVersion, "#1C3528", ThemeColors.MutedHex));
            }
            if (!string.IsNullOrEmpty(mod.ModLoaderHint))
            {
                titleLine.Children.Add(CreateSmallTag(mod.ModLoaderHint, "#163826", ThemeColors.PrimaryHex));
            }
            if (!mod.Enabled)
            {
                titleLine.Children.Add(CreateSmallTag("DISABLED", ThemeColors.AccentDarkHex, ThemeColors.AccentHex));
            }
            meta.Children.Add(titleLine);

            TextBlock subTxt = new TextBlock
            {
                Text = string.Format("{0}  ·  {1}", mod.FileName, mod.SizeText),
                FontSize = 11.5,
                Foreground = ThemeColors.Brush("#6F9280"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 3, 12, 0)
            };
            meta.Children.Add(subTxt);
            Grid.SetColumn(meta, 1);
            g.Children.Add(meta);

            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            ModFileItem captured = mod;

            Button toggleBtn = CreateSecondaryButton(mod.Enabled ? "Disable" : "Enable");
            toggleBtn.MinWidth = 74;
            toggleBtn.Margin = new Thickness(0, 0, 7, 0);
            toggleBtn.Click += delegate
            {
                try
                {
                    ModService.ToggleMod(captured);
                    RefreshInstalledMods();
                    SetStatus((captured.Enabled ? "Disabled " : "Enabled ") + captured.DisplayName + ".", ThemeColors.PrimaryHex);
                }
                catch (Exception ex)
                {
                    ShowError("Could not toggle mod: " + ex.Message);
                }
            };
            actions.Children.Add(toggleBtn);

            Button delBtn = CreateDangerButton("Delete");
            delBtn.Click += delegate
            {
                MessageBoxResult confirm = MessageBox.Show(
                    "Permanently delete \"" + captured.FileName + "\"?",
                    "Delete Mod",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);
                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        ModService.DeleteMod(captured);
                        RefreshInstalledMods();
                        SetStatus("Deleted " + captured.FileName + ".", ThemeColors.AccentHex);
                    }
                    catch (Exception ex)
                    {
                        ShowError("Could not delete mod: " + ex.Message);
                    }
                }
            };
            actions.Children.Add(delBtn);

            Grid.SetColumn(actions, 2);
            g.Children.Add(actions);

            row.Child = g;
            return row;
        }

        private void OnAddLocalModClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Title = "Select Minecraft Mod (.jar)";
            dlg.Filter = "Mod JAR Files (*.jar;*.jar.disabled)|*.jar;*.jar.disabled|All Files (*.*)|*.*";
            dlg.Multiselect = true;
            if (dlg.ShowDialog(this) != true) return;

            string modsDir = ModService.GetSubFolder(GetActiveInstanceDir(), "mods");
            int added = 0;
            try
            {
                ModService.EnsureFolder(modsDir);
                for (int i = 0; i < dlg.FileNames.Length; i++)
                {
                    ModService.AddLocalFile(dlg.FileNames[i], modsDir, true);
                    added++;
                }
                SetStatus(string.Format("Added {0} mod file(s) to mods/.", added), ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                ShowError("Could not add mod file: " + ex.Message);
            }
            finally
            {
                if (added > 0)
                {
                    RefreshInstalledMods();
                }
            }
        }

        private void SearchModrinthMods()
        {
            string query = _modrinthModQuery.Text.Trim();
            string loader = _modrinthLoaderCombo.SelectedItem != null ? _modrinthLoaderCombo.SelectedItem.ToString() : "fabric";
            string mcVer = _modrinthMcVerBox.Text.Trim();
            string sortIndex = string.IsNullOrEmpty(query) ? "downloads" : "relevance";
            int seq = ++_modSearchSeq;

            _modsBrowserLoaded = true;
            _modrinthModSearchBtn.IsEnabled = false;
            _modrinthModStatus.Text = string.IsNullOrEmpty(query)
                ? string.Format("Loading popular {0} mods for {1}...", loader, string.IsNullOrEmpty(mcVer) ? "any" : mcVer)
                : string.Format("Searching Modrinth for \"{0}\"...", query);
            _modrinthModResults.Children.Clear();

            Task.Run(delegate
            {
                try
                {
                    List<ModrinthProject> results = ModrinthClient.Search(query, "mod", loader, mcVer, 20, sortIndex);
                    RunOnUi(delegate
                    {
                        if (seq != _modSearchSeq) return;
                        _modrinthModSearchBtn.IsEnabled = true;
                        RenderModrinthResults(results, _modrinthModResults, _modrinthModStatus, "mod", loader, mcVer, "mods", string.IsNullOrEmpty(query));
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        if (seq != _modSearchSeq) return;
                        _modrinthModSearchBtn.IsEnabled = true;
                        _modrinthModStatus.Text = "Modrinth request failed: " + ex.Message;
                        _modrinthModResults.Children.Add(CreateEmptyState("Could not reach api.modrinth.com.\n" + ex.Message));
                        SetStatus("Modrinth search failed: " + ex.Message, ThemeColors.AccentHex);
                    });
                }
            });
        }

        // ============================================================
        // PACKS & SHADERS LOGIC
        // ============================================================
        private void UpdatePackTypeToggleVisuals()
        {
            bool isRes = (_activePackSubfolder == "resourcepacks");
            StylePill(_packsTypeResourceBtn, _packsTypeResourceText, isRes);
            StylePill(_packsTypeShaderBtn, _packsTypeShaderText, !isRes);
        }

        private void UpdatePacksSubView()
        {
            StylePill(_packsSubInstalledBtn, _packsSubInstalledText, !_packsShowBrowser);
            StylePill(_packsSubBrowseBtn, _packsSubBrowseText, _packsShowBrowser);
            _packsInstalledPane.Visibility = _packsShowBrowser ? Visibility.Collapsed : Visibility.Visible;
            _packsBrowsePane.Visibility = _packsShowBrowser ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RefreshInstalledPacks()
        {
            string dir = GetActiveInstanceDir();
            string targetDir = ModService.GetSubFolder(dir, _activePackSubfolder);
            _packsFolderLabel.Text = targetDir;

            List<PackFileItem> items = ModService.ListPacks(dir, _activePackSubfolder);
            string label = _activePackSubfolder == "resourcepacks" ? "resource pack(s)" : "shader pack(s)";
            _packsSummaryBadge.Text = string.Format("{0} {1}", items.Count, label);

            _packsListPanel.Children.Clear();
            if (items.Count == 0)
            {
                _packsListPanel.Children.Add(CreateEmptyState(
                    "No items in " + _activePackSubfolder + "/ yet.\nClick Add File or switch to Browse Modrinth."));
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    _packsListPanel.Children.Add(BuildPackRowCard(items[i]));
                }
            }
            RefreshInstanceCounts();
        }

        private Border BuildPackRowCard(PackFileItem pack)
        {
            Border row = new Border();
            row.Background = ThemeColors.Brush(ThemeColors.SurfaceElevatedHex);
            row.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            row.BorderThickness = new Thickness(1);
            row.CornerRadius = new CornerRadius(8);
            row.Padding = new Thickness(14, 11, 14, 11);
            row.Margin = new Thickness(0, 0, 0, 7);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel();
            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            titleRow.Children.Add(new TextBlock
            {
                Text = pack.Name,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex)
            });
            titleRow.Children.Add(CreateSmallTag(pack.KindText, "#163826", ThemeColors.PrimaryHex));
            meta.Children.Add(titleRow);

            meta.Children.Add(new TextBlock
            {
                Text = string.Format("{0}  ·  Modified {1:yyyy-MM-dd HH:mm}", pack.SizeText, pack.LastModified),
                FontSize = 11.5,
                Foreground = ThemeColors.Brush("#6F9280"),
                Margin = new Thickness(0, 3, 10, 0)
            });
            Grid.SetColumn(meta, 0);
            g.Children.Add(meta);

            PackFileItem captured = pack;
            Button delBtn = CreateDangerButton("Delete");
            delBtn.VerticalAlignment = VerticalAlignment.Center;
            delBtn.Click += delegate
            {
                MessageBoxResult confirm = MessageBox.Show(
                    "Permanently delete \"" + captured.Name + "\"?",
                    "Delete Pack",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);
                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        ModService.DeletePack(captured);
                        RefreshInstalledPacks();
                        SetStatus("Deleted " + captured.Name + ".", ThemeColors.AccentHex);
                    }
                    catch (Exception ex)
                    {
                        ShowError("Could not delete item: " + ex.Message);
                    }
                }
            };
            Grid.SetColumn(delBtn, 1);
            g.Children.Add(delBtn);

            row.Child = g;
            return row;
        }

        private void OnAddLocalPackClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Title = _activePackSubfolder == "resourcepacks" ? "Add Resource Pack (.zip)" : "Add Shader Pack (.zip)";
            dlg.Filter = "ZIP Archives (*.zip)|*.zip|All Files (*.*)|*.*";
            dlg.Multiselect = true;
            if (dlg.ShowDialog(this) != true) return;

            string dir = ModService.GetSubFolder(GetActiveInstanceDir(), _activePackSubfolder);
            int added = 0;
            try
            {
                ModService.EnsureFolder(dir);
                for (int i = 0; i < dlg.FileNames.Length; i++)
                {
                    ModService.AddLocalFile(dlg.FileNames[i], dir, true);
                    added++;
                }
                SetStatus(string.Format("Added {0} file(s) to {1}/.", added, _activePackSubfolder), ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                ShowError("Could not copy file: " + ex.Message);
            }
            finally
            {
                if (added > 0)
                {
                    RefreshInstalledPacks();
                }
            }
        }

        private void SearchModrinthPacks()
        {
            string query = _modrinthPackQuery.Text.Trim();
            string mcVer = _modrinthPackMcVerBox.Text.Trim();
            string projectType = _activePackSubfolder == "resourcepacks" ? "resourcepack" : "shader";
            string targetSub = _activePackSubfolder;
            string sortIndex = string.IsNullOrEmpty(query) ? "downloads" : "relevance";
            int seq = ++_packSearchSeq;

            _packsBrowserLoadedKey = targetSub;
            _modrinthPackSearchBtn.IsEnabled = false;
            _modrinthPackStatus.Text = string.IsNullOrEmpty(query)
                ? string.Format("Loading popular {0}s...", projectType)
                : string.Format("Searching Modrinth for \"{0}\"...", query);
            _modrinthPackResults.Children.Clear();

            Task.Run(delegate
            {
                try
                {
                    List<ModrinthProject> results = ModrinthClient.Search(query, projectType, "any", mcVer, 20, sortIndex);
                    RunOnUi(delegate
                    {
                        if (seq != _packSearchSeq) return;
                        _modrinthPackSearchBtn.IsEnabled = true;
                        RenderModrinthResults(results, _modrinthPackResults, _modrinthPackStatus, projectType, "any", mcVer, targetSub, string.IsNullOrEmpty(query));
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        if (seq != _packSearchSeq) return;
                        _modrinthPackSearchBtn.IsEnabled = true;
                        _modrinthPackStatus.Text = "Modrinth request failed: " + ex.Message;
                        _modrinthPackResults.Children.Add(CreateEmptyState("Could not reach api.modrinth.com.\n" + ex.Message));
                        SetStatus("Modrinth search failed: " + ex.Message, ThemeColors.AccentHex);
                    });
                }
            });
        }

        // ============================================================
        // WATERMELONIA PACK SYNC TAB
        // ============================================================
        private FrameworkElement BuildPackSyncView()
        {
            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            StackPanel content = new StackPanel { Margin = new Thickness(30, 26, 30, 26) };
            content.Children.Add(CreatePageHeader(
                "Watermelonia Pack",
#if ADMIN_EDITION
                "Sync the shared Watermelonia modpack into your active instance or export a new manifest."));
#else
                "Sync the official Watermelonia SMP modpack into your active instance."));
#endif

            // Manifest source & Sync card
            Border syncCard = CreateCard(new Thickness(20, 18, 20, 18));
            syncCard.BorderBrush = ThemeColors.Brush("#24523A");
            syncCard.Margin = new Thickness(0, 0, 0, 16);

            StackPanel ss = new StackPanel();
#if ADMIN_EDITION
            ss.Children.Add(CreateFieldLabel("Pack Manifest Source (HTTPS URL or local watermelonia-pack.json path)"));

            Grid srcRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _packSourceBox = new TextBox
            {
                Height = 36,
                Text = _settings.PackManifestUrl,
                ToolTip = "Hosted URL (e.g. https://watermelonia.org/pack/manifest.json) or local file path."
            };
            Grid.SetColumn(_packSourceBox, 0);
            srcRow.Children.Add(_packSourceBox);

            Button browseFileBtn = CreateSecondaryButton("Browse File");
            browseFileBtn.Height = 36;
            browseFileBtn.Margin = new Thickness(8, 0, 0, 0);
            browseFileBtn.Click += OnBrowseManifestFileClick;
            Grid.SetColumn(browseFileBtn, 1);
            srcRow.Children.Add(browseFileBtn);

            _packPreviewBtn = CreateSecondaryButton("Refresh");
            _packPreviewBtn.Height = 36;
            _packPreviewBtn.Margin = new Thickness(8, 0, 0, 0);
            _packPreviewBtn.Click += delegate
            {
                PersistPackSourceFromBox();
                LoadPackManifestPreview();
            };
            Grid.SetColumn(_packPreviewBtn, 2);
            srcRow.Children.Add(_packPreviewBtn);

            _packSyncBtn = CreatePrimaryButton("Sync Pack");
            _packSyncBtn.Height = 36;
            _packSyncBtn.Padding = new Thickness(18, 0, 18, 0);
            _packSyncBtn.Margin = new Thickness(8, 0, 0, 0);
            _packSyncBtn.Click += OnSyncPackClick;
            Grid.SetColumn(_packSyncBtn, 3);
            srcRow.Children.Add(_packSyncBtn);
#else
            ss.Children.Add(CreateFieldLabel("Official Watermelonia Pack Source"));

            Grid srcRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border officialSourceBox = new Border
            {
                Height = 36,
                Background = ThemeColors.Brush("#0E1C15"),
                BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(11, 0, 11, 0)
            };
            Grid sourceInner = new Grid();
            sourceInner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sourceInner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _packSourceReadOnlyText = new TextBlock
            {
                Text = SettingsService.DefaultPackManifestUrl,
                FontSize = 12.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(_packSourceReadOnlyText, 0);
            sourceInner.Children.Add(_packSourceReadOnlyText);

            Border officialPill = CreateSmallTag("OFFICIAL", "#163826", ThemeColors.PrimaryHex);
            Grid.SetColumn(officialPill, 1);
            sourceInner.Children.Add(officialPill);

            officialSourceBox.Child = sourceInner;
            Grid.SetColumn(officialSourceBox, 0);
            srcRow.Children.Add(officialSourceBox);

            _packPreviewBtn = CreateSecondaryButton("Refresh");
            _packPreviewBtn.Height = 36;
            _packPreviewBtn.Margin = new Thickness(8, 0, 0, 0);
            _packPreviewBtn.Click += delegate
            {
                LoadPackManifestPreview();
            };
            Grid.SetColumn(_packPreviewBtn, 1);
            srcRow.Children.Add(_packPreviewBtn);

            _packSyncBtn = CreatePrimaryButton("Sync Pack");
            _packSyncBtn.Height = 36;
            _packSyncBtn.Padding = new Thickness(18, 0, 18, 0);
            _packSyncBtn.Margin = new Thickness(8, 0, 0, 0);
            _packSyncBtn.Click += OnSyncPackClick;
            Grid.SetColumn(_packSyncBtn, 2);
            srcRow.Children.Add(_packSyncBtn);
#endif

            ss.Children.Add(srcRow);

            // Metrics strip
            Grid tiles = new Grid { Margin = new Thickness(0, 2, 0, 10) };
            tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border t1 = CreateMetricTile("INSTALLED VERSION", "Not synced", out _packInstalledVerVal);
            Grid.SetColumn(t1, 0);
            tiles.Children.Add(t1);

            Border t2 = CreateMetricTile("MANIFEST VERSION", "--", out _packManifestVerVal);
            Grid.SetColumn(t2, 2);
            tiles.Children.Add(t2);

            Border t3 = CreateMetricTile("PACK MODS", "0", out _packModsCountVal);
            Grid.SetColumn(t3, 4);
            tiles.Children.Add(t3);

            ss.Children.Add(tiles);

            _packStatusText = new TextBlock
            {
                Text = "Ready to check manifest. Personal extra mods in mods/ are never removed on sync.",
                FontSize = 11.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                TextWrapping = TextWrapping.Wrap
            };
            ss.Children.Add(_packStatusText);

            syncCard.Child = ss;
            content.Children.Add(syncCard);

            // Manifest mod list preview
            Border listCard = CreateCard(new Thickness(16, 14, 16, 14));
            listCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel listWrap = new StackPanel();
            listWrap.Children.Add(CreateCardHeading("Manifest Mods"));
            _packModsListPanel = new StackPanel();
            _packModsListPanel.Children.Add(CreateEmptyState("Click Refresh to preview mods listed in the manifest."));
            listWrap.Children.Add(_packModsListPanel);
            listCard.Child = listWrap;
            content.Children.Add(listCard);

#if ADMIN_EDITION
            // Admin Export card
            Border exportCard = CreateCard(new Thickness(20, 18, 20, 18));
            StackPanel es = new StackPanel();
            es.Children.Add(CreateCardHeading("Export Current Mods → watermelonia-pack.json"));
            es.Children.Add(new TextBlock
            {
                Text = "Generates a manifest from the enabled .jar files in your active mods/ folder so you can publish updates to watermelonia.org/pack/manifest.json.",
                FontSize = 12,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, -6, 0, 14)
            });

            Grid eRow1 = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });

            StackPanel ec1 = new StackPanel();
            ec1.Children.Add(CreateFieldLabel("Pack Name"));
            _packExportNameBox = new TextBox { Height = 34, Text = "Watermelonia Pack" };
            ec1.Children.Add(_packExportNameBox);
            Grid.SetColumn(ec1, 0);
            eRow1.Children.Add(ec1);

            StackPanel ec2 = new StackPanel();
            ec2.Children.Add(CreateFieldLabel("Version"));
            _packExportVerBox = new TextBox { Height = 34, Text = "1.0.0" };
            ec2.Children.Add(_packExportVerBox);
            Grid.SetColumn(ec2, 2);
            eRow1.Children.Add(ec2);

            StackPanel ec3 = new StackPanel();
            ec3.Children.Add(CreateFieldLabel("MC Version"));
            _packExportMcBox = new TextBox { Height = 34, Text = _settings.DefaultMcVersion };
            ec3.Children.Add(_packExportMcBox);
            Grid.SetColumn(ec3, 4);
            eRow1.Children.Add(ec3);

            StackPanel ec4 = new StackPanel();
            ec4.Children.Add(CreateFieldLabel("Loader"));
            _packExportLoaderCombo = new ComboBox { Height = 34 };
            _packExportLoaderCombo.Items.Add("fabric");
            _packExportLoaderCombo.Items.Add("neoforge");
            _packExportLoaderCombo.Items.Add("forge");
            _packExportLoaderCombo.Items.Add("quilt");
            SelectComboString(_packExportLoaderCombo, _settings.DefaultLoader, "fabric");
            ec4.Children.Add(_packExportLoaderCombo);
            Grid.SetColumn(ec4, 6);
            eRow1.Children.Add(ec4);

            es.Children.Add(eRow1);

            StackPanel baseUrlWrap = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            baseUrlWrap.Children.Add(CreateFieldLabel("Fallback Base Download URL (optional, used only for non-Modrinth custom .jar files)"));
            _packExportBaseUrlBox = new TextBox
            {
                Height = 34,
                Text = "https://watermelonia.org/pack/mods"
            };
            baseUrlWrap.Children.Add(_packExportBaseUrlBox);
            es.Children.Add(baseUrlWrap);

            Grid exportBottom = new Grid();
            exportBottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            exportBottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _packExportLookupCheck = new CheckBox
            {
                Content = "Look up Modrinth CDN download URLs automatically by SHA-1",
                IsChecked = true,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_packExportLookupCheck, 0);
            exportBottom.Children.Add(_packExportLookupCheck);

            _packExportBtn = CreateSecondaryButton("Export Current Mods → watermelonia-pack.json");
            _packExportBtn.Padding = new Thickness(16, 8, 16, 8);
            _packExportBtn.Click += OnExportPackManifestClick;
            Grid.SetColumn(_packExportBtn, 1);
            exportBottom.Children.Add(_packExportBtn);

            es.Children.Add(exportBottom);
            exportCard.Child = es;
            content.Children.Add(exportCard);
#endif

            scroll.Content = content;
            return scroll;
        }

#if ADMIN_EDITION
        private void PersistPackSourceFromBox()
        {
            if (_packSourceBox == null) return;
            string src = _packSourceBox.Text.Trim();
            _settings.PackManifestUrl = string.IsNullOrEmpty(src) ? SettingsService.DefaultPackManifestUrl : src;
            if (_settingsPackUrlBox != null) _settingsPackUrlBox.Text = _settings.PackManifestUrl;
            SaveSettingsSilent();
        }
#endif

        private void RefreshPackSyncLocalState()
        {
            PackSyncState state = PackSyncService.LoadLocalState(GetActiveInstanceDir());
            if (_packInstalledVerVal != null)
            {
                _packInstalledVerVal.Text = string.IsNullOrEmpty(state.Version) ? "Not synced" : "v" + state.Version;
            }
        }

#if ADMIN_EDITION
        private void OnBrowseManifestFileClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Title = "Select Watermelonia Pack Manifest";
            dlg.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            if (Directory.Exists(SettingsService.BaseDir))
            {
                dlg.InitialDirectory = SettingsService.BaseDir;
            }
            if (dlg.ShowDialog(this) == true)
            {
                _packSourceBox.Text = dlg.FileName;
                PersistPackSourceFromBox();
                LoadPackManifestPreview();
            }
        }
#endif

        private void LoadPackManifestPreview()
        {
#if ADMIN_EDITION
            string source = _packSourceBox == null ? _settings.PackManifestUrl : _packSourceBox.Text.Trim();
#else
            string source = SettingsService.DefaultPackManifestUrl;
#endif
            string instanceDir = GetActiveInstanceDir();
            if (_packPreviewBtn != null) _packPreviewBtn.IsEnabled = false;
            if (_packStatusText != null) _packStatusText.Text = "Loading manifest from " + source + "...";
            if (_packModsListPanel != null) _packModsListPanel.Children.Clear();

            Task.Run(delegate
            {
                try
                {
                    string resolved;
                    bool usedFallback;
                    string remoteErr;
                    PackManifest manifest = PackSyncService.LoadManifest(source, out resolved, out usedFallback, out remoteErr);
                    List<string> statuses = new List<string>();
                    for (int i = 0; i < manifest.Mods.Count; i++)
                    {
                        statuses.Add(PackSyncService.EvaluateModStatus(instanceDir, manifest.Mods[i]));
                    }

                    RunOnUi(delegate
                    {
                        _packPreviewBtn.IsEnabled = true;
                        RefreshPackSyncLocalState();
                        _packManifestVerVal.Text = "v" + manifest.Version;
                        _packModsCountVal.Text = manifest.Mods.Count.ToString();

                        if (usedFallback)
                        {
                            _packStatusText.Text = "Remote manifest unavailable (" + remoteErr + "). Using local fallback: " + resolved;
                        }
                        else
                        {
                            _packStatusText.Text = string.Format("{0} v{1} ({2} {3}) · Loaded from {4}",
                                manifest.Name, manifest.Version, manifest.Loader, manifest.McVersion, resolved);
                        }

#if ADMIN_EDITION
                        if (!string.IsNullOrEmpty(manifest.Name)) _packExportNameBox.Text = manifest.Name;
                        if (!string.IsNullOrEmpty(manifest.McVersion)) _packExportMcBox.Text = manifest.McVersion;
                        SelectComboString(_packExportLoaderCombo, manifest.Loader, "fabric");
#endif

                        RenderPackManifestMods(manifest, statuses);
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        _packPreviewBtn.IsEnabled = true;
                        RefreshPackSyncLocalState();
                        _packManifestVerVal.Text = "Unavailable";
                        _packModsCountVal.Text = "0";
                        _packStatusText.Text = ex.Message;
                        _packModsListPanel.Children.Clear();
#if ADMIN_EDITION
                        _packModsListPanel.Children.Add(CreateEmptyState(
                            "No manifest found yet.\nPublish watermelonia-pack.json to https://watermelonia.org/pack/manifest.json or export one below."));
#else
                        _packModsListPanel.Children.Add(CreateEmptyState(
                            "Official Watermelonia Pack manifest is currently unavailable.\nCheck your internet connection and click Refresh to try again."));
#endif
                    });
                }
            });
        }

        private void RenderPackManifestMods(PackManifest manifest, List<string> statuses)
        {
            _packModsListPanel.Children.Clear();
            if (manifest.Mods.Count == 0)
            {
                _packModsListPanel.Children.Add(CreateEmptyState("Manifest contains 0 mods."));
                return;
            }

            for (int i = 0; i < manifest.Mods.Count; i++)
            {
                PackManifestMod mod = manifest.Mods[i];
                string status = (i < statuses.Count) ? statuses[i] : "Missing";

                string tagBg = "#163826";
                string tagFg = ThemeColors.PrimaryHex;
                if (status == "Missing" || status == "Outdated")
                {
                    tagBg = "#2D2614";
                    tagFg = ThemeColors.WarningHex;
                }
                else if (status == "Disabled" || status == "No URL")
                {
                    tagBg = ThemeColors.AccentDarkHex;
                    tagFg = ThemeColors.AccentHex;
                }

                Border row = new Border
                {
                    Background = ThemeColors.Brush(ThemeColors.SurfaceElevatedHex),
                    BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(13, 10, 13, 10),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel meta = new StackPanel();
                StackPanel line = new StackPanel { Orientation = Orientation.Horizontal };
                line.Children.Add(new TextBlock
                {
                    Text = mod.Name,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = ThemeColors.Brush(ThemeColors.TextHex)
                });
                line.Children.Add(CreateSmallTag(mod.Required ? "Required" : "Optional", "#1C3528", ThemeColors.MutedHex));
                meta.Children.Add(line);
                meta.Children.Add(new TextBlock
                {
                    Text = mod.FileName,
                    FontSize = 11.5,
                    Foreground = ThemeColors.Brush("#6F9280"),
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 2, 10, 0)
                });
                Grid.SetColumn(meta, 0);
                g.Children.Add(meta);

                Border badge = CreateSmallTag(status, tagBg, tagFg);
                badge.Margin = new Thickness(8, 0, 0, 0);
                Grid.SetColumn(badge, 1);
                g.Children.Add(badge);

                row.Child = g;
                _packModsListPanel.Children.Add(row);
            }
        }

        private void OnSyncPackClick(object sender, RoutedEventArgs e)
        {
#if ADMIN_EDITION
            PersistPackSourceFromBox();
            string source = _settings.PackManifestUrl;
#else
            string source = SettingsService.DefaultPackManifestUrl;
#endif
            string instanceDir = GetActiveInstanceDir();

            _packSyncBtn.IsEnabled = false;
            _packPreviewBtn.IsEnabled = false;
            _packSyncBtn.Content = "Syncing...";
            _packStatusText.Text = "Starting pack sync...";

            Task.Run(delegate
            {
                try
                {
                    PackSyncReport report = PackSyncService.SyncPack(source, instanceDir, delegate(string progress)
                    {
                        RunOnUi(delegate
                        {
                            _packStatusText.Text = progress;
                        });
                    });

                    RunOnUi(delegate
                    {
                        _packSyncBtn.IsEnabled = true;
                        _packPreviewBtn.IsEnabled = true;
                        _packSyncBtn.Content = "Sync Pack";
                        _modsLoadedOnce = false;
                        _packsLoadedOnce = false;
                        _countsLoadedOnce = true;
                        RefreshPackSyncLocalState();
                        RefreshInstanceCounts();
                        LoadPackManifestPreview();

                        string summary = string.Format(
                            "Synced {0} v{1}: {2} installed, {3} updated, {4} up-to-date, {5} removed/disabled, {6} error(s).",
                            report.ManifestName, report.ManifestVersion,
                            report.Downloaded, report.Updated, report.Skipped, report.Disabled, report.Errors.Count);
                        SetStatus(summary, report.Errors.Count == 0 ? ThemeColors.PrimaryHex : ThemeColors.WarningHex);

                        string details = summary;
                        if (report.Errors.Count > 0)
                        {
                            details += "\n\nErrors:\n- " + string.Join("\n- ", report.Errors.ToArray());
                        }
                        MessageBox.Show(this, details, "Watermelonia Pack Sync", MessageBoxButton.OK,
                            report.Errors.Count == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        _packSyncBtn.IsEnabled = true;
                        _packPreviewBtn.IsEnabled = true;
                        _packSyncBtn.Content = "Sync Pack";
                        _packStatusText.Text = "Sync failed: " + ex.Message;
                        ShowError("Pack sync failed:\n" + ex.Message);
                    });
                }
            });
        }

#if ADMIN_EDITION
        private void OnExportPackManifestClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Title = "Export Watermelonia Pack Manifest";
            dlg.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            dlg.FileName = "watermelonia-pack.json";
            if (Directory.Exists(SettingsService.BaseDir))
            {
                dlg.InitialDirectory = SettingsService.BaseDir;
            }
            if (dlg.ShowDialog(this) != true) return;

            string instanceDir = GetActiveInstanceDir();
            string packName = _packExportNameBox.Text.Trim();
            string version = _packExportVerBox.Text.Trim();
            string mcVer = _packExportMcBox.Text.Trim();
            string loader = _packExportLoaderCombo.SelectedItem != null ? _packExportLoaderCombo.SelectedItem.ToString() : "fabric";
            string baseUrl = _packExportBaseUrlBox.Text.Trim();
            bool lookup = (_packExportLookupCheck.IsChecked == true);
            string outPath = dlg.FileName;

            _packExportBtn.IsEnabled = false;
            _packStatusText.Text = "Exporting enabled mods to manifest...";

            Task.Run(delegate
            {
                try
                {
                    PackManifest exported = PackSyncService.ExportCurrentMods(
                        instanceDir, packName, version, mcVer, loader, baseUrl, outPath, lookup,
                        delegate(string msg)
                        {
                            RunOnUi(delegate
                            {
                                _packStatusText.Text = msg;
                            });
                        });

                    RunOnUi(delegate
                    {
                        _packExportBtn.IsEnabled = true;
                        int missingUrls = 0;
                        for (int i = 0; i < exported.Mods.Count; i++)
                        {
                            if (string.IsNullOrEmpty(exported.Mods[i].Url)) missingUrls++;
                        }
                        string msg = string.Format("Exported {0} mod(s) to {1}.", exported.Mods.Count, outPath);
                        if (missingUrls > 0)
                        {
                            msg += string.Format(" ({0} mod(s) have no URL — fill in or host under Base URL.)", missingUrls);
                        }
                        _packStatusText.Text = msg;
                        SetStatus(msg, ThemeColors.PrimaryHex);
                        MessageBox.Show(this, msg, "Manifest Exported", MessageBoxButton.OK, MessageBoxImage.Information);
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        _packExportBtn.IsEnabled = true;
                        ShowError("Could not export manifest:\n" + ex.Message);
                    });
                }
            });
        }
#endif

        // ============================================================
        // SHARED MODRINTH RENDER & 1-CLICK INSTALL
        // ============================================================
        private void RenderModrinthResults(
            List<ModrinthProject> results,
            StackPanel targetPanel,
            TextBlock statusBlock,
            string projectType,
            string loader,
            string mcVer,
            string targetSubfolder,
            bool isTrending)
        {
            targetPanel.Children.Clear();
            statusBlock.Text = isTrending
                ? string.Format("Popular {0}s ({1} shown · loader: {2}, version: {3})", projectType, results.Count, loader, string.IsNullOrEmpty(mcVer) ? "any" : mcVer)
                : string.Format("Found {0} result(s) (type: {1}, loader: {2}, version: {3}).", results.Count, projectType, loader, string.IsNullOrEmpty(mcVer) ? "any" : mcVer);

            if (results.Count == 0)
            {
                targetPanel.Children.Add(CreateEmptyState("No projects matched your search.\nTry clearing MC Version or setting it to \"any\"."));
                return;
            }

            for (int i = 0; i < results.Count; i++)
            {
                targetPanel.Children.Add(BuildModrinthCard(results[i], projectType, loader, mcVer, targetSubfolder));
            }
        }

        private Border BuildModrinthCard(ModrinthProject proj, string projectType, string loader, string mcVer, string targetSubfolder)
        {
            Border card = new Border();
            card.Background = ThemeColors.Brush(ThemeColors.SurfaceElevatedHex);
            card.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex);
            card.BorderThickness = new Thickness(1);
            card.CornerRadius = new CornerRadius(8);
            card.Padding = new Thickness(14, 11, 14, 11);
            card.Margin = new Thickness(0, 0, 0, 8);

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // 40x40 rounded icon with graceful initial badge fallback
            Border iconBox = new Border
            {
                Width = 40,
                Height = 40,
                CornerRadius = new CornerRadius(8),
                Background = ThemeColors.Brush("#163826"),
                BorderBrush = ThemeColors.Brush("#25523A"),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 13, 0),
                VerticalAlignment = VerticalAlignment.Center,
                ClipToBounds = true
            };

            string initial = "?";
            if (!string.IsNullOrEmpty(proj.Title))
            {
                initial = proj.Title.Substring(0, 1).ToUpperInvariant();
            }
            TextBlock fallbackInitial = new TextBlock
            {
                Text = initial,
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            iconBox.Child = fallbackInitial;

            if (!string.IsNullOrEmpty(proj.IconUrl))
            {
                BitmapImage cached;
                if (IconCache.TryGetCached(proj.IconUrl, out cached))
                {
                    Image cachedImg = new Image { Source = cached, Stretch = Stretch.UniformToFill };
                    RenderOptions.SetBitmapScalingMode(cachedImg, BitmapScalingMode.HighQuality);
                    iconBox.Child = cachedImg;
                }
                else
                {
                    Border capturedBox = iconBox;
                    IconCache.LoadAsync(proj.IconUrl, delegate(BitmapImage loadedImg)
                    {
                        RunOnUi(delegate
                        {
                            Image img = new Image { Source = loadedImg, Stretch = Stretch.UniformToFill };
                            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                            capturedBox.Child = img;
                        });
                    });
                }
            }
            Grid.SetColumn(iconBox, 0);
            g.Children.Add(iconBox);

            StackPanel meta = new StackPanel { Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
            StackPanel head = new StackPanel { Orientation = Orientation.Horizontal };
            head.Children.Add(new TextBlock
            {
                Text = proj.Title,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex)
            });
            if (!string.IsNullOrEmpty(proj.Author))
            {
                head.Children.Add(new TextBlock
                {
                    Text = "by " + proj.Author,
                    FontSize = 12,
                    Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 1, 0, 0)
                });
            }
            head.Children.Add(CreateSmallTag(proj.DownloadsText, "#163826", ThemeColors.PrimaryHex));
            meta.Children.Add(head);

            meta.Children.Add(new TextBlock
            {
                Text = proj.Description,
                FontSize = 12,
                Foreground = ThemeColors.Brush("#B7D1C3"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 3, 0, 0)
            });
            Grid.SetColumn(meta, 1);
            g.Children.Add(meta);

            Button installBtn = CreatePrimaryButton("Install");
            installBtn.MinWidth = 98;
            installBtn.VerticalAlignment = VerticalAlignment.Center;
            installBtn.Padding = new Thickness(14, 8, 14, 8);
            installBtn.FontSize = 12.5;

            ModrinthProject capturedProj = proj;
            installBtn.Click += delegate
            {
                InstallFromModrinth(capturedProj, projectType, loader, mcVer, targetSubfolder, installBtn);
            };
            Grid.SetColumn(installBtn, 2);
            g.Children.Add(installBtn);

            card.Child = g;
            return card;
        }

        private void InstallFromModrinth(
            ModrinthProject proj,
            string projectType,
            string loader,
            string mcVer,
            string targetSubfolder,
            Button btn)
        {
            string targetDir = ModService.GetSubFolder(GetActiveInstanceDir(), targetSubfolder);
            btn.IsEnabled = false;
            btn.Content = "Checking...";
            SetStatus("Fetching versions for " + proj.Title + "...", ThemeColors.WarningHex);

            Task.Run(delegate
            {
                try
                {
                    List<ModrinthVersion> versions = ModrinthClient.GetProjectVersions(proj.ProjectId, projectType, loader, mcVer);
                    ModrinthFile file = ModrinthClient.SelectPrimaryFile(versions);
                    if (file == null)
                    {
                        RunOnUi(delegate
                        {
                            btn.IsEnabled = true;
                            btn.Content = "Install";
                            ShowWarn("No downloadable file matched loader=\"" + loader + "\" and version=\"" + mcVer + "\" for " + proj.Title + ".\nTry changing MC Version to \"any\".");
                        });
                        return;
                    }

                    RunOnUi(delegate
                    {
                        btn.Content = "0%";
                        SetStatus("Downloading " + file.FileName + "...", ThemeColors.WarningHex);
                    });

                    int lastPct = -1;
                    string savedPath = ModrinthClient.DownloadFile(file, targetDir, delegate(long got, long total)
                    {
                        if (total > 0)
                        {
                            int pct = (int)Math.Min(100, (got * 100L) / total);
                            if (pct >= lastPct + 5 || pct == 100)
                            {
                                lastPct = pct;
                                RunOnUi(delegate { btn.Content = pct + "%"; });
                            }
                        }
                    });

                    RunOnUi(delegate
                    {
                        btn.Content = "Installed";
                        SetStatus("Installed " + System.IO.Path.GetFileName(savedPath) + " into " + targetSubfolder + "/.", ThemeColors.PrimaryHex);
                        if (targetSubfolder == "mods") RefreshInstalledMods();
                        else RefreshInstalledPacks();
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        btn.IsEnabled = true;
                        btn.Content = "Install";
                        SetStatus("Install failed: " + ex.Message, ThemeColors.AccentHex);
                        ShowError("Failed to install " + proj.Title + ":\n" + ex.Message);
                    });
                }
            });
        }

        // ============================================================
        // UI HELPERS
        // ============================================================
        private Grid WrapWithPlaceholder(TextBox box, string placeholder)
        {
            Grid wrapper = new Grid();
            wrapper.Children.Add(box);
            TextBlock hint = new TextBlock
            {
                Text = placeholder,
                FontSize = 12.5,
                Foreground = ThemeColors.Brush("#587868"),
                Margin = new Thickness(12, 0, 12, 0),
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed
            };
            box.TextChanged += delegate
            {
                hint.Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed;
            };
            wrapper.Children.Add(hint);
            return wrapper;
        }

        private StackPanel CreatePageHeader(string title, string subtitle)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
            sp.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex)
            });
            sp.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 13,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                Margin = new Thickness(0, 4, 0, 0)
            });
            return sp;
        }

        private Border CreateCard(Thickness padding)
        {
            return new Border
            {
                Background = ThemeColors.Brush(ThemeColors.SurfaceHex),
                BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = padding
            };
        }

        private TextBlock CreateCardHeading(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 14.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex),
                Margin = new Thickness(0, 0, 0, 12)
            };
        }

        private TextBlock CreateFieldLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 12,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                Margin = new Thickness(0, 0, 0, 5)
            };
        }

        private Border CreateMetricTile(string label, string initialValue, out TextBlock valueBlock)
        {
            Border tile = new Border
            {
                Background = ThemeColors.Brush("#0E1C15"),
                BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 11, 14, 11)
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush("#668C79")
            });
            valueBlock = new TextBlock
            {
                Text = initialValue,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush(ThemeColors.TextHex),
                Margin = new Thickness(0, 4, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            sp.Children.Add(valueBlock);
            tile.Child = sp;
            return tile;
        }

        private Border CreateQuickJumpCard(string label, string initialVal, out TextBlock valueBlock, Action onClick)
        {
            Border card = new Border
            {
                Background = ThemeColors.Brush(ThemeColors.SurfaceHex),
                BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(16, 13, 16, 13),
                Cursor = Cursors.Hand
            };

            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 10.5,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush("#6B917E")
            });
            valueBlock = new TextBlock
            {
                Text = initialVal,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = ThemeColors.Brush(ThemeColors.PrimaryHex),
                Margin = new Thickness(0, 3, 0, 0)
            };
            sp.Children.Add(valueBlock);
            card.Child = sp;

            card.MouseEnter += delegate { card.BorderBrush = ThemeColors.Brush(ThemeColors.PrimaryHex); };
            card.MouseLeave += delegate { card.BorderBrush = ThemeColors.Brush(ThemeColors.BorderHex); };
            card.MouseLeftButtonUp += delegate { onClick(); };
            return card;
        }

        private Border CreatePillToggle(string text, out TextBlock labelBlock, Action onClick)
        {
            Border pill = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(12, 6, 12, 6),
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent
            };
            labelBlock = new TextBlock
            {
                Text = text,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex)
            };
            pill.Child = labelBlock;
            pill.MouseLeftButtonUp += delegate { onClick(); };
            return pill;
        }

        private void StylePill(Border pill, TextBlock label, bool active)
        {
            pill.Background = active ? ThemeColors.Brush(ThemeColors.PrimaryDarkHex) : Brushes.Transparent;
            label.Foreground = active ? ThemeColors.Brush(ThemeColors.PrimaryHex) : ThemeColors.Brush(ThemeColors.MutedHex);
        }

        private Border CreateSmallTag(string text, string bgHex, string fgHex)
        {
            Border tag = new Border
            {
                Background = ThemeColors.Brush(bgHex),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            tag.Child = new TextBlock
            {
                Text = text,
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = ThemeColors.Brush(fgHex)
            };
            return tag;
        }

        private TextBlock CreateEmptyState(string message)
        {
            return new TextBlock
            {
                Text = message,
                FontSize = 13,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex),
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(30, 56, 30, 56)
            };
        }

        private Button CreatePrimaryButton(string text)
        {
            Button btn = new Button { Content = text };
            btn.Style = (Style)Resources["WmPrimaryButton"];
            return btn;
        }

        private Button CreateSecondaryButton(string text)
        {
            Button btn = new Button { Content = text };
            btn.Style = (Style)Resources["WmSecondaryButton"];
            return btn;
        }

        private Button CreateDangerButton(string text)
        {
            Button btn = new Button { Content = text };
            btn.Style = (Style)Resources["WmDangerButton"];
            return btn;
        }

        private void SelectComboString(ComboBox combo, string value, string fallback)
        {
            if (combo == null) return;
            string target = string.IsNullOrEmpty(value) ? fallback : value;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(Convert.ToString(combo.Items[i]), target, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private void OpenExplorerFolder(string path, bool createIfMissing)
        {
            try
            {
                if (createIfMissing)
                {
                    ModService.EnsureFolder(path);
                }
                Process.Start("explorer.exe", "\"" + path + "\"");
                SetStatus("Opened folder: " + path, ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                ShowError("Could not open folder:\n" + ex.Message);
            }
        }

        private void SetStatus(string message, string dotHex)
        {
            if (_toastText != null) _toastText.Text = message;
            if (_toastDot != null) _toastDot.Background = ThemeColors.Brush(dotHex);
        }

        private void ShowWarn(string message)
        {
            SetStatus(message.Replace("\n", " "), ThemeColors.WarningHex);
            MessageBox.Show(this, message, SettingsService.WindowTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowError(string message)
        {
            SetStatus(message.Replace("\n", " "), ThemeColors.AccentHex);
            MessageBox.Show(this, message, SettingsService.WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
