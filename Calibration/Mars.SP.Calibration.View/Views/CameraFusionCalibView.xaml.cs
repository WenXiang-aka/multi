                                                                                                                       using HalconDotNet;
using Mars.SP.Calibration.Core;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.Machine;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace Mars.SP.Calibration.View
{
    /// <summary>
    /// CameraFusionCalibView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraFusionCalibView
    {
        private MHalcon _mHalcon = new MHalcon();
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;

        CameraFusionCalib _cameraFusionCalib;

        public CameraFusionCalibView()
        {
            InitializeComponent();
            this.Loaded += CameraFusionCalibView_Loaded; 
        }

        private void CameraFusionCalibView_Loaded(object sender, RoutedEventArgs e)
        {
            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            if (this.CameraFusionCalib != null) this.CameraFusionCalib.HWindow = this.hWindow;
        }



        // 定义依赖属性
        public static readonly DependencyProperty CameraFusionCalibProperty = DependencyProperty.Register("CameraFusionCalib", typeof(CameraFusionCalib), typeof(CameraFusionCalibView), new PropertyMetadata(CameraFusionCalibChangedCallback));

        private static void CameraFusionCalibChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CameraFusionCalibView view)
                view.RefreshCalib();
        }

        public CameraFusionCalib CameraFusionCalib
        {
            get => (CameraFusionCalib)GetValue(CameraFusionCalibProperty);
            set => SetValue(CameraFusionCalibProperty, value);
        }

        private void CalibStartBtn_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            Task.Run(() =>
            {
                this._cameraFusionCalib.Start();
            });
        }

        private void CalibStopBtn_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Stop();
        }

        private void CalibFileSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // 保存标定结果
            this._cameraFusionCalib.SaveCalibResult();
        }

        private void Attach_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            this._cameraFusionCalib.AttachAction();
        }

        private void MoveZSafe_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            this._cameraFusionCalib.MoveZToSafePos();
        }
        private void Suck_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (this._cameraFusionCalib != null && sender is ToggleButton btn)
            {
                if (btn.IsChecked == true)
                {
                    this._cameraFusionCalib.SuckAction();
                }
                else
                {
                    this._cameraFusionCalib.StopSuckAction();
                }
            }
        }

        private void Blow_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton btn)
            {
                if (btn.IsChecked == true)
                {
                    this._cameraFusionCalib.BlowAction();
                }
                else
                {
                    this._cameraFusionCalib.StopBlowAction();
                }
            }
        }

        private void ApprochFeatruePointA_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            Task.Run(() =>
            {
                this._cameraFusionCalib.ApprochFeatruePointA();
            });
        }

        private void ApprochFeatruePointB_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            Task.Run(() =>
            {
                this._cameraFusionCalib.ApprochFeatruePointB();
            });
        }

        private void CameraACalib_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            Task.Run(() => { this._cameraFusionCalib.GetCameraACalibCameraPixData(); });
           
        }

        private void CameraBCalib_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.CameraExCalibA.HWindow = this.hWindow;
            this._cameraFusionCalib.CameraExCalibB.HWindow = this.hWindow;
            Task.Run(() => { this._cameraFusionCalib.GetCameraBCalibCameraPixData(); });
           
        }

        private void SuckFilm_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._cameraFusionCalib.Reset();
            this._cameraFusionCalib.SuckFilm();
        }

        private void SaveProcessDataBtn_Click(object sender, RoutedEventArgs e)
        {
            string logName = LogHelper.Path + $"相机标定{this._cameraFusionCalib.Name}{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();
            if (this._cameraFusionCalib.ImgPointFsA.Count == this._cameraFusionCalib.ImgPointFsB.Count)
            {
                for (int i = 0; i < this._cameraFusionCalib.ImgPointFsA.Count; i++)
                {
                    logs.Add($"{this._cameraFusionCalib.ImgPointFsA[i].X},{this._cameraFusionCalib.ImgPointFsA[i].Y}," +
                        $"{this._cameraFusionCalib.ImgPointFsB[i].X},{this._cameraFusionCalib.ImgPointFsB[i].Y}," +
                        $"{this._cameraFusionCalib.RulerPointFsA[i].X},{this._cameraFusionCalib.RulerPointFsA[i].Y}," +
                        $"{this._cameraFusionCalib.RulerPointFsB[i].X},{this._cameraFusionCalib.RulerPointFsB[i].Y}," +
                        $"{this._cameraFusionCalib.RulerPointFsA[i].X - this._cameraFusionCalib.RulerPointFsA[4].X}," +
                        $"{this._cameraFusionCalib.RulerPointFsA[i].Y - this._cameraFusionCalib.RulerPointFsA[4].Y}," +
                        $"{this._cameraFusionCalib.RulerPointFsB[i].X - this._cameraFusionCalib.RulerPointFsB[4].X}," +
                        $"{this._cameraFusionCalib.RulerPointFsB[i].Y - this._cameraFusionCalib.RulerPointFsB[4].Y}");
                }
            }

            LogHelper.WriteFile(logs, logName);

            HObject hObject = new HObject();
            HObject hObject1 = new HObject();
            HObject hObject2 = new HObject();
            HOperatorSet.GenEmptyObj(out hObject);
            HOperatorSet.GenEmptyObj(out hObject1);
            HOperatorSet.GenEmptyObj(out hObject2);
            HTuple x1 = new HTuple();
            HTuple y1 = new HTuple();

            HTuple x2 = new HTuple();
            HTuple y2 = new HTuple();
            for (int i = 0; i < this._cameraFusionCalib.ImgPointFsA.Count; i++)
            {
                x1.Append(this._cameraFusionCalib.ImgPointFsA[i].X);
                y1.Append(this._cameraFusionCalib.ImgPointFsA[i].Y);

                x2.Append(this._cameraFusionCalib.ImgPointFsB[i].X);
                y2.Append(this._cameraFusionCalib.ImgPointFsB[i].Y);
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "blue");
            }
            HOperatorSet.GenCrossContourXld(out hObject, y1, x1, 60, (new HTuple(45)).TupleRad());
            HOperatorSet.DispObj(hObject, hWindow);

            //HOperatorSet.ConcatObj(hObject1, ho_ObjectsConcat, out ho_ObjectsConcatOut
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
            }
            HOperatorSet.GenCrossContourXld(out hObject1, y2, x2, 60, (new HTuple(45)).TupleRad());
            HOperatorSet.ConcatObj(hObject, hObject1, out hObject2);
            HOperatorSet.DispObj(hObject2, hWindow);
            hObject.Dispose();
            hObject1.Dispose();
            hObject2.Dispose();
            x1.Dispose();
            y1.Dispose();
            x2.Dispose();
            y2.Dispose();
        }

        private void MUserControl_MouseEnter(object sender, MouseEventArgs e)
        {
            RefreshCalib();
        }

        private void RefreshCalib()
        {
            if (this.CameraFusionCalib == null) return;
            if (this._cameraFusionCalib != CameraFusionCalib)
            {
                this._cameraFusionCalib = CameraFusionCalib;
            }
            if (this.CameraFusionCalib != null) this.CameraFusionCalib.HWindow = this.hWindow;

            this._cameraFusionCalib.CameraExCalibA.HWindow = this.hWindow;
            this._cameraFusionCalib.CameraExCalibB.HWindow = this.hWindow;
        }
    }
}
