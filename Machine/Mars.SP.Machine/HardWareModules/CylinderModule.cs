/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  Cylinder
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 13:04:45
 * 更新时间 :  2025/7/15 13:04:45
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Machine
{
    public class CylinderModule : HardwareModuleBase
    {
        public CylinderModule() { }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CylinderModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Persistence]
        [Order(1)]
        [Browsable(true)]
        [DisplayName("气缸伸出输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
           SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> StretchOutputStates { get; set; } = new List<IONameAndState>();

        [Order(2)]
        [Browsable(true)]
        [DisplayName("气缸伸出输入")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
           SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" },
           WindowTitle = "选择输入")]
        public List<IONameAndState> StretchInputStates { get; set; } = new List<IONameAndState>();

        [Order(3)]
        [Persistence]
        [Browsable(true)]
        [DisplayName("气缸缩回输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
          SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> RetractOutputStates { get; set; } = new List<IONameAndState>();

        [Order(4)]
        [Browsable(true)]
        [DisplayName("气缩回出输入")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
         SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" },
         WindowTitle = "选择输入")]
        public List<IONameAndState> RetractInputStates { get; set; } = new List<IONameAndState>();
      
        private List<(DigitalOutputBase, bool)> StretchOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        private List<(DigitalInputBase, bool)> StretchInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        private List<(DigitalOutputBase, bool)> RetractOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        private List<(DigitalInputBase, bool)> RetractInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        public ParamDataItemBool IsCheckStretch { get; set; } = new ParamDataItemBool() { Label = "检测伸出信号" };
        public ParamDataItemBool IsCheckRetract { get; set; } = new ParamDataItemBool() { Label = "检测缩回信号" };

        public ParamDataItemInt StretchArrivalDelayTime { get; set; } = new ParamDataItemInt() { Label = "伸出到位延时(ms)", Value = 50 };
        public ParamDataItemInt RetractArrivalDelayTime { get; set; } = new ParamDataItemInt() { Label = "缩回到位延时(ms)", Value = 50 };
        public bool Stretch(bool isWait = true)
        {
            bool rtn = false;
            WaitOne();

            if (this.StateType == Core.StateType.Stoped) return false;
            rtn = this.IsStretch(out bool isStretch);
            if (rtn && isStretch)
            {
                this.Parent.AddInfo($"{this.DisplayName}气杠已在伸出状态！");
                return rtn;
            }

            this.Parent.AddInfo($"{this.DisplayName}气杠开始伸出...");
            rtn = SetOutPutsWaitInputs(this.StretchOutputs, this.StretchInputs, isWait && IsCheckStretch.Value, this.OvereTime);

            if (this.StateType == Core.StateType.Timeout)
                this.Parent.AddError($"{rtn}{this.DisplayName}气杠伸出超时，请检查到位开关！");
            else
            {
                if (IsCheckStretch.Value) Thread.Sleep(this.StretchArrivalDelayTime.Value);
                this.Parent.AddInfo($"{rtn}{this.DisplayName}气杠伸出完成。");
            }

            return rtn;
        }

        public bool Retract(bool isWait = true)
        {
            bool rtn = false;
            WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;

            rtn = IsRetract(out bool isRetract);
            if (rtn && isRetract)
            {
                this.Parent.AddInfo($"{this.DisplayName}气杠已在缩回状态！");
                return rtn;
            } 

            this.Parent.AddInfo($"{this.DisplayName}气杠开始缩回...");
            if (rtn) rtn = SetOutPutsWaitInputs(this.RetractOutputs, this.RetractInputs, isWait && IsCheckRetract.Value, this.OvereTime);
            if (this.StateType == Core.StateType.Timeout)
                this.Parent.AddError($"{rtn}{this.DisplayName}气杠缩回超时，请检查到位开关！");
            else
            {
                if (IsCheckRetract.Value) Thread.Sleep(this.RetractArrivalDelayTime.Value);
                this.Parent.AddInfo($"{rtn}{this.DisplayName}气杠缩回完成。");
            }

            return rtn;
        }

        public bool IsStretch(out bool isStretch)
        {
            bool rtn = false;
            rtn = CheckInputStateAll(this.StretchInputs, out isStretch);
            this.AddInfo(rtn, $"气缸伸出状态：{isStretch}");
            return rtn;
        }

        public bool IsRetract(out bool isRetract)
        {
            bool rtn = false;
            rtn = CheckInputStateAll(this.RetractInputs, out isRetract);
            this.AddInfo(rtn, $"气缸缩回状态：{isRetract}");
            return rtn;
        }

        public override bool Initialize()
        {
            this.InitialParams();

            List<IDeviceComponent> deviceComponents1 = new List<IDeviceComponent>();

            deviceComponents1.AddRange(StretchOutputs.Select(s => s.Item1));
            deviceComponents1.AddRange(RetractOutputs.Select(s => s.Item1));
            deviceComponents1.AddRange(StretchInputs.Select(s => s.Item1));
            deviceComponents1.AddRange(RetractInputs.Select(s => s.Item1));
            this.HardWaresAndParams.DeviceComponents.AddRange(deviceComponents1.Distinct());

            this.HardWaresAndParams.Params.Add(IsCheckStretch);
            this.HardWaresAndParams.Params.Add(StretchArrivalDelayTime);
            this.HardWaresAndParams.Params.Add(IsCheckRetract);
            this.HardWaresAndParams.Params.Add(RetractArrivalDelayTime);
            return true;
        }

        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                
                foreach (var item in StretchOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.StretchOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in StretchInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.StretchInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in RetractOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.RetractOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in RetractInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.RetractInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }
            }

          
            
            result = true;
            return result;
        }

        public override bool Create()
        {
            this.HardWaresAndParams.DeviceComponentsNameList.Clear();
            foreach (var item in StretchOutputStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

            foreach (var item in StretchInputStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

            foreach (var item in RetractOutputStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

            foreach (var item in RetractInputStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }
            return true;
        }
    }
}