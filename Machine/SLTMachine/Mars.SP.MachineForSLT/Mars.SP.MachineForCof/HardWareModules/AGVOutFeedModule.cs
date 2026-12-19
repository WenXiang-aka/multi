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
    public class AGVOutFeedModule : HardwareModuleBase
    {
        public AGVOutFeedModule()
        {
            Name = "AGVOutFeedModule";
            DisplayName = "AGV下料IO模块";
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
        [DisplayName("下料侧推气缸模块")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList", WindowTitle = "选择下料侧推气缸模块")]
        public string OutFeedSidePushCylinderModuleName { get; set; }

        [XmlIgnore]
        public CylinderModule OutFeedSidePushCylinderModule { get; set; }

        [Browsable(true)]
        [DisplayName("出料输送皮带_正转")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList", WindowTitle = "选择出料输送皮带_正转")]
        public string OutFeedForwardOutputName { get; set; }

        [Browsable(true)]
        [DisplayName("出料输送皮带_反转")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList", WindowTitle = "选择出料输送皮带_反转")]
        public string OutFeedReverseOutputName { get; set; }

        [Browsable(true)]
        [DisplayName("Tray盘检测3")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择Tray盘检测3")]
        public string Tray3InputName { get; set; }

        [Browsable(true)]
        [DisplayName("Tray盘检测4")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择Tray盘检测4")]
        public string Tray4InputName { get; set; }

        [Browsable(true)]
        [DisplayName("收料检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择收料检测")]
        public string ReceiveInputName { get; set; }

        [Browsable(true)]
        [DisplayName("下料到位")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择下料到位")]
        public string UnloadArriveInputName { get; set; }

        [Browsable(true)]
        [DisplayName("流出到位")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList", WindowTitle = "选择流出到位")]
        public string FlowOutInputName { get; set; }

        [XmlIgnore]
        public DigitalOutputBase OutFeedForwardOutput { get; set; }

        [XmlIgnore]
        public DigitalOutputBase OutFeedReverseOutput { get; set; }

        [XmlIgnore]
        public DigitalInputBase Tray3Input { get; set; }

        [XmlIgnore]
        public DigitalInputBase Tray4Input { get; set; }

        [XmlIgnore]
        public DigitalInputBase ReceiveInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase UnloadArriveInput { get; set; }

        [XmlIgnore]
        public DigitalInputBase FlowOutInput { get; set; }

        public override bool Create()
        {
            HardWaresAndParams.DeviceComponentsNameList.Clear();
            HardWaresAndParams.DeviceComponentsNameList.AddRange(new string[] { OutFeedForwardOutputName, OutFeedReverseOutputName, Tray3InputName, Tray4InputName, ReceiveInputName, UnloadArriveInputName, FlowOutInputName });
            return base.Create();
        }

        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = Parent as HardwareStationBase;
            var deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

            OutFeedForwardOutput = deviceComponents.FirstOrDefault(m => m.Name == OutFeedForwardOutputName && m is DigitalOutputBase) as DigitalOutputBase;
            OutFeedReverseOutput = deviceComponents.FirstOrDefault(m => m.Name == OutFeedReverseOutputName && m is DigitalOutputBase) as DigitalOutputBase;
            Tray3Input = deviceComponents.FirstOrDefault(m => m.Name == Tray3InputName && m is DigitalInputBase) as DigitalInputBase;
            Tray4Input = deviceComponents.FirstOrDefault(m => m.Name == Tray4InputName && m is DigitalInputBase) as DigitalInputBase;
            ReceiveInput = deviceComponents.FirstOrDefault(m => m.Name == ReceiveInputName && m is DigitalInputBase) as DigitalInputBase;
            UnloadArriveInput = deviceComponents.FirstOrDefault(m => m.Name == UnloadArriveInputName && m is DigitalInputBase) as DigitalInputBase;
            FlowOutInput = deviceComponents.FirstOrDefault(m => m.Name == FlowOutInputName && m is DigitalInputBase) as DigitalInputBase;

            OutFeedSidePushCylinderModule = ModuleManager.Instance.GetModuleByName(OutFeedSidePushCylinderModuleName) as CylinderModule;
            OutFeedSidePushCylinderModule.Parent = Parent;
            OutFeedSidePushCylinderModule.ManualResetEvent = ManualResetEvent ?? Parent?.ManualResetEvent;

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();

            HardWaresAndParams.DeviceComponents.AddRange(new IDeviceComponent[] { OutFeedForwardOutput, OutFeedReverseOutput, Tray3Input, Tray4Input, ReceiveInput, UnloadArriveInput, FlowOutInput });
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

        private double GetWaitOverTime()
        {
            OvereTime = WaitOverTime.Value;
            return OvereTime;
        }

        public bool StartBelt()
        {
            bool rtn = OutFeedReverseOutput.SetOutput(false);
            rtn &= OutFeedForwardOutput.SetOutput(true);
            return rtn;
        }

        public bool ReverseBelt()
        {
            bool rtn = OutFeedForwardOutput.SetOutput(true);
            rtn &= OutFeedReverseOutput.SetOutput(true);
            return rtn;
        }

        public bool StopBelt()
        {
            bool rtn = OutFeedForwardOutput.SetOutput(false);
            rtn &= OutFeedReverseOutput.SetOutput(false);
            return rtn;
        }

        public bool SidePushStretch()
        {
            return OutFeedSidePushCylinderModule.Stretch();
        }

        public bool SidePushRetract()
        {
            return OutFeedSidePushCylinderModule.Retract();
        }

        public bool WaitReceive()
        {
            bool isOverTime = IsOverTime(() =>
            {
                bool rtn = GetInputState(ReceiveInput, out bool state);
                return rtn && state;
            }, GetWaitOverTime());

            return !isOverTime;
        }

        public bool WaitUnloadArrive()
        {
            bool isOverTime = IsOverTime(() =>
            {
                bool rtn = GetInputState(UnloadArriveInput, out bool state);
                return rtn && state;
            }, GetWaitOverTime());

            return !isOverTime;
        }

        public bool WaitFlowOut()
        {
            bool isOverTime = IsOverTime(() =>
            {
                bool rtn = GetInputState(FlowOutInput, out bool state);
                return rtn && state;
            }, GetWaitOverTime());

            return !isOverTime;
        }
        public bool CheckBeltIsHaveTray(out bool isHaveTray)
        {
            return this.CheckInputStateAny(new List<(DigitalInputBase, bool)>() { (this.Tray3Input, true), (this.Tray4Input, true) }, out isHaveTray);
        }

        public bool BeltUnLoadTray()
        {
            bool rtn = false;

            if (this.CheckBeltIsHaveTray(out bool isHaveTray) && isHaveTray)
            {
                rtn = this.SidePushRetract();
                if (rtn) rtn = ReverseBelt();
                if (rtn) rtn = this.WaitUnloadArrive();
                
                if (rtn) Thread.Sleep((int)(ArrivedDeleyTime.Value * 1000.0));
                this.StopBelt();
                if (rtn) rtn = this.OutFeedSidePushCylinderModule.Stretch();
            }

            return rtn;
        }

        public bool BeltFlowOutTray()
        {
            bool rtn = false;

            if (this.CheckBeltIsHaveTray(out bool isHaveTray) && isHaveTray)
            {
                rtn = this.SidePushRetract();
                if (rtn) rtn = StartBelt();
                if (rtn) rtn = this.WaitFlowOut();

                if (rtn) Thread.Sleep((int)(ArrivedDeleyTime.Value * 1000.0));
                this.StopBelt();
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
        [Buttonable("皮带线下料", Category = CategoryCommon, Order = 6)]
        public bool BeltUnLoadTrayForBtn() => BeltUnLoadTray();
        [Buttonable("皮带线出料", Category = CategoryCommon, Order = 7)]
        public bool BeltFlowOutTrayorBtn() => BeltFlowOutTray();
    }
}