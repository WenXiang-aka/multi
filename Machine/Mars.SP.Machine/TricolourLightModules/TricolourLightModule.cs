/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  TricolourLightModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/8 13:59:16
 * 更新时间 :  2025/9/8 13:59:16
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class TricolourLightModule : HardwareModuleWithOutputTwinkle
    {
        public string RedLightOutputName { get; set; }
        public string YellowLightOutputName { get; set; }
        public string GreenLightOutputName { get; set; }
        public string BuzzerOutputName { get; set; }

        private DigitalOutputBase _redLightOutput;
        private DigitalOutputBase _yellowLightOutput;
        private DigitalOutputBase _greenLightOutput;
        private DigitalOutputBase _buzzerOutput;


        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new TricolourLightModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public string MotionCardName { get; set; } = "MotionCard0";
        protected MotionCardBase _motionCard;
        public override bool IniHardware()
        {
            IDevice device = DevicesManager.Instance.Devices.FirstOrDefault(d => d.Name == MotionCardName);
            _motionCard = device as MotionCardBase;
            if (_motionCard != null)
            {
                this._greenLightOutput = _motionCard.deviceParam.DigitOutputs.FirstOrDefault(d => d.Name == this.GreenLightOutputName) as DigitalOutputBase;
                this._yellowLightOutput = _motionCard.deviceParam.DigitOutputs.FirstOrDefault(d => d.Name == this.YellowLightOutputName) as DigitalOutputBase;
                this._redLightOutput = _motionCard.deviceParam.DigitOutputs.FirstOrDefault(d => d.Name == this.RedLightOutputName) as DigitalOutputBase;
                this._buzzerOutput = _motionCard.deviceParam.DigitOutputs.FirstOrDefault(d => d.Name == this.BuzzerOutputName) as DigitalOutputBase;
            }

            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            return true;
        }

        public virtual bool SetLight(LightType lightType, bool isOn)
        {

            switch (lightType)
            {
                case LightType.green:
                    this._greenLightOutput?.SetOutput(isOn);
                    break;
                case LightType.yellow:
                    this._yellowLightOutput?.SetOutput(isOn);
                    break;
                case LightType.red:
                    this._redLightOutput?.SetOutput(isOn);
                    break;
                case LightType.buzzer:
                    this._buzzerOutput?.SetOutput(isOn);
                    break;
                default:
                    break;
            }

            return true;
        }

        public void GreenLightTwinkle(bool isEnble)
        {
            OutTwinkleControl(isEnble, this._greenLightOutput);
        }

        public void YellowLightTwinkle(bool isEnble)
        {
            OutTwinkleControl(isEnble, this._yellowLightOutput);
        }

        public void RedLightTwinkle(bool isEnble)
        {
            OutTwinkleControl(isEnble, this._redLightOutput);
        }

        public void BuzzerTwinkle(bool isEnble)
        {
            OutTwinkleControl(isEnble, this._buzzerOutput);
        }

        private bool _isWarning = false;
        public void Warning(bool isEnble)
        {
            this.SetAllLightAndBuzzerOff();

            YellowLightTwinkle(isEnble);
            BuzzerTwinkle(isEnble);
        }

        public void Error(bool isEnble)
        {
            this.SetAllLightAndBuzzerOff();

            RedLightTwinkle(isEnble);
            BuzzerTwinkle(isEnble);
        }

        public void NomalRunning(bool isEnble)
        {
            this.SetAllLightAndBuzzerOff();

            this.SetLight(LightType.green, isEnble);
        }

        bool isAwait = false;
        public void Await(bool isEnble)
        {
            this.SetAllLightAndBuzzerOff();

            this.SetLight(LightType.yellow, isEnble);
        }

        protected virtual void SetAllLightAndBuzzerOff()
        {
            this.ClearOutputTwinkle();
            this._greenLightOutput?.SetOutput(false);
            this._yellowLightOutput?.SetOutput(false);
            this._redLightOutput?.SetOutput(false);
            this._buzzerOutput?.SetOutput(false);
        }
    }

    public enum LightType
    {
        green, yellow, red, blue, buzzer
    }
}