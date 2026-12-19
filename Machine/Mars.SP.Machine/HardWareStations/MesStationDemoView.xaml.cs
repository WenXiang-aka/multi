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

namespace Mars.SP.Machine
{
    /// <summary>
    /// MesStationView.xaml 的交互逻辑
    /// </summary>
    public partial class MesStationDemoView
    {
        public MesStationDemoView()
        {
            InitializeComponent();
        }
        MesStation _mesStation;
        public MesStationDemoView(MesStation station) : this()
        {
            this.Station = station;
            this._mesStation = station;
        }

        // 定义依赖属性
        public static readonly DependencyProperty StationProperty = DependencyProperty.Register("Station",
            typeof(MesStation), typeof(MesStationDemoView), new PropertyMetadata());

        public MesStation Station
        {
            get => (MesStation)GetValue(StationProperty);
            set => SetValue(StationProperty, value);
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() => 
            {
                this._mesStation.DoAction();
            }, isShowMessage: true);
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {

            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._mesStation.Stop();
            }, isShowMessage: true);
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
