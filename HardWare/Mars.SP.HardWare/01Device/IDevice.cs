using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public interface IDevice : IInfo
    {
        string BrandName { get; }
        string ModuleName { get; set; }
        DevicesManager Parent { get; set; }
        Bitmap Icon { get; }
        string ErrInfo { get; set; }
        List<string> ErrInfoList { get; set; }
        bool IsSelected { get; set; }
        Type TypeofDevice { get; }
        EDeviceType DeviceType { get; }
        IDeviceParam DeviceParam { get; }
        EDeviceState DeviceState { get; set; }
        ConfigUIBase ParmConfigControl { get; }
        DemoUIBase DemoControl { get; }
        List<List<IDeviceComponent>> DeviceComponents { get; set; }
        bool Create();
        bool Initialize();
        bool SetDefultParam(IDeviceParam defultParm);
        bool SetParam(IDeviceParam parm);
        bool SetParam(string parm);
        bool Close();

        /// <summary>
        /// 任务暂停或停止时，硬件响应停止信号，轴停止、其他设备响应停止动作
        /// </summary>
        bool Stop();

        /// <summary>
        /// 重置停止信号
        /// </summary>
        bool Reset();

        /// <summary>
        /// 暂停
        /// </summary>
        bool Pause();

        /// <summary>
        /// 恢复暂停
        /// </summary>
        bool Resume();

        bool Save(XmlTextWriter writer);
        bool Load(XmlNode note);
    }

    public interface IDeviceParam
    {
        bool Write(XmlTextWriter writer);
        bool Read(XmlNode node);
    }

    public abstract class DeviceParamBase : NotifyPropertyChanged, IDeviceParam
    {
        public const double ErrResult = -999999.999;

        public virtual bool Read(XmlNode node)
        {
            bool rtn = false;
            if (node == null) return rtn;

            // 1. 从 XmlNode 创建 XmlReader
            SerializeHelper.Read(node,this);

            return rtn;
        }

        public virtual bool Write(XmlTextWriter writer)
        {
            if (writer == null) return false;

            SerializeHelper.Write(writer, this);

            return true;
        }
    }


    public enum EDeviceState
    {
        Normal = 0,
        Busy = 1,
        Error = 2,
        Initialized = 3,
        Closed = 4,
        Stop = 5,
        Pause = 6,
        Initializing = 7,
    }

    public enum EDeviceType
    {
        MotionCard = 0,
        IOCard = 1,
        Camera = 2,
        LineLaser = 3,
        PointLaser = 4,
        Light = 5,
        SerialPortDevice = 6,
        TCPPortDevice = 7,
        CombinationDecive = 10,
        Modbus,
        Secs,
        RobotArm,
        ServoGripperCard,
    }
}
