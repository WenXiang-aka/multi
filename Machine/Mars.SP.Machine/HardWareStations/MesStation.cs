using Mars.SP.Common;
using Mars.SP.HardWare;
using MaterialDesignThemes.Wpf.Converters.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class MesStation : HardwareStationBase
    {
        public MesStation() 
        {
            this.Name = "MesStation";
            this.DisplayName = "通讯站";
        }

        private IModule _module;
        [XmlIgnore]
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
        }


        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MesStationDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public override bool Create()
        {
            this.CreateModbusModule();
            this.CreateScseModule();

            foreach (var module in Modules)
            {
                module.Save();
            }
            return base.Create();
        }

        public string ModbusMasterModuleName = "ModbusMasterModule";
        private ModbusMasterModule _modbusMasterModule = new ModbusMasterModule();

        [XmlIgnore]
        public ModbusMasterModule ModbusMasterModule
        {
            get => this._modbusMasterModule;
            set => UpdateProperty(ref this._modbusMasterModule, value);
        }

        public string MHSMSModuleName = "MHSMSModule";
        private MHSMSModule  _mHSMSModule = new MHSMSModule();

        [XmlIgnore]
        public MHSMSModule MHSMSModule
        {
            get => this._mHSMSModule;
            set => UpdateProperty(ref this._mHSMSModule, value);
        }


        private void CreateModbusModule()
        {
            this.ModbusMasterModule.Parent = this;
            this.ModbusMasterModule.NModbusBaseName = "ModbusTcpMaster";
            this.ModbusMasterModule.Name = ModbusMasterModuleName;
            this.ModbusMasterModule.DisplayName = "Modbus模块";

            this.ModbusMasterModule.Create();
            this.ModulesName.Add(ModbusMasterModule.Name);
            this.Modules.Add(ModbusMasterModule);
        }
        private void CreateScseModule()
        {
            this.MHSMSModule.Parent = this;
            this.MHSMSModule.MHsmsName = "Secs4NetHSMS";
            this.MHSMSModule.Name = MHSMSModuleName;
            this.MHSMSModule.DisplayName = "Secs模块";

            this.MHSMSModule.Create();
            this.ModulesName.Add(MHSMSModule.Name);
            this.Modules.Add(MHSMSModule);
        }


        public override bool IniHardware()
        {
            this.ModbusMasterModule= this.Modules.FirstOrDefault(m => m.Name == this.ModbusMasterModuleName) as ModbusMasterModule;
            this.MHSMSModule = this.Modules.FirstOrDefault(m => m.Name == this.MHSMSModuleName) as MHSMSModule;
            return base.IniHardware();
        }

        public override bool Initialize()
        {
            this.ModbusMasterModule.Initialize();
            this.MHSMSModule.Initialize();

            //this.ModbusMasterModule.OHTLoadEvent += ModbusMasterModule_OHTLoadEvent;
            //this.ModbusMasterModule.OHTUnLoadEvent += ModbusMasterModule_OHTUnLoadEvent;
            //this.ModbusMasterModule.LoadOrUnLoadeCompletedEvent += ModbusMasterModule_LoadOrUnLoadeCompletedEvent;
            //this.ModbusMasterModule.MachineLoadCompletedEvent += ModbusMasterModule_MacthineLoadCompletedEvent;
            //this.ModbusMasterModule.MachineUnLoadCompletedEvent += ModbusMasterModule_MacthineUnLoadCompletedEvent;
            this.ModbusMasterModule.PLC2PCCommandEvent += ModbusMasterModule_PLC2PCCommandEvent;
            this.ModbusMasterModule.CheckEAPStateOKEvent += ModbusMasterModule_CheckEAPStateOKEvent;

            this.MHSMSModule.MacthineLoadEvent += MHSMSModule_MacthineLoadEvent;
            this.MHSMSModule.MacthineUnLoadEvent += MHSMSModule_MacthineUnLoadEvent;
            this.MHSMSModule.ReleaseEvent += MHSMSModule_ReleaseEvent;
            this.MHSMSModule.GetPortsStateEvent += MHSMSModule_GetPortsStateEvent;
            this.MHSMSModule.CheckPLCStateOKEvent += MHSMSModule_CheckPLCStateOKEvent;
            this.MHSMSModule.HSMSConnectionChangedEvent += MHSMSModule_HSMSConnectionChangedEvent;
            return base.Initialize();
        }


        #region PLC-->EAP

        private void ModbusMasterModule_PLC2PCCommandEvent(ECommand_PLC2PC arg1, EMaterialNo arg2)
        {
            this.MHSMSModule.SendEAPMsg(arg1, arg2);
        }

        //private void ModbusMasterModule_OHTLoadEvent(EMaterialNo obj)
        //{
        //    this.MHSMSModule.SendOHTLoadMsg(obj);
        //}

        //private void ModbusMasterModule_OHTUnLoadEvent(EMaterialNo obj)
        //{
        //    this.MHSMSModule.SendOHTUnLoadMsg(obj);
        //}
        //private void ModbusMasterModule_LoadOrUnLoadeCompletedEvent(EMaterialNo obj)
        //{
        //    this.MHSMSModule.Send_PLCLoadOrUnLoadeCompletedMsg(obj);
        //}
        //private void ModbusMasterModule_MacthineUnLoadCompletedEvent(EMaterialNo obj)
        //{
        //    this.MHSMSModule.SendMacthineUnLoadCompletedMsg(obj);
        //}
        //private void ModbusMasterModule_MacthineLoadCompletedEvent(EMaterialNo obj)
        //{
        //    this.MHSMSModule.SendMacthineLoadCompletedMsg(obj);
        //}

        private bool ModbusMasterModule_CheckEAPStateOKEvent()
        {
            return this.MHSMSModule.ConnectionState == Secs4Net.ConnectionState.Selected;
        }


        #endregion

        #region EAP-->PLC

        private void MHSMSModule_MacthineLoadEvent(EMaterialNo obj)
        {
           this.ModbusMasterModule.PCWriteCommand(ECommand_PC2PLC.MachineLoad, obj);    
        }
        
        private void MHSMSModule_MacthineUnLoadEvent(EMaterialNo obj)
        {
            this.ModbusMasterModule.PCWriteCommand(ECommand_PC2PLC.MachineUnload, obj);
        }
        private void MHSMSModule_ReleaseEvent(EMaterialNo obj)
        {
            this.ModbusMasterModule.PCWriteCommand(ECommand_PC2PLC.OHTRelease, obj);
        }
        private EPortState[] MHSMSModule_GetPortsStateEvent()
        {
            return this.ModbusMasterModule.ReadMaterialState();
        }

        private bool MHSMSModule_CheckPLCStateOKEvent()
        {
            return this.ModbusMasterModule.CheckPLCState();
        }

        private void MHSMSModule_HSMSConnectionChangedEvent(Secs4Net.ConnectionState obj)
        {
            if (obj == Secs4Net.ConnectionState.Connected)
                this.ModbusMasterModule.WritePCState(EPC_PLC_State.Runing);
            else
                this.ModbusMasterModule.WritePCState(EPC_PLC_State.Stop);
        }

        #endregion


        private Task _taskmodbus;
        public override void DoAction(bool isContinual = false)
        {
            base.DoActionOld(isContinual);
            _taskmodbus = this.ModbusMasterModule.RunTaskReadPLCRegister();
        }

        public override bool PreDoAction()
        {
            bool rtn = false;
            bool isSecsReady = this._mHSMSModule.IsHardWareReady(out string errMsg);
            bool isPlcReady = this._modbusMasterModule.IsHardWareReady(out string errMsg1);
            if (!isSecsReady || !isPlcReady)
            { throw new Exception($"{errMsg},{errMsg1}"); }
            rtn = isSecsReady && isPlcReady;
            return base.PreDoAction();
        }

        public override void Stop()
        {
            this._taskmodbus?.Wait();
            base.Stop();
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Communication);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Communication);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Communication, logType);
        }
    }
}
