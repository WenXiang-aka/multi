/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IIO
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:54:18
 * 更新时间 :  2025/6/16 9:54:18
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public interface IIO : IDeviceComponent
    {
        uint CardNo { get; set; }
        uint StationNo { get; set; }
        uint Index { get; set; }
        EIOType IOType { get; set; }

    }

    public interface IDigitInput : IIO
    {
        bool Value { get; set; }
        bool GetInput(out bool value);
    }

    public interface IDigitOutput : IIO
    {
        EDigitalOutputType OutputType { get; set; }
        bool DefultValue { get; set; }
        bool Value { get; set; }
        bool GetOutput(out bool value);
        bool SetOutput(bool value);
    }

    public interface IAnalogInput : IIO
    {
        double Value { get; set; }
        double ResutionK { get; set; }
        double ResutionB { get; set; }
        bool GetInput(out double value);
        bool GetCardInput(out double value);
    }

    public interface IAnalogOutput : IIO
    {
        double DefultValue { get; set; }
        double ResutionK { get; set; }
        double ResutionB { get; set; }
        double Value { get; set; }
        bool GetOutput(out double value);
        bool SetOutput(double value);
        bool GetCardOutput(out double value);
        bool SetCardOutput(double value);
    }

    public enum EDigitalOutputType
    {
        Common = 0,
        Cylinder = 1,
        Vacuum = 2,
        Light = 3,
        Button = 4
    }

    public enum EIOType
    {
        Local = 0,
        ECAT = 1,
    }

}