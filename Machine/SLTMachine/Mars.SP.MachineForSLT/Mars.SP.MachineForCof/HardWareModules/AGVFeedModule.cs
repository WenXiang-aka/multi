using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AGVFeedModule : HardwareModuleBase
    {
        public AGVFeedModule()
        {
            Name = "AGVFeedModule";
            DisplayName = "AGV上料IO模块";
        }

        private DemoUIBase _demoUIBase;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null) _demoUIBase = new ModuleBaseWithCommandDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [ShowParameter(Category = CategoryCommon, Order = 0)]
        public ParamDataItenNum WaitOverTime { get; set; } = new ParamDataItenNum() { Label = "超时时间(s)", Value = 3.0, Min = 0.1, Max = 999999, DecimalPlaces = 1 };

        [ShowParameter(Category = CategoryCommon, Order = 0)]
        public ParamDataItenNum ArrivedDeleyTime { get; set; } = new ParamDataItenNum() { Label = "到位延时(s)", Value = 3.0, Min = 0.1, Max = 999999, DecimalPlaces = 1 };

        [Browsable(true)]
        [DisplayName("上料侧推气缸模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList", WindowTitle = "选择上料侧推气缸模块")]
        public string InFeedSidePushCylinderModuleName { get; set; }

        [XmlIgnore]
        public CylinderModule InFeedSidePushCylinderModule { get; set; }

        [Browsable(true)]
        [DisplayName("进料皮带正转输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList", WindowTitle = "选择进料皮带正转输出")]
        public string InFeedForwardOutputName { get; set; }

        [Browsable(true)]
        [DisplayName("进料皮带反转输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList", WindowTitle = "选择进料皮带反转输出")]
        public string InFeedReverseOutputName { get; set; }

        [Browsable(true)]
        [DisplayName("上料到位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择上料到位检测")]
        public string LoadArriveInputName { get; set; }

        [Browsable(true)]
        [DisplayName("Tray1有盘检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择Tray1有盘检测")]
        public string Tray1HasTrayInputName { get; set; }

        [Browsable(true)]
        [DisplayName("Tray2有盘检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择Tray2有盘检测")]
        public string Tray2HasTrayInputName { get; set; }

        [Browsable(true)]
        [DisplayName("放料检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择放料检测")]
        public string PutProductOKInputName { get; set; }

        [Browsable(true)]
        [DisplayName("正反检测OK")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择正反检测OK")]
        public string DirectionOKInputName { get; set; }

        [XmlIgnore]
        public DigitalOutputBase InFeedForwardOutput { get; set; }

        [XmlIgnore]
        public DigitalOutputBase InFeedReverseOutput { get; set; }

        [XmlIgnore]
        public DigitalInputBase LoadArriveInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase Tray1HasTrayInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase Tray2HasTrayInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase PutProductOKInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase DirectionOKInput { get; set; }

        public override bool Create()
        {
            HardWaresAndParams.DeviceComponentsNameList.Clear();
            HardWaresAndParams.DeviceComponentsNameList.AddRange(new string[] { InFeedForwardOutputName, InFeedReverseOutputName, LoadArriveInputName, Tray1HasTrayInputName, Tray2HasTrayInputName, PutProductOKInputName, DirectionOKInputName });
            return base.Create();
        }

        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = Parent as HardwareStationBase;
            var deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

            InFeedForwardOutput = deviceComponents.FirstOrDefault(m => m.Name == InFeedForwardOutputName && m is DigitalOutputBase) as DigitalOutputBase;
            InFeedReverseOutput = deviceComponents.FirstOrDefault(m => m.Name == InFeedReverseOutputName && m is DigitalOutputBase) as DigitalOutputBase;
            LoadArriveInput = deviceComponents.FirstOrDefault(m => m.Name == LoadArriveInputName && m is DigitalInputBase) as DigitalInputBase;
            Tray1HasTrayInput = deviceComponents.FirstOrDefault(m => m.Name == Tray1HasTrayInputName && m is DigitalInputBase) as DigitalInputBase;
            Tray2HasTrayInput = deviceComponents.FirstOrDefault(m => m.Name == Tray2HasTrayInputName && m is DigitalInputBase) as DigitalInputBase;
            PutProductOKInput = deviceComponents.FirstOrDefault(m => m.Name == PutProductOKInputName && m is DigitalInputBase) as DigitalInputBase;
            DirectionOKInput = deviceComponents.FirstOrDefault(m => m.Name == DirectionOKInputName && m is DigitalInputBase) as DigitalInputBase;

            InFeedSidePushCylinderModule = ModuleManager.Instance.GetModuleByName(InFeedSidePushCylinderModuleName) as CylinderModule;
            InFeedSidePushCylinderModule.Parent = Parent;
            InFeedSidePushCylinderModule.ManualResetEvent = ManualResetEvent ?? Parent?.ManualResetEvent;

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();

            HardWaresAndParams.DeviceComponents.AddRange(new IDeviceComponent[]
            {
                InFeedForwardOutput,
                InFeedReverseOutput,
                LoadArriveInput,
                Tray1HasTrayInput,
                Tray2HasTrayInput,
                PutProductOKInput,
                DirectionOKInput
            });

            HardWaresAndParams.Params.Add(WaitOverTime);
            RefreshCommonView();

            return true;
        }

        private void RefreshCommonView()
        {
            _commands = MethodButtonService.GetMethodCommands(this);
            _paramItems = ShowParamService.GetShowParamDataItems(this);
            HardWaresAndParams.ParamDataAndCommands.Clear();
            AddCommandAndParam(_commands, _paramItems, "通用", CategoryCommon);
        }

        private bool GetInputState(DigitalInputBase input, out bool state)
        {
            return input.GetInput(out state);
        }


        public bool StartBelt()
        {
            bool rtn = InFeedReverseOutput.SetOutput(false);
            rtn &= InFeedForwardOutput.SetOutput(true);
            return rtn;
        }

        public bool ReverseBelt()
        {
            bool rtn = InFeedForwardOutput.SetOutput(true);
            rtn &= InFeedReverseOutput.SetOutput(true);
            return rtn;
        }

        public bool StopBelt()
        {
            bool rtn = InFeedForwardOutput.SetOutput(false);
            rtn &= InFeedReverseOutput.SetOutput(false);
            return rtn;
        }

        public bool SidePushStretch()
        {
            return InFeedSidePushCylinderModule.Stretch();
        }

        public bool SidePushRetract()
        {
            return InFeedSidePushCylinderModule.Retract();
        }

        public bool WaitLoadArrive()
        {
            bool isOverTime = IsOverTime(() =>
            {
                bool rtn = GetInputState(LoadArriveInput, out bool isArrive);
                return rtn && isArrive;
            }, WaitOverTime.Value);

            return !isOverTime;
        }

        public bool GetTrayIndex(out int trayIndex)
        {
            trayIndex = 0;
            GetInputState(Tray1HasTrayInput, out bool tray1);
            GetInputState(Tray2HasTrayInput, out bool tray2);

            if (tray1)
            {
                trayIndex = 1;
                return true;
            }

            if (tray2)
            {
                trayIndex = 2;
                return true;
            }

            return false;
        }

        public bool WaitPutProductOK()
        {
            bool isOverTime = IsOverTime(() =>
            {
                GetInputState(PutProductOKInput, out bool isOK);
                return isOK;
            }, WaitOverTime.Value);

            return !isOverTime;
        }

        public bool CheckBeltIsHaveTray(out bool isHaveTray)
        {
           return this.CheckInputStateAny(new List<(DigitalInputBase, bool)>() { (this.Tray1HasTrayInput, true), (this.Tray2HasTrayInput, true) }, out isHaveTray);
        }

        public bool BeltLoadTray()
        {
            bool rtn = false;

            if (this.CheckBeltIsHaveTray(out bool isHaveTray) && isHaveTray)
            {
                rtn = this.SidePushRetract();
                if (rtn) rtn = StartBelt();
                if (rtn) rtn = this.WaitLoadArrive();

                if (rtn) Thread.Sleep((int)(ArrivedDeleyTime.Value * 1000.0));
                this.StopBelt();
                if (rtn) rtn = this.InFeedSidePushCylinderModule.Stretch();
            }
     
            return rtn;
        }

        [Buttonable("皮带正转", Category = CategoryCommon, Order = 1)]
        public bool StartBeltForBtn() => StartBelt();

        [Buttonable("皮带反转", Category = CategoryCommon, Order = 2)] 
        public bool ReverseBeltForBtn() => ReverseBelt();

        [Buttonable("皮带停止", Category = CategoryCommon, Order = 3)]
        public bool StopBeltForBtn() => StopBelt();

        [Buttonable("侧推伸出", Category = CategoryCommon, Order = 4)]
        public bool SidePushStretchForBtn() => SidePushStretch();
        [Buttonable("侧推缩回", Category = CategoryCommon, Order = 5)]
        public bool SidePushRetractForBtn() => SidePushRetract();

        [Buttonable("皮带线上料", Category = CategoryCommon, Order = 6)]
        public bool BeltLoadTrayForBtn() => BeltLoadTray();
    }
}