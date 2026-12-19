using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MachineForCof;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Mars.SP.MachineForCof
{
    public class RollingStationView : DemoUIBaseS<RollingStation>
    {
    }

    public partial class RollingStationDemoView
    {
        private RollingStation _station;

        public RollingStationDemoView()
        {
            InitializeComponent();
        }

        public RollingStationDemoView(RollingStation station) : this()
        {
            this.Station = station;
            this._station = station;
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _station?.DoAction();
            }, "滚压站启动");
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _station?.Stop();
            }, "滚压站停止");
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton btn)
            {
                bool isChecked = btn.IsChecked == true;
                ErrorProcessHelper.AsynCatchAndShowMessage(() =>
                {
                    if (isChecked)
                        _station?.Pause();
                    else
                        _station?.Resume();
                }, "暂停/恢复");
            }
        }
        private void TestUpper_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _station?.TestUpperRolling();
            }, "单次上滚压测试");
        }

        private void TestLower_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _station?.TestLowerRolling();
            }, "单次下滚压测试");
        }
    }
}