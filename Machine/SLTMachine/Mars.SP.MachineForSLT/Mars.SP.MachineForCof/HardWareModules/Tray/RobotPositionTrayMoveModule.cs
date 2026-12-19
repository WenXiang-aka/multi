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
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class RobotPositionTrayMoveModule : TrayMoveModule
    {
        public RobotPositionTrayMoveModule()
        {
            this.Name = "RobotPositionTrayMoveModule";
            this.DisplayName = "Robot两点定位Tray模块";
        }


        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RobotPositionTrayMoveModuleDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        [Browsable(true)]
        [DisplayName("Rx轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisRxName { get; set; }
        [XmlIgnore]
        public AxisBase AxisRx { get; set; }

        [Browsable(true)]
        [DisplayName("Ry轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisRyName { get; set; }
        [XmlIgnore]
        public AxisBase AxisRy { get; set; }

        protected const string CategoryTPMark = nameof(CategoryTPMark);
        protected const string CategoryProductTPMark = nameof(CategoryProductTPMark);

        [XmlIgnore]
        public ParamDataAndCommandItemCollection TPMarkDataAndCommandItem { get; set; }

        [XmlIgnore]
        public ParamDataAndCommandItemCollection TProductMarkDataAndCommandItem { get; set; }

        [Browsable(true)]
        [DisplayName("校正平面模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string VerifyPlaneModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("抽屉定位模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string DrawerPosModuleName { get; set; }

        [XmlIgnore]
        public DrawerPosModule DrawerPosModule;

        [XmlIgnore]
        public RobotVerifyPlaneModule VerifyPlaneModule;


        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HTPMarkCamWindow;

        [XmlIgnore]
        public string TPMarkCamAlgorParamPath1
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPMarkCamAlgorParamPath1");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }


        [XmlIgnore]
        public string TPMarkCamAlgorParamModelPath1 => Path.Combine(TPMarkCamAlgorParamPath1, this.MHalcon.ModelFileName);

        [XmlIgnore]
        public HWindow HTPMarkCamWindow2;

        [XmlIgnore]
        public string TPMarkCamAlgorParamPath2
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPMarkCamAlgorParamPath2");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string TPMarkCamAlgorParamModelPath2 => Path.Combine(TPMarkCamAlgorParamPath2, this.MHalcon.ModelFileName);

        [XmlIgnore]
        public string TPProductMarkCamAlgorParamPath1
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPMarkCam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }


        [XmlIgnore]
        public string TPProductMarkCamAlgorParamModelPath1 => Path.Combine(TPProductMarkCamAlgorParamPath1, this.MHalcon.ModelFileName);



        [Browsable(true)]
        [DisplayName("Mark定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string TPMarkCameraName { get; set; } = "TPMarkCameraName";

        [XmlIgnore]
        public CameraBase TPMarkCamera { get; set; }



        [Browsable(true)]
        [DisplayName("夹爪位置标定模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string GripperPosCalibModuleName { get; set; }

        [XmlIgnore]
        public GripperPosCalibModule GripperPosCalibModule;

        public AxisPosCollection CamTPMarkPosxyzr1 { get; set; } = new AxisPosCollection() { PosName = "基准Mark定位位置1", AxisNum = 3 };
        public AxisPosCollection CamTPMarkPosxyzr2 { get; set; } = new AxisPosCollection() { PosName = "基准Mark定位位置2", AxisNum = 3 };

        public SixAxisRobotArmPosCollection BaseCamTPMarkPosxyzr1 { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "Mark定位位置1", AxisNum = 6 };
        public SixAxisRobotArmPosCollection BaseCamTPMarkPosxyzr2 { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "Mark定位位置2", AxisNum = 6 };



        public AxisPosCollection CamTPProductMarkPosxyzr1 { get; set; } = new AxisPosCollection() { PosName = "Mark定位位置1", AxisNum = 3 };

        [XmlIgnore]
        public CoordConverterHalcon TPMarkCamConverter1;
        public AlgorithmGetFeatureCenterByModel TPMarkCamAlgorParam1 { get; set; } = new AlgorithmGetRectCenter();

        [XmlIgnore]
        public CoordConverterHalcon TPMarkCamConverter2;
        public AlgorithmGetFeatureCenterByModel TPMarkCamAlgorParam2 { get; set; } = new AlgorithmGetRectCenter();

        [XmlIgnore]
        public CoordConverterHalcon TPProductMarkCamConverter1;
        public AlgorithmGetFeatureCenterByModel TPProductMarkCamAlgorParam1 { get; set; } = new AlgorithmGetRectCenter();


        [Browsable(true)]
        public string TPMarkCamConverterName1 { get; set; } = "FilmTPCameraCalib";
        [Browsable(true)]
        public string TPMarkCamConverterName2 { get; set; } = "FilmTPCameraCalib";

        [Browsable(true)]
        public string TPProductMarkCamConverterName1 { get; set; }

        public CameraCommmonParam TPMarkCameraCommmonParam1 { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam TPMarkCameraCommmonParam2 { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam TPProductMarkCameraCommmonParam1 { get; set; } = new CameraCommmonParam();


        [ShowParameter(Category = CategoryCommon, Order = 10)]
        public ParamDataItemBool IsUseCam { get; set; } = new ParamDataItemBool { Label = "是否使用相机", Value = true };
        [ShowParameter(Category = CategoryCommon, Order = 10)]
        public ParamDataItemBool IsEnbleSaveImgSnap { get; set; } = new ParamDataItemBool { Label = "保存图片", Value = false };

        [ShowParameter(Category = CategoryTPMark, Order = 10)]
        public ParamDataItemBool IsRegistVisionPos { get; set; } = new ParamDataItemBool { Label = "注册视觉基准", Value = false };
        [ShowParameter(Category = CategoryTPMark, Order = 10)]
        public ParamDataItemBool IsConvertPos { get; set; } = new ParamDataItemBool { Label = "视觉转换", Value = false };

        [ShowParameter(Category = CategoryTPMark, Order = 11)]
        public ParamDataItemBool IsProductPos { get; set; } = new ParamDataItemBool { Label = "产品定位", Value = false };
        [ShowParameter(Category = CategoryTPMark, Order = 12)]
        public ParamDataItenNum VisionOffsetX { get; set; } = new ParamDataItenNum { Label = "视觉X补偿值", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryTPMark, Order = 13)]
        public ParamDataItenNum VisionOffsetY { get; set; } = new ParamDataItenNum { Label = "视觉Y补偿值", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryTPMark, Order = 14)]
        public ParamDataItenNum VisionOffsetR { get; set; } = new ParamDataItenNum { Label = "视觉R补偿值", DecimalPlaces = 3, Min = 0 };


        [ShowParameter(Category = CategoryTPMark, Order = 15)]
        public ParamDataItenNum VisionOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "视觉补偿X阈值", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryTPMark, Order = 16)]
        public ParamDataItenNum VisionOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "视觉补偿Y阈值", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryTPMark, Order = 17)]
        public ParamDataItenNum VisionOffsetThresholdR { get; set; } = new ParamDataItenNum { Label = "视觉补偿R阈值", DecimalPlaces = 3, Min = 0 };

        [ShowParameter(Category = CategoryTPMark, Order = 18)]
        public ParamDataItenNum ProductVisionOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "产品视觉补偿X阈值", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryTPMark, Order = 19)]
        public ParamDataItenNum ProductVisionOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "产品视觉补偿Y阈值", DecimalPlaces = 3, Min = 0 };

        [XmlIgnore]
        public HTuple Hom_2D { get; set; }
        [XmlIgnore]
        public HTuple Hom_2D_Interval { get; set; }
        [XmlIgnore]
        public bool IsMarkCamAlgorExcuteSucceed1 = false;

        [XmlIgnore]
        public bool IsMarkCamAlgorExcuteSucceed2 = false;

        [XmlIgnore]
        public bool IsProductMarkCamAlgorExcuteSucceed1 = false;

        private PointXYR _visionBasePos = new PointXYR();
        public PointXYR VisionBasePos
        {
            get { return _visionBasePos; }
            set { UpdateProperty(ref _visionBasePos, value); }
        }

        private PointXYR _currentVisionPos = new PointXYR();

        public PointXYR CurrentVisionPos
        {
            get { return _currentVisionPos; }
            set { UpdateProperty(ref _currentVisionPos, value); }
        }

        [XmlIgnore]
        public ObservableCollection<AxisPosCollection> MarkAxisPosCollections { get; set; } = new ObservableCollection<AxisPosCollection>();

        public double TrayAngleOffsetRad;

        [Browsable(true)]
        [DisplayName("Robot用户")]
        public short RobotUser { get; set; } = 2;

        [Browsable(true)]
        [DisplayName("Robot工具")]
        public short RobotTool { get; set; } = 0;

        private string _coordStr => $"user={this.RobotUser},tool={this.RobotTool}";

        public override bool Create()
        {
            base.Create();

            CamTPMarkPosxyzr1.AxisList = new ObservableCollection<AxisPos>();
            if (!string.IsNullOrEmpty(AxisXName)) CamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisYName)) CamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisZName)) CamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRName)) CamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "R", Pos = 0 });

            CamTPMarkPosxyzr2.AxisList = new ObservableCollection<AxisPos>();
            if (!string.IsNullOrEmpty(AxisXName)) CamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisYName)) CamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisZName)) CamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRName)) CamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "R", Pos = 0 });


            BaseCamTPMarkPosxyzr1.AxisList = new ObservableCollection<AxisPos>();
            if (!string.IsNullOrEmpty(AxisXName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisYName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisZName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRxName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Rx", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRyName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Ry", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRName)) BaseCamTPMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Rz", Pos = 0 });

            BaseCamTPMarkPosxyzr2.AxisList = new ObservableCollection<AxisPos>();
            if (!string.IsNullOrEmpty(AxisXName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisYName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisZName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRxName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Rx", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRyName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Ry", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRName)) BaseCamTPMarkPosxyzr2.AxisList.Add(new AxisPos() { AxisName = "Rz", Pos = 0 });

            //CamTPProductMarkPosxyzr1.AxisList = new ObservableCollection<AxisPos>();
            //if (!string.IsNullOrEmpty(AxisXName)) CamTPProductMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            //if (!string.IsNullOrEmpty(AxisYName)) CamTPProductMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            //if (!string.IsNullOrEmpty(AxisZName)) CamTPProductMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = 0 });
            //if (!string.IsNullOrEmpty(AxisRName)) CamTPProductMarkPosxyzr1.AxisList.Add(new AxisPos() { AxisName = "R", Pos = 0 });


            return true;
        }

        public override bool IniHardware()
        {
            base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                if (this.MotionCard != null)
                {
                    this.AxisZ = (AxisBase)this.MotionCard.GetAxis(this.AxisZName);
                    if (this.AxisZ != null) this.HardWaresAndParams.DeviceComponents.Add(AxisZ);

                    AxisRx = (AxisBase)MotionCard.GetAxis(AxisRxName);
                    AxisRy = (AxisBase)MotionCard.GetAxis(AxisRyName);

                    if (AxisRx == null || AxisRy == null)
                        throw new Exception("One or more axes are not found in the motion card.");
                }

                this.HardWaresAndParams.DeviceComponents.Remove(AxisR);
                this.HardWaresAndParams.DeviceComponents.Add(AxisRx);
                this.HardWaresAndParams.DeviceComponents.Add(AxisRy);
                this.HardWaresAndParams.DeviceComponents.Add(AxisR);


                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice cam0 = devices.FirstOrDefault(d => d.Name == TPMarkCameraName);
                TPMarkCamera = cam0 as CameraBase;
                if (TPMarkCamera == null)
                    throw new ArgumentNullException(nameof(TPMarkCamera), "TPMarkCamera cannot be null.");
                CameraBaseList.Add(TPMarkCamera);
            }


            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();

            this.VerifyPlaneModule = ModuleManager.Instance.GetModuleByName(this.VerifyPlaneModuleName) as RobotVerifyPlaneModule;
            this.HardwareModuleBaseList.Add(VerifyPlaneModule);
            this.DrawerPosModule = ModuleManager.Instance.GetModuleByName(this.DrawerPosModuleName) as DrawerPosModule;
            this.HardwareModuleBaseList.Add(DrawerPosModule);
            this.GripperPosCalibModule = ModuleManager.Instance.GetModuleByName(this.GripperPosCalibModuleName) as GripperPosCalibModule;
            this.HardwareModuleBaseList.Add(GripperPosCalibModule);

            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.TPMarkDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "Mark定位相机参数操作", CategoryTPMark);
            //CamTPProductMarkPosxyzr1.AxisList[0].Axis = this.AxisX;
            //CamTPProductMarkPosxyzr1.AxisList[1].Axis = this.AxisY;
            //if (CamTPProductMarkPosxyzr1.AxisList.Count == 3)
            //{
            //    if (this.AxisZ != null) CamTPProductMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
            //    if (this.AxisR != null) CamTPProductMarkPosxyzr1.AxisList[2].Axis = this.AxisR;
            //}

            //if (CamTPProductMarkPosxyzr1.AxisList.Count == 4)
            //{
            //    if (this.AxisZ != null) CamTPProductMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
            //    if (this.AxisR != null) CamTPProductMarkPosxyzr1.AxisList[3].Axis = this.AxisR;
            //}

            CamTPMarkPosxyzr1.AxisList[0].Axis = this.AxisX;
            CamTPMarkPosxyzr1.AxisList[1].Axis = this.AxisY;
            if (CamTPMarkPosxyzr1.AxisList.Count == 3)
            {
                if (this.AxisZ != null) CamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) CamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisR;
            }

            if (CamTPMarkPosxyzr1.AxisList.Count == 4)
            {
                if (this.AxisZ != null) CamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) CamTPMarkPosxyzr1.AxisList[3].Axis = this.AxisR;
            }


            CamTPMarkPosxyzr2.AxisList[0].Axis = this.AxisX;
            CamTPMarkPosxyzr2.AxisList[1].Axis = this.AxisY;

            if (CamTPMarkPosxyzr2.AxisList.Count == 3)
            {
                if (this.AxisZ != null) CamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) CamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisR;
            }

            if (CamTPMarkPosxyzr2.AxisList.Count == 4)
            {
                if (this.AxisZ != null) CamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) CamTPMarkPosxyzr2.AxisList[3].Axis = this.AxisR;
            }

            CamTPMarkPosxyzr1.ProMoveCheckEvent -= Pos_ProMoveCheckEvent;
            CamTPMarkPosxyzr2.ProMoveCheckEvent -= Pos_ProMoveCheckEvent;
            CamTPMarkPosxyzr1.ProMoveCheckEvent += Pos_ProMoveCheckEvent;
            CamTPMarkPosxyzr2.ProMoveCheckEvent += Pos_ProMoveCheckEvent;


            BaseCamTPMarkPosxyzr1.AxisList[0].Axis = this.AxisX;
            BaseCamTPMarkPosxyzr1.AxisList[1].Axis = this.AxisY;
            if (BaseCamTPMarkPosxyzr1.AxisList.Count == 3)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisR;
            }

            if (BaseCamTPMarkPosxyzr1.AxisList.Count == 4)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr1.AxisList[3].Axis = this.AxisR;
            }

            if (BaseCamTPMarkPosxyzr1.AxisList.Count == 6)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr1.AxisList[2].Axis = this.AxisZ;
                if (this.AxisRx != null) BaseCamTPMarkPosxyzr1.AxisList[3].Axis = this.AxisRx;
                if (this.AxisRy != null) BaseCamTPMarkPosxyzr1.AxisList[4].Axis = this.AxisRy;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr1.AxisList[5].Axis = this.AxisR;

                BaseCamTPMarkPosxyzr1.RobotUser = RobotUser;
                BaseCamTPMarkPosxyzr1.RobotTool = RobotTool;
                BaseCamTPMarkPosxyzr1.SixAxisRobotArmBase = (SixAxisRobotArmBase)this.MotionCard;
            }


            BaseCamTPMarkPosxyzr2.AxisList[0].Axis = this.AxisX;
            BaseCamTPMarkPosxyzr2.AxisList[1].Axis = this.AxisY;

            if (BaseCamTPMarkPosxyzr2.AxisList.Count == 3)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisR;
            }

            if (BaseCamTPMarkPosxyzr2.AxisList.Count == 4)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisZ;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr2.AxisList[3].Axis = this.AxisR;
            }

            if (BaseCamTPMarkPosxyzr2.AxisList.Count == 6)
            {
                if (this.AxisZ != null) BaseCamTPMarkPosxyzr2.AxisList[2].Axis = this.AxisZ;
                if (this.AxisRx != null) BaseCamTPMarkPosxyzr2.AxisList[3].Axis = this.AxisRx;
                if (this.AxisRy != null) BaseCamTPMarkPosxyzr2.AxisList[4].Axis = this.AxisRy;
                if (this.AxisR != null) BaseCamTPMarkPosxyzr2.AxisList[5].Axis = this.AxisR;

                BaseCamTPMarkPosxyzr2.RobotUser = RobotUser;
                BaseCamTPMarkPosxyzr2.RobotTool = RobotTool;
                BaseCamTPMarkPosxyzr2.SixAxisRobotArmBase = (SixAxisRobotArmBase)this.MotionCard;
            }

            BaseCamTPMarkPosxyzr1.ProMoveCheckEvent -= Pos_ProMoveCheckEvent;
            BaseCamTPMarkPosxyzr2.ProMoveCheckEvent -= Pos_ProMoveCheckEvent;
            BaseCamTPMarkPosxyzr1.ProMoveCheckEvent += Pos_ProMoveCheckEvent;
            BaseCamTPMarkPosxyzr2.ProMoveCheckEvent += Pos_ProMoveCheckEvent;


            InitializeConverter();
            InitializeCamAlgor();

            this.MarkAxisPosCollections.Add(CamTPMarkPosxyzr1);
            this.MarkAxisPosCollections.Add(CamTPMarkPosxyzr2);
            this.MarkAxisPosCollections.Add(BaseCamTPMarkPosxyzr1);
            this.MarkAxisPosCollections.Add(BaseCamTPMarkPosxyzr2);
            // this.MarkAxisPosCollections.Add(CamTPProductMarkPosxyzr1);

            if (!CameraAndConverterDic.ContainsKey(TPMarkCamera)) CameraAndConverterDic.Add(TPMarkCamera, TPMarkCamConverter1);
            return true;
        }


        public override List<double> GetPos(int colNumb, int rowNumb)
        {
            List<double> doubles = new List<double>();
            PointF pointF = new PointF();
            ProductBase product = this.Tray.Products.FirstOrDefault(p => p.RowIndex == rowNumb && p.ColIndex == colNumb);
            if (product != null)
            {
                if (this.TrayPointType == TrayPointType.X)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos), 0);

                    doubles.Add(pointF.X);
                }

                else if (this.TrayPointType == TrayPointType.Y)
                {
                    pointF = new PointF(0, (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[0].Pos));
                    doubles.Add(pointF.Y);
                }

                else if (this.TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos),
                   (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[1].Pos));
                    doubles.Add(pointF.X);
                    doubles.Add(pointF.Y);
                }
            }
            else
                throw new Exception($"输入Tray盘行列超出界限，Tray盘列数：{Tray.XNumb.Value}行数：{Tray.YNumb.Value}，输入索引{colNumb}，{rowNumb}");

            if (this.ConvertPos(doubles, out List<double> convertPos))
                return convertPos;
            else return doubles;
        }
        public override bool ConvertPos(List<double> doubles, out List<double> convertPos)
        {
            bool rtn = true;
            if (this.Hom_2D == null || !this.IsConvertPos.Value)
            {
                convertPos = doubles;
                return rtn;
            }

            HTuple homMat = this.Hom_2D;
            HTuple hTupleY1 = new HTuple(), hTupleX1 = new HTuple();
            List<double> rets = new List<double>();
            try
            {
                string errmsg = "坐标转换异常！请检测拍照结果/检查是否注册基准。";

                var pos = doubles;
                if (TrayPointType == TrayPointType.X && pos.Count == 1)
                {
                    HOperatorSet.AffineTransPoint2d(homMat, 0, pos[0], out hTupleY1, out hTupleX1);
                    double xoffset = Math.Abs(pos[0] + this.PointOffset.X - hTupleX1.D);
                    if (xoffset > this.VisionOffsetThresholdX.Value)
                    {
                        this.Parent.ShowErrMessageBox(errmsg + $"当前X偏差为：{xoffset:F3},阈值为：{this.VisionOffsetThresholdX.Value:F3}");
                    }
                    else
                        rets.Add(hTupleX1);
                }
                else if (TrayPointType == TrayPointType.Y && pos.Count == 1)
                {
                    HOperatorSet.AffineTransPoint2d(homMat, pos[0], 0, out hTupleY1, out hTupleX1);
                    double yoffset = Math.Abs(pos[0] + this.PointOffset.Y - hTupleY1.D);
                    if (yoffset > this.VisionOffsetThresholdY.Value)
                    {
                        this.Parent.ShowErrMessageBox(errmsg + $"当前Y偏差为：{yoffset:F3},阈值为：{this.VisionOffsetThresholdY.Value:F3}");
                        rtn = false;
                    }
                    else
                        rets.Add(hTupleY1);
                }
                else if ((TrayPointType == TrayPointType.XY || TrayPointType == TrayPointType.XYR) && pos.Count == 2)
                {
                    HOperatorSet.AffineTransPoint2d(homMat, pos[1], pos[0], out hTupleY1, out hTupleX1);
                    double xoffset = Math.Abs(pos[0] + this.PointOffset.X - hTupleX1.D);
                    double yoffset = Math.Abs(pos[1] + this.PointOffset.Y - hTupleY1.D);
                    if ((xoffset > this.VisionOffsetThresholdX.Value) || yoffset > this.VisionOffsetThresholdY.Value)
                    {
                        this.Parent.ShowErrMessageBox(errmsg + $"当前X偏差为：{xoffset:F3},阈值为：{this.VisionOffsetThresholdX.Value:F3}" +
                            $"当前Y偏差为：{yoffset:F3},阈值为：{this.VisionOffsetThresholdY.Value:F3}");
                        rtn = false;
                    }
                    else
                    {
                        rets.Add(hTupleX1);
                        rets.Add(hTupleY1);
                    }
                }

                convertPos = rets;
                return rtn;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                hTupleY1.Dispose();
                hTupleX1.Dispose();
            }

        }
        private void InitializeConverter()
        {
            if (!string.IsNullOrEmpty(TPMarkCamConverterName1?.Trim()))
            {
                TPMarkCamConverter1 = new CoordConverterHalcon();
                TPMarkCamConverter1.Initialize(TPMarkCamConverterName1.Trim());
            }

            if (!string.IsNullOrEmpty(TPMarkCamConverterName2?.Trim()))
            {
                TPMarkCamConverter2 = new CoordConverterHalcon();
                TPMarkCamConverter2.Initialize(TPMarkCamConverterName2.Trim());
            }

            if (!string.IsNullOrEmpty(TPProductMarkCamConverterName1?.Trim()))
            {
                TPProductMarkCamConverter1 = new CoordConverterHalcon();
                TPProductMarkCamConverter1.Initialize(TPProductMarkCamConverterName1.Trim());
            }
        }

        private void InitializeCamAlgor()
        {
            TPMarkCamAlgorParam1.AlgorParamPath = TPMarkCamAlgorParamPath1;
            TPMarkCamAlgorParam1.MHalcon = new MHalcon();
            TPMarkCamAlgorParam1.SelfConverterHalcon = TPMarkCamConverter1;
            TPMarkCamAlgorParam1.Ini();

            TPMarkCamAlgorParam2.AlgorParamPath = TPMarkCamAlgorParamPath2;
            TPMarkCamAlgorParam2.MHalcon = new MHalcon();
            TPMarkCamAlgorParam2.SelfConverterHalcon = TPMarkCamConverter2;
            TPMarkCamAlgorParam2.Ini();

            if (TPProductMarkCamConverter1 != null && !string.IsNullOrEmpty(TPProductMarkCamAlgorParamPath1))
            {
                TPProductMarkCamAlgorParam1.AlgorParamPath = TPProductMarkCamAlgorParamPath1;
                TPProductMarkCamAlgorParam1.MHalcon = new MHalcon();
                TPProductMarkCamAlgorParam1.SelfConverterHalcon = TPProductMarkCamConverter1;
                TPProductMarkCamAlgorParam1.Ini();
            }
        }

        public bool MoveToCameraTPMarkZ1() =>this.MoveTo(this.AxisZ, this.CamTPMarkPosxyzr1.GetZ() + this.PointOffset.Z);
        public bool MoveToCameraTPMarkZ2() => this.MoveTo(this.AxisZ, this.CamTPMarkPosxyzr2.GetZ() + this.PointOffset.Z);

        public bool MoveToCameraTPProductMarkZ1() => this.MoveTo(this.AxisZ, (this.CamTPMarkPosxyzr2.GetZ() + this.CamTPMarkPosxyzr1.GetZ()) / 2 + this.PointOffset.Z);

        public bool MoveToCameraTPMarkR1() =>  this.MoveTo(this.AxisR, this.CamTPMarkPosxyzr1.GetR());

        public virtual bool MoveCameraTPMark1Pos()
        {
            bool rtn = false;

            rtn &= this.AxisRx.GetEncRule(out var baseRxPos);
            rtn &= this.AxisRy.GetEncRule(out var baseRyPos);

            //if (this.AxisZ != null) rtn = MoveToCameraTPMarkZ1();
            AxisPosCollection axisPosCollection = this.BaseCamTPMarkPosxyzr1.Clone();
            ((SixAxisRobotArmPosCollection)axisPosCollection).RobotUser = RobotUser;
            ((SixAxisRobotArmPosCollection)axisPosCollection).RobotTool = RobotTool;

            //axisPosCollection.SetRelOffsetPos(this.PointOffset);
            this.MoveBeforeAction();
            rtn = MoveTo(axisPosCollection);

            //add 
            {
                rtn &= this.AxisX.GetEncRule(out var currentXPos);
                rtn &= this.AxisY.GetEncRule(out var currentYPos);
                rtn &= this.AxisZ.GetEncRule(out var currentZPos);
                rtn &= this.AxisRx.GetEncRule(out var currentRxPos);
                rtn &= this.AxisRy.GetEncRule(out var currentRyPos);
                rtn &= this.AxisR.GetEncRule(out var currentRzPos);

                var currentX = currentXPos + VerifyPlaneModule.DrawerOffset2.X;
                var currentY = currentYPos + VerifyPlaneModule.DrawerOffset2.Y;

                //var basePos = new PointXYR(-467.574, 1338.102, -179.4);
                var basePos = new PointXYR(CamTPMarkPosxyzr1.GetX(), CamTPMarkPosxyzr1.GetY(), CamTPMarkPosxyzr1.GetR());
                //var centerPos = new PointXYR(basePos.X + GripperPosCalibModule.CamRelPosForRotateCenter.X, basePos.Y + GripperPosCalibModule.CamRelPosForRotateCenter.Y, basePos.R);
                //var centerPos = new PointXYR(54.804, 1098.022, 180);

                // 旋转中心相对于2.5D相机位置 左右机柜不一致
                var centerOffsetX = 54.804 - 154.933;
                var centerOffsetY = 1098.022 - 921.523;

                var centerPos = new PointXYR(DrawerPosModule.DrawerBasePosxyz.GetX() + centerOffsetX,
                    DrawerPosModule.DrawerBasePosxyz.GetY() + centerOffsetY, 180);

                GetRotateOffsetByMatrix(centerPos.X, centerPos.Y, basePos.X, basePos.Y, basePos.R, currentX, currentY, currentRzPos, out var offsetX, out var offsetY, out var offsetR);

                offsetX = offsetX - (currentX - basePos.X);
                offsetY = offsetY - (currentY - basePos.Y);

                rtn &= this.MotionCard.Move(new List<AxisBase> { this.AxisX, this.AxisY, this.AxisZ, this.AxisRx, this.AxisRy, this.AxisR },
                    new List<double> { basePos.X - VerifyPlaneModule.DrawerOffset2.X - offsetX + this.PointOffset.X, basePos.Y - VerifyPlaneModule.DrawerOffset2.Y - offsetY + this.PointOffset.Y, CamTPMarkPosxyzr1.GetZ() + this.PointOffset.Z, baseRxPos, baseRyPos, basePos.R }, this._vel, this._acc, EMoveMode.Abs);
            }

            return rtn;
        }


        private void GetRotateOffsetByMatrix(double centerX, double centerY, double visBaseX, double visBaseY, double visBaseR, double visRunX, double visRunY, double visRunR, out double offsetX, out double offsetY, out double offsetR)
        {
            PointF ptCenter = new PointF((float)centerX, (float)centerY);

            //float angle = (float)((visRunR - visBaseR) / Math.PI * 180); // 此处转换为角度了
            //angle = angle * 1;

            //float angle = (float)(visRunR - visBaseR);

            //if (visRunR * visBaseR < 0)
            //{
            //    angle = (float)360 - (float)Math.Abs(visRunR) - (float)Math.Abs(visBaseR);

            //    //if (visBaseR < 0) angle = angle * -1;
            //    if (visRunR > 0) angle = angle * -1;
            //}

            float angle = (float)GetShortestAngleDiff((double)visRunR, (double)visBaseR);

            Matrix m = new Matrix();
            m.RotateAt(angle, ptCenter);

            PointF ptMark = new PointF((float)visBaseX, (float)visBaseY);
            PointF[] pts = new PointF[] { ptMark };
            m.TransformPoints(pts);

            offsetX = visRunX - pts[0].X;
            offsetY = visRunY - pts[0].Y;
            offsetR = angle;
        }

        /// <summary>
        /// 计算当前角度相对于基准角度的最短差值
        /// </summary>
        /// <param name="currentAngle">当前角度 (-180 到 180)</param>
        /// <param name="baseAngle">基准角度 (0, 180 或 -180)</param>
        /// <returns>最短差值 (-180 到 180)</returns>
        private double GetShortestAngleDiff(double currentAngle, double baseAngle)
        {
            // 1. 计算简单差值
            double diff = currentAngle - baseAngle;

            // 2. 核心逻辑：利用取模运算将差值限制在 [-180, 180] 范围内
            // 公式含义：先加180平移，取模360，再减180还原
            double shortestDiff = ((diff + 180) % 360 + 360) % 360 - 180;

            return shortestDiff;
        }

        public virtual bool MoveCameraTPMark2Pos()
        {
            bool rtn = false;

            rtn &= this.AxisRx.GetEncRule(out var baseRxPos);
            rtn &= this.AxisRy.GetEncRule(out var baseRyPos);

            //if (this.AxisZ != null) rtn = MoveToCameraTPMarkZ2();
            AxisPosCollection axisPosCollection = this.BaseCamTPMarkPosxyzr2.Clone();
            ((SixAxisRobotArmPosCollection)axisPosCollection).RobotUser = RobotUser;
            ((SixAxisRobotArmPosCollection)axisPosCollection).RobotTool = RobotTool;

            //axisPosCollection.SetRelOffsetPos(this.PointOffset);
            this.MoveBeforeAction();
            rtn = MoveTo(axisPosCollection);

            //add 
            {
                rtn &= this.AxisX.GetEncRule(out var currentXPos);
                rtn &= this.AxisY.GetEncRule(out var currentYPos);
                rtn &= this.AxisZ.GetEncRule(out var currentZPos);
                rtn &= this.AxisRx.GetEncRule(out var currentRxPos);
                rtn &= this.AxisRy.GetEncRule(out var currentRyPos);
                rtn &= this.AxisR.GetEncRule(out var currentRzPos);

                var currentX = currentXPos + PointOffset.X;
                var currentY = currentYPos + PointOffset.Y;

                //var basePos = new PointXYR(-467.811, 924.337, -179.4);
                var basePos = new PointXYR(CamTPMarkPosxyzr2.GetX(), CamTPMarkPosxyzr2.GetY(), CamTPMarkPosxyzr2.GetR());
                //var centerPos = new PointXYR(basePos.X + GripperPosCalibModule.CamRelPosForRotateCenter.X, basePos.Y + GripperPosCalibModule.CamRelPosForRotateCenter.Y, basePos.R);
                //var centerPos = new PointXYR(54.804, 1098.022, 180);
                var centerOffsetX = 54.804 - 154.933;
                var centerOffsetY = 1098.022 - 921.523;

                var centerPos = new PointXYR(DrawerPosModule.DrawerBasePosxyz.GetX() + centerOffsetX,
                    DrawerPosModule.DrawerBasePosxyz.GetY() + centerOffsetY, 180);

                GetRotateOffsetByMatrix(centerPos.X, centerPos.Y, basePos.X, basePos.Y, basePos.R, currentX, currentY, currentRzPos, out var offsetX, out var offsetY, out var offsetR);

                offsetX = offsetX - (currentX - basePos.X);
                offsetY = offsetY - (currentY - basePos.Y);

                rtn &= this.MotionCard.Move(new List<AxisBase> { this.AxisX, this.AxisY, this.AxisZ, this.AxisRx, this.AxisRy, this.AxisR },
                    new List<double> { basePos.X - VerifyPlaneModule.DrawerOffset2.X - offsetX + this.PointOffset.X, basePos.Y - VerifyPlaneModule.DrawerOffset2.Y - offsetY + this.PointOffset.Y, CamTPMarkPosxyzr2.GetZ() + this.PointOffset.Z, baseRxPos, baseRyPos, basePos.R }, this._vel, this._acc, EMoveMode.Abs);
            }

            return rtn;
        }

        public virtual bool MoveCameraTPProductMark1Pos()
        {
            bool rtn = false;
            if (this.AxisZ != null) rtn = MoveToCameraTPProductMarkZ1();
            AxisPosCollection axisPosCollection = this.CamTPProductMarkPosxyzr1.Clone();

            //axisPosCollection.SetRelOffsetPos(this.PointOffset);
            if (rtn) rtn = MoveTo(axisPosCollection);
            return rtn;
        }

        [XmlIgnore]
        public PointXYZ PointOffset = new PointXYZ();

        [XmlIgnore]
        public PointXYZ PointOffset2 = new PointXYZ();


        public PointXYR MarkPiontxyr1;
        public PointXYR MarkPiontxyr2;
        public PointXYR MarkProductPiontxyr1;
        public virtual bool CameraTPMark1(bool isMove = true)
        {
            this.AddInfo($"开始定位Mark1...");
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= MoveCameraTPMark1Pos();
            }

            if (!this.IsUseCam.Value)
            {
                this.IsMarkCamAlgorExcuteSucceed1 = true;
                return true;
            }


            rtn &= this.TPMarkCameraCommmonParam1.SetCommonParamToCamera(TPMarkCamera);
            int num = TPMarkCamAlgorParam1.IsManualAction ? 1 : this._errExTimes;

            if (rtn)
            {
                for (int i = 0; i < num; i++)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                    Thread.Sleep(InPosWaitTime);

                    string camName = this.DisplayName + "拍Mark相机";
                    var cam = TPMarkCamera;
                    MImage upFilmImage = GetImage(i, camName, cam);
                    if (upFilmImage == null)
                        continue;

                    if (upFilmImage != null)
                    {
                        //拍照位置、飞拍时为锁存位置
                        var currentPos = GetCurrentPosXY();
                        PointXYR FilmTPPiontxyr = new PointXYR(currentPos.X, currentPos.Y, 0);
                        TPMark1CamCalculate(upFilmImage, FilmTPPiontxyr, out MarkPiontxyr1);
                        if (this.IsMarkCamAlgorExcuteSucceed1)
                        {
                            rtn = true;
                            break;
                        }
                        else
                        {
                            rtn = false;
                        }
                    }
                }
            }

            //MarkPiontxyr1.PointName = "Mark1位置,";
            //LogHelper.LogManualOperate(MarkPiontxyr1.ToString());


            this.AddInfo(rtn, $"定位Mark1结束");
            return rtn;
        }

        private void TPMark1CamCalculate(MImage TPMarkImage, PointXYR tpPos, out PointXYR filmPiontxyr)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(TPMarkImage, this.DisplayName + "TPMark1" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPMarkCamAlgorParam1.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            filmPiontxyr = new PointXYR();
            double centerX = 0;
            double centerY = 0;
            double phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;


            this.IsMarkCamAlgorExcuteSucceed1 = false;
            Application.Current.Dispatcher.Invoke(() =>
            {
                TPMarkCamAlgorParam1.GetFeaturePoint(HTPMarkCamWindow, TPMarkImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(TPMarkImage, this.DisplayName + "NGTPMark1" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                TPMarkImage.Bitmap.Dispose();

                return;
            }
            else
            {
                this.IsMarkCamAlgorExcuteSucceed1 = true;
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }

            filmPiontxyr = new PointXYR(centerX, centerY, phi);
        }

        public virtual bool CameraTPMark2(bool isMove = true)
        {
            this.AddInfo($"开始定位Mark2...");
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= MoveCameraTPMark2Pos();
            }

            if (!this.IsUseCam.Value)
            {
                this.IsMarkCamAlgorExcuteSucceed2 = true;
                return true;
            }


            rtn &= this.TPMarkCameraCommmonParam1.SetCommonParamToCamera(TPMarkCamera);
            int num = TPMarkCamAlgorParam2.IsManualAction ? 1 : this._errExTimes;

            if (rtn)
            {
                for (int i = 0; i < num; i++)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                    Thread.Sleep(InPosWaitTime);

                    string camName = this.DisplayName + "拍Mark相机";
                    var cam = TPMarkCamera;
                    MImage upFilmImage = GetImage(i, camName, cam);
                    if (upFilmImage == null)
                        continue;

                    if (upFilmImage != null)
                    {
                        //拍照位置、飞拍时为锁存位置
                        var currentPos = GetCurrentPosXY();
                        PointXYR FilmTPPiontxyr = new PointXYR(currentPos.X, currentPos.Y, 0);

                        TPMark2CamCalculate(upFilmImage, FilmTPPiontxyr, out MarkPiontxyr2);
                        if (this.IsMarkCamAlgorExcuteSucceed2)
                        {
                            rtn = true;
                            break;
                        }
                        else
                            rtn = false;
                    }
                }
            }

            this.AddInfo(rtn, $"定位Mark2结束");
            return rtn;
        }

        private void TPMark2CamCalculate(MImage TPMarkImage, PointXYR tpPos, out PointXYR filmPiontxyr)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(TPMarkImage, this.DisplayName + "TPMark2" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPMarkCamAlgorParam2.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            filmPiontxyr = new PointXYR();
            double centerX = 0;
            double centerY = 0;
            double phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsMarkCamAlgorExcuteSucceed2 = false;

            Application.Current.Dispatcher.Invoke(() =>
            {
                TPMarkCamAlgorParam2.GetFeaturePoint(HTPMarkCamWindow, TPMarkImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(TPMarkImage, this.DisplayName + "NGTPMark2" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                TPMarkImage.Bitmap.Dispose();

                return;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
                this.IsMarkCamAlgorExcuteSucceed2 = true;
            }

            filmPiontxyr = new PointXYR(centerX, centerY, phi);
        }

        public virtual bool CameraTPProductMark1(int colNumb, int rowNumb, bool isMove = true)
        {
            this.AddInfo($"开始定位产品1开始...");
            if (string.IsNullOrEmpty(TPProductMarkCamConverterName1)) return false;

            bool rtn = true;
            if (rtn && isMove)
            {
                if (this.AxisZ != null) rtn = MoveToCameraTPProductMarkZ1();
                if (this.AxisR != null) rtn = MoveToCameraTPMarkR1();
                rtn &= this.MoveToByRowAndCol(colNumb, rowNumb);
                //rtn &= MoveCameraTPProductMark1Pos();
            }

            if (!this.IsUseCam.Value)
            {
                this.IsProductMarkCamAlgorExcuteSucceed1 = true;
                return true;
            }


            rtn &= this.TPProductMarkCameraCommmonParam1.SetCommonParamToCamera(TPMarkCamera);
            int num = TPProductMarkCamAlgorParam1.IsManualAction ? 1 : this._errExTimes;

            if (rtn)
            {
                for (int i = 0; i < num; i++)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                    Thread.Sleep(InPosWaitTime);

                    string camName = this.DisplayName + "拍ProductMark相机";
                    var cam = TPMarkCamera;
                    MImage upFilmImage = GetImage(i, camName, cam);
                    if (upFilmImage == null)
                        continue;

                    if (upFilmImage != null)
                    {
                        //拍照位置、飞拍时为锁存位置
                        var FilmTPProductPiontxyr = GetCurrentPosXYR();

                        TPProductMark1CamCalculate(upFilmImage, FilmTPProductPiontxyr, out MarkProductPiontxyr1);
                        if (this.IsProductMarkCamAlgorExcuteSucceed1)
                        {
                            rtn = true;
                            var productPos = this.GetPos(colNumb, rowNumb);
                            if (productPos.Count == 2)
                            {
                                double offsetx = Math.Abs(productPos[0] - MarkProductPiontxyr1.X);
                                double offsety = Math.Abs(productPos[1] - MarkProductPiontxyr1.Y);
                                if (offsetx > this.ProductVisionOffsetThresholdX.Value || offsety > this.ProductVisionOffsetThresholdY.Value)
                                {
                                    this.Parent.ShowErrMessageBox("产品位置超过预设偏差" + $"当前X偏差为：{offsetx:F3},阈值为：{this.ProductVisionOffsetThresholdX.Value:F3}" +
                                $"当前Y偏差为：{offsety:F3},阈值为：{this.ProductVisionOffsetThresholdY.Value:F3}");
                                    rtn = false;
                                }
                            }

                            break;
                        }
                        else
                            rtn = false;
                    }
                }
            }

            //this.AddInfo(rtn, $"定位产品1结束");
            return rtn;
        }

        private void TPProductMark1CamCalculate(MImage TPProductMarkImage, PointXYR TPProductPos, out PointXYR filmPiontxyr)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(TPProductMarkImage, this.DisplayName + "TPProductMark1" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPProductMarkCamAlgorParam1.CurrentTpPos = new PointF((float)TPProductPos.X, (float)TPProductPos.Y);
            filmPiontxyr = new PointXYR();
            double centerX = 0;
            double centerY = 0;
            double phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsProductMarkCamAlgorExcuteSucceed1 = false;

            Application.Current.Dispatcher.Invoke(() =>
            {
                TPProductMarkCamAlgorParam1.GetFeaturePoint(HTPMarkCamWindow, TPProductMarkImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(TPProductMarkImage, this.DisplayName + "NGTPProductMark1" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                TPProductMarkImage.Bitmap.Dispose();

                return;
            }
            else
            {
                this.IsProductMarkCamAlgorExcuteSucceed1 = true;
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }


            filmPiontxyr = new PointXYR(centerX + this.VisionOffsetX, centerY + this.VisionOffsetY, phi);
        }

        private bool CalCenterPoint()
        {
            HTuple hv_Sx = new HTuple(), hv_Sy = new HTuple();
            HTuple hv_Phi = new HTuple(), hv_Theta = new HTuple();
            HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple();
            HTuple angle = new HTuple();

            HTuple deg = new HTuple();

            bool rtn = false;
            try
            {

                double x = (this.MarkPiontxyr1.X + this.MarkPiontxyr2.X) / 2.0;
                double y = (this.MarkPiontxyr1.Y + this.MarkPiontxyr2.Y) / 2.0;
                HOperatorSet.AngleLx(this.MarkPiontxyr1.Y, this.MarkPiontxyr1.X,
                      this.MarkPiontxyr2.Y, this.MarkPiontxyr2.X, out angle);
                //this.CurrentVisionPos = new PointXYR(x, y, angle.D);
                this.CurrentVisionPos = new PointXYR(this.MarkPiontxyr1.X, this.MarkPiontxyr1.Y, angle.D);

                if (this.IsRegistVisionPos.Value) this.VisionBasePos = new PointXYR(this.CurrentVisionPos);

                HOperatorSet.VectorAngleToRigid(this.VisionBasePos.Y, this.VisionBasePos.X, VisionBasePos.R,
                    this.CurrentVisionPos.Y, this.CurrentVisionPos.X, CurrentVisionPos.R,
                     out HTuple homMat2D);

                HOperatorSet.HomMat2dToAffinePar(homMat2D, out hv_Sx, out hv_Sy, out hv_Phi,
                       out hv_Theta, out hv_Tx, out hv_Ty);
                HOperatorSet.TupleDeg(hv_Phi, out deg);

                if (Math.Abs(hv_Tx.D - this.PointOffset.Y) > this.VisionOffsetThresholdX.Value ||
                    Math.Abs(hv_Ty.D - this.PointOffset.X) > this.VisionOffsetThresholdY.Value ||
                    Math.Abs(deg.D) > this.VisionOffsetThresholdR.Value)
                {
                    string errmsg = "计算转换矩阵异常！请检测拍照结果/检查是否注册基准。";
                    this.Parent.ShowErrMessageBox(errmsg + $"当前X偏差为：{hv_Tx.D:F3},阈值为：{this.VisionOffsetThresholdX.Value:F3}" +
                         $"当前Y偏差为：{hv_Ty.D:F3},阈值为：{this.VisionOffsetThresholdY.Value:F3}" +
                         $"当前R偏差为：{deg.D:F3},阈值为：{this.VisionOffsetThresholdR.Value:F3}");
                    return false;
                }
                else
                {
                    rtn = true;
                    Hom_2D = homMat2D;
                    TrayAngleOffsetRad = hv_Phi.D;
                    if (VerifyPlaneModule.RzBasePos.Value != 0) TrayAngleOffsetRad = TrayAngleOffsetRad * -1;
                }

                return rtn;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                angle.Dispose();
            }
        }

        public HImage GetCurrentImage()
        {
            try
            {
                if (this.CurrentCam != null)
                {
                    this.CurrentImage = new HImage(this.CurrentCam.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
                }
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }

            return this.CurrentImage;
        }

        public PointF GetCurrentPosXY()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> posOut);
                if (posOut.Count == 2)
                {
                    return new PointF((float)posOut[0], (float)posOut[1]);
                }
            }

            return new PointF();
        }

        public PointXYR GetCurrentPosXYR()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY, AxisR }, out List<double> posOut);
                if (posOut.Count == 3)
                {
                    return new PointXYR(posOut[0], posOut[1], posOut[2]);
                }
            }

            return new PointXYR();
        }

        public bool PositionTray()
        {
            this.AddInfo($"开始定位Tray盘...");
            bool rtn = this.CameraTPMark1();
            if (rtn) rtn &= this.CameraTPMark2();
            if (rtn) rtn &= this.CalCenterPoint();
            this.AddInfo(rtn, $"定位Tray盘结束！");
            return rtn;
        }

        public void SetHWindow(HWindow HTPMarkCamWindow1, HWindow HTPMarkCamWindow2)
        {
            this.HTPMarkCamWindow = HTPMarkCamWindow1;
            this.HTPMarkCamWindow2 = HTPMarkCamWindow2;
        }

        [Buttonable("Mark1定位", Category = CategoryTPMark)]
        public void TPMark1ForBtn()
        {
            this.Reset();
            this.CameraTPMark1();
        }

        [Buttonable("Mark2定位", Category = CategoryTPMark)]
        public void TPMark2ForBtn()
        {
            this.Reset();
            this.CameraTPMark2();
        }


        [Buttonable("产品定位1", Category = CategoryTPMark)]
        public void TPProductMark1ForBtn()
        {
            this.Reset();
            this.CameraTPProductMark1((int)this.ColIndex.Value, (int)this.RowIndex.Value);
        }

        [Buttonable("Tray盘定位", Category = CategoryTPMark)]
        public void PositionTrayForBtn()
        {
            this.Reset();
            this.PositionTray();
        }

        [Buttonable("清空偏差值", Category = CategoryTPMark)]
        public void ClearPointForBtn()
        {
            this.Reset();
            this.PointOffset.X = 0;
            this.PointOffset.Y = 0;
            this.PointOffset.Z = 0;

            this.VerifyPlaneModule.DrawerOffset2.X = 0;
            this.VerifyPlaneModule.DrawerOffset2.Y = 0;
            this.VerifyPlaneModule.DrawerOffset2.Z = 0;
        }

        public TResult MoveArm<TResult>(Func<TResult> func, string coordStr)
        {
            try
            {
                ((SixAxisRobotArmBase)MotionCard).CoordStr = coordStr;
                return func();
            }
            catch
            {
                throw;
            }
            finally { ((SixAxisRobotArmBase)MotionCard).CoordStr = null; }
        }
    }
}
