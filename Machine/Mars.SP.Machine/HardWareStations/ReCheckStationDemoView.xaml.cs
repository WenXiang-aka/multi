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
    public partial class ReCheckStationDemoView
    {
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        private ReCheckStation _reCheckStation;
        public ReCheckStationDemoView() : base()
        {
            InitializeComponent();
            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            SetHWindowSize(width, height);
            this.Loaded += ReCheckStationDemoView_Loaded;
            GlobalParamHelper.Instance.LoginEvent += Instance_LoginEvent;
        }

        private void Instance_LoginEvent()
        {
            ReCheckStation.UpdatePropertyEnumUser();
        }
        private void SetHWindowSize(double width, double height)
        {
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
        }

        private void ReCheckStationDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            if (this.ReCheckStation != null && this.ReCheckStation.ProductClassifyModule != null)
            {
                this.ReCheckStation.HWindow = this.hWindow;

                //Hrj 0829 窗体要根据相机图像大小处理
                this.ReCheckStation.ProductClassifyModule.HWindow = this.hWindow;
            }
        }

        public ReCheckStationDemoView(ReCheckStation station) : this()
        {
            this.ReCheckStation = station;
            this._reCheckStation = station;
        }

        // 定义依赖属性
        public static readonly DependencyProperty ReCheckStationProperty = DependencyProperty.Register("ReCheckStation",
            typeof(ReCheckStation), typeof(ReCheckStationDemoView), new PropertyMetadata());

        public ReCheckStation ReCheckStation
        {
            get => (ReCheckStation)GetValue(ReCheckStationProperty);
            set => SetValue(ReCheckStationProperty, value);
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._reCheckStation.Stop();
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._reCheckStation.IsAutoRun.Value) if (!MessageBoxHelper.ShowYesNo("目前是多站联调模式，是否继续运行！")) return;
                this._reCheckStation.PreDoAction();
                if (this._reCheckStation.IsAutoRun.Value)
                {
                    this._reCheckStation.CurrentTray = null;
                }
                else
                {
                    this._reCheckStation.VisionCheckModule.TrayMoveModule.GetProducts(true);
                    this._reCheckStation.CurrentTray = this._reCheckStation.VisionCheckModule.TrayMoveModule.Tray;
                    this._reCheckStation.CurrentTray.Products.ToList().ForEach(product =>
                    {
                        product.IsFrontCheckOK = true;
                        product.IsAttached = true;
                    });
                }
                this._reCheckStation.ProductClassifyModule.SaveImgFolderName = this._reCheckStation.CurrentTray.CreateTimeStr;
                this._reCheckStation.DoAction();

                this._reCheckStation.ShowInfoMessageBox(this._reCheckStation.DisplayName + "已完成！");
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
                    this._reCheckStation.Pause();
                    DevicesManager.Instance.DevicePause();
                }
                else
                {
                    this._reCheckStation.Resume();
                    DevicesManager.Instance.DeviceResume();
                }
            });
        }

        private void GetNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.GetNGProduct();
            });
        }

        private void TPNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.PreDoAction();
                this._reCheckStation.BaseAction();
                this._reCheckStation.TPNGProduct();
            });
        }

        private void PutNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.PutNGProduct();
            });
        }

        private void GetOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.GetOKProduct();
            });
        }

        private void TPOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.PreDoAction();
                this._reCheckStation.BaseAction();
                this._reCheckStation.TPOKProduct();
            });
        }

        private void PutOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.PutOKProduct();
            });
        }

        private void GetAndPutNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.GetAndPutNGProduct();
            });
        }

        private void GetAndPutOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._reCheckStation.BaseAction();
                this._reCheckStation.GetAndPutOKProduct();
            });
        }
    }
}
