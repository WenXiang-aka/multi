using Secs4Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;
using System.Xml;

namespace Mars.SP.HardWare
{
    public interface IMHSMS
    {
        event Func<PrimaryMessageWrapper, bool> HandleMessageEvent;
        Task<SecsMessage> SendAsync(SecsMessage message); 
        Task<bool> TryReplyAsync(PrimaryMessageWrapper primaryMessageWrapper, SecsMessage? replyMessage = null);

        public event EventHandler<ConnectionState>? ConnectionChanged;
    }

    public class SecsParam : ConmonCommunicationParam
    {
        public SecsParam(MHSMSBase mHSMSBase) { }

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("IP地址")]
        public string IP { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public int SocketReceiveBufferSize = 65535;

        [PropertyOrder(4)]
        [Category("通讯参数")]
        [DisplayName("设备站号")]
        public ushort DeviceID { get; set; } = 1;
        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["IP"] != null) this.IP = node.Attributes["IP"].Value;
            if (node.Attributes["IsActive"] != null) this.IsActive = bool.TryParse(node.Attributes["IsActive"].Value, out bool isClient) ? isClient : true;
            if (node.Attributes["SocketReceiveBufferSize"] != null) this.SocketReceiveBufferSize = int.TryParse(node.Attributes["SocketReceiveBufferSize"].Value, out int value) ? value : 65535;
            if (node.Attributes["DeviceID"] != null) this.DeviceID = ushort.TryParse(node.Attributes["DeviceID"].Value, out ushort value) ? value : (ushort)1;
            return true;
        }

        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("IP", this.IP.ToString());
            writer.WriteAttributeString("IsActive", this.IsActive.ToString());
            writer.WriteAttributeString("SocketReceiveBufferSize", this.SocketReceiveBufferSize.ToString());
            writer.WriteAttributeString("DeviceID", this.DeviceID.ToString());
            return true;
        }
    }

  
}
