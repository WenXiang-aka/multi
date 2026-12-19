using HalconDotNet;
using Mars.SP.Calibration.Core;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using static Mars.SP.HardwareView.MotionCard.AxisAndPosStackPanelView;

namespace Mars.SP.Calibration.View
{
    /// <summary>
    /// CameraExParamCalib.xaml 的交互逻辑
    /// </summary>
    public partial class CameraExParamCalibView
    {
        private MHalcon _mHalcon = new MHalcon();
        HSmartWindowControlWPF hSmartWindowControl => VisionDemo.SmartWindowControl;
        HWindow hWindow => VisionDemo.SmartWindowControl.HalconWindow;



        private ParamDataItem _dataItemNum;
        public ParamDataItem DataItemNum
        {
            get { return _dataItemNum; }
            set
            {
                _dataItemNum = value;
                OnPropertyChanged(nameof(DataItemNum));
            }
        }
 
        public CameraExParamCalibView()
        {
            InitializeComponent();

            //hrj0708,需要获取相机图片大小
            double width = 2448, height = 2048;
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            VisionDemo.CameraSimpleDemoView.GetCurrentRulerPosEvent += CameraSimpleDemoView_GetCurrentRulerPosEvent;
            this.Loaded += CameraExParamCalibView_Loaded;
            this.Unloaded += CameraExParamCalibView_Unloaded;
        }

        private void CameraExParamCalibView_Loaded(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.HWindow = hWindow;
            camera = this.CameraExCalib;
        }

        private void CameraExParamCalibView_Unloaded(object sender, RoutedEventArgs e)
        {

        }


        private void CameraSimpleDemoView_GetCurrentRulerPosEvent(System.Drawing.PointF obj)
        {
            string calibName = CameraExCalib.Name;
            CoordConverter coordConverter = new CoordConverterHalcon();
            coordConverter.Initialize(calibName);
            camera.GetCurretnXYRuler(out double x, out double y);

            var imgPart = hSmartWindowControl.HImagePart;

            double offsetX = 0;
            double offsetY = 0;
            var ruler = coordConverter.ImgToRuler(new InsPoint(x, y),
                new System.Drawing.PointF((float)(obj.X + offsetX), (float)(obj.Y + offsetY)));
            Task.Run(() =>
            {
                camera.MoveToTragetXY(ruler.x, ruler.y, out double xout, out double yout);
            });
        }

        // 定义依赖属性
        public static readonly DependencyProperty CameraExCalibProperty = DependencyProperty.Register("CameraExCalib", typeof(CameraExCalib), typeof(CameraExParamCalibView), new PropertyMetadata(CameraExCalibPropertyChangedCallback));

        private static void CameraExCalibPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CameraExParamCalibView view)
                view.RefreshCalib();
        }

        public CameraExCalib CameraExCalib
        {
            get => (CameraExCalib)GetValue(CameraExCalibProperty);
            set => SetValue(CameraExCalibProperty, value);
        }

        private CameraExCalib camera;
        private void CalibBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.Reset();
            Task.Run(() =>
            {
                //Dispatcher.BeginInvoke(new Action(() =>
                //{
                    ErrorProcessHelper.CatchAndShowMessage(() =>
                {
                    ////CameraExCalib是依赖属性，直接调用camera.Calibration();需要使用Dispatcher.BeginInvoke,但会导致界面卡住不刷新
                    camera.Calibration();


                    //HObject ho_Image = new HObject();
                    //string hv_ImageFilePath = "D:\\img1.bmp"; // 替换为实际的图像路径
                    //HOperatorSet.ReadImage(out ho_Image, hv_ImageFilePath);
                    //Stopwatch stopwatch = new Stopwatch();
                    //stopwatch.Start();

                    //this.Dispatcher.Invoke(new Action(() =>
                    //{
                    //    this.CameraExCalib.AlgorParam.SetHalconAlgorParam();
                    //    this.CameraExCalib.AlgorParam.GetFeaturePoint(hWindow, ho_Image, out double x, out double y, out double phi);
                    //}), System.Windows.Threading.DispatcherPriority.Background);
                    //    stopwatch.Stop();
                    //    double a = stopwatch.ElapsedMilliseconds;
                }, "", true);
               // }), System.Windows.Threading.DispatcherPriority.Background);
            });
        }

        private void CalibStopBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.Stop();

        }

        private void CalibFileSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // 保存标定结果
            this.CameraExCalib.SaveCalibResult();
        }

        private void AlgroTestBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() => 
            {
                this.CameraExCalib.Reset();
                this.CameraExCalib.VisionTest(hWindow);
            },isShowMessage: true);
        }

        private void SaveProcessDataBtn_Click(object sender, RoutedEventArgs e)
        {
            string logName = LogHelper.Path + $"相机标定{this.camera.Name}{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();

            for (int i = 0; i < this.camera.RulerAndPixPoints.Count; i++)
            {
                logs.Add($"{this.camera.RulerAndPixPoints[i].ruler.X},{this.camera.RulerAndPixPoints[i].ruler.Y}," +
                        $"{this.camera.RulerAndPixPoints[i].pix.X},{this.camera.RulerAndPixPoints[i].pix.Y}");
            }


            LogHelper.WriteFile(logs, logName);
        }

        private void MUserControl_MouseEnter(object sender, MouseEventArgs e)
        {
            RefreshCalib();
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

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.GetImgForModel();
        }

        private void MoveToZCalibPos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.camera.MoveToCalibZPos();
            });
        }

       

        private void CalibGetNPointDataBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.Reset();
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.GetNPointData();
                
            });
        }

        private void CalibGetRotationCenterDataBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.Reset();
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.GetCalibRotationCenterData();
            });
        }

        private void CalibCaculateBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraExCalib.Reset();
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.CalibCaculate();
            });
        }

        private void MoveToZSafePos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.camera.MoveToSafeZPos();
            });
        }

        private void AxisPosCollectionListView_MoveToPosClick(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                AxisPosListMoveRoutedEventArgs axisPosListMoveRoutedEventArgs = e as AxisPosListMoveRoutedEventArgs;
                if (axisPosListMoveRoutedEventArgs != null)
                    this.camera.MoveTo(axisPosListMoveRoutedEventArgs.AxisPosCollection);
            });
        }
    }
}



