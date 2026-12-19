using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public abstract class InsertOrPulloutProductBaseModule : HardwareModuleWithMulitAxisAndCam
    {
        protected const string CategoryDrawerPos = nameof(CategoryDrawerPos);
        protected const string CategoryInsertOrPulloutProduct = nameof(CategoryInsertOrPulloutProduct);
        public InsertOrPulloutProductBaseModule()
        {
            this.Name = "InsertOrPulloutProductBaseModule";
            this.DisplayName = "插拔基准模块";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new InsertProductModuleDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("机械手上相机")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string RobotUpCameraName { get; set; } = "FilmUpCamera";

        [XmlIgnore]
        public CameraBase RobotUpCamera { get; set; }

        [Browsable(true)]
        [DisplayName("定位Tray模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
           WindowTitle = "模块选择")]
        public string PositionTrayMoveModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("抽屉定位模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
         WindowTitle = "模块选择")]
        public string DrawerPosModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("取插料位置模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
         WindowTitle = "模块选择")]
        public string InsertOrPulloutProductPosModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("取放料机器人夹爪模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
         WindowTitle = "模块选择")]
        public string Get_Put_RobotGripperListModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("插拔料机器人夹爪模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string Insert_PutOut_RobotGripperListModuleName { get; set; }


        [Browsable(true)]
        [DisplayName("校正平面模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string VerifyPlaneModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("夹爪位置标定模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string GripperPosCalibModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("柔性执行器")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
            WindowTitle = "模块选择")]
        public string FlexibleActuatorCylinderModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("定位气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
           WindowTitle = "模块选择")]
        public string PosProductCylinderModuleName { get; set; }


        [Browsable(true)]
        [DisplayName("移栽气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
          WindowTitle = "模块选择")]
        public string TransferProductCylindertModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("锁紧模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
            WindowTitle = "模块选择")]
        public string ConveyMoveTwoDirectionsModuleName { get; set; }
        [Browsable(true)]
        [DisplayName("下相机定位模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList",
           WindowTitle = "模块选择")]
        public string DownCamLocateModuleModuleName { get; set; }


        [XmlIgnore]
        public RobotPositionTrayMoveModule PositionTrayMoveModule;
        [XmlIgnore]
        public DrawerPosModule DrawerPosModule;
        [XmlIgnore]
        public InsertOrPulloutProductPosModule InsertOrPulloutProductPosModule;
        [XmlIgnore]
        public RobotGripperListModule Get_Put_RobotGripperListModule;

        [XmlIgnore]
        public RobotGripperListModule Insert_PutOut_RobotGripperListModule;


        [XmlIgnore]
        public CylinderModule FlexibleActuatorCylinder;
        [XmlIgnore]
        public CylinderModule PosProductCylinder;
        [XmlIgnore]
        public CylinderModule TransferProductCylinder;
        [XmlIgnore]
        public GripperPosCalibModule GripperPosCalibModule;
        [XmlIgnore]
        public ConveyMoveTwoDirectionsModule ConveyMoveTwoDirectionsModule;
        [XmlIgnore]
        public RobotVerifyPlaneModule VerifyPlaneModule;

        [XmlIgnore]
        protected MonolayerTrayModule ServerTray = null;
        [XmlIgnore]
        public AGVDownCamLocateModule DownCamLocateModule { get; private set; }

        public AxisPosCollection Insert_PullOutPosxyr { get; set; } = new AxisPosCollection() { PosName = "插入位置", AxisNum = 3 };
        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum ManualOffsetX { get; set; } = new ParamDataItenNum { Label = "插入补偿X", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItenNum ManualOffsetY { get; set; } = new ParamDataItenNum { Label = "插入补偿Y", DecimalPlaces = 3, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum ManualOffsetR { get; set; } = new ParamDataItenNum { Label = "插入补偿R", DecimalPlaces = 3, Min = 0 };

        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItenNum ManualOffsetZ { get; set; } = new ParamDataItenNum { Label = "插入Z位置", DecimalPlaces = 3, Min = 0 };//hrj 通过平面度计算后再加补偿
        [ShowParameter(Category = CategoryCommon, Order = 5)]

        public ParamDataItemInt GripperIndex { get; set; } = new ParamDataItemInt() { Label = "夹爪序号", Min = 1 };

        protected int _gripperIndex => GripperIndex - 1;
        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItemInt ProductIndex { get; set; } = new ParamDataItemInt() { Label = "产品序号", Min = 1 };
        protected int _productIndex => ProductIndex - 1;

        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItemInt DrawerIndex { get; set; } = new ParamDataItemInt() { Label = "抽屉层（1-4）", Min = 1 ,Max=4 , Value = 1 };


        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItemBool IsUserLaserCalcualteInPutZ { get; set; } = new ParamDataItemBool() { Label = "使用激光计算插/拔Z高度" };
        [ShowParameter(Category = CategoryCommon, Order = 6)]
        public ParamDataItenNum PreInsert_PulloutRelZPos { get; set; } = new ParamDataItenNum() { Label = "预插拔相对位置", Min = 0, Value = 5, Max = 10, DecimalPlaces = 1 };
        [ShowParameter(Category = CategoryCommon, Order = 7)]
        public ParamDataItenNum PreInsert_PulloutZPosMeasureHeightThreshold { get; set; } = new ParamDataItenNum() { Label = "预插拔位置激光测量阈值", Min = 0.1, Value = 2, Max = 5, DecimalPlaces = 1 };

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemInt Insert_PulloutProcessMeasureHeightWaitTime { get; set; } = new ParamDataItemInt() { Label = "插拔过程测高等待时间(ms)", Value = 500 };
        [ShowParameter(Category = CategoryCommon, Order = 9)]
        public ParamDataItenNum Insert_PulloutProcessMeasureHeightOKRatio { get; set; } = new ParamDataItenNum() { Label = "插拔过程测高OK比例", Min = 0.1, Value = 0.6, Max = 1, DecimalPlaces = 1 };
        [ShowParameter(Category = CategoryCommon, Order = 10)]
        public ParamDataItemString Insert_PulloutProcessHeigthStringList { get; set; } = new ParamDataItemString() { Label = "插拔过程下降Z列表", Value = "2,2,1,1,1" };
        [ShowParameter(Category = CategoryCommon, Order = 11)]
        public ParamDataItemBool IsEnableDownCamLocate { get; set; } = new ParamDataItemBool() {Label = "是否开启下相机复检"};
        [ShowParameter(Category = CategoryCommon, Order = 12)]
        public ParamDataItemBool IsUseFlexibleActuator { get; set; } = new ParamDataItemBool() { Label = "启用柔性执行器", Value = false };
        protected int _drawerIndex => DrawerIndex - 1;



        protected PointXYR Insert_PullOutPointXYR = new PointXYR();
        protected MHalcon _mHalcon = new MHalcon();
        protected Product _currentProduct;
        [XmlIgnore]
        public Dictionary<int, double[]> PositionSeverTrayHom2DDic = new Dictionary<int, double[]>();

        public override bool Initialize()
        {
            base.Initialize();

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.HardWaresAndParams.ParamDataAndCommands.Add(this.CommonParamDataAndCommandItem);
            this.AddCommandAndParam(this._commands, this._paramItems, "抽屉定位", CategoryDrawerPos);
            this.AddCommandAndParam(this._commands, this._paramItems, "插拔产品", CategoryInsertOrPulloutProduct);

            this.HardwareModuleBaseList.Clear();
            this.PositionTrayMoveModule = ModuleManager.Instance.GetModuleByName(this.PositionTrayMoveModuleName) as RobotPositionTrayMoveModule;
            this.HardwareModuleBaseList.Add(PositionTrayMoveModule);

            this.DrawerPosModule = ModuleManager.Instance.GetModuleByName(this.DrawerPosModuleName) as DrawerPosModule;
            this.HardwareModuleBaseList.Add(DrawerPosModule);

            this.InsertOrPulloutProductPosModule = ModuleManager.Instance.GetModuleByName(this.InsertOrPulloutProductPosModuleName) as InsertOrPulloutProductPosModule;
            this.HardwareModuleBaseList.Add(InsertOrPulloutProductPosModule);

            this.Get_Put_RobotGripperListModule = ModuleManager.Instance.GetModuleByName(this.Get_Put_RobotGripperListModuleName) as RobotGripperListModule;
            this.HardwareModuleBaseList.Add(Get_Put_RobotGripperListModule);

            this.Insert_PutOut_RobotGripperListModule = ModuleManager.Instance.GetModuleByName(this.Insert_PutOut_RobotGripperListModuleName) as RobotGripperListModule;
            this.HardwareModuleBaseList.Add(Insert_PutOut_RobotGripperListModule);

            this.FlexibleActuatorCylinder = ModuleManager.Instance.GetModuleByName(this.FlexibleActuatorCylinderModuleName) as CylinderModule;
            this.HardwareModuleBaseList.Add(FlexibleActuatorCylinder);

            this.PosProductCylinder = ModuleManager.Instance.GetModuleByName(this.PosProductCylinderModuleName) as CylinderModule;
            this.HardwareModuleBaseList.Add(PosProductCylinder);

            this.TransferProductCylinder = ModuleManager.Instance.GetModuleByName(this.TransferProductCylindertModuleName) as CylinderModule;
            this.HardwareModuleBaseList.Add(TransferProductCylinder);

            this.GripperPosCalibModule = ModuleManager.Instance.GetModuleByName(this.GripperPosCalibModuleName) as GripperPosCalibModule;
            this.HardwareModuleBaseList.Add(GripperPosCalibModule);

            this.ConveyMoveTwoDirectionsModule = ModuleManager.Instance.GetModuleByName(this.ConveyMoveTwoDirectionsModuleName) as ConveyMoveTwoDirectionsModule;
            this.HardwareModuleBaseList.Add(ConveyMoveTwoDirectionsModule);

            this.VerifyPlaneModule = ModuleManager.Instance.GetModuleByName(this.VerifyPlaneModuleName) as RobotVerifyPlaneModule;
            this.HardwareModuleBaseList.Add(VerifyPlaneModule);
            this.DownCamLocateModule = ModuleManager.Instance.GetModuleByName(this.DownCamLocateModuleModuleName) as AGVDownCamLocateModule;
            this.HardwareModuleBaseList.Add(DownCamLocateModule);

            ServerTray = ModuleManager.Instance.GetModuleByName("ServerTray") as MonolayerTrayModule;

            if (Insert_PullOutPosxyr.AxisList == null || Insert_PullOutPosxyr.AxisList.Count != 3)
            {
                if (!string.IsNullOrEmpty(AxisXName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
                if (!string.IsNullOrEmpty(AxisYName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
                if (!string.IsNullOrEmpty(AxisRName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "R", Pos = 0 });
            }

            Insert_PullOutPosxyr.AxisList[0].Axis = this.AxisX;
            Insert_PullOutPosxyr.AxisList[1].Axis = this.AxisY;
            Insert_PullOutPosxyr.AxisList[2].Axis = this.AxisR;
            this.HardWaresAndParams.AxisPosCollections.Add(Insert_PullOutPosxyr);

            this.IniPositionSeverTrayHom2DDic();
            return true;
        }

        public void IniPositionSeverTrayHom2DDic()
        {
            this.PositionSeverTrayHom2DDic.Clear();
        }

        public override bool IniHardware()
        {
            base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                CameraBaseList.Clear();
                IDevice cam1 = devices.FirstOrDefault(d => d.Name == RobotUpCameraName);
                RobotUpCamera = cam1 as CameraBase;
                if (RobotUpCamera == null)
                    throw new ArgumentNullException(nameof(RobotUpCamera), "RobotUpCamera cannot be null.");

                CameraBaseList.Add(RobotUpCamera);
            }

            return true;
        }

        public abstract bool Action();

        public void RefreshSeverTrayProduct(bool isHaveProduct)
        {
            this.PositionTrayMoveModule.Tray = this.ServerTray.Tray.Clone();
            foreach (var item in PositionTrayMoveModule.Tray.Products)
            {
                item.IsHaveProduct = isHaveProduct;
            }
        }

        protected bool HeadLock()
        {
            bool rtn = false;
            this.AddInfo("锁紧开始...");
            if (this.Parent.ShowYesNoMessageBox("锁紧失败是否重试！", () => ConveyMoveTwoDirectionsModule.MovePos1()))
            {
                rtn = true;
            }
            else rtn = false;
            this.AddInfo(rtn, "锁紧结果");
            return rtn;
        }

        public bool HeadUnLock()
        {
            this.AddInfo("解锁开始...");
            bool rtn = ConveyMoveTwoDirectionsModule.MovePos2();
            this.AddInfo(rtn, "解锁结果");
            return rtn;
        }
        public bool FlexibleActuatorUnLock()
        {
            if (!IsUseFlexibleActuator.Value) return true;

            this.AddInfo("柔性执行器松开开始...");
            bool rtn = FlexibleActuatorCylinder.Retract();
            this.AddInfo(rtn, "柔性执行器松开结果");
            return rtn;
        }

        public bool FlexibleActuatorLock()
        {
            if (!IsUseFlexibleActuator.Value) return true;
            this.AddInfo("柔性执行器锁紧开始...");
            bool rtn = FlexibleActuatorCylinder.Stretch();
            this.AddInfo(rtn, "柔性执行器锁紧结果");
            return rtn;
        }
        public bool MoveToHeadToProDrawerPos()
        {
            bool rtn = false;
            rtn = this.InsertOrPulloutProductPosModule.MoveToProGetOrPutProductRelZHeight();
            if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveMidPath();

            return rtn;
        }

        public bool PositionDrawer(int drawerIndex)
        {
            bool rtn = false;
            PointXYZ offset = new PointXYZ();
            rtn = DrawerPosModule.PositionDraw(drawerIndex);
            if (rtn)
            {
                this.PositionTrayMoveModule.PointOffset = DrawerPosModule.DrawOffset;
                this.VerifyPlaneModule.DrawerOffset = DrawerPosModule.DrawOffset;
            }

            if (rtn) rtn &= MoveToProInsetOrPullOuProductRelZHeight();

            return rtn;
        }
        public bool MoveToHeadUpliftToSafePos()
        {
            bool rtn = false;
            rtn = this.HeadUnLock();
            if (rtn) rtn &= MoveToProInsetOrPullOuProductRelZHeight();
            if (rtn) rtn &= this.FlexibleActuatorLock();
            if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToOutDrawerPosxy();
            if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
            

            return rtn;
        }

        public bool MoveToHeadUplift()
        {
            bool rtn = false;
            rtn = this.HeadUnLock();
            if (rtn) rtn &= MoveToProInsetOrPullOuProductRelZHeight();
            if (rtn) rtn &= this.FlexibleActuatorLock();
            return rtn;
        }

        protected bool MoveToProInsetOrPullOuProductRelZHeight()
        {
            bool rtn = false;
            if (this.IsUserLaserCalcualteInPutZ)
            {
                this.CheckInsert_PullOutPosZIsOK();

                double z = ManualOffsetZ.Value + this.VerifyPlaneModule.Insert_PullOutPosZ +
                    this.InsertOrPulloutProductPosModule.ProInsetOrPullOuProductRelZHeight.Value;
                rtn = this.MoveToZ(z);
            }
            else
            {
                rtn = this.InsertOrPulloutProductPosModule.MoveToInsertOrPullOutProductZHeight(ManualOffsetZ.Value);
            }

            return rtn;
        }

        public bool DrawerOpenPosCheck()
        {
            bool rtn = false;
            rtn = DrawerPosModule.CheckDrawOpenPos();
            return rtn;
        }


        public bool AGVAnd2_5DCamTest1()
        {
            bool rtn = false;
            rtn = this.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
            if (rtn) rtn &= this.DrawerPosModule.CheckAGVPosition();
            if (rtn) rtn &= PositionDrawer(this._drawerIndex);
            return rtn;
        }

        public bool AGVAnd2_5DCamTest2()
        {
            bool rtn = false;
            //rtn = DrawerOpenPosCheck();
            //if (rtn) rtn &= PositionSeverTray();
            //if (rtn) rtn &= this.MoveToHeadUpliftToSafePos();
            //if (rtn) rtn &= 
            rtn = this.DrawerPosModule.MachineWorkCompleted();
            return rtn;
        }

        public bool VerifyPlane(int productIndex)
        {
            bool rtn = false;
            this.AddInfo($"平面校正开始...");

            //{
            //    AxisPosCollection pos = new AxisPosCollection();
            //    pos.AxisList = new System.Collections.ObjectModel.ObservableCollection<AxisPos>();

            //    pos.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 34.8664 });
            //    pos.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 467.6688 });
            //    pos.AxisList.Add(new AxisPos() { AxisName = "Z", Pos = -366.6469 });
            //    pos.AxisList.Add(new AxisPos() { AxisName = "Rx", Pos = 87.6271 });
            //    pos.AxisList.Add(new AxisPos() { AxisName = "Ry", Pos = 0.8990 });
            //    pos.AxisList.Add(new AxisPos() { AxisName = "Rz", Pos = 1.0757 });

            //    var axisZ = (AxisBase)MotionCard.GetAxis("Z");
            //    var axisRx = (AxisBase)MotionCard.GetAxis("Rx");
            //    var axisRy = (AxisBase)MotionCard.GetAxis("Ry");
            //    var axisRz = (AxisBase)MotionCard.GetAxis("Rz");

            //    pos.AxisList[0].Axis = this.AxisX;
            //    pos.AxisList[1].Axis = this.AxisY;
            //    pos.AxisList[2].Axis = axisZ;
            //    pos.AxisList[3].Axis = axisRx;
            //    pos.AxisList[4].Axis = axisRy;
            //    pos.AxisList[5].Axis = axisRz;

            //    ((SixAxisRobotArmBase)MotionCard).CoordStr = $"user=2,tool=0";

            //    rtn &= this.MotionCard.Move(new List<AxisBase>() { this.AxisX, this.AxisY, axisZ, axisRx, axisRy, axisRz },
            //        new List<double>() { pos.AxisList[0].Pos, pos.AxisList[1].Pos, pos.AxisList[2].Pos, pos.AxisList[3].Pos, pos.AxisList[4].Pos, pos.AxisList[5].Pos },
            //        this._vel, this._acc, EMoveMode.Abs);

            //    ((SixAxisRobotArmBase)MotionCard).CoordStr = null;

            //    rtn &= this.AxisX.GetEncRule(out double currentXPos);
            //    rtn &= this.AxisY.GetEncRule(out double currentYPos);
            //    rtn &= axisZ.GetEncRule(out double currentZPos);
            //    rtn &= axisRx.GetEncRule(out double currentRxPos);
            //    rtn &= axisRy.GetEncRule(out double currentRyPos);
            //    rtn &= axisRz.GetEncRule(out double currentRzPos);






            //    var ydis = 34.8864 - (-84.8170);// 119.7034
            //    var xdis = -129.8893 - (-366.6469); // 236.7576
            //    var dis = Math.Sqrt((Math.Pow(ydis, 2) + Math.Pow(xdis, 2)));
            //    var y = dis * Math.Cos(currentRzPos * Math.PI / 180);
            //    var x = xdis - dis * Math.Sin(currentRzPos * Math.PI / 180);




            //}

            //{
            //    var axisZ = (AxisBase)MotionCard.GetAxis("Z");
            //    var axisRx = (AxisBase)MotionCard.GetAxis("Rx");
            //    var axisRy = (AxisBase)MotionCard.GetAxis("Ry");
            //    var axisRz = (AxisBase)MotionCard.GetAxis("Rz");
            //    rtn &= this.AxisX.GetEncRule(out double currentXPos);
            //    rtn &= this.AxisY.GetEncRule(out double currentYPos);
            //    rtn &= axisZ.GetEncRule(out double currentZPos);
            //    rtn &= axisRx.GetEncRule(out double currentRxPos);
            //    rtn &= axisRy.GetEncRule(out double currentRyPos);
            //    rtn &= axisRz.GetEncRule(out double currentRzPos);

            //    var r = 2;
            //    currentRzPos = r;
            //    var ydis = 34.8864 - (-84.8170);// 119.7034
            //    var xdis = -129.8893 - (-366.6469); // 236.7576
            //    var dis = Math.Sqrt((Math.Pow(ydis, 2) + Math.Pow(xdis, 2)));
            //    var y = dis * Math.Cos(currentRzPos * Math.PI / 180);
            //    var x = xdis - dis * Math.Sin(currentRzPos * Math.PI / 180);
            //}


            if (this.Parent.ShowYesNoMessageBox("平面校正失败是否重试！", () => this.VerifyPlaneModule.MeaserAndVerifyPlane(productIndex)))
            {
                rtn = true;
            }
            else rtn = false;
            if (rtn)
            {
                double x = DrawerPosModule.DrawOffset.X + this.VerifyPlaneModule.PlaneVerifyCamOffset.X;
                double y = DrawerPosModule.DrawOffset.Y + this.VerifyPlaneModule.PlaneVerifyCamOffset.Y;
                double z = DrawerPosModule.DrawOffset.Z + this.VerifyPlaneModule.PlaneVerifyCamOffset.Z;
                this.PositionTrayMoveModule.PointOffset = new PointXYZ(x, y, z);
            }
            this.Parent.AddInfo($"{rtn}平面校正结束");
            return rtn;
        }

        //private bool GetVerifyPlaneData()
        //{ 
        //}


        public bool PositionSeverTray()
        {
            bool rtn = false;
            if (this.PositionSeverTrayHom2DDic.ContainsKey(this.VerifyPlaneModule.CurrentPosIndex) &&
                this.PositionSeverTrayHom2DDic[this.VerifyPlaneModule.CurrentPosIndex] != null && this.PositionSeverTrayHom2DDic[this.VerifyPlaneModule.CurrentPosIndex].Length > 0)
            {
                this.PositionTrayMoveModule.Hom_2D = new HTuple(this.PositionSeverTrayHom2DDic[this.VerifyPlaneModule.CurrentPosIndex]);
                return true;
            }
            else
            {
                if (this.Parent.ShowYesNoMessageBox("定位Tray产品失败是否重试！", () =>
                {
                    return this.PositionTrayMoveModule.PositionTray();
                }))
                {
                    double[] hom_2DArr = this.PositionTrayMoveModule.Hom_2D.ToDArr();
                    double[] doubles = new double[hom_2DArr.Length];
                    Array.Copy(hom_2DArr, doubles, hom_2DArr.Length);
                    if (this.PositionSeverTrayHom2DDic.ContainsKey(this.VerifyPlaneModule.CurrentPosIndex))
                    {
                        
                        this.PositionSeverTrayHom2DDic[this.VerifyPlaneModule.CurrentPosIndex] = doubles;
                    }
                    else
                    {
                        this.PositionSeverTrayHom2DDic.Add(this.VerifyPlaneModule.CurrentPosIndex, doubles);
                    }


                       
                    rtn = true;
                }
                else rtn = false;
            }


            return rtn;
        }


        public bool PositionProduct(int productIndex, int gripperIndex)
        {
            bool rtn = false;
            if (this.Parent.ShowYesNoMessageBox("定位产品失败是否重试！", () => {
                PointXYZ offset = new PointXYZ();

                _currentProduct = this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => p.Index - 1 == productIndex);
                if (_currentProduct != null)
                {
                    if (this.PositionTrayMoveModule.IsProductPos.Value)
                    {

                        if (this.PositionTrayMoveModule.CameraTPProductMark1(_currentProduct.ColIndex, _currentProduct.RowIndex) &&
                            this.PositionTrayMoveModule.IsProductMarkCamAlgorExcuteSucceed1)
                        {
                            _currentProduct.MovePostion = new System.Drawing.PointF((float)this.PositionTrayMoveModule.MarkProductPiontxyr1.X, (float)this.PositionTrayMoveModule.MarkProductPiontxyr1.Y);
                            rtn = true;
                        }
                        else
                        {
                            rtn = false;
                            //hrj
                        }

                    }
                    else
                    {
                        var doubles = this.PositionTrayMoveModule.GetPos(_currentProduct.ColIndex, _currentProduct.RowIndex);
                        if (doubles.Count >= 2)
                        {
                            _currentProduct.MovePostion = new System.Drawing.PointF((float)doubles[0], (float)doubles[1]);
                        }
                    }
                }

                //int gripperIndex = RobotGripperListModule.GetIndexGripper();
                if (rtn && gripperIndex >= 0 && _currentProduct != null)
                {
                    //获取当前夹爪序号坐标
                    rtn = CalculateInsert_PulloutPointXYR(gripperIndex, _currentProduct);
                }

                return rtn;
            }))
            {
                rtn = true;
            }
            else rtn = false;

            return rtn;
           
        }

        protected bool CalculateInsert_PulloutPointXYR(int gripperIndex, Product product)
        {
            bool rtn = false;
            var gripperRelCenterPos = GripperPosCalibModule.GripperRelPosForCenterList[gripperIndex];
            var gripperRelCamPos = GripperPosCalibModule.GripperRelPosForCamList[gripperIndex];
            if (gripperRelCenterPos != null && gripperRelCamPos != null)
            {
                var currentPos = this.GetCurrentPosXY();

                HOperatorSet.TupleDeg(this.PositionTrayMoveModule.TrayAngleOffsetRad, out HTuple degTrayAngle);
                HOperatorSet.TupleRad(this.ManualOffsetR.Value, out HTuple degManualOffsetR);
                var transPoint = _mHalcon.GetRotatePointByOnePoint(new System.Drawing.PointF(0, 0),
                    new System.Drawing.PointF((float)gripperRelCenterPos.X, (float)gripperRelCenterPos.Y),
                      this.PositionTrayMoveModule.TrayAngleOffsetRad + degManualOffsetR);


                double gripperoffsetx = this.VerifyPlaneModule.RzBasePos == 0 ? -(transPoint.X - gripperRelCenterPos.X) : (transPoint.X - gripperRelCenterPos.X);
                double gripperoffsety = this.VerifyPlaneModule.RzBasePos == 0 ? -(transPoint.Y - gripperRelCenterPos.Y) : -(transPoint.Y - gripperRelCenterPos.Y);

                double insertx = product.MovePostion.X + gripperRelCamPos.X + gripperoffsetx + this.ManualOffsetX.Value;
                double inserty = product.MovePostion.Y + gripperRelCamPos.Y + gripperoffsety + this.ManualOffsetY.Value;
                double insertr = this.PositionTrayMoveModule.CamTPMarkPosxyzr1.GetR() + degTrayAngle + this.ManualOffsetR.Value;

                Insert_PullOutPointXYR = new PointXYR(insertx, inserty, insertr);
                rtn = true;
            }

            return rtn;
        }

        protected bool Insert_PullOutZMoveProcess()
        {
            bool rtn = false;
            this.AddInfo("插拔Z移动过程开始...");
            if (this.IsUserLaserCalcualteInPutZ)
            {
                CheckInsert_PullOutPosZIsOK();

                double proInsertZOffset = PreInsert_PulloutRelZPos.Value;
                double offset = PreInsert_PulloutZPosMeasureHeightThreshold;
                double z1 = ManualOffsetZ.Value + this.VerifyPlaneModule.Insert_PullOutPosZ;
                double z = z1 + proInsertZOffset;
                double currentZ = 0;
                rtn = this.MoveToZ(z);
                if (rtn) rtn &= this.FlexibleActuatorUnLock();
                System.Threading.Thread.Sleep(Insert_PulloutProcessMeasureHeightWaitTime);
                if (rtn) rtn &= VerifyPlaneModule.CalculateInsert_PullOutPosWithZLaserValueInvited(out currentZ);
                if (rtn && Math.Abs(currentZ - this.VerifyPlaneModule.Insert_PullOutPosZ) < offset)
                {
                    if (GetInsert_PulloutProcessHeigthValueList(out List<double> doubles))
                    {  //List<double> doubles = new List<double>() { 2, 2, 1, 1, 1};
                        double averageCurrentZ = 0;
                        double averageTempZ = 0;
                        rtn &= VerifyPlaneModule.GetPointLaserCurrentValueOnlyGoodValue(out List<double> values);
                        averageCurrentZ = values.Average();
                        averageTempZ = averageCurrentZ;

                        if (rtn)
                        {
                            double disAdd = 0;
                            for (int i = 0; i < doubles.Count; i++)
                            {
                                double offsetLaser = Insert_PulloutProcessMeasureHeightOKRatio.Value * doubles[i];
                                z -= doubles[i];
                                disAdd += doubles[i];
                                if (rtn) rtn &= this.MoveToZ(z);
                                //if (rtn && i== 0) rtn &= this.FlexibleActuatorUnLock();
                                System.Threading.Thread.Sleep(Insert_PulloutProcessMeasureHeightWaitTime);
                                rtn &= VerifyPlaneModule.GetPointLaserCurrentValueOnlyGoodValue(out values);
                                if (this.StateType == Core.StateType.Stoped) return false;

                                averageCurrentZ = values.Average();

                                if (Math.Abs(averageTempZ - averageCurrentZ - doubles[i]) < offsetLaser)
                                {
                                    averageTempZ = averageCurrentZ;
                                }
                                else
                                {
                                    if (proInsertZOffset <= disAdd)
                                    {
                                        this.Parent.AddInfo($"计算插拔Z位置{z1:F3}，实际插拔位置Z{z:F3}");
                                        break;
                                    }
                                    else
                                    {
                                        if (this.Parent.ShowYesNoMessageBox("未到计算插拔位置Z，是否继续？"))
                                            continue;
                                        else return false;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    rtn = false;
                    this.Parent.AddError("请检查是否插入孔内？激光测距仪度数异常！");
                }

            }
            else
            {
                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToInsertOrPullOutProductZHeight(ManualOffsetZ.Value);
            }

            this.AddInfo(rtn, "插拔Z移动过程结果");
            return rtn;
        }

        public bool GetInsert_PulloutProcessHeigthValueList(out List<double> doubles)
        {
            bool rtn = false;
            doubles = new List<double>();
            try
            {
                string errmsg = "插拔下降高度数据转换异常！请检查输入数据格式是否正确，是否使用英文“,”隔开？";
                if (!string.IsNullOrEmpty(this.Insert_PulloutProcessHeigthStringList?.Value))
                {

                    string[] strings = this.Insert_PulloutProcessHeigthStringList.Value.Split(',');
                    foreach (string s in strings)
                    {
                        if (double.TryParse(s, out double result))
                        {
                            if (result != 0)
                            {
                                doubles.Add(result);
                                rtn = true;
                            }
                            else
                            {
                                errmsg = "插拔下降高度数据转换异常！包含0元素";
                                rtn = false;
                                break;
                            }
                        }
                        else
                        {
                            rtn = false;
                            break;
                        }
                    }

                }

                if (!rtn) this.Parent.ShowErrMessageBox(errmsg);
            }
            catch (Exception ex)
            {
                this.Parent.ShowErrMessageBox($"插拔下降高度数据转换异常:{ex.Message}");
                rtn = false;
            }

            return rtn;
        }
        private void CheckInsert_PullOutPosZIsOK()
        {
            if (double.IsNaN(this.VerifyPlaneModule.Insert_PullOutPosZ) || this.VerifyPlaneModule.Insert_PullOutPosZ == 0)
            {
                throw new Exception("在使用点激光位移传感器计算插拔高度时，需要先进行平面矫正！");
            }
        }

        protected bool MoveToTragetInsert_PullOutPointXYR()
        {
            if (Insert_PullOutPointXYR.X == 0 && Insert_PullOutPointXYR.Y == 0 && Insert_PullOutPointXYR.R == 0)
            {
                throw new Exception("请先进行服务器和产品定位后进行插拔动作！");
            }

            return this.MoveToTragetXYR(Insert_PullOutPointXYR.X, Insert_PullOutPointXYR.Y, Insert_PullOutPointXYR.R);
        }

        protected void ResetInsert_PullOutPointXYR()
        {
            this.Insert_PullOutPointXYR.X = 0;
            this.Insert_PullOutPointXYR.Y = 0;
            this.Insert_PullOutPointXYR.R = 0;
        }


        [Buttonable("清空夹爪产品", Category = CategoryCommon, Order = 12)]
        public void ClearGripperProcutsListForBtn()
        {
            this.Reset();
            this.Get_Put_RobotGripperListModule.ClearGripperList();
        }

        [Buttonable("重置爪产品", Category = CategoryCommon, Order = 13)]
        public void ResetGripperProcutsListForBtn()
        {
            this.Reset();
            this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
        }

        [Buttonable("插拔过程数据列表验证", Category = CategoryCommon, Order = 14)]
        public void GetInsert_PulloutProcessHeigthValueListForBtn()
        {
            if (this.GetInsert_PulloutProcessHeigthValueList(out List<double> doubles))
            {
                string s = string.Empty;
                for (int i = 0; i < doubles.Count; i++)
                {
                    if (i == doubles.Count - 1)
                    {
                        s += $"{doubles[i]}";
                    }
                    else
                    {
                        s += $"{doubles[i]},";
                    }
                }

                this.Parent.ShowInfoMessageBox($"数据列表验证成功，数据列表为：{s}");
            }
        }

        [Buttonable("移动到预抽屉定位位置", Category = CategoryDrawerPos)]
        public void MoveToHeadToProDrawerPosForBtn()
        {
            this.Reset();
            this.MoveToHeadToProDrawerPos();
        }

        [Buttonable("抽屉定位", Category = CategoryDrawerPos)]
        public void PositionDrawerForBtn()
        {
            this.Reset();
            this.PositionDrawer(this._drawerIndex);
        }

        [Buttonable("抽屉打开检测", Category = CategoryDrawerPos)]
        public void DrawerOpenPosCheckForBtn()
        {
            this.Reset();
            this.DrawerOpenPosCheck();
        }

        [Buttonable("AGV和小车定位流程测试1", Category = CategoryDrawerPos)]
        public void AGVAnd2_5DCamTest1ForBtn()
        {
            this.Reset();
            this.AGVAnd2_5DCamTest1();
        }

        [Buttonable("AGV和小车定位流程测试2", Category = CategoryDrawerPos)]
        public void AGVAnd2_5DCamTest2ForBtn()
        {
            this.Reset();
            this.AGVAnd2_5DCamTest2();
        }

        [Buttonable("矫正平面", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void VerifyPlaneForBtn()
        {
            this.Reset();
            this.IniPositionSeverTrayHom2DDic();
            this.VerifyPlaneModule.IniVerifyPlaneResultDataDic();
            this.VerifyPlane(this._productIndex);
        }


        [Buttonable("定位服务器", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void PositionServerTrayBtn()
        {
            this.Reset();
            this.IniPositionSeverTrayHom2DDic();
            this.PositionSeverTray();
        }

        [Buttonable("定位产品", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void PositionProductBtn()
        {
            this.Reset();
            this.IniPositionSeverTrayHom2DDic();
            this.PositionProduct(this._productIndex, this._gripperIndex);
        }

        [Buttonable("定位服务器及产品", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void PositionServerAndProductBtn()
        {
            this.Reset();
            this.IniPositionSeverTrayHom2DDic();
            bool rtn = this.PositionSeverTray();
            if (rtn) this.PositionProduct(this._productIndex, this._gripperIndex);
        }

        [Buttonable("插拔位置计算", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void CalculateInsertPointXYRForBtn()
        {
            this.Reset();
            this.CalculateInsert_PulloutPointXYR(this._gripperIndex, this._currentProduct);
        }

        [Buttonable("移动至产品位置", Category = CategoryInsertOrPulloutProduct, Order = 2)]
        public void MoveToInsertPosBtn()
        {
            this.Reset();
            this.MoveToTragetInsert_PullOutPointXYR();
        }

        [Buttonable("插拔产品后抬起", Category = CategoryInsertOrPulloutProduct, Order = 6)]
        public void MoveToHeadUpliftForBtn()
        {
            this.Reset();
            this.MoveToHeadUplift(); ;
        }

        [Buttonable("插拔产品后抬起到安全位置", Category = CategoryInsertOrPulloutProduct, Order = 7)]
        public void MoveToHeadUpliftToSafePosForBtn()
        {
            this.Reset();
            this.MoveToHeadUpliftToSafePos();
        }

        [Buttonable("下相机产品位置复检", Category = CategoryInsertOrPulloutProduct, Order = 8)]
        public void ProductLocateForBtn()
        {
            this.Reset();
            this.DownCamLocateModule.ProductLocate();
        }
        [Buttonable("运行", Category = CategoryCommon)]
        public void ActionForBtn()
        {
            this.Reset();
            this.Action();
        }

        [Buttonable("停止", Category = CategoryCommon)]
        public void StopForBtn()
        {
            this.Stop();
        }

        
    }

    public class PositonServerTrayResult
    {
        public HTuple Hom_2D;
    }
}
