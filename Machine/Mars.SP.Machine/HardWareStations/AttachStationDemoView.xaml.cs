using HalconDotNet;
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
    public partial class AttachStationDemoView
    {

        private MHalcon _mHalcon = new MHalcon();
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        private AttachStation _attachStation;
        public AttachStationDemoView():base()
        {
            InitializeComponent();
            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            SetHWindowSize(width, height);
            this.Loaded += AttachStationDemoView_Loaded;
            GlobalParamHelper.Instance.LoginEvent += Instance_LoginEvent;
        }

        private void Instance_LoginEvent()
        {
            AttachStation.UpdatePropertyEnumUser();
        }

        private void SetHWindowSize(double width, double height)
        {
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
        }

        private void AttachStationDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            if (this.AttachStation != null && this.AttachStation.AttachModule != null)
            {
                this.AttachStation.HWindow = this.hWindow;

                //Hrj 0829 窗体要根据相机图像大小处理
                this.AttachStation.AttachModule.HUpFilmCamWindow = this.hWindow;
                this.AttachStation.AttachModule.HDownFilmCamWindow = this.hWindow;
                this.AttachStation.AttachModule.HUpProductCamWindow = this.hWindow;
            }
        }

        public AttachStationDemoView(AttachStation station) : this()
        {
            AttachStation = station;
            this._attachStation = station;
            //this._attachStation.HWindow = hWindow;
            //this._attachStation.AttachModule.HWindow = hWindow;
            //AttachStation.HWindow = hWindow;
            //AttachStation.AttachModule.HWindow = hWindow;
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
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachStation.DoActionBase();
                this._attachStation.PreDoAction();
                

                if (this._attachStation.AttachModule.IsEnbleFlySnap.Value) this._attachStation.AttachModule.PrepareFlySnap();
                this._attachStation.SuckFilm();
                if (this._attachStation.AttachModule.IsEnbleFlySnap.Value) this._attachStation.AttachModule.EndFlySnap();
            });

        }

        private void AttanchFilmToProductBtn_Click(object sender, RoutedEventArgs e)
        {

            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachStation.DoActionBase();
                this._attachStation.PreDoAction();

                if (this._attachStation.AttachModule.IsEnbleFlySnap.Value) this._attachStation.AttachModule.PrepareFlySnap();
                this._attachStation.Attach();
                if (this._attachStation.AttachModule.IsEnbleFlySnap.Value) this._attachStation.AttachModule.EndFlySnap();
            });

        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._attachStation.Stop();
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
              
                if (this._attachStation.IsAutoRun.Value) if (!MessageBoxHelper.ShowYesNo("目前是多站联调模式，是否继续运行！")) return;
                this._attachStation.PreDoAction();
                if (this._attachStation.IsAutoRun.Value)
                {
                    this._attachStation.CurrentTray = null;
                }
                else
                {
                    this._attachStation.TrayMoveModule.GetProducts(true);
                    this._attachStation.TrayMoveModule.Tray.Products.ToList().ForEach(product => { product.IsFrontCheckOK = true; });
                    this._attachStation.CurrentTray = this._attachStation.TrayMoveModule.Tray;
                   // this._attachStation.TrayQueue.Enqueue(this._attachStation.TrayMoveModule.Tray);
                }

                this._attachStation.AttachModule.SaveImgFolderName = this._attachStation.CurrentTray.CreateTimeStr;
                this._attachStation.DoAction();

                this._attachStation.ShowInfoMessageBox(this._attachStation.DisplayName + "已完成！");
                this._attachStation.Stop();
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
                    this._attachStation.Pause();
                    DevicesManager.Instance.DevicePause();
                }
                else
                {
                    this._attachStation.Resume();
                    DevicesManager.Instance.DeviceResume();
                }
            });

        }
    }
}
