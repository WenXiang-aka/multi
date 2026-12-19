using Mars.SP.HardWare;
using Mars.SP.HardWare.COM;
using Mars.SP.MControl;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Windows.Media.TextFormatting;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using static Secs4Net.Item;
using Item = Secs4Net.Item;

namespace Mars.SP.Machine
{
    public class MHSMSModule : HardwareModuleBase
    {
        public MHSMSModule() { }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MHSMSModuleView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public string MHsmsName = "Secs4NetHSMS";
        private MHSMSBase _mHSMSBase;
        public MHSMSBase MHSMSBase => this._mHSMSBase;
        private SecsMessageList secsMessageList;

        private PrimaryMessageWrapper _primaryMessage;
        [XmlIgnore]
        public PrimaryMessageWrapper CurrentPrimaryMsg
        {
            get => _primaryMessage;
            set  
            { 
                UpdateProperty(ref this._primaryMessage, value);
                this.CurrentPrimaryMsgStr.Value = _primaryMessage?.PrimaryMessage?.ToString();
            } 
        }

        [XmlIgnore]
        public ObservableCollection<PrimaryMessageWrapper> RecvMsgWrapperCollection { get; set; } = new ObservableCollection<PrimaryMessageWrapper>();


        [ShowParameter(Category = CategoryReplyMsg)]
        [XmlIgnore]
        public ParamDataItemBool IsAutoReply { get; set; } = new ParamDataItemBool() { Label = "是否自动回复", Value = true };
  
        [ShowParameter(Category = CategoryReplyMsg)]
        [XmlIgnore]
        public ParamDataItemBool IsRelayDefultMsg { get; set; } = new ParamDataItemBool() { Label = "是否默认回复", Value = true };

        [ShowParameter(Category = CategoryReplyMsg)]
        [XmlIgnore]
        public ParamDataItemString CurrentPrimaryMsgStr { get; set; } = new ParamDataItemString() { Label = "当前接收命令", Value = string.Empty };

        private static readonly string RCMD_RELEASE = "RELEASE";
        private static readonly string RCMD_LOAD = "LOAD";
        private static readonly string RCMD_UNLOAD = "UNLOAD";

        private const string CategoryMaterialPortState = nameof(CategoryMaterialPortState);
        private const string CategoryReplyMsg = nameof(CategoryReplyMsg);
        private const string CategorySendEAPCommand = nameof(CategorySendEAPCommand);
        private const string CategorySendErrCommand = nameof(CategorySendErrCommand);

        [ShowParameter(Category = CategoryMaterialPortState)]
        public ParamDataItemEnum<EPortState> MaterialFoupPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "晶圆物料口状态", Value = EPortState.OUT_OF_SERVICE };
        [ShowParameter(Category = CategoryMaterialPortState)]
        public ParamDataItemEnum<EPortState> MaterialRingPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "Ring物料空状态", Value = EPortState.OUT_OF_SERVICE };
        [ShowParameter(Category = CategoryMaterialPortState)]
        public ParamDataItemEnum<EPortState> MaterialEmptyPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "空物料口状态", Value = EPortState.OUT_OF_SERVICE };

        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemInt CEID_OHTLoad { get; set; } = new ParamDataItemInt() { Label = "天车上料事件ID", Value = 30001 };
        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemInt CEID_OHTUnLoad { get; set; } = new ParamDataItemInt() { Label = "天车下料事件ID", Value = 30002 };
        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemInt CEID_RemoveFoup { get; set; } = new ParamDataItemInt() { Label = "PLC移走Foup事件ID", Value = 30003 };
        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemInt CEID_MachineLoadCompleted { get; set; } = new ParamDataItemInt() { Label = "贴膜机上料完成事件ID", Value = 30005 };
        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemInt CEID_MachineUnLoadCompleted { get; set; } = new ParamDataItemInt() { Label = "贴膜机下料完成事件ID", Value = 30006 };


        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemEnum<EMaterialNo> CMateria_PC2OHT { get; set; } = new ParamDataItemEnum<EMaterialNo>() { Label = "OHT物料编号", Value = EMaterialNo.WaferBox, IsReadOnly = true };
        [ShowParameter(Category = CategorySendEAPCommand)]
        public ParamDataItemEnum<ECommand_PLC2PC> Command_PC2OHT { get; set; } = new ParamDataItemEnum<ECommand_PLC2PC>() { Label = "PLC2PC命令", Value = ECommand_PLC2PC.CommadOHTLoad, IsReadOnly = true };

        [ShowParameter(Category = CategorySendErrCommand)]
        public ParamDataItemInt ErrPCCode { get; set; } = new ParamDataItemInt() { Label = "设备异常编号", Value = 0 };

        public event Action<EMaterialNo> ReleaseEvent;
        public event Action<EMaterialNo> MacthineUnLoadEvent;
        public event Action<EMaterialNo> MacthineLoadEvent;
        public event Func<EPortState[]> GetPortsStateEvent;
        public event Func<bool> CheckPLCStateOKEvent;
        public event Action<ConnectionState> HSMSConnectionChangedEvent;
        private ConnectionState _connectionState;

        public ConnectionState ConnectionState => this._connectionState;
        public bool IsRecivedTask = false;

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MHsmsName);
            return base.Create();
        }
        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MHsmsName);
                _mHSMSBase = device as MHSMSBase;
                if (_mHSMSBase == null)
                    throw new ArgumentNullException(nameof(NModbusBase), "HSMSBase cannot be null.");
                _mHSMSBase.AddInfoEvent += MHSMSBase_AddInfoEvent; ;
                _mHSMSBase.AddWarningEvent += MHSMSBase_AddWarningEvent; ;
                _mHSMSBase.AddErrorEvent += MHSMSBase_AddErrorEvent; ;
            }

            return rtn;
        }

        private void MHSMSBase_AddErrorEvent(string arg1, Common.LogType arg2)
        {
            this.Parent.AddError(arg1);
        }

        private void MHSMSBase_AddWarningEvent(string arg1, Common.LogType arg2)
        {
            this.Parent.AddWarning(arg1);
        }

        private void MHSMSBase_AddInfoEvent(string arg1, Common.LogType arg2)
        {
            this.Parent.AddInfo(arg1);
        }

        public override bool Initialize()
        {
            secsMessageList = new SecsMessageList("SecsConfig.json");
            this._mHSMSBase.ConnectionChanged += this.HSMSBase_ConnectionChanged;
            this._mHSMSBase.HandleMessageEvent += HSMSBase_HandleMessageEvent;
            var commands = MethodButtonService.GetMethodCommands(this);
            var paramItems = ShowParamService.GetShowParamDataItems(this);
            this.AddCommandAndParam(commands, paramItems, "OHTPort状态", CategoryMaterialPortState);
            this.AddCommandAndParam(commands, paramItems, "EAP命令", CategorySendEAPCommand);
            this.AddCommandAndParam(commands, paramItems, "回复接收信息", CategoryReplyMsg);
            this.AddCommandAndParam(commands, paramItems, "EAP错误信息", CategorySendErrCommand);
            return true;
        }

        private bool HSMSBase_HandleMessageEvent(Secs4Net.PrimaryMessageWrapper arg)
        {
            var primaryMessageWrapper = arg;
            if (!this.IsAutoReply.Value)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    RecvMsgWrapperCollection.Add(arg);
                });

                return  true;
            }
          
            IEnumerable<SecsMessage> replyMsgs = null;
            SecsMessage secsMessage = primaryMessageWrapper.PrimaryMessage;
            AutoReplyMsg(primaryMessageWrapper);
            return true;
        }

        private void HSMSBase_ConnectionChanged(object sender, global::Secs4Net.ConnectionState e)
        {
            _connectionState = e;
            if (e == ConnectionState.Connected)
            {
               
            }
        }

        private SecsMessage GetMessage(byte s,byte f)
        {
            SecsMessage message = null;
            var replyMsgs = this.secsMessageList[s, f];
            if (replyMsgs != null && replyMsgs.Count() > 0) message = replyMsgs.ElementAt(0);

            return message;
        }



        //public void ReplyS1F1(PrimaryMessageWrapper primaryMessage)
        //{
        //    SecsMessage message = GetReplyS1F1Msg();
        //    if (message != null) primaryMessage.TryReplyAsync(message);
        //}
        private SecsMessage GetReplyS1F1Msg()
        {
            return GetMessage(1, 2);
        }
        //public void ReplyS1F3(PrimaryMessageWrapper primaryMessage)
        //{
        //    SecsMessage message = GetReplyS1F3Msg();
        //    if (message != null) primaryMessage.TryReplyAsync(message);
        //}

        private SecsMessage GetReplyS1F3Msg()
        {
            SecsMessage message = null;
            if (CheckPLCStateOKEvent?.Invoke() == true)
            {
                message = GetMessage(1, 4);
                EPortState[] ePortStates = GetPortsStateEvent?.Invoke();
                if (ePortStates.Length == 3)
                {
                    this.MaterialFoupPortState.Value = ePortStates[0];
                    this.MaterialRingPortState.Value = ePortStates[1];
                    this.MaterialFoupPortState.Value = ePortStates[2];

                    Item item =
                        L(
                            A(((uint)ePortStates[0]).ToString()),
                            A(((uint)ePortStates[1]).ToString()),
                            A(((uint)ePortStates[2]).ToString())
                            );
                    message.SecsItem = item;
                }
            }
            else
                throw new Exception("PLC状态异常！");

           return message;
        }
        //public void ReplyS1F13(PrimaryMessageWrapper primaryMessage)
        //{
        //    SecsMessage s1F14 = GetReplyS1F13Msg();
        //    if (s1F14 != null) primaryMessage.TryReplyAsync(s1F14);
        //}
        private SecsMessage GetReplyS1F13Msg()
        {
          return  GetMessage(1, 14);
        }

        public void ReplyS2F41(PrimaryMessageWrapper primaryMessage)
        {
            if (CheckPLCStateOKEvent?.Invoke() == true)
            {
                SecsMessage primaryMsg = primaryMessage.PrimaryMessage;

                Item port = primaryMsg.SecsItem[1][0][1];
                EMaterialNo materialNo = GetMaterialNo(port);

                Item command = primaryMsg.SecsItem[0];

                SecsMessage message = GetReplyS2F41Msg();
                primaryMessage.TryReplyAsync(message);
                if (command == A(RCMD_LOAD))
                {
                    this.MacthineLoadEvent?.Invoke(materialNo);
                }
                else if (command == A(RCMD_UNLOAD))
                {
                    this.MacthineUnLoadEvent?.Invoke(materialNo);
                }
                else if (command == A(RCMD_RELEASE))
                {
                    this.ReleaseEvent?.Invoke(materialNo);
                }
            }
            else
            {
                //上报异常S5F1
            }
        }

        private SecsMessage GetReplyS2F41Msg()
        {
            SecsMessage message = new SecsMessage(2, 42);
            message.SecsItem = B(0);
            return message;
        }

        private SecsMessage GetReplyMsg(PrimaryMessageWrapper primaryMessage)
        {
            SecsMessage relaymsg = null;
            if (primaryMessage != null && primaryMessage.PrimaryMessage != null)
            {
                var secsMessage = primaryMessage.PrimaryMessage;
                if (this.IsRelayDefultMsg.Value)
                    relaymsg = GetMessage(secsMessage.S, (byte)(secsMessage.F + 1));
                else
                {
                    switch (secsMessage.S, secsMessage.F)
                    {
                        case (1, 1):
                            relaymsg = GetReplyS1F1Msg();
                            break;
                        case (1, 3):
                            relaymsg = GetReplyS1F3Msg();
                            break;
                        case (1, 13):
                            relaymsg = GetReplyS1F13Msg();
                            break;
                        case (2, 41):
                            relaymsg = GetReplyS2F41Msg();
                            break;

                        default:
                            this.Parent.ShowErrMessageBox($"接受到异常指令S{secsMessage.S}F{secsMessage.F}");
                            break;
                    }
                }
            }

            return relaymsg;
        }

        private void AutoReplyMsg(PrimaryMessageWrapper primaryMessage)
        {
            SecsMessage secsMessage = GetReplyMsg(primaryMessage);
            if (secsMessage != null)
            {
                primaryMessage.TryReplyAsync(secsMessage);
                if ((primaryMessage.PrimaryMessage.S == 2 && primaryMessage.PrimaryMessage.F == 41) &&
                    !this.IsRelayDefultMsg.Value)
                {
                    this.ReplyS2F41(primaryMessage);
                }
            }
            else this.RecvMsgWrapperCollection.Add(primaryMessage);
        }

        [Buttonable("手动回复",Category =CategoryReplyMsg)]
        public void ManualReplyMsg()
        {
            if (this.CurrentPrimaryMsg != null)
            {
                SecsMessage secsMessage = GetReplyMsg(this.CurrentPrimaryMsg);
                this.CurrentPrimaryMsg.TryReplyAsync(secsMessage);
                this.RecvMsgWrapperCollection.Remove(this.CurrentPrimaryMsg);
            }
        }

        private List<(uint EAPNo, EMaterialNo plcNo)> EAP_PLC_MaterialNo = new List<(uint, EMaterialNo)>()
        {
           new (20001, EMaterialNo.WaferBox),
           new (20002, EMaterialNo.RingBox),
           new (20003, EMaterialNo.EmptyBox),
           new (20004, EMaterialNo.WaferToMachineBox),
           new (20005, EMaterialNo.RingToMachineBox),
           new (20006, EMaterialNo.FullBox),
        };

        private List<(uint EAPEventID, ECommand_PLC2PC  PLC2PC_Command)> EAP2PLC_CommandNo => new List<(uint, ECommand_PLC2PC)>()
        {
           new ((uint)CEID_OHTLoad.Value, ECommand_PLC2PC.CommadOHTLoad),
           new ((uint)CEID_OHTUnLoad.Value, ECommand_PLC2PC.CommadOHTUnLoad),
           new ((uint)CEID_RemoveFoup.Value, ECommand_PLC2PC.NotifyRemoved),
           new ((uint)CEID_MachineLoadCompleted.Value, ECommand_PLC2PC.NotifyMachineLoadCompleted),
           new ((uint)CEID_MachineUnLoadCompleted.Value, ECommand_PLC2PC.NotifyMachineUnloadCompleted),
        };

        private uint GetEAPEventByPLCCommand(ECommand_PLC2PC command)
        {
            var value= EAP2PLC_CommandNo.FirstOrDefault(c => c.PLC2PC_Command == command);
            if (value == default((uint, ECommand_PLC2PC)))
            {
                throw new Exception($"PLC 物料命令异常，值为{(int)command}");
            }

            return value.EAPEventID;
        }
        private EMaterialNo GetMaterialNo(Item item)
        {
            EMaterialNo materialNo = EMaterialNo.FullBox;
            uint eapNo = 0;
            if (uint.TryParse(item.ToString(), out eapNo))
            {
                var number = EAP_PLC_MaterialNo.FirstOrDefault(p => p.EAPNo == eapNo);
                materialNo = number.plcNo;
            }

            return materialNo;
        }

        private Item GetMaterialNoItem(EMaterialNo  materialNo)
        {
            Item item = null;
            var number = EAP_PLC_MaterialNo.FirstOrDefault(p => p.plcNo == materialNo);
            item = U4(number.EAPNo);
            return item;
        }

        private uint GetMaterialNo(EMaterialNo materialNo)
        {
            uint item = 0;
            var number = EAP_PLC_MaterialNo.FirstOrDefault(p => p.plcNo == materialNo);
            if (number == default((uint, EMaterialNo)))
            {
                throw new Exception($"PLC 物料编号异常，值为{(int)materialNo}");
            }
            return number.EAPNo;
        }

        uint dataID = 0;
        public async void SendS6F11(uint ceid, uint svid)
        {
            try
            {
                // SendMsg(1, 1);
                SecsMessage s6F11 = new SecsMessage(6, 11);
                if (dataID >= uint.MaxValue) dataID = 0;
                s6F11.SecsItem =
                    L(
                        U4(dataID),
                        U4(ceid),
                        L(
                            L(
                                U4(103001),
                                L(U4(svid))
                                ),
                            L(
                                U4(103002),
                                L(A("Foup0001"))
                                )
                            )
                    );
                var replay = await this._mHSMSBase.SendAsync(s6F11);
            }
            catch (SecsException ex)
            {
                this.Parent.AddError(ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                this.Parent.AddError(ex.Message);
                throw ex;
            }
        }

        [Buttonable("向EAP发送信息", Category =CategorySendEAPCommand)]
        public void SendEAPMsg()
        {
            SendEAPMsg(Command_PC2OHT.Value, CMateria_PC2OHT.Value);
        }

        public void SendEAPMsg(ECommand_PLC2PC command, EMaterialNo materialNo)
        {
            Command_PC2OHT.Value = command;
            CMateria_PC2OHT.Value = materialNo;
            SendS6F11(this.GetEAPEventByPLCCommand(command), this.GetMaterialNo(materialNo));
        }

        [Buttonable("向EAP发送错误信息", Category = CategorySendErrCommand)]
        public void SendS5F1()
        {
            SecsMessage secsMessage = new SecsMessage(5,1);
            secsMessage.SecsItem = 
                L(
                    B(0),
                    U4((uint)this.ErrPCCode.Value),
                    A("ErrMsg")
                );
        }


        //public void SendOHTLoadMsg(EMaterialNo materialNo)
        //{
        //    SendS6F11((uint)this.CEID_OHTLoad.Value, this.GetMaterialNo(materialNo));
        //}

        //public void SendOHTUnLoadMsg(EMaterialNo materialNo)
        //{
        //    SendS6F11((uint)this.CEID_OHTUnLoad.Value, this.GetMaterialNo(materialNo));
        //}

        //public void Send_PLCLoadOrUnLoadeCompletedMsg(EMaterialNo materialNo)
        //{
        //    SendS6F11((uint)this.CEID_RemoveFoup.Value, this.GetMaterialNo(materialNo));
        //}
    
        //public void SendMacthineLoadCompletedMsg(EMaterialNo materialNo)
        //{
        //    SendS6F11((uint)this.CEID_MachineLoadCompleted.Value, this.GetMaterialNo(materialNo));
        //}
        //public void SendMacthineUnLoadCompletedMsg(EMaterialNo materialNo)
        //{
        //    SendS6F11((uint)this.CEID_MachineUnLoadCompleted.Value, this.GetMaterialNo(materialNo));
        //}

        public bool GetConfig()
        {
            return false;
        }

        public bool IsHardWareReady(out string errMsg)
        {
            errMsg = string.Empty;
            bool rtn = this._mHSMSBase.DeviceState == EDeviceState.Initialized;
            if (!rtn) errMsg = "EAP未连接！";
            return rtn;
        }
    }
}
