/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IMotionCard
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:58:42
 * 更新时间 :  2025/6/16 9:58:42
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{

    public interface IMotionCard
    {
        IAxis GetAxis(string axisXName);
        List<List<IDeviceComponent>> DeviceComponents { get; set; }
        bool Move(List<AxisBase> axes, List<double> pos, double speed, double acc, EMoveMode mode, bool isWait = true);
        bool GetCurrentRulerPos(List<AxisBase> axes, out List<double> pos);
        bool Jog(List<AxisBase> axes, List<Double> speeds);
        bool Stop(List<AxisBase> axes);
        bool Home(List<AxisBase> axes);
        bool CheckMotionDone(List<AxisBase> axes);
        bool ResetStatus(List<AxisBase> axes);

        bool IniCoord(short coordNo, short dimension, List<AxisBase> axes, double Maxspeed, double acc);
        bool StartCoord(short coordNo);
        bool StopCoord(short coordNo, bool isClearCoord = true);
        bool Line(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accss, List<double> blendRatio);
        bool Circle(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accss, List<double> blendRatio);
        bool Line(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio);
        bool Circle(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio);
        bool CheckCoordMoveDone(short coordNo);
        bool SetPosCompareParam(PosCompareParam posCompareParam);
        bool PosCompareStart(short comPort);
        bool PosCompareStop(short comPort);
        bool CheckPosCompareDone(short comPort, int number);
        bool CompareManualOutput(PosCompareParam posCompareParam);
        bool SetSingleAxisCompareData(short comPort, AxisBase axis, List<double> points, List<double> err);
        bool SetPosCompareData(short comPort, List<AxisBase> axes, List<List<double>> points, List<double> err);
        bool GetRealTrigPos(List<AxisBase> axes, List<List<double>> points);

    }

    public class MotionCardParam :DeviceParamBase
    {
        public MotionCardParam() { }
        public MotionCardParam(MotionCardBase motionCardBase)
        {
            this._cardBase = motionCardBase;
        }
        protected MotionCardBase _cardBase;

        public uint CardNo { get; set; }
        [XmlIgnore]
        public string ErrorInfo { get; set; }
        public string IniFilePath { get; set; } = string.Empty;
        [XmlIgnore]
        public IAxis CurrentAxis { get; set; }
        [XmlIgnore]
        public IDigitInput CurrentDigitInput { get; set; }
        [XmlIgnore]
        public IDigitOutput CurrentDigitOutput { get; set; }
        [XmlIgnore]
        public List<IAxis> Axes { get; set; } = new List<IAxis>();
        [XmlIgnore]
        public List<IDigitInput> DigitInputs { get; set; } = new List<IDigitInput>();
        [XmlIgnore]
        public List<IDigitOutput> DigitOutputs { get; set; } = new List<IDigitOutput>();
        [XmlIgnore]
        public List<IAnalogInput> AnalogInputs { get; set; } = new List<IAnalogInput>();
        [XmlIgnore]
        public List<IAnalogOutput> AnalogOutputs { get; set; } = new List<IAnalogOutput>();

        public const double ErrPos = -99999.999;

        public const double ErrPosMax = 99999.999;
        public const string ParamPath = "Configurations\\HardWare\\MotionCard";
        public const double TinyNo = 0.0000001;

        public PosCompareParam PosCompareParam { get; set; } = new PosCompareParam();
        protected void SplitDeviceComponents()
        {
            this._cardBase.DeviceComponents.ForEach(dcs =>
            {
                dcs.ForEach(dc =>
                {
                    IAxis axis = dc as IAxis;
                    if (axis != null) this.Axes.Add(axis);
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

        public void ClearDeviceComponents()
        {
            this.Axes.Clear();
            this.DigitInputs.Clear();
            this.DigitOutputs.Clear();
            this.AnalogInputs.Clear();
            this.AnalogOutputs.Clear();
        }


        public override bool Read(XmlNode note)
        {
            bool rtn = true;
            try
            {
                if (note != null)
                {
                    if (note.Attributes["CardNo"] != null) this.CardNo = uint.TryParse(note.Attributes["CardNo"].Value, out uint cardNo) ? cardNo : 0;
                    if (note.Attributes["IniFilePath"] != null) this.IniFilePath = note.Attributes["IniFilePath"].Value;
                }

                this.SplitDeviceComponents();
            }
            catch (Exception ex)
            {
                rtn = false;
            }

            return rtn;
        }

        public override bool Write(XmlTextWriter writer)
        {
            bool rtn = true;
            try
            {
                writer.WriteAttributeString("CardNo", this.CardNo.ToString());
                writer.WriteAttributeString("IniFilePath", this.IniFilePath);
            }
            catch (Exception)
            {
                rtn = false;
            }

            return rtn;
        }
    }



    public class PosCompareParam
    {
        public short CompPortNo = 0;
        public short CompDimension = 1;
        public short CompSrc = 0;
        public short CompType = 1;
        public short CompCtrlMode = 1;
        public short CompStLevel = 0;
        public short CompOutputType = 0;
        public short CompPulseWidth = 100;
        public short CompPosType = 1;

        //汇川参数
        // CompPortNo 比较端口输出号:0~3 对应1维比较的设置，4、5 对应的是多维比较的设置比较的维数:1 表示1维比较 N表示多维比较。参数范围:1~3
        // CompSrc 比较的数据源(0~5 号计数输入源)
        // CompType 内部计数还是编码器计数 0:内部计数 1:编码器(仅端子板轴有效)

        // CompCtrlMode 输出控制模式:0 手动输出1比较输出
        // CompStLevel 电平输出是否取反(0 不取反 1 取反)
        // CompOutputType 比较输出的类型:0输出脉冲1输出电平输出
        // CompPulseWidth  脉冲的宽度:us(仅在输出类型为脉冲式有效)
        // CompPosType位置数据类型，0相对位置类型 1:绝对位置类型
    }


}