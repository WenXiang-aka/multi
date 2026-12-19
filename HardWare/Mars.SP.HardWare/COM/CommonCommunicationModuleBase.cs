using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public abstract class CommonCommunicationDeviceBase : DeviceBase, ICommonCommunicationModule
    {
        [XmlIgnore]
        public override List<List<IDeviceComponent>> DeviceComponents { get; set; } = new List<List<IDeviceComponent>>();
        public abstract bool ReceiveMsg(EMsgMode msgMode, out string msg, int overTime = 200);
        public abstract event Func<object, EventArgs, string> ReceiveMsgEvent;
        public abstract bool SendMsg(string msg, EMsgMode msgMode);
        public abstract bool SendMsg(byte[] bytes);
        public abstract bool ReceiveMsg(out byte[] bytes, int overTime = 200);
    }
}
