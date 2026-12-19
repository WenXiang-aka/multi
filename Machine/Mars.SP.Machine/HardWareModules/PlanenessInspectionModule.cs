using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using Mars.SP.Vision.TwoDView;
using Microsoft.Win32;
using Prism.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class PlanenessInspectionModule : HardwareModuleBase
    {
        public PlanenessInspectionModule()
        {
            this.Name = "PlanenessInspectionModule";
            this.DisplayName = "平面度检测模块";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new PlanenessInspectionModuleDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public event Action ShowCamWindowEvent;
        public void ShowCamWindow() => ShowCamWindowEvent?.Invoke();

        [Browsable(true)]
        [DisplayName("3D相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetMeasureLineLaser", WindowTitle = "选择3D相机")]
        public string ThreeDCameraName { get; set; } = string.Empty;

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemInt ScanProductNum { get; set; } = new ParamDataItemInt { Label = "扫描产品数", Min = 0, Value = 0 };

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemInt ProductAllScanLength { get; set; } = new ParamDataItemInt { Label = "总扫描长度", Min = 0, Value = 0, IsReadOnly = true };
        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemInt OverTimeSecond { get; set; } = new ParamDataItemInt { Label = "超时时间（s）", Min = 0, Value = 10 };

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemBool IsDemoMode { get; set; } = new ParamDataItemBool { Label = "Demo模式",Value = false };

        [XmlIgnore]
        public HWindow HalconDrawObjWindow { get; set; }
        [XmlIgnore]
        public HWindow Halcon3DWindow { get; set; }

        public HDrawObjList PlaneDrawObjList { get; set; } = new HDrawObjList() { Name = "平台ROI列表" };
        public HDrawObjList TargetDrawObjList { get; set; } = new HDrawObjList() { Name = "测量目标ROI列表" };

        [XmlIgnore]
        public ObservableCollection<HDrawObjList> HDrawRoIList { get; set; }

        public event Action<HDrawObjList, HObject> HDrawRoIListSelectedChangeEvent;
        public void HDrawRoIListSelectedChangeAction(HDrawObjList hDrawObjList, HObject img) => this.HDrawRoIListSelectedChangeEvent?.Invoke(hDrawObjList, img);


        private HDrawObjList _currentROI;
        public HDrawObjList CurrentROI
        {
            get => this._currentROI;
            set
            {
                UpdateProperty(ref this._currentROI, value);
                if (this._currentROI != null && this.CurrentItemData != null)
                    this.HDrawRoIListSelectedChangeAction(this._currentROI, this.CurrentItemData?.ho_HightImg);      
            }
        }

        [XmlIgnore]
        public LineMeasureLaserBase ThreeDCamera { get; set; }

        [XmlIgnore]
        public string AlgorParamPath
        {
            get
            {
                string path = Path.Combine(_moduleFilePath + "AlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string CamAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "_2DPostionAlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string CamAlgorParamModelPath => Path.Combine(CamAlgorParamPath, this._mHalcon.ModelFileName);
        public AlgorithmGetRectCenter CamAlgorParam { get; set; } = new AlgorithmGetRectCenter();

        public MeasurePlanenessParameter MeasurePlanenessParam { get; set; } = new MeasurePlanenessParameter();

        [XmlIgnore]
        public double TrigInterval => this.ThreeDCamera == null ? 0.001 : this.ThreeDCamera.LaserParam.ProfileData_YPitch;

        [XmlIgnore]
        public double PointInterval => this.ThreeDCamera == null ? 0.001 : this.ThreeDCamera.LaserParam.ProfileData_XPitch;
        protected int _errExTimes = 3;
        private float[] _currentData = new float[] { };
        private MHalcon _mHalcon = new MHalcon();

        public ObservableCollection<LineMeasureLaserItemData> LineMeasureLaserItemDataList { get; set; } = new ObservableCollection<LineMeasureLaserItemData>();

        [XmlIgnore]
        public bool IsScaned = false;

        private Queue<LineMeasureLaserItemData> _laserItemDataQueue = new Queue<LineMeasureLaserItemData>();

        private LineMeasureLaserItemData _currentProductData = null;

        private LineMeasureLaserItemData _currentItemData = null;
        public LineMeasureLaserItemData CurrentItemData
        {
            get { return _currentItemData; }
            set { UpdateProperty(ref _currentItemData, value); }
        }

        private Queue<LineMeasureLaserItemData> _planenessCalculateQueue = new Queue<LineMeasureLaserItemData>();

        [XmlIgnore]
        public PointXYR PointXYR { get; set; }

        private PointXYR _basePointXYR = new PointXYR();
        public PointXYR BasePointXYR
        {
            get => this._basePointXYR;
            set { UpdateProperty(ref this._basePointXYR, value); }
        }

        private HImage _currentImage;
        [XmlIgnore]
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }

        [XmlIgnore]
        public HTuple Hom_2D { get; set; }
        [XmlIgnore]
        public HTuple Hom_2D_Interval { get; set; }
        public override bool IniHardware()
        {
            this.HardWaresAndParams.DeviceComponents.Clear();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == ThreeDCameraName);
                ThreeDCamera = device as LineMeasureLaserBase;
                if (ThreeDCamera == null)
                    throw new ArgumentNullException(nameof(ThreeDCamera), "MotionCard cannot be null.");
            }

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();
            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);

            this.CamAlgorParam.AlgorParamPath = CamAlgorParamPath;
            this.CamAlgorParam.MHalcon = new MHalcon();
            this.CamAlgorParam.Initialize();

            this.HDrawRoIList = new ObservableCollection<HDrawObjList> { PlaneDrawObjList, TargetDrawObjList };
            return true;
        }

        private bool _isRegisterBasePos = false;

        public void RegisterBasePos()
        {
            if (this.CurrentItemData != null && !MHalcon.IsHObjectEmpty(this.CurrentItemData.ho_HightImg))
            {
                this._mHalcon.ImgRealToByte(-100, 100, this.CurrentItemData.ho_HightImg, out HObject imageGray);
                this.PostionAlgorCalulate(imageGray);

                if (this.IsPositonExcuteSucceed )
                    this.BasePointXYR = this.PointXYR;
            }
        }

        public void CalculateCurrentProductPlaneness()
        {
            if (this.CurrentItemData != null && !MHalcon.IsHObjectEmpty(this.CurrentItemData.ho_HightImg))
            {
                PosAndCalPaneness(CurrentItemData);
            }
        }

        private void PosAndCalPaneness(LineMeasureLaserItemData lineMeasureLaserItemData)
        {
            this._mHalcon.ImgRealToByte(-100, 100, lineMeasureLaserItemData.ho_HightImg, out HObject imageGray);
            this.PostionAlgorCalulate(imageGray);
            this.CalculateOneProductPlaneness(lineMeasureLaserItemData);
        }

        private void WindowControl_Resize(HWindow hWindow, int width, int height)
        {
            //获取窗口控件的宽度和高度
            int windowWidth = (int)1000;
            int windowHeight = (int)600;

            //计算图像和窗口的宽高比
            double windowAspectRatio = (double)windowWidth / windowHeight;
            double imageAspectRatio = (double)width / height;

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

        public void PrepareMeasere()
        {
            var hom = MHalcon.GetHomMat2D(this.BasePointXYR.X, this.BasePointXYR.Y, BasePointXYR.R);
            this.Hom_2D = hom.hv_HomMat2D;
            this.Hom_2D_Interval = hom.hv_HomMat2DInvert;

            this._laserItemDataQueue = new Queue<LineMeasureLaserItemData>(LineMeasureLaserItemDataList);
            this.ThreeDCamera.SetTrggerSource(ELineLaserTriggerSource.Software);
            this.ThreeDCamera.LineLaserDataCallBackEvent += ThreeDCamera_LineLaserDataCallBackEvent;
        }

        private void ThreeDCamera_LineLaserDataCallBackEvent(object arg1, float[] arg2, Vision.Core.PointCloudHead head)
        {

            int height = head._height;

            if (arg2 == null || arg2.Length == 0)
                return;
            int oldLength = _currentData.Length;
            int datalength = arg2.Length;
            Array.Resize(ref _currentData, oldLength + datalength);
            Array.Copy(arg2, 0, _currentData, oldLength, datalength);

            if (this._currentProductData == null ||
                (this._currentProductData != null && this._currentProductData.Data.Length == this._currentProductData.ScanNum))
            {
                if (this._laserItemDataQueue.Count > 0)
                {
                    this._currentProductData = this._laserItemDataQueue.Dequeue();
                }
            }

            if (this._currentProductData != null)
            {
                int scanDataLength = this._currentProductData.ScanNum * head._width;
                if (_currentData.Length >= scanDataLength)
                {
                    this._currentProductData.Data = new float[scanDataLength];
                    Array.Copy(_currentData, 0, this._currentProductData.Data, 0, scanDataLength);
                    if (_currentProductData.Enble)
                    {
                        _currentProductData.Head = new PointCloudHead();
                        _currentProductData.Head._height = this._currentProductData.ScanNum;
                        _currentProductData.Head._width = head._width;
                        _currentProductData.Head._resolutionX = head._resolutionX;
                        _currentProductData.Head._resolutionY = head._resolutionY;
                        using (PinnedObject pinGrayData = new PinnedObject(this._currentProductData.Data))
                        {
                            HOperatorSet.GenImage1(out this._currentProductData.ho_HightImg, "real",
                                _currentProductData.Head._width, _currentProductData.Head._height, pinGrayData.Pointer);
                            _planenessCalculateQueue.Enqueue(this._currentProductData.Clone());
                        }
                    }

                    if (this._laserItemDataQueue.Count > 0)
                    {
                        this._currentProductData = this._laserItemDataQueue.Dequeue();

                        if (_currentData.Length == scanDataLength)
                        {

                            _currentData = new float[] { };
                        }
                        else
                        {
                            int length = _currentData.Length - scanDataLength;
                            float[] tempData = new float[length];
                            Array.Copy(_currentData, scanDataLength, tempData, 0, length);
                            Array.Resize(ref _currentData, tempData.Length);
                            Array.Copy(tempData, 0, _currentData, 0, tempData.Length);
                        }
                    }
                    
                }
            }
        }

        public void CalulateScanLength()
        {
            if (LineMeasureLaserItemDataList.Count == 0) return;
            foreach (var item in LineMeasureLaserItemDataList)
            {
                //if (item.Enble && (item.ScanStartPos <= 0))
                //{
                //    throw new Exception($"请设置{item.Name}的扫描起始位置和扫描长度");
                //}
            }

            int productNum = LineMeasureLaserItemDataList.Count;
            for (int i = 0; i < productNum; i++)
            {
                LineMeasureLaserItemData data = LineMeasureLaserItemDataList[i];
                if (i == productNum - 1)
                    data.ScanNum = (int)(Math.Abs(data.ScanEndPos - data.ScanStartPos) / this.TrigInterval);
                else
                    data.ScanNum = (int)(Math.Abs(LineMeasureLaserItemDataList[i + 1].ScanStartPos - data.ScanStartPos) / this.TrigInterval);
            }

            this.ProductAllScanLength.Value = (int)(Math.Abs(LineMeasureLaserItemDataList[productNum - 1].ScanEndPos - LineMeasureLaserItemDataList[0].ScanStartPos) / this.TrigInterval);

            if (this.ProductAllScanLength.Value % this.ThreeDCamera.LaserParam.CalBackNum != 0)
            {
                throw new Exception($"总扫描长度必须是回调点数{this.ThreeDCamera.LaserParam.CalBackNum}的整数倍");
            }
        }

        private Stopwatch sw = new Stopwatch();


        public bool StartScan()
        {
            this._laserItemDataQueue = new Queue<LineMeasureLaserItemData>(LineMeasureLaserItemDataList);
            this._planenessCalculateQueue.Clear();
            this._currentProductData = null;
            this._currentData = new float[] { };
            if (this.IsDemoMode.Value == true)
            {
                OpenFileDialog dlg = new OpenFileDialog();

                dlg.Filter = "文本文件(*.csv)|*.csv";  //设置文件过滤
                dlg.Multiselect = false;              //禁止多选
                if (dlg.ShowDialog() == true)
                {
                    string fileName = dlg.FileName;
                    ReadCsvData(fileName);
                }

                this.Parent.ShowInfoMessageBox("读取完成！");
            }
            else
            {
                if (ThreeDCamera == null)
                    throw new ArgumentNullException(nameof(ThreeDCamera), "MotionCard cannot be null.");
                this.CalulateScanLength();

                ThreeDCamera.LaserParam.ScanNum = this.ProductAllScanLength.Value;
                sw.Restart();

                ThreeDCamera.StartMeasure();
            }
            
            return true;
        }



        private void ReadCsvData(string fileName)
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

                    string substring = line.Substring(0, line.Length);
                    string[] ss = substring.Split(',');
                    float[] lineData = new float[ss.Length];
                    colsCount = ss.Length;

                    for (int i = 0; i < ss.Length; i++)
                    {
                        lineData[i] = float.Parse(ss[i]);
                    }
                    floatLists.AddRange(lineData);
                    if (rowsCount % 100 == 0)
                    {
                        PointCloudHead pointCloudHead = new PointCloudHead
                        {
                            _width = colsCount,
                            //_height = (int)height,
                            _resolutionX = this.PointInterval,
                            _resolutionY = this.TrigInterval,
                        };

                        ThreeDCamera_LineLaserDataCallBackEvent(null, floatLists.ToArray(), pointCloudHead);
                        floatLists.Clear();
                    }
                }
            }

            float[] lineDatalist = floatLists.ToArray();
        }

        public bool ScanAndMeasere()

        {
            this.StartScan();
            this.MeasureCalulate();

            sw.Stop();
            return true;
        }


        public bool StopMeasure()
        {
            this._currentData = new float[] { };
            sw.Stop();
            if (ThreeDCamera == null)
                throw new ArgumentNullException(nameof(ThreeDCamera), "MotionCard cannot be null.");
            ThreeDCamera.StopMeasure();
            return true;
        }


        private HTuple allpointcloudHandle, planepointcloudHandle, planeHandle, tragetPointCloudHandle;

        public bool MeasureCalulate()
        {
            bool rtn = true;
            while (_planenessCalculateQueue.Count > 0)
            {
                var data = _planenessCalculateQueue.Dequeue();
                if (!MHalcon.IsHObjectEmpty(data.ho_HightImg))
                {
                    PosAndCalPaneness(data);
                    this.sw.Restart();
                }

                if (this.StateType == Core.StateType.Stoped) break;
                if (this.sw.ElapsedMilliseconds / 1000.0 > this.OverTimeSecond.Value)
                {
                    this.StateType = Core.StateType.Timeout;
                    rtn = false;
                    break;
                }

                Thread.Sleep(100);
            }

            return rtn;
        }

        public void CalculateOneProductPlaneness(LineMeasureLaserItemData itemData)
        {
            var hom1 = MHalcon.GetHomMat2D(this.BasePointXYR.Y, this.BasePointXYR.X, BasePointXYR.R);
            this.Hom_2D = hom1.hv_HomMat2D;
            this.Hom_2D_Interval = hom1.hv_HomMat2DInvert;

            if (PointXYR != null)
            {
                var hom = MHalcon.GetHomMat2D(this.PointXYR.Y, this.PointXYR.X, PointXYR.R);

                HOperatorSet.VectorAngleToRigid(this.BasePointXYR.Y, this.BasePointXYR.X, BasePointXYR.R,
                    this.PointXYR.Y, this.PointXYR.X, PointXYR.R,
                     out HTuple homMat2D);
                this.PlaneDrawObjList.TransfermAllObj(homMat2D);
                this.TargetDrawObjList.TransfermAllObj(homMat2D);

                //方法 2同样适用
                //this.PlaneDrawObjList.TransfermAllObj(Hom_2D_Interval);
                //this.PlaneDrawObjList.TransfermAllObj(hom.hv_HomMat2D, this.PlaneDrawObjList.TransHDrawObjs);
                //this.TargetDrawObjList.TransfermAllObj(Hom_2D_Interval);
                //this.TargetDrawObjList.TransfermAllObj(hom.hv_HomMat2D, this.TargetDrawObjList.TransHDrawObjs);


                _mHalcon.GetPlaneness(HalconDrawObjWindow, itemData.ho_HightImg.Clone(), this.MeasurePlanenessParam, itemData.Head,
                    this.PlaneDrawObjList.GetTransUnionRegion(), this.TargetDrawObjList.GetTransUnionRegion(), out PlanenessData planenessData,
                    out allpointcloudHandle, out planepointcloudHandle, out planeHandle, out tragetPointCloudHandle);
                itemData.PlanenessData = planenessData;
            }
          
        }

        public bool IsPositonExcuteSucceed = false;

  
        public bool PostionAlgorCalulate(HObject hObject)
        {
            bool rtn = true;
            //int num = CamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            //for (int i = 0; i < num; i++)
            {
                if (this.StateType == Core.StateType.Stoped) return false;

                CamAlgorParam.CurrentTpPos = new PointF(0, 0);
                CamAlgorParam.IsConverter.Value = false;
                CamAlgorParam.IsFushionConverter.Value = false;
                CamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false };
                CamAlgorParam.IndexLineList = new List<int>() { 0 };
                double centerX = 0;
                double centerY = 0;
                double phi = 0;
                double centerX1 = 0;
                double centerY1 = 0;
                double phi1 = 0;

                this.IsPositonExcuteSucceed = true;

                Application.Current.Dispatcher.Invoke(() =>
                {
                    CamAlgorParam.GetFeaturePoint(HalconDrawObjWindow, hObject,
                    out centerX1, out centerY1, out phi1);
                });

                if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
                {
                    //SaveImg(tpProductImage, this.DisplayName + "NGtpProduct" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                    //tpProductImage.Bitmap.Dispose();
                    this.IsPositonExcuteSucceed = false;
                    return false;
                }
                else
                {
                    centerX = centerX1;
                    centerY = centerY1;
                    phi = phi1;
                }

                PointXYR = new PointXYR() { X = centerX, Y = centerY, R = phi };
            }

            return rtn;
        }

        public void SetWindow(HWindow _2Dwindow, HWindow _3Dwidow)
        {
            this.HalconDrawObjWindow = _2Dwindow;
            this.Halcon3DWindow = _3Dwidow;
        }

        public void DelHDrawObj(HDrawObj hObject)
        {
            this.TargetDrawObjList.HDrawObjs.Remove(hObject);
            this.PlaneDrawObjList.HDrawObjs.Remove(hObject);
        }


        [Buttonable("计算扫描长度", Category = CategoryCommon, Order = 1)]
        public void CalulateScanLengthForBtn()
        {
            this.CalulateScanLength();
        }

        [Buttonable("定位测试", Category = CategoryCommon, Order = 2)]
        public void PosTestForBtn()
        {
            this._isRegisterBasePos = false;
            this.RegisterBasePos();
        }


        [Buttonable("注册基准位置", Category = CategoryCommon, Order = 2)]
        public void RegisterBasePosForBtn()
        {
            this._isRegisterBasePos = true;
            this.RegisterBasePos();
        }


        [Buttonable("开启扫描", Category = CategoryCommon, Order = 3)]
        public void StartScanForBtn()
        {
            this.StartScan();
        }

        [Buttonable("停止扫描", Category = CategoryCommon, Order = 4)]
        public void StopMeasureForBtn()
        {
            this.StopMeasure();
        }


        [Buttonable("计算当前产品平面度", Category = CategoryCommon, Order = 5)]
        public void CalculateCurrentProductPlanenessForBtn()
        {
            this.CalculateCurrentProductPlaneness();
        }

        [Buttonable("扫描测量", Category = CategoryCommon, Order = 6)]
        public void ScanAndMeasereForBtn()
        {
            this.ScanAndMeasere();
        }

        [Buttonable("保存数据", Category = CategoryCommon, Order = 7)]
        public void SaveLaserDataList()
        {
            string path = LogHelper.Path + $"线扫数据{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            foreach (var item in this.LineMeasureLaserItemDataList)
            {
                float[,] data = item.Data.To2DArray(item.Head._height, item.Head._width);
                data.SaveToCsv(path, true);
            }

            this.Parent.ShowInfoMessageBox("保存完成！");
        }
    }

    public class LineMeasureLaserItemData : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                UpdateProperty(ref _name, value);
            }
        }

        private bool _enble;
        public bool Enble
        {
            get => _enble;
            set
            {
                UpdateProperty(ref _enble, value);
            }
        }

        private double _scanStartPos;
        public double ScanStartPos
        {
            get => _scanStartPos;
            set
            {
                UpdateProperty(ref _scanStartPos, value);
            }
        }

        private double _scanEndPos;

        public double ScanEndPos
        {
            get => _scanEndPos;
            set
            {
                UpdateProperty(ref _scanEndPos, value);
            }
        }

        private int _scanCount = 0;
        public int ScanNum
        {
            get => _scanCount;
            set { UpdateProperty(ref _scanCount, value); }
        }


        [XmlIgnore]
        public float[] Data = new float[] { };
        [XmlIgnore]
        public HObject ho_HightImg = new HObject();
        [XmlIgnore]
        public PointCloudHead Head;

        private PlanenessData _planenessData= new PlanenessData();
        [XmlIgnore]
        public PlanenessData PlanenessData
        {
            get => _planenessData;
            set { UpdateProperty(ref _planenessData, value); }
        }

        public LineMeasureLaserItemData Clone()
        {
            return new LineMeasureLaserItemData()
            {
                Name = this.Name,
                Enble = this.Enble,
                ScanStartPos = this.ScanStartPos,
                ScanEndPos = this.ScanEndPos,
                ScanNum = this.ScanNum,
                Data = this.Data,
                ho_HightImg = this.ho_HightImg,
                Head = this.Head,
                PlanenessData = this.PlanenessData
            };
        }
    }
}
