using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using Secs4Net;
using Secs4Net.Sml;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using static Secs4Net.Item;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// HSMSDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class HSMSDemoView
    {

        private readonly ISecsGemLogger _logger;
        public ObservableCollection<PrimaryMessageWrapper> RecvBuffer { get; set; } = new ObservableCollection<PrimaryMessageWrapper>();
        private SecsMessageCollectionViewModel secsMessageCollectionViewModel;
        private SecsMessageList secsMessageList;
        private PrimaryMessageWrapper _primaryMessageWrapper;
        public PrimaryMessageWrapper CurrentPrimaryMessageWrapper
        { 
            get { return _primaryMessageWrapper; }
            set { UpdateProperty(ref _primaryMessageWrapper, value); }
        }

        private SecsMessage _primaryMsgReply;
        public SecsMessage PrimaryMsgReply 
        {
            get { return _primaryMsgReply; }
            set { UpdateProperty(ref this._primaryMsgReply, value); }            
        }

        private string _status;
        public string Status
        {
            get => _status;
            set => UpdateProperty(ref _status, value);
        }

        private bool _isAutoReply = false;
        public bool IsAutoReply
        {
            get => _isAutoReply;
            set => UpdateProperty(ref _isAutoReply, value);
        }
        public IEnumerable<SecsMessageViewModel> SecsMessages => secsMessageCollectionViewModel.SecsMessages;

        public LogEntryCollection LogEntryCollection => this._mHSMSBase.LogEntryCollection;
        public HSMSDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            secsMessageList = new SecsMessageList("SecsConfig.json");
            secsMessageCollectionViewModel = new SecsMessageCollectionViewModel(secsMessageList);
        }

        private MHSMSBase  _mHSMSBase;
        public HSMSDemoView(MHSMSBase mHSMSBase) : this()
        {
            _mHSMSBase = mHSMSBase;
            this._mHSMSBase.LogEntryCollection.Name = "SecsLog";
            this.Status = mHSMSBase.DeviceState == EDeviceState.Initialized ? ConnectionState.Selected.ToString() : "Disable";
        }

        private  void ConnectBtn_Click(object sender, RoutedEventArgs e)
        {
            this._mHSMSBase.HandleMessageEvent += HSMSBase_HandleMessageEvent;
            this._mHSMSBase.ConnectionChanged += HSMSBase_ConnectionChanged;
            this._mHSMSBase.Initialize();
        }

        private void HSMSBase_ConnectionChanged(object sender, ConnectionState e)
        {
            Status = e.ToString();
        }

        private bool HSMSBase_HandleMessageEvent(PrimaryMessageWrapper arg)
        {
            var primaryMessageWrapper = arg;
            IEnumerable<SecsMessage> replyMsgs = null;
            SecsMessage secsMessage = primaryMessageWrapper.PrimaryMessage;
            if (!this.IsAutoReply)
            {
                RecvBuffer.Add(arg);
                return true;
            }
             
            switch (secsMessage.S, secsMessage.F)
            {
                case (1, 1):
                    replyMsgs = this.secsMessageList[1, 2];
                    if (replyMsgs != null && replyMsgs.Count() > 0)
                        _mHSMSBase.TryReplyAsync(primaryMessageWrapper, replyMsgs.ElementAt(0));
                    break;
                case (1, 3):
                    replyMsgs = this.secsMessageList[1, 4];
                    if (replyMsgs != null && replyMsgs.Count() > 0)
                        _mHSMSBase.TryReplyAsync(primaryMessageWrapper, replyMsgs.ElementAt(0));
                    //ReplyS1F3(primaryMessageWrapper);
                    break;
                case (1, 13):
                    replyMsgs = this.secsMessageList[1, 14];
                    if (replyMsgs != null && replyMsgs.Count() > 0)
                        _mHSMSBase.TryReplyAsync(primaryMessageWrapper, replyMsgs.ElementAt(0));
                    break;
                case (2, 41):
                    replyMsgs = this.secsMessageList[2, 42];
                    if (replyMsgs != null && replyMsgs.Count() > 0)
                        _mHSMSBase.TryReplyAsync(primaryMessageWrapper, replyMsgs.ElementAt(0));
                    break;
            }

            return true;
        }

        private void DisConnectBtn_Click(object sender, RoutedEventArgs e)
        {
            _mHSMSBase.Close();
            this.Status = "Disable";
            RecvBuffer.Clear();
        }

        private SecsMessage GetMessage(byte s, byte f)
        {
            SecsMessage message = null;
            var replyMsgs = this.secsMessageList[s, f];
            if (replyMsgs != null && replyMsgs.Count() > 0) message = replyMsgs.ElementAt(0);

            return message;
        }

        public void ReplyS1F3(PrimaryMessageWrapper primaryMessage)
        {
            SecsMessage message = GetMessage(1, 4);
            message.SecsItem =
                L(
                    A("a1"),
                    A("a2"),
                    A("a3")
                    );
            primaryMessage.TryReplyAsync(message);
        }

        private async void SendMsgBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string msg = SendMsgTextBox.Text;
                var view = this.messages.SelectedItem as SecsMessageViewModel;
                if (view != null && this._mHSMSBase != null)
                {
                    PrimaryMsgReply = await _mHSMSBase.SendAsync(msg.ToSecsMessage());
                }
            }
            catch (SecsException ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
        }

        private void LoadMsgBtn_Click(object sender, RoutedEventArgs e)
        {
            secsMessageList = new SecsMessageList("SecsConfig.json");
        }

        private void ReplyMsgBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.CurrentPrimaryMessageWrapper != null)
                {
                    string msg = ReplyMsgTextBox.Text;
                    this._mHSMSBase.TryReplyAsync(this.CurrentPrimaryMessageWrapper, msg.ToSecsMessage());
                    this.RecvBuffer.Remove(this.CurrentPrimaryMessageWrapper);
                }
            }
            catch (System.Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }

        }
    }
}
