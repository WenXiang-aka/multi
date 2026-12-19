using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Halcon;
using MaterialDesignThemes.Wpf.Converters;
using System;
using System.Collections.Generic;
using System.Drawing;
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

namespace Mars.SP.HardwareView.Camera
{
    /// <summary>
    /// CameraSimpleDemo.xaml 的交互逻辑
    /// </summary>
    public partial class CameraSimpleDemoView 
    {
        public event Action<PointF> GetCurrentRulerPosEvent; 
        public event Action MeasureEvent;
        public CameraSimpleDemoView()
        {
            InitializeComponent();
        }

        private HObject _displayImage;
        public HObject DisplayImage
        {
            get { return _displayImage; }
            set { UpdateProperty(ref this._displayImage, value); }
        }
        private HObject _displayObj;
        public HObject DisplayObj
        {
            get { return _displayObj; }
            set { UpdateProperty(ref this._displayObj, value); }
        }

        private Rect _currentRect;
        private Rect _rect;
        public Rect Rect1
        {
            get { return _rect; }
            set { UpdateProperty(ref _rect, value); }
        }

        // 定义依赖属性
        public static readonly DependencyProperty AxisProperty = DependencyProperty.Register("Camera", typeof(CameraBase), typeof(CameraSimpleDemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public CameraBase Camera
        {
            get => (CameraBase)GetValue(AxisProperty);
            set => SetValue(AxisProperty, value);
        }

        private void ExposureTimeSet_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.Camera.CameraParaSet(ECameraParaType.ExposureTime, this.Camera.MyCameraParam.ExposureTime);
            }, "设置曝光时间", true);
        }

        private void GainSet_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.Camera.CameraParaSet(ECameraParaType.Gain, this.Camera.MyCameraParam.Gain);
            }, "设置增益", true);
        }

        private void Snap_ToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                ToggleButton toggleButton = sender as ToggleButton;
                if (toggleButton.IsChecked == true)
                {
                    if (this.Camera != null)
                    {
                        this._isFirstTime = true;
                        this.Camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
                        this.Camera.ImageCallBackEvent += Camera_ImageCallBackEvent;
                        this.Camera.SetTriggerMode(false);
                        this.Camera.CameraStartGrab();
                    }

                }
                else
                {
                    if (this.Camera != null)
                    {
                        this.Camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
                        this.Camera.CameraStopGrab();
                    }
                    
                }
            }, "开始采集", true);
        }


        bool _isFirstTime = true;
        private void Camera_ImageCallBackEvent(object arg1, MImage arg2)
        {
            if (arg2 != null)
            {
                _currentRect = new Rect(Rect1.X, Rect1.Y, Rect1.Width, Rect1.Height);
                
                Rect1 = new Rect(_currentRect.X, _currentRect.Y, _currentRect.Width, _currentRect.Height);
                //this.HSmartWindowControl.HalconWindow.SetPart(Rect1.Top, Rect1.Left, Rect1.Bottom, Rect1.Right);
                //HImage hImage = new HImage(arg2.Bitmap.Bitmap2HObjectBpp8());
                //DisplayImage = hImage.CropRectangle1(Rect1.Top, Rect1.Left, Rect1.Bottom, Rect1.Right);
                //DisplayImage = arg2.Bitmap.Bitmap2HObjectBpp8();
                var img = arg2.Bitmap.Bitmap2HObjectBpp8();

                HXLDCont _line1 = new HXLDCont();
                HXLDCont _line2 = new HXLDCont();

                double x1 = 0;
                double y1 = arg2.Height / 2;
                double x2 = arg2.Width;
                double y2 = arg2.Height / 2;
                double x3 = arg2.Width / 2;
                double y3 = 0;
                double x4 = arg2.Width / 2;
                double y4 = arg2.Height;
                _line1.GenContourPolygonXld(new double[] { y1, y2 },
                                                 new double[] { x1, x2 });
                _line2.GenContourPolygonXld(new double[] { y3, y4 },
                                                 new double[] { x3, x4 });
                var co = _line1.ConcatObj(_line2);

                HSmartWindowControl.HalconWindow.DispObj(img);
                HSmartWindowControl.HalconWindow.DispObj(co);
                if (_isFirstTime)
                {
                    this.Dispatcher.Invoke(() => HSmartWindowControl.SetFullImagePart());
                    this._isFirstTime = false;
                }

                //this.DisplayObj = co;
            }
        }

        private void MUserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //if (this.Camera != null)
            //{
            //    this.Camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
            //    this.Camera.ImageCallBackEvent += Camera_ImageCallBackEvent;
            //}
        }

        private void MUserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            //if (this.Camera != null)
            //{
            //    this.Camera.ImageCallBackEvent -= Camera_ImageCallBackEvent;
            //}
        }

        private void SoftTrigger_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.Camera.CameraStopGrab();
                this.Camera.SetTriggerMode(true);
                this.Camera.SetTrigerSoure(ECameraTriggerSource.Software);
                this.Camera.CameraStartGrab();
                this.Camera.ExTriggerSoftware();
                this.Camera.CameraStopGrab();
            }, "软触发", true);
        }

        private void SaveImg_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.Camera.CameraStopGrab();
            this.Camera.SetTriggerMode(true);
            this.Camera.SetTrigerSoure(ECameraTriggerSource.Software);
            this.Camera.CameraStartGrab(false);
            this.Camera.ExTriggerSoftware();
            int count = 10;
            while (true)
            {
                if (count == 0) break;

                Thread.Sleep(50);
                this.Camera.Snapshot(out MImage image);
                count--;
                if (image != null)
                {
                    image.Bitmap.Save("D:\\img1.bmp",System.Drawing.Imaging.ImageFormat.Bmp);
                    break;
                }
            }

            this.Camera.CameraStopGrab();

            }, "保持图片", true);
        }

        private void HSmartWindowControl_HMouseDoubleClick(object sender, HSmartWindowControlWPF.HMouseEventArgsWPF e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (GetCurrentRulerPosEvent != null)
                    GetCurrentRulerPosEvent.Invoke(new PointF((float)e.Column, (float)e.Row));
            },"点击移动",true);
        }

        private void Measure_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                MeasureEvent?.Invoke();
            }, "测量", true);
        }
    }
}
