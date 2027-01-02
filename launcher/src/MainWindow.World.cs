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
    public partial class MainWindow : Window
    {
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

    }
}
