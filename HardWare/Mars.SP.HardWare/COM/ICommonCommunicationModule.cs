using Mars.SP.HardWare.COM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;
using System.Xml;

namespace Mars.SP.HardWare
{
    public interface ICommonCommunicationModule
    {
        event Func<object, EventArgs, string> ReceiveMsgEvent;
        bool SendMsg(string msg, EMsgMode msgMode);
        bool SendMsg(byte[] bytes);
        bool ReceiveMsg(EMsgMode msgMode, out string msg, int overTime = 200);
        bool ReceiveMsg(out byte[] bytes, int overTime = 200);
    }

    public interface ISerialPortDevice : ICommonCommunicationModule
    {
    }

    public interface ITCPPortDevice : ICommonCommunicationModule
    {

    }

    public enum EMsgMode
    {
        Str = 0,
        Hex = 1,
        ASC = 2,
        UTF8 = 3,
    }

    public enum ECommunicationState
    {
        Ini = 0,
        Connecting = 1,
        Connected = 2,
        Fail = 3,
    }

    public abstract class ConmonCommunicationParam : IDeviceParam
    {
        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("端口")]
        public virtual string Port { get; set; } = string.Empty;
        public uint ConnectTimes { get; set; }
        public bool IsAutoReConnect { get; set; }

        [Browsable(false)]
        public ECommunicationState ECommunicationState { get; set; }

        public virtual bool Read(XmlNode node)
        {
            if (node != null)
            {
                if (node.Attributes["Port"] != null) this.Port = node.Attributes["Port"].Value;
                if (node.Attributes["ConnectTimes"] != null) this.ConnectTimes = uint.TryParse(node.Attributes["ConnectTimes"].Value, out uint connectTimes) ? connectTimes : 1;
                if (node.Attributes["IsAutoReConnect"] != null) this.IsAutoReConnect = bool.TryParse(node.Attributes["IsAutoReConnect"].Value, out bool isAutoReConnect) ? isAutoReConnect : false;
                if (node.Attributes["ECommunicationState"] != null) this.ECommunicationState = (ECommunicationState)((int.TryParse(node.Attributes["ECommunicationState"].Value, out int parity)) ? parity : 0);
            }

            return true;
        }
        public virtual bool Write(XmlTextWriter writer)
        {
            writer.WriteAttributeString("Port", this.Port);
            writer.WriteAttributeString("ConnectTimes", this.ConnectTimes.ToString());
            writer.WriteAttributeString("IsAutoReConnect", this.IsAutoReConnect.ToString());
            writer.WriteAttributeString("ECommunicationState", ((int)this.ECommunicationState).ToString());
            return true;
        }
    }

    public class SerialPortParam : ConmonCommunicationParam
    {
        public SerialPortParam() { }
        public SerialPortParam(CommonCommunicationDeviceBase commonCommunicationModule)
        {
        }

        public SerialPortParam(NModbusBase commonCommunicationModule)
        {
        }


        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("COM口")]
        public override string Port { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;
        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["BaudRate"] != null) this.BaudRate = int.TryParse(node.Attributes["BaudRate"].Value, out int baudRate) ? baudRate : 9600;
            if (node.Attributes["Parity"] != null) this.Parity = Parity.TryParse(node.Attributes["Parity"].Value, out int parity) ? (Parity)parity : Parity.None;
            if (node.Attributes["DataBits"] != null) this.DataBits = int.TryParse(node.Attributes["DataBits"].Value, out int dataBits) ? dataBits : 8;
            if (node.Attributes["StopBits"] != null) this.StopBits = StopBits.TryParse(node.Attributes["StopBits"].Value, out int parity) ? (StopBits)parity : StopBits.One;
            return true;
        }

        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("BaudRate", this.BaudRate.ToString());
            writer.WriteAttributeString("Parity", this.Parity.ToString());
            writer.WriteAttributeString("DataBits", this.DataBits.ToString());
            writer.WriteAttributeString("StopBits", this.StopBits.ToString());

            return true;
        }
    }

    public class TCPPortParam : ConmonCommunicationParam
    {
        public TCPPortParam() { }
        public TCPPortParam(NModbusBase tCPPortDeviceBase)
        {

        }

        public TCPPortParam(CommonCommunicationDeviceBase  deviceBase)
        {

        }

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("IP地址")]
        public string IP { get; set; } = string.Empty;
        public bool IsClient { get; set; } = true;
        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("通讯类型")]
        public EProtocolType ProtocolType { get; set; }= EProtocolType.Tcp;
        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["IP"] != null) this.IP = node.Attributes["IP"].Value;
            if (node.Attributes["IsClient"] != null) this.IsClient = bool.TryParse(node.Attributes["IsClient"].Value, out bool isClient) ? isClient : true;
            if (node.Attributes["ProtocolType"] != null) this.ProtocolType = Enum.TryParse(node.Attributes["ProtocolType"].Value, out EProtocolType value) ? value : EProtocolType.Tcp;
            return true;
        }

        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("IP", this.IP.ToString());
            writer.WriteAttributeString("IsClient", this.IsClient.ToString());
            writer.WriteAttributeString("ProtocolType", this.ProtocolType.ToString());
            return true;
        }
    }

    public enum EProtocolType
    {
        Tcp = 0,
        Udp = 1,
    }
}
