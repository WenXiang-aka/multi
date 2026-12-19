/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IIOCard
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:55:06
 * 更新时间 :  2025/6/16 9:55:06
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mars.SP.HardWare
{
    public interface IIOCard
    {
        bool GetInput(int startIndex, int lenght, out double[] values);
        bool GetOutput(int startIndex, int lenght, out double[] values);
        bool SetOutput(int startIndex, int lenght, double[] values);

        bool GetInput(int startIndex, int lenght, out bool[] values);
        bool GetOutput(int startIndex, int lenght, out bool[] values);
        bool SetOutput(int startIndex, int lenght, bool[] values);
    }

    public class IOCardParam : IDeviceParam
    {
        public IOCardParam(IOCardBase motionCardBase)
        {
            this._cardBase = motionCardBase;
        }
        private IOCardBase _cardBase;

        public uint CardNo { get; set; }
        public string ErrorInfo { get; set; }
        public string Port { get; set; } = string.Empty;
        public IDigitInput CurrentDigitInput { get; set; }
        public IDigitOutput CurrentDigitOutput { get; set; }
        public IAnalogInput CurrentAnalogInput { get; set; }
        public IAnalogOutput CurrentAnalogOutput { get; set; }
        public List<IDigitInput> DigitInputs { get; set; } = new List<IDigitInput>();
        public List<IDigitOutput> DigitOutputs { get; set; } = new List<IDigitOutput>();
        public List<IAnalogInput> AnalogInputs { get; set; } = new List<IAnalogInput>();
        public List<IAnalogOutput> AnalogOutputs { get; set; } = new List<IAnalogOutput>();

        private void SplitDeviceComponents()
        {
            this._cardBase.DeviceComponents.ForEach(dcs =>
            {
                dcs.ForEach(dc =>
                {
                    IDigitInput digitInput = dc as IDigitInput;
                    if (digitInput != null) this.DigitInputs.Add(digitInput);
                    IDigitOutput digitOutput = dc as IDigitOutput;
                    if (digitOutput != null) this.DigitOutputs.Add(digitOutput);
                    IAnalogInput analogInput = dc as IAnalogInput;
                    if (analogInput != null) this.AnalogInputs.Add(analogInput);
                    IAnalogOutput analogOutput = dc as IAnalogOutput;
                    if (analogOutput != null) this.AnalogOutputs.Add(analogOutput);
                });
            });
        }

        public bool Read(XmlNode note)
        {
            bool rtn = true;
            try
            {
                if (note != null)
                {
                    if (note.Attributes["CardNo"] != null) this.CardNo = uint.TryParse(note.Attributes["CardNo"].Value, out uint cardNo) ? cardNo : 0;
                    if (note.Attributes["Port"] != null) this.Port = note.Attributes["Port"].Value;
                }

                this.SplitDeviceComponents();
            }
            catch (Exception ex)
            {
                rtn = false;
            }

            return rtn;
        }

        public bool Write(XmlTextWriter writer)
        {
            bool rtn = true;
            try
            {
                writer.WriteAttributeString("CardNo", this.CardNo.ToString());
                writer.WriteAttributeString("Port", this.Port);
            }
            catch (Exception)
            {
                rtn = false;
            }

            return rtn;
        }
    }
}