/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  SetOutPutGetInputModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/18 16:28:13
 * 更新时间 :  2025/7/18 16:28:13
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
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
    public class SetOutPutGetInputModule : HardwareModuleWithIO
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

        [Order(1)]
        [Browsable(true)]
        [DisplayName("输出集合")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
          SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> OutputStates { get; set; } = new List<IONameAndState>();

        [Order(2)]
        [Browsable(true)]
        [DisplayName("输入集合")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
         SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> InputStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        public List<(DigitalOutputBase, bool)> Outputs { get; private set; } = new List<(DigitalOutputBase, bool)>();
        [XmlIgnore]
        public List<(DigitalInputBase, bool)> Inputs { get; private set; } = new List<(DigitalInputBase, bool)>();

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemBool IsCheckInput { get; set; } = new ParamDataItemBool() { Label = "检测输入信号" };

        public bool SetOutputs(bool value)
        {
            if (value)
                return SetOutPutsWaitInputs(this.Outputs, this.Inputs, IsCheckInput.Value, this.OvereTime, value);
            else
                return SetOutPutsWaitInputs(this.Outputs, this.Inputs, IsCheckInput.Value, this.OvereTime, value);
        }

        public override bool Initialize()
        {
            base.Initialize();
            this.InitialParams();

            foreach (var item in Outputs)
            {
                if (!this.HardWaresAndParams.DeviceComponents.Contains(item.Item1))
                    this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            foreach (var item in Inputs)
            {
                if (!this.HardWaresAndParams.DeviceComponents.Contains(item.Item1))
                    this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            this.HardWaresAndParams.Params.Add(IsCheckInput);

            return true;
        }

        protected List<IDeviceComponent> deviceComponents;
        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;
            if (hardwareStation != null)
            {
                deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                foreach (var item in OutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.Outputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in InputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.Inputs.Add((input, item.State));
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
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.InputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.OutputStates.Select(p => p.Name));
            return true;
        }
    }
}