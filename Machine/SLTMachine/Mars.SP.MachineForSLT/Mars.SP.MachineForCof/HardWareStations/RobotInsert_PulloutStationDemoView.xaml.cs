using Mars.SP.HardWare;
using Mars.SP.Machine;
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

namespace Mars.SP.MachineForSLT
{
    public class RobotInsert_PulloutStationView : DemoUIBaseS<RobotInsert_PulloutStation>
    {
    }

    /// <summary>
    /// RobotInsert_PulloutStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class RobotInsert_PulloutStationDemoView
    {
        public RobotInsert_PulloutStationDemoView()
        {
            InitializeComponent();
        }

        public RobotInsert_PulloutStationDemoView(RobotInsert_PulloutStation station) : this()
        {
            this.Station = station;
            this._station = station;
        }
    }
}
