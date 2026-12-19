/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  ConveyModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:14:58
 * 更新时间 :  2025/8/12 19:14:58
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
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class ConveyModule : HardwareModuleBase
    {
        public ConveyModule()
        {
            //this.DemoUIBase = new ConveyModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ConveyModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public MotionCardBase MotionCard;
        [Persistence]
        public string AxisYName { get; set; } = "上料升降轴";
        [Persistence]
        public string MotionCardName { get; set; } = "MotionCard0";
        [Persistence]

        public IONameAndState SlowInputName { get; set; }
        public IONameAndState StopInputName { get; set; }
        public List<IONameAndState> HaveTrayStates = new List<IONameAndState>();
        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> HaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        [XmlIgnore]
        public (DigitalInputBase, bool) SlowInputAndState { get; set; }
        [XmlIgnore]
        private (DigitalInputBase, bool) StopInputAndState { get; set; }

        public ParamDataItenNum SlowVelRateParam { get; set; } = new ParamDataItenNum { Label = "减速比", Value = 0.2, DecimalPlaces = 2 };
        public ParamDataItenNum WaitParam { get; set; } = new ParamDataItenNum { Label = "到位等待时间（s）", Value = 1, DecimalPlaces = 2 };
        public ParamDataItenNum OverTimeParam { get; set; } = new ParamDataItenNum { Label = "运动超时时间（s）", Value = 20, DecimalPlaces = 2 };
        public ParamDataItenNum VelParam { get; set; } = new ParamDataItenNum { Label = "速度", Value = 10, DecimalPlaces = 1 };
        private double _vel => VelParam.Value;
        public ParamDataItenNum AccTimeParam { get; set; } = new ParamDataItenNum { Label = "加速时间", Value = 0.1, DecimalPlaces = 3 };
        private double _accTime => AccTimeParam.Value;
        private double _acc => this._vel / _accTime;

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(this.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(this.AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(this.SlowInputName.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(this.StopInputName.Name);

            this.HardWaresAndParams.Params.Add(VelParam);
            this.HardWaresAndParams.Params.Add(AccTimeParam);
            this.HardWaresAndParams.Params.Add(WaitParam);
            this.HardWaresAndParams.Params.Add(SlowVelRateParam);
            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = true;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);

                if (AxisY == null)
                    throw new Exception("One or more axes are not found in the motion card.");
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

                if (deviceComponents.FirstOrDefault(m => m.Name == this.SlowInputName.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.SlowInputAndState = (input, this.SlowInputName.State);
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == this.StopInputName.Name && m is DigitalInputBase) is DigitalInputBase input1)
                {
                    this.StopInputAndState = (input1, this.StopInputName.State);
                }

                foreach (var item in HaveTrayStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input2)
                    {
                        this.HaveTrayInputs.Add((input2, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }
            }

            return rtn;
        }

        public override bool Initialize()
        {
            this.InitialParams();

            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.Add(AxisY);
            deviceComponents.Add(this.SlowInputAndState.Item1);
            deviceComponents.Add(this.StopInputAndState.Item1);
            deviceComponents.AddRange(HaveTrayInputs.Select(s => s.Item1));

            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);

            this.HardWaresAndParams.Params.Add(VelParam);
            this.HardWaresAndParams.Params.Add(AccTimeParam);
            this.HardWaresAndParams.Params.Add(WaitParam);
            this.HardWaresAndParams.Params.Add(OverTimeParam);
            this.HardWaresAndParams.Params.Add(SlowVelRateParam);
            return true;
        }

        public bool IsHaveTray(out bool isHaveTray)
        {
           return this.CheckInputStateAny(HaveTrayInputs, out isHaveTray);
        }

        public bool ConveyMove()
        {
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;
            return this.AxisY.Jog(this._vel, this._acc);
        }

        public bool ConveyStop()
        {
            bool rtn = false;
            rtn = this.AxisY.Stop();
            this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带线停止！");
            return rtn;
        }

        public bool ConveySlow()
        {
            bool rtn = false;
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;
            rtn = this.AxisY.UpdateMovingSpeed(this._vel * this.SlowVelRateParam.Value, this._acc * this.SlowVelRateParam.Value, EMoveMode.Jog);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带开始减速...");
            return rtn;
        }


        public bool ConveyMoveSlowStop()
        {
            bool rtn = true;
            this.StateType = StateType.Running;
            this.IsHaveTray(out bool isHaveTray);

            try
            {
                this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带线开始运行...");
                if (this.StopInputAndState.Item1.GetInput(out bool stopInput) && stopInput == this.StopInputAndState.Item2)
                {
                    this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带线停止信号感应产品！");
                    rtn &= this.ConveySlow();

                    if (!this.IsOverTime(() => this.StopInputAndState.Item1.GetInput(out stopInput) && stopInput == this.StopInputAndState.Item2, OverTimeParam.Value))
                    {
                        Thread.Sleep((int)(this.WaitParam.Value * 1000));
                        rtn &= this.ConveyStop();
                    }
                    else
                    {
                        this.Parent.AddError($"{rtn}{this.DisplayName}超时未感应到到位信号{this.StopInputAndState.Item1.Name}，超时时间为：{this.WaitParam.Value}s");
                        rtn = false;
                    }
                        
                }
                else
                {
                    rtn &= ConveyMove();
                    if (!this.IsOverTime(() => this.SlowInputAndState.Item1.GetInput(out bool slowInput) && slowInput == this.SlowInputAndState.Item2, OverTimeParam.Value))
                    {
                        rtn &= this.ConveySlow();
                        if (!this.IsOverTime(() => this.StopInputAndState.Item1.GetInput(out stopInput) && stopInput == this.StopInputAndState.Item2, OverTimeParam.Value))
                        {
                            Thread.Sleep((int)(this.WaitParam.Value * 1000));
                            rtn &= this.ConveyStop();
                        }
                        else
                        {
                            this.Parent.AddError($"{rtn}{this.DisplayName}超时未感应到到位信号{this.StopInputAndState.Item1.Name}，超时时间为：{this.WaitParam.Value}s");
                            rtn = false;
                        }
                    }
                    else
                    {
                        this.Parent.AddError($"{rtn}{this.DisplayName}超时未感应到减速信号{this.SlowInputAndState.Item1.Name}，超时时间为：{this.WaitParam.Value}s");
                        rtn = false;
                    }
                }

                this.Parent.AddInfo($"{rtn}{this.DisplayName}皮带线运行完成。");
                this.StateType = StateType.Completed ;

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.ConveyStop();
            }
          

            StateType = StateType.Completed;
            return rtn;
        }

    }
}