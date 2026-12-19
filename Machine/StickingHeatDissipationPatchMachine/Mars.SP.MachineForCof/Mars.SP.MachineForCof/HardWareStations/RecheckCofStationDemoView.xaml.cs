using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.MachineForCof
{
    public class RecheckCofStationView : DemoUIBaseS<RecheckCofStation>
    {
    }

    /// <summary>
    /// RecheckCofStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class RecheckCofStationDemoView
    {
        public RecheckCofStationDemoView()
        {
            InitializeComponent();
        }
        public RecheckCofStationDemoView(RecheckCofStation station) : this()
        {
            this.Station = station;
            this._station = station;
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.PreDoAction();
                this._station.DoAction();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.Stop();
            });
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
