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
using System.Windows.Threading;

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
        private int _worldRenderInFlight = 0;

#if !STORE_EDITION
        private LauncherUpdateInfo _pendingUpdate = null;
        private Border _updateBanner;
        private TextBlock _updateBannerTitle;
        private TextBlock _updateBannerNotes;
        private Button _updateNowBtn;
#endif

        // Root layout & live customization transforms
        private Grid _rootGrid;
        private ColumnDefinition _sidebarColDef;
        private ScaleTransform _uiScaleTransform;
        private StackPanel _brandTitleStack;
        private Border _quickThemeFooterStrip;
        private Button _sidebarCollapseBtn;
        private StackPanel _sidebarBrandPanel;
        private StackPanel _sidebarFooterTextStack;
        private Dictionary<string, Border> _themeSwatchBorders = new Dictionary<string, Border>();

        // Backdrops
        private Image _playBackdropImage;
        private Rectangle _playBackdropShade;
        private Image _heroBannerArtImage;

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
        private TextBlock _statusBarRightHost;

        // Telemetry & live ping history
        private DispatcherTimer _telemetryTimer;
        private List<int> _pingHistoryMs = new List<int>();
        private List<LiveMapPlayer> _liveMapPlayers = new List<LiveMapPlayer>();
        private ServerPingResult _lastPingResult = null;

        // Play tab controls
        private Border _srvPresetMainBtn;
        private TextBlock _srvPresetMainTxt;
        private Border _srvPresetTestBtn;
        private TextBlock _srvPresetTestTxt;
        private Border _srvPresetCustomBtn;
        private TextBlock _srvPresetCustomTxt;
        private Border _statusBadge;
        private TextBlock _statusBadgeText;
        private TextBlock _serverTitleLabel;
        private TextBlock _serverAddressTitle;
        private TextBlock _playersValue;
        private TextBlock _latencyValue;
        private TextBlock _versionValue;
        private TextBlock _packQuickMetricValue;
        private Canvas _sparklineCanvas;
        private TextBlock _sparklineSummaryText;
        private WrapPanel _liveRosterPanel;
        private TextBlock _liveRosterCountText;
        private TextBlock _motdBlock;
        private Button _refreshPingBtn;
        private ComboBox _profileCombo;
        private ComboBox _shaderCombo;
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
        private TextBlock _quickPlayersRadarCount;

        // World & 3D Map tab controls
        private bool _worldMapLoadedOnce = false;
        private bool _worldMode3D = true;
        private int _worldCenterX = 0;
        private int _worldCenterZ = 6;
        private int _worldRadiusBlocks = 135;
        private int _worldRotationQuarter = 0;
        private SpawnTileGrid _activeWorldGrid = null;
        private RenderedWorldMap _activeRenderedMap = null;
        private Border _worldMode3DBtn;
        private TextBlock _worldMode3DTxt;
        private Border _worldMode2DBtn;
        private TextBlock _worldMode2DTxt;
        private Image _worldMapImage;
        private Canvas _worldOverlayCanvas;
        private Border _worldLoadingOverlay;
        private TextBlock _worldLoadingText;
        private TextBlock _worldHudCoordsText;
        private TextBlock _worldRotationBadgeText;
        private StackPanel _worldLivePlayersList;
        private StackPanel _worldLandmarksList;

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
        private string _activePackSubfolder = "resourcepacks";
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

        // Settings & Customization tab controls
        private Dictionary<string, Border> _settingsThemeCards = new Dictionary<string, Border>();
        private TextBox _settingsCustomAccentBox;
        private ComboBox _settingsBackdropCombo;
        private Slider _settingsBackdropOpacitySlider;
        private TextBlock _settingsBackdropOpacityVal;
        private TextBox _settingsCustomBackdropBox;
        private StackPanel _settingsCustomBackdropRow;
        private ComboBox _settingsUiScaleCombo;
        private ComboBox _settingsLaunchActionCombo;
        private CheckBox _settingsCompactSidebarCheck;
        private CheckBox _settingsAutoPingCheck;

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
            Width = 1180;
            Height = 768;
            MinWidth = 960;
            MinHeight = 650;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;

            if (_brandIcon != null)
            {
                Icon = _brandIcon;
            }

            try
            {
                ResourceDictionary dict = ThemeResources.CreateDictionary();
                Resources.MergedDictionaries.Add(dict);
                ThemeResources.ApplyPalette(Resources, _settings.ThemePreset, _settings.CustomAccentHex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Theme load warning: " + ex.Message, SettingsService.WindowTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            SetResourceReference(Window.BackgroundProperty, "WmBg");
            SetResourceReference(Window.ForegroundProperty, "WmText");

            SourceInitialized += OnSourceInitialized;
            Closing += delegate
            {
                _isClosing = true;
                if (_telemetryTimer != null) _telemetryTimer.Stop();
            };
            Closed += delegate
            {
                _isClosing = true;
                if (_telemetryTimer != null) _telemetryTimer.Stop();
            };

            BuildLayout();
            ApplyThemeAndVisualCustomizationLive();
            LoadProfilesIntoUi();
            PopulateShaderCombo();
            SyncSettingsControls();
            RefreshInstanceCounts();
            SwitchTab("play");

            _telemetryTimer = new DispatcherTimer();
            _telemetryTimer.Interval = TimeSpan.FromSeconds(20);
            _telemetryTimer.Tick += delegate
            {
                if (!_isClosing && _settings.AutoPingServer)
                {
                    RefreshServerPing(true);
                }
            };

            Loaded += delegate
            {
                RefreshServerPing(false);
                CheckPackOnStartupAsync();
#if !STORE_EDITION
                CheckForLauncherUpdateAsync();
#endif
                if (_settings.AutoPingServer)
                {
                    _telemetryTimer.Start();
                }
                SetStatus("Ready · Sovereign Pack & Live Telemetry active.", ThemeColors.PrimaryHex);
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

        // ============================================================
        // ROOT SHELL & COLLAPSIBLE SIDEBAR
        // ============================================================
        private void BuildLayout()
        {
            _rootGrid = new Grid();
            _uiScaleTransform = new ScaleTransform(1.0, 1.0);
            _rootGrid.LayoutTransform = _uiScaleTransform;

            _sidebarColDef = new ColumnDefinition { Width = new GridLength(_settings.CompactSidebar ? 68 : 228) };
            _rootGrid.ColumnDefinitions.Add(_sidebarColDef);
            _rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border sidebar = BuildSidebar();
            Grid.SetColumn(sidebar, 0);
            _rootGrid.Children.Add(sidebar);

            Grid right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });

#if !STORE_EDITION
            _updateBanner = BuildUpdateBanner();
            Grid.SetRow(_updateBanner, 0);
            right.Children.Add(_updateBanner);
#endif

            Grid viewHost = new Grid();
            viewHost.SetResourceReference(Grid.BackgroundProperty, "WmBg");

            _views["play"] = BuildPlayView();
            _views["world"] = BuildWorldView();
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
            _rootGrid.Children.Add(right);

            Content = _rootGrid;
        }

        private Border BuildSidebar()
        {
            Border shell = new Border();
            ThemeResources.BindBg(shell, "WmSidebar");
            ThemeResources.BindBorder(shell, "WmBorder");
            shell.BorderThickness = new Thickness(0, 0, 1, 0);

            Grid grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Brand header
            _sidebarBrandPanel = new StackPanel();
            _sidebarBrandPanel.Margin = new Thickness(14, 18, 14, 14);

            Grid brandRow = new Grid();
            brandRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            brandRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            brandRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border iconFrame = new Border
            {
                Width = 40,
                Height = 40,
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                ClipToBounds = true
            };
            ThemeResources.BindBg(iconFrame, "WmSurface");
            ThemeResources.BindBorder(iconFrame, "WmBorderHover");

            if (_brandIcon != null)
            {
                Image img = new Image { Source = _brandIcon, Stretch = Stretch.UniformToFill };
                RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
                iconFrame.Child = img;
            }
            else
            {
                TextBlock fg = new TextBlock
                {
                    Text = "W",
                    FontSize = 18,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                ThemeResources.BindFg(fg, "WmPrimary");
                iconFrame.Child = fg;
            }
            Grid.SetColumn(iconFrame, 0);
            brandRow.Children.Add(iconFrame);

            _brandTitleStack = new StackPanel
            {
                Margin = new Thickness(11, 0, 4, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock brandTitle = new TextBlock
            {
                Text = "WATERMELONIA",
                FontSize = 13,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(brandTitle, "WmText");

            TextBlock brandSub = new TextBlock
            {
#if ADMIN_EDITION
                Text = "Admin Studio · v" + SettingsService.AppVersion,
#elif STORE_EDITION
                Text = "Store Edition · v" + SettingsService.AppVersion,
#else
                Text = "Launcher · v" + SettingsService.AppVersion,
#endif
                FontSize = 11,
                Margin = new Thickness(0, 1, 0, 0)
            };
            ThemeResources.BindFg(brandSub, "WmPrimary");
            _brandTitleStack.Children.Add(brandTitle);
            _brandTitleStack.Children.Add(brandSub);
            Grid.SetColumn(_brandTitleStack, 1);
            brandRow.Children.Add(_brandTitleStack);

            _sidebarCollapseBtn = CreateSecondaryButton(_settings.CompactSidebar ? "»" : "«");
            _sidebarCollapseBtn.Width = 26;
            _sidebarCollapseBtn.Height = 26;
            _sidebarCollapseBtn.Padding = new Thickness(0);
            _sidebarCollapseBtn.FontSize = 12;
            _sidebarCollapseBtn.ToolTip = "Collapse or expand sidebar";
            _sidebarCollapseBtn.VerticalAlignment = VerticalAlignment.Center;
            _sidebarCollapseBtn.Click += delegate
            {
                _settings.CompactSidebar = !_settings.CompactSidebar;
                if (_settingsCompactSidebarCheck != null)
                {
                    _syncingControls = true;
                    _settingsCompactSidebarCheck.IsChecked = _settings.CompactSidebar;
                    _syncingControls = false;
                }
                ApplySidebarCompactState();
                SaveSettingsSilent();
            };
            Grid.SetColumn(_sidebarCollapseBtn, 2);
            brandRow.Children.Add(_sidebarCollapseBtn);

            _sidebarBrandPanel.Children.Add(brandRow);

            Border divider = new Border { Height = 1, Margin = new Thickness(0, 14, 0, 0) };
            ThemeResources.BindBg(divider, "WmBorder");
            _sidebarBrandPanel.Children.Add(divider);

            Grid.SetRow(_sidebarBrandPanel, 0);
            grid.Children.Add(_sidebarBrandPanel);

            // Navigation items
            StackPanel navList = new StackPanel { Margin = new Thickness(10, 2, 10, 0) };
            navList.Children.Add(CreateNavItem("play", "Play", "M 5 3 L 19 12 L 5 21 Z"));
            navList.Children.Add(CreateNavItem("world", "World & 3D Map", "M 3 6 L 9 3 L 15 6 L 21 3 L 21 18 L 15 21 L 9 18 L 3 21 Z M 9 3 L 9 18 M 15 6 L 15 21"));
            navList.Children.Add(CreateNavItem("packsync", "Watermelonia Pack", "M 12 3 L 20 7.5 L 20 16.5 L 12 21 L 4 16.5 L 4 7.5 Z M 12 12 L 20 7.5 M 12 12 L 4 7.5 M 12 12 L 12 21"));
            navList.Children.Add(CreateNavItem("mods", "Mods", "M 4 8 L 12 4 L 20 8 L 12 12 Z M 4 12 L 12 16 L 20 12 M 4 16 L 12 20 L 20 16"));
            navList.Children.Add(CreateNavItem("packs", "Packs & Shaders", "M 12 3 L 14.5 9.5 L 21 12 L 14.5 14.5 L 12 21 L 9.5 14.5 L 3 12 L 9.5 9.5 Z"));
            navList.Children.Add(CreateNavItem("settings", "Customize & Settings", "M 12 8 A 4 4 0 1 0 12 16 A 4 4 0 1 0 12 8 Z M 12 2 L 12 5 M 12 19 L 12 22 M 2 12 L 5 12 M 19 12 L 22 12 M 4.9 4.9 L 7.1 7.1 M 16.9 16.9 L 19.1 19.1 M 19.1 4.9 L 16.9 7.1 M 7.1 16.9 L 4.9 19.1"));

            Grid.SetRow(navList, 1);
            grid.Children.Add(navList);

            // Footer: Quick Theme Dots + Mini Server Status Card
            StackPanel footerWrap = new StackPanel { Margin = new Thickness(12, 8, 12, 14) };

            _quickThemeFooterStrip = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 7, 10, 7),
                Margin = new Thickness(0, 0, 0, 8),
                BorderThickness = new Thickness(1)
            };
            ThemeResources.BindBg(_quickThemeFooterStrip, "WmSurface");
            ThemeResources.BindBorder(_quickThemeFooterStrip, "WmBorder");

            Grid themeRow = new Grid();
            themeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            themeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock themeLbl = new TextBlock
            {
                Text = "THEME",
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(themeLbl, "WmSubtle");
            Grid.SetColumn(themeLbl, 0);
            themeRow.Children.Add(themeLbl);

            StackPanel dots = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            List<ThemePalette> presets = ThemeResources.GetPresets();
            for (int i = 0; i < presets.Count; i++)
            {
                ThemePalette tp = presets[i];
                Border dot = new Border
                {
                    Width = 15,
                    Height = 15,
                    CornerRadius = new CornerRadius(7.5),
                    Background = ThemeColors.Brush(tp.Primary),
                    BorderThickness = new Thickness(2),
                    BorderBrush = Brushes.Transparent,
                    Margin = new Thickness(5, 0, 0, 0),
                    Cursor = Cursors.Hand,
                    ToolTip = tp.DisplayName
                };
                string capturedId = tp.Id;
                string capturedName = tp.DisplayName;
                dot.MouseLeftButtonUp += delegate
                {
                    _settings.ThemePreset = capturedId;
                    _settings.CustomAccentHex = "";
                    if (_settingsCustomAccentBox != null) _settingsCustomAccentBox.Text = "";
                    ApplyThemeAndVisualCustomizationLive();
                    SaveSettingsSilent();
                    SetStatus("Switched theme to " + capturedName + ".", ThemeColors.PrimaryHex);
                };
                _themeSwatchBorders[tp.Id] = dot;
                dots.Children.Add(dot);
            }
            Grid.SetColumn(dots, 1);
            themeRow.Children.Add(dots);
            _quickThemeFooterStrip.Child = themeRow;
            footerWrap.Children.Add(_quickThemeFooterStrip);

            Border footerCard = new Border
            {
                Padding = new Thickness(11, 9, 11, 9),
                CornerRadius = new CornerRadius(9),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                ToolTip = "Click to view live server telemetry"
            };
            ThemeResources.BindBg(footerCard, "WmSurface");
            ThemeResources.BindBorder(footerCard, "WmBorder");
            footerCard.MouseLeftButtonUp += delegate { SwitchTab("world"); };

            Grid hostRow = new Grid();
            hostRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hostRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _miniStatusDot = new Border
            {
                Width = 8,
                Height = 8,
                CornerRadius = new CornerRadius(4),
                Background = ThemeColors.Brush(ThemeColors.WarningHex),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            Grid.SetColumn(_miniStatusDot, 0);
            hostRow.Children.Add(_miniStatusDot);

            _sidebarFooterTextStack = new StackPanel();
            _miniServerHost = new TextBlock
            {
                Text = _settings.ServerHost,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(_miniServerHost, "WmText");

            TextBlock verTag = new TextBlock
            {
                Text = "Watermelonia " + SettingsService.VersionLabel,
                FontSize = 10,
                Margin = new Thickness(0, 2, 0, 0)
            };
            ThemeResources.BindFg(verTag, "WmSubtle");
            _sidebarFooterTextStack.Children.Add(_miniServerHost);
            _sidebarFooterTextStack.Children.Add(verTag);
            Grid.SetColumn(_sidebarFooterTextStack, 1);
            hostRow.Children.Add(_sidebarFooterTextStack);

            footerCard.Child = hostRow;
            footerWrap.Children.Add(footerCard);

            Grid.SetRow(footerWrap, 2);
            grid.Children.Add(footerWrap);

            shell.Child = grid;
            return shell;
        }

        private Border CreateNavItem(string key, string label, string pathData)
        {
            Border item = new Border
            {
                Height = 40,
                Margin = new Thickness(0, 0, 0, 5),
                CornerRadius = new CornerRadius(8),
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                ToolTip = label
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(38) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Rectangle bar = new Rectangle
            {
                Width = 3,
                Height = 18,
                RadiusX = 1.5,
                RadiusY = 1.5,
                Visibility = Visibility.Collapsed,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindShapeFill(bar, "WmPrimary");
            Grid.SetColumn(bar, 0);
            g.Children.Add(bar);

            System.Windows.Shapes.Path icon = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(pathData),
                StrokeThickness = 1.7,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = 16,
                Height = 16,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindShapeStroke(icon, "WmMuted");
            Grid.SetColumn(icon, 1);
            g.Children.Add(icon);

            TextBlock txt = new TextBlock
            {
                Text = label,
                FontSize = 12.8,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(txt, "WmMuted");
            Grid.SetColumn(txt, 2);
            g.Children.Add(txt);

            item.Child = g;

            string capturedKey = key;
            item.MouseLeftButtonUp += delegate { SwitchTab(capturedKey); };
            item.MouseEnter += delegate
            {
                if (_activeTab != capturedKey)
                {
                    ThemeResources.BindBg(item, "WmSurface");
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
            Border bar = new Border
            {
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(18, 0, 18, 0)
            };
            ThemeResources.BindBg(bar, "WmSidebar");
            ThemeResources.BindBorder(bar, "WmBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _toastDot = new Border
            {
                Width = 7,
                Height = 7,
                CornerRadius = new CornerRadius(3.5),
                Background = ThemeColors.Brush(ThemeColors.PrimaryHex),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 9, 0)
            };
            Grid.SetColumn(_toastDot, 0);
            g.Children.Add(_toastDot);

            _toastText = new TextBlock
            {
                Text = "Ready.",
                FontSize = 11.8,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(_toastText, "WmMuted");
            Grid.SetColumn(_toastText, 1);
            g.Children.Add(_toastText);

            _statusBarRightHost = new TextBlock
            {
                Text = FormatServerAddress(),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(_statusBarRightHost, "WmSubtle");
            Grid.SetColumn(_statusBarRightHost, 2);
            g.Children.Add(_statusBarRightHost);

            bar.Child = g;
            return bar;
        }

        private void ApplySidebarCompactState()
        {
            bool compact = _settings.CompactSidebar;
            if (_sidebarColDef != null)
            {
                _sidebarColDef.Width = new GridLength(compact ? 68 : 228);
            }
            if (_brandTitleStack != null)
            {
                _brandTitleStack.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_quickThemeFooterStrip != null)
            {
                _quickThemeFooterStrip.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_sidebarFooterTextStack != null)
            {
                _sidebarFooterTextStack.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
            }
            if (_sidebarCollapseBtn != null)
            {
                _sidebarCollapseBtn.Content = compact ? "»" : "«";
            }
            if (_sidebarBrandPanel != null)
            {
                _sidebarBrandPanel.Margin = compact ? new Thickness(6, 16, 6, 12) : new Thickness(14, 18, 14, 14);
            }

            foreach (KeyValuePair<string, TextBlock> kv in _navLabels)
            {
                kv.Value.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        private void ApplyThemeAndVisualCustomizationLive()
        {
            ThemeResources.ApplyPalette(Resources, _settings.ThemePreset, _settings.CustomAccentHex);

            double scale = _settings.UiScalePercent / 100.0;
            if (scale < 0.85 || scale > 1.2) scale = 1.0;
            if (_uiScaleTransform != null)
            {
                _uiScaleTransform.ScaleX = scale;
                _uiScaleTransform.ScaleY = scale;
            }

            ApplySidebarCompactState();

            BitmapImage bgImg = ThemeResources.LoadBackdropImage(_settings.BackdropMode, _settings.CustomBackdropPath);
            if (_playBackdropImage != null && _playBackdropShade != null)
            {
                if (bgImg != null && _settings.BackdropOpacity > 0)
                {
                    _playBackdropImage.Source = bgImg;
                    _playBackdropImage.Opacity = Math.Max(0.0, Math.Min(0.65, _settings.BackdropOpacity / 100.0));
                    _playBackdropImage.Visibility = Visibility.Visible;
                    _playBackdropShade.Visibility = Visibility.Visible;
                }
                else
                {
                    _playBackdropImage.Visibility = Visibility.Collapsed;
                    _playBackdropShade.Visibility = Visibility.Collapsed;
                }
            }

            if (_heroBannerArtImage != null)
            {
                BitmapImage heroArt = bgImg ?? ThemeResources.LoadEmbeddedBackdropByResourceName("SpawnCitadelBg.jpg");
                if (heroArt != null)
                {
                    _heroBannerArtImage.Source = heroArt;
                }
            }

            foreach (KeyValuePair<string, Border> kv in _themeSwatchBorders)
            {
                bool active = string.Equals(kv.Key, _settings.ThemePreset, StringComparison.OrdinalIgnoreCase);
                kv.Value.BorderBrush = active ? Brushes.White : Brushes.Transparent;
            }

            foreach (KeyValuePair<string, Border> kv in _settingsThemeCards)
            {
                bool active = string.Equals(kv.Key, _settings.ThemePreset, StringComparison.OrdinalIgnoreCase);
                ThemeResources.BindBorder(kv.Value, active ? "WmPrimary" : "WmBorder");
                ThemeResources.BindBg(kv.Value, active ? "WmPrimarySubtle" : "WmElevated");
            }

            UpdateNavHighlightVisuals();
            UpdateServerPresetPillVisuals();
            UpdateModsSubView();
            UpdatePackTypeToggleVisuals();
            UpdatePacksSubView();
            UpdateWorldModePillVisuals();
            RenderSparkline();
            if (_lastPingResult != null)
            {
                ApplyPingBadgeColors(_lastPingResult.Online);
            }
        }

        private void SwitchTab(string key)
        {
            _activeTab = key;
            foreach (KeyValuePair<string, FrameworkElement> kv in _views)
            {
                kv.Value.Visibility = (kv.Key == key) ? Visibility.Visible : Visibility.Collapsed;
            }
            UpdateNavHighlightVisuals();

            if (key == "world")
            {
                if (!_worldMapLoadedOnce)
                {
                    _worldMapLoadedOnce = true;
                    RefreshWorldMapAsync(false);
                }
                else
                {
                    RenderWorldMapOverlays();
                }
            }
            else if (key == "mods")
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
                PopulateShaderCombo();
            }
        }

        private void UpdateNavHighlightVisuals()
        {
            foreach (KeyValuePair<string, Border> kv in _navButtons)
            {
                bool active = (kv.Key == _activeTab);
                Border btn = kv.Value;
                Rectangle bar = _navBars[kv.Key];
                TextBlock lbl = _navLabels[kv.Key];
                System.Windows.Shapes.Path ico = _navIcons[kv.Key];

                if (active)
                {
                    ThemeResources.BindBg(btn, "WmPrimarySubtle");
                    ThemeResources.BindBorder(btn, "WmBorderHover");
                }
                else
                {
                    btn.Background = Brushes.Transparent;
                    btn.BorderBrush = Brushes.Transparent;
                }

                bar.Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                ThemeResources.BindFg(lbl, active ? "WmText" : "WmMuted");
                lbl.FontWeight = active ? FontWeights.SemiBold : FontWeights.Medium;
                ThemeResources.BindShapeStroke(ico, active ? "WmPrimary" : "WmMuted");
            }
        }

        // ============================================================
        // PLAY TAB — SPAWN CITADEL HERO, TELEMETRY & STREAMLINED LAUNCH
        // ============================================================
        private FrameworkElement BuildPlayView()
        {
            Grid host = new Grid();

            _playBackdropImage = new Image
            {
                Stretch = Stretch.UniformToFill,
                Opacity = 0.34,
                IsHitTestVisible = false
            };
            RenderOptions.SetBitmapScalingMode(_playBackdropImage, BitmapScalingMode.HighQuality);
            host.Children.Add(_playBackdropImage);

            _playBackdropShade = new Rectangle { IsHitTestVisible = false };
            _playBackdropShade.SetResourceReference(Shape.FillProperty, "WmBackdropShade");
            host.Children.Add(_playBackdropShade);

            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            host.Children.Add(scroll);

            StackPanel content = new StackPanel { Margin = new Thickness(26, 16, 26, 20) };

            // Top row: Title + Quick Server Switcher pills
            Grid topBar = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleCol = new StackPanel();
            TextBlock pageTitle = new TextBlock
            {
                Text = "Play Watermelonia",
                FontSize = 23,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(pageTitle, "WmText");
            TextBlock pageSub = new TextBlock
            {
                Text = "Sovereign Citadel SMP · Live telemetry, shaders, and 1-click sync.",
                FontSize = 12.5,
                Margin = new Thickness(0, 2, 0, 0)
            };
            ThemeResources.BindFg(pageSub, "WmMuted");
            titleCol.Children.Add(pageTitle);
            titleCol.Children.Add(pageSub);
            Grid.SetColumn(titleCol, 0);
            topBar.Children.Add(titleCol);

            Border serverPresetGroup = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(3),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindBg(serverPresetGroup, "WmSurface");
            ThemeResources.BindBorder(serverPresetGroup, "WmBorder");

            StackPanel spRow = new StackPanel { Orientation = Orientation.Horizontal };
            _srvPresetMainBtn = CreatePillToggle("Main SMP", out _srvPresetMainTxt, delegate
            {
                SwitchServerTarget("play.watermelonia.org", 25565, "Main SMP");
            });
            _srvPresetTestBtn = CreatePillToggle("Test Lab Showcase", out _srvPresetTestTxt, delegate
            {
                SwitchServerTarget("test.watermelonia.org", 25566, "Test Lab Showcase");
            });
            _srvPresetCustomBtn = CreatePillToggle("Custom...", out _srvPresetCustomTxt, delegate
            {
                SwitchTab("settings");
                if (_settingsHostBox != null) _settingsHostBox.Focus();
            });
            spRow.Children.Add(_srvPresetMainBtn);
            spRow.Children.Add(_srvPresetTestBtn);
            spRow.Children.Add(_srvPresetCustomBtn);
            serverPresetGroup.Child = spRow;
            Grid.SetColumn(serverPresetGroup, 1);
            topBar.Children.Add(serverPresetGroup);

            content.Children.Add(topBar);

            // Hero Spawn Citadel & Live Server Card
            Border serverCard = CreateCard(new Thickness(0));
            serverCard.CornerRadius = new CornerRadius(12);
            serverCard.ClipToBounds = true;
            serverCard.Margin = new Thickness(0, 0, 0, 12);

            StackPanel scOuter = new StackPanel();

            // Framed Spawn Citadel Banner Strip at top of card
            Grid heroBanner = new Grid { Height = 98, ClipToBounds = true };
            _heroBannerArtImage = new Image
            {
                Source = ThemeResources.LoadEmbeddedBackdropByResourceName("SpawnCitadelBg.jpg"),
                Stretch = Stretch.UniformToFill,
                VerticalAlignment = VerticalAlignment.Center,
                Opacity = 0.82
            };
            RenderOptions.SetBitmapScalingMode(_heroBannerArtImage, BitmapScalingMode.HighQuality);
            heroBanner.Children.Add(_heroBannerArtImage);

            LinearGradientBrush bannerOverlay = new LinearGradientBrush();
            bannerOverlay.StartPoint = new Point(0, 0);
            bannerOverlay.EndPoint = new Point(0, 1);
            bannerOverlay.GradientStops.Add(new GradientStop(Color.FromArgb(0x45, 8, 12, 18), 0.0));
            bannerOverlay.GradientStops.Add(new GradientStop(Color.FromArgb(0xD8, 12, 17, 24), 0.82));
            bannerOverlay.GradientStops.Add(new GradientStop(Color.FromArgb(0xF5, 14, 20, 28), 1.0));
            heroBanner.Children.Add(new Rectangle { Fill = bannerOverlay, IsHitTestVisible = false });

            Grid bannerContent = new Grid { Margin = new Thickness(20, 14, 20, 14), VerticalAlignment = VerticalAlignment.Bottom };
            bannerContent.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bannerContent.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bannerContent.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border miniIcon = new Border
            {
                Width = 50,
                Height = 50,
                CornerRadius = new CornerRadius(11),
                BorderThickness = new Thickness(1),
                ClipToBounds = true
            };
            ThemeResources.BindBg(miniIcon, "WmBg");
            ThemeResources.BindBorder(miniIcon, "WmBorderHover");
            if (_brandIcon != null)
            {
                Image si = new Image { Source = _brandIcon, Stretch = Stretch.UniformToFill };
                RenderOptions.SetBitmapScalingMode(si, BitmapScalingMode.HighQuality);
                miniIcon.Child = si;
            }
            Grid.SetColumn(miniIcon, 0);
            bannerContent.Children.Add(miniIcon);

            StackPanel srvMeta = new StackPanel { Margin = new Thickness(14, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal };

            _serverTitleLabel = new TextBlock
            {
                Text = GetFriendlyServerName(),
                FontSize = 18.5,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleRow.Children.Add(_serverTitleLabel);

            _statusBadge = new Border
            {
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(9, 3, 9, 3),
                Margin = new Thickness(10, 0, 0, 0),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindBg(_statusBadge, "WmWarningSubtle");
            ThemeResources.BindBorder(_statusBadge, "WmWarning");

            _statusBadgeText = new TextBlock
            {
                Text = "CHECKING...",
                FontSize = 10.5,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(_statusBadgeText, "WmWarning");
            _statusBadge.Child = _statusBadgeText;
            titleRow.Children.Add(_statusBadge);

            _serverAddressTitle = new TextBlock
            {
                Text = FormatServerAddress() + "  ·  Sovereign Spawn Citadel",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(205, 218, 228)),
                Margin = new Thickness(0, 3, 0, 0)
            };
            srvMeta.Children.Add(titleRow);
            srvMeta.Children.Add(_serverAddressTitle);
            Grid.SetColumn(srvMeta, 1);
            bannerContent.Children.Add(srvMeta);

            StackPanel btnRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button open3DBtn = CreateSecondaryButton("Live 3D Map ↗");
            open3DBtn.Margin = new Thickness(0, 0, 8, 0);
            open3DBtn.ToolTip = "Open the interactive BlueMap 3D WebGL world map in a dedicated window";
            open3DBtn.Click += delegate
            {
                WorldMapService.OpenAppWindowOrBrowser(WorldMapService.BuildBlueMapDeepLink(0, 128, 8, 155, false));
            };
            btnRow.Children.Add(open3DBtn);

            Button copyIpBtn = CreateSecondaryButton("Copy IP");
            copyIpBtn.Margin = new Thickness(0, 0, 8, 0);
            copyIpBtn.Click += OnCopyIpClick;
            btnRow.Children.Add(copyIpBtn);

            _refreshPingBtn = CreateSecondaryButton("Refresh");
            _refreshPingBtn.Click += delegate { RefreshServerPing(false); };
            btnRow.Children.Add(_refreshPingBtn);

            Grid.SetColumn(btnRow, 2);
            bannerContent.Children.Add(btnRow);
            heroBanner.Children.Add(bannerContent);
            scOuter.Children.Add(heroBanner);

            // Body inside Hero Server Card
            StackPanel scBody = new StackPanel { Margin = new Thickness(18, 11, 18, 13) };

            // 4-Tile Metrics + Live Latency Sparkline
            Grid metrics = new Grid { Margin = new Thickness(0, 0, 0, 9) };
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            metrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.35, GridUnitType.Star) });

            Border playersBox = CreateMetricTile("PLAYERS IN-WORLD", "-- / --", out _playersValue);
            Grid.SetColumn(playersBox, 0);
            metrics.Children.Add(playersBox);

            Border latencyBox = CreateMetricTile("LATENCY (RTT)", "-- ms", out _latencyValue);
            Grid.SetColumn(latencyBox, 2);
            metrics.Children.Add(latencyBox);

            Border versionBox = CreateMetricTile("SERVER RUNTIME", "--", out _versionValue);
            Grid.SetColumn(versionBox, 4);
            metrics.Children.Add(versionBox);

            // Sparkline tile
            Border sparkTile = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 9, 12, 9)
            };
            ThemeResources.BindBg(sparkTile, "WmInput");
            ThemeResources.BindBorder(sparkTile, "WmBorder");

            Grid sparkGrid = new Grid();
            sparkGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            sparkGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(28) });

            Grid sparkHead = new Grid();
            sparkHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            sparkHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock sparkLbl = new TextBlock { Text = "PING PULSE", FontSize = 9.5, FontWeight = FontWeights.Bold };
            ThemeResources.BindFg(sparkLbl, "WmSubtle");
            Grid.SetColumn(sparkLbl, 0);
            sparkHead.Children.Add(sparkLbl);

            _sparklineSummaryText = new TextBlock { Text = "live", FontSize = 10 };
            ThemeResources.BindFg(_sparklineSummaryText, "WmPrimary");
            Grid.SetColumn(_sparklineSummaryText, 1);
            sparkHead.Children.Add(_sparklineSummaryText);
            Grid.SetRow(sparkHead, 0);
            sparkGrid.Children.Add(sparkHead);

            _sparklineCanvas = new Canvas { Height = 26, Margin = new Thickness(0, 4, 0, 0), ClipToBounds = true };
            _sparklineCanvas.SizeChanged += delegate { RenderSparkline(); };
            Grid.SetRow(_sparklineCanvas, 1);
            sparkGrid.Children.Add(_sparklineCanvas);
            sparkTile.Child = sparkGrid;
            Grid.SetColumn(sparkTile, 6);
            metrics.Children.Add(sparkTile);

            scBody.Children.Add(metrics);

            // Live Online Roster & AI Companions Strip
            Border rosterBox = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(13, 9, 13, 9),
                Margin = new Thickness(0, 0, 0, 10)
            };
            ThemeResources.BindBg(rosterBox, "WmInput");
            ThemeResources.BindBorder(rosterBox, "WmBorder");

            StackPanel rosterStack = new StackPanel();
            Grid rosterHeader = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            rosterHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            rosterHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock rosterTitle = new TextBlock
            {
                Text = "ACTIVE IN WATERMELONIA  ·  CLICK ANY PIN TO TRACK ON 3D RADAR",
                FontSize = 9.5,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(rosterTitle, "WmSubtle");
            Grid.SetColumn(rosterTitle, 0);
            rosterHeader.Children.Add(rosterTitle);

            _liveRosterCountText = new TextBlock { Text = "Scanning world...", FontSize = 10.5 };
            ThemeResources.BindFg(_liveRosterCountText, "WmMuted");
            Grid.SetColumn(_liveRosterCountText, 1);
            rosterHeader.Children.Add(_liveRosterCountText);
            rosterStack.Children.Add(rosterHeader);

            _liveRosterPanel = new WrapPanel { Orientation = Orientation.Horizontal };
            _liveRosterPanel.Children.Add(new TextBlock
            {
                Text = "Querying live world radar...",
                FontSize = 11.5,
                Foreground = ThemeColors.Brush(ThemeColors.MutedHex)
            });
            rosterStack.Children.Add(_liveRosterPanel);
            rosterBox.Child = rosterStack;
            scBody.Children.Add(rosterBox);

            // MOTD Box
            Border motdFrame = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(13, 9, 13, 9)
            };
            ThemeResources.BindBg(motdFrame, "WmInput");
            ThemeResources.BindBorder(motdFrame, "WmBorder");

            Grid motdRow = new Grid();
            motdRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            motdRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock motdLabel = new TextBlock
            {
                Text = "MOTD",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            ThemeResources.BindFg(motdLabel, "WmSubtle");
            Grid.SetColumn(motdLabel, 0);
            motdRow.Children.Add(motdLabel);

            _motdBlock = new TextBlock
            {
                Text = "Pinging server...",
                FontSize = 12.5,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(_motdBlock, "WmText");
            Grid.SetColumn(_motdBlock, 1);
            motdRow.Children.Add(_motdBlock);

            motdFrame.Child = motdRow;
            scBody.Children.Add(motdFrame);

            scOuter.Children.Add(scBody);
            serverCard.Child = scOuter;
            content.Children.Add(serverCard);

            // Streamlined Launch & Loadout Deck
            Border launchCard = CreateCard(new Thickness(18, 14, 18, 14));
            launchCard.Margin = new Thickness(0, 0, 0, 12);

            StackPanel lcStack = new StackPanel();
            Grid deckHead = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            deckHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            deckHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock sectionTitle = new TextBlock
            {
                Text = "Loadout & Launch",
                FontSize = 15,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(sectionTitle, "WmText");
            Grid.SetColumn(sectionTitle, 0);
            deckHead.Children.Add(sectionTitle);

            _packQuickMetricValue = new TextBlock
            {
                Text = "NeoForge " + NeoForgeBootstrap.NEOFORGE_VERSION + " · MC 1.21.1",
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(_packQuickMetricValue, "WmMuted");
            Grid.SetColumn(_packQuickMetricValue, 1);
            deckHead.Children.Add(_packQuickMetricValue);
            lcStack.Children.Add(deckHead);

            // Two-column Profile + Active Shader row
            Grid loadoutGrid = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            loadoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });
            loadoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            loadoutGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel profCol = new StackPanel();
            profCol.Children.Add(CreateFieldLabel("Minecraft Profile"));
            Grid profRow = new Grid();
            profRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _profileCombo = new ComboBox { Height = 36 };
            _profileCombo.SelectionChanged += OnProfileSelectionChanged;
            Grid.SetColumn(_profileCombo, 0);
            profRow.Children.Add(_profileCombo);

            Button openInstanceBtn = CreateSecondaryButton("Folder");
            openInstanceBtn.Margin = new Thickness(8, 0, 0, 0);
            openInstanceBtn.Height = 36;
            openInstanceBtn.ToolTip = "Open active Minecraft instance directory";
            openInstanceBtn.Click += delegate { OpenExplorerFolder(GetActiveInstanceDir(), true); };
            Grid.SetColumn(openInstanceBtn, 1);
            profRow.Children.Add(openInstanceBtn);
            profCol.Children.Add(profRow);
            Grid.SetColumn(profCol, 0);
            loadoutGrid.Children.Add(profCol);

            StackPanel shaderCol = new StackPanel();
            shaderCol.Children.Add(CreateFieldLabel("Active Iris Shader Pack"));
            _shaderCombo = new ComboBox { Height = 36 };
            _shaderCombo.SelectionChanged += OnActiveShaderSelectionChanged;
            shaderCol.Children.Add(_shaderCombo);
            Grid.SetColumn(shaderCol, 2);
            loadoutGrid.Children.Add(shaderCol);

            lcStack.Children.Add(loadoutGrid);

            _instancePathHint = new TextBlock
            {
                Text = "",
                FontSize = 11,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(2, 0, 0, 14)
            };
            ThemeResources.BindFg(_instancePathHint, "WmSubtle");
            lcStack.Children.Add(_instancePathHint);

            // RAM slider row
            Grid ramHeader = new Grid();
            ramHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ramHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock ramLbl = new TextBlock
            {
                Text = "Allocated Memory (auto-applied to profile on launch)",
                FontSize = 12.5,
                FontWeight = FontWeights.Medium
            };
            ThemeResources.BindFg(ramLbl, "WmText");
            Grid.SetColumn(ramLbl, 0);
            ramHeader.Children.Add(ramLbl);

            _playRamValue = new TextBlock
            {
                Text = _settings.RamGb + " GB",
                FontSize = 13,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(_playRamValue, "WmPrimary");
            Grid.SetColumn(_playRamValue, 1);
            ramHeader.Children.Add(_playRamValue);
            lcStack.Children.Add(ramHeader);

            Grid ramRow = new Grid { Margin = new Thickness(0, 5, 0, 3) };
            ramRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ramRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _playRamSlider = new Slider
            {
                Minimum = 2,
                Maximum = 16,
                IsSnapToTickEnabled = true,
                TickFrequency = 1,
                Value = _settings.RamGb,
                VerticalAlignment = VerticalAlignment.Center
            };
            _playRamSlider.ValueChanged += OnPlayRamChanged;
            Grid.SetColumn(_playRamSlider, 0);
            ramRow.Children.Add(_playRamSlider);

            _applyRamBtn = CreateSecondaryButton("Save RAM Now");
            _applyRamBtn.Margin = new Thickness(12, 0, 0, 0);
            _applyRamBtn.Click += OnApplyRamClick;
            Grid.SetColumn(_applyRamBtn, 1);
            ramRow.Children.Add(_applyRamBtn);
            lcStack.Children.Add(ramRow);

            _playRamFlagsPreview = new TextBlock
            {
                Text = "",
                FontSize = 11,
                Margin = new Thickness(0, 0, 0, 16)
            };
            ThemeResources.BindFg(_playRamFlagsPreview, "WmSubtle");
            lcStack.Children.Add(_playRamFlagsPreview);

            // Primary Launch Button
            _launchBtn = new Button
            {
                Content = "Launch Watermelonia",
                Height = 46,
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Style = (Style)Resources["WmPrimaryButton"]
            };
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
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(_playPackSyncText, "WmMuted");
            packSyncStatusRow.Children.Add(_playPackSyncDot);
            packSyncStatusRow.Children.Add(_playPackSyncText);
            lcStack.Children.Add(packSyncStatusRow);

            launchCard.Child = lcStack;
            content.Children.Add(launchCard);

            // 4 Quick Shortcut Cards
            Grid quickRow = new Grid();
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            quickRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border qWorld = CreateQuickJumpCard("3D RADAR & PINS", "LIVE", out _quickPlayersRadarCount, delegate { SwitchTab("world"); });
            Grid.SetColumn(qWorld, 0);
            quickRow.Children.Add(qWorld);

            Border qMods = CreateQuickJumpCard("INSTALLED MODS", "0", out _quickModsCount, delegate { SwitchTab("mods"); });
            Grid.SetColumn(qMods, 2);
            quickRow.Children.Add(qMods);

            Border qRp = CreateQuickJumpCard("RESOURCE PACKS", "0", out _quickResourcePacksCount, delegate
            {
                _activePackSubfolder = "resourcepacks";
                UpdatePackTypeToggleVisuals();
                SwitchTab("packs");
            });
            Grid.SetColumn(qRp, 4);
            quickRow.Children.Add(qRp);

            Border qSh = CreateQuickJumpCard("SHADER PACKS", "0", out _quickShadersCount, delegate
            {
                _activePackSubfolder = "shaderpacks";
                UpdatePackTypeToggleVisuals();
                SwitchTab("packs");
            });
            Grid.SetColumn(qSh, 6);
            quickRow.Children.Add(qSh);

            content.Children.Add(quickRow);

            scroll.Content = content;
            return host;
        }

        private string GetFriendlyServerName()
        {
            if (string.Equals(_settings.ServerHost, "play.watermelonia.org", StringComparison.OrdinalIgnoreCase))
            {
                return "Watermelonia SMP";
            }
            if (string.Equals(_settings.ServerHost, "test.watermelonia.org", StringComparison.OrdinalIgnoreCase))
            {
                return "Watermelonia Test Lab & Showcase";
            }
            return _settings.ServerHost;
        }

        private void SwitchServerTarget(string host, int port, string friendlyLabel)
        {
            _settings.ServerHost = host;
            _settings.ServerPort = port;
            if (_settingsHostBox != null) _settingsHostBox.Text = host;
            if (_settingsPortBox != null) _settingsPortBox.Text = port.ToString();
            if (_serverTitleLabel != null) _serverTitleLabel.Text = GetFriendlyServerName();
            if (_serverAddressTitle != null) _serverAddressTitle.Text = FormatServerAddress() + "  ·  Sovereign Network";
            if (_miniServerHost != null) _miniServerHost.Text = host;
            if (_statusBarRightHost != null) _statusBarRightHost.Text = FormatServerAddress();
            UpdateServerPresetPillVisuals();
            SaveSettingsSilent();
            _pingHistoryMs.Clear();
            RenderSparkline();
            RefreshServerPing(false);
            SetStatus("Switched target server to " + friendlyLabel + " (" + FormatServerAddress() + ").", ThemeColors.PrimaryHex);
        }

        private void UpdateServerPresetPillVisuals()
        {
            if (_srvPresetMainBtn == null) return;
            bool isMain = string.Equals(_settings.ServerHost, "play.watermelonia.org", StringComparison.OrdinalIgnoreCase) && _settings.ServerPort == 25565;
            bool isTest = string.Equals(_settings.ServerHost, "test.watermelonia.org", StringComparison.OrdinalIgnoreCase);
            bool isCustom = !isMain && !isTest;

            StylePill(_srvPresetMainBtn, _srvPresetMainTxt, isMain);
            StylePill(_srvPresetTestBtn, _srvPresetTestTxt, isTest);
            StylePill(_srvPresetCustomBtn, _srvPresetCustomTxt, isCustom);
        }

        private void PopulateShaderCombo()
        {
            if (_shaderCombo == null) return;
            _syncingControls = true;
            try
            {
                string dir = GetActiveInstanceDir();
                List<ExtrasSync.ShaderChoice> choices = ExtrasSync.ListAvailableShaderChoices(dir);
                bool enabled;
                string activeFile;
                ExtrasSync.ReadActiveIrisShader(dir, out enabled, out activeFile);

                _shaderCombo.Items.Clear();
                int sel = 0;
                for (int i = 0; i < choices.Count; i++)
                {
                    _shaderCombo.Items.Add(choices[i]);
                    if (!enabled && !choices[i].EnableShaders)
                    {
                        sel = i;
                    }
                    else if (enabled && choices[i].EnableShaders &&
                             string.Equals(choices[i].FileName, activeFile, StringComparison.OrdinalIgnoreCase))
                    {
                        sel = i;
                    }
                }
                if (_shaderCombo.Items.Count > 0)
                {
                    _shaderCombo.SelectedIndex = sel;
                }
            }
            finally
            {
                _syncingControls = false;
            }
        }

        private void OnActiveShaderSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingControls) return;
            ExtrasSync.ShaderChoice choice = _shaderCombo.SelectedItem as ExtrasSync.ShaderChoice;
            if (choice == null) return;

            try
            {
                ExtrasSync.WriteActiveIrisShader(GetActiveInstanceDir(), choice.EnableShaders, choice.FileName);
                SetStatus("Active shader set to: " + choice.Label, ThemeColors.PrimaryHex);
            }
            catch (Exception ex)
            {
                SetStatus("Could not write iris.properties: " + ex.Message, ThemeColors.WarningHex);
            }
        }

        // ============================================================
        // WORLD & 3D MAP TAB — LIVE BLUEMAP VOXEL 3D + 2D RADAR + SPAWN ART
        // ============================================================
        private FrameworkElement BuildWorldView()
        {
            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            StackPanel content = new StackPanel { Margin = new Thickness(28, 22, 28, 26) };

            // Header + External WebGL / Monitor Launch Buttons
            Grid headRow = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel hLeft = new StackPanel();
            TextBlock hTitle = new TextBlock
            {
                Text = "Sovereign World & Live 3D Map",
                FontSize = 23,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(hTitle, "WmText");
            TextBlock hSub = new TextBlock
            {
                Text = "Real-time 3D isometric relief, live player & AI companion tracking, and Spawn Citadel art.",
                FontSize = 12.5,
                Margin = new Thickness(0, 2, 0, 0)
            };
            ThemeResources.BindFg(hSub, "WmMuted");
            hLeft.Children.Add(hTitle);
            hLeft.Children.Add(hSub);
            Grid.SetColumn(hLeft, 0);
            headRow.Children.Add(hLeft);

            StackPanel hActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button monitorBtn = CreateSecondaryButton("WM Monitor ↗");
            monitorBtn.Margin = new Thickness(0, 0, 8, 0);
            monitorBtn.ToolTip = "Open the live Watermelonia Monitor & Uptime dashboard";
            monitorBtn.Click += delegate { WorldMapService.OpenAppWindowOrBrowser(WorldMapService.MonitorUrl); };
            hActions.Children.Add(monitorBtn);

            Button full3DBtn = CreatePrimaryButton("Full WebGL 3D Map ↗");
            full3DBtn.Padding = new Thickness(15, 8, 15, 8);
            full3DBtn.ToolTip = "Launch the full interactive Three.js 3D world map focused on your current radar target";
            full3DBtn.Click += delegate
            {
                string url = WorldMapService.BuildBlueMapDeepLink(_worldCenterX, 126, _worldCenterZ, _worldRadiusBlocks + 20, !_worldMode3D);
                WorldMapService.OpenAppWindowOrBrowser(url);
            };
            hActions.Children.Add(full3DBtn);
            Grid.SetColumn(hActions, 1);
            headRow.Children.Add(hActions);
            content.Children.Add(headRow);

            // Main 2-Column Map + Landmarks/Companions Deck
            Grid mainGrid = new Grid { Margin = new Thickness(0, 0, 0, 18) };
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.65, GridUnitType.Star) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Left: Interactive 3D Isometric / 2D Tactical Viewport Card
            Border mapCard = CreateCard(new Thickness(14));
            StackPanel mapStack = new StackPanel();

            // Toolbar
            Grid toolbar = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border modeGroup = new Border
            {
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(3),
                BorderThickness = new Thickness(1)
            };
            ThemeResources.BindBg(modeGroup, "WmInput");
            ThemeResources.BindBorder(modeGroup, "WmBorder");
            StackPanel modeStack = new StackPanel { Orientation = Orientation.Horizontal };
            _worldMode3DBtn = CreatePillToggle("3D Isometric Relief", out _worldMode3DTxt, delegate
            {
                _worldMode3D = true;
                UpdateWorldModePillVisuals();
                ReRenderCachedWorldViewport();
            });
            _worldMode2DBtn = CreatePillToggle("2D Tactical Radar", out _worldMode2DTxt, delegate
            {
                _worldMode3D = false;
                UpdateWorldModePillVisuals();
                ReRenderCachedWorldViewport();
            });
            modeStack.Children.Add(_worldMode3DBtn);
            modeStack.Children.Add(_worldMode2DBtn);
            modeGroup.Child = modeStack;
            Grid.SetColumn(modeGroup, 0);
            toolbar.Children.Add(modeGroup);

            StackPanel camTools = new StackPanel { Orientation = Orientation.Horizontal };

            Button rotBtn = CreateSecondaryButton("↻ Rotate");
            rotBtn.Padding = new Thickness(9, 5, 9, 5);
            rotBtn.FontSize = 11.2;
            rotBtn.Margin = new Thickness(0, 0, 5, 0);
            rotBtn.ToolTip = "Orbit 3D camera 90 degrees";
            rotBtn.Click += delegate
            {
                _worldRotationQuarter = (_worldRotationQuarter + 1) % 4;
                if (!_worldMode3D)
                {
                    _worldMode3D = true;
                    UpdateWorldModePillVisuals();
                }
                ReRenderCachedWorldViewport();
            };
            camTools.Children.Add(rotBtn);

            Button zoomInBtn = CreateSecondaryButton("+");
            zoomInBtn.Width = 28;
            zoomInBtn.Padding = new Thickness(0, 5, 0, 5);
            zoomInBtn.FontSize = 12;
            zoomInBtn.Margin = new Thickness(0, 0, 5, 0);
            zoomInBtn.ToolTip = "Zoom in";
            zoomInBtn.Click += delegate
            {
                _worldRadiusBlocks = Math.Max(70, _worldRadiusBlocks - 40);
                ReRenderCachedWorldViewport();
            };
            camTools.Children.Add(zoomInBtn);

            Button zoomOutBtn = CreateSecondaryButton("−");
            zoomOutBtn.Width = 28;
            zoomOutBtn.Padding = new Thickness(0, 5, 0, 5);
            zoomOutBtn.FontSize = 12;
            zoomOutBtn.Margin = new Thickness(0, 0, 5, 0);
            zoomOutBtn.ToolTip = "Zoom out";
            zoomOutBtn.Click += delegate
            {
                _worldRadiusBlocks = Math.Min(210, _worldRadiusBlocks + 40);
                ReRenderCachedWorldViewport();
            };
            camTools.Children.Add(zoomOutBtn);

            Button resetSpawnBtn = CreateSecondaryButton("Spawn");
            resetSpawnBtn.Padding = new Thickness(9, 5, 9, 5);
            resetSpawnBtn.FontSize = 11.2;
            resetSpawnBtn.Margin = new Thickness(0, 0, 5, 0);
            resetSpawnBtn.ToolTip = "Recenter on Spawn Citadel (0, 0)";
            resetSpawnBtn.Click += delegate
            {
                _worldCenterX = 0;
                _worldCenterZ = 6;
                _worldRadiusBlocks = 135;
                ReRenderCachedWorldViewport();
            };
            camTools.Children.Add(resetSpawnBtn);

            Button syncTilesBtn = CreateSecondaryButton("Sync");
            syncTilesBtn.Padding = new Thickness(9, 5, 9, 5);
            syncTilesBtn.FontSize = 11.2;
            syncTilesBtn.ToolTip = "Reload live BlueMap tiles and player positions";
            syncTilesBtn.Click += delegate { RefreshWorldMapAsync(true); };
            camTools.Children.Add(syncTilesBtn);

            Grid.SetColumn(camTools, 2);
            toolbar.Children.Add(camTools);
            mapStack.Children.Add(toolbar);

            // Viewport Frame
            Border viewportFrame = new Border
            {
                Height = 390,
                CornerRadius = new CornerRadius(9),
                BorderThickness = new Thickness(1),
                ClipToBounds = true,
                Cursor = Cursors.Cross
            };
            ThemeResources.BindBg(viewportFrame, "WmBg");
            ThemeResources.BindBorder(viewportFrame, "WmBorder");

            Grid vpGrid = new Grid();
            _worldMapImage = new Image
            {
                Stretch = Stretch.Fill,
                SnapsToDevicePixels = true
            };
            RenderOptions.SetBitmapScalingMode(_worldMapImage, BitmapScalingMode.HighQuality);
            vpGrid.Children.Add(_worldMapImage);

            _worldOverlayCanvas = new Canvas { Background = Brushes.Transparent, ClipToBounds = true };
            _worldOverlayCanvas.SizeChanged += delegate { RenderWorldMapOverlays(); };
            _worldOverlayCanvas.MouseMove += OnWorldCanvasMouseMove;
            _worldOverlayCanvas.MouseLeftButtonUp += OnWorldCanvasClick;
            vpGrid.Children.Add(_worldOverlayCanvas);

            // Compass / View angle badge
            Border compassPill = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(10, 10, 0, 0),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(8, 4, 8, 4),
                Background = new SolidColorBrush(Color.FromArgb(0xCC, 10, 14, 20)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x80, 60, 80, 100)),
                BorderThickness = new Thickness(1),
                IsHitTestVisible = false
            };
            _worldRotationBadgeText = new TextBlock
            {
                Text = "3D ISOMETRIC · SE ORBIT",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            };
            compassPill.Child = _worldRotationBadgeText;
            vpGrid.Children.Add(compassPill);

            _worldLoadingOverlay = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(0xCC, 10, 14, 20)),
                Visibility = Visibility.Visible
            };
            _worldLoadingText = new TextBlock
            {
                Text = "Streaming live BlueMap height & color tiles...",
                FontSize = 13,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            _worldLoadingOverlay.Child = _worldLoadingText;
            vpGrid.Children.Add(_worldLoadingOverlay);

            viewportFrame.Child = vpGrid;
            mapStack.Children.Add(viewportFrame);

            // Bottom HUD bar
            Grid hudBar = new Grid { Margin = new Thickness(2, 8, 2, 0) };
            hudBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hudBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _worldHudCoordsText = new TextBlock
            {
                Text = "Center: (0, 121, 6) · Sovereign Citadel  |  Click any landmark or player pin to focus",
                FontSize = 11.2,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 0, 12, 0)
            };
            ThemeResources.BindFg(_worldHudCoordsText, "WmMuted");
            Grid.SetColumn(_worldHudCoordsText, 0);
            hudBar.Children.Add(_worldHudCoordsText);

            TextBlock hudHint = new TextBlock
            {
                Text = "Live BlueMap 5.7 Height+Color Stream",
                FontSize = 11
            };
            ThemeResources.BindFg(hudHint, "WmSubtle");
            Grid.SetColumn(hudHint, 1);
            hudBar.Children.Add(hudHint);
            mapStack.Children.Add(hudBar);

            mapCard.Child = mapStack;
            Grid.SetColumn(mapCard, 0);
            mainGrid.Children.Add(mapCard);

            // Right Column: Live In-World Entities + Spawn Landmarks
            StackPanel rightCol = new StackPanel();

            Border liveEntitiesCard = CreateCard(new Thickness(15, 13, 15, 13));
            liveEntitiesCard.Margin = new Thickness(0, 0, 0, 12);
            StackPanel leStack = new StackPanel();
            leStack.Children.Add(CreateCardHeading("Live Players & AI Companions"));
            _worldLivePlayersList = new StackPanel();
            leStack.Children.Add(_worldLivePlayersList);
            liveEntitiesCard.Child = leStack;
            rightCol.Children.Add(liveEntitiesCard);

            Border landmarksCard = CreateCard(new Thickness(15, 13, 15, 13));
            StackPanel lmStack = new StackPanel();
            lmStack.Children.Add(CreateCardHeading("Spawn Citadel Landmarks"));
            _worldLandmarksList = new StackPanel();
            List<SpawnLandmark> landmarks = WorldMapService.GetSpawnLandmarks();
            for (int i = 0; i < landmarks.Count; i++)
            {
                _worldLandmarksList.Children.Add(BuildLandmarkRow(landmarks[i]));
            }
            lmStack.Children.Add(_worldLandmarksList);
            landmarksCard.Child = lmStack;
            rightCol.Children.Add(landmarksCard);

            Grid.SetColumn(rightCol, 2);
            mainGrid.Children.Add(rightCol);
            content.Children.Add(mainGrid);

            // Bottom Strip: Spawn Citadel & World Artwork Gallery (with 1-click "Set as Launcher Backdrop")
            Border galleryCard = CreateCard(new Thickness(18, 16, 18, 16));
            StackPanel galStack = new StackPanel();
            galStack.Children.Add(CreateCardHeading("Watermelonia Spawn & Frontier Artwork  ·  Click to Apply as Launcher Backdrop"));

            Grid galGrid = new Grid();
            galGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            galGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            galGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            galGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            galGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border art1 = BuildSpawnArtGalleryTile(
                "Sovereign Citadel & SE Hangar",
                "Elevated runways, canyon pillars & MelonOps airship bay",
                "SpawnCitadelBg.jpg",
                "spawn");
            Grid.SetColumn(art1, 0);
            galGrid.Children.Add(art1);

            Border art2 = BuildSpawnArtGalleryTile(
                "Sovereign Sky-Docks at Aurora",
                "Upper tower flight cantilevers & Northstar fleet",
                "SkyDocksBg.jpg",
                "tower");
            Grid.SetColumn(art2, 2);
            galGrid.Children.Add(art2);

            Border art3 = BuildSpawnArtGalleryTile(
                "Snowy Alpine Perimeter",
                "Misty pine valleys surrounding the Citadel river basin",
                "AlpineBg.jpg",
                "alpine");
            Grid.SetColumn(art3, 4);
            galGrid.Children.Add(art3);

            galStack.Children.Add(galGrid);
            galleryCard.Child = galStack;
            content.Children.Add(galleryCard);

            UpdateWorldModePillVisuals();
            RenderWorldLivePlayersSidebar();

            scroll.Content = content;
            return scroll;
        }

        private Border BuildLandmarkRow(SpawnLandmark lm)
        {
            Border row = new Border
            {
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(10, 7, 10, 7),
                Margin = new Thickness(0, 0, 0, 6),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand
            };
            ThemeResources.BindBg(row, "WmElevated");
            ThemeResources.BindBorder(row, "WmBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel();
            StackPanel top = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock t = new TextBlock
            {
                Text = lm.Title,
                FontSize = 12.2,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(t, "WmText");
            top.Children.Add(t);
            top.Children.Add(CreateSmallTag(lm.Badge, "WmPrimarySubtle", "WmPrimary", true));
            meta.Children.Add(top);

            TextBlock sub = new TextBlock
            {
                Text = string.Format("({0}, {1}, {2}) · {3}", lm.X, lm.Y, lm.Z, lm.Subtitle),
                FontSize = 10.8,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 6, 0)
            };
            ThemeResources.BindFg(sub, "WmMuted");
            meta.Children.Add(sub);
            Grid.SetColumn(meta, 0);
            g.Children.Add(meta);

            Button web3d = CreateSecondaryButton("3D ↗");
            web3d.Padding = new Thickness(8, 3, 8, 3);
            web3d.FontSize = 10.5;
            web3d.VerticalAlignment = VerticalAlignment.Center;
            SpawnLandmark captured = lm;
            web3d.Click += delegate(object s, RoutedEventArgs e)
            {
                e.Handled = true;
                WorldMapService.OpenAppWindowOrBrowser(
                    WorldMapService.BuildBlueMapDeepLink(captured.X, captured.Y, captured.Z, captured.CameraDistance, false));
            };
            Grid.SetColumn(web3d, 1);
            g.Children.Add(web3d);

            row.Child = g;
            row.MouseEnter += delegate { ThemeResources.BindBorder(row, "WmPrimary"); };
            row.MouseLeave += delegate { ThemeResources.BindBorder(row, "WmBorder"); };
            row.MouseLeftButtonUp += delegate
            {
                FocusWorldMapOn(captured.X, captured.Z, Math.Max(85, captured.CameraDistance - 15), captured.Title);
            };
            return row;
        }

        private Border BuildSpawnArtGalleryTile(string title, string subtitle, string resourceName, string backdropMode)
        {
            Border card = new Border
            {
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                ClipToBounds = true,
                Cursor = Cursors.Hand
            };
            ThemeResources.BindBg(card, "WmElevated");
            ThemeResources.BindBorder(card, "WmBorder");

            StackPanel sp = new StackPanel();
            Grid imgBox = new Grid { Height = 116, ClipToBounds = true };
            BitmapImage bmp = ThemeResources.LoadEmbeddedBackdropByResourceName(resourceName);
            if (bmp != null)
            {
                Image im = new Image { Source = bmp, Stretch = Stretch.UniformToFill };
                RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.HighQuality);
                imgBox.Children.Add(im);
            }
            sp.Children.Add(imgBox);

            StackPanel meta = new StackPanel { Margin = new Thickness(12, 10, 12, 11) };
            TextBlock tbTitle = new TextBlock { Text = title, FontSize = 12.8, FontWeight = FontWeights.SemiBold };
            ThemeResources.BindFg(tbTitle, "WmText");
            TextBlock tbSub = new TextBlock
            {
                Text = subtitle,
                FontSize = 11,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 0, 8)
            };
            ThemeResources.BindFg(tbSub, "WmMuted");
            meta.Children.Add(tbTitle);
            meta.Children.Add(tbSub);

            Button applyBtn = CreateSecondaryButton("Use as Launcher Backdrop");
            applyBtn.HorizontalAlignment = HorizontalAlignment.Left;
            applyBtn.Padding = new Thickness(10, 4, 10, 4);
            applyBtn.FontSize = 11;
            string capturedMode = backdropMode;
            string capturedTitle = title;
            applyBtn.Click += delegate
            {
                _settings.BackdropMode = capturedMode;
                if (_settings.BackdropOpacity < 15) _settings.BackdropOpacity = 34;
                SyncSettingsControls();
                ApplyThemeAndVisualCustomizationLive();
                SaveSettingsSilent();
                SetStatus("Applied \"" + capturedTitle + "\" as launcher backdrop.", ThemeColors.PrimaryHex);
            };
            meta.Children.Add(applyBtn);
            sp.Children.Add(meta);

            card.Child = sp;
            card.MouseEnter += delegate { ThemeResources.BindBorder(card, "WmPrimary"); };
            card.MouseLeave += delegate { ThemeResources.BindBorder(card, "WmBorder"); };
            return card;
        }

        private void UpdateWorldModePillVisuals()
        {
            if (_worldMode3DBtn == null) return;
            StylePill(_worldMode3DBtn, _worldMode3DTxt, _worldMode3D);
            StylePill(_worldMode2DBtn, _worldMode2DTxt, !_worldMode3D);
            UpdateWorldCompassBadge();
        }

        private void UpdateWorldCompassBadge()
        {
            if (_worldRotationBadgeText == null) return;
            if (!_worldMode3D)
            {
                _worldRotationBadgeText.Text = string.Format("2D TACTICAL RADAR · ±{0} BLOCKS · NORTH ↑", _worldRadiusBlocks);
            }
            else
            {
                string[] dirs = new string[] { "SE ORBIT", "SW ORBIT", "NW ORBIT", "NE ORBIT" };
                _worldRotationBadgeText.Text = string.Format("3D ISOMETRIC RELIEF · {0} · ±{1}m", dirs[((_worldRotationQuarter % 4) + 4) % 4], _worldRadiusBlocks);
            }
        }

        private void FocusWorldMapOn(int x, int z, int radius, string label)
        {
            _worldCenterX = x;
            _worldCenterZ = z;
            _worldRadiusBlocks = Math.Max(70, Math.Min(210, radius));
            if (_worldHudCoordsText != null)
            {
                _worldHudCoordsText.Text = string.Format("Focused: {0} ({1}, {2}) · Radius ±{3} blocks", label, x, z, _worldRadiusBlocks);
            }
            if (_activeWorldGrid == null)
            {
                RefreshWorldMapAsync(false);
            }
            else
            {
                ReRenderCachedWorldViewport();
            }
        }

        private void RefreshWorldMapAsync(bool forceTileReload)
        {
            if (System.Threading.Interlocked.CompareExchange(ref _worldRenderInFlight, 1, 0) != 0)
            {
                return;
            }

            if (_worldLoadingOverlay != null)
            {
                _worldLoadingText.Text = forceTileReload
                    ? "Refreshing live BlueMap height & color tiles..."
                    : "Streaming live 3D Spawn Citadel tiles...";
                _worldLoadingOverlay.Visibility = Visibility.Visible;
            }

            bool mode3D = _worldMode3D;
            int cx = _worldCenterX;
            int cz = _worldCenterZ;
            int rad = _worldRadiusBlocks;
            int rot = _worldRotationQuarter;

            Task.Run(delegate
            {
                SpawnTileGrid grid = null;
                RenderedWorldMap rendered = null;
                List<LiveMapPlayer> players = null;
                string err = "";

                try
                {
                    grid = WorldMapService.GetOrFetchSpawnGrid(forceTileReload);
                    players = WorldMapService.FetchLivePlayers();
                    rendered = mode3D
                        ? WorldMapService.Render3DIsometric(grid, cx, cz, rad, rot)
                        : WorldMapService.Render2DTactical(grid, cx, cz, rad);
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _worldRenderInFlight, 0);
                }

                RunOnUi(delegate
                {
                    if (!string.IsNullOrEmpty(err) || rendered == null)
                    {
                        if (_worldLoadingOverlay != null)
                        {
                            _worldLoadingText.Text = "Live tile stream offline (" + err + "). Click Sync Live to retry.";
                            _worldLoadingOverlay.Visibility = Visibility.Visible;
                        }
                        return;
                    }

                    _activeWorldGrid = grid;
                    _activeRenderedMap = rendered;
                    if (players != null && players.Count > 0)
                    {
                        _liveMapPlayers = players;
                        RenderPlayLiveRosterStrip();
                        RenderWorldLivePlayersSidebar();
                    }
                    if (_worldMapImage != null)
                    {
                        _worldMapImage.Source = rendered.Bitmap;
                    }
                    if (_worldLoadingOverlay != null)
                    {
                        _worldLoadingOverlay.Visibility = Visibility.Collapsed;
                    }
                    UpdateWorldCompassBadge();
                    RenderWorldMapOverlays();
                });
            });
        }

        private void ReRenderCachedWorldViewport()
        {
            if (_activeWorldGrid == null)
            {
                RefreshWorldMapAsync(false);
                return;
            }
            if (System.Threading.Interlocked.CompareExchange(ref _worldRenderInFlight, 1, 0) != 0)
            {
                return;
            }

            SpawnTileGrid grid = _activeWorldGrid;
            bool mode3D = _worldMode3D;
            int cx = _worldCenterX;
            int cz = _worldCenterZ;
            int rad = _worldRadiusBlocks;
            int rot = _worldRotationQuarter;

            Task.Run(delegate
            {
                RenderedWorldMap rendered = null;
                try
                {
                    rendered = mode3D
                        ? WorldMapService.Render3DIsometric(grid, cx, cz, rad, rot)
                        : WorldMapService.Render2DTactical(grid, cx, cz, rad);
                }
                finally
                {
                    System.Threading.Interlocked.Exchange(ref _worldRenderInFlight, 0);
                }

                RunOnUi(delegate
                {
                    if (rendered != null)
                    {
                        _activeRenderedMap = rendered;
                        if (_worldMapImage != null) _worldMapImage.Source = rendered.Bitmap;
                        if (_worldLoadingOverlay != null) _worldLoadingOverlay.Visibility = Visibility.Collapsed;
                        UpdateWorldCompassBadge();
                        RenderWorldMapOverlays();
                    }
                });
            });
        }

        private void RenderWorldMapOverlays()
        {
            if (_worldOverlayCanvas == null || _activeRenderedMap == null || _activeRenderedMap.ProjectWorldToNormalized == null)
            {
                return;
            }

            _worldOverlayCanvas.Children.Clear();
            double cw = _worldOverlayCanvas.ActualWidth;
            double ch = _worldOverlayCanvas.ActualHeight;
            if (cw < 20 || ch < 20) return;

            // Subtle landmark markers
            List<SpawnLandmark> landmarks = WorldMapService.GetSpawnLandmarks();
            for (int i = 0; i < landmarks.Count; i++)
            {
                SpawnLandmark lm = landmarks[i];
                Point norm = _activeRenderedMap.ProjectWorldToNormalized(lm.X, lm.Y, lm.Z);
                if (norm.X < 0.03 || norm.X > 0.97 || norm.Y < 0.04 || norm.Y > 0.96) continue;

                double px = norm.X * cw;
                double py = norm.Y * ch;

                Border pin = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(0xB8, 15, 22, 30)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(0xAA, 140, 165, 185)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(5, 2, 5, 2),
                    IsHitTestVisible = false
                };
                pin.Child = new TextBlock
                {
                    Text = "◆ " + lm.Badge,
                    FontSize = 9,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(215, 228, 238))
                };
                Canvas.SetLeft(pin, px - 24);
                Canvas.SetTop(pin, py - 18);
                _worldOverlayCanvas.Children.Add(pin);
            }

            // Live Player & Companion Pins
            for (int i = 0; i < _liveMapPlayers.Count; i++)
            {
                LiveMapPlayer p = _liveMapPlayers[i];
                Point norm = _activeRenderedMap.ProjectWorldToNormalized(p.X, p.Y + 2.0, p.Z);
                if (norm.X < 0.01 || norm.X > 0.99 || norm.Y < 0.02 || norm.Y > 0.98) continue;

                double px = norm.X * cw;
                double py = norm.Y * ch;

                string accentHex = p.IsCompanion ? ThemeColors.WarningHex : ThemeColors.PrimaryHex;

                Ellipse pulse = new Ellipse
                {
                    Width = 14,
                    Height = 14,
                    Fill = ThemeColors.Brush(accentHex),
                    Stroke = Brushes.White,
                    StrokeThickness = 2,
                    ToolTip = p.Name + " · " + p.ZoneName + " (" + p.CoordsLabel + ")"
                };
                Canvas.SetLeft(pulse, px - 7);
                Canvas.SetTop(pulse, py - 7);
                _worldOverlayCanvas.Children.Add(pulse);

                Border tag = new Border
                {
                    Background = new SolidColorBrush(Color.FromArgb(0xE8, 11, 16, 22)),
                    BorderBrush = ThemeColors.Brush(accentHex),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(6, 2, 6, 2),
                    IsHitTestVisible = false
                };
                tag.Child = new TextBlock
                {
                    Text = p.Name,
                    FontSize = 10.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                };
                Canvas.SetLeft(tag, px + 9);
                Canvas.SetTop(tag, py - 10);
                _worldOverlayCanvas.Children.Add(tag);
            }
        }

        private void OnWorldCanvasMouseMove(object sender, MouseEventArgs e)
        {
            if (_activeWorldGrid == null || _worldOverlayCanvas == null || _worldHudCoordsText == null) return;
            if (_worldMode3D) return; // exact cursor block lookup in 2D tactical radar

            double cw = _worldOverlayCanvas.ActualWidth;
            double ch = _worldOverlayCanvas.ActualHeight;
            if (cw < 10 || ch < 10) return;

            Point pt = e.GetPosition(_worldOverlayCanvas);
            double spanX = _worldRadiusBlocks * 2.0;
            double spanZ = spanX * (420.0 / 680.0);
            int wx = (int)Math.Round(_worldCenterX - spanX * 0.5 + (pt.X / cw) * spanX);
            int wz = (int)Math.Round(_worldCenterZ - spanZ * 0.5 + (pt.Y / ch) * spanZ);

            uint c;
            short hy;
            byte light;
            _activeWorldGrid.TrySample(wx, wz, out c, out hy, out light);
            string zone = WorldMapService.ClassifySpawnZone(wx, hy, wz);
            _worldHudCoordsText.Text = string.Format("Cursor: X={0}, Y={1}, Z={2}  ·  {3}  (Click to recenter)", wx, hy, wz, zone);
        }

        private void OnWorldCanvasClick(object sender, MouseButtonEventArgs e)
        {
            if (_activeWorldGrid == null || _worldOverlayCanvas == null || _worldMode3D) return;
            double cw = _worldOverlayCanvas.ActualWidth;
            double ch = _worldOverlayCanvas.ActualHeight;
            if (cw < 10 || ch < 10) return;

            Point pt = e.GetPosition(_worldOverlayCanvas);
            double spanX = _worldRadiusBlocks * 2.0;
            double spanZ = spanX * (420.0 / 680.0);
            int wx = (int)Math.Round(_worldCenterX - spanX * 0.5 + (pt.X / cw) * spanX);
            int wz = (int)Math.Round(_worldCenterZ - spanZ * 0.5 + (pt.Y / ch) * spanZ);
            FocusWorldMapOn(wx, wz, _worldRadiusBlocks, WorldMapService.ClassifySpawnZone(wx, 121, wz));
        }

        private void RenderPlayLiveRosterStrip()
        {
            if (_liveRosterPanel == null) return;
            _liveRosterPanel.Children.Clear();

            if (_liveMapPlayers != null && _liveMapPlayers.Count > 0)
            {
                int humans = 0;
                int companions = 0;
                for (int i = 0; i < _liveMapPlayers.Count; i++)
                {
                    if (_liveMapPlayers[i].IsCompanion) companions++;
                    else humans++;
                }

                if (_liveRosterCountText != null)
                {
                    _liveRosterCountText.Text = string.Format("{0} player(s) · {1} AI companion(s) active", humans, companions);
                }
                if (_quickPlayersRadarCount != null)
                {
                    _quickPlayersRadarCount.Text = _liveMapPlayers.Count + " LIVE";
                }

                for (int i = 0; i < _liveMapPlayers.Count; i++)
                {
                    LiveMapPlayer p = _liveMapPlayers[i];
                    Border pill = new Border
                    {
                        CornerRadius = new CornerRadius(7),
                        Padding = new Thickness(8, 5, 10, 5),
                        Margin = new Thickness(0, 0, 8, 5),
                        BorderThickness = new Thickness(1),
                        Cursor = Cursors.Hand,
                        ToolTip = "Click to locate " + p.Name + " on the 3D Spawn Radar"
                    };
                    ThemeResources.BindBg(pill, "WmElevated");
                    ThemeResources.BindBorder(pill, "WmBorder");

                    StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
                    row.Children.Add(BuildPlayerHeadAvatar(p.Name, 20));

                    TextBlock nm = new TextBlock
                    {
                        Text = p.Name,
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(7, 0, 0, 0)
                    };
                    ThemeResources.BindFg(nm, "WmText");
                    row.Children.Add(nm);

                    TextBlock zn = new TextBlock
                    {
                        Text = "· " + p.ZoneName,
                        FontSize = 11,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(5, 0, 0, 0)
                    };
                    ThemeResources.BindFg(zn, p.IsCompanion ? "WmWarning" : "WmPrimary");
                    row.Children.Add(zn);

                    pill.Child = row;
                    LiveMapPlayer captured = p;
                    pill.MouseEnter += delegate { ThemeResources.BindBorder(pill, "WmPrimary"); };
                    pill.MouseLeave += delegate { ThemeResources.BindBorder(pill, "WmBorder"); };
                    pill.MouseLeftButtonUp += delegate
                    {
                        SwitchTab("world");
                        FocusWorldMapOn((int)Math.Round(captured.X), (int)Math.Round(captured.Z), 95, captured.Name + " · " + captured.ZoneName);
                    };
                    _liveRosterPanel.Children.Add(pill);
                }
                return;
            }

            if (_lastPingResult != null && _lastPingResult.SamplePlayers != null && _lastPingResult.SamplePlayers.Count > 0)
            {
                if (_liveRosterCountText != null)
                {
                    _liveRosterCountText.Text = _lastPingResult.SamplePlayers.Count + " online";
                }
                for (int i = 0; i < _lastPingResult.SamplePlayers.Count; i++)
                {
                    string pName = _lastPingResult.SamplePlayers[i];
                    Border pill = new Border
                    {
                        CornerRadius = new CornerRadius(7),
                        Padding = new Thickness(8, 4, 10, 4),
                        Margin = new Thickness(0, 0, 8, 5),
                        BorderThickness = new Thickness(1)
                    };
                    ThemeResources.BindBg(pill, "WmElevated");
                    ThemeResources.BindBorder(pill, "WmBorder");
                    StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
                    row.Children.Add(BuildPlayerHeadAvatar(pName, 18));
                    TextBlock nm = new TextBlock
                    {
                        Text = pName,
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(7, 0, 0, 0)
                    };
                    ThemeResources.BindFg(nm, "WmText");
                    row.Children.Add(nm);
                    pill.Child = row;
                    _liveRosterPanel.Children.Add(pill);
                }
                return;
            }

            if (_liveRosterCountText != null)
            {
                _liveRosterCountText.Text = (_lastPingResult != null && _lastPingResult.Online) ? "World idle" : "Offline";
            }
            TextBlock empty = new TextBlock
            {
                Text = (_lastPingResult != null && _lastPingResult.Online)
                    ? "Server ready and waiting for players."
                    : "Server offline or sleeping — connect in Minecraft to wake automatically.",
                FontSize = 11.5
            };
            ThemeResources.BindFg(empty, "WmMuted");
            _liveRosterPanel.Children.Add(empty);
        }

        private void RenderWorldLivePlayersSidebar()
        {
            if (_worldLivePlayersList == null) return;
            _worldLivePlayersList.Children.Clear();

            if (_liveMapPlayers == null || _liveMapPlayers.Count == 0)
            {
                TextBlock empty = new TextBlock
                {
                    Text = "No live entities reported on BlueMap right now.",
                    FontSize = 11.5,
                    Margin = new Thickness(0, 4, 0, 4)
                };
                ThemeResources.BindFg(empty, "WmMuted");
                _worldLivePlayersList.Children.Add(empty);
                return;
            }

            for (int i = 0; i < _liveMapPlayers.Count; i++)
            {
                LiveMapPlayer p = _liveMapPlayers[i];
                Border card = new Border
                {
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(10, 7, 10, 7),
                    Margin = new Thickness(0, 0, 0, 6),
                    BorderThickness = new Thickness(1),
                    Cursor = Cursors.Hand
                };
                ThemeResources.BindBg(card, "WmElevated");
                ThemeResources.BindBorder(card, "WmBorder");

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                Border av = BuildPlayerHeadAvatar(p.Name, 26);
                av.Margin = new Thickness(0, 0, 9, 0);
                Grid.SetColumn(av, 0);
                g.Children.Add(av);

                StackPanel meta = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                StackPanel top = new StackPanel { Orientation = Orientation.Horizontal };
                TextBlock nm = new TextBlock { Text = p.Name, FontSize = 12.5, FontWeight = FontWeights.SemiBold };
                ThemeResources.BindFg(nm, "WmText");
                top.Children.Add(nm);
                top.Children.Add(CreateSmallTag(
                    p.RoleBadge,
                    p.IsCompanion ? "WmWarningSubtle" : "WmPrimarySubtle",
                    p.IsCompanion ? "WmWarning" : "WmPrimary",
                    true));
                meta.Children.Add(top);

                TextBlock sub = new TextBlock
                {
                    Text = p.ZoneName + " · (" + p.CoordsLabel + ")",
                    FontSize = 10.8,
                    Margin = new Thickness(0, 1, 0, 0)
                };
                ThemeResources.BindFg(sub, "WmMuted");
                meta.Children.Add(sub);
                Grid.SetColumn(meta, 1);
                g.Children.Add(meta);

                Button flyBtn = CreateSecondaryButton("3D ↗");
                flyBtn.Padding = new Thickness(7, 3, 7, 3);
                flyBtn.FontSize = 10.5;
                flyBtn.VerticalAlignment = VerticalAlignment.Center;
                LiveMapPlayer captured = p;
                flyBtn.Click += delegate(object s, RoutedEventArgs e)
                {
                    e.Handled = true;
                    WorldMapService.OpenAppWindowOrBrowser(
                        WorldMapService.BuildBlueMapDeepLink((int)Math.Round(captured.X), (int)Math.Round(captured.Y), (int)Math.Round(captured.Z), 65, false));
                };
                Grid.SetColumn(flyBtn, 2);
                g.Children.Add(flyBtn);

                card.Child = g;
                card.MouseEnter += delegate { ThemeResources.BindBorder(card, "WmPrimary"); };
                card.MouseLeave += delegate { ThemeResources.BindBorder(card, "WmBorder"); };
                card.MouseLeftButtonUp += delegate
                {
                    FocusWorldMapOn((int)Math.Round(captured.X), (int)Math.Round(captured.Z), 90, captured.Name + " · " + captured.ZoneName);
                };
                _worldLivePlayersList.Children.Add(card);
            }
        }

        private Border BuildPlayerHeadAvatar(string playerName, int sizePx)
        {
            Border box = new Border
            {
                Width = sizePx,
                Height = sizePx,
                CornerRadius = new CornerRadius(4),
                ClipToBounds = true,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindBg(box, "WmPrimarySubtle");

            string initial = string.IsNullOrEmpty(playerName) ? "?" : playerName.Substring(0, 1).ToUpperInvariant();
            TextBlock fb = new TextBlock
            {
                Text = initial,
                FontSize = Math.Max(9, sizePx * 0.52),
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(fb, "WmPrimary");
            box.Child = fb;

            if (!string.IsNullOrEmpty(playerName))
            {
                string avatarUrl = "https://mc-heads.net/avatar/" + Uri.EscapeDataString(playerName) + "/32";
                BitmapImage cached;
                if (IconCache.TryGetCached(avatarUrl, out cached))
                {
                    Image im = new Image { Source = cached, Stretch = Stretch.UniformToFill };
                    RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.NearestNeighbor);
                    box.Child = im;
                }
                else
                {
                    Border captured = box;
                    IconCache.LoadAsync(avatarUrl, delegate(BitmapImage bmp)
                    {
                        RunOnUi(delegate
                        {
                            Image im = new Image { Source = bmp, Stretch = Stretch.UniformToFill };
                            RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.NearestNeighbor);
                            captured.Child = im;
                        });
                    });
                }
            }
            return box;
        }

        private void RenderSparkline()
        {
            if (_sparklineCanvas == null) return;
            _sparklineCanvas.Children.Clear();

            double w = _sparklineCanvas.ActualWidth;
            double h = _sparklineCanvas.ActualHeight;
            if (w < 16 || h < 10) return;

            if (_pingHistoryMs.Count == 0)
            {
                Line baseLine = new Line
                {
                    X1 = 0,
                    Y1 = h * 0.6,
                    X2 = w,
                    Y2 = h * 0.6,
                    StrokeThickness = 1.2,
                    StrokeDashArray = new DoubleCollection(new double[] { 3, 3 })
                };
                ThemeResources.BindShapeStroke(baseLine, "WmBorderHover");
                _sparklineCanvas.Children.Add(baseLine);
                return;
            }

            int maxVal = 30;
            int minVal = int.MaxValue;
            int sum = 0;
            int validCount = 0;
            for (int i = 0; i < _pingHistoryMs.Count; i++)
            {
                int v = _pingHistoryMs[i];
                if (v > 0)
                {
                    if (v > maxVal) maxVal = v;
                    if (v < minVal) minVal = v;
                    sum += v;
                    validCount++;
                }
            }

            if (_sparklineSummaryText != null)
            {
                _sparklineSummaryText.Text = validCount > 0 ? string.Format("avg {0} ms", Math.Max(1, sum / validCount)) : "offline";
            }

            int count = _pingHistoryMs.Count;
            PointCollection linePts = new PointCollection();
            PointCollection areaPts = new PointCollection();
            areaPts.Add(new Point(0, h));

            for (int i = 0; i < count; i++)
            {
                double x = (count == 1) ? (w * 0.5) : (i * (w / (count - 1.0)));
                int val = _pingHistoryMs[i];
                double norm = (val <= 0) ? 1.0 : Math.Min(1.0, (double)val / (maxVal * 1.15));
                double y = 3.0 + (h - 6.0) * norm;
                if (count == 1)
                {
                    linePts.Add(new Point(0, y));
                    linePts.Add(new Point(w, y));
                    areaPts.Add(new Point(0, y));
                    areaPts.Add(new Point(w, y));
                }
                else
                {
                    linePts.Add(new Point(x, y));
                    areaPts.Add(new Point(x, y));
                }
            }
            areaPts.Add(new Point(w, h));

            Color prim = (Color)ColorConverter.ConvertFromString(ThemeColors.PrimaryHex);
            LinearGradientBrush areaFill = new LinearGradientBrush();
            areaFill.StartPoint = new Point(0, 0);
            areaFill.EndPoint = new Point(0, 1);
            areaFill.GradientStops.Add(new GradientStop(Color.FromArgb(0x55, prim.R, prim.G, prim.B), 0.0));
            areaFill.GradientStops.Add(new GradientStop(Color.FromArgb(0x05, prim.R, prim.G, prim.B), 1.0));
            areaFill.Freeze();

            Polygon poly = new Polygon { Points = areaPts, Fill = areaFill };
            _sparklineCanvas.Children.Add(poly);

            Polyline line = new Polyline
            {
                Points = linePts,
                Stroke = ThemeColors.Brush(ThemeColors.PrimaryHex),
                StrokeThickness = 1.8,
                StrokeLineJoin = PenLineJoin.Round
            };
            _sparklineCanvas.Children.Add(line);
        }

        // ============================================================
        // MODS TAB
        // ============================================================
        private FrameworkElement BuildModsView()
        {
            Grid root = new Grid { Margin = new Thickness(28, 22, 28, 18) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel header = new StackPanel();
            header.Children.Add(CreatePageHeader("Mods", "Manage local .jar mods or install directly from Modrinth."));
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            Grid bar = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border toggleGroup = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(3)
            };
            ThemeResources.BindBg(toggleGroup, "WmSurface");
            ThemeResources.BindBorder(toggleGroup, "WmBorder");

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
                if (!_modsBrowserLoaded) SearchModrinthMods();
            });
            tgStack.Children.Add(_modsSubInstalledBtn);
            tgStack.Children.Add(_modsSubBrowseBtn);
            toggleGroup.Child = tgStack;
            Grid.SetColumn(toggleGroup, 0);
            bar.Children.Add(toggleGroup);

            _modsSummaryBadge = new TextBlock
            {
                Text = "",
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 10, 0)
            };
            ThemeResources.BindFg(_modsSummaryBadge, "WmMuted");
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

            Grid filterRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
            filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _modsFilterBox = new TextBox { Height = 34, ToolTip = "Filter installed mods by name or filename" };
            _modsFilterBox.TextChanged += delegate { RenderInstalledMods(); };
            Grid filterWrap = WrapWithPlaceholder(_modsFilterBox, "Filter installed mods...");
            Grid.SetColumn(filterWrap, 0);
            filterRow.Children.Add(filterWrap);

            _modsFolderLabel = new TextBlock
            {
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(12, 0, 0, 0)
            };
            ThemeResources.BindFg(_modsFolderLabel, "WmSubtle");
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

            _modrinthModQuery = new TextBox { Height = 35, ToolTip = "Search Modrinth mods" };
            _modrinthModQuery.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthMods();
            };
            Grid modQueryWrap = WrapWithPlaceholder(_modrinthModQuery, "Search Modrinth mods (e.g. sodium, create, distant horizons)...");
            Grid.SetColumn(modQueryWrap, 0);
            sg.Children.Add(modQueryWrap);

            _modrinthLoaderCombo = new ComboBox { Height = 35, ToolTip = "Mod loader" };
            _modrinthLoaderCombo.Items.Add("neoforge");
            _modrinthLoaderCombo.Items.Add("fabric");
            _modrinthLoaderCombo.Items.Add("forge");
            _modrinthLoaderCombo.Items.Add("quilt");
            _modrinthLoaderCombo.Items.Add("any");
            SelectComboString(_modrinthLoaderCombo, _settings.DefaultLoader, "neoforge");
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
                ToolTip = "Minecraft version (e.g. 1.21.1 or any)"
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

            _modrinthModStatus = new TextBlock
            {
                Text = "Search Modrinth for mods. Set MC Version to \"any\" if a version has no exact matches yet.",
                FontSize = 11.5,
                Margin = new Thickness(4, 0, 0, 8)
            };
            ThemeResources.BindFg(_modrinthModStatus, "WmMuted");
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
            Grid root = new Grid { Margin = new Thickness(28, 22, 28, 18) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            StackPanel header = new StackPanel();
            header.Children.Add(CreatePageHeader("Packs & Shaders", "Install and manage resource packs and Iris shader packs."));
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            Grid bar = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border typeToggle = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(3)
            };
            ThemeResources.BindBg(typeToggle, "WmSurface");
            ThemeResources.BindBorder(typeToggle, "WmBorder");

            StackPanel typeStack = new StackPanel { Orientation = Orientation.Horizontal };
            _packsTypeResourceBtn = CreatePillToggle("Resource Packs", out _packsTypeResourceText, delegate
            {
                _activePackSubfolder = "resourcepacks";
                UpdatePackTypeToggleVisuals();
                RefreshInstalledPacks();
                if (_packsShowBrowser) SearchModrinthPacks();
            });
            _packsTypeShaderBtn = CreatePillToggle("Shader Packs", out _packsTypeShaderText, delegate
            {
                _activePackSubfolder = "shaderpacks";
                UpdatePackTypeToggleVisuals();
                RefreshInstalledPacks();
                if (_packsShowBrowser) SearchModrinthPacks();
            });
            typeStack.Children.Add(_packsTypeResourceBtn);
            typeStack.Children.Add(_packsTypeShaderBtn);
            typeToggle.Child = typeStack;
            Grid.SetColumn(typeToggle, 0);
            bar.Children.Add(typeToggle);

            Border subToggle = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(3)
            };
            ThemeResources.BindBg(subToggle, "WmSurface");
            ThemeResources.BindBorder(subToggle, "WmBorder");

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
                if (_packsBrowserLoadedKey != _activePackSubfolder) SearchModrinthPacks();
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
            refreshBtn.Click += delegate { RefreshInstalledPacks(); PopulateShaderCombo(); SetStatus("Pack list refreshed.", ThemeColors.PrimaryHex); };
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

            _packsSummaryBadge = new TextBlock { FontSize = 12 };
            ThemeResources.BindFg(_packsSummaryBadge, "WmMuted");
            Grid.SetColumn(_packsSummaryBadge, 0);
            infoRow.Children.Add(_packsSummaryBadge);

            _packsFolderLabel = new TextBlock
            {
                FontSize = 11.5,
                HorizontalAlignment = HorizontalAlignment.Right,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(_packsFolderLabel, "WmSubtle");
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

            _modrinthPackQuery = new TextBox { Height = 35 };
            _modrinthPackQuery.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Key == Key.Enter) SearchModrinthPacks();
            };
            Grid packQueryWrap = WrapWithPlaceholder(_modrinthPackQuery, "Search Modrinth packs or shaders...");
            Grid.SetColumn(packQueryWrap, 0);
            sg.Children.Add(packQueryWrap);

            _modrinthPackMcVerBox = new TextBox { Height = 35, Text = "any" };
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
                Margin = new Thickness(4, 0, 0, 8)
            };
            ThemeResources.BindFg(_modrinthPackStatus, "WmMuted");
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
        // CUSTOMIZE & SETTINGS TAB
        // ============================================================
        private FrameworkElement BuildSettingsView()
        {
            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            StackPanel content = new StackPanel { Margin = new Thickness(28, 22, 28, 28) };
            content.Children.Add(CreatePageHeader("Customize & Settings", "Personalize themes, Spawn artwork backdrops, UI density, and runtime paths."));

            // 1. Appearance, Theme & Behavior Studio Card
            Border themeCard = CreateCard(new Thickness(20, 18, 20, 18));
            themeCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ts = new StackPanel();
            ts.Children.Add(CreateCardHeading("Appearance & Theme Studio (Live Preview)"));

            ts.Children.Add(CreateFieldLabel("Color Theme Preset"));
            System.Windows.Controls.Primitives.UniformGrid presetGrid = new System.Windows.Controls.Primitives.UniformGrid { Columns = 5, Margin = new Thickness(0, 0, 0, 14) };
            List<ThemePalette> presets = ThemeResources.GetPresets();
            for (int i = 0; i < presets.Count; i++)
            {
                ThemePalette tp = presets[i];
                Border pCard = new Border
                {
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 9, 10, 9),
                    Margin = new Thickness(0, 0, i == presets.Count - 1 ? 0 : 8, 0),
                    BorderThickness = new Thickness(1.5),
                    Cursor = Cursors.Hand
                };
                ThemeResources.BindBg(pCard, "WmElevated");
                ThemeResources.BindBorder(pCard, "WmBorder");

                StackPanel pStack = new StackPanel();
                StackPanel swRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
                swRow.Children.Add(new Border
                {
                    Width = 16,
                    Height = 16,
                    CornerRadius = new CornerRadius(8),
                    Background = ThemeColors.Brush(tp.Primary),
                    Margin = new Thickness(0, 0, 6, 0)
                });
                swRow.Children.Add(new Border
                {
                    Width = 16,
                    Height = 16,
                    CornerRadius = new CornerRadius(4),
                    Background = ThemeColors.Brush(tp.Surface),
                    BorderBrush = ThemeColors.Brush(tp.BorderHover),
                    BorderThickness = new Thickness(1)
                });
                pStack.Children.Add(swRow);

                TextBlock pName = new TextBlock { Text = tp.DisplayName, FontSize = 12, FontWeight = FontWeights.SemiBold };
                ThemeResources.BindFg(pName, "WmText");
                TextBlock pSub = new TextBlock
                {
                    Text = tp.Subtitle,
                    FontSize = 10.5,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 1, 0, 0)
                };
                ThemeResources.BindFg(pSub, "WmMuted");
                pStack.Children.Add(pName);
                pStack.Children.Add(pSub);
                pCard.Child = pStack;

                string capturedId = tp.Id;
                pCard.MouseLeftButtonUp += delegate
                {
                    _settings.ThemePreset = capturedId;
                    _settings.CustomAccentHex = "";
                    if (_settingsCustomAccentBox != null) _settingsCustomAccentBox.Text = "";
                    ApplyThemeAndVisualCustomizationLive();
                    SaveSettingsSilent();
                };
                _settingsThemeCards[tp.Id] = pCard;
                presetGrid.Children.Add(pCard);
            }
            ts.Children.Add(presetGrid);

            // Custom Accent + Backdrop Mode + Opacity row
            Grid visualRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            visualRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            visualRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            visualRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });
            visualRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            visualRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });

            StackPanel accentCol = new StackPanel();
            accentCol.Children.Add(CreateFieldLabel("Custom Accent Override (#RRGGBB)"));
            Grid accRow = new Grid();
            accRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            accRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _settingsCustomAccentBox = new TextBox { Height = 36, FontFamily = new FontFamily("Consolas") };
            Grid accWrap = WrapWithPlaceholder(_settingsCustomAccentBox, "#34D399 (optional)");
            Grid.SetColumn(accWrap, 0);
            accRow.Children.Add(accWrap);
            Button applyAccBtn = CreateSecondaryButton("Apply");
            applyAccBtn.Height = 36;
            applyAccBtn.Margin = new Thickness(6, 0, 0, 0);
            applyAccBtn.Click += delegate
            {
                string rawHex = _settingsCustomAccentBox.Text.Trim();
                if (string.IsNullOrEmpty(rawHex))
                {
                    _settings.CustomAccentHex = "";
                    ApplyThemeAndVisualCustomizationLive();
                    SaveSettingsSilent();
                    SetStatus("Cleared custom accent override.", ThemeColors.PrimaryHex);
                }
                else if (SettingsService.IsValidHexColor(rawHex))
                {
                    _settings.CustomAccentHex = rawHex.ToUpperInvariant();
                    ApplyThemeAndVisualCustomizationLive();
                    SaveSettingsSilent();
                    SetStatus("Applied custom accent color " + _settings.CustomAccentHex + ".", ThemeColors.PrimaryHex);
                }
                else
                {
                    ShowWarn("Enter a 6-digit hex color like #34D399 or leave blank to use the theme preset.");
                }
            };
            Grid.SetColumn(applyAccBtn, 1);
            accRow.Children.Add(applyAccBtn);
            accentCol.Children.Add(accRow);
            Grid.SetColumn(accentCol, 0);
            visualRow.Children.Add(accentCol);

            StackPanel bgCol = new StackPanel();
            bgCol.Children.Add(CreateFieldLabel("Play Tab Backdrop Artwork"));
            _settingsBackdropCombo = new ComboBox { Height = 36 };
            _settingsBackdropCombo.Items.Add("Spawn Citadel & SE Hangar");
            _settingsBackdropCombo.Items.Add("Sovereign Sky-Docks at Aurora");
            _settingsBackdropCombo.Items.Add("Snowy Alpine Forest");
            _settingsBackdropCombo.Items.Add("Solid Minimal (No Image)");
            _settingsBackdropCombo.Items.Add("Custom Image File...");
            _settingsBackdropCombo.SelectionChanged += OnBackdropModeComboChanged;
            bgCol.Children.Add(_settingsBackdropCombo);
            Grid.SetColumn(bgCol, 2);
            visualRow.Children.Add(bgCol);

            StackPanel opCol = new StackPanel();
            Grid opHead = new Grid();
            opHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            opHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock opLbl = CreateFieldLabel("Backdrop Intensity");
            Grid.SetColumn(opLbl, 0);
            opHead.Children.Add(opLbl);
            _settingsBackdropOpacityVal = new TextBlock { FontSize = 12, FontWeight = FontWeights.Bold };
            ThemeResources.BindFg(_settingsBackdropOpacityVal, "WmPrimary");
            Grid.SetColumn(_settingsBackdropOpacityVal, 1);
            opHead.Children.Add(_settingsBackdropOpacityVal);
            opCol.Children.Add(opHead);

            _settingsBackdropOpacitySlider = new Slider
            {
                Minimum = 0,
                Maximum = 65,
                TickFrequency = 5,
                IsSnapToTickEnabled = false,
                Margin = new Thickness(0, 6, 0, 0)
            };
            _settingsBackdropOpacitySlider.ValueChanged += delegate
            {
                if (_syncingControls) return;
                _settings.BackdropOpacity = (int)Math.Round(_settingsBackdropOpacitySlider.Value);
                if (_settingsBackdropOpacityVal != null) _settingsBackdropOpacityVal.Text = _settings.BackdropOpacity + "%";
                ApplyThemeAndVisualCustomizationLive();
                SaveSettingsSilent();
            };
            opCol.Children.Add(_settingsBackdropOpacitySlider);
            Grid.SetColumn(opCol, 4);
            visualRow.Children.Add(opCol);

            ts.Children.Add(visualRow);

            // Custom backdrop file picker row (shown only when "Custom Image File..." is selected)
            _settingsCustomBackdropRow = new StackPanel { Margin = new Thickness(0, 0, 0, 12), Visibility = Visibility.Collapsed };
            _settingsCustomBackdropRow.Children.Add(CreateFieldLabel("Custom Backdrop Image Path (.jpg / .png)"));
            Grid cbGrid = new Grid();
            cbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _settingsCustomBackdropBox = new TextBox { Height = 35 };
            Grid.SetColumn(_settingsCustomBackdropBox, 0);
            cbGrid.Children.Add(_settingsCustomBackdropBox);
            Button browseBgBtn = CreateSecondaryButton("Browse Image...");
            browseBgBtn.Height = 35;
            browseBgBtn.Margin = new Thickness(8, 0, 0, 0);
            browseBgBtn.Click += delegate
            {
                Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
                dlg.Title = "Select Custom Backdrop Image";
                dlg.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All Files (*.*)|*.*";
                if (dlg.ShowDialog(this) == true)
                {
                    _settingsCustomBackdropBox.Text = dlg.FileName;
                    _settings.CustomBackdropPath = dlg.FileName;
                    _settings.BackdropMode = "custom";
                    ApplyThemeAndVisualCustomizationLive();
                    SaveSettingsSilent();
                }
            };
            Grid.SetColumn(browseBgBtn, 1);
            cbGrid.Children.Add(browseBgBtn);
            _settingsCustomBackdropRow.Children.Add(cbGrid);
            ts.Children.Add(_settingsCustomBackdropRow);

            // UI Scale + On-Launch Action + Toggles
            Grid behaviorGrid = new Grid();
            behaviorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            behaviorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            behaviorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            behaviorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(18) });
            behaviorGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });

            StackPanel scaleCol = new StackPanel();
            scaleCol.Children.Add(CreateFieldLabel("UI Scale & Density"));
            _settingsUiScaleCombo = new ComboBox { Height = 36 };
            _settingsUiScaleCombo.Items.Add("90% (Compact)");
            _settingsUiScaleCombo.Items.Add("100% (Default)");
            _settingsUiScaleCombo.Items.Add("110% (Comfortable)");
            _settingsUiScaleCombo.SelectionChanged += delegate
            {
                if (_syncingControls) return;
                int idx = _settingsUiScaleCombo.SelectedIndex;
                _settings.UiScalePercent = (idx == 0) ? 90 : (idx == 2 ? 110 : 100);
                ApplyThemeAndVisualCustomizationLive();
                SaveSettingsSilent();
            };
            scaleCol.Children.Add(_settingsUiScaleCombo);
            Grid.SetColumn(scaleCol, 0);
            behaviorGrid.Children.Add(scaleCol);

            StackPanel launchActCol = new StackPanel();
            launchActCol.Children.Add(CreateFieldLabel("When Minecraft Launches"));
            _settingsLaunchActionCombo = new ComboBox { Height = 36 };
            _settingsLaunchActionCombo.Items.Add("Keep Launcher Open");
            _settingsLaunchActionCombo.Items.Add("Minimize Launcher");
            _settingsLaunchActionCombo.Items.Add("Close Launcher");
            _settingsLaunchActionCombo.SelectionChanged += delegate
            {
                if (_syncingControls) return;
                int idx = _settingsLaunchActionCombo.SelectedIndex;
                _settings.LaunchBehavior = (idx == 1) ? "minimize" : (idx == 2 ? "close" : "keep");
                SaveSettingsSilent();
            };
            launchActCol.Children.Add(_settingsLaunchActionCombo);
            Grid.SetColumn(launchActCol, 2);
            behaviorGrid.Children.Add(launchActCol);

            StackPanel checksCol = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            _settingsCompactSidebarCheck = new CheckBox
            {
                Content = "Compact icon-only sidebar rail",
                FontSize = 12.2,
                Margin = new Thickness(0, 0, 0, 8)
            };
            _settingsCompactSidebarCheck.Checked += delegate
            {
                if (_syncingControls) return;
                _settings.CompactSidebar = true;
                ApplySidebarCompactState();
                SaveSettingsSilent();
            };
            _settingsCompactSidebarCheck.Unchecked += delegate
            {
                if (_syncingControls) return;
                _settings.CompactSidebar = false;
                ApplySidebarCompactState();
                SaveSettingsSilent();
            };
            checksCol.Children.Add(_settingsCompactSidebarCheck);

            _settingsAutoPingCheck = new CheckBox
            {
                Content = "Auto-refresh live server telemetry (20s)",
                FontSize = 12.2
            };
            _settingsAutoPingCheck.Checked += delegate
            {
                if (_syncingControls) return;
                _settings.AutoPingServer = true;
                if (_telemetryTimer != null) _telemetryTimer.Start();
                SaveSettingsSilent();
            };
            _settingsAutoPingCheck.Unchecked += delegate
            {
                if (_syncingControls) return;
                _settings.AutoPingServer = false;
                if (_telemetryTimer != null) _telemetryTimer.Stop();
                SaveSettingsSilent();
            };
            checksCol.Children.Add(_settingsAutoPingCheck);
            Grid.SetColumn(checksCol, 4);
            behaviorGrid.Children.Add(checksCol);

            ts.Children.Add(behaviorGrid);
            themeCard.Child = ts;
            content.Children.Add(themeCard);

            // 2. Server Settings Card
            Border serverCard = CreateCard(new Thickness(20, 18, 20, 18));
            serverCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ss = new StackPanel();
            ss.Children.Add(CreateCardHeading("Server Connection"));

            Grid srvGrid = new Grid();
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            srvGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });

            StackPanel hostCol = new StackPanel();
            hostCol.Children.Add(CreateFieldLabel("Server Host (e.g. play.watermelonia.org or test.watermelonia.org)"));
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

            // 3. Paths Card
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

            // 4. Java & Memory Card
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
            _settingsRamValue = new TextBlock { FontSize = 13, FontWeight = FontWeights.Bold };
            ThemeResources.BindFg(_settingsRamValue, "WmPrimary");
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
                Height = 76,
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

            // 5. Modrinth & Pack Sync Defaults Card
            Border modrinthCard = CreateCard(new Thickness(20, 18, 20, 18));
            modrinthCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ms = new StackPanel();
            ms.Children.Add(CreateCardHeading("Modpack & Modrinth Defaults"));

            Grid mGrid = new Grid();
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            mGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel lCol = new StackPanel();
            lCol.Children.Add(CreateFieldLabel("Default Mod Loader"));
            _settingsLoaderCombo = new ComboBox { Height = 36 };
            _settingsLoaderCombo.Items.Add("neoforge");
            _settingsLoaderCombo.Items.Add("fabric");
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
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(11, 0, 11, 0)
            };
            ThemeResources.BindBg(lockedPackUrlBox, "WmInput");
            ThemeResources.BindBorder(lockedPackUrlBox, "WmBorder");

            Grid lockedPackUrlGrid = new Grid();
            lockedPackUrlGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            lockedPackUrlGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            TextBlock lockedPackUrlText = new TextBlock
            {
                Text = SettingsService.DefaultPackManifestUrl,
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(lockedPackUrlText, "WmMuted");
            Grid.SetColumn(lockedPackUrlText, 0);
            lockedPackUrlGrid.Children.Add(lockedPackUrlText);
            Border lockedOfficialTag = CreateSmallTag("OFFICIAL", "WmPrimarySubtle", "WmPrimary", true);
            Grid.SetColumn(lockedOfficialTag, 1);
            lockedPackUrlGrid.Children.Add(lockedOfficialTag);
            lockedPackUrlBox.Child = lockedPackUrlGrid;
            packUrlWrap.Children.Add(lockedPackUrlBox);
#endif
            ms.Children.Add(packUrlWrap);

            _settingsAutoSyncPackCheck = new CheckBox
            {
                Content = "Auto-sync Watermelonia Pack, client UI bundle & shaders on launch",
                IsChecked = _settings.AutoSyncPack,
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

            // 6. About Card
            Border aboutCard = CreateCard(new Thickness(20, 16, 20, 16));
            aboutCard.Margin = new Thickness(0, 0, 0, 18);
            StackPanel ab = new StackPanel();
            ab.Children.Add(CreateCardHeading("About"));

            StackPanel verRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            TextBlock appTitleTb = new TextBlock
            {
                Text = SettingsService.AppDisplayTitle,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(appTitleTb, "WmText");
            verRow.Children.Add(appTitleTb);
#if ADMIN_EDITION
            verRow.Children.Add(CreateSmallTag("ADMIN", "WmWarningSubtle", "WmWarning", true));
#elif STORE_EDITION
            verRow.Children.Add(CreateSmallTag("MICROSOFT STORE", "WmPrimarySubtle", "WmPrimary", true));
#else
            verRow.Children.Add(CreateSmallTag("PLAYER", "WmPrimarySubtle", "WmPrimary", true));
#endif
            ab.Children.Add(verRow);

            TextBlock aboutDesc = new TextBlock
            {
#if ADMIN_EDITION
                Text = "Server-owner build with Watermelonia Pack manifest authoring, live 3D BlueMap radar, and theme customization.",
#elif STORE_EDITION
                Text = "Microsoft Store MSIX edition. Launcher updates are delivered automatically via Microsoft Store while modpack assets sync directly from watermelonia.org.",
#else
                Text = "Official Watermelonia SMP client launcher with automatic modpack & shader sync, live 3D Spawn radar, and custom themes.",
#endif
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            };
            ThemeResources.BindFg(aboutDesc, "WmMuted");
            ab.Children.Add(aboutDesc);
            aboutCard.Child = ab;
            content.Children.Add(aboutCard);

            // Save button row
            Grid saveRow = new Grid();
            saveRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            saveRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock cfgPathNote = new TextBlock
            {
                Text = "Settings stored in: " + SettingsService.SettingsFilePath,
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 0, 12, 0)
            };
            ThemeResources.BindFg(cfgPathNote, "WmSubtle");
            Grid.SetColumn(cfgPathNote, 0);
            saveRow.Children.Add(cfgPathNote);

            Button saveBtn = CreatePrimaryButton("Save All Settings");
            saveBtn.Padding = new Thickness(24, 10, 24, 10);
            saveBtn.Click += OnSaveSettingsClick;
            Grid.SetColumn(saveBtn, 1);
            saveRow.Children.Add(saveBtn);

            content.Children.Add(saveRow);
            scroll.Content = content;
            return scroll;
        }

        private void OnBackdropModeComboChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_syncingControls || _settingsBackdropCombo == null) return;
            int idx = _settingsBackdropCombo.SelectedIndex;
            string mode = "spawn";
            if (idx == 1) mode = "tower";
            else if (idx == 2) mode = "alpine";
            else if (idx == 3) mode = "none";
            else if (idx == 4) mode = "custom";

            _settings.BackdropMode = mode;
            if (_settingsCustomBackdropRow != null)
            {
                _settingsCustomBackdropRow.Visibility = (mode == "custom") ? Visibility.Visible : Visibility.Collapsed;
            }
            ApplyThemeAndVisualCustomizationLive();
            SaveSettingsSilent();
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
            PopulateShaderCombo();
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
                _playRamFlagsPreview.Text = string.Format("JVM memory args: -Xms{0}G -Xmx{1}G  +  G1GC low-pause flags", minGb, gb);
            }
            if (_instancePathHint != null)
            {
                _instancePathHint.Text = "Instance directory: " + GetActiveInstanceDir();
            }
            if (_applyRamBtn != null)
            {
                ProfileEntry p = GetSelectedProfile();
                _applyRamBtn.IsEnabled = (p != null && p.IsOfficialProfile);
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
                SelectComboString(_settingsLoaderCombo, _settings.DefaultLoader, "neoforge");
                _settingsMcVerBox.Text = _settings.DefaultMcVersion;
                if (_settingsAutoSyncPackCheck != null) _settingsAutoSyncPackCheck.IsChecked = _settings.AutoSyncPack;

                if (_settingsCustomAccentBox != null) _settingsCustomAccentBox.Text = _settings.CustomAccentHex;
                if (_settingsBackdropCombo != null)
                {
                    int bgIdx = 0;
                    if (_settings.BackdropMode == "tower") bgIdx = 1;
                    else if (_settings.BackdropMode == "alpine") bgIdx = 2;
                    else if (_settings.BackdropMode == "none") bgIdx = 3;
                    else if (_settings.BackdropMode == "custom") bgIdx = 4;
                    _settingsBackdropCombo.SelectedIndex = bgIdx;
                }
                if (_settingsCustomBackdropRow != null)
                {
                    _settingsCustomBackdropRow.Visibility = (_settings.BackdropMode == "custom") ? Visibility.Visible : Visibility.Collapsed;
                }
                if (_settingsCustomBackdropBox != null) _settingsCustomBackdropBox.Text = _settings.CustomBackdropPath;
                if (_settingsBackdropOpacitySlider != null) _settingsBackdropOpacitySlider.Value = _settings.BackdropOpacity;
                if (_settingsBackdropOpacityVal != null) _settingsBackdropOpacityVal.Text = _settings.BackdropOpacity + "%";

                if (_settingsUiScaleCombo != null)
                {
                    _settingsUiScaleCombo.SelectedIndex = (_settings.UiScalePercent == 90) ? 0 : (_settings.UiScalePercent == 110 ? 2 : 1);
                }
                if (_settingsLaunchActionCombo != null)
                {
                    _settingsLaunchActionCombo.SelectedIndex = (_settings.LaunchBehavior == "minimize") ? 1 : (_settings.LaunchBehavior == "close" ? 2 : 0);
                }
                if (_settingsCompactSidebarCheck != null) _settingsCompactSidebarCheck.IsChecked = _settings.CompactSidebar;
                if (_settingsAutoPingCheck != null) _settingsAutoPingCheck.IsChecked = _settings.AutoPingServer;

#if ADMIN_EDITION
                if (_settingsPackUrlBox != null) _settingsPackUrlBox.Text = _settings.PackManifestUrl;
                if (_packSourceBox != null) _packSourceBox.Text = _settings.PackManifestUrl;
#else
                if (_packSourceReadOnlyText != null) _packSourceReadOnlyText.Text = SettingsService.DefaultPackManifestUrl;
#endif
                if (_serverTitleLabel != null) _serverTitleLabel.Text = GetFriendlyServerName();
                if (_serverAddressTitle != null) _serverAddressTitle.Text = FormatServerAddress() + "  ·  Sovereign Network";
                if (_miniServerHost != null) _miniServerHost.Text = _settings.ServerHost;
                if (_statusBarRightHost != null) _statusBarRightHost.Text = FormatServerAddress();
                UpdateServerPresetPillVisuals();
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

            string customHex = _settingsCustomAccentBox == null ? "" : _settingsCustomAccentBox.Text.Trim();
            if (!string.IsNullOrEmpty(customHex) && !SettingsService.IsValidHexColor(customHex))
            {
                ShowWarn("Custom Accent Hex must be in #RRGGBB format (e.g. #34D399) or blank.");
                return;
            }

            _settings.ServerHost = string.IsNullOrEmpty(_settingsHostBox.Text.Trim()) ? "play.watermelonia.org" : _settingsHostBox.Text.Trim();
            _settings.ServerPort = port;
            _settings.ActiveInstanceDir = string.IsNullOrEmpty(_settingsInstanceBox.Text.Trim()) ? SettingsService.GetDefaultMinecraftDir() : _settingsInstanceBox.Text.Trim();
            _settings.MinecraftExePath = _settingsExeBox.Text.Trim();
            _settings.RamGb = Math.Max(2, Math.Min(16, (int)Math.Round(_settingsRamSlider.Value)));
            _settings.JvmFlags = string.IsNullOrEmpty(_settingsJvmBox.Text.Trim()) ? SettingsService.RecommendedG1GcFlags : _settingsJvmBox.Text.Trim();
            _settings.DefaultLoader = _settingsLoaderCombo.SelectedItem != null ? _settingsLoaderCombo.SelectedItem.ToString() : "neoforge";
            _settings.DefaultMcVersion = string.IsNullOrEmpty(_settingsMcVerBox.Text.Trim()) ? "any" : _settingsMcVerBox.Text.Trim();
            _settings.CustomAccentHex = string.IsNullOrEmpty(customHex) ? "" : customHex.ToUpperInvariant();
            if (_settingsCustomBackdropBox != null) _settings.CustomBackdropPath = _settingsCustomBackdropBox.Text.Trim();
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
                if (_serverTitleLabel != null) _serverTitleLabel.Text = GetFriendlyServerName();
                if (_serverAddressTitle != null) _serverAddressTitle.Text = FormatServerAddress() + "  ·  Sovereign Network";
                if (_miniServerHost != null) _miniServerHost.Text = _settings.ServerHost;
                if (_statusBarRightHost != null) _statusBarRightHost.Text = FormatServerAddress();
                SelectComboString(_modrinthLoaderCombo, _settings.DefaultLoader, "neoforge");
                _modrinthMcVerBox.Text = _settings.DefaultMcVersion;
#if ADMIN_EDITION
                if (_packSourceBox != null) _packSourceBox.Text = _settings.PackManifestUrl;
#endif
                ApplyThemeAndVisualCustomizationLive();
                UpdateInstanceHintAndRamPreview();
                PopulateShaderCombo();
                RefreshInstanceCounts();
                SetStatus("All settings saved cleanly.", ThemeColors.PrimaryHex);
                RefreshServerPing(false);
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
                // Avoid annoying popups during live slider adjustments.
            }
        }

        private void TryApplyRamQuietlyToSelectedProfile(bool reportStatus)
        {
            ProfileEntry p = GetSelectedProfile();
            if (p == null || !p.IsOfficialProfile) return;
            try
            {
                string backupPath;
                ProfileService.ApplyRamToOfficialProfile(p, _settings.RamGb, _settings.JvmFlags, out backupPath);
                if (reportStatus)
                {
                    SetStatus("Saved " + _settings.RamGb + " GB RAM & G1GC flags to profile \"" + p.Name + "\".", ThemeColors.PrimaryHex);
                }
            }
            catch (Exception ex)
            {
                if (reportStatus)
                {
                    ShowError("Could not update launcher_profiles.json:\n" + ex.Message);
                }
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
            SaveSettingsSilent();
            TryApplyRamQuietlyToSelectedProfile(true);
        }

#if !STORE_EDITION
        private Border BuildUpdateBanner()
        {
            Border banner = new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(20, 9, 20, 9),
                Visibility = Visibility.Collapsed
            };
            ThemeResources.BindBg(banner, "WmPrimarySubtle");
            ThemeResources.BindBorder(banner, "WmPrimary");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            _updateBannerTitle = new TextBlock
            {
                Text = "Launcher update available",
                FontSize = 12.8,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(_updateBannerTitle, "WmText");

            _updateBannerNotes = new TextBlock
            {
                Text = "",
                FontSize = 11.2,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Visibility = Visibility.Collapsed
            };
            ThemeResources.BindFg(_updateBannerNotes, "WmMuted");

            meta.Children.Add(_updateBannerTitle);
            meta.Children.Add(_updateBannerNotes);
            Grid.SetColumn(meta, 0);
            g.Children.Add(meta);

            _updateNowBtn = CreatePrimaryButton("Update");
            _updateNowBtn.Padding = new Thickness(15, 6, 15, 6);
            _updateNowBtn.FontSize = 12;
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
                        _updateBannerTitle.Text = "Watermelonia Launcher v" + info.Version + " (" + SettingsService.EditionName + ") is available";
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
                        SetStatus("Launcher update v" + info.Version + " ready in top banner.", ThemeColors.PrimaryHex);
                    });
                }
                catch
                {
                    // Fail silently when offline.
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
#endif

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
                            SetPlayPackStatus("Watermelonia Pack v" + manifest.Version + " (" + manifest.Mods.Count + " mods) up to date", ThemeColors.PrimaryHex);
                            if (_packQuickMetricValue != null)
                            {
                                _packQuickMetricValue.Text = "Pack v" + manifest.Version + " · NeoForge " + NeoForgeBootstrap.NEOFORGE_VERSION;
                            }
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
                        if (_packQuickMetricValue != null)
                        {
                            _packQuickMetricValue.Text = "Pack v" + report.ManifestVersion + " · NeoForge " + NeoForgeBootstrap.NEOFORGE_VERSION;
                        }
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

            // Quietly ensure RAM & JVM flags are saved onto the selected official profile before launching
            TryApplyRamQuietlyToSelectedProfile(false);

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
            _launchBtn.Content = "Syncing Watermelonia...";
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

                        ExtrasSync.SyncRecommendedPacksAndDefaults(instanceDir, delegate(string progress)
                        {
                            RunOnUi(delegate
                            {
                                SetPlayPackStatus(progress, ThemeColors.WarningHex);
                                SetStatus(progress, ThemeColors.WarningHex);
                            });
                        });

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
                        _launchBtn.Content = "Launch Watermelonia";
                        _modsLoadedOnce = false;
                        _packsLoadedOnce = false;
                        _countsLoadedOnce = true;
                        RefreshInstanceCounts();
                        PopulateShaderCombo();
                        RefreshPackSyncLocalState();
                        TryApplyRamQuietlyToSelectedProfile(false);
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
                    ShowWarn("Minecraft Launcher executable was not found:\n" + exe + "\n\nUpdate the path in Customize & Settings.");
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
                SetStatus("Launched Minecraft Launcher (" + _settings.RamGb + " GB allocated).", ThemeColors.PrimaryHex);

                if (string.Equals(_settings.LaunchBehavior, "minimize", StringComparison.OrdinalIgnoreCase))
                {
                    WindowState = WindowState.Minimized;
                }
                else if (string.Equals(_settings.LaunchBehavior, "close", StringComparison.OrdinalIgnoreCase))
                {
                    Close();
                }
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
        // SERVER PING, SPARKLINE & LIVE ENTITY RADAR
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
            catch (InvalidOperationException) { }
            catch (TaskCanceledException) { }
        }

        private void RefreshServerPing(bool isBackgroundTick)
        {
            if (System.Threading.Interlocked.CompareExchange(ref _pingInFlight, 1, 0) != 0)
            {
                return;
            }

            string host = _settings.ServerHost;
            int port = _settings.ServerPort;
            bool fetchBlueMapLive = string.Equals(host, "play.watermelonia.org", StringComparison.OrdinalIgnoreCase);

            if (!isBackgroundTick)
            {
                if (_refreshPingBtn != null) _refreshPingBtn.IsEnabled = false;
                ThemeResources.BindBg(_statusBadge, "WmWarningSubtle");
                ThemeResources.BindBorder(_statusBadge, "WmWarning");
                _statusBadgeText.Text = "CHECKING...";
                ThemeResources.BindFg(_statusBadgeText, "WmWarning");
                _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.WarningHex);
            }

            Task.Run(delegate
            {
                ServerPingResult res = null;
                List<LiveMapPlayer> mapPlayers = null;
                try
                {
                    res = MinecraftPingClient.Ping(host, port, 4500);
                    if (fetchBlueMapLive)
                    {
                        mapPlayers = WorldMapService.FetchLivePlayers();
                    }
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
                    if (_refreshPingBtn != null) _refreshPingBtn.IsEnabled = true;
                    _lastPingResult = res;
                    _liveMapPlayers = fetchBlueMapLive && mapPlayers != null ? mapPlayers : new List<LiveMapPlayer>();
                    ApplyPingResult(res, isBackgroundTick);
                    RenderPlayLiveRosterStrip();
                    RenderWorldLivePlayersSidebar();
                    if (_activeTab == "world")
                    {
                        RenderWorldMapOverlays();
                    }
                });
            });
        }

        private void ApplyPingBadgeColors(bool online)
        {
            if (_statusBadge == null) return;
            if (online)
            {
                ThemeResources.BindBg(_statusBadge, "WmPrimarySubtle");
                ThemeResources.BindBorder(_statusBadge, "WmPrimary");
                ThemeResources.BindFg(_statusBadgeText, "WmPrimary");
                if (_miniStatusDot != null) _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.PrimaryHex);
            }
            else
            {
                ThemeResources.BindBg(_statusBadge, "WmAccentSubtle");
                ThemeResources.BindBorder(_statusBadge, "WmAccent");
                ThemeResources.BindFg(_statusBadgeText, "WmAccent");
                if (_miniStatusDot != null) _miniStatusDot.Background = ThemeColors.Brush(ThemeColors.AccentHex);
            }
        }

        private void ApplyPingResult(ServerPingResult res, bool isBackgroundTick)
        {
            _pingHistoryMs.Add(res.Online ? Math.Max(1, res.LatencyMs) : 0);
            while (_pingHistoryMs.Count > 24)
            {
                _pingHistoryMs.RemoveAt(0);
            }
            RenderSparkline();

            if (res.Online)
            {
                _statusBadgeText.Text = "ONLINE";
                ApplyPingBadgeColors(true);

                _playersValue.Text = string.Format("{0} / {1}", res.PlayersOnline, res.PlayersMax);
                _latencyValue.Text = string.Format("{0} ms", res.LatencyMs);
                _versionValue.Text = string.IsNullOrEmpty(res.VersionName) || res.VersionName == "1.21.1"
                    ? "NeoForge 1.21.1"
                    : res.VersionName;

                ThemeResources.BindFg(_motdBlock, "WmText");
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
                    _motdBlock.Text = "Sovereign Citadel SMP · NeoForge 1.21.1";
                }

                if (!isBackgroundTick)
                {
                    SetStatus(string.Format("Server online · {0}/{1} active · {2} ms RTT", res.PlayersOnline, res.PlayersMax, res.LatencyMs), ThemeColors.PrimaryHex);
                }
            }
            else
            {
                _statusBadgeText.Text = "OFFLINE";
                ApplyPingBadgeColors(false);

                _playersValue.Text = "0 / --";
                _latencyValue.Text = "-- ms";
                _versionValue.Text = "Sleeping / Offline";
                _motdBlock.Inlines.Clear();
                _motdBlock.Text = string.IsNullOrEmpty(res.ErrorMessage) ? "Unable to reach server." : res.ErrorMessage;
                ThemeResources.BindFg(_motdBlock, "WmMuted");

                if (!isBackgroundTick)
                {
                    SetStatus("Server unreachable: " + res.ErrorMessage, ThemeColors.AccentHex);
                }
            }
        }

        // ============================================================
        // MODS LOGIC
        // ============================================================
        private void UpdateModsSubView()
        {
            if (_modsSubInstalledBtn == null) return;
            StylePill(_modsSubInstalledBtn, _modsSubInstalledText, !_modsShowBrowser);
            StylePill(_modsSubBrowseBtn, _modsSubBrowseText, _modsShowBrowser);
            if (_modsInstalledPane != null) _modsInstalledPane.Visibility = _modsShowBrowser ? Visibility.Collapsed : Visibility.Visible;
            if (_modsBrowsePane != null) _modsBrowsePane.Visibility = _modsShowBrowser ? Visibility.Visible : Visibility.Collapsed;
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
            Border row = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 7)
            };
            ThemeResources.BindBg(row, mod.Enabled ? "WmElevated" : "WmInput");
            ThemeResources.BindBorder(row, "WmBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border dot = new Border
            {
                Width = 9,
                Height = 9,
                CornerRadius = new CornerRadius(4.5),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            ThemeResources.BindBg(dot, mod.Enabled ? "WmPrimary" : "WmSubtle");
            Grid.SetColumn(dot, 0);
            g.Children.Add(dot);

            StackPanel meta = new StackPanel();
            StackPanel titleLine = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock nameTxt = new TextBlock
            {
                Text = mod.DisplayName,
                FontSize = 13.2,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(nameTxt, mod.Enabled ? "WmText" : "WmMuted");
            titleLine.Children.Add(nameTxt);

            if (!string.IsNullOrEmpty(mod.ModVersion))
            {
                titleLine.Children.Add(CreateSmallTag("v" + mod.ModVersion, "WmSurface", "WmMuted", true));
            }
            if (!string.IsNullOrEmpty(mod.ModLoaderHint))
            {
                titleLine.Children.Add(CreateSmallTag(mod.ModLoaderHint, "WmPrimarySubtle", "WmPrimary", true));
            }
            if (!mod.Enabled)
            {
                titleLine.Children.Add(CreateSmallTag("DISABLED", "WmAccentSubtle", "WmAccent", true));
            }
            meta.Children.Add(titleLine);

            TextBlock subTxt = new TextBlock
            {
                Text = string.Format("{0}  ·  {1}", mod.FileName, mod.SizeText),
                FontSize = 11.2,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 2, 12, 0)
            };
            ThemeResources.BindFg(subTxt, "WmSubtle");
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
                if (added > 0) RefreshInstalledMods();
            }
        }

        private void SearchModrinthMods()
        {
            string query = _modrinthModQuery.Text.Trim();
            string loader = _modrinthLoaderCombo.SelectedItem != null ? _modrinthLoaderCombo.SelectedItem.ToString() : "neoforge";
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
            if (_packsTypeResourceBtn == null) return;
            bool isRes = (_activePackSubfolder == "resourcepacks");
            StylePill(_packsTypeResourceBtn, _packsTypeResourceText, isRes);
            StylePill(_packsTypeShaderBtn, _packsTypeShaderText, !isRes);
        }

        private void UpdatePacksSubView()
        {
            if (_packsSubInstalledBtn == null) return;
            StylePill(_packsSubInstalledBtn, _packsSubInstalledText, !_packsShowBrowser);
            StylePill(_packsSubBrowseBtn, _packsSubBrowseText, _packsShowBrowser);
            if (_packsInstalledPane != null) _packsInstalledPane.Visibility = _packsShowBrowser ? Visibility.Collapsed : Visibility.Visible;
            if (_packsBrowsePane != null) _packsBrowsePane.Visibility = _packsShowBrowser ? Visibility.Visible : Visibility.Collapsed;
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
            Border row = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 7)
            };
            ThemeResources.BindBg(row, "WmElevated");
            ThemeResources.BindBorder(row, "WmBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel meta = new StackPanel();
            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            TextBlock pName = new TextBlock
            {
                Text = pack.Name,
                FontSize = 13.2,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(pName, "WmText");
            titleRow.Children.Add(pName);
            titleRow.Children.Add(CreateSmallTag(pack.KindText, "WmPrimarySubtle", "WmPrimary", true));
            meta.Children.Add(titleRow);

            TextBlock pSub = new TextBlock
            {
                Text = string.Format("{0}  ·  Modified {1:yyyy-MM-dd HH:mm}", pack.SizeText, pack.LastModified),
                FontSize = 11.2,
                Margin = new Thickness(0, 2, 10, 0)
            };
            ThemeResources.BindFg(pSub, "WmSubtle");
            meta.Children.Add(pSub);
            Grid.SetColumn(meta, 0);
            g.Children.Add(meta);

            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            PackFileItem captured = pack;

            if (_activePackSubfolder == "shaderpacks" && !pack.IsDirectory)
            {
                Button activateBtn = CreateSecondaryButton("Use Shader");
                activateBtn.Margin = new Thickness(0, 0, 8, 0);
                activateBtn.Click += delegate
                {
                    ExtrasSync.WriteActiveIrisShader(GetActiveInstanceDir(), true, captured.Name);
                    PopulateShaderCombo();
                    SetStatus("Activated shader pack: " + captured.Name, ThemeColors.PrimaryHex);
                };
                actions.Children.Add(activateBtn);
            }

            Button delBtn = CreateDangerButton("Delete");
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
                        PopulateShaderCombo();
                        SetStatus("Deleted " + captured.Name + ".", ThemeColors.AccentHex);
                    }
                    catch (Exception ex)
                    {
                        ShowError("Could not delete item: " + ex.Message);
                    }
                }
            };
            actions.Children.Add(delBtn);

            Grid.SetColumn(actions, 1);
            g.Children.Add(actions);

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
                    PopulateShaderCombo();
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

            StackPanel content = new StackPanel { Margin = new Thickness(28, 22, 28, 26) };
            content.Children.Add(CreatePageHeader(
                "Watermelonia Pack",
#if ADMIN_EDITION
                "Sync the shared Watermelonia modpack into your active instance or export a new manifest."));
#else
                "Sync the official Watermelonia SMP modpack into your active instance."));
#endif

            Border syncCard = CreateCard(new Thickness(20, 18, 20, 18));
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
                Text = _settings.PackManifestUrl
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
            ss.Children.Add(CreateFieldLabel("Official Pack Manifest Source"));

            Grid srcRow = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border readOnlyBox = new Border
            {
                Height = 36,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(12, 0, 12, 0)
            };
            ThemeResources.BindBg(readOnlyBox, "WmInput");
            ThemeResources.BindBorder(readOnlyBox, "WmBorder");

            Grid roGrid = new Grid();
            roGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            roGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _packSourceReadOnlyText = new TextBlock
            {
                Text = SettingsService.DefaultPackManifestUrl,
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(_packSourceReadOnlyText, "WmMuted");
            Grid.SetColumn(_packSourceReadOnlyText, 0);
            roGrid.Children.Add(_packSourceReadOnlyText);

            Border officialBadge = CreateSmallTag("VERIFIED", "WmPrimarySubtle", "WmPrimary", true);
            Grid.SetColumn(officialBadge, 1);
            roGrid.Children.Add(officialBadge);
            readOnlyBox.Child = roGrid;
            Grid.SetColumn(readOnlyBox, 0);
            srcRow.Children.Add(readOnlyBox);

            _packPreviewBtn = CreateSecondaryButton("Refresh");
            _packPreviewBtn.Height = 36;
            _packPreviewBtn.Margin = new Thickness(8, 0, 0, 0);
            _packPreviewBtn.Click += delegate { LoadPackManifestPreview(); };
            Grid.SetColumn(_packPreviewBtn, 1);
            srcRow.Children.Add(_packPreviewBtn);

            _packSyncBtn = CreatePrimaryButton("Sync Official Pack");
            _packSyncBtn.Height = 36;
            _packSyncBtn.Padding = new Thickness(18, 0, 18, 0);
            _packSyncBtn.Margin = new Thickness(8, 0, 0, 0);
            _packSyncBtn.Click += OnSyncPackClick;
            Grid.SetColumn(_packSyncBtn, 2);
            srcRow.Children.Add(_packSyncBtn);
#endif
            ss.Children.Add(srcRow);

            Grid pMetrics = new Grid { Margin = new Thickness(0, 4, 0, 12) };
            pMetrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pMetrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            pMetrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pMetrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            pMetrics.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border mInst = CreateMetricTile("LOCAL PACK STATE", "Not synced", out _packInstalledVerVal);
            Grid.SetColumn(mInst, 0);
            pMetrics.Children.Add(mInst);

            Border mRem = CreateMetricTile("MANIFEST VERSION", "--", out _packManifestVerVal);
            Grid.SetColumn(mRem, 2);
            pMetrics.Children.Add(mRem);

            Border mCnt = CreateMetricTile("PACK MODS", "--", out _packModsCountVal);
            Grid.SetColumn(mCnt, 4);
            pMetrics.Children.Add(mCnt);
            ss.Children.Add(pMetrics);

            _packStatusText = new TextBlock
            {
                Text = "Click Refresh to inspect manifest.",
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            };
            ThemeResources.BindFg(_packStatusText, "WmMuted");
            ss.Children.Add(_packStatusText);

            syncCard.Child = ss;
            content.Children.Add(syncCard);

            // Manifest mod list card
            Border listCard = CreateCard(new Thickness(14));
            listCard.Margin = new Thickness(0, 0, 0, 16);
            StackPanel ls = new StackPanel();
            ls.Children.Add(CreateCardHeading("Pack Contents & Integrity Status"));
            _packModsListPanel = new StackPanel();
            ls.Children.Add(_packModsListPanel);
            listCard.Child = ls;
            content.Children.Add(listCard);

#if ADMIN_EDITION
            Border exportCard = CreateCard(new Thickness(20, 18, 20, 18));
            StackPanel es = new StackPanel();
            es.Children.Add(CreateCardHeading("Authoring: Export Active Instance Mods → Manifest"));

            Grid eRow1 = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.4, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.8, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.8, GridUnitType.Star) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            eRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star) });

            StackPanel ec1 = new StackPanel();
            ec1.Children.Add(CreateFieldLabel("Pack Name"));
            _packExportNameBox = new TextBox { Height = 34, Text = "Watermelonia Modded" };
            ec1.Children.Add(_packExportNameBox);
            Grid.SetColumn(ec1, 0);
            eRow1.Children.Add(ec1);

            StackPanel ec2 = new StackPanel();
            ec2.Children.Add(CreateFieldLabel("Pack Version"));
            _packExportVerBox = new TextBox { Height = 34, Text = "4.0.0" };
            ec2.Children.Add(_packExportVerBox);
            Grid.SetColumn(ec2, 2);
            eRow1.Children.Add(ec2);

            StackPanel ec3 = new StackPanel();
            ec3.Children.Add(CreateFieldLabel("MC Version"));
            _packExportMcBox = new TextBox { Height = 34, Text = "1.21.1" };
            ec3.Children.Add(_packExportMcBox);
            Grid.SetColumn(ec3, 4);
            eRow1.Children.Add(ec3);

            StackPanel ec4 = new StackPanel();
            ec4.Children.Add(CreateFieldLabel("Loader"));
            _packExportLoaderCombo = new ComboBox { Height = 34 };
            _packExportLoaderCombo.Items.Add("neoforge");
            _packExportLoaderCombo.Items.Add("fabric");
            _packExportLoaderCombo.Items.Add("forge");
            _packExportLoaderCombo.Items.Add("quilt");
            SelectComboString(_packExportLoaderCombo, _settings.DefaultLoader, "neoforge");
            ec4.Children.Add(_packExportLoaderCombo);
            Grid.SetColumn(ec4, 6);
            eRow1.Children.Add(ec4);

            es.Children.Add(eRow1);

            StackPanel baseUrlWrap = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            baseUrlWrap.Children.Add(CreateFieldLabel("Fallback Base Download URL (for custom Watermelonia .jar files)"));
            _packExportBaseUrlBox = new TextBox { Height = 34, Text = "https://watermelonia.org/pack/mods" };
            baseUrlWrap.Children.Add(_packExportBaseUrlBox);
            es.Children.Add(baseUrlWrap);

            Grid exportBottom = new Grid();
            exportBottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            exportBottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _packExportLookupCheck = new CheckBox
            {
                Content = "Resolve Modrinth CDN URLs automatically by SHA-1",
                IsChecked = true,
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

        private void OnBrowseManifestFileClick(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Title = "Select Watermelonia Pack Manifest";
            dlg.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            if (Directory.Exists(SettingsService.UserDataDir))
            {
                dlg.InitialDirectory = SettingsService.UserDataDir;
            }
            if (dlg.ShowDialog(this) == true)
            {
                _packSourceBox.Text = dlg.FileName;
                PersistPackSourceFromBox();
                LoadPackManifestPreview();
            }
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
                        SelectComboString(_packExportLoaderCombo, manifest.Loader, "neoforge");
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
                        _packModsListPanel.Children.Add(CreateEmptyState(
                            "Official Watermelonia Pack manifest is currently unavailable.\nCheck your internet connection and click Refresh to try again."));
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

                string tagBgKey = "WmPrimarySubtle";
                string tagFgKey = "WmPrimary";
                if (status == "Missing" || status == "Outdated")
                {
                    tagBgKey = "WmWarningSubtle";
                    tagFgKey = "WmWarning";
                }
                else if (status == "Disabled" || status == "No URL")
                {
                    tagBgKey = "WmAccentSubtle";
                    tagFgKey = "WmAccent";
                }

                Border row = new Border
                {
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(13, 9, 13, 9),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                ThemeResources.BindBg(row, "WmElevated");
                ThemeResources.BindBorder(row, "WmBorder");

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel meta = new StackPanel();
                StackPanel line = new StackPanel { Orientation = Orientation.Horizontal };
                TextBlock mName = new TextBlock
                {
                    Text = mod.Name,
                    FontSize = 12.8,
                    FontWeight = FontWeights.SemiBold
                };
                ThemeResources.BindFg(mName, "WmText");
                line.Children.Add(mName);
                line.Children.Add(CreateSmallTag(mod.Required ? "Required" : "Optional", "WmSurface", "WmMuted", true));
                meta.Children.Add(line);

                TextBlock fn = new TextBlock
                {
                    Text = mod.FileName,
                    FontSize = 11.2,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 2, 10, 0)
                };
                ThemeResources.BindFg(fn, "WmSubtle");
                meta.Children.Add(fn);
                Grid.SetColumn(meta, 0);
                g.Children.Add(meta);

                Border badge = CreateSmallTag(status, tagBgKey, tagFgKey, true);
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
                        RunOnUi(delegate { _packStatusText.Text = progress; });
                    });

                    ExtrasSync.SyncRecommendedPacksAndDefaults(instanceDir, delegate(string progress)
                    {
                        RunOnUi(delegate { _packStatusText.Text = progress; });
                    });

                    RunOnUi(delegate
                    {
                        _packSyncBtn.IsEnabled = true;
                        _packPreviewBtn.IsEnabled = true;
#if ADMIN_EDITION
                        _packSyncBtn.Content = "Sync Pack";
#else
                        _packSyncBtn.Content = "Sync Official Pack";
#endif
                        _modsLoadedOnce = false;
                        _packsLoadedOnce = false;
                        _countsLoadedOnce = true;
                        RefreshPackSyncLocalState();
                        RefreshInstanceCounts();
                        PopulateShaderCombo();
                        LoadPackManifestPreview();

                        string summary = string.Format(
                            "Synced {0} v{1}: {2} installed, {3} updated, {4} up-to-date, {5} removed/disabled, {6} error(s).",
                            report.ManifestName, report.ManifestVersion,
                            report.Downloaded, report.Updated, report.Skipped, report.Disabled, report.Errors.Count);
                        _packStatusText.Text = summary;
                        SetPlayPackStatus("Watermelonia Pack v" + report.ManifestVersion + " up to date", ThemeColors.PrimaryHex);
                        SetStatus(summary, report.Errors.Count == 0 ? ThemeColors.PrimaryHex : ThemeColors.WarningHex);

                        if (report.Errors.Count > 0)
                        {
                            ShowWarn(summary + "\n\nWarnings:\n- " + string.Join("\n- ", report.Errors.ToArray()));
                        }
                    });
                }
                catch (Exception ex)
                {
                    RunOnUi(delegate
                    {
                        _packSyncBtn.IsEnabled = true;
                        _packPreviewBtn.IsEnabled = true;
#if ADMIN_EDITION
                        _packSyncBtn.Content = "Sync Pack";
#else
                        _packSyncBtn.Content = "Sync Official Pack";
#endif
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
            if (Directory.Exists(SettingsService.UserDataDir))
            {
                dlg.InitialDirectory = SettingsService.UserDataDir;
            }
            if (dlg.ShowDialog(this) != true) return;

            string instanceDir = GetActiveInstanceDir();
            string packName = _packExportNameBox.Text.Trim();
            string version = _packExportVerBox.Text.Trim();
            string mcVer = _packExportMcBox.Text.Trim();
            string loader = _packExportLoaderCombo.SelectedItem != null ? _packExportLoaderCombo.SelectedItem.ToString() : "neoforge";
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
                            RunOnUi(delegate { _packStatusText.Text = msg; });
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
            Border card = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 11, 14, 11),
                Margin = new Thickness(0, 0, 0, 8)
            };
            ThemeResources.BindBg(card, "WmElevated");
            ThemeResources.BindBorder(card, "WmBorder");

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border iconBox = new Border
            {
                Width = 40,
                Height = 40,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 13, 0),
                VerticalAlignment = VerticalAlignment.Center,
                ClipToBounds = true
            };
            ThemeResources.BindBg(iconBox, "WmPrimarySubtle");
            ThemeResources.BindBorder(iconBox, "WmBorder");

            string initial = string.IsNullOrEmpty(proj.Title) ? "?" : proj.Title.Substring(0, 1).ToUpperInvariant();
            TextBlock fallbackInitial = new TextBlock
            {
                Text = initial,
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeResources.BindFg(fallbackInitial, "WmPrimary");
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
            TextBlock titleTb = new TextBlock
            {
                Text = proj.Title,
                FontSize = 13.8,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(titleTb, "WmText");
            head.Children.Add(titleTb);

            if (!string.IsNullOrEmpty(proj.Author))
            {
                TextBlock authTb = new TextBlock
                {
                    Text = "by " + proj.Author,
                    FontSize = 11.8,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 1, 0, 0)
                };
                ThemeResources.BindFg(authTb, "WmMuted");
                head.Children.Add(authTb);
            }
            head.Children.Add(CreateSmallTag(proj.DownloadsText, "WmPrimarySubtle", "WmPrimary", true));
            meta.Children.Add(head);

            TextBlock descTb = new TextBlock
            {
                Text = proj.Description,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 3, 0, 0)
            };
            ThemeResources.BindFg(descTb, "WmMuted");
            meta.Children.Add(descTb);
            Grid.SetColumn(meta, 1);
            g.Children.Add(meta);

            Button installBtn = CreatePrimaryButton("Install");
            installBtn.MinWidth = 96;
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
                        else
                        {
                            RefreshInstalledPacks();
                            PopulateShaderCombo();
                        }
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
        // UI HELPERS (100% DYNAMIC RESOURCE THEMED)
        // ============================================================
        private Grid WrapWithPlaceholder(TextBox box, string placeholder)
        {
            Grid wrapper = new Grid();
            wrapper.Children.Add(box);
            TextBlock hint = new TextBlock
            {
                Text = placeholder,
                FontSize = 12.2,
                Margin = new Thickness(11, 0, 11, 0),
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed
            };
            ThemeResources.BindFg(hint, "WmSubtle");
            box.TextChanged += delegate
            {
                hint.Visibility = string.IsNullOrEmpty(box.Text) ? Visibility.Visible : Visibility.Collapsed;
            };
            wrapper.Children.Add(hint);
            return wrapper;
        }

        private StackPanel CreatePageHeader(string title, string subtitle)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(0, 0, 0, 16) };
            TextBlock t = new TextBlock
            {
                Text = title,
                FontSize = 23,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(t, "WmText");
            TextBlock s = new TextBlock
            {
                Text = subtitle,
                FontSize = 12.5,
                Margin = new Thickness(0, 3, 0, 0)
            };
            ThemeResources.BindFg(s, "WmMuted");
            sp.Children.Add(t);
            sp.Children.Add(s);
            return sp;
        }

        private Border CreateCard(Thickness padding)
        {
            Border b = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = padding
            };
            ThemeResources.BindBg(b, "WmSurface");
            ThemeResources.BindBorder(b, "WmBorder");
            return b;
        }

        private TextBlock CreateCardHeading(string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 11)
            };
            ThemeResources.BindFg(tb, "WmText");
            return tb;
        }

        private TextBlock CreateFieldLabel(string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 11.8,
                Margin = new Thickness(0, 0, 0, 5)
            };
            ThemeResources.BindFg(tb, "WmMuted");
            return tb;
        }

        private Border CreateMetricTile(string label, string initialValue, out TextBlock valueBlock)
        {
            Border tile = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(13, 10, 13, 10)
            };
            ThemeResources.BindBg(tile, "WmInput");
            ThemeResources.BindBorder(tile, "WmBorder");

            StackPanel sp = new StackPanel();
            TextBlock lbl = new TextBlock
            {
                Text = label,
                FontSize = 9.8,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(lbl, "WmSubtle");
            sp.Children.Add(lbl);

            valueBlock = new TextBlock
            {
                Text = initialValue,
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 3, 0, 0),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeResources.BindFg(valueBlock, "WmText");
            sp.Children.Add(valueBlock);
            tile.Child = sp;
            return tile;
        }

        private Border CreateQuickJumpCard(string label, string initialVal, out TextBlock valueBlock, Action onClick)
        {
            Border card = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 11, 14, 11),
                Cursor = Cursors.Hand
            };
            ThemeResources.BindBg(card, "WmSurface");
            ThemeResources.BindBorder(card, "WmBorder");

            StackPanel sp = new StackPanel();
            TextBlock lbl = new TextBlock
            {
                Text = label,
                FontSize = 10,
                FontWeight = FontWeights.Bold
            };
            ThemeResources.BindFg(lbl, "WmSubtle");
            sp.Children.Add(lbl);

            valueBlock = new TextBlock
            {
                Text = initialVal,
                FontSize = 19,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 3, 0, 0)
            };
            ThemeResources.BindFg(valueBlock, "WmPrimary");
            sp.Children.Add(valueBlock);
            card.Child = sp;

            card.MouseEnter += delegate { ThemeResources.BindBorder(card, "WmPrimary"); };
            card.MouseLeave += delegate { ThemeResources.BindBorder(card, "WmBorder"); };
            card.MouseLeftButtonUp += delegate { onClick(); };
            return card;
        }

        private Border CreatePillToggle(string text, out TextBlock labelBlock, Action onClick)
        {
            Border pill = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(11, 5, 11, 5),
                Cursor = Cursors.Hand,
                Background = Brushes.Transparent
            };
            labelBlock = new TextBlock
            {
                Text = text,
                FontSize = 11.8,
                FontWeight = FontWeights.SemiBold
            };
            ThemeResources.BindFg(labelBlock, "WmMuted");
            pill.Child = labelBlock;
            pill.MouseLeftButtonUp += delegate { onClick(); };
            return pill;
        }

        private void StylePill(Border pill, TextBlock label, bool active)
        {
            if (pill == null || label == null) return;
            if (active)
            {
                ThemeResources.BindBg(pill, "WmPrimarySubtle");
                ThemeResources.BindFg(label, "WmPrimary");
            }
            else
            {
                pill.Background = Brushes.Transparent;
                ThemeResources.BindFg(label, "WmMuted");
            }
        }

        private Border CreateSmallTag(string text, string bgKeyOrHex, string fgKeyOrHex, bool useResourceKeys)
        {
            Border tag = new Border
            {
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(7, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 9.8,
                FontWeight = FontWeights.SemiBold
            };
            if (useResourceKeys)
            {
                ThemeResources.BindBg(tag, bgKeyOrHex);
                ThemeResources.BindFg(tb, fgKeyOrHex);
            }
            else
            {
                tag.Background = ThemeColors.Brush(bgKeyOrHex);
                tb.Foreground = ThemeColors.Brush(fgKeyOrHex);
            }
            tag.Child = tb;
            return tag;
        }

        private TextBlock CreateEmptyState(string message)
        {
            TextBlock tb = new TextBlock
            {
                Text = message,
                FontSize = 12.8,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(30, 50, 30, 50)
            };
            ThemeResources.BindFg(tb, "WmMuted");
            return tb;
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
