using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Mars.SP.HardwareView;
using System.IO;
using System.Windows;

namespace Mars.SP.MachineForCof
{
    public class RollingModule : HardwareModuleWithAxis
    {
        protected const string CategoryManualControl = nameof(CategoryManualControl);
        protected const string CategoryConfig = nameof(CategoryConfig);
        protected const string CategoryPosition = nameof(CategoryPosition);


        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RollingModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        [XmlIgnore]
        public bool IsEnabled { get; set; } = true;

        //public AxisPosCollection SupportPosition { get; set; }
        //public AxisPosCollection ReadyPosition { get; set; }
        //public AxisPosCollection MaterialCheckPosition { get; set; }
        [ShowParameter(Category = CategoryConfig, Order = 1)]
        public ParamDataItemBool IsLeftEnabled { get; set; } = new ParamDataItemBool { Label = "启用左工位", Value = true };
        [ShowParameter(Category = CategoryConfig, Order = 2)]
        public ParamDataItemBool IsRightEnabled { get; set; } = new ParamDataItemBool { Label = "启用右工位", Value = true };

        [ShowParameter(Category = CategoryPosition, Order = 1)]
        public ParamDataItenNum SupportPosition { get; set; } = new ParamDataItenNum { Label = "支撑点位", Value = 0, DecimalPlaces = 2, Min = -9999, Max = 9999 };

        [ShowParameter(Category = CategoryPosition, Order = 2)]
        public ParamDataItenNum ReadyPosition { get; set; } = new ParamDataItenNum { Label = "准备点位", Value = 0, DecimalPlaces = 2, Min = -9999, Max = 9999 };
        [ShowParameter(Category = CategoryPosition, Order = 3)]
        public ParamDataItenNum MarkCheckPosition { get; set; } = new ParamDataItenNum { Label = "色标检测点位", Value = 0, DecimalPlaces = 2, Min = -9999, Max = 9999 };

        public AxisPosCollection InstallTapePosCollection { get; set; } = new AxisPosCollection
        {
            PosName = "穿料带等待位置",
            AxisNum = 1,
            AxisList = new ObservableCollection<AxisPos>
            {
                new AxisPos { AxisName = "Y", Pos = 0 }
            }
        };
        public AxisPosCollectionList RollingPositionsList1 { get; set; }
        public AxisPosCollectionList RollingPositionsList2 { get; set; }

        private ParamDataAndCommandItemCollection _commonParamDataAndCommandItem;
        [XmlIgnore]
        public new ParamDataAndCommandItemCollection CommonParamDataAndCommandItem
        {
            get => _commonParamDataAndCommandItem;
            set
            {
                if (_commonParamDataAndCommandItem != value)
                {
                    _commonParamDataAndCommandItem = value;
                    OnPropertyChanged(nameof(CommonParamDataAndCommandItem));
                }
            }
        }

        [Browsable(true)]
        [DisplayName("滚压Y轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames")]
        public string RollerYAxisName { get; set; } = "RollerYAxis";

        [XmlIgnore]
        public AxisBase RollerYAxis { get; set; }


        [Browsable(true)]
        [DisplayName("色标传感器1")]
        [Category(CategoryConfig)]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList")]
        public string MarkSensor1Name { get; set; }

        [Browsable(true)]
        [DisplayName("色标传感器2")]
        [Category(CategoryConfig)]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList")]
        public string MarkSensor2Name { get; set; }

        [XmlIgnore]
        public DigitalInputBase MarkSensor1 { get; set; }
        [XmlIgnore]
        public DigitalInputBase MarkSensor2{ get; set; }
      


        [Browsable(true)]
        //[DisplayName("支撑气缸1")]
        [DisplayName("滚轮1真空气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList")]
        public string SupportCylinder1Name { get; set; }
        [Browsable(true)]
        //[DisplayName("支撑气缸2")]
        [DisplayName("滚轮2真空气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList")]
        public string SupportCylinder2Name { get; set; }
        [Browsable(true)]
        //[DisplayName("滚压轮气缸1")]
        [DisplayName("滚轮1上下气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList")]
        public string RollerCylinder1Name { get; set; }

        [Browsable(true)]
        //[DisplayName("滚压轮气缸2")]
        [DisplayName("滚轮2上下气缸")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModuleNames")]
        public string RollerCylinder2Name { get; set; }

        [XmlIgnore]
        public CylinderModule SupportCylinder1 { get; set; }
        [XmlIgnore]
        public CylinderModule SupportCylinder2 { get; set; }
        [XmlIgnore]
        public CylinderModule RollerCylinder1 { get; set; }
        [XmlIgnore]
        public CylinderModule RollerCylinder2 { get; set; }


        [Browsable(true)]
        //[DisplayName("支撑真空1")]
        [DisplayName("滚轮1真空")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetSuckerModuleNames")]
        public string Vacuum1Name { get; set; }

        [Browsable(true)]
        //[DisplayName("支撑板真空2")]
        [DisplayName("滚轮2真空")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetSuckerModuleNames")]
        public string Vacuum2Name { get; set; }

        [XmlIgnore]
        public SuckerModule Vacuum1 { get; set; }
        [XmlIgnore]
        public SuckerModule Vacuum2 { get; set; }


        [Browsable(true)]
        [DisplayName("压力传感器1")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAnalogInputNames")]
        public string PressureSensor1Name { get; set; }
        [Browsable(true)]
        [DisplayName("压力传感器2")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAnalogInputNames")]
        public string PressureSensor2Name { get; set; }

        [XmlIgnore]
        public AnalogInputBase PressureSensor1 { get; set; }
        [XmlIgnore]
        public AnalogInputBase PressureSensor2 { get; set; }
        [XmlIgnore]
        public double PressureValue1 { get; set; }
        [XmlIgnore]
        public double PressureValue2 { get; set; }

        [ShowParameter(Category = CategoryConfig, Order = 3)]
        public ParamDataItenNum PressureThreshold { get; set; } = new ParamDataItenNum { Label = "压力上限", Value = 5.0, Min = 0, Max = 9999 };


        [XmlIgnore]
        public bool IsPressureExceeding { get; private set; }

        
        private CancellationTokenSource _pressureReadCts;
        private CancellationTokenSource _pressureMonitorCts;

        public RollingModule()
        {
            DisplayName = "滚压模块";
            Name = "RollingModule";
        }

        public override bool Create()
        {
            base.Create();
            if (RollingPositionsList1 == null)
            {
                RollingPositionsList1 = new AxisPosCollectionList
                {
                    AxisPosCollections = new ObservableCollection<AxisPosCollection>()
                };
                var defaultPos = new AxisPosCollection { PosName = "1", AxisNum = 1 };
                defaultPos.AxisList.Add(new AxisPos { AxisName = "Y", Pos = 0 });
                RollingPositionsList1.AxisPosCollections.Add(defaultPos);
            }
            if (RollingPositionsList2 == null)
            {
                RollingPositionsList2 = new AxisPosCollectionList
                {
                    AxisPosCollections = new ObservableCollection<AxisPosCollection>()
                };
                var defaultPos = new AxisPosCollection { PosName = "1", AxisNum = 1 };
                defaultPos.AxisList.Add(new AxisPos { AxisName = "Y", Pos = 0 });
                RollingPositionsList2.AxisPosCollections.Add(defaultPos);
            }

            if (InstallTapePosCollection == null)
            {
                InstallTapePosCollection = new AxisPosCollection
                {
                    PosName = "穿料带等待位置",
                    AxisNum = 1,
                    AxisList = new ObservableCollection<AxisPos>
            {
                new AxisPos { AxisName = "Y", Pos = 0 }
            }
                };
            }
            else if (InstallTapePosCollection.AxisList == null || InstallTapePosCollection.AxisList.Count == 0)
            {
                InstallTapePosCollection.AxisList = new ObservableCollection<AxisPos>
                {
                    new AxisPos { AxisName = "Y", Pos = 0 }
                };
            }
            return true;
        }
        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            if (Parent is HardwareStationBase && this.MotionCard != null)
            {
                try
                {
                    //轴初始化
                    this.RollerYAxis = (AxisBase)MotionCard.GetAxis(RollerYAxisName);
                    if (this.RollerYAxis == null)
                    {
                        throw new ArgumentNullException(nameof(RollerYAxis), $"轴 {RollerYAxisName} 未找到");
                    }

                    // 压力传感器
                    PressureSensor1 = DevicesManager.Instance.GetDeviceComponentbyName<AnalogInputBase>(PressureSensor1Name);
                    PressureSensor2 = DevicesManager.Instance.GetDeviceComponentbyName<AnalogInputBase>(PressureSensor2Name);

                    //色标检测
                    MarkSensor1 = DevicesManager.Instance.GetDeviceComponentbyName<DigitalInputBase>(MarkSensor1Name);
                    MarkSensor2 = DevicesManager.Instance.GetDeviceComponentbyName<DigitalInputBase>(MarkSensor2Name);

                    AddDeviceComponent(RollerYAxis);
                    AddDeviceComponent(PressureSensor1);
                    AddDeviceComponent(PressureSensor2);
                    AddDeviceComponent(MarkSensor1);
                    AddDeviceComponent(MarkSensor2);
                }
                catch (Exception ex)
                {

                    Parent?.AddError($"硬件初始化失败: {ex.Message}");
                    rtn = false;
                }
            }
            return rtn;
        }
        public override bool Initialize()
        {
            base.Initialize();
            this.HardwareModuleBaseList.Clear();

            SupportCylinder1 = ModuleManager.Instance.GetModuleByName(SupportCylinder1Name) as CylinderModule;
            SupportCylinder2 = ModuleManager.Instance.GetModuleByName(SupportCylinder2Name) as CylinderModule;
            RollerCylinder1 = ModuleManager.Instance.GetModuleByName(RollerCylinder1Name) as CylinderModule;
            RollerCylinder2 = ModuleManager.Instance.GetModuleByName(RollerCylinder2Name) as CylinderModule;

            Vacuum1 = ModuleManager.Instance.GetModuleByName(Vacuum1Name) as SuckerModule;
            Vacuum2 = ModuleManager.Instance.GetModuleByName(Vacuum2Name) as SuckerModule;

            if (SupportCylinder1 != null) this.HardwareModuleBaseList.Add(SupportCylinder1);
            if (SupportCylinder2 != null) this.HardwareModuleBaseList.Add(SupportCylinder2);
            if (RollerCylinder1 != null) this.HardwareModuleBaseList.Add(RollerCylinder1);
            if (RollerCylinder2 != null) this.HardwareModuleBaseList.Add(RollerCylinder2);
            if (Vacuum1 != null) this.HardwareModuleBaseList.Add(Vacuum1);
            if (Vacuum2 != null) this.HardwareModuleBaseList.Add(Vacuum2);


            if (InstallTapePosCollection != null && InstallTapePosCollection.AxisList != null)
            {
                foreach (var axisPos in InstallTapePosCollection.AxisList)
                {
                    if (axisPos.AxisName == "Y")
                        axisPos.Axis = RollerYAxis;
                }
            }
            //RollingPositionsList.AxisList = new List<IAxis> { RollerYAxis };
            //RollingPositionsList.AxisNameList = new List<string> { "Y" };
            //if(RollingPositionsList1 == null)
            //{
            //    RollingPositionsList1 = new AxisPosCollectionList
            //    {
            //        AxisPosCollections = new ObservableCollection<AxisPosCollection>()
            //    };
            //    var defaultPos = new AxisPosCollection { PosName = "1", AxisNum = 1 };
            //    defaultPos.AxisList.Add(new AxisPos { AxisName = "Y", Pos = 0 });
            //    RollingPositionsList1.AxisPosCollections.Add(defaultPos);
            //}
            //if (RollingPositionsList2 == null)
            //{
            //    RollingPositionsList2 = new AxisPosCollectionList
            //    {
            //        AxisPosCollections = new ObservableCollection<AxisPosCollection>()
            //    };
            //    var defaultPos = new AxisPosCollection { PosName = "1", AxisNum = 1 };
            //    defaultPos.AxisList.Add(new AxisPos { AxisName = "Y", Pos = 0 });
            //    RollingPositionsList2.AxisPosCollections.Add(defaultPos);
            //}
            RollingPositionsList1.SetAxisList(new List<IAxis> { RollerYAxis });
            RollingPositionsList2.SetAxisList(new List<IAxis> { RollerYAxis });
            OnPropertyChanged(nameof(RollingPositionsList1));
            OnPropertyChanged(nameof(RollingPositionsList2));

            //InitializePositions();

            //InitializeAxisListAfterLoad();
            if (!HardWaresAndParams.Params.Contains(IsLeftEnabled))
                HardWaresAndParams.Params.Add(IsLeftEnabled);
            if (!HardWaresAndParams.Params.Contains(IsRightEnabled))
                HardWaresAndParams.Params.Add(IsRightEnabled);
            if (!HardWaresAndParams.Params.Contains(SupportPosition))
                HardWaresAndParams.Params.Add(SupportPosition);
            if (!HardWaresAndParams.Params.Contains(ReadyPosition))
                HardWaresAndParams.Params.Add(ReadyPosition);
            if (!HardWaresAndParams.Params.Contains(MarkCheckPosition))
                HardWaresAndParams.Params.Add(MarkCheckPosition);
            if (!HardWaresAndParams.Params.Contains(PressureThreshold))
                HardWaresAndParams.Params.Add(PressureThreshold);

            if (InstallTapePosCollection != null && !HardWaresAndParams.AxisPosCollections.Contains(InstallTapePosCollection))
            {
                HardWaresAndParams.AxisPosCollections.Add(InstallTapePosCollection);
            }

            var allCommands = MethodButtonService.GetMethodCommands(this);
            var manualGroup = allCommands.FirstOrDefault(c => c.Category == CategoryManualControl);
            if (manualGroup != null)
            {
                CommonParamDataAndCommandItem = new ParamDataAndCommandItemCollection
                {
                    HeaderStr = CategoryManualControl,
                    MethodCommandInfos = new ObservableCollection<MethodCommandInfo>(
                        allCommands.Where(c => c.Category == CategoryManualControl).ToList())
                };
                HardWaresAndParams.ParamDataAndCommands.Add(CommonParamDataAndCommandItem);
            }

            StartPressureReading();

            return true;
        }
        public bool GoToSupportPos()
        {
            bool rtn = false;
            if (RollerYAxis != null)
            {
                rtn = MoveTo(RollerYAxis, SupportPosition.Value);
            }
            return rtn;
        }

        public bool GoToReadyPos()
        {
            bool rtn = false;
            if (RollerYAxis != null)
            {
                rtn = MoveTo(RollerYAxis, ReadyPosition.Value);
            }
            return rtn;
        }

        public bool GoToMarkCheckPos()
        {
            bool rtn = false;
            if (RollerYAxis != null)
            {
                rtn = MoveTo(RollerYAxis, MarkCheckPosition.Value);
            }
            return rtn;
        }
        public event Action<RollingModule> InstallTapePositionEvent;
        public void RaiseInstallTapePositionEvent()
        {
            InstallTapePositionEvent?.Invoke(this);
        }
        public bool GoToInstallTapePos()
        {
            bool rtn = false;
            if (RollerYAxis != null && InstallTapePosCollection?.AxisList.Count > 0)
            {
                double pos = InstallTapePosCollection.AxisList[0].Pos;
                rtn = MoveTo(RollerYAxis, pos);
            }
            return rtn;
        }
        public bool Support1Stretch()
        {
            bool rtn = false;
            if (SupportCylinder1 != null)
            {
                rtn = SupportCylinder1.Stretch();
            }
            return rtn;
        }

        public bool Support1Retract()
        {
            bool rtn = false;
            if (SupportCylinder1 != null)
            {
                rtn = SupportCylinder1.Retract();
            }
            return rtn;
        }

        public bool Support2Stretch()
        {
            bool rtn = false;
            if (SupportCylinder2 != null)
            {
                rtn = SupportCylinder2.Stretch();
            }
            return rtn;
        }

        public bool Support2Retract()
        {
            bool rtn = false;
            if (SupportCylinder2 != null)
            {
                rtn = SupportCylinder2.Retract();
            }
            return rtn;
        }

        public bool Roller1Stretch()
        {
            bool rtn = false;
            if (RollerCylinder1 != null)
            {
                rtn = RollerCylinder1.Stretch();
            }
            return rtn;
        }

        public bool Roller1Retract()
        {
            bool rtn = false;
            if (RollerCylinder1 != null)
            {
                rtn = RollerCylinder1.Retract();
            }
            return rtn;
        }

        public bool Roller2Stretch()
        {
            bool rtn = false;
            if (RollerCylinder2 != null)
            {
                rtn = RollerCylinder2.Stretch();
            }
            return rtn;
        }

        public bool Roller2Retract()
        {
            bool rtn = false;
            if (RollerCylinder2 != null)
            {
                rtn = RollerCylinder2.Retract();
            }
            return rtn;
        }

        public bool Vacuum1Suck()
        {
            bool rtn = false;
            if (Vacuum1 != null)
            {
                rtn = Vacuum1.SuckAction();
            }
            return rtn;
        }

        public bool Vacuum1Blow()
        {
            bool rtn = false;
            if (Vacuum1 != null)
            {
                rtn = Vacuum1.BlowAction();
            }
            return rtn;
        }

        public bool Vacuum2Suck()
        {
            bool rtn = false;
            if (Vacuum2 != null)
            {
                rtn = Vacuum2.SuckAction();
            }
            return rtn;
        }

        public bool Vacuum2Blow()
        {
            bool rtn = false;
            if (Vacuum2 != null)
            {
                rtn = Vacuum2.BlowAction();
            }
            return rtn;
        }

        public bool SupportStretchAll(bool doLeft, bool doRight)
        {
            bool rtn = true;
            

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Support1Stretch());
                    var t2 = Task.Run(() => Support2Stretch());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Support1Stretch();
                    if (doRight && rtn) rtn = Support2Stretch();
                }
            }
            return rtn;
        }

        public bool SupportRetractAll(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Support1Retract());
                    var t2 = Task.Run(() => Support2Retract());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Support1Retract();
                    if (doRight && rtn) rtn = Support2Retract();
                }
            }
            return rtn;
        }

        public bool RollerStretchAll(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Roller1Stretch());
                    var t2 = Task.Run(() => Roller2Stretch());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Roller1Stretch();
                    if (doRight && rtn) rtn = Roller2Stretch();
                }
            }
            return rtn;
        }

        public bool RollerRetractAll(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Roller1Retract());
                    var t2 = Task.Run(() => Roller2Retract());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Roller1Retract();
                    if (doRight && rtn) rtn = Roller2Retract();
                }
            }
            return rtn;
        }

        public bool VacuumSuckAll(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Vacuum1Suck());
                    var t2 = Task.Run(() => Vacuum2Suck());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Vacuum1Suck();
                    if (doRight && rtn) rtn = Vacuum2Suck();
                }
            }
            return rtn;
        }

        public bool VacuumBlowAll(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                if (doLeft && doRight)
                {
                    var t1 = Task.Run(() => Vacuum1Blow());
                    var t2 = Task.Run(() => Vacuum2Blow());
                    rtn = t1.Result && t2.Result;
                }
                else
                {
                    if (doLeft) rtn = Vacuum1Blow();
                    if (doRight && rtn) rtn = Vacuum2Blow();
                }
            }
            return rtn;
        }
        public bool SupportInPosition(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                rtn = GoToSupportPos();
                if (rtn) rtn = SupportStretchAll(doLeft, doRight);
                if (rtn) rtn = VacuumSuckAll(doLeft, doRight);
            }
            return rtn;
        }

        public bool SupportReset(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                rtn = VacuumBlowAll(doLeft, doRight);
                if (rtn) rtn = SupportRetractAll(doLeft, doRight);
            }
            return rtn;
        }

        public bool RollerInPosition(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                Parent?.AddInfo($"{DisplayName}: 两个工位均未启用");
                rtn = true;
            }
            else
            {
                rtn = GoToReadyPos();
                if (rtn) rtn = RollerStretchAll(doLeft, doRight);
            }
            return rtn;
        }

        public bool RollerReset(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                rtn = true;
            }
            else
            {
                rtn = RollerRetractAll(doLeft, doRight);
            }
            return rtn;
        }

        public bool AllCylindersRetract()
        {
            bool r1 = false;
            bool r2 = false;
            bool r3 = false;
            bool r4 = false;

            r1 = Support1Retract();
            r2 = Support2Retract();
            r3 = Roller1Retract();
            r4 = Roller2Retract();

            bool rtn = r1 && r2 && r3 && r4;
            return rtn;
        }

        public bool AllVacuumBlow()
        {
            bool r1 = false;
            bool r2 = false;

            r1 = Vacuum1Blow();
            r2 = Vacuum2Blow();

            bool rtn = r1 && r2;
            return rtn;
        }

        public bool TestSingleRolling()
        {
            bool rtn = false;
            Parent?.AddInfo($"{DisplayName}: 开始单次滚压测试...");
            bool doLeft = IsLeftEnabled.Value;
            bool doRight = IsRightEnabled.Value;
            rtn = ExecuteAsRoller(doLeft, doRight);
            if (rtn)
                Parent?.AddInfo($"{DisplayName}: 单次滚压测试完成");
            else
                Parent?.AddError($"{DisplayName}: 单次滚压测试失败");
            return rtn;
        }

        public bool ExecuteAsSupport(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                Parent?.AddInfo($"{DisplayName}: 两个工位均未启用，跳过");
            }
            else
            {
                rtn = AllCylindersRetract();
                if (rtn) rtn = SupportInPosition(doLeft, doRight);
                if (!rtn) Parent?.AddError($"{DisplayName}: 支撑动作失败");
            }
            return rtn;
        }
        public bool ExecuteAsRoller(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                Parent?.AddInfo($"{DisplayName}: 两个工位均未启用，跳过");
            }
            else
            {
                rtn = AllCylindersRetract();
                if (rtn) rtn = RollerInPosition(doLeft, doRight);
                if (!rtn) Parent?.AddError($"{DisplayName}: 滚轮到位失败");

                if (rtn) rtn = ExecuteRollingCore(doLeft, doRight);
            }

            return rtn;
        }
        public bool ExecuteRollingCore(bool doLeft, bool doRight)
        {
            bool rtn = true;

            if (!doLeft && !doRight)
            {
                Parent?.AddInfo($"{DisplayName}: 两个工位均未启用，跳过");
            }
            else
            {
                StartPressureMonitoring(doLeft, doRight);

                foreach (var pos in RollingPositionsList1.AxisPosCollections)
                {
                    if (this.StateType == Core.StateType.Stoped)
                    {
                        Parent?.AddInfo("滚压流程被停止");
                        StopPressureMonitoring();
                        rtn = false;
                        break;
                    }
                    while (this.StateType == Core.StateType.Paused)
                    {
                        Thread.Sleep(100);
                    }

                    if (IsPressureExceeding)
                    {
                        Parent?.AddError($"点位{pos.PosName}执行前检测到压力超阈值");
                        StopPressureMonitoring();
                        rtn = false;
                        break;
                    }

                    rtn = MoveTo(RollerYAxis, pos.AxisList[0].Pos);
                    if (!rtn)
                    {
                        Parent?.AddError($"运动到点位{pos.PosName}失败");
                        StopPressureMonitoring();
                        break;
                    }

                    Thread.Sleep(100);
                }

                StopPressureMonitoring();
                RollerRetractAll(doLeft, doRight);

                if (rtn && RollingPositionsList2 != null && RollingPositionsList2.AxisPosCollections.Count > 0)
                {
                    Parent?.AddInfo($"{DisplayName}: 第一段完成，开始第二段...");

                    double secondStartPos = RollingPositionsList2.AxisPosCollections[0].AxisList[0].Pos;
                    rtn = MoveTo(RollerYAxis, secondStartPos);
                    if (!rtn)
                    {
                        Parent?.AddError($"{DisplayName}: 移动到第二段起始点失败");
                    }

                    if (rtn)
                    {
                        rtn = RollerStretchAll(doLeft, doRight);
                        if (!rtn)
                        {
                            Parent?.AddError($"{DisplayName}: 第二段滚轮伸出失败");
                        }
                    }

                    if (rtn)
                    {
                        StartPressureMonitoring(doLeft, doRight);
                        foreach (var pos in RollingPositionsList2.AxisPosCollections)
                        {
                            if (this.StateType == Core.StateType.Stoped)
                            {
                                Parent?.AddInfo("第二段滚压流程被停止");
                                StopPressureMonitoring();
                                rtn = false;
                                break;
                            }
                            while (this.StateType == Core.StateType.Paused)
                            {
                                Thread.Sleep(100);
                            }

                            if (IsPressureExceeding)
                            {
                                Parent?.AddError($"第二段点位{pos.PosName}执行前检测到压力超阈值");
                                StopPressureMonitoring();
                                rtn = false;
                                break;
                            }

                            rtn = MoveTo(RollerYAxis, pos.AxisList[0].Pos);
                            if (!rtn)
                            {
                                Parent?.AddError($"第二段运动到点位{pos.PosName}失败");
                                StopPressureMonitoring();
                                break;
                            }

                            Thread.Sleep(100);
                        }
                        StopPressureMonitoring();
                    }

                    RollerRetractAll(doLeft, doRight);
                    if (rtn) Parent?.AddInfo($"{DisplayName}: 第二段完成");
                }
            }

            return rtn;
        }

        public bool RetractSupport(bool doLeft, bool doRight)
        {
            bool rtn = SupportReset(doLeft, doRight);
            return rtn;
        }


        [Buttonable("移动到支撑点位", Category = CategoryManualControl, Order = 1)]
        public bool GoToSupportPosForBtn()
        {
            this.Reset();
            bool rtn = GoToSupportPos();
            return rtn;
        }

        [Buttonable("移动到准备点位", Category = CategoryManualControl, Order = 2)]
        public bool GoToReadyPosForBtn()
        {
            this.Reset();
            bool rtn = GoToReadyPos();
            return rtn;
        }

        [Buttonable("移动到色标检测点位", Category = CategoryManualControl, Order = 3)]
        public bool GoToMarkCheckPosForBtn()
        {
            this.Reset();
            bool rtn = GoToMarkCheckPos();
            return rtn;
        }

        [Buttonable("支撑到位", Category = CategoryManualControl, Order = 4)]
        public bool SupportInPositionForBtn()
        {
            this.Reset();
            bool doLeft = IsLeftEnabled.Value;
            bool doRight = IsRightEnabled.Value;
            bool rtn = SupportInPosition(doLeft, doRight);
            if (rtn)
                Parent?.AddInfo($"{DisplayName}: 支撑到位完成");
            else
                Parent?.AddError($"{DisplayName}: 支撑到位失败");
            return rtn;
        }

        [Buttonable("支撑复位", Category = CategoryManualControl, Order = 5)]
        public bool SupportResetForBtn()
        {
            this.Reset();
            bool doLeft = IsLeftEnabled.Value;
            bool doRight = IsRightEnabled.Value;
            bool rtn = SupportReset(doLeft, doRight);
            if (rtn)
                Parent?.AddInfo($"{DisplayName}: 支撑复位完成");
            return rtn;
        }

        [Buttonable("滚压到位", Category = CategoryManualControl, Order = 6)]
        public bool RollerInPositionForBtn()
        {
            this.Reset();
            bool doLeft = IsLeftEnabled.Value;
            bool doRight = IsRightEnabled.Value;
            bool rtn = RollerInPosition(doLeft, doRight);
            if (rtn)
                Parent?.AddInfo($"{DisplayName}: 滚压到位完成");
            else
                Parent?.AddError($"{DisplayName}: 滚压到位失败");
            return rtn;
        }

        [Buttonable("滚压复位", Category = CategoryManualControl, Order = 7)]
        public bool RollerResetForBtn()
        {
            this.Reset();
            bool doLeft = IsLeftEnabled.Value;
            bool doRight = IsRightEnabled.Value;
            bool rtn = RollerReset(doLeft, doRight);
            if (rtn)
                Parent?.AddInfo($"{DisplayName}: 滚压复位完成");
            return rtn;
        }

        [Buttonable("全部气缸缩回", Category = CategoryManualControl, Order = 8)]
        public bool AllCylindersRetractForBtn()
        {
            this.Reset();
            bool rtn = AllCylindersRetract();
            return rtn;
        }

        [Buttonable("全部破真空", Category = CategoryManualControl, Order = 9)]
        public bool AllVacuumBlowForBtn()
        {
            this.Reset();
            bool rtn = AllVacuumBlow();
            return rtn;
        }

        [Buttonable("单次滚压测试", Category = CategoryManualControl, Order = 10)]
        public bool TestSingleRollingForBtn()
        {
            this.Reset();
            bool rtn = TestSingleRolling();
            return rtn;
        }

        /// <summary>
        /// 开始压力监控
        /// </summary>
        public void StartPressureMonitoring(bool monitorLeft, bool monitorRight)
        {
            StopPressureMonitoring();
            IsPressureExceeding = false;
            _pressureMonitorCts = new CancellationTokenSource();
            Task.Run(() =>
            {
                while (_pressureMonitorCts != null && !_pressureMonitorCts.IsCancellationRequested)
                {
                    try
                    {
                        if (monitorLeft && PressureValue1 > PressureThreshold.Value ||
                            monitorRight && PressureValue2 > PressureThreshold.Value)
                        {
                            IsPressureExceeding = true;
                            Parent?.AddError($"压力超阈值！左:{PressureValue1:F2}kg 右:{PressureValue2:F2}kg，阈值:{PressureThreshold.Value}V");
                            RollerYAxis?.Stop();
                        }
                    }
                    catch (Exception)
                    {

                    }

                    Thread.Sleep(50);
                }
            }, _pressureMonitorCts.Token);
        }

        public void StopPressureMonitoring()
        {
            _pressureMonitorCts?.Cancel();
            _pressureMonitorCts?.Dispose();
            _pressureMonitorCts = null;
            IsPressureExceeding = false;
        }
        /// <summary>
        /// 压力读取显示
        /// </summary>
        private double val1, val2;
        private void StartPressureReading()
        {
            _pressureReadCts = new CancellationTokenSource();
            Task.Run(() =>
            {
                while (_pressureReadCts != null && !_pressureReadCts.IsCancellationRequested)
                {
                    try
                    {
                       
                        bool read1 = PressureSensor1?.GetInput(out val1) ?? false;
                        bool read2 = PressureSensor2?.GetInput(out val2) ?? false;
                        if (Application.Current?.Dispatcher == null || Application.Current.Dispatcher.HasShutdownStarted)
                        {
                            break;
                        }
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            if (read1)
                            {
                                PressureValue1 = val1;
                                OnPropertyChanged(nameof(PressureValue1));
                            }
                            if (read2)
                            {
                                PressureValue2 = val2;
                                OnPropertyChanged(nameof(PressureValue2));
                            }
                        });
                    }
                    catch { }
                    Thread.Sleep(200);
                }
            }, _pressureReadCts.Token);
        }
        public void StopPressureReading()
        {
            _pressureReadCts?.Cancel();
            Thread.Sleep(300);
            _pressureReadCts?.Dispose();
            _pressureReadCts = null;
        }

        private void AddDeviceComponent(IDeviceComponent component)
        {
            if (component != null && !HardWaresAndParams.DeviceComponents.Contains(component))
            {
                HardWaresAndParams.DeviceComponents.Add(component);
            }
        }

        public override void Stop()
        {
            StopPressureMonitoring();
            StopPressureReading();
            base.Stop();
        }
    }
}
