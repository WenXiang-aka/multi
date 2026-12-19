using HalconDotNet;
using Mars.SP.MControl;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
    /// AttachModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AttachModuleDemoView
    {
        private MHalcon _mHalcon = new MHalcon();
        //HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        //HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        private AttachModule _attachModule;
        public AttachModuleDemoView()
        {
            InitializeComponent();
            //hrj0708,需要获取相机图片大小
            //double width = 2448, height = 2048;
            //hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            //hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            //if (this.AttachModule != null) this.AttachModule.HWindow = this.hWindow;
            this.Loaded += AttachModuleDemoView_Loaded;
        }

        private void AttachModuleDemoView_Loaded(object sender, RoutedEventArgs e)
        {
        }

        public AttachModuleDemoView(AttachModule attachModule) : this()
        {
           this.AttachModule = attachModule;
            this._attachModule = attachModule;
        }



        // 定义依赖属性
        public static readonly DependencyProperty AttachModuleProperty = DependencyProperty.Register("AttachModule", 
            typeof(AttachModule), typeof(AttachModuleDemoView), new PropertyMetadata());

        public AttachModule AttachModule
        {
            get => (AttachModule)GetValue(AttachModuleProperty);
            set => SetValue(AttachModuleProperty, value);
        }

        private void MoveToUpCamFilmTPAndSnap_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                if (this._attachModule.IsEnbleFlySnap.Value)
                {
                    this._attachModule.FilmTpAndSuckByFlySnap();
                }
                else
                    this._attachModule.UpCameraTPFilmAndCalculate();
            });
        }

        private void SuckFilm_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.SuckFilmAction();
            });
        }

        private void AttachFilm_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.AttachFilm();
            });
        }

        private void MoveToDownCamFilmTPAndSnap_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.DownCameraTPAndCalculate();
            });
        }

        private void MoveToUpCamProductTPAndSnap_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                if (!this._attachModule.UpCameraTPProduterAndCalculate())
                {
                    throw new Exception("上相机拍产品失败，请检查相机是否异常！");
                }
            });
        }

        private void MoveToSuckZBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.MoveToSuckFilmZ();
            });
        }

        private void MoveToSafeZBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.MoveToSafeZ();
            });
        }

        private void MoveToAttachZ_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.MoveToAttachFilmZ();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._attachModule.Stop();
        }

        private void AttachTestTpAndCalculateBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.TestAttachTPAndCalculate();
            });
        }

        private void AttachTestBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.TestAttachFilm();
            });
        }

        private void AttachTestResultTestBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.TestAttachUpProductCamCalculate();
            });
        }

        private void SaveProccessData_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.SaveAttachProsessData();
            });
        }

        private void MoveToMoveAndMesureProductHeight_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._attachModule.Reset();
                this._attachModule.MoveAndMesureProductHeight();
            });
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._attachModule.GetCurrentImage();

        }
    }
}
