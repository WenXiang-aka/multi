/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  ProductSupplyControlModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/29 14:48:57
 * 更新时间 :  2025/8/29 14:48:57
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using Timer = System.Timers.Timer;

namespace Mars.SP.Machine
{
    public class ProductSupplyControlModule : HardwareModuleWithOutputTwinkle
    {
     
        public ProductSupplyControlModule() { }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ProductSupplyControlModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        public event Action NGTrayChangeEvent;
        public event Action OKTrayChangeEvent;

        public IONameAndState OKProductSupplyAskInputStates = new IONameAndState();
        public IONameAndState OKProductSupplyAffirmInputStates = new IONameAndState();
        public IONameAndState NGProductSupplyAskInputStates = new IONameAndState();
        public IONameAndState NGProductSupplyAffirmInputStates = new IONameAndState();
        private DigitalInputBase OKProductSupplyAskDigitalInput;
        private DigitalInputBase OKProductSupplyAffirmDigitalInput;
        private DigitalInputBase NGProductSupplyAskDigitalInput;
        private DigitalInputBase NGProductSupplyAffirmDigitalInput;

        public IONameAndState OKProductSupplyAskOutputStates = new IONameAndState();
        public IONameAndState OKProductSupplyAffirmOutputStates = new IONameAndState();
        public IONameAndState NGProductSupplyAskOutputStates = new IONameAndState();
        public IONameAndState NGProductSupplyAffirmOutputStates = new IONameAndState();
        private DigitalOutputBase OKProductSupplyAskDigitalOutput;
        private DigitalOutputBase OKProductSupplyAffirmDigitalOutput;
        private DigitalOutputBase NGProductSupplyAskDigitalOutput;
        private DigitalOutputBase NGProductSupplyAffirmDigitalOutput;

        [XmlIgnore]
        public bool IsOKProductSupplyAsk = false;
        [XmlIgnore]
        public bool IsOKProductSupplyAffirm = false;
        [XmlIgnore]
        public bool IsNGProductSupplyAsk = false;
        [XmlIgnore]
        public bool IsNGProductSupplyAffirm = false;

        private bool _isStartCheckInputState;

        private System.Timers.Timer _timer = new System.Timers.Timer();
        public void StartCheckInputState()
        {
            if (!_isStartCheckInputState)
            {
                this.Parent.AddInfo($"{this.DisplayName}StartCheckInputState开始....");
                _isStartCheckInputState = true;
                this._timer = new Timer();
                this._timer.Interval = 200;
                this._timer.Elapsed += Timer_Elapsed;
                this._timer.Start();
            }
            else
            {
                this.Parent.AddInfo($"{this.DisplayName}StartCheckInputState已开始。");
            }
        }

        public void StopCheckInputState()
        {
            this.Parent?.AddInfo($"{this.DisplayName}StopCheckInputState停止！");
            this._timer?.Close();
            _isStartCheckInputState = false;
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (this.StateType == Core.StateType.Stoped) 
                StopCheckInputState();
            if (NGProductSupplyAskDigitalInput.GetInput(out bool value))
            {
                if (this.IsNGProductSupplyAsk == false && value == true)
                {
                    this.NGTrayChangeEvent?.Invoke();
                }

                this.IsNGProductSupplyAsk = value;
            }
               
            if (NGProductSupplyAffirmDigitalInput.GetInput(out bool value1))
                this.IsNGProductSupplyAffirm = value1;

            if (OKProductSupplyAskDigitalInput.GetInput(out bool value2))
            {
                if (this.IsOKProductSupplyAsk == false && value == true)
                {
                    this.OKTrayChangeEvent?.Invoke();
                }

                this.IsOKProductSupplyAsk = value2;
            }
                
            if (OKProductSupplyAffirmDigitalInput.GetInput(out bool value3))
                this.IsOKProductSupplyAffirm = value3;
        }

