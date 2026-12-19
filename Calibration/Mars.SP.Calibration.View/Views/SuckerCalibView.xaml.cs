using HalconDotNet;
using Mars.SP.Calibration.Core;
using Mars.SP.Common;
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
    /// SuckerCalibView.xaml 的交互逻辑
    /// </summary>
    public partial class SuckerCalibView
    {
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;
        public SuckerCalibView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty SuckerCalibProperty = DependencyProperty.Register("SuckerCalib", typeof(SuckerCalib), typeof(SuckerCalibView), new PropertyMetadata(SuckerCalibChangedCallback));

        private static void SuckerCalibChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SuckerCalibView view)
                view.RefershCalib();
        }

        public SuckerCalib SuckerCalib
        {
            get => (SuckerCalib)GetValue(SuckerCalibProperty);
            set => SetValue(SuckerCalibProperty, value);
        }

        private SuckerCalib _suckerCalib;
        private void GeometryCenterCalib_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _suckerCalib.CalibGeometryCenter();
            }, "", true);
        }

        private void RotationCenterCalib_Btn_Click(object sender, RoutedEventArgs e)
        {
            _suckerCalib.CameraExCalib.Reset();
            Task.Run(() =>
            {
                _suckerCalib.CalibRotationCenter();
            });
        }

        private void RecognizeTest_Btn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CalibSave_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _suckerCalib.CalculateCalibResult();
            }, "", true);
        }

        private void CalibStopBtn_Click(object sender, RoutedEventArgs e)
        {
            _suckerCalib.CameraExCalib.Stop();
        }

        private void MUserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
          
        }

        private void MUserControl_MouseEnter(object sender, MouseEventArgs e)
        {
            RefershCalib();
        }

        private void RefershCalib()
        {
            if (this.SuckerCalib == null) return;
            if (this._suckerCalib != this.SuckerCalib)
            {
                this._suckerCalib = this.SuckerCalib;
                this.SuckerCalib.CameraExCalib.HWindow = hWindow;
            }

            this.SuckerCalib.hWindow = hWindow;
        }

        private void SaveProcessDataBtn_Click(object sender, RoutedEventArgs e)
        {
            string logName = LogHelper.Path + $"吸嘴标定{this._suckerCalib.Name}{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();

            if (this._suckerCalib.RotationCalibImgPosList.Count == this._suckerCalib.RotationCalibRulerPosList.Count)
            {
                for (int i = 0; i < this._suckerCalib.RotationCalibImgPosList.Count; i++)
                {
                    logs.Add($"{this._suckerCalib.RotationCalibImgPosList[i].X},{this._suckerCalib.RotationCalibImgPosList[i].Y},{this._suckerCalib.RotationCalibImgPosList[i].R}," +
                            $"{this._suckerCalib.RotationCalibRulerPosList[i].X},{this._suckerCalib.RotationCalibRulerPosList[i].Y},{this._suckerCalib.RotationCalibRulerPosList[i].R}");
                }
            }

            LogHelper.WriteFile(logs, logName);
        }

        private void RotationCalibVerifyBtn_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                _suckerCalib.VerifyRotationCenter();
            });
        }

        private void SaveVerifyDataBtn_Click(object sender, RoutedEventArgs e)
        {
            string logName = LogHelper.Path + $"吸嘴标定验证{this._suckerCalib.Name}{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();

            if (this._suckerCalib.RotationActualRulerPosList.Count == this._suckerCalib.RotationTheoryRulerPosList.Count)
            {
                for (int i = 0; i < this._suckerCalib.RotationTheoryRulerPosList.Count; i++)
                {
                    logs.Add($"{this._suckerCalib.RotationTheoryRulerPosList[i].X},{this._suckerCalib.RotationTheoryRulerPosList[i].Y},{this._suckerCalib.RotationTheoryRulerPosList[i].R}," +
                            $"{this._suckerCalib.RotationActualRulerPosList[i].X},{this._suckerCalib.RotationActualRulerPosList[i].Y},{this._suckerCalib.RotationActualRulerPosList[i].R}");
                }
            }



            LogHelper.WriteFile(logs, logName);
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._suckerCalib.GetImgForModel();
        }
    }
}
