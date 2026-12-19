using HalconDotNet;
using Mars.SP.Calibration.Core;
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

namespace Mars.SP.Calibration.View
{
    /// <summary>
    /// CameraExNoAxisCalibView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraExNoAxisCalibView 
    {
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;

        public CameraExNoAxisCalibView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty CameraExCalibProperty = DependencyProperty.Register("CameraExCalib", typeof(CameraExCalibNoAxis), typeof(CameraExNoAxisCalibView), new PropertyMetadata(CameraExCalibPropertyChangedCallback));

        public CameraExCalibNoAxis CameraExCalib
        {
            get => (CameraExCalibNoAxis)GetValue(CameraExCalibProperty);
            set => SetValue(CameraExCalibProperty, value);
        }

        private CameraExCalibNoAxis camera;

        private static void CameraExCalibPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CameraExNoAxisCalibView view)
                view.RefreshCalib();
        }
        private void RefreshCalib()
        {
            if (this.CameraExCalib == null) return;
            else
            {
                this.CameraExCalib.HWindow = hWindow;
                camera = this.CameraExCalib;
            }
        }

        private void CalibCaculateBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.Calibration();
            });
        }

        private void AlgroTestBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.Calibration();
            });
        }

        private void CalibBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.Calibration();
            });
        }

        private void CalibStopBtn_Click(object sender, RoutedEventArgs e)
        {
            this.camera.Stop();
        }

        private void CalibFileSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            this.camera.SaveCalibResult();
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.GetImgForModel();
        }
    }
}
