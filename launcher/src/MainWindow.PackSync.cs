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
    }
}