        public override bool Create()
        {
            this.HardWaresAndParams.DeviceComponentsNameList.Clear();
            this.HardWaresAndParams.DeviceComponentsNameList.Add(OKProductSupplyAskInputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(OKProductSupplyAffirmInputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(NGProductSupplyAskInputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(NGProductSupplyAffirmInputStates.Name);

            this.HardWaresAndParams.DeviceComponentsNameList.Add(OKProductSupplyAskOutputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(OKProductSupplyAffirmOutputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(NGProductSupplyAskOutputStates.Name);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(NGProductSupplyAffirmOutputStates.Name);
            return true;
        }
   
        public override bool IniHardware()
        {
            bool result = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();


                if (deviceComponents.FirstOrDefault(m => m.Name == OKProductSupplyAskInputStates.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    OKProductSupplyAskDigitalInput = input;
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == OKProductSupplyAffirmInputStates.Name && m is DigitalInputBase) is DigitalInputBase input1)
                {
                    OKProductSupplyAffirmDigitalInput = input1;
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == NGProductSupplyAskInputStates.Name && m is DigitalInputBase) is DigitalInputBase input2)
                {
                    NGProductSupplyAskDigitalInput = input2;
                }
                if (deviceComponents.FirstOrDefault(m => m.Name == NGProductSupplyAffirmInputStates.Name && m is DigitalInputBase) is DigitalInputBase input3)
                {
                    NGProductSupplyAffirmDigitalInput = input3;
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == OKProductSupplyAskOutputStates.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                {
                    OKProductSupplyAskDigitalOutput = output;
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == OKProductSupplyAffirmOutputStates.Name && m is DigitalOutputBase) is DigitalOutputBase output1)
                {
                    OKProductSupplyAffirmDigitalOutput = output1;
                }

                if (deviceComponents.FirstOrDefault(m => m.Name == NGProductSupplyAskOutputStates.Name && m is DigitalOutputBase) is DigitalOutputBase output2)
                {
                    NGProductSupplyAskDigitalOutput = output2;
                }
                if (deviceComponents.FirstOrDefault(m => m.Name == NGProductSupplyAffirmOutputStates.Name && m is DigitalOutputBase) is DigitalOutputBase output3)
                {
                    NGProductSupplyAffirmDigitalOutput = output3;
                }

   


            }
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();

            this.HardWaresAndParams.DeviceComponents.Add(OKProductSupplyAskDigitalInput);
            this.HardWaresAndParams.DeviceComponents.Add(OKProductSupplyAffirmDigitalInput);
            this.HardWaresAndParams.DeviceComponents.Add(NGProductSupplyAskDigitalInput);
            this.HardWaresAndParams.DeviceComponents.Add(NGProductSupplyAffirmDigitalInput);

            this.HardWaresAndParams.DeviceComponents.Add(OKProductSupplyAskDigitalOutput);
            this.HardWaresAndParams.DeviceComponents.Add(OKProductSupplyAffirmDigitalOutput);
            this.HardWaresAndParams.DeviceComponents.Add(NGProductSupplyAskDigitalOutput);
            this.HardWaresAndParams.DeviceComponents.Add(NGProductSupplyAffirmDigitalOutput);
            return true;
        }

        private string GetTwinkelStr(bool isEnble) => isEnble ? "开始闪烁..." : "停止闪烁";
        public void OKProductSupplyAskOutputTwinkle(bool isEnble)
        { 
            this.Parent.AddInfo($"{this.DisplayName}OK补料“请求按钮”灯{GetTwinkelStr(isEnble)}");
            OutTwinkleControl(isEnble, OKProductSupplyAskDigitalOutput);
        }

      

        public void OKProductSupplyAffirmOutputTwinkle(bool isEnble)
        {
            this.Parent.AddInfo($"{this.DisplayName}OK补料“确认按钮”灯{GetTwinkelStr(isEnble)}");
            OutTwinkleControl(isEnble, OKProductSupplyAffirmDigitalOutput);
        }

        public void NGProductSupplyAskOutputTwinkle(bool isEnble)
        {
            this.Parent.AddInfo($"{this.DisplayName}NG补料“请求按钮”灯{GetTwinkelStr(isEnble)}");
            OutTwinkleControl(isEnble, NGProductSupplyAskDigitalOutput);
        }

        public void NGProductSupplyAffirmOutputTwinkle(bool isEnble)
        {
            this.Parent.AddInfo($"{this.DisplayName}NG补料“确认按钮”灯{GetTwinkelStr(isEnble)}");
            OutTwinkleControl(isEnble, NGProductSupplyAffirmDigitalOutput);
        }

        public void OKSupply(Func<bool> func = null)
        {
            this.OKProductSupplyAskOutputTwinkle(true);
            bool isWriteLog = true;
            while (!this.IsOKProductSupplyAsk)
            {
                if (isWriteLog)
                {
                    this.Parent.AddInfo($"{this.DisplayName}等待OK换料“请求按钮”按下，等待中...");
                    isWriteLog = false;
                }

                Thread.Sleep(50);
                if (this.StateType == Core.StateType.Stoped) return;
            }
            this.OKProductSupplyAskOutputTwinkle(false);

            if (func != null && func.Invoke() == false) return;

            this.OKProductSupplyAffirmOutputTwinkle(true);

            isWriteLog = true;
            while (!this.IsOKProductSupplyAffirm)
            {
                if (isWriteLog)
                {
                    this.Parent.AddInfo($"{this.DisplayName}等待OK换料“确认按钮”按下，等待中...");
                    isWriteLog = false;
                }

                Thread.Sleep(50);
                if (this.StateType == Core.StateType.Stoped) return;
            }
            this.OKProductSupplyAffirmOutputTwinkle(false);
        }


        public void NGSupply(Func<bool> func = null)
        {
            bool isWriteLog = true;
            this.NGProductSupplyAskOutputTwinkle(true);
            while (!this.IsNGProductSupplyAsk)
            {
                if (isWriteLog)
                {
                    this.Parent.AddInfo($"{this.DisplayName}等待NG换料“请求按钮”按下，等待中...");
                    isWriteLog = false;
                }

                Thread.Sleep(50);
                if (this.StateType == Core.StateType.Stoped) return;
            }
            this.NGProductSupplyAskOutputTwinkle(false);

            if (func != null && func.Invoke() == false) return;

            this.NGProductSupplyAffirmOutputTwinkle(true);

            isWriteLog = true;
            while (!this.IsNGProductSupplyAffirm)
            {
                if (isWriteLog)
                {
                    this.Parent.AddInfo($"{this.DisplayName}等待NG换料“确认按钮”按下，等待中...");
                    isWriteLog = false;
                }

                Thread.Sleep(50);
                if (this.StateType == Core.StateType.Stoped) return;
            }
            this.NGProductSupplyAffirmOutputTwinkle(false);
        }


        public override void Stop()
        {
            base.Stop();
            this.Dispose();
        }
        public override bool Dispose()
        {
            StopOutputTwinkle();
            StopCheckInputState();
            return base.Dispose();
        }

    }
}