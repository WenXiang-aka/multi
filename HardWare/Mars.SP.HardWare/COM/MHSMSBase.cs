using Mars.SP.Common;
using Secs4Net;
using Secs4Net.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class MHSMSBase : DeviceBase, IMHSMS
    {
        public override EDeviceType DeviceType => EDeviceType.Secs;

        public override ConfigUIBase ParmConfigControl => throw new NotImplementedException();

        public override DemoUIBase DemoControl => throw new NotImplementedException();

        public SecsParam SecsParam;

        public abstract event Func<PrimaryMessageWrapper, bool> HandleMessageEvent;
        public abstract event EventHandler<ConnectionState> ConnectionChanged;

        public override IDeviceParam DeviceParam { get => SecsParam; set => SecsParam= (SecsParam)value; }

        public override System.Drawing.Bitmap Icon => throw new NotImplementedException();

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.SECS);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.SECS);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.SECS, logType);
        }

        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }
    
        public abstract Task<SecsMessage> SendAsync(SecsMessage message);
        public abstract Task<bool> TryReplyAsync(PrimaryMessageWrapper primaryMessageWrapper, SecsMessage replyMessage = null);
    }

    public sealed class SecsMessageList : ObservableCollection<SecsMessage>
    {
        public SecsMessageList(string jsonFile) : base(File.OpenRead(jsonFile).ToSecsMessages()) { }

        public SecsMessage this[byte s, byte f, string name] => this[s, f].FirstOrDefault(m => m.Name == name);

        public IEnumerable<SecsMessage> this[byte s, byte f] => this.Where(m => m.S == s && m.F == f);

        public SecsMessage this[string name] => this.FirstOrDefault(m => m.Name == name);
    }
}
