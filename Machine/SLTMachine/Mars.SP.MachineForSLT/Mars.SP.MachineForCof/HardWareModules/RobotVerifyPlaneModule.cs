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
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class RobotVerifyPlaneModule : HardwareModuleWithMulitAxisAndCam
    {

        public RobotVerifyPlaneModule() 
        {
            this.DisplayName = "Robot平面校正模块";
            this.Name = "RobotVerifyPlaneModule";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ModuleBaseWithCommandDemoView(this);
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


        [Browsable(true)]
        [DisplayName("机械手上相机")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string RobotUpCameraName { get; set; } = "FilmUpCamera";

        [XmlIgnore]
        public CameraBase RobotUpCamera { get; set; }

        [Browsable(true)]
        [DisplayName("点激光")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetPointMeasureLaserNames",
          WindowTitle = "选择点激光")]
        public string PointLaserName { get; set; }

        [XmlIgnore]
        public PointMeasureLaserBase PointMeasureLaser;


        [Browsable(true)]
        [DisplayName("夹爪和测距仪位置标定模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string GripperAndLaserPosCalibModuleName { get; set; }
        [XmlIgnore]
        public GripperPosCalibModule GripperAndLaserPosCalibModule;

        public SixAxisRobotArmPosCollection SalvePlaneVerify1Posxyz { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "服务器平面矫正位置1", AxisNum = 6 };
        public SixAxisRobotArmPosCollection SalvePlaneVerify2Posxyz { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "服务器平面矫正位置2", AxisNum = 6 };
        public SixAxisRobotArmPosCollection SalvePlaneVerify3Posxyz { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "服务器平面矫正位置3", AxisNum = 6 };
        public SixAxisRobotArmPosCollection SalvePlaneVerify4Posxyz { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "服务器平面矫正位置4", AxisNum = 6 };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RxBasePos { get; set; } = new ParamDataItenNum() { Label = "Rx基准位置" };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RyBasePos { get; set; } = new ParamDataItenNum() { Label = "Ry基准位置" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RzBasePos { get; set; } = new ParamDataItenNum() { Label = "Rz基准位置" };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt ProductIndex { get; set; } = new ParamDataItemInt() { Label = "产品序号" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RxOffset { get; set; } = new ParamDataItenNum() { Label = "Rx矫正偏差" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RyOffset { get; set; } = new ParamDataItenNum() { Label = "Ry矫正偏差" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RxOffsetMaxThreshold { get; set; } = new ParamDataItenNum() { Label = "Rx矫正偏差最大阈值" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RyOffsetMaxThreshold { get; set; } = new ParamDataItenNum() { Label = "Rx矫正偏差最大阈值" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt AdjustMaxTime { get; set; } = new ParamDataItemInt() { Label = "最大调整次数" };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum RxRyAdjustMinThreshold { get; set; } = new ParamDataItenNum() { Label = "RxRy调整结束阈值", DecimalPlaces = 4 };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum Insert_PullOutPosZ { get; set; } = new ParamDataItenNum() { Label = "插入/拔出Z高度", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt AdjustIntervalTime { get; set; } = new ParamDataItemInt() { Label = "调平间隔时间(ms)", Value = 500 };
        private int _productIndex => ProductIndex.Value - 1;

        public PointXYZ DrawerOffset = new PointXYZ();

        [XmlIgnore]
        public PointXYZ DrawerOffset2 = new PointXYZ();

        private PointXYZ _planeVerifyCamOffset = new PointXYZ();
        public PointXYZ PlaneVerifyCamOffset
        {
            get { return _planeVerifyCamOffset; }
            set { UpdateProperty(ref _planeVerifyCamOffset, value); }
        }

        [XmlIgnore]
        public double RxResult {  get; set; }

        [XmlIgnore]
        public double RyResult { get; set; }

        [XmlIgnore]
        public Dictionary<int, List<int>> VerifyPlaneProductIndexGroupDic = new Dictionary<int, List<int>>();
        [XmlIgnore]
        public List<AxisPosCollection> VerifyPlanePosAxisPosCollections = new List<AxisPosCollection>();
        [XmlIgnore]
        public List<VerifyPlaneResultData> VerifyPlaneResultDatas = new List<VerifyPlaneResultData>();
        [XmlIgnore]
        public Dictionary<int, VerifyPlaneResultData> VerifyPlaneResultDataDic = new Dictionary<int, VerifyPlaneResultData>();

        private int _currentPosIndex = -1;
        [XmlIgnore]
        public int CurrentPosIndex => _currentPosIndex;
        private int _tempPosIndex = -2;
        [XmlIgnore]
        public bool IsChangedPosIndex = true;

        [Browsable(true)]
        [DisplayName("Robot用户")]
        public short RobotUser { get; set; } = 2;

        [Browsable(true)]
        [DisplayName("Robot工具")]
        public short RobotTool { get; set; } = 0;

        private string _coordStr => $"user={this.RobotUser},tool={this.RobotTool}";

        public override bool Create()
        {
            SalvePlaneVerify1Posxyz.Initialize();
            SalvePlaneVerify2Posxyz.Initialize();
            SalvePlaneVerify3Posxyz.Initialize();
            SalvePlaneVerify4Posxyz.Initialize();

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

                AxisRx = (AxisBase)MotionCard.GetAxis(AxisRxName);
                AxisRy = (AxisBase)MotionCard.GetAxis(AxisRyName);

                if (AxisRx == null || AxisRy == null)
                    throw new Exception("One or more axes are not found in the motion card.");

                this.HardWaresAndParams.DeviceComponents.Remove(AxisR);
                this.HardWaresAndParams.DeviceComponents.Add(AxisRx);
                this.HardWaresAndParams.DeviceComponents.Add(AxisRy);
                this.HardWaresAndParams.DeviceComponents.Add(AxisR);

                CameraBaseList.Clear();
                IDevice cam1 = devices.FirstOrDefault(d => d.Name == RobotUpCameraName);
                RobotUpCamera = cam1 as CameraBase;
                if (RobotUpCamera == null)
                    throw new ArgumentNullException(nameof(RobotUpCamera), "RobotUpCamera cannot be null.");

                CameraBaseList.Add(RobotUpCamera);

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
            bool rtn = base.Initialize();

            this.AddCommandAndParam(this._commands, this._paramItems, "通用", CategoryCommon);

            this.GripperAndLaserPosCalibModule = ModuleManager.Instance.GetModuleByName(this.GripperAndLaserPosCalibModuleName) as GripperPosCalibModule;
            this.HardwareModuleBaseList.Add(GripperAndLaserPosCalibModule);
            List<AxisPosCollection> axisPosCollections = new List<AxisPosCollection>();
            axisPosCollections.Add(SalvePlaneVerify1Posxyz);
            axisPosCollections.Add(SalvePlaneVerify2Posxyz);
            axisPosCollections.Add(SalvePlaneVerify3Posxyz);
            axisPosCollections.Add(SalvePlaneVerify4Posxyz);

            axisPosCollections.ForEach(a =>
            {
                a.AxisList[0].Axis = this.AxisX;
                a.AxisList[1].Axis = this.AxisY;
                a.AxisList[2].Axis = this.AxisZ;
                a.AxisList[3].Axis = this.AxisRx;
                a.AxisList[4].Axis = this.AxisRy;
                a.AxisList[5].Axis = this.AxisR;

                ((SixAxisRobotArmPosCollection)a).RobotUser = RobotUser;
                ((SixAxisRobotArmPosCollection)a).RobotTool = RobotTool;
                ((SixAxisRobotArmPosCollection)a).SixAxisRobotArmBase = (SixAxisRobotArmBase)this.MotionCard;
            });


            this.HardWaresAndParams.AxisPosCollections.Add(SalvePlaneVerify1Posxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(SalvePlaneVerify2Posxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(SalvePlaneVerify3Posxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(SalvePlaneVerify4Posxyz);

            this.VerifyPlanePosAxisPosCollections.Clear();
            this.VerifyPlanePosAxisPosCollections.Add(SalvePlaneVerify1Posxyz);
            this.VerifyPlanePosAxisPosCollections.Add(SalvePlaneVerify2Posxyz);
            this.VerifyPlanePosAxisPosCollections.Add(SalvePlaneVerify3Posxyz);
            this.VerifyPlanePosAxisPosCollections.Add(SalvePlaneVerify4Posxyz);

            this.VerifyPlaneProductIndexGroupDic.Clear();
            this.VerifyPlaneProductIndexGroupDic.Add(0, new List<int> { 0, 1, 2 });
            this.VerifyPlaneProductIndexGroupDic.Add(1, new List<int> { 3, 4, 5 });
            this.VerifyPlaneProductIndexGroupDic.Add(2, new List<int> { 6, 7, 8 });
            this.VerifyPlaneProductIndexGroupDic.Add(3, new List<int> { 9, 10, 11 });
            this.IniVerifyPlaneResultDataDic();

            return rtn;
        }


        public void IniVerifyPlaneResultDataDic()
        {
            this.VerifyPlaneResultDataDic.Clear();
            //foreach (var item in VerifyPlaneResultDataDic)
            {
                this.VerifyPlaneResultDataDic.Add(0, null);
                this.VerifyPlaneResultDataDic.Add(1, null);
                this.VerifyPlaneResultDataDic.Add(2, null);
                this.VerifyPlaneResultDataDic.Add(3, null);
            }
        }

        public bool GetPointLaserCurrentValue(out List<double> values)
        {
            bool rtn = GetPointLaserCurrentValueOnlyGoodValue(out values);
            return values.Count == 3 && rtn;
        }

        public bool GetPointLaserCurrentValueOnlyGoodValue(out List<double> values)
        {
            bool rtn = false;
            values = new List<double>();
            if (this.PointMeasureLaser != null)
            {
                rtn = this.PointMeasureLaser.GetMultiData(new List<int>() { 1, 2, 3 }, out List<double> values1);

                foreach (double val in values1)
                {
                    if (val >= this.PointMeasureLaser.LaserParam.MinValue && val <= this.PointMeasureLaser.LaserParam.MaxValue)
                        values.Add(val);
                }
            }

            return rtn;
        }


        public bool GetCurrentMeasurePlaneWithZLaserValueInvited(out double planeZ)
        {
            bool rtn = false;
            planeZ = 0;
            if (GetPointLaserCurrentValueOnlyGoodValue(out List<double> values))
            {
                planeZ = GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList.Average(p => p.Z) - values.Average();
                rtn = true;
            }

            return rtn;
        }
        public bool CalculateInsert_PullOutPosWithZLaserValueInvited(out double z)
        {
            bool rtn = false;
            var currentPos = this.GetCurrentPosXYZ();
            rtn = GetCurrentMeasurePlaneWithZLaserValueInvited(out double averageZ);
            double offsetz = averageZ - GripperAndLaserPosCalibModule.CalibPlatePosZ;
            z = currentPos.Z + offsetz;

            return rtn;
        }

        public bool GetCurrentPlanePointList(out List<PointXYZ> pointXYZs)
        {
            bool rtn = false;
            pointXYZs = new List<PointXYZ>();
            rtn = this.GetPointLaserCurrentValue(out List<double> values);
            if (rtn && values.Count == GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList.Count)
            {
                for (int i = 0; i < GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList.Count; i++)
                {
                    PointXYZ pointXYZ = GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList[i];
                    pointXYZ = new PointXYZ(pointXYZ.X, pointXYZ.Y, pointXYZ.Z - values[i]);
                    pointXYZs.Add(pointXYZ);
                }
            }

            return (pointXYZs.Count == 3) && rtn;
        }

        private MHalcon _mHalcon = new MHalcon();
        public bool CalPlaneRotateAngle(out double rx, out double ry, out HTuple hom_3D)
        {
            rx = 0; ry = 0; hom_3D = null;
            bool rtn = GetCurrentPlanePointList(out List<PointXYZ> points);
            List<PointXYZ> currentBasePointList = new List<PointXYZ>();
            if (rtn) GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList.ForEach(p => currentBasePointList.Add(new PointXYZ(p.X, p.Y, points.Average(p1 => p1.Z))));
            if (rtn) rtn &= this._mHalcon.GetTwoPlaneAngle(currentBasePointList, points, out rx, out ry, out double rz, out hom_3D);
            //取反操作？hrj 0728
            rx = -rx;
            ry = -ry;
            this.RxOffset.Value = rx;
            this.RyOffset.Value = ry;
            return rtn;
        }

        public AxisPosCollection GetPlaneMeasurePos(int productindex)
        {
            AxisPosCollection axisPosCollection = null;

            foreach (var item in VerifyPlaneProductIndexGroupDic)
            {
                if (item.Value.Contains(productindex))
                {
                    axisPosCollection = VerifyPlanePosAxisPosCollections[item.Key];
                    _currentPosIndex = item.Key;
                    if (_currentPosIndex != _tempPosIndex)
                    {
                        _tempPosIndex = _currentPosIndex;
                        this.IsChangedPosIndex = true;
                    }
                    else { this.IsChangedPosIndex = false; }
                    return axisPosCollection;
                }
                
            }

            return axisPosCollection;
        }

        public void ResetPosIndex()
        {
            _currentPosIndex = -1;
            _tempPosIndex = -2;
        }


        public bool MoveToMeaserPointByProductIndex(int productindex)
        {
            bool rtn = false;
            var pos = this.GetPlaneMeasurePos(productindex);
            if (pos != null)
            {
                var posClone = pos.Clone();
                posClone.SetRelOffsetPos(this.DrawerOffset);
                rtn = this.MoveTo(posClone);
            }

            return rtn;
        }

        private double _rx;
        private double _ry;
        private HTuple _hom_3D;


        public bool AdjustPlane()
        {
            bool rtn = false;
            rtn = this.AxisX.GetEncRule(out double currentXPos);
            rtn &= this.AxisY.GetEncRule(out double currentYPos);
            rtn &= this.AxisRx.GetEncRule(out double currentRxPos);
            rtn &= this.AxisRy.GetEncRule(out double currentRyPos);
            double x = -this._rotateCenterOffset.X + currentXPos;
            double y = -this._rotateCenterOffset.Y + currentYPos;
            double rx = this._rx + currentRxPos;
            double ry = this._ry + currentRyPos;
            if (Math.Abs(this._rx) <= this.RxOffsetMaxThreshold && Math.Abs(this._ry) <= this.RyOffsetMaxThreshold)
            {
                if (rtn) rtn = this.MotionCard.Move(new List<AxisBase>() { this.AxisX, this.AxisY, this.AxisRx, this.AxisRy },
                   new List<double>() { x, y, rx, ry }, this._vel, this._acc, EMoveMode.Abs);
            }

            return rtn;
        }

        private List<PointXYZ> _rotateCurrentPointList = new List<PointXYZ>();
        private List<PointXYZ> _rotateBasePointXYZList = new List<PointXYZ>();

        private PointXYZ _rotateCenterOffset;
        private PointXYZ _camCenterOffset;
        public bool CalAfterVerifyPosOffset(HTuple hom_3D)
        {
            bool rtn = false;
            rtn = GetCurrentPlanePointList(out List<PointXYZ> currentPointXYZList);
            var basePointXYZList = GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList;
            _rotateCurrentPointList.Clear();
            _rotateBasePointXYZList.Clear();
            if (currentPointXYZList.Count == basePointXYZList.Count && basePointXYZList.Count > 0)
            {
                for (int i = 0; i < basePointXYZList.Count; i++)
                {
                    this._mHalcon.AffineTransPoint_3d(hom_3D, currentPointXYZList[i], out PointXYZ currentPoint);
                    this._mHalcon.AffineTransPoint_3d(hom_3D, basePointXYZList[i], out PointXYZ basePoint);

                    this._rotateCurrentPointList.Add(currentPoint);
                    this._rotateBasePointXYZList.Add(basePoint);
                }
            }

            double currentZ = currentPointXYZList.Average(p => p.Z);
            PointXYZ rotateCenterPoint = new PointXYZ(0, 0, currentZ);
            this._mHalcon.AffineTransPoint_3d(hom_3D, rotateCenterPoint, out PointXYZ rotateCenterPoint1);
            List<PointXYZ> currentBasePointList = new List<PointXYZ>();
            this._rotateBasePointXYZList.ForEach(p => currentBasePointList.Add(new PointXYZ(p.X, p.Y, currentZ)));

            this._mHalcon.Intersection_Line_Plane(currentBasePointList, new PointXYZ(), rotateCenterPoint1, out PointXYZ intersetionPoint1, out bool isParallel1);

            _rotateCenterOffset = new PointXYZ(rotateCenterPoint.X - rotateCenterPoint1.X,
                rotateCenterPoint.Y - intersetionPoint1.Y, rotateCenterPoint.Z - rotateCenterPoint1.Z);

            double offsetX = -currentPointXYZList.Average(p => p.X) + this._rotateCurrentPointList.Average(p => p.X);
            double offsetY = -currentPointXYZList.Average(p => p.Y) + this._rotateCurrentPointList.Average(p => p.Y);

            if (this.RzBasePos.Value != 0)
            {
                _rotateCenterOffset = new PointXYZ(-offsetX, -offsetY, 0);
            }
            else
                _rotateCenterOffset = new PointXYZ(offsetX, offsetY, 0);


            PointXYZ camCenterPoint = GripperAndLaserPosCalibModule.CamRelPosForRotateCenterXYZ;
            this._mHalcon.AffineTransPoint_3d(hom_3D, camCenterPoint, out PointXYZ camCenterPoint1);


            this._mHalcon.Intersection_Line_Plane(basePointXYZList, new PointXYZ(camCenterPoint1.X, camCenterPoint1.Y, camCenterPoint1.Z + 100), rotateCenterPoint,
               out PointXYZ intersetionPoint2, out bool isParallel2);
            if (this.RzBasePos.Value != 0)
            {

                _camCenterOffset = new PointXYZ(-(camCenterPoint.X - camCenterPoint1.X),
                  -(camCenterPoint.Y - camCenterPoint1.Y), camCenterPoint.Z - camCenterPoint1.Z);
            }
            else
                _camCenterOffset = new PointXYZ(camCenterPoint.X - camCenterPoint1.X,
                camCenterPoint.Y - camCenterPoint1.Y, camCenterPoint.Z - camCenterPoint1.Z);
            return rtn;
        }

        public bool CalAfterVerifyPosOffset_Inverse(HTuple hom_3D)
        {
            bool rtn = false;
            rtn = GetCurrentPlanePointList(out List<PointXYZ> currentPointXYZList);
            var basePointXYZList = GripperAndLaserPosCalibModule.PointLaserRelPosForCenterList;
            _rotateCurrentPointList.Clear();
            _rotateBasePointXYZList.Clear();
            if (currentPointXYZList.Count == basePointXYZList.Count && basePointXYZList.Count > 0)
            {
                for (int i = 0; i < basePointXYZList.Count; i++)
                {
                    this._mHalcon.AffineTransPoint_3d(hom_3D, currentPointXYZList[i], out PointXYZ currentPoint);
                    this._mHalcon.AffineTransPoint_3d(hom_3D, basePointXYZList[i], out PointXYZ basePoint);

                    this._rotateCurrentPointList.Add(currentPoint);
                    this._rotateBasePointXYZList.Add(basePoint);
                }
            }

            double currentZ = currentPointXYZList.Average(p => p.Z);
            PointXYZ rotateCenterPoint = new PointXYZ(0, 0, currentZ);
            this._mHalcon.AffineTransPoint_3d(hom_3D, rotateCenterPoint, out PointXYZ rotateCenterPoint1);
            List<PointXYZ> currentBasePointList = new List<PointXYZ>();
            this._rotateBasePointXYZList.ForEach(p => currentBasePointList.Add(new PointXYZ(p.X, p.Y, currentZ)));

            this._mHalcon.Intersection_Line_Plane(currentBasePointList, new PointXYZ(), rotateCenterPoint1, out PointXYZ intersetionPoint1, out bool isParallel1);

            _rotateCenterOffset = new PointXYZ(rotateCenterPoint.X - rotateCenterPoint1.X,
                rotateCenterPoint.Y - intersetionPoint1.Y, rotateCenterPoint.Z - rotateCenterPoint1.Z);

            double offsetX = -currentPointXYZList.Average(p => p.X) + this._rotateCurrentPointList.Average(p => p.X);
            double offsetY = -currentPointXYZList.Average(p => p.Y) + this._rotateCurrentPointList.Average(p => p.Y);

            if (this.RzBasePos.Value != 0)
            {
                _rotateCenterOffset = new PointXYZ(-offsetX, -offsetY, 0);
            }
            else
                _rotateCenterOffset = new PointXYZ(offsetX, offsetY, 0);


            PointXYZ camCenterPoint = GripperAndLaserPosCalibModule.CamRelPosForRotateCenterXYZ;
            this._mHalcon.AffineTransPoint_3d(hom_3D, camCenterPoint, out PointXYZ camCenterPoint1);

            this._mHalcon.Intersection_Line_Plane(basePointXYZList, new PointXYZ(camCenterPoint1.X, camCenterPoint1.Y, camCenterPoint1.Z + 100), rotateCenterPoint,
               out PointXYZ intersetionPoint2, out bool isParallel2);
            if (this.RzBasePos.Value != 0)
            {
                _camCenterOffset = new PointXYZ(-(camCenterPoint.X - camCenterPoint1.X),
                  -(camCenterPoint.Y - camCenterPoint1.Y), camCenterPoint.Z - camCenterPoint1.Z);
            }
            else
                _camCenterOffset = new PointXYZ(camCenterPoint.X - camCenterPoint1.X,
                camCenterPoint.Y - camCenterPoint1.Y, camCenterPoint.Z - camCenterPoint1.Z);
            return rtn;
        }


        public bool MeaserAndVerifyPlane(int index)
        {
            bool rtn = false;
            if (this.VerifyPlaneResultDataDic.ContainsKey(this._currentPosIndex) && this.VerifyPlaneResultDataDic[_currentPosIndex] != null)
            {
                this.RxResult = this.VerifyPlaneResultDataDic[_currentPosIndex].RxResult;
                this.RyResult = this.VerifyPlaneResultDataDic[_currentPosIndex].RyResult;
                this._rx = RxResult;
                this._ry = RyResult;
                rtn = this.MotionCard.Move(new List<AxisBase>() { this.AxisRx, this.AxisRy },
                                  new List<double>() { this._rx, this._ry }, this._vel, this._acc, EMoveMode.Abs);
                this.PlaneVerifyCamOffset = this.VerifyPlaneResultDataDic[_currentPosIndex].PlaneVerifyCamOffset;
                this.Insert_PullOutPosZ.Value = this.VerifyPlaneResultDataDic[_currentPosIndex].Insert_PullOutPosZ;
                return true;
            }
            else
            {
                for (int i = 0; i < 2; i++)//校平失败后再尝试一次，共校正2次
                {
                    //增加rxry角度对xy的影响
                    rtn = MoveToCompensation(index);

                    if (rtn)
                    {
                        rtn &= this.AxisRx.GetEncRule(out double currentRxPos);
                        rtn &= this.AxisRy.GetEncRule(out double currentRyPos);
                        double rxoffset = currentRxPos - this.RxBasePos;
                        double ryoffset = currentRyPos - this.RyBasePos;

                        var _hom = this._mHalcon.GetHom_3D(rxoffset, ryoffset);
                        this.CalAfterVerifyPosOffset(_hom);
                        var offset = this._camCenterOffset;

                        rtn &= this.AxisX.GetEncRule(out double currentXPos);
                        rtn &= this.AxisY.GetEncRule(out double currentYPos);

                        this.DrawerOffset2.X = offset.X;
                        this.DrawerOffset2.Y = offset.Y;

                        rtn &= this.MotionCard.Move(new List<AxisBase>() { this.AxisX, this.AxisY, this.AxisRx, this.AxisRy },
                            new List<double>() { currentXPos + offset.X, currentYPos + offset.Y, this.RxBasePos.Value, this.RyBasePos.Value }, this._vel, this._acc, EMoveMode.Abs);
                    }

                    //rtn = MoveToXYRPlane();
                    Thread.Sleep((int)(AdjustIntervalTime.Value / 2.0));

                    //if (rtn) rtn = MoveToMeaserPointByProductIndex(index);
                    if (rtn)
                    {

                        for (int j = 0; j < this.AdjustMaxTime.Value; j++)
                        {
                            this.CalPlaneRotateAngle(out _rx, out _ry, out _hom_3D);
                            string msg = $"调平次数{j + 1},rx,{_rx:F4},ry,{_ry:F5}";
                            this.Parent.AddInfo(msg);
                            Debug.WriteLine(msg);
                            if (Math.Abs(this._rx) <= this.RxRyAdjustMinThreshold.Value && Math.Abs(this._ry) <= this.RxRyAdjustMinThreshold)
                            {
                                rtn = true;
                                Debug.WriteLine("调平成功！");
                                break;
                            }

                            //if (this.RzBasePos.Value != 0)
                            //{
                            //    this._rx = -this._rx;
                            //    this._ry = -this._ry;
                            //} 

                            HTuple hom = this._mHalcon.GetHom_3D(this._rx, this._ry);
                            Thread.Sleep(AdjustIntervalTime.Value);
                            this.CalAfterVerifyPosOffset(hom);
                            this.AdjustPlane();

                            if (j == this.AdjustMaxTime.Value - 1)
                            {
                                Debug.WriteLine("调平失败！");
                                rtn = false; break;
                            }
                        }
                    }

                    if (rtn) break;
                }


                if (rtn)
                {
                    rtn &= this.AxisRx.GetEncRule(out double currentRxPos);
                    rtn &= this.AxisRy.GetEncRule(out double currentRyPos);
                    double rxoffset = currentRxPos - this.RxBasePos;
                    double ryoffset = currentRyPos - this.RyBasePos;
                    RxResult = currentRxPos;
                    RyResult = currentRyPos;

                    //if (this.RzBasePos.Value != 0)
                    //{
                    //    this._rx = -this._rx;
                    //    this._ry = -this._ry;
                    //}
                    var hom = this._mHalcon.GetHom_3D(rxoffset, ryoffset);
                    this.CalAfterVerifyPosOffset(hom);
                    this.PlaneVerifyCamOffset = this._camCenterOffset;

                    if (rtn)
                    {
                        rtn &= CalculateInsert_PullOutPosZ(out double z);
                        this.Insert_PullOutPosZ.Value = z;
                    }

                    if (this._currentPosIndex >= 0)
                    {
                        if (this.VerifyPlaneResultDataDic.ContainsKey(_currentPosIndex))
                        {
                            this.VerifyPlaneResultDataDic[_currentPosIndex] = new VerifyPlaneResultData()
                            {
                                RxResult = this.RxResult,
                                RyResult = this.RyResult,
                                PlaneVerifyCamOffset = this.PlaneVerifyCamOffset,
                                Insert_PullOutPosZ = this.Insert_PullOutPosZ,
                            };
                        }
                    }

                }

            }

            return rtn;
        }

        public bool CalculateInsert_PullOutPosZ(out double z)
        {
            bool rtn= false;
            var currentPos = this.GetCurrentPosXYZ();
            rtn= this.GetCurrentPlanePointList(out List<PointXYZ> pointXYZs);
            double averageZ = pointXYZs.Average(p => p.Z);
            double offsetz = averageZ - GripperAndLaserPosCalibModule.CalibPlatePosZ;
            z = currentPos.Z + offsetz;

            return rtn;
        }

        public bool MoveToCompensation(int index)
        {
            var pos = this.GetPlaneMeasurePos(index);
            if (pos != null)
            {
                var axisPosCollection = ((SixAxisRobotArmPosCollection)pos).Clone();
                ((SixAxisRobotArmPosCollection)axisPosCollection).RobotUser = RobotUser;
                ((SixAxisRobotArmPosCollection)axisPosCollection).RobotTool = RobotTool;

                return MoveTo(axisPosCollection);
            }
            return false;
        }

        public bool MoveToXYRPlane()
        {
            bool rtn = this.AxisRx.GetEncRule(out double currentRxPos);
            rtn &= this.AxisRy.GetEncRule(out double currentRyPos);
            rtn &= this.AxisR.GetEncRule(out double currentRzPos);
            if (Math.Abs(this.RxBasePos - currentRxPos) < 0.002
                && Math.Abs(this.RyBasePos - currentRyPos) < 0.002
                && Math.Abs(this.RzBasePos - currentRzPos) < 0.002)
            {
                rtn = true;
                return rtn;
            }
            rtn &= this.MotionCard.Move(new List<AxisBase>() { this.AxisRx, this.AxisRy, this.AxisR },
            new List<double>() { this.RxBasePos, this.RyBasePos, this.RzBasePos }, this._vel, this._acc, EMoveMode.Abs);
            return rtn;
        }

        [Buttonable("RxRyRz移动到基准位置", Category = CategoryCommon)]
        public void MoveToXYRPlaneForBtn()
        {
            this.Reset();
            //this.MoveToXYRPlane();

            var pos = (SixAxisRobotArmPosCollection)SalvePlaneVerify1Posxyz.Clone();
            if (pos != null)
            {

                pos.RobotUser = RobotUser;
                pos.RobotTool = RobotTool;
                MoveTo(pos);

                this.AxisRx.GetEncRule(out double currentRxPos);
                this.AxisRy.GetEncRule(out double currentRyPos);
                double rxoffset = currentRxPos - this.RxBasePos;
                double ryoffset = currentRyPos - this.RyBasePos;

                var _hom = this._mHalcon.GetHom_3D(rxoffset, ryoffset);
                this.CalAfterVerifyPosOffset(_hom);
                var offset = this._camCenterOffset;

                this.AxisX.GetEncRule(out double currentXPos);
                this.AxisY.GetEncRule(out double currentYPos);

                //rtn &= CalculateInsert_PullOutPosZ(out double z);
                //{
                //    var currentPos = this.GetCurrentPosXYZ();
                //    rtn = this.GetCurrentPlanePointList(out List<PointXYZ> pointXYZs);
                //    double averageZ = pointXYZs.Average(p => p.Z);
                //    double offsetz = averageZ - 0;
                //}

                this.MotionCard.Move(new List<AxisBase>() { this.AxisX, this.AxisY, this.AxisRx, this.AxisRy },
                    new List<double>() { currentXPos + offset.X, currentYPos + offset.Y, this.RxBasePos.Value, this.RyBasePos.Value }, this._vel, this._acc, EMoveMode.Abs);
            }
        }

        [Buttonable("移动到矫平位置", Category = CategoryCommon)]
        public void MoveToMeaserPointByProductIndexForBtn()
        {
            this.Reset();
            this.MoveToMeaserPointByProductIndex(this._productIndex);
        }

        [Buttonable("计算RxRy角度偏差", Category = CategoryCommon)]
        public void CalPlaneRotateAngleForBtn()
        {
            this.Reset();
            {
                this.AxisRx.GetEncRule(out double currentRxPos);
                this.AxisRy.GetEncRule(out double currentRyPos);
                double rxoffset = currentRxPos - this.RxBasePos;
                double ryoffset = currentRyPos - this.RyBasePos;

                var _hom = this._mHalcon.GetHom_3D(rxoffset, ryoffset);
                this.CalAfterVerifyPosOffset(_hom);
                var offset = this._camCenterOffset;

                this.AxisX.GetEncRule(out double currentXPos);
                this.AxisY.GetEncRule(out double currentYPos);

                this.DrawerOffset2.X = offset.X;
                this.DrawerOffset2.Y = offset.Y;

                this.MotionCard.Move(new List<AxisBase>() { this.AxisX, this.AxisY, this.AxisRx, this.AxisRy },
                    new List<double>() { currentXPos + offset.X, currentYPos + offset.Y, this.RxBasePos.Value, this.RyBasePos.Value }, this._vel, this._acc, EMoveMode.Abs);
            }

            this.CalPlaneRotateAngle(out _rx, out _ry, out _hom_3D);

            HTuple hom = this._mHalcon.GetHom_3D(this._rx, this._ry);
            this.CalAfterVerifyPosOffset(hom);
            this.PlaneVerifyCamOffset = this._camCenterOffset;
        }

        [Buttonable("计算插拔Z高度", Category = CategoryCommon)]
        public void CalculateInsert_PullOutPosZForBtn()
        {
            this.Reset();
            this.CalculateInsert_PullOutPosZ(out double z);
            this.Insert_PullOutPosZ.Value = z;
        }


        [Buttonable("调整", Category = CategoryCommon)]
        public void AdjustPlaneForBtn()
        {
            this.Reset(); 
            this.AdjustPlane();
        }

        [Buttonable("矫正平面流程", Category = CategoryCommon)]
        public void MeaserAndVerifyPlaneForBtn()
        {
            this.Reset();
            this.MeaserAndVerifyPlane(this.ProductIndex);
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
