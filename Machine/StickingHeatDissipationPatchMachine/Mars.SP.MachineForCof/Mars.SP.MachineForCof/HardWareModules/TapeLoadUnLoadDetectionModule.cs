using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class TapeLoadUnLoadDetectionModule : HardwareModuleWithIO
    {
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
        [DisplayName("上料上位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string LoadUpPosInputCheckName { get; set; }

        [Browsable(true)]
        [DisplayName("上料中位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string LoadMidPosInputCheckName { get; set; }


        [Browsable(true)]
        [DisplayName("上料下位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string LoadDownPosInputCheckName { get; set; }

        [Browsable(true)]
        [DisplayName("下料上位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
          WindowTitle = "选择输入")]
        public string UnloadUpPosInputCheckName { get; set; }

        [Browsable(true)]
        [DisplayName("下料中位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string UnloadMidPosInputCheckName { get; set; }


        [Browsable(true)]
        [DisplayName("下料下位检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string UnloadDownPosInputCheckName { get; set; }

        [XmlIgnore]
        public IDigitInput LoadUpPosInputCheck;
        [XmlIgnore]
        public IDigitInput LoadMidPosInputCheck;
        [XmlIgnore]
        public IDigitInput LoadDownPosInputCheck;
        [XmlIgnore]
        public IDigitInput UnloadUpPosInputCheck;
        [XmlIgnore]
        public IDigitInput UnloadMidPosInputCheck;
        [XmlIgnore]
        public IDigitInput UnloadDownPosInputCheck;

        public override bool IniHardware()
        {
            bool rtn = false;
            rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

                this.LoadUpPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.LoadUpPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;
                this.LoadMidPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.LoadMidPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;
                this.LoadDownPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.LoadDownPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;
                this.UnloadUpPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.UnloadUpPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;
                this.UnloadMidPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.UnloadMidPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;
                this.UnloadDownPosInputCheck = deviceComponents.FirstOrDefault(d => d.Name == this.UnloadDownPosInputCheckName && d is IDigitInput digitInput) as IDigitInput;

                this.HardWaresAndParams.DeviceComponents.Add(this.LoadUpPosInputCheck);
                this.HardWaresAndParams.DeviceComponents.Add(this.LoadMidPosInputCheck);
                this.HardWaresAndParams.DeviceComponents.Add(this.LoadDownPosInputCheck);
                this.HardWaresAndParams.DeviceComponents.Add(this.UnloadUpPosInputCheck);
                this.HardWaresAndParams.DeviceComponents.Add(this.UnloadMidPosInputCheck);
                this.HardWaresAndParams.DeviceComponents.Add(this.UnloadDownPosInputCheck);
            }

            return rtn;
        }
        public override bool Initialize()
        {
            bool rtn = false;
            rtn = base.Initialize();
            this.AddCommandAndParam(this._commands, _paramItems, "通用", CategoryCommon);
            return rtn;
        }

        public bool GetLoadUpState(out bool isCanLoad)
        {
            bool rtn = false;
            isCanLoad = false;
            rtn = this.LoadUpPosInputCheck.GetInput(out bool value);
            isCanLoad = !value;
            return rtn;
        }

        public bool GetLoadDownState(out bool value)
        {
            bool rtn = false;
            rtn = this.LoadDownPosInputCheck.GetInput(out value);
            return rtn;
        }

        public bool GetUnLoadDownState(out bool isCanUnLoad)
        {
            bool rtn = false;
            isCanUnLoad = false;
            rtn = this.UnloadDownPosInputCheck.GetInput(out bool value);
            isCanUnLoad = !value;
            return rtn;
        }

        public bool GetUnLoadUpState(out bool value)
        {
            bool rtn = false;
            rtn = this.UnloadUpPosInputCheck.GetInput(out value);
            return rtn;
        }

        public bool IsCanMoveForward(out bool isCanMove)
        {
            bool rtn = false;
            isCanMove = false;
            if (this.GetLoadUpState(out bool isCanLoadUp) && this.GetUnLoadDownState(out bool isCanUnLoadDown))
            {
                isCanMove = isCanLoadUp && isCanUnLoadDown;
                rtn = true;
            }

            return rtn;
        }

        public bool IsCanMoveBackward(out bool isCanMove)
        {
            bool rtn = false;
            isCanMove = false;
            if (this.GetLoadDownState(out bool isCanLoadDown) && this.GetUnLoadUpState(out bool isCanUnLoadUp))
            {
                isCanMove = (!isCanLoadDown) && (!isCanUnLoadUp);
                rtn = true;
            }

            return rtn;
        }
    }
}
