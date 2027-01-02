using System;
using System.Windows.Controls;

namespace WatermeloniaLauncher
{
    public partial class MainWindow
    {
#if ADMIN_EDITION
        private Border _srvPresetLanTestBtn;
        private TextBlock _srvPresetLanTestTxt;

        private void AddAdminWarfrontServerPill(StackPanel spRow)
        {
            _srvPresetLanTestBtn = CreatePillToggle("LAN test01 (Warfront)", out _srvPresetLanTestTxt, delegate
            {
                SwitchServerTarget("192.168.4.35", 25566, "LAN test01 (Warfront)");
            });
            spRow.Children.Add(_srvPresetLanTestBtn);
        }

        private void UpdateAdminWarfrontPillVisuals()
        {
            if (_srvPresetLanTestBtn != null)
            {
                bool isLan = IsLanWarfrontTarget();
                StylePill(_srvPresetLanTestBtn, _srvPresetLanTestTxt, isLan);
            }
        }

        private bool IsLanWarfrontTarget()
        {
            return string.Equals(_settings.ServerHost, "192.168.4.35", StringComparison.OrdinalIgnoreCase) && _settings.ServerPort == 25566;
        }
#else
        private void AddAdminWarfrontServerPill(StackPanel spRow) { }
        private void UpdateAdminWarfrontPillVisuals() { }
        private bool IsLanWarfrontTarget() { return false; }
#endif
    }
}
