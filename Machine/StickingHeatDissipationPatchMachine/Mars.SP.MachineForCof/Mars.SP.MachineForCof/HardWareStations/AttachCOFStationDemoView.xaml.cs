using HalconDotNet;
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
    public class AttachCOFStationView : DemoUIBaseS<AttachCOFStation>
    { 
    }
    /// <summary>
    /// AttachCOFStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AttachCOFStationDemoView
    {
        public HSmartWindowControlWPF SmartWindowControlUpFilm => this.HSmartWindowControlUpFilm;
        public HSmartWindowControlWPF SmartWindowControlDownFilm => this.HSmartWindowControlDownFilm;
        public HSmartWindowControlWPF SmartWindowControlProduct => this.HSmartWindowControlProduct;
        HWindow hWindowUpFilm => SmartWindowControlUpFilm.HalconWindow;
        HWindow hWindowDownFilm=> SmartWindowControlDownFilm.HalconWindow;
        HWindow hWindowProduct => SmartWindowControlProduct.HalconWindow;
        public AttachCOFStationDemoView()
        {
            InitializeComponent();
        }

        public AttachCOFStationDemoView(AttachCOFStation station) : this()
        {
            this.Station = station;
            this._station = station;
            this._station.ShowCamWindowEvent += Station_ShowCamWindowEvent;
        }

        private void Station_ShowCamWindowEvent()
        {
            this._station.SetHWindow(hWindowUpFilm, hWindowDownFilm, hWindowProduct);
        }

        private void SuckFilmBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.SetHWindow(hWindowUpFilm, hWindowDownFilm, hWindowProduct);
                this._station.BaseAction();
                this._station.SuckFilm();
            });
        }

        private void AttanchFilmToProductBtn_Click(object sender, RoutedEventArgs e)
        {
      
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.SetHWindow(hWindowUpFilm, hWindowDownFilm, hWindowProduct);
                this._station.DoAction();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._station.Stop();
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UpAttanchFilmToProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.SetHWindow(hWindowUpFilm, hWindowDownFilm, hWindowProduct);
                this._station.BaseAction();
                this._station.AttachUpFilm();
            });
        }

        private void DownAttanchFilmToProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.SetHWindow(hWindowUpFilm, hWindowDownFilm, hWindowProduct);
                this._station.BaseAction();
                this._station.AttachDownFilm();
            });
        }
    }
}
