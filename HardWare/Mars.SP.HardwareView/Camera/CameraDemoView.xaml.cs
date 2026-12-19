using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView.Camera
{
    /// <summary>
    /// CameraDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraDemoView 
    {
        
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private CancellationToken _token ;
        private CameraBase _camera;
        public CameraBase Camera
        {
            get => _camera;
            set => UpdateProperty(ref _camera, value);
        }
        private bool _isContinuousSnap = true;
        public bool IsContinuousSnap
        {
            get => _isContinuousSnap;
            set => UpdateProperty(ref _isContinuousSnap, value);
        }

        private bool _isSoftwareTrigger = false;
        public bool IsSoftwareTrigger
        {
            get => _isSoftwareTrigger;
            set => UpdateProperty(ref _isSoftwareTrigger, value);
        }

        private bool _isHardwareTrigger = false;

        public bool IsHardwareTrigger
        {
            get => _isHardwareTrigger;
            set => UpdateProperty(ref _isHardwareTrigger, value);
        }
        public CameraDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += CameraDemoView_Loaded;
            this.Unloaded += CameraDemoView_Unloaded;
        }

        private void CameraDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._camera.CameraStopGrab();

                // 停止采集线程
                StopSnapThread();
                this._camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
                this._camera.CameraClose();
            }, "关闭相机", true);
        }

        private void CameraDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            //HTuple Width, Height;

            //HImage himage = new HImage();
            //himage.GenImageConst("byte", 800, 600);
            //himage.OverpaintGray(255);
            //MyCameraSimpleDemo.HSmartWindowControl.HDisplayCurrentObject = himage;

            //((HImage)MyCameraSimpleDemo.HSmartWindowControl.HDisplayCurrentObject).GetImageSize(out Width, out Height);
            //MyCameraSimpleDemo.HSmartWindowControl.WindowSize = new System.Windows.Size(Width, Height);
            //MyCameraSimpleDemo.HSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, Width - 1, Height - 1);
            //this._camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
            //this._camera.ImageCallBackEvent += Camera_ImageCallBackEvent;
        }

        private void Camera_ImageCallBackEvent(object arg1, MImage image)
        {
            //if (image != null)
            //{
            //    this.Dispatcher.Invoke(() =>
            //    {
            //        MyCameraSimpleDemo.HSmartWindowControl.HDisplayCurrentObject = image.Bitmap.Bitmap2HObjectBpp8();
            //    });
            //}
        }

        public CameraDemoView(CameraBase camera) : this()
        {
            this.Camera = camera;
        }

        private void OpenCameraBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._camera.Initialize();
            }, "打开相机", true);
        }

        private void CloseCameraBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._camera.CameraClose();
            }, "关闭相机", true);
          
        }

        private void StartSnapBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this._isContinuousSnap)
                {
                    _cancellationTokenSource = new CancellationTokenSource();
                    _token = _cancellationTokenSource.Token;

                    this._camera.SetSnapType(ECameraSnapType.Continuous);
                    this._camera.SetTriggerMode(false);

                    //Task.Run(() =>
                    //{
                    //    try
                    //    {
                    //        while (true)
                    //        {
                    //            this._token.ThrowIfCancellationRequested();

                    //            this._camera.Snapshot(out MImage image);
                    //            this.Dispatcher.Invoke(() =>
                    //            {
                    //                if (image != null)
                    //                {
                    //                    MyCameraSimpleDemo.HSmartWindowControl.HalconWindow.GetPart(out HTuple row1, out HTuple column1, out HTuple row2, out HTuple column2);
                    //                    HRegion roi = new HRegion(row1, column1, row2, column2);
                    //                    HImage hImage= (HImage)image.Bitmap.Bitmap2HObjectBpp8();
                    //                    HImage reduceImage= hImage.ReduceDomain(roi);
                    //                    MyCameraSimpleDemo.HSmartWindowControl.HDisplayCurrentObject = reduceImage;
                    //                }                                       
                    //            });

                    //            Thread.Sleep(100);
                    //        }
                    //    }
                    //    catch (OperationCanceledException)
                    //    {
                    //        //return; // 任务被取消，退出循环
                    //    }

                    //}, this._token);

                }
                else
                {
                    StopSnapThread();
                }

                if (this._isSoftwareTrigger)
                {
                    this._camera.SetTriggerMode(true);
                    this._camera.SetTrigerSoure(ECameraTriggerSource.Software);
                }

                if (this._isHardwareTrigger)
                {
                    this._camera.SetTriggerMode(true);
                    this._camera.SetTrigerSoure(ECameraTriggerSource.Line0);
                }


                this._camera.CameraStartGrab();

            }, "开始采集", true);
        }

        private void StopSnapThread()
        {
            if (this._token != null && !this._token.IsCancellationRequested)
            {
                this._cancellationTokenSource.Cancel();
            }

            this._cancellationTokenSource.Dispose();
        }

        private void StopSnapBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._camera.CameraStopGrab();
                StopSnapThread();
            }, "关闭相机采集", true);

        }

        private void SoftTriggerExeBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._camera.ExTriggerSoftware();
                //Thread.Sleep(120);
                //this._camera.Snapshot(out MImage image);
            }, "执行软触发", true);
        }
    }

}
