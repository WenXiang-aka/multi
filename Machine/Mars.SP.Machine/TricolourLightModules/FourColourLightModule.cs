using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class FourColourLightModule : TricolourLightModule
    {
        public string BlueLightOutputName { get; set; }
        private DigitalOutputBase _blueLightrOutput;
        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            this._blueLightrOutput = _motionCard.deviceParam.DigitOutputs.FirstOrDefault(d => d.Name == this.BlueLightOutputName) as DigitalOutputBase;
            return rtn;
        }

        public override bool SetLight(LightType lightType, bool isOn)
        {
            switch (lightType)
            {
                case LightType.green:
                case LightType.yellow:
                case LightType.red:
                case LightType.buzzer:
                    base.SetLight(lightType, isOn);
                    break;
                case LightType.blue:
                    this._blueLightrOutput?.SetOutput(isOn);
                    break;
                default:
                    break;
            }

            return true;
        }

        public void BlueLightTwinkle(bool isEnble)
        {
            OutTwinkleControl(isEnble, this._blueLightrOutput);
        }

        public void EAPConnected(bool isEnble)
        { 
            this.SetLight(LightType.blue, isEnble);
        }

        protected override void SetAllLightAndBuzzerOff()
        {
            base.SetAllLightAndBuzzerOff();
            //this._blueLightrOutput?.SetOutput(false);
        }
    }
}
