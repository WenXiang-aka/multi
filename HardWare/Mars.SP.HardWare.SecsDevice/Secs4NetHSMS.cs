using Mars.SP.Common;
using Mars.SP.HardwareView;
using Microsoft.Extensions.Options;
using Secs4Net;
using Secs4Net.Json;
using Secs4Net.Sml;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace Mars.SP.HardWare.SecsDevice
{
    public class Secs4NetHSMS : MHSMSBase
    {
        public Secs4NetHSMS()
        {
            DeviceParam = new SecsParam(this);
            this.Name = "Secs4NetHSMS";
            this.DisplayName = "Secs4NetHSMS设备";
        }

        public Secs4NetHSMS(DevicesManager devicesManager) : this()
        {
        }
        private SecsGem _secsGem;
        private HsmsConnection _connector;
        public ISecsGemLogger _logger;
        private readonly BindingList<PrimaryMessageWrapper> recvBuffer = new BindingList<PrimaryMessageWrapper>();
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private SecsMessageList secsMessageList;

        public override event Func<PrimaryMessageWrapper, bool> HandleMessageEvent;
        public override event EventHandler<ConnectionState> ConnectionChanged;

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new CommomConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new HSMSDemoView(this);
                return this._demoUIBase;
            }
        }

        public override bool Initialize()
        {
            bool rtn = false;
            if (_logger == null) _logger = new SecsLogger(this);
            try
            {
                rtn = InitializeAsync().Result;
            }
            catch (Exception ex)
            {
                rtn = false;
                this.ErrInfo = ex.Message;
            }
            finally
            {
                this.DeviceState = rtn ? DeviceState = EDeviceState.Initializing : EDeviceState.Error;
            }

            return rtn;
        }

        public async Task<bool> InitializeAsync()
        {
            _secsGem?.Dispose();

            if (_connector != null)
            {
                await _connector.DisposeAsync();
            }

            var options = Options.Create(new SecsGemOptions()
            {
                IsActive = (bool)SecsParam.IsActive,
                IpAddress = this.SecsParam.IP,
                Port = int.Parse(this.SecsParam.Port),
                SocketReceiveBufferSize = 65535,
                DeviceId = this.SecsParam.DeviceID,
            });

            _connector = new HsmsConnection(options, _logger);
            _secsGem = new SecsGem(options, _connector, _logger);

            _connector.ConnectionChanged += delegate
            {
                ConnectionChanged?.Invoke(this, _connector.State);
                this.DeviceState = this._connector.State == ConnectionState.Selected ? EDeviceState.Initialized : EDeviceState.Normal;
            };

            _connector.Start(_cancellationTokenSource.Token);

            GetPrimaryMessage();

            //Stopwatch stopwatch = Stopwatch.StartNew();
            //while (_connector.State != ConnectionState.Selected)
            //{
            //    if (stopwatch.Elapsed.TotalSeconds > 30)
            //    {
            //        return false;
            //    }

            //    Thread.Sleep(500);
            //}

            //this.DeviceState = EDeviceState.Initialized;
            return true;
        }

        private async void GetPrimaryMessage()
        {
            try
            {
                var list = _secsGem.GetPrimaryMessageAsync(_cancellationTokenSource.Token);
                await foreach (var primaryMessage in list) // Fixed: Removed extra closing parenthesis
                {
                    recvBuffer.Add(primaryMessage);
                    HandleMessage(primaryMessage);
                }
            }
            catch (OperationCanceledException ex)
            {
                _logger.Error("接收消息任务已取消", ex);
            }
        }

        private void HandleMessage(PrimaryMessageWrapper primaryMessageWrapper)
        {
            //IEnumerable<SecsMessage> replyMsgs = null;
            SecsMessage secsMessage = primaryMessageWrapper.PrimaryMessage;
            HandleMessageEvent?.Invoke(primaryMessageWrapper);
            //switch (secsMessage.S, secsMessage.F)
            //{
            //    case (1, 1):
            //        replyMsg = this.ReplyS1F1();
            //        if (replyMsg != null)
            //            primaryMessageWrapper.TryReplyAsync(replyMsg, _cancellationTokenSource.Token);
            //        break;
            //    case (1, 3):
            //        replyMsg = this.ReplyS1F3();
            //        if (replyMsg != null)
            //            primaryMessageWrapper.TryReplyAsync(replyMsg, _cancellationTokenSource.Token);
            //        break;
            //    case (1, 13):
            //        replyMsg = this.ReplyS1F13();
            //        if (replyMsg != null)
            //            primaryMessageWrapper.TryReplyAsync(replyMsg, _cancellationTokenSource.Token);
            //        break;
            //    case (2, 41):
            //        replyMsg = this.ReplyS2F41();
            //        if (replyMsg != null)
            //            primaryMessageWrapper.TryReplyAsync(replyMsg, _cancellationTokenSource.Token);
            //        break;
            //    case (2, 23):
            //        replyMsg = this.ReplyS2F23();
            //        if (replyMsg != null)
            //            primaryMessageWrapper.TryReplyAsync(replyMsg, _cancellationTokenSource.Token);
            //        break;
            //}
        }

        public override bool Close()
        {
            if (!_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
            }

            if (_connector is not null)
            {
                 _connector.DisposeAsync();
            }

            _secsGem?.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            _secsGem = null;

            recvBuffer.Clear();

            base.Close();

            return true;
        }

        public override Task<SecsMessage> SendAsync(SecsMessage message)
        {
            return _secsGem.SendAsync(message, _cancellationTokenSource.Token); 
        }

        public override Task<bool> TryReplyAsync(PrimaryMessageWrapper primaryMessageWrapper, SecsMessage replyMessage = null)
        {
           return primaryMessageWrapper.TryReplyAsync(replyMessage, _cancellationTokenSource.Token);
        }
    }




    public class SecsLogger : ISecsGemLogger
    {
        private Secs4NetHSMS _secs;
        public SecsLogger(Secs4NetHSMS secs) 
        {
            _secs = secs;
        }
        public void Debug(string msg)
        {
            _secs.AddInfo(msg);
        }

        public void Error(string msg)
        {
            _secs.AddError($"{msg}\n");
        }

        public void Error(string msg, Exception ex)
        {
            Error(msg, null, ex);
        }

        public void Error(string msg, SecsMessage message, Exception ex)
        {
            _secs.AddError($"{msg}\n");
            _secs.AddError($"{message?.ToSml()}\n");
            _secs.AddError(($"{ex}\n"));
        }

        public void Info(string msg)
        {
            _secs.AddInfo(msg);
        }

        public void MessageIn(SecsMessage msg, int id)
        {
            _secs.AddInfo($"<-- [0x{id:X8}] {msg.ToSml()}\n");
        }

        public void MessageOut(SecsMessage msg, int id)
        {
            _secs.AddInfo($"--> [0x{id:X8}] {msg.ToSml()}\n");
        }

        public void Warning(string msg)
        {
            _secs.AddWarning(msg);
        }
    }
}
