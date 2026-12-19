using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AGVDownCamLocateModule : HardwareModuleWithMulitAxisAndCam
    {
        public AGVDownCamLocateModule()
        {
            Name = "AGVDownCamLocateModule";
            DisplayName = "AGV下相机产品定位模块";
        }

        private DemoUIBase _demoUIBase = null;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                {
                    _demoUIBase = new AGVDownCamLocateModuleDemoView(this);
                }
               this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        protected const string CategoryAGVDownCamLocate = nameof(CategoryAGVDownCamLocate);

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();

        [XmlIgnore]
        public HWindow HDownCamWindow;

        [XmlIgnore]
        public Func<bool> AlgorithmEditHandler { get; set; }

        [Browsable(true)]
        [DisplayName("下相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames", WindowTitle = "选择相机")]
        public string DownCamCameraName { get; set; } = "AGV_DownCam";

        [XmlIgnore]
        public CameraBase DownCamCamera { get; set; }

        [Browsable(true)]
        [DisplayName("下相机标定名称")]
        public string DownCamConverterName { get; set; } = "AGV_DownCam";

        [XmlIgnore]
        public CoordConverterHalcon DownCamConverter { get; set; }

        [Browsable(true)]
        [DisplayName("RX轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames", WindowTitle = "选择轴")]
        public string AxisRXName { get; set; }

        [Browsable(true)]
        [DisplayName("RY轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames", WindowTitle = "选择轴")]
        public string AxisRYName { get; set; }

        [XmlIgnore]
        public AxisBase AxisRX { get; set; }

        [XmlIgnore]
        public AxisBase AxisRY { get; set; }

        public AxisPosCollection AGVDownCamLocatePosxyz { get; set; } = new AxisPosCollection() { PosName = "下相机拍照位置", AxisNum = 6 };

        public CameraCommmonParam DownCamCameraCommmonParam { get; set; } = new CameraCommmonParam();

        public AlgorithmGetProductPose DownCamAlgorParam { get; set; } = new AlgorithmGetProductPose();

        [XmlIgnore]
        public string AGVDownCamLocateAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "AGVDownCamLocate");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string AGVDownCamLocateAlgorParamModelPath => Path.Combine(AGVDownCamLocateAlgorParamPath, MHalcon.ModelFileName);

        [ShowParameter(Category = CategoryAGVDownCamLocate, Order = 1)]
        public ParamDataItenNum ProductVisionOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "X允许偏差", DecimalPlaces = 3, Min = 0, Value = 0.5 };

        [ShowParameter(Category = CategoryAGVDownCamLocate, Order = 2)]
        public ParamDataItenNum ProductVisionOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "Y允许偏差", DecimalPlaces = 3, Min = 0, Value = 0.5 };

        [ShowParameter(Category = CategoryAGVDownCamLocate, Order = 3)]
        public ParamDataItenNum ProductVisionOffsetThresholdR { get; set; } = new ParamDataItenNum { Label = "角度允许偏差", DecimalPlaces = 3, Min = 0, Value = 1 };

        [ShowParameter(Category = CategoryAGVDownCamLocate, Order = 4)]
        public ParamDataItemBool IsRegistVisionPos { get; set; } = new ParamDataItemBool { Label = "注册视觉基准", Value = false };

        [Buttonable("产品定位", Category = CategoryAGVDownCamLocate, Order = 5)]
        public void ProductLocateForBtn()
        {
            Reset();
            ProductLocate();
            //ShowNGProduct();
        }
      
        public ObservableCollection<ProductPoseResult> VisionBaseResults { get; set; } = new ObservableCollection<ProductPoseResult>();

        [XmlIgnore]
        public ObservableCollection<AGVDownCamResult> VisionCompareResults { get; set; } = new ObservableCollection<AGVDownCamResult>();

        [XmlIgnore]
        public bool IsVisionOK { get; private set; }

        public override bool Create()
        {
            base.Create();

            AGVDownCamLocatePosxyz.AxisList = new ObservableCollection<AxisPos>();
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "RX", Pos = 0 });
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "RY", Pos = 0 });
            AGVDownCamLocatePosxyz.AxisList.Add(new AxisPos() { AxisName = "RZ", Pos = 0 });

            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = Parent as HardwareStationBase;

            AxisRX = MotionCard.GetAxis(AxisRXName) as AxisBase;
            AxisRY = MotionCard.GetAxis(AxisRYName) as AxisBase;

            HardWaresAndParams.DeviceComponents.Add(AxisRX);
            HardWaresAndParams.DeviceComponents.Add(AxisRY);

            CameraBaseList.Clear();

           List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
            DownCamCamera = devices.First(d => d.Name == DownCamCameraName) as CameraBase;

            CameraBaseList.Add(DownCamCamera);

            return rtn;
        }

        public override bool Initialize()
        {
            bool rtn = base.Initialize();

            AGVDownCamLocatePosxyz.AxisList[0].Axis = AxisX;
            AGVDownCamLocatePosxyz.AxisList[1].Axis = AxisY;
            AGVDownCamLocatePosxyz.AxisList[2].Axis = AxisZ;
            AGVDownCamLocatePosxyz.AxisList[3].Axis = AxisRX;
            AGVDownCamLocatePosxyz.AxisList[4].Axis = AxisRY;
            AGVDownCamLocatePosxyz.AxisList[5].Axis = AxisR;

            HardWaresAndParams.AxisPosCollections.Add(AGVDownCamLocatePosxyz);
            AddCommandAndParam(_commands, _paramItems, "通用", CategoryCommon);
            AddCommandAndParam(_commands, _paramItems, "下相机定位", CategoryAGVDownCamLocate);

            InitializeDownCamConverter();
            InitializeCamAlgor();

            CameraAndConverterDic[DownCamCamera] = DownCamConverter;

            return rtn;
        }

        private void InitializeDownCamConverter()
        {
            DownCamConverter = new CoordConverterHalcon();
            DownCamConverter.Initialize(DownCamConverterName);
        }

        private void InitializeCamAlgor()
        {
            DownCamAlgorParam.AlgorParamPath = AGVDownCamLocateAlgorParamPath;
            DownCamAlgorParam.MHalcon = MHalcon;
            DownCamAlgorParam.SelfConverterHalcon = DownCamConverter;
            DownCamAlgorParam.IsConverter.Value = true;
            DownCamAlgorParam.Ini();
        }

        public void SetHWindow(HWindow downCamWindow) => HDownCamWindow = downCamWindow;

        public bool MoveToDownCamPos()
        {
            bool rtn = false;

            rtn = this.AxisZ.GetEncRule(out double pos);
            if (rtn && (pos < this.ZSafePos))
            {
                this.MoveToSafeZ();
            }

            if (rtn) rtn = MoveTo(AGVDownCamLocatePosxyz);

            return rtn;
        }

        MImage _downCamImage = null;
        public bool ProductLocate(bool isMove = true)
        {
            bool rtn = true;

            if (rtn && isMove) rtn = MoveToDownCamPos();
            if (rtn) rtn = DownCamCameraCommmonParam.SetCommonParamToCamera(DownCamCamera);

            string camName = this.DisplayName + "下复检相机";
            var cam = DownCamCamera;

            _downCamImage = null;

            if (rtn)
            {
                for (int i = 0; i < _errExTimes; i++)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;

                    Thread.Sleep(InPosWaitTime);

                    _downCamImage = GetImage(i, camName, cam);
                    if (_downCamImage == null) continue;

                    if (DownCamAlgorParam.IsDrawInspectRect.Value || DownCamAlgorParam.IsDrawLineRoi.Value)
                        return Application.Current.Dispatcher.Invoke(() => AlgorithmEditHandler?.Invoke() == true);

                    rtn = DownCamCalculate(_downCamImage);
                    if (rtn) break;
                }
            }

            if (_downCamImage == null || !rtn) return false;

            if (DownCamAlgorParam.IsSetModel.Value || DownCamAlgorParam.IsOnlyModel.Value) return true;

            if (IsRegistVisionPos.Value)
            {
                SaveVisionBase();
                IsRegistVisionPos.Value = false;
                Save();
            }
            else
                rtn = CompareVisionResult();

            return rtn;
        }

        private bool DownCamCalculate(MImage downCamImage)
        {
            DownCamAlgorParam.CurrentTpPos = GetCurrentPosXY();
            HObject hImage = downCamImage.Bitmap.Bitmap2HObjectBpp8();

            Application.Current.Dispatcher.Invoke(() =>
            {
                DownCamAlgorParam.GetFeaturePoint(HDownCamWindow, downCamImage.Bitmap.Bitmap2HObjectBpp8(), out _, out _, out _);
            });
            return DownCamAlgorParam.Results.Count == DownCamAlgorParam.ProductNum.Value && DownCamAlgorParam.Results.All(result => result.IsOK);
        }


        private void SaveVisionBase()
        {
            VisionBaseResults.Clear();
            foreach (ProductPoseResult result in DownCamAlgorParam.Results) VisionBaseResults.Add(result.Clone());
        }

        private bool CompareVisionResult()
        {
            Application.Current.Dispatcher.Invoke(() => VisionCompareResults.Clear());

            if (DownCamAlgorParam.Results.Count != VisionBaseResults.Count){ return false; }

            for (int i = 0; i < DownCamAlgorParam.Results.Count; i++)
            {
                AGVDownCamResult result = DownCamAlgorParam.Results[i] - VisionBaseResults[i];

                result.IsOK &= Math.Abs(result.TopOffsetX) <= ProductVisionOffsetThresholdX.Value &&
                               Math.Abs(result.TopOffsetY) <= ProductVisionOffsetThresholdY.Value &&
                               Math.Abs(result.BottomOffsetX) <= ProductVisionOffsetThresholdX.Value &&
                               Math.Abs(result.BottomOffsetY) <= ProductVisionOffsetThresholdY.Value &&
                               Math.Abs(result.AngleOffset) <= ProductVisionOffsetThresholdR.Value;

                Application.Current.Dispatcher.Invoke(() => VisionCompareResults.Add(result));
            }

            IsVisionOK = VisionCompareResults.All(result => result.IsOK);

            return IsVisionOK;
        }
        //private void ShowNGProduct()
        //{
        //    List<int> ngProducts = VisionCompareResults.Where(result => !result.IsOK).Select(result => result.ProductIndex).ToList();
        //    if (ngProducts.Count == 0) return;
        //    Parent.ShowWarnMessageBox($"产品{string.Join("、", ngProducts)}公差NG，请人工取出！");
        //}
    }
}