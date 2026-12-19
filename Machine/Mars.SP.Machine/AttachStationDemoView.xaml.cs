using HalconDotNet;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Halcon;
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
    /// AttachStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AttachStationDemoView
    {

        private MHalcon _mHalcon = new MHalcon();
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        public AttachStationDemoView()
        {
            InitializeComponent();
            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            if (this.AttachStation != null) this.AttachStation.HWindow = this.hWindow;
        }

        public AttachStationDemoView(AttachStation station) : this()
        {
            AttachStation = station;
        }

        // 定义依赖属性
        public static readonly DependencyProperty AttachStationProperty = DependencyProperty.Register("AttachStation",
            typeof(AttachStation), typeof(AttachModuleDemoView), new PropertyMetadata());

        public AttachStation AttachStation
        {
            get => (AttachStation)GetValue(AttachStationProperty);
            set => SetValue(AttachStationProperty, value);
        }

        private void SuckFilmBtn_Click(object sender, RoutedEventArgs e)
        {
            this.AttachStation.SuckFilm();
        }

        private void AttanchFilmToProductBtn_Click(object sender, RoutedEventArgs e)
        {
            this.AttachStation.Attach();
        }
    }
}
