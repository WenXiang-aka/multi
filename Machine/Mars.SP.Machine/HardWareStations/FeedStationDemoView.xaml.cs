using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class FeedStationDemoView 
    {

        private MHalcon _mHalcon = new MHalcon();
        //HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        //HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        private FeedStation _feedStation;
        public FeedStationDemoView() : base()
        {
            InitializeComponent();
            ////hrj0708,需要获取相机图片大小
            //double width = 2448, height = 2048;
            //hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            //hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            //if (this.AttachStation != null) this.AttachStation.HWindow = this.hWindow;
            GlobalParamHelper.Instance.LoginEvent += Instance_LoginEvent;
        }

        private void Instance_LoginEvent()
        {
            FeedStation.UpdatePropertyEnumUser();
        }
        public FeedStationDemoView(FeedStation station) : this()
        {
            FeedStation = station;
            _feedStation = station;
        }

        // 定义依赖属性
        public static readonly DependencyProperty AttachStationProperty = DependencyProperty.Register("FeedStation",
            typeof(FeedStation), typeof(FeedStationDemoView), new PropertyMetadata());

        public FeedStation FeedStation
        {
            get => (FeedStation)GetValue(AttachStationProperty);
            set => SetValue(AttachStationProperty, value);
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._feedStation.Stop();
            DevicesManager.Instance.DeviceStop();
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                DevicesManager.Instance.DeviceReset();
                if (this._feedStation.IsAutoRun.Value) if (!MessageBoxHelper.ShowYesNo("目前是多站联调模式，是否继续运行！")) return;
                if (this._feedStation.IsAutoRun.Value)
                {
                    this._feedStation.CurrentTray = null;
                }
                else
                    this._feedStation.CurrentTray = null;
                this._feedStation.DoAction();
                this._feedStation.ShowInfoMessageBox(this._feedStation.DisplayName + "已完成！");
            });
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool isChecked = btn.IsChecked == true;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (isChecked)
                {
                    //DevicesManager.Instance.DevicePause();
                    this._feedStation.Pause();
                   
                }
                else
                {
                    //DevicesManager.Instance.DeviceResume();
                    this._feedStation.Resume();
                }

            });
        }
    }
}

