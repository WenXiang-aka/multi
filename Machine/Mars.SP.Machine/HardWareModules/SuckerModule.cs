/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  SuckerModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 10:21:46
 * 更新时间 :  2025/7/15 10:21:46
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class SuckerModule : HardwareModuleBase
    {
        public SuckerModule() 
        { 
            //this.DemoUIBase= new SuckerModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new SuckerModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Persistence]
        [Browsable(true)]
        [DisplayName("真空吸输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
           SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> SuckOutputStates { get; set; } = new List<IONameAndState>();
        [Persistence]
        [Browsable(true)]
        [DisplayName("真空吸停止输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
           SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> StopSuckOutputStates { get; set; } = new List<IONameAndState>();
        [Persistence]
        [Browsable(true)]
        [DisplayName("真空吹输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameAndStateList",
           SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> BlowOutputStates { get; set; } = new List<IONameAndState>();

        [Browsable(true)]
        [DisplayName("真空吸输入")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
            SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" },
            WindowTitle = "选择输入")]
        [Persistence]
        public List<IONameAndState> SuckInputStates { get; set; } = new List<IONameAndState>();

        [Browsable(true)]
        [DisplayName("真空停止输入")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
            SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" },
            WindowTitle = "选择输入")]
        [Persistence]
        public List<IONameAndState> StopSuckInputStates { get; set; } = new List<IONameAndState>();

        [Browsable(true)]
        [DisplayName("真空吹停止输入")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
            SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" },
            WindowTitle = "选择输入")]
        public List<IONameAndState> BlowInputStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        protected List<(DigitalOutputBase,bool)> SuckOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalInputBase,bool)> SuckInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalOutputBase, bool)> StopSuckOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> StopSuckInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalOutputBase, bool)> BlowOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> BlowInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        [Persistence]
        public ParamDataItemBool IsCheckSuck { get; set; } =  new ParamDataItemBool() { Label="检测真空信号"};
        [Persistence]
        public ParamDataItemBool IsCheckStopSuck { get; set; } = new ParamDataItemBool() { Label = "检测停止真空信号" };
        [Persistence]
        public ParamDataItemBool IsCheckBlow { get; set; } = new ParamDataItemBool() { Label = "检测破真空信号" };

        public override bool Create()
        {
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.SuckOutputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.StopSuckOutputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.BlowOutputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.SuckInputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.StopSuckInputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.BlowInputStates.Select(p => p.Name));
            return true;
        }
        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                foreach (var item in SuckOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.SuckOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in SuckInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.SuckInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in StopSuckOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.StopSuckOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in StopSuckInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.StopSuckInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in BlowOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.BlowOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }

                foreach (var item in BlowInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.BlowInputs.Add((input, item.State));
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

        public override bool Initialize()
        {
            this.InitialParams();
            this.HardWaresAndParams.Params.Add(IsCheckSuck);
            this.HardWaresAndParams.Params.Add(IsCheckStopSuck);
            this.HardWaresAndParams.Params.Add(IsCheckBlow);

            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(SuckOutputs.Select(s => s.Item1));
            deviceComponents.AddRange(StopSuckOutputs.Select(s => s.Item1));
            deviceComponents.AddRange(BlowOutputs.Select(s => s.Item1));
            deviceComponents.AddRange(SuckInputs.Select(s => s.Item1));
            deviceComponents.AddRange(StopSuckInputs.Select(s => s.Item1));
            deviceComponents.AddRange(BlowInputs.Select(s => s.Item1));
            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);
            return true;
        }
        public virtual bool Suck()
        {
            bool rtn = false;
            WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}真空吸开始...");
            rtn = SetOutPutsWaitInputs(this.SuckOutputs, this.SuckInputs, IsCheckSuck.Value, this.OvereTime);
            if (this.StateType == Core.StateType.Timeout)
                this.Parent.AddError($"{rtn}{this.DisplayName}真空吸出超时，请检查真空信号！");
            else
                this.Parent.AddInfo($"{rtn}{this.DisplayName}真空吸完成。");
            return rtn;
        }

        public virtual bool IsSucked(out bool isSuck)
        {
            bool rtn = false;
            bool isOK2 = false;
            rtn = this.CheckInputStateAll(this.SuckInputs, out isSuck) && this.CheckOutputStateAll(this.SuckOutputs, out isOK2);
            isSuck &= isOK2;
            return rtn;
        }

        public  virtual bool StopSuck()
        {
            bool rtn = false;
            WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;
            this.Parent.AddInfo($"{this.DisplayName}真空吸停止开始...");
            rtn = SetOutPutsWaitInputs(this.StopSuckOutputs, this.StopSuckInputs, IsCheckStopSuck.Value, this.OvereTime);
            if (this.StateType == Core.StateType.Timeout)
                this.Parent.AddError($"{rtn}{this.DisplayName}真空吸出停止超时，请检查真空信号！");
            else
                this.Parent.AddInfo($"{rtn}{this.DisplayName}真空吸停止完成。");
            return rtn;
        }

        public virtual bool Blow(bool isStop, bool value)
        {
            bool rtn = false;
            WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;
            string str = value ? "开" : "关";
            this.Parent.AddInfo($"{this.DisplayName}破真空({str})开始。");
            rtn = SetOutPutsWaitInputs(this.BlowOutputs, this.BlowInputs, IsCheckBlow.Value, this.OvereTime, value);
            if (this.StateType == Core.StateType.Timeout)
                this.Parent.AddError($"{rtn}{this.DisplayName}破真空({str})超时，请检查真空信号！");
            else
                this.Parent.AddInfo($"{rtn}{this.DisplayName}破真空({str})完成。");
            return rtn;
        }

        public virtual bool SuckAction()
        {
            bool rtn = true;
            rtn &= this.Blow(false, false);
            rtn &= this.Suck();
            return rtn;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blowTime">ms毫秒</param>
        /// <returns></returns>
        public virtual bool BlowAction(int blowTime = 100)
        {
            bool rtn = true;
            rtn = this.IsSucked(out bool isSuck);
            if (!isSuck) return true;
            if (rtn) rtn &= this.StopSuck();
            if (rtn) rtn &= this.Blow(true, true);
            Thread.Sleep(blowTime);
            if (rtn) rtn &= this.Blow(true, false);
            return rtn;
        }
    }

    public class IONameAndState
    {
        [ReadOnly(true)]
        [DisplayName("名称")]
        public string Name { get; set; }

        [DisplayName("状态")]
        public bool State { get; set; }
    }

    public class AnalogIONameAndState
    {
        public string Name { get; set; }
        public double State { get; set; }
    }

    public class SuckerModuleParam : ModuleParam
    {
        public SuckerModuleParam(IModule module) : base(module)
        {
        }
        public List<IONameAndState> IOStates { get; set; } = new List<IONameAndState>();
    }
}