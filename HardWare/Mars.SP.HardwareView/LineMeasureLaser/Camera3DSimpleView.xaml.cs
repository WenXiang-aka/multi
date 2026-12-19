using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.Camera;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// LineMeasureLaserDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class Camera3DSimpleView
    {
        // 定义依赖属性
        public static readonly DependencyProperty LineMeasureLaserProperty = DependencyProperty.Register("LineMeasureLaser", typeof(LineMeasureLaserBase), typeof(Camera3DSimpleView), new PropertyMetadata());

        public LineMeasureLaserBase LineMeasureLaser
        {
            get => (LineMeasureLaserBase)GetValue(LineMeasureLaserProperty);
            set => SetValue(LineMeasureLaserProperty, value);
        }

        public Camera3DSimpleView()
        {
            InitializeComponent();

        }

        private bool _is3D = false;
        private show_3D _3D = new show_3D();
        public int _width = 3200;
        public int _height = 8000;
        public double _resolutionX = 0.012;
        public double _resolutionY = 0.01;
        private Task _taskShow3D;
        private MHalcon _mHalcon = new MHalcon();
        private Show3DHelper _show3DHelper = new Show3DHelper();
        public HWindow _2DWindow => this.HSmartWindowControl.HalconWindow;
        public HWindow _3DWindow => this.MyHWindowControl.HalconWindow;
        private void Snap_ToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                ToggleButton toggleButton = sender as ToggleButton;
                if (toggleButton.IsChecked == true)
                {
                    if (this.LineMeasureLaser != null)
                    {
                        _currentData = new float[] { };
                        this.LineMeasureLaser.LineLaserDataCallBackEvent -= LineMeasureLaser_LineLaserDataCallBackEvent;
                        this.LineMeasureLaser.LineLaserDataCallBackEvent += this.LineMeasureLaser_LineLaserDataCallBackEvent; ; ;
                        this.LineMeasureLaser.SetTrggerSource(ELineLaserTriggerSource.Software);
                        this.LineMeasureLaser.StartMeasure();
                    }
                }
                else
                {
                    if (this.LineMeasureLaser != null)
                    {
                        this.LineMeasureLaser.LineLaserDataCallBackEvent -= LineMeasureLaser_LineLaserDataCallBackEvent;
                        this.LineMeasureLaser.StopMeasure();
                    }

                }
            }, "开始采集", true);
        }
   

      
        private float[] _currentData = new float[]{};
        public HObject ho_ImageHeight = new HObject();
        private void LineMeasureLaser_LineLaserDataCallBackEvent(object arg1, float[] arg2, Vision.Core.PointCloudHead head)
        {
            int height = head._height;
            
            if (arg2 == null || arg2.Length == 0)
                return;
            int oldLength = _currentData.Length;
            int datalength = arg2.Length;
            Array.Resize(ref _currentData, oldLength + datalength);
            Array.Copy(arg2, 0, _currentData, oldLength, datalength);

            if (_currentData.Length / head._width == head._height)
            {

                double resolutionY = 1;
                this.Dispatcher.Invoke(() =>
                resolutionY = this.LineMeasureLaser.LaserParam.ProfileData_YPitch / this.LineMeasureLaser.LaserParam.ProfileData_XPitch);
                using (PinnedObject pinGrayData = new PinnedObject(_currentData))
                {
                    this._height = head._height;
                    this._width = head._width;
                    this._resolutionX = head._resolutionX;
                    this._resolutionY = head._resolutionY;

                    HOperatorSet.GenImage1(out ho_ImageHeight, "real", head._width, head._height, pinGrayData.Pointer);
                   // HOperatorSet.ZoomImageSize(ho_ImageHeight, out HObject imageZoom, head._width, head._height, "bilinear");
                    this.Dispatcher.Invoke(() =>
                    {
                        this.Show2DImg(head._width, head._height);
                    });

                }

                using (StreamWriter sw = new StreamWriter("D:\\img3DData.csv", false))
                {
                    for (int i = 0; i < head._height; i++)
                    {
                        StringBuilder sb = new StringBuilder();
                        for (int j = 0; j < head._width; j++)
                        {
                            sb.Append($"{_currentData[i * head._width + j]},");
                        }
                        sw.WriteLine(sb);
                    }
                }
            }
             
        }


        private void SaveImg_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (ho_ImageHeight != null && !MHalcon.IsHObjectEmpty(ho_ImageHeight))
                HOperatorSet.WriteImage(ho_ImageHeight, "tiff", 0, $"D://Img3D1");
            else MessageBoxHelper.ShowError("请先采图！");
        }

        private void ThreeD_TwoD_ToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                if (toggleButton.IsChecked == true)
                {
                    this._is3D = true;
                    Show3D();
                }
                else
                {
                    show_3D.ExitLoop = true;
                    this._is3D = false;
                }
            }
        }

        private void Show3D()
        {
            this.ShowAndTrasfer3D(0, 180, 90);
        }

        private void Show2D_Click(object sender, RoutedEventArgs e)
        {
            if (ho_ImageHeight != null && !MHalcon.IsHObjectEmpty(ho_ImageHeight))
                this.Show2DImg(this._width, this._height);
            else MessageBoxHelper.ShowError("请先采图！");
        }

        private void Read3DData_Click(object sender, RoutedEventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "文本文件(*.csv)|*.csv";  //设置文件过滤
                dlg.Multiselect = false;              //禁止多选
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string fileName = dlg.FileName;
                    ReadCsvAndSaveImg(fileName);
                }
            }
        }
        private void ReadCsvAndSaveImg(string fileName)
        {
            int rowsCount = 0;
            int colsCount = 0;
            List<float> floatLists = new List<float>();
            using (StreamReader sr = new StreamReader(fileName))
            {
                while (true)
                {
                    string line = sr.ReadLine();
                    if (line == null) break;
                    rowsCount++;

                    string substring = line.Substring(0, line.Length - 2);
                    string[] ss = substring.Split(',');
                    float[] lineData = new float[ss.Length];
                    colsCount = ss.Length;

                    for (int i = 0; i < ss.Length; i++)
                    {
                        lineData[i] = float.Parse(ss[i]);
                    }
                    floatLists.AddRange(lineData);
                }
            }

            float[] lineDatalist = floatLists.ToArray();
            PointCloudHead head = new PointCloudHead() { _height = rowsCount, _width = colsCount, _resolutionX = 1, _resolutionY = 1 };
            this._width = colsCount;
            this._height = rowsCount;
            using (PinnedObject pinRealData = new PinnedObject(lineDatalist))
            {
                HOperatorSet.GenImage1(out ho_ImageHeight, "real", head._width, head._height, pinRealData.Pointer);
                Show2DImg(head._width, head._height);
            }
        }

        private async void Show2DImg(int width, int height)
        {
            if (this.MyTabControl.SelectedIndex != 0)
            {
                this.MyTabControl.SelectedIndex = 0;
                await Task.Delay(100); // 等待界面更新
            }


            HObject imageGray;
;
            HOperatorSet.GenEmptyObj(out imageGray);

            try
            {
                this._2DWindow.ClearWindow();
                HOperatorSet.SetSystem("width", width);
                HOperatorSet.SetSystem("height", height);
                this.WindowControl_Resize(_2DWindow, width, height);
                if (this.IsGrayImage())
                {
                    this._mHalcon.ImgRealToByte(-100, 100, ho_ImageHeight, out  imageGray);
                    this._2DWindow.DispObj(imageGray);
                }
                else
                    this._2DWindow.DispObj(ho_ImageHeight);
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                imageGray.Dispose(); 
            }
      
        }

        private void WindowControl_Resize(HWindow hWindow, int width,int height)
        {
            //获取窗口控件的宽度和高度
            int windowWidth = (int)HSmartWindowControl.Width;
            int windowHeight = (int)HSmartWindowControl.Height;

            //计算图像和窗口的宽高比
            double windowAspectRatio = (double)windowWidth / windowHeight;
            double imageAspectRatio = (double)Width / height;

            // 根据宽高比计算显示区域，确保图像比例不变
            int partWidth, partHeight;
            if (imageAspectRatio > windowAspectRatio)
            {
                //图像更宽，限制宽度，调整高度
                partWidth = width;
                partHeight = (int)(width / windowAspectRatio);
            }
            else
            {
                //图像更高，限制高度，调整宽度
                partHeight = height;
                partWidth = (int)(height * windowAspectRatio);
            }

            //设置Halcon窗口的显示区域，使其包含完整图像的居中部分
            int partOffsetX = (partWidth - width) / 2;
            int partOffsetY = (partHeight - height) / 2;
            HOperatorSet.SetPart(hWindow, -partOffsetY, -partOffsetX, partHeight - partOffsetY - 1, partWidth - partOffsetX - 1);
        }

        private bool IsGrayImage()
        {
            if (this.GrayImageBtn.IsChecked == true)
                return true;
            else return false;
        }

        public async Task ShowAndTrasfer3D(double x,double y,double z)
        {
            if (this.MyTabControl.SelectedIndex != 1)
            {
                this.MyTabControl.SelectedIndex = 1;
                await Task.Delay(100); // 等待界面更新
            }

            PointCloudHead head = new PointCloudHead() {
                _height = this._height,
                _width = this._width,
                _resolutionX = this._resolutionX,
                _resolutionY = this._resolutionY,
                _resolutionZ = 1 };

            this._3DWindow.ClearWindow();
            _show3DHelper.ShowAndTrasfer3D(this._3DWindow, head, ho_ImageHeight, x, y, z);


            //if (ho_ImageHeight != null && !MHalcon.IsHObjectEmpty(ho_ImageHeight)) { }
            //else
            //{
            //    MessageBoxHelper.ShowError("请先采图！");
            //    return;
            //} 

            //if (this._taskShow3D == null || this._taskShow3D.IsCompleted)
            //{
            //    show_3D.ExitLoop = false;

            //    _3D.hv_ExpDefaultWinHandle = this._3DWindow;

            //    {

            //        HTuple hv_Width, hv_Height;
            //        HTuple hv_resolutionX = new HTuple(), hv_resolutionY = new HTuple(), hv_resolutionZ = new HTuple();
            //        HTuple hv_value = new HTuple(), hv_GenParamName = new HTuple();
            //        HTuple hv_GenParamValue = new HTuple(), hv_Pose = new HTuple();
            //        HTuple hv_SampledObjectModel3D = new HTuple();
            //        HObject ho_ImageX, ho_ImageY, ho_ImageZ;
            //        HOperatorSet.GenEmptyObj(out ho_ImageX);
            //        HOperatorSet.GenEmptyObj(out ho_ImageY);
            //        HOperatorSet.GenEmptyObj(out ho_ImageZ);
            //        hv_Height = this._height;
            //        hv_Width = this._width;
            //        hv_resolutionX = this._resolutionX;
            //        hv_resolutionY = this._resolutionY;

            //        hv_resolutionZ = 1;



            //        HOperatorSet.ScaleImage(ho_ImageHeight, out ho_ImageZ, hv_resolutionZ, 0);
            //        HOperatorSet.Threshold(ho_ImageZ, out HObject ho_Regions, -100, 100);

            //        HOperatorSet.MinMaxGray(ho_Regions, ho_ImageZ, 0, out HTuple min, out HTuple max, out HTuple range);
            //        HOperatorSet.ReduceDomain(ho_ImageZ, ho_Regions, out ho_ImageZ);
            //        ho_ImageX.Dispose();
            //        HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageX, "real", hv_resolutionX,
            //            0, 0, 0, 0, hv_Width, hv_Height);
            //        ho_ImageY.Dispose();
            //        HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageY, "real", 0, hv_resolutionY,
            //            0, 0, 0, hv_Width, hv_Height);

            //        HOperatorSet.XyzToObjectModel3d(ho_ImageX, ho_ImageY, ho_ImageZ, out HTuple hv_ObjectModel3D1);

            //        HOperatorSet.SampleObjectModel3d(hv_ObjectModel3D1, "fast", 0.1, new HTuple(), new HTuple(), out hv_SampledObjectModel3D);

            //        HDevWindowStack.Push(this._3DWindow);
            //        HOperatorSet.TupleRad(x, out HTuple radX);
            //        HOperatorSet.TupleRad(y, out HTuple radY);
            //        HOperatorSet.TupleRad(z, out HTuple radZ);
            //        HOperatorSet.CreatePose(0, 0, 0, x, y, z, "Rp+T", "gba", "point", out HTuple Pose);
            //        HOperatorSet.RigidTransObjectModel3d(hv_SampledObjectModel3D, Pose, out HTuple objectModel3DRigidTrans);
            //        HOperatorSet.GetObjectModel3dParams(objectModel3DRigidTrans, "point_coord_z", out HTuple Zpoints);
            //        HOperatorSet.TupleMax(Zpoints, out max);
            //        HOperatorSet.TupleMin(Zpoints, out min);

            //        hv_GenParamName.Dispose();
            //        hv_GenParamName = new HTuple();
            //        hv_GenParamName[0] = "lut";
            //        hv_GenParamName[1] = "color_attrib";
            //        hv_GenParamName[2] = "light_position";
            //        hv_GenParamName[3] = "disp_pose";
            //        hv_GenParamName[4] = "alpha";
            //        hv_GenParamName[5] = "color_attrib_start";
            //        hv_GenParamName[6] = "color_attrib_end";

            //        hv_GenParamValue.Dispose();
            //        hv_GenParamValue = new HTuple();
            //        hv_GenParamValue[0] = "color2";
            //        hv_GenParamValue[1] = "coord_z";
            //        hv_GenParamValue[2] = "0.0 0.0 -0.3 0.5";
            //        hv_GenParamValue[3] = "true";
            //        hv_GenParamValue[4] = 0.9;
            //        hv_GenParamValue[5] = min;
            //        hv_GenParamValue[6] = max;
        
            //        this._taskShow3D = Task.Run(() =>
            //        {
            //            _3DWindow?.ClearWindow();
            //            _3D.visualize_object_model_3d(_3D.hv_ExpDefaultWinHandle, objectModel3DRigidTrans, new HTuple(),
            //                        new HTuple(), hv_GenParamName, hv_GenParamValue, 20, 17,
            //                        15, out HTuple hv_PoseOut);
            //        });

            //    }
            //}
            //else
            //{
            //    MessageBoxHelper.ShowMessage("请停止显示"); 
            //}

           
        }

        public void Stop3D()
        {
            show_3D.ExitLoop = true;
        }
    }
}
