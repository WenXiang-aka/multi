using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class ConveyMoveTwoDirectionsModule : HardwareModuleWithAxis
    {
        public ConveyMoveTwoDirectionsModule() 
        {
            this.Name = "ConveyMoveTwoDirections";
            this.DisplayName = "双向皮带运动停止模块";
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

        [Persistence]
        [Order(1)]
        [Browsable(true)]
        [DisplayName("位置1到位信号")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
                 SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输入")]
        public List<IONameAndState> Pos1ReachInputStates { get; set; } = new List<IONameAndState>();

     
        [Persistence]
        [Order(1)]
        [Browsable(true)]
        [DisplayName("位置2到位信号")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
               SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输入")]
        public List<IONameAndState> Pos2ReachInputStates { get; set; } = new List<IONameAndState>();
        private List<(DigitalInputBase, bool)> Pos1ReachInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        private List<(DigitalInputBase, bool)> Pos2ReachInputs { get; set; } = new List<(DigitalInputBase, bool)>();


        [Browsable(true)]
        [DisplayName("移动轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames", WindowTitle = "选择轴")]
        public string MoveAxisName { get; set; }

        [XmlIgnore]
        public AxisBase MoveAxis {  get; set; }
        [ShowParameter(Category = CategoryCommon)]

        public ParamDataItemBool Pos1Direct { get; set; } = new ParamDataItemBool() { Label = "位置1正转", Value = true };
        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItemBool Pos2Direct { get; set; } = new ParamDataItemBool() { Label = "位置2正转", Value = true };
        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItenNum OverTimeParam { get; set; } = new ParamDataItenNum { Label = "运动超时时间（s）", Value = 20, DecimalPlaces = 2 };
        public override bool Initialize()
        {
            base.Initialize();

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.HardWaresAndParams.ParamDataAndCommands.Add(CommonParamDataAndCommandItem);
            return true;
        }

        public override bool IniHardware()
        {
            bool result = false;
            base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                MoveAxis = (AxisBase)MotionCard.GetAxis(MoveAxisName);
            }

            List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
            foreach (var item in Pos1ReachInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.Pos1ReachInputs.Add((input, item.State));
                }
                else
                {
                    return result;
                }
            }

            foreach (var item in Pos2ReachInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.Pos2ReachInputs.Add((input, item.State));
                }
                else
                {
                    return result;
                }
            }


            this.HardWaresAndParams.DeviceComponents.Add(MoveAxis);
            var iolist = Pos1ReachInputs.Select(p => p.Item1).ToList();
            iolist.AddRange(Pos1ReachInputs.Select(p => p.Item1));
            this.HardWaresAndParams.DeviceComponents.AddRange(iolist.Distinct());
            return true;
        }

        public bool IsInPos1(out bool isInPos1)
        {
            return CheckInputStateAll(this.Pos1ReachInputs, out isInPos1);
        }

        public bool IsInPos2(out bool isInPos2)
        {
            return CheckInputStateAll(this.Pos2ReachInputs, out isInPos2);
        }

        public bool ConveyStop()
        {
            bool rtn = false;
            rtn = this.MoveAxis.Stop();
            this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带线停止！");
            return rtn;
        }
        public bool MovePos1()
        {
            this.WaitOne();
            if (this.IsInPos1(out bool inpos) && inpos) return true;

            bool rtn = false;
            double vel = this.Pos1Direct ? this._vel : -this._vel;
            rtn = this.MoveAxis.Jog(vel, this._acc);
            if (this.IsOverTime(() => this.IsInPos1(out bool isInPos1)&& isInPos1, this.OverTimeParam))
            {
                this.Parent.AddError($"{rtn}{this.DisplayName}超时未感应到到位信号{this.Pos1ReachInputs[0].Item1.Name}，超时时间为：{this.OverTimeParam.Value}s");
                rtn = false;
            }

            rtn &= this.ConveyStop();

            return rtn;
        }

        public bool MovePos2()
        {
            this.WaitOne();
            if (this.IsInPos2(out bool inpos) && inpos) return true;

            bool rtn = false;
            double vel = this.Pos2Direct ? this._vel : -this._vel;
            rtn = this.MoveAxis.Jog(vel, this._acc);

            if (this.IsOverTime(() => this.IsInPos2(out bool isInPos2) && isInPos2, this.OverTimeParam))
            {
                this.Parent.AddError($"{rtn}{this.DisplayName}超时未感应到到位信号{this.Pos1ReachInputs[0].Item1.Name}，超时时间为：{this.OverTimeParam}s");
                rtn = false;
            }

            rtn &= this.ConveyStop();
            return rtn;
        }

        [Buttonable("到位置1",Category =CategoryCommon)]
        public void MovePos1ForBtn()
        {
            this.Reset();
            this.MovePos1();
        }
        [Buttonable("到位置2", Category = CategoryCommon)]
        public void MovePos2ForBtn()
        {
            this.Reset();
            this.MovePos2();
        }

    }
}
