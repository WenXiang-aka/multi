using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardWare.COM;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace Mars.SP.Machine
{
    public class ModbusMasterModule : HardwareModuleBase
    {
        public ModbusMasterModule() { }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ModbusMasterModuleView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        #region CategoryWriteCommanState

        [ShowParameter(Category = CategoryWritePCCommandState)]
        public ParamDataItemInt PC2PLC_Command_Addr { get; set; } = new ParamDataItemInt() { Label = "上位发送机命令地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCCommandState)]
        public ParamDataItemInt PC2PLC_Material_Addr { get; set; } = new ParamDataItemInt() { Label = "上位命令物编号料地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCCommandState)]
        public ParamDataItemInt PC2PLC_Start_Addr { get; set; } = new ParamDataItemInt() { Label = "命令PLC开始作业地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCCommandState)]
        public ParamDataItemEnum<ECommand_PC2PLC> Command_PC2PLC { get; set; } = new ParamDataItemEnum<ECommand_PC2PLC>() { Label = "PC2PLC命令", Value = ECommand_PC2PLC.MachineLoad };

        [ShowParameter(Category = CategoryWritePCCommandState)]
        public ParamDataItemEnum<EMaterialNo> Materia_PC2PLC { get; set; } = new ParamDataItemEnum<EMaterialNo>() { Label = "PC2PLC物料", Value = EMaterialNo.WaferBox };

        #endregion

        #region CategoryReadPLCState
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemInt PC2PLC_PLC_State_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLC状态地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemInt PC2PLC_Task_State_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLC任务状态地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemInt PC2PLC_ErrorCode_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLC异常代码地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemInt PC2PLC_TaskCompleted_Addr { get; set; } = new ParamDataItemInt() { Label = "PLC任务完成地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemInt PC2PLC_TaskCompleted_Ack_Addr { get; set; } = new ParamDataItemInt() { Label = "PLC任务完成确认地址", Value = 400001, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemEnum<EPC_PLC_State> PLC_State { get; set; } = new ParamDataItemEnum<EPC_PLC_State>() { Label = "PLC状态", Value = EPC_PLC_State.None, IsReadOnly = true };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemEnum<ETaskState> PLC_TaskState { get; set; } = new ParamDataItemEnum<ETaskState>() { Label = "PLC任务状态", Value = ETaskState.None, IsReadOnly = true };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemString ErrMsg { get; set; } = new ParamDataItemString() { Label = "PLC异常信息", Value = string.Empty, IsReadOnly = true };
        [ShowParameter(Category = CategoryReadPLCState)]
        public ParamDataItemBool PLC_IsTaskState { get; set; } = new ParamDataItemBool() { Label = "PLC任务完成" };
        #endregion


        #region CategoryReadPLCCommanState
        [ShowParameter(Category = CategoryReadPLCCommandState)]
        public ParamDataItemInt PLC2PC_Command_Addr { get; set; } = new ParamDataItemInt() { Label = "PLC发送命令地址", Value = 400001, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadPLCCommandState)]
        public ParamDataItemInt PLC2PC_Material_Addr { get; set; } = new ParamDataItemInt() { Label = "PLC命令编号料地址", Value = 400001, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadPLCCommandState)]
        public ParamDataItemInt PLC2PC_Start_Addr { get; set; } = new ParamDataItemInt() { Label = "命令上位开始作业地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryReadPLCCommandState)]
        public ParamDataItemEnum<ECommand_PLC2PC> Command_PLC2PC { get; set; } = new ParamDataItemEnum<ECommand_PLC2PC>() { Label = "PLC2PC命令", Value = ECommand_PLC2PC.CommadOHTLoad, IsReadOnly = true };
        [ShowParameter(Category = CategoryReadPLCCommandState)]
        public ParamDataItemEnum<EMaterialNo> CMateria_PLC2PC { get; set; } = new ParamDataItemEnum<EMaterialNo>() { Label = "PLC2PC物料", Value = EMaterialNo.WaferBox, IsReadOnly = true };

        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemInt PLC2PC_PLC_State_Addr { get; set; } = new ParamDataItemInt() { Label = "PC状态地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemInt PLC2PC_Task_State_Addr { get; set; } = new ParamDataItemInt() { Label = "PC任务状态地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemInt PLC2PC_ErrorCode_Addr { get; set; } = new ParamDataItemInt() { Label = "PC异常代码地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemInt PLC2PC_TaskCompleted_Addr { get; set; } = new ParamDataItemInt() { Label = "PC任务完成地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemInt PLC2PC_TaskCompleted_Ack_Addr { get; set; } = new ParamDataItemInt() { Label = "PC任务完成确认地址", Value = 400001, Max = 400000, Min = 40000 };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemEnum<EPC_PLC_State> PC_State { get; set; } = new ParamDataItemEnum<EPC_PLC_State>() { Label = "PC状态", Value = EPC_PLC_State.None };
        [ShowParameter(Category = CategoryWritePCState)]
        public ParamDataItemEnum<ETaskState> PC_TaskState { get; set; } = new ParamDataItemEnum<ETaskState>() { Label = "PC任务状态", Value = ETaskState.None };
        #endregion

        [ShowParameter(Category = CategoryReadPLCErrConfig)]
        public ParamDataItemString ErrMsgConfigPath { get; set; } = new ParamDataItemString() { Label = "PLC异常配置文件", Value = string.Empty };

        #region CReadMaterialState

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemInt PC2PLC_Material_Foup_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLC晶圆料盒状态地址", Value = 400011, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemInt PC2PLC_Material_Ring_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLCRing料盒状态地址", Value = 400012, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemInt PC2PLC_Material_Empty_Addr { get; set; } = new ParamDataItemInt() { Label = "读PLC空料盒状态地址", Value = 400013, Max = 400000, Min = 40000 };

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemEnum<EPortState> MaterialFoupPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "晶圆物料口状态", Value = EPortState.OUT_OF_SERVICE };

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemEnum<EPortState> MaterialRingPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "Ring物料空状态", Value = EPortState.OUT_OF_SERVICE };

        [ShowParameter(Category = CategoryReadMaterialState)]
        public ParamDataItemEnum<EPortState> MaterialEmptyPortState { get; set; } = new ParamDataItemEnum<EPortState>() { Label = "空物料口状态", Value = EPortState.OUT_OF_SERVICE };
        #endregion

        public ParamDataItemInt SalveID = new ParamDataItemInt() { Label = "PLC站号", Value = 1 };
        public ParamDataItemInt ReadPLCRegisterInterval = new ParamDataItemInt() { Label = "读取间隔时间（ms）", Value = 100, Min = 0 };
        private Dictionary<uint, string> _plcErrCodeDic = new Dictionary<uint, string>();
        private ushort _plcErrCodeCount = 0;
        private ushort _plcOKCode = 0;
        private ushort _startState = 1;
        private ushort _taskCompeletedState = 1;
        private ushort _taskCompeletedACK = 1;
        private ushort _taskCompeletedClearState = 0;
        private uint _startAddr = 40000;
        public string NModbusBaseName = "ModbusTcpMaster";
        private NModbusBase _modusMaster;
        public NModbusBase ModbusBase => this._modusMaster;

        public event Action<ECommand_PLC2PC,EMaterialNo> PLC2PCCommandEvent;
        //public event Action<EMaterialNo> LoadOrUnLoadeCompletedEvent;
        //public event Action<EMaterialNo> OHTUnLoadEvent;
        //public event Action<EMaterialNo> OHTLoadEvent;
        //public event Action<EMaterialNo> MachineUnLoadCompletedEvent;
        //public event Action<EMaterialNo> MachineLoadCompletedEvent;
        public event Func<bool> CheckEAPStateOKEvent;


        private const string CategoryReadMaterialState = nameof(CategoryReadMaterialState);

        private const string CategoryWritePCCommandState = nameof(CategoryWritePCCommandState);
        private const string CategoryReadPLCState = nameof(CategoryReadPLCState);

        private const string CategoryReadPLCCommandState = nameof(CategoryReadPLCCommandState);
        private const string CategoryWritePCState = nameof(CategoryWritePCState);

        private const string CategoryReadPLCErrConfig = nameof(CategoryReadPLCErrConfig);
        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(NModbusBaseName);
            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == NModbusBaseName);
                _modusMaster = device as NModbusBase;
                if (_modusMaster == null)
                    throw new ArgumentNullException(nameof(NModbusBase), "NModbusBase cannot be null.");
                //_modusMaster.AddInfoEvent += ModusMaster_AddInfoEvent;
                //_modusMaster.AddWarningEvent += ModusMaster_AddWarningEvent;
                //_modusMaster.AddErrorEvent += ModusMaster_AddErrorEvent;
                this._modusMaster.SlaveID = (byte)this.SalveID.Value;
            }

            return rtn;
        }

        private void ModusMaster_AddErrorEvent(string arg1, LogType arg2)
        {
            this.Parent.AddError(arg1);
        }

        private void ModusMaster_AddWarningEvent(string arg1, LogType arg2)
        {
            this.Parent.AddWarning(arg1);
        }

        private void ModusMaster_AddInfoEvent(string arg1, LogType arg2)
        {
            this.Parent.AddInfo(arg1);
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.HardWaresAndParams.Params.Add(PC2PLC_Command_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_Material_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_Start_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_PLC_State_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_Task_State_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_ErrorCode_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_TaskCompleted_Addr);
            this.HardWaresAndParams.Params.Add(PC2PLC_TaskCompleted_Ack_Addr);
            this.HardWaresAndParams.ParamGroups.Clear();


            var commands = MethodButtonService.GetMethodCommands(this);
            var paramItems = ShowParamService.GetShowParamDataItems(this);
            this.HardWaresAndParams.ParamDataAndCommands.Clear();
            this.AddCommandAndParam(commands, paramItems, "读取OHTPort状态", CategoryReadMaterialState);
            this.AddCommandAndParam(commands, paramItems, "PC写命令", CategoryWritePCCommandState);
            this.AddCommandAndParam(commands, paramItems, "读PLC状态", CategoryReadPLCState);
            this.AddCommandAndParam(commands, paramItems, "读PLC命令", CategoryReadPLCCommandState);
            this.AddCommandAndParam(commands, paramItems, "写PC状态", CategoryWritePCState);
            this.AddCommandAndParam(commands, paramItems, "读PLC异常配置", CategoryReadPLCErrConfig);

            this.HardWaresAndParams.Params.Add(PLC2PC_Command_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_Material_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_Start_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_PLC_State_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_Task_State_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_ErrorCode_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_TaskCompleted_Addr);
            this.HardWaresAndParams.Params.Add(PLC2PC_TaskCompleted_Ack_Addr);
            return true;
        }


        private List<Task> CommandResultTaskList;
        private bool _isOHTTaksCompelted = false;
        public bool PCWriteCommand(ECommand_PC2PLC command_PC2PLC, EMaterialNo materialNo)
        {
            bool rtn = false;
            this.Command_PC2PLC.Value = command_PC2PLC;
            this.Materia_PC2PLC.Value = materialNo;
            this.WritePLCRegister(PC2PLC_Command_Addr, (ushort)command_PC2PLC);
            this.WritePLCRegister(PC2PLC_Material_Addr, (ushort)materialNo);
            this.WritePLCRegister(PC2PLC_Start_Addr, this._startState);

            if (command_PC2PLC == ECommand_PC2PLC.OHTRelease)
            {
                _isOHTTaksCompelted = true;
            }

            while (true)
            {
                if (this.StateType == Core.StateType.Stoped) break;
                ETaskState taskState = this.ReadPLCTaskState();
                if (taskState == ETaskState.Runing)
                    continue;
                if ((taskState == ETaskState.Completed) || (this._taskCompeletedState == this.ReadPLCTaskCompeted()))
                {
                    this.PCWriteTaskCompetedACK();
                    this.Parent.AddInfo($"PLC 执行任务 {command_PC2PLC} 完成！");
                    rtn = true;
                    break;
                }

                if (taskState == ETaskState.Err)
                {
                    this.Parent.ShowErrMessageBox($"PLC 执行任务 {command_PC2PLC} 异常！");
                    break;
                }

                Thread.Sleep(100);
            }

            return rtn;
        }

        [Buttonable("PC写命令", Category = CategoryWritePCCommandState)]
        public void PCWriteCommand()
        {
            PCWriteCommand(this.Command_PC2PLC.Value, this.Materia_PC2PLC.Value);
        }


        public bool CheckPLCState()
        {
            bool rtn = false;

            EPC_PLC_State ePC_PLC_State = this.ReadPLCState();
            if (ePC_PLC_State == EPC_PLC_State.Runing)
            {
                rtn = true;
            }
            else
            {
                if (ePC_PLC_State == EPC_PLC_State.Err)
                {
                    this.ReadPLCErrCode(out string errMsg);
                    this.Parent.ShowErrMessageBox($"PLC错误！异常信息：{errMsg}");
                }

                this.Parent.ShowErrMessageBox($"PLC未运行！当前PLC状态{ePC_PLC_State}");
            }

            return rtn;
        }

        public ushort ReadPLCRegister(int addr, string errMsg = "读取PLCRegister异常")
        {
            ushort addrUshort = (ushort)(addr - _startAddr);
            if (addrUshort < 0)
            {
                string err = "地址设置异常！";
                this.Parent.AddError(err);
                throw new Exception(err);
            }

            ushort[] shorts = this._modusMaster.ReadHoldingRegisters(addrUshort, 1);

            if (shorts != null && shorts.Count() > 0)
            {
                return shorts[0];
            }
            else
            {
                this.Parent.AddError($"{this.DisplayName}{errMsg}");
                throw new Exception(errMsg);
            }
        }

        public ushort ReadPLCRegister(ParamDataItemInt adddrItem, string errMsg = "读取PLCRegister异常")
        {
            ushort ret = ReadPLCRegister(adddrItem.Value, errMsg);
            this.Parent.AddInfo($"读取PLCRegister 名称:{adddrItem.Label} 地址:{adddrItem.Value},值:{ret}");
            return ret;
        }

        public void WritePLCRegister(ParamDataItemInt adddrItem, ushort value)
        {
            ushort addrUshort = (ushort)(adddrItem.Value - _startAddr);
            if (addrUshort < 0)
            {
                string err = "地址设置异常！";
                this.Parent.AddError(err);
                throw new Exception(err);
            }

            if (this._modusMaster != null)
            {
                this._modusMaster?.WriteSingleRegister(addrUshort, value);
                this.Parent.AddInfo($"写入PLCRegister 名称:{adddrItem.Label} 地址:{adddrItem.Value},值:{value}");
            }
            else
            {
                string err = "modbus初始化异常！写入失败！";
                this.Parent.AddError(err);
                throw new Exception(err);
            }
        }

        [Buttonable("读取PLC状态", Category = CategoryReadPLCState,Order =0)]
        public EPC_PLC_State ReadPLCState()
        {
            EPC_PLC_State ret = (EPC_PLC_State)this.ReadPLCRegister(PC2PLC_PLC_State_Addr, "读取PLC状态异常");
            this.PLC_State.Value = ret;
            return ret;
        }

        [Buttonable("读取PLC任务状态", Category = CategoryReadPLCState, Order = 1)]
        public ETaskState ReadPLCTaskState()
        {
            ETaskState ret = (ETaskState)ReadPLCRegister(PC2PLC_Task_State_Addr, "读取PLC任务状态异常");
            this.PLC_TaskState.Value = ret;
            return ret;
        }

       
        public bool ReadPLCErrCode(out string errMsg)
        {
            errMsg = string.Empty;
            ushort ret = ReadPLCRegister(PC2PLC_ErrorCode_Addr, "读取PLC错误代码异常");
            if (ret != this._plcOKCode)
            {
                if (this._plcErrCodeDic.ContainsKey(ret))
                {
                    errMsg = $"{ret}:{this._plcErrCodeDic[ret]}";

                }
                else
                {
                    errMsg = $"错误代码异常，错误代码为{ret},未找到对应错误代码解释。";
                }

                this.Parent.AddError(errMsg);
            }

            return ret == this._plcOKCode;
        }

        [Buttonable("读取PLC完成状态", Category = CategoryReadPLCState, Order = 2)]
        public ushort ReadPLCTaskCompeted()
        {
            ushort ret = ReadPLCRegister(PC2PLC_TaskCompleted_Addr, "读取PLC错误代码异常");
            PLC_IsTaskState.Value = ret == this._taskCompeletedState;
            return ret;
        }

        [Buttonable("写PLC任务完成ACK", Category = CategoryReadPLCState, Order = 3)]
        public bool PCWriteTaskCompetedACK()
        {
            WritePLCRegister(PC2PLC_TaskCompleted_Ack_Addr, _taskCompeletedACK);
            return true;
        }

        [Buttonable("读取PLC异常信息", Category = CategoryReadPLCState, Order = 4)]
        public void ReadPLCErrCode()
        {
            string errMsg = string.Empty;
            if (!ReadPLCErrCode(out errMsg))
            {
                this.ErrMsg.Value = errMsg;
            }
            else
            {
                this.ErrMsg.Value = "无异常！";
            }
        }

        [Buttonable("读取OHT料口状态", Category = CategoryReadMaterialState)]
        public EPortState[] ReadMaterialState()
        {
            EPortState foup = (EPortState)ReadPLCRegister(PC2PLC_Material_Foup_Addr, "读取PLC Foup位置状态异常");
            EPortState ring = (EPortState)ReadPLCRegister(PC2PLC_Material_Ring_Addr, "读取PLC Ring位置状态异常");
            EPortState empty = (EPortState)ReadPLCRegister(PC2PLC_Material_Empty_Addr, "读取PLC Empty位置状态异常");

            this.MaterialFoupPortState.Value = foup;
            this.MaterialRingPortState.Value = ring;
            this.MaterialEmptyPortState.Value = empty;
            return new EPortState[] { foup, ring, empty };
        }

        [Buttonable("读取PLC命令", Category = CategoryReadPLCCommandState)]
        public bool ReadPLCCommand()
        {
            ushort s = ReadPLCRegister(PLC2PC_Start_Addr.Value, "读取PLC任务异常");
            if (s == this._startState)
            {
                ushort materialNo = ReadPLCRegister(PLC2PC_Material_Addr);
                ushort command = ReadPLCRegister(PLC2PC_Command_Addr);

                this.CMateria_PLC2PC.Value = (EMaterialNo)materialNo;
                this.Command_PLC2PC.Value = (ECommand_PLC2PC)command;
                PLC2PCCommandEvent?.Invoke(this.Command_PLC2PC.Value, this.CMateria_PLC2PC.Value);
                //switch ((ECommand_PLC2PC)command)
                //{
                //    case ECommand_PLC2PC.CommadOHTLoad:
                //        this.OHTLoadEvent?.Invoke((EMaterialNo)materialNo);
                //        break;
                //    case ECommand_PLC2PC.CommadOHTUnLoad:
                //        this.OHTUnLoadEvent?.Invoke((EMaterialNo)materialNo);
                //        break;
                //    case ECommand_PLC2PC.NotifyRemoved:
                //        this.LoadOrUnLoadeCompletedEvent?.Invoke((EMaterialNo)materialNo);
                //        break;
                //    case ECommand_PLC2PC.NotifyMachineLoadCompleted:
                //        this.MachineLoadCompletedEvent?.Invoke((EMaterialNo)materialNo);
                //        break;
                //    case ECommand_PLC2PC.NotifyMachineUnloadCompleted:
                //        this.MachineUnLoadCompletedEvent?.Invoke((EMaterialNo)materialNo);
                //        break;
                //    default:
                //        this.Parent.ShowErrMessageBox($"PLC 命令字异常，异常值为{command}");
                //        throw new Exception($"PLC 命令字异常，异常值为{command}");
                //        break;
                //}

                this.WritePLCRegister(PLC2PC_Start_Addr, 0);
                this.WritePCTaskState(ETaskState.Runing);



            }
            else return false;

            return true;
        }

        public Task RunTaskReadPLCRegister()
        {
            return Task.Run(() =>
              {
                  while (true)
                  {
                      if (this.StateType == Core.StateType.Stoped) break;
                      EPC_PLC_State plcState = this.ReadPLCState();
                      bool eapIsOK = (bool)this.CheckEAPStateOKEvent?.Invoke();
                      if (plcState != EPC_PLC_State.Runing) { throw new($"PLC状态异常！状态{plcState}"); }
                      if (!eapIsOK) { throw new($"EAP未连接或断开！"); }
                      if (plcState == EPC_PLC_State.Runing && eapIsOK)
                      {
                          if (ReadPLCCommand())
                          {
                              while (true)
                              {
                                  if (this.StateType == Core.StateType.Stoped) break;

                                  if (this._isOHTTaksCompelted)
                                  {
                                      this._isOHTTaksCompelted = false;
                                      this.WritePCTaskState(ETaskState.Completed);
                                      this.WritePCTaskComplete();
                                      while (this.ReadPCTaskCompletedACK())
                                      {
                                          if (this.StateType == Core.StateType.Stoped) break;
                                          this.ResetPCTaskCompleteACK();
                                      }
                                  }
                              }
                          }
                      }
                      else
                      {
                          //PLC未启动
                          continue;
                      }


                      //if (eapIsOK)
                      //{
                      //    this.WritePCState( EPC_PLC_State.Runing);
                      //}

                      Thread.Sleep(this.ReadPLCRegisterInterval.Value);
                  }
              });
        }

        [Buttonable("写PC状态", Category = CategoryWritePCState)]
        public void WritePCState()
        {
            WritePCState(PC_State.Value);
        }
        public void WritePCState(EPC_PLC_State state)
        {
            PC_State.Value = state;
            WritePLCRegister(PLC2PC_PLC_State_Addr, (ushort)this.PC_State.Value);
        }

        [Buttonable("写PC任务状态", Category = CategoryWritePCState)]
        public void WritePCTaskState()
        {
            WritePCTaskState(PC_TaskState.Value);
        }

        public void WritePCTaskState(ETaskState taskState)
        {
            PC_TaskState.Value = taskState;
            WritePLCRegister(PLC2PC_Task_State_Addr, (ushort)taskState);
        }

        [Buttonable("写PC任务完成", Category = CategoryWritePCState)]
        public void WritePCTaskComplete()
        {
            WritePLCRegister(PLC2PC_TaskCompleted_Addr, this._taskCompeletedState);
        }

        [Buttonable("读PC任务完成确认", Category = CategoryWritePCState)]
        public bool ReadPCTaskCompletedACK()
        {
            return this._taskCompeletedState == this.ReadPLCRegister(PLC2PC_TaskCompleted_Ack_Addr);
        }

        [Buttonable("复位PC任务确认", Category = CategoryWritePCState)]
        public void ResetPCTaskCompleteACK()
        {
            WritePLCRegister(PLC2PC_TaskCompleted_Addr, this._taskCompeletedClearState);
            WritePLCRegister(PLC2PC_TaskCompleted_Ack_Addr, this._taskCompeletedClearState);
        }

        [Buttonable("读PLC配置文件", Category = CategoryReadPLCErrConfig)]
        public bool ReadPLCConfig()
        {
            this._plcErrCodeDic.Clear();
            List<string[]> strings = new List<string[]>();
            if (IOHelper.ReadCSV(this.ErrMsgConfigPath.Value, new char[] { ',' }, ref strings))
            {
                for (int i = 0; i < strings.Count; i++)
                {
                    if (strings[i].Count() == 2)
                    {
                        if (uint.TryParse(strings[i][0], out uint code))
                        {
                            if (!this._plcErrCodeDic.ContainsKey(code))
                            {
                                this._plcErrCodeDic[code] = strings[i][1];
                            }
                        }
                    }
                }
            }
            return true;
        }

        public bool IsHardWareReady(out string errMsg)
        {
            errMsg = string.Empty;
            bool rtn = this.ModbusBase.DeviceState == EDeviceState.Initialized;
            if (!rtn)
            {
                errMsg = "PLC未连接！";
                return false;
            } 
            
            if (this.CheckPLCState()) rtn &= true;
            return rtn;
        }
    }

    public enum ECommand_PC2PLC
    {
        [Description("OHT取放料完成")]
        OHTRelease = 1,
        //OHTUnLoadCompleted,
        [Description("设备上料")]
        MachineLoad,
        [Description("设备下料")]
        MachineUnload,
    }

    public enum ECommand_PLC2PC
    {
        [Description("OHT上料")]
        CommadOHTLoad = 1,
        [Description("OHT下料")]
        CommadOHTUnLoad,
        [Description("料盒移走完成")]
        NotifyRemoved,
        [Description("设备上料完成")]
        NotifyMachineLoadCompleted,
        [Description("设备下料完成")]
        NotifyMachineUnloadCompleted,
    }

    public enum EMaterialNo
    {
        [Description("OHT晶圆料盒")]
        WaferBox = 1,
        [Description("OHT钢环料盒")]
        RingBox,
        [Description("空料盒")]
        EmptyBox,

        [Description("设备晶圆料盒")]
        WaferToMachineBox,
        [Description("设备钢环料盒")]
        RingToMachineBox,
        [Description("满料料盒")]
        FullBox
    }

    public enum EPortState
    {
        [Description("停用")]
        OUT_OF_SERVICE = 0,
        [Description("堵塞")]
        TRANSFER_BLOCKED,
        [Description("准备上料")]
        READY_TO_LOAD,
        [Description("准备下料")]
        READY_TO_UNLOAD

        //0 = OUT OF SERVICE
        //1 = TRANSFER BLOCKED
        //2 = READY TO LOAD
        //3 = READY TO UNLOAD
    }

    public enum EPC_PLC_State
    {
        None = 0,
        Idle,
        Err,
        Stop,
        Pause,
        Runing,
    }


    public enum ETaskState
    {
        None = 0,
        Ready,
        Runing,
        Busy,
        Err,
        Pause,
        Completed
    }

}
