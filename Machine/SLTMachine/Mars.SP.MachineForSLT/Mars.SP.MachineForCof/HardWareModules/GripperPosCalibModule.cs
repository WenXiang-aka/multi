using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.TwoDView;
using MaterialDesignThemes.Wpf.Converters.Internal;
using Microsoft.Xaml.Behaviors.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class GripperPosCalibModule : HardwareModuleWithMulitAxisAndCam
    {
        protected const string CategoryPointLaser = nameof(CategoryPointLaser);
        public GripperPosCalibModule()
        {
            this.Name = "GripperPosCalibModule";
            this.DisplayName = "夹爪位置标定";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new GripperPosCalibModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        [Browsable(true)]
        [DisplayName("点激光")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetPointMeasureLaserNames",
            WindowTitle = "选择点激光")]
        public string PointLaserName {  get; set; }


        [XmlIgnore]
        public PointMeasureLaserBase PointMeasureLaser;
       
        public AxisPosCollection Gripper1CalibPos { get; set; } = new AxisPosCollection() { PosName = "夹爪1标定位置", AxisNum = 2 };
        public AxisPosCollection Gripper2CalibPos { get; set; } = new AxisPosCollection() { PosName = "夹爪2标定位置", AxisNum = 2 };
        public AxisPosCollection Gripper3CalibPos { get; set; } = new AxisPosCollection() { PosName = "夹爪3标定位置", AxisNum = 2 };
        public AxisPosCollection UpCamTPHolePos { get; set; } = new AxisPosCollection() { PosName = "上相机拍孔中心位置", AxisNum = 2 };
        public AxisPosCollection Gripper1InputHolePos { get; set; } = new AxisPosCollection() { PosName = "夹爪1插入孔位", AxisNum = 2 };
        public AxisPosCollection Gripper2InputHolePos { get; set; } = new AxisPosCollection() { PosName = "夹爪2插入孔位", AxisNum = 2 };
        public AxisPosCollection Gripper3InputHolePos { get; set; } = new AxisPosCollection() { PosName = "夹爪3插入孔位", AxisNum = 2 };
        public PointXY Gripper1VisionPos { get; set; } = new PointXY() { PointName = "夹爪1视觉位置" };
        public PointXY Gripper2VisionPos { get; set; } = new PointXY() { PointName = "夹爪2视觉位置" };
        public PointXY Gripper3VisionPos { get; set; } = new PointXY() { PointName = "夹爪3视觉位置" };

        public PointXY CamRelPosForRotateCenter { get; set; } = new PointXY() { PointName = "相机相对对旋转中心位置" };
        public PointXY Gripper1RelPosForCenter { get; set; } = new PointXY() { PointName = "夹爪1相对旋转中心位置" };
        public PointXY Gripper2RelPosForCenter { get; set; } = new PointXY() { PointName = "夹爪2相对旋转中心位置" };
        public PointXY Gripper3RelPosForCenter { get; set; } = new PointXY() { PointName = "夹爪3相对旋转中心位置" };
        public PointXY Gripper1RelPosForCenterWithOffset => new PointXY(Gripper1RelPosForCenter.X + this.Gripper1OffsetX, Gripper1RelPosForCenter.Y + this.Gripper1OffsetY);
        public PointXY Gripper2RelPosForCenterWithOffset => new PointXY(Gripper2RelPosForCenter.X + this.Gripper2OffsetX, Gripper2RelPosForCenter.Y + this.Gripper2OffsetY);
        public PointXY Gripper3RelPosForCenterWithOffset => new PointXY(Gripper3RelPosForCenter.X + this.Gripper3OffsetX, Gripper3RelPosForCenter.Y + this.Gripper1OffsetY);
        public PointXY UpCamTPHoleRelPosForGripper { get; set; } = new PointXY() { PointName = "拍孔相对夹爪位置" };

        public PointXY Gripper1RelPosForCam { get; set; } = new PointXY() { PointName = "夹爪1相对相机中心位置" };
        public PointXY Gripper2RelPosForCam { get; set; } = new PointXY() { PointName = "夹爪2相对相机中心位置" };
        public PointXY Gripper3RelPosForCam { get; set; } = new PointXY() { PointName = "夹爪3相对相机中心位置" };

        public PointXY Gripper1RelPosForCamWithOffset => new PointXY(Gripper1RelPosForCam.X + this.Gripper1OffsetX, Gripper1RelPosForCam.Y + this.Gripper1OffsetY);
        public PointXY Gripper2RelPosForCamWithOffset => new PointXY(Gripper2RelPosForCam.X + this.Gripper2OffsetX, Gripper2RelPosForCam.Y + this.Gripper2OffsetY);
        public PointXY Gripper3RelPosForCamWithOffset => new PointXY(Gripper3RelPosForCam.X + this.Gripper3OffsetX, Gripper3RelPosForCam.Y + this.Gripper3OffsetY);


        public PointXYZ Gripper1RelPosForCenterXYZ => new PointXYZ(Gripper1RelPosForCenterWithOffset.X, Gripper1RelPosForCenterWithOffset.Y, GripperZHeight.Value);
        public PointXYZ Gripper2RelPosForCenterXYZ => new PointXYZ(Gripper2RelPosForCenterWithOffset.X, Gripper2RelPosForCenterWithOffset.Y, GripperZHeight.Value);
        public PointXYZ Gripper3RelPosForCenterXYZ => new PointXYZ(Gripper3RelPosForCenterWithOffset.X, Gripper3RelPosForCenterWithOffset.Y, GripperZHeight.Value);


        [XmlIgnore]
        public List<PointXYZ> GripperRelPosForCenterList => new List<PointXYZ>() { Gripper1RelPosForCenterXYZ, Gripper2RelPosForCenterXYZ, Gripper3RelPosForCenterXYZ };
        [XmlIgnore]
        public List<PointXY> GripperRelPosForCamList => new List<PointXY>() { Gripper1RelPosForCamWithOffset, Gripper2RelPosForCamWithOffset, Gripper3RelPosForCamWithOffset };


        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt CalibGripperBaseIndex { get; set; } = new ParamDataItemInt() { Label = "标定基准夹爪序号", Value = 1, Min = 1, Max = 3 };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum GripperZHeight { get; set; } = new ParamDataItenNum() { Label = "夹爪Z高度" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum CamZHeight { get; set; } = new ParamDataItenNum() { Label = "相机Z高度" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper1OffsetX { get; set; } = new ParamDataItenNum() { Label = "夹爪1补偿X" };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper1OffsetY { get; set; } = new ParamDataItenNum() { Label = "夹爪1补偿Y" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper2OffsetX { get; set; } = new ParamDataItenNum() { Label = "夹爪2补偿X" };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper2OffsetY { get; set; } = new ParamDataItenNum() { Label = "夹爪2补偿Y" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper3OffsetX { get; set; } = new ParamDataItenNum() { Label = "夹爪3补偿X" };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Gripper3OffsetY { get; set; } = new ParamDataItenNum() { Label = "夹爪3补偿Y" };


        public AxisPosCollection PointLaser1CalibPos { get; set; } = new AxisPosCollection() { PosName = "点激光1标定位置", AxisNum = 2 };
        public AxisPosCollection PointLaser2CalibPos { get; set; } = new AxisPosCollection() { PosName = "点激光2标定位置", AxisNum = 2 };
        public AxisPosCollection PointLaser3CalibPos { get; set; } = new AxisPosCollection() { PosName = "点激光3标定位置", AxisNum = 2 };
        public AxisPosCollection UpCamPointLaserCalibPos { get; set; } = new AxisPosCollection() { PosName = "上相机标定激光位置", AxisNum = 2 };

        public PointXY PointLaser1RelPosForCam { get; set; } = new PointXY() { PointName = "点激光1相对相机中心位置" };
        public PointXY PointLaser2RelPosForCam { get; set; } = new PointXY() { PointName = "点激光2相对相机中心位置" };
        public PointXY PointLaser3RelPosForCam { get; set; } = new PointXY() { PointName = "点激光3相对相机中心位置" };

        public PointXY PointLaser1RelPosForCenter { get; set; } = new PointXY() { PointName = "点激光1相对旋转中心位置" };
        public PointXY PointLaser2RelPosForCenter { get; set; } = new PointXY() { PointName = "点激光2相对旋转中心位置" };
        public PointXY PointLaser3RelPosForCenter { get; set; } = new PointXY() { PointName = "点激光3相对旋转中心位置" };

        public PointXYZ PointLaser1RelPosForCenterXYZ => new PointXYZ(PointLaser1RelPosForCenter.X, PointLaser1RelPosForCenter.Y, PointLaser1ZPos.Value);
        public PointXYZ PointLaser2RelPosForCenterXYZ => new PointXYZ(PointLaser2RelPosForCenter.X, PointLaser2RelPosForCenter.Y, PointLaser2ZPos.Value);
        public PointXYZ PointLaser3RelPosForCenterXYZ => new PointXYZ(PointLaser3RelPosForCenter.X, PointLaser3RelPosForCenter.Y, PointLaser3ZPos.Value);

        public PointXYZ PointLaser1RelPosForCenterXYZBasePlane => new PointXYZ(PointLaser1RelPosForCenter.X, PointLaser1RelPosForCenter.Y, CalibPlatePosZ);
        public PointXYZ PointLaser2RelPosForCenterXYZBasePlane => new PointXYZ(PointLaser2RelPosForCenter.X, PointLaser2RelPosForCenter.Y, CalibPlatePosZ);
        public PointXYZ PointLaser3RelPosForCenterXYZBasePlane => new PointXYZ(PointLaser3RelPosForCenter.X, PointLaser3RelPosForCenter.Y, CalibPlatePosZ);

        public PointXYZ CamRelPosForRotateCenterXYZ => new PointXYZ(CamRelPosForRotateCenter.X, CamRelPosForRotateCenter.Y, CamZHeight.Value);

        [XmlIgnore]
        public List<PointXYZ> PointLaserRelPosForCenterList => new List<PointXYZ>() { PointLaser1RelPosForCenterXYZ, PointLaser2RelPosForCenterXYZ, PointLaser3RelPosForCenterXYZ };


        [XmlIgnore]
        public List<PointXYZ> PointLaserRelPosForCenterListBasePlane => new List<PointXYZ>() { PointLaser1RelPosForCenterXYZBasePlane, PointLaser2RelPosForCenterXYZBasePlane, PointLaser3RelPosForCenterXYZBasePlane };
        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser1ZPos { get; set; } = new ParamDataItenNum() { Label = "点激光1位置Z" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser2ZPos { get; set; } = new ParamDataItenNum() { Label = "点激光2位置Z" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser3ZPos { get; set; } = new ParamDataItenNum() { Label = "点激光3位置Z" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser1BaseZValue { get; set; } = new ParamDataItenNum() { Label = "点激光1基准值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser2BaseZValue { get; set; } = new ParamDataItenNum() { Label = "点激光2基准值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser3BaseZValue { get; set; } = new ParamDataItenNum() { Label = "点激光3基准值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser1CurrentZValue { get; set; } = new ParamDataItenNum() { Label = "点激光1当前值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser2CurrentZValue { get; set; } = new ParamDataItenNum() { Label = "点激光2当前值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum PointLaser3CurrentZValue { get; set; } = new ParamDataItenNum() { Label = "点激光3当前值" };

        [ShowParameter(Category = CategoryPointLaser, Order = 1)]
        public ParamDataItenNum CalibPlatePosZ { get; set; } = new ParamDataItenNum() { Label = "标定板Z位置" };


        [Browsable(true)]
        public string UpCamConverterName { get; set; }
        [Browsable(true)]
        public string DownCamConverterName { get; set; }

        [XmlIgnore]
        public CoordConverterHalcon UpCamConverter;
        [XmlIgnore]
        public CoordConverterHalcon DownCamConverter;

        [Browsable(true)]
        [DisplayName("定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string TPFilmCameraName { get; set; } = "FilmUpCamera";

        [XmlIgnore]
        public CameraBase TPFilmCamera { get; set; }

        [Browsable(true)]
        [DisplayName("机械手上相机")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string UpCameraName { get; set; } = "FilmUpCamera";

        [XmlIgnore]
        public CameraBase UpCamera { get; set; }

        private HDrawObjList _currentROI = new HDrawObjList();
        [XmlIgnore]
        public HDrawObjList CurrentROI
        {
            get => this._currentROI;
            set
            {
                UpdateProperty(ref this._currentROI, value);
            }
        }
        [XmlIgnore]
        public ObservableCollection<AxisPosCollection> LaserCalibAxisPosCollections { get; set; } = new ObservableCollection<AxisPosCollection>();
        [XmlIgnore]
        public ParamDataAndCommandItemCollection PointLaserCaibParamDataAndCommandItem { get; set; }
        public override bool Create()
        {
            this.Gripper1CalibPos.Initialize();
            this.Gripper2CalibPos.Initialize();
            this.Gripper3CalibPos.Initialize();
            this.UpCamTPHolePos.Initialize();
            this.Gripper1InputHolePos.Initialize();
            this.Gripper2InputHolePos.Initialize();
            this.Gripper3InputHolePos.Initialize();

            this.PointLaser1CalibPos.Initialize();
            this.PointLaser2CalibPos.Initialize();
            this.PointLaser3CalibPos.Initialize();
            this.UpCamPointLaserCalibPos.Initialize();

            return base.Create();
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                IDevice cam0 = devices.FirstOrDefault(d => d.Name == TPFilmCameraName);
                TPFilmCamera = cam0 as CameraBase;
                if (TPFilmCamera == null)
                    throw new ArgumentNullException(nameof(TPFilmCamera), "TPFilmCamera cannot be null.");

                IDevice cam1 = devices.FirstOrDefault(d => d.Name == UpCameraName);
                UpCamera = cam1 as CameraBase;
                if (UpCamera == null)
                    throw new ArgumentNullException(nameof(TPFilmCamera), "UpCamera cannot be null.");

                CameraBaseList.Add(TPFilmCamera);
                CameraBaseList.Add(UpCamera);

                IDevice pointLaser = devices.FirstOrDefault(d => d.Name == PointLaserName);
                if (pointLaser is PointMeasureLaserBase laser)
                    this.PointMeasureLaser = laser;
                else
                    throw new ArgumentNullException(nameof(PointMeasureLaser), "PointMeasureLaser cannot be null.");
            }

            return rtn;
        }
        public override bool Initialize()
        {
            base.Initialize();

            this.Gripper1CalibPos.AxisList[0].Axis = this.AxisX;
            this.Gripper1CalibPos.AxisList[1].Axis = this.AxisY;

            this.Gripper2CalibPos.AxisList[0].Axis = this.AxisX;
            this.Gripper2CalibPos.AxisList[1].Axis = this.AxisY;

            this.Gripper3CalibPos.AxisList[0].Axis = this.AxisX;
            this.Gripper3CalibPos.AxisList[1].Axis = this.AxisY;

            if (this.UpCamTPHolePos.AxisList == null || this.UpCamTPHolePos.AxisList.Count == 0)
            {
                this.UpCamTPHolePos.Initialize();
            }

            this.UpCamTPHolePos.AxisList[0].Axis = this.AxisX;
            this.UpCamTPHolePos.AxisList[1].Axis = this.AxisY;

            if (this.Gripper1InputHolePos.AxisList == null || this.Gripper1InputHolePos.AxisList.Count == 0)
            {
                this.Gripper1InputHolePos.Initialize();
            }

            this.Gripper1InputHolePos.AxisList[0].Axis = this.AxisX;
            this.Gripper1InputHolePos.AxisList[1].Axis = this.AxisY;

            if (this.Gripper2InputHolePos.AxisList == null || this.Gripper2InputHolePos.AxisList.Count == 0)
            {
                this.Gripper2InputHolePos.Initialize();
            }

            this.Gripper2InputHolePos.AxisList[0].Axis = this.AxisX;
            this.Gripper2InputHolePos.AxisList[1].Axis = this.AxisY;

            if (this.Gripper3InputHolePos.AxisList == null || this.Gripper3InputHolePos.AxisList.Count == 0)
            {
                this.Gripper3InputHolePos.Initialize();
            }

            this.Gripper3InputHolePos.AxisList[0].Axis = this.AxisX;
            this.Gripper3InputHolePos.AxisList[1].Axis = this.AxisY;

            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper1CalibPos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper2CalibPos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper3CalibPos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.UpCamTPHolePos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper1InputHolePos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper2InputHolePos);
            this.HardWaresAndParams.AxisPosCollections.Add(this.Gripper3InputHolePos);

            if (this.PointLaser1CalibPos.AxisList == null || this.PointLaser1CalibPos.AxisList.Count == 0)
            {
                this.PointLaser1CalibPos.Initialize();
            }

            this.PointLaser1CalibPos.AxisList[0].Axis = this.AxisX;
            this.PointLaser1CalibPos.AxisList[1].Axis = this.AxisY;

            if (this.PointLaser2CalibPos.AxisList == null || this.PointLaser2CalibPos.AxisList.Count == 0)
            {
                this.PointLaser2CalibPos.Initialize();
            }

            this.PointLaser2CalibPos.AxisList[0].Axis = this.AxisX;
            this.PointLaser2CalibPos.AxisList[1].Axis = this.AxisY;

       
            if (this.PointLaser3CalibPos.AxisList == null || this.PointLaser3CalibPos.AxisList.Count == 0)
            {
                this.PointLaser3CalibPos.Initialize();
            }

            this.PointLaser3CalibPos.AxisList[0].Axis = this.AxisX;
            this.PointLaser3CalibPos.AxisList[1].Axis = this.AxisY;

            if (this.UpCamPointLaserCalibPos.AxisList == null || this.UpCamPointLaserCalibPos.AxisList.Count == 0)
            {
                this.UpCamPointLaserCalibPos.Initialize();
            }

            this.UpCamPointLaserCalibPos.AxisList[0].Axis = this.AxisX;
            this.UpCamPointLaserCalibPos.AxisList[1].Axis = this.AxisY;
            LaserCalibAxisPosCollections.Clear();
            this.LaserCalibAxisPosCollections.Add(PointLaser1CalibPos);
            this.LaserCalibAxisPosCollections.Add(PointLaser2CalibPos);
            this.LaserCalibAxisPosCollections.Add(PointLaser3CalibPos);
            this.LaserCalibAxisPosCollections.Add(UpCamPointLaserCalibPos);

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.HardWaresAndParams.ParamDataAndCommands.Add(CommonParamDataAndCommandItem);

            this.PointLaserCaibParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "点激光标定", CategoryPointLaser);
            InitializeConverter();
            return true;
        }

        private void InitializeConverter()
        {
            if (!string.IsNullOrEmpty(UpCamConverterName))
            {
                UpCamConverter = new CoordConverterHalcon();
                UpCamConverter.Initialize(UpCamConverterName);
            }

            if (!string.IsNullOrEmpty(DownCamConverterName))
            {
                DownCamConverter = new CoordConverterHalcon();
                DownCamConverter.Initialize(DownCamConverterName);
            }
        }


        [Buttonable("获取夹爪1位置", Category = CategoryCommon)]
        public void GetGripper1VisionPos()
        {
            if (this.CurrentROI != null && this.CurrentROI.HDrawObjs.Count == 1)
            {
                this.Gripper1VisionPos = new PointXY(this.CurrentROI.HDrawObjs[0].Col, this.CurrentROI.HDrawObjs[0].Row) { PointName = this.Gripper1VisionPos.PointName };
                this.UpdateProperty(nameof(Gripper1VisionPos));
            }
            else
            {
                MessageBoxHelper.ShowError("请绘制一个ROI");
            }

        }

        [Buttonable("获取夹爪2位置", Category = CategoryCommon)]
        public void GetGripper2VisionPos()
        {
            if (this.CurrentROI != null && this.CurrentROI.HDrawObjs.Count == 1)
            {
                this.Gripper2VisionPos = new PointXY(this.CurrentROI.HDrawObjs[0].Col, this.CurrentROI.HDrawObjs[0].Row) { PointName = this.Gripper2VisionPos.PointName };
                this.UpdateProperty(nameof(Gripper2VisionPos));

            }
            else
            {
                MessageBoxHelper.ShowError("请绘制一个ROI");
            }

        }

        [Buttonable("获取夹爪3位置", Category = CategoryCommon)]
        public void GetGripper3VisionPos()
        {
            if (this.CurrentROI != null && this.CurrentROI.HDrawObjs.Count == 1)
            {
                this.Gripper3VisionPos = new PointXY(this.CurrentROI.HDrawObjs[0].Col, this.CurrentROI.HDrawObjs[0].Row) { PointName = this.Gripper3VisionPos.PointName };
                this.UpdateProperty(nameof(Gripper3VisionPos));

            }
            else
            {
                MessageBoxHelper.ShowError("请绘制一个ROI");
            }

        }



        [Buttonable("计算夹爪相对距离", Category = CategoryCommon)]
        public void CalculateGripperRelPos()
        {
            var downCamBasePoint = DownCamConverter.BasePoint;// GetCurrentPosXY();

            InsPoint upCamPos = UpCamConverter.ImgToRuler(new Core.InsPoint(downCamBasePoint.X, downCamBasePoint.Y),
                   new PointF((float)(UpCamera.MyCameraParam.ImgWidth / 2.0), (float)(UpCamera.MyCameraParam.ImgHeigh / 2.0)));

            //this.CamRelPosForRotateCenter = new PointXY(upCamPos.x - downCamBasePoint.X, upCamPos.y - downCamBasePoint.Y) { PointName= this.CamRelPosForRotateCenter.PointName };

            //  gripper1Pos.x + downCamBasePoint.X - this.Gripper1CalibPos.GetX() 计算基于基准点的绝对位置
            //  gripper1Pos.x + downCamBasePoint.X - this.Gripper1CalibPos.GetX() - downCamBasePoint.X 计算基于基准点的相对距离

            //this.Gripper1RelPosForCenter = new PointXY(gripper1Pos.x + downCamBasePoint.X - this.Gripper1CalibPos.GetX() - downCamBasePoint.X,
            //    gripper1Pos.y + downCamBasePoint.Y - this.Gripper1CalibPos.GetY() - downCamBasePoint.Y)
            //{ PointName = this.Gripper1RelPosForCenter.PointName };

            var gripper1Pos = DownCamConverter.ImgToRuler(new InsPoint(this.Gripper1CalibPos.GetX(), this.Gripper1CalibPos.GetY()),
                      new PointF((float)this.Gripper1VisionPos.X, (float)this.Gripper1VisionPos.Y));
            this.Gripper1RelPosForCenter = new PointXY(gripper1Pos.x - this.Gripper1CalibPos.GetX(),
                gripper1Pos.y - this.Gripper1CalibPos.GetY())
            { PointName = this.Gripper1RelPosForCenter.PointName };

            var gripper2Pos = DownCamConverter.ImgToRuler(new InsPoint(this.Gripper2CalibPos.GetX(), this.Gripper2CalibPos.GetY()),
                  new PointF((float)this.Gripper2VisionPos.X, (float)this.Gripper2VisionPos.Y));
            this.Gripper2RelPosForCenter = new PointXY(gripper2Pos.x - this.Gripper2CalibPos.GetX(),
                gripper2Pos.y - this.Gripper2CalibPos.GetY())
            { PointName = this.Gripper2RelPosForCenter.PointName };

            var gripper3Pos = DownCamConverter.ImgToRuler(new InsPoint(this.Gripper3CalibPos.GetX(), this.Gripper3CalibPos.GetY()),
                  new PointF((float)this.Gripper3VisionPos.X, (float)this.Gripper3VisionPos.Y));
            this.Gripper3RelPosForCenter = new PointXY(gripper3Pos.x - this.Gripper3CalibPos.GetX(),
                 gripper3Pos.y - (float)this.Gripper3CalibPos.GetY())
            { PointName = this.Gripper3RelPosForCenter.PointName };


            if (this.CalibGripperBaseIndex.Value == 1)
            {
                this.UpCamTPHoleRelPosForGripper = new PointXY(Gripper1InputHolePos.GetX() - this.UpCamTPHolePos.GetX(),
               (float)this.Gripper1InputHolePos.GetY() - this.UpCamTPHolePos.GetY())
                { PointName = this.UpCamTPHoleRelPosForGripper.PointName };

                this.CamRelPosForRotateCenter = new PointXY(UpCamTPHoleRelPosForGripper.X + Gripper1RelPosForCenter.X,
                    UpCamTPHoleRelPosForGripper.Y + Gripper1RelPosForCenter.Y)
                { PointName = this.CamRelPosForRotateCenter.PointName };
            }
            else if (this.CalibGripperBaseIndex.Value == 2)
            {
                this.UpCamTPHoleRelPosForGripper = new PointXY(Gripper2InputHolePos.GetX() - this.UpCamTPHolePos.GetX(),
               (float)this.Gripper2InputHolePos.GetY() - this.UpCamTPHolePos.GetY())
                { PointName = this.UpCamTPHoleRelPosForGripper.PointName };

                this.CamRelPosForRotateCenter = new PointXY(UpCamTPHoleRelPosForGripper.X + Gripper2RelPosForCenter.X,
                    UpCamTPHoleRelPosForGripper.Y + Gripper2RelPosForCenter.Y)
                { PointName = this.CamRelPosForRotateCenter.PointName };
            }
            else if (this.CalibGripperBaseIndex.Value == 3)
            {
                this.UpCamTPHoleRelPosForGripper = new PointXY(Gripper3InputHolePos.GetX() - this.UpCamTPHolePos.GetX(),
               (float)this.Gripper3InputHolePos.GetY() - this.UpCamTPHolePos.GetY())
                { PointName = this.UpCamTPHoleRelPosForGripper.PointName };

                this.CamRelPosForRotateCenter = new PointXY(UpCamTPHoleRelPosForGripper.X + Gripper3RelPosForCenter.X,
                    UpCamTPHoleRelPosForGripper.Y + Gripper3RelPosForCenter.Y)
                { PointName = this.CamRelPosForRotateCenter.PointName };
            }

            this.Gripper1RelPosForCam = new PointXY(CamRelPosForRotateCenter.X - Gripper1RelPosForCenter.X,
            CamRelPosForRotateCenter.Y - Gripper1RelPosForCenter.Y)
            { PointName = Gripper1RelPosForCam.PointName };

            this.Gripper2RelPosForCam = new PointXY(CamRelPosForRotateCenter.X - Gripper2RelPosForCenter.X,
               CamRelPosForRotateCenter.Y - Gripper2RelPosForCenter.Y)
            { PointName = Gripper2RelPosForCam.PointName };

            this.Gripper3RelPosForCam = new PointXY(CamRelPosForRotateCenter.X - Gripper3RelPosForCenter.X,
             CamRelPosForRotateCenter.Y - Gripper3RelPosForCenter.Y)
            { PointName = Gripper3RelPosForCam.PointName };

            this.UpdateProperty(nameof(CamRelPosForRotateCenter));
            this.UpdateProperty(nameof(Gripper1RelPosForCenter));
            this.UpdateProperty(nameof(Gripper2RelPosForCenter));
            this.UpdateProperty(nameof(Gripper3RelPosForCenter));
            this.UpdateProperty(nameof(UpCamTPHoleRelPosForGripper));

            this.UpdateProperty(nameof(Gripper1RelPosForCam));
            this.UpdateProperty(nameof(Gripper2RelPosForCam));
            this.UpdateProperty(nameof(Gripper3RelPosForCam));
        }

        [Buttonable("移动到相机相对位置", Category = CategoryCommon)]
        public void MoveToCamRelPosForRotateCenter() => this.MoveToRelXY(CamRelPosForRotateCenter.X, CamRelPosForRotateCenter.Y);
        [Buttonable("移动到夹爪1相对位置", Category = CategoryCommon)]
        public void MoveToGripper1RelPosForCenter() => this.MoveToRelXY(Gripper1RelPosForCenter.X, Gripper1RelPosForCenter.Y);
        [Buttonable("移动到夹爪2相对位置", Category = CategoryCommon)]
        public void MoveToGripper2RelPosForCenter() => this.MoveToRelXY(Gripper2RelPosForCenter.X, Gripper2RelPosForCenter.Y);
        [Buttonable("移动到夹爪3相对位置", Category = CategoryCommon)]
        public void MoveToGripper3RelPosForCenter() => this.MoveToRelXY(Gripper3RelPosForCenter.X, Gripper3RelPosForCenter.Y);

        [Buttonable("移动到夹爪1相对相机位置", Category = CategoryCommon)]
        public void MoveToGripper1RelPosForCam() => this.MoveToRelXY(Gripper1RelPosForCamWithOffset.X, Gripper1RelPosForCamWithOffset.Y);
        [Buttonable("移动到夹爪2相对相机位置", Category = CategoryCommon)]
        public void MoveToGripper2RelPosForCam() => this.MoveToRelXY(Gripper2RelPosForCamWithOffset.X, Gripper2RelPosForCamWithOffset.Y);
        [Buttonable("移动到夹爪3相对相机位置", Category = CategoryCommon)]
        public void MoveToGripper3RelPosForCam() => this.MoveToRelXY(Gripper3RelPosForCamWithOffset.X, Gripper3RelPosForCamWithOffset.Y);

        [Buttonable("移动到夹爪1到孔1绝对位置", Category = CategoryCommon)]
        public void MoveToGripper1RelPosForHole() => this.MoveToTragetXY(this.UpCamTPHolePos.GetX() + Gripper1RelPosForCam.X + Gripper1OffsetX, this.UpCamTPHolePos.GetY() + Gripper1RelPosForCam.Y + Gripper1OffsetY);
        [Buttonable("移动到夹爪2到孔1绝对位置", Category = CategoryCommon)]
        public void MoveToGripper2RelPosForHole() => this.MoveToTragetXY(this.UpCamTPHolePos.GetX() + Gripper2RelPosForCam.X + Gripper2OffsetX, this.UpCamTPHolePos.GetY() + Gripper2RelPosForCam.Y + Gripper2OffsetY);
        [Buttonable("移动到夹爪3到孔1绝对位置", Category = CategoryCommon)]
        public void MoveToGripper3RelPosForHole() => this.MoveToTragetXY(this.UpCamTPHolePos.GetX() + Gripper3RelPosForCam.X + Gripper3OffsetX, this.UpCamTPHolePos.GetY() + Gripper3RelPosForCam.Y + Gripper3OffsetY);
        
        [Buttonable("计算夹爪1Offset", Category = CategoryCommon)]
        public void CalculateGripper1OffsetForHole()
        {
            var xy = this.GetCurrentPosXY();
            Gripper1OffsetX.Value = this.Gripper1InputHolePos.GetX() - (this.UpCamTPHolePos.GetX() + Gripper1RelPosForCam.X);
            Gripper1OffsetY.Value = this.Gripper1InputHolePos.GetY() - (this.UpCamTPHolePos.GetY() + Gripper1RelPosForCam.Y);
        }
        [Buttonable("计算夹爪2Offset", Category = CategoryCommon)]
        public void CalculateGripper2OffsetForHole()
        {
            var xy = this.GetCurrentPosXY();
            Gripper2OffsetX.Value = this.Gripper2InputHolePos.GetX() - (this.UpCamTPHolePos.GetX() + Gripper2RelPosForCam.X);
            Gripper2OffsetY.Value = this.Gripper2InputHolePos.GetY() - (this.UpCamTPHolePos.GetY() + Gripper2RelPosForCam.Y);
        }
        [Buttonable("计算夹爪3Offset", Category = CategoryCommon)]
        public void CalculateGripper3OffsetForHole()
        {
            var xy = this.GetCurrentPosXY();
            Gripper3OffsetX.Value = this.Gripper3InputHolePos.GetX() - (this.UpCamTPHolePos.GetX() + Gripper3RelPosForCam.X);
            Gripper3OffsetY.Value = this.Gripper3InputHolePos.GetY() - (this.UpCamTPHolePos.GetY() + Gripper3RelPosForCam.Y);
        }

        [Buttonable("移动旋转中心到相机中心对位置", Category = CategoryPointLaser)]
        public void MoveToRotateCenterToCamRelPos()
        {
            var currentPosxy = this.GetCurrentPosXY();
            this.MoveToTragetXY(currentPosxy.X + CamRelPosForRotateCenter.X, currentPosxy.Y + CamRelPosForRotateCenter.Y);
        }

        [Buttonable("移动点激光1到转中心相对位置", Category = CategoryPointLaser)]
        public void MoveToPointLaser1RelPosForRotate()
        {
            var currentPosxy = this.GetCurrentPosXY();
            this.MoveToTragetXY(currentPosxy.X - PointLaser1RelPosForCenter.X, currentPosxy.Y - PointLaser1RelPosForCenter.Y);
        }

        [Buttonable("移动点激光2到转中心相对位置", Category = CategoryPointLaser)]
        public void MoveToPointLaser2RelPosForRotate()
        {
            var currentPosxy = this.GetCurrentPosXY();
            this.MoveToTragetXY(currentPosxy.X - PointLaser2RelPosForCenter.X, currentPosxy.Y - PointLaser2RelPosForCenter.Y);
        }

        [Buttonable("移动点激光3到转中心相对位置", Category = CategoryPointLaser)]
        public void MoveToPointLaser3RelPosForRotate()
        {
            var currentPosxy = this.GetCurrentPosXY();
            this.MoveToTragetXY(currentPosxy.X - PointLaser3RelPosForCenter.X, currentPosxy.Y - PointLaser3RelPosForCenter.Y);
        }

        [Buttonable("获取点激光当前值", Category = CategoryPointLaser)]
        public void GetPointLaserCurrentValues()
        {
            if (this.PointMeasureLaser != null)
            {
                this.PointMeasureLaser.GetSingleData(1, out double value1);
                this.PointMeasureLaser.GetSingleData(2, out double value2);
                this.PointMeasureLaser.GetSingleData(3, out double value3);

                this.PointLaser1CurrentZValue.Value = value1;
                this.PointLaser2CurrentZValue.Value = value2;
                this.PointLaser3CurrentZValue.Value = value3;
            }
        }

        [Buttonable("注册点激光基准值", Category = CategoryPointLaser)]
        public void RegisterPointLaserBaseValue()
        {
            if (this.PointMeasureLaser != null)
            {
                this.PointMeasureLaser.GetSingleData(1, out double value1);
                this.PointMeasureLaser.GetSingleData(2, out double value2);
                this.PointMeasureLaser.GetSingleData(3, out double value3);

                this.PointLaser1BaseZValue.Value = value1;
                this.PointLaser2BaseZValue.Value = value2;
                this.PointLaser3BaseZValue.Value = value3;
            }
        }

        [Buttonable("计算点激光Z相对位置", Category = CategoryPointLaser)]
        public void CalPointLaserRelPosZ()
        {
            //PointLaser1BaseZValue 值为负值，使用+
            this.PointLaser1ZPos.Value = CalibPlatePosZ + this.PointLaser1BaseZValue.Value;
            this.PointLaser2ZPos.Value = CalibPlatePosZ + this.PointLaser2BaseZValue.Value;
            this.PointLaser3ZPos.Value = CalibPlatePosZ + this.PointLaser3BaseZValue.Value;
        }

        [Buttonable("计算点激光相对距离", Category = CategoryPointLaser)]
        public void CalculatePointLaserPos()
        {
            var downCamBasePoint = DownCamConverter.BasePoint;// GetCurrentPosXY();

            InsPoint upCamPos = UpCamConverter.ImgToRuler(new Core.InsPoint(downCamBasePoint.X, downCamBasePoint.Y),
                   new PointF((float)(UpCamera.MyCameraParam.ImgWidth / 2.0), (float)(UpCamera.MyCameraParam.ImgHeigh / 2.0)));


            this.PointLaser1RelPosForCam = new PointXY(PointLaser1CalibPos.GetX() - UpCamPointLaserCalibPos.GetX(),
                PointLaser1CalibPos.GetY() - UpCamPointLaserCalibPos.GetY())
            { PointName = PointLaser1RelPosForCam.PointName };

            this.PointLaser2RelPosForCam = new PointXY(PointLaser2CalibPos.GetX() - UpCamPointLaserCalibPos.GetX(),
                 PointLaser2CalibPos.GetY() - UpCamPointLaserCalibPos.GetY())
            { PointName = PointLaser2RelPosForCam.PointName };

            this.PointLaser3RelPosForCam = new PointXY(PointLaser3CalibPos.GetX() - UpCamPointLaserCalibPos.GetX(),
                PointLaser3CalibPos.GetY() - UpCamPointLaserCalibPos.GetY())
            { PointName = PointLaser3RelPosForCam.PointName };


            this.PointLaser1RelPosForCenter = new PointXY(this.CamRelPosForRotateCenter.X - this.PointLaser1RelPosForCam.X,
                    this.CamRelPosForRotateCenter.Y - this.PointLaser1RelPosForCam.Y)
            { PointName = this.PointLaser1RelPosForCenter.PointName };

            this.PointLaser2RelPosForCenter = new PointXY(this.CamRelPosForRotateCenter.X - this.PointLaser2RelPosForCam.X,
                   this.CamRelPosForRotateCenter.Y - this.PointLaser2RelPosForCam.Y)
            { PointName = this.PointLaser2RelPosForCenter.PointName };

            this.PointLaser3RelPosForCenter = new PointXY(this.CamRelPosForRotateCenter.X - this.PointLaser3RelPosForCam.X,
                   this.CamRelPosForRotateCenter.Y - this.PointLaser3RelPosForCam.Y)
            { PointName = this.PointLaser3RelPosForCenter.PointName };

            this.UpdateProperty(nameof(PointLaser1RelPosForCam));
            this.UpdateProperty(nameof(PointLaser2RelPosForCam));
            this.UpdateProperty(nameof(PointLaser3RelPosForCam));

            this.UpdateProperty(nameof(PointLaser1RelPosForCenter));
            this.UpdateProperty(nameof(PointLaser2RelPosForCenter));
            this.UpdateProperty(nameof(PointLaser3RelPosForCenter));
        }


    }
}
