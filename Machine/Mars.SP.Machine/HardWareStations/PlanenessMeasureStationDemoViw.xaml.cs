using Mars.SP.HardWare;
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

namespace Mars.SP.Machine
{
    public class PlanenessMeasureStationView : DemoUIBaseS<PlanenessMeasureStation>
    {
    }

    /// <summary>
    /// PlanenessMeasureStationDemoViw.xaml 的交互逻辑
    /// </summary>
    public partial class PlanenessMeasureStationDemoView 
    {
        public PlanenessMeasureStationDemoView()
        {
            InitializeComponent();
        }

        public PlanenessMeasureStationDemoView(PlanenessMeasureStation station) : this()
        {
            this.Station = station;
            this._station = station;
        }
    }
}
