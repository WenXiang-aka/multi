using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardWare.COM;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class DrawerPosModule : HardwareModuleWithMulitAxisAndCam
    {
        protected const string Category2_5DCamState = nameof(Category2_5DCamState);
        protected const string Category2_5DCamPositionResult = nameof(Category2_5DCamPositionResult);
        protected const string CategoryAVGState = nameof(CategoryAVGState);
        protected const string CategoryMachineState = nameof(CategoryMachineState);
        public DrawerPosModule()
        {
            this.Name = "DrawerPosModule";
            this.DisplayName = "抽屉定位模块";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new DrawerPosModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("通信设备名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetNModbusBaseNames",
            WindowTitle = "选择通信设备")]
        public string NModbusBaseName { get; set; } = "NModbusBase0";

        [XmlIgnore]
        public NModbusBase NModbusBase { get; set; }

        public AxisPosCollectionList AxisPosCollectionList { get; set; }
        public AxisPosCollection axisPosCollection
        {
            get
            {
                return new AxisPosCollection()
                {
                    PosName = "1",
                    AxisList = new ObservableCollection<AxisPos>()
                    {
                        new AxisPos() { Axis = AxisX, AxisName = "X", Pos = 0 },
                        new AxisPos() { Axis = AxisY, AxisName = "Y", Pos = 0 },
                        new AxisPos() { Axis = AxisZ, AxisName = "Z", Pos = 0 },
                        new AxisPos() { Axis = AxisR, AxisName = "R", Pos = 0 }
                    }
                };
            }
        }


        public AxisPosCollection DrawerBasePosxyz { get; set; } = new AxisPosCollection() { PosName = "抽屉基准位置", AxisNum = 3 };

        public AxisPosCollection CheckDrawerOpenBasePosxyz { get; set; } = new AxisPosCollection() { PosName = "抽屉开盖检查基准位置", AxisNum = 3 };



        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt DrawerIndex { get; set; } = new ParamDataItemInt() { Label = "抽屉序号" };


        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItemBool IsDrawerPosInFlow { get; set; } = new ParamDataItemBool() { Label = "自动流程启用抽屉定位", Value = false };

        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItemBool IsSkipAGV { get; set; } = new ParamDataItemBool() { Label = "跳过小车(AGV)调度", Value = false };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt CheckDrawerOpenThresholdX { get; set; } = new ParamDataItemInt() { Label = "抽屉打开阈值X" };


        [ShowParameter(Category = Category2_5DCamState, Order = 1)]
        public ParamDataItemInt M2_5DCamStateAddr { get; set; } = new ParamDataItemInt() { Label = "2.5D定状态地址" };


        [ShowParameter(Category = Category2_5DCamState, Order = 2)]
        public ParamDataItemInt M2_5DCamState { get; set; } = new ParamDataItemInt() { Label = "2.5D相机状态" };

        [ShowParameter(Category = Category2_5DCamState, Order = 2)]
        public ParamDataItemInt M2_5DCamPositionCommandAddr { get; set; } = new ParamDataItemInt() { Label = "2.5D定位指令地址" };

        [ShowParameter(Category = Category2_5DCamState, Order = 2)]
        public ParamDataItemInt M2_5DCamPositionCommand { get; set; } = new ParamDataItemInt() { Label = "2.5D定位指令" };

        [ShowParameter(Category = Category2_5DCamState, Order = 2)]
        public ParamDataItemInt M2_5DCamCheckDrawOpenPosCommand { get; set; } = new ParamDataItemInt() { Label = "检查抽屉打开指令" };


        [ShowParameter(Category = Category2_5DCamPositionResult, Order = 1)]
        public ParamDataItemInt M2_5DCamPositionResultAddr { get; set; } = new ParamDataItemInt() { Label = "2.5D定位结果地址" };

        /// <summary>
        ///2.5D定位结果 1	OK,2	NG
        /// </summary>
        [ShowParameter(Category = Category2_5DCamPositionResult, Order = 2)]

        public ParamDataItemInt M2_5DCamPositionResult { get; set; } = new ParamDataItemInt() { Label = "2.5D定位结果" };


        [ShowParameter(Category = CategoryAVGState, Order = 1)]
        public ParamDataItemInt AVGMoveCmdAddr { get; set; } = new ParamDataItemInt() { Label = "AGV移动命令地址" };
        [ShowParameter(Category = CategoryAVGState, Order = 2)]
        public ParamDataItemInt AVGMoveCmd { get; set; } = new ParamDataItemInt() { Label = "AGV移动命令" };

        [ShowParameter(Category = CategoryAVGState, Order = 3)]
        public ParamDataItemInt AVGStateAddr { get; set; } = new ParamDataItemInt() { Label = "AGV状态地址" };

        [ShowParameter(Category = CategoryAVGState, Order = 4)]
        public ParamDataItemInt AVGState { get; set; } = new ParamDataItemInt() { Label = "AGV状态" };

        [ShowParameter(Category = CategoryMachineState, Order = 1)]
        public ParamDataItemInt MachineStateAddr { get; set; } = new ParamDataItemInt() { Label = "上位机状态地址" };

        [ShowParameter(Category = CategoryMachineState, Order = 1)]
        public ParamDataItemInt MachineState { get; set; } = new ParamDataItemInt() { Label = "上位机状态" };

        private int drawIndex => DrawerIndex - 1;

        private PointXYZ _rawOffset = new PointXYZ();
        public PointXYZ DrawOffset
        {
            get { return _rawOffset; }
            set { UpdateProperty(ref _rawOffset, value); }
        }

        private PointXYZ _checkDrawOpenOffset = new PointXYZ();
        public PointXYZ CheckDrawOpenOffset
        {
            get { return _checkDrawOpenOffset; }
            set { UpdateProperty(ref _checkDrawOpenOffset, value); }
        }

        public override bool Create()
        { 
            this.AxisPosCollectionList = new AxisPosCollectionList()
            {
                PosListName = "抽屉定位位置列表",
                AxisPosCollections = new System.Collections.ObjectModel.ObservableCollection<AxisPosCollection>() { axisPosCollection }
            };

            DrawerBasePosxyz.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            CheckDrawerOpenBasePosxyz.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            return base.Create();
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == NModbusBaseName);
                if (device != null && device is NModbusBase modbusBase)
                {
                    this.NModbusBase = modbusBase;
                }
            }
            return rtn;
        }


        public override bool Initialize()
        {
            base.Initialize();

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.HardWaresAndParams.ParamDataAndCommands.Add(CommonParamDataAndCommandItem);

            this.AddCommandAndParam(_commands, _paramItems, "2.5D相机状态", Category2_5DCamState);
            this.AddCommandAndParam(_commands, _paramItems, "2.5D相机定位状态", Category2_5DCamPositionResult);
            this.AddCommandAndParam(_commands, _paramItems, "AGV状态", CategoryAVGState);
            this.AddCommandAndParam(_commands, _paramItems, "上位机状态", CategoryMachineState);
            foreach (var item in AxisPosCollectionList.AxisPosCollections)
            {
                foreach (var item1 in item.AxisList)
                {
                    if (item.AxisList.Count == 4)
                    {
                        item.AxisList[0].Axis = this.AxisX;
                        item.AxisList[1].Axis = this.AxisY;
                        item.AxisList[2].Axis = this.AxisZ;
                        item.AxisList[3].Axis = this.AxisR;
                    }
                }
            }

            if (CheckDrawerOpenBasePosxyz.AxisList == null || CheckDrawerOpenBasePosxyz.AxisList.Count != 3)
            {
                CheckDrawerOpenBasePosxyz.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },};
            }

            CheckDrawerOpenBasePosxyz.AxisList[0].Axis = this.AxisX;
            CheckDrawerOpenBasePosxyz.AxisList[1].Axis = this.AxisY;
            CheckDrawerOpenBasePosxyz.AxisList[2].Axis = this.AxisZ;


            DrawerBasePosxyz.AxisList[0].Axis = this.AxisX;
            DrawerBasePosxyz.AxisList[1].Axis = this.AxisY;
            DrawerBasePosxyz.AxisList[2].Axis = this.AxisZ;

            this.HardWaresAndParams.AxisPosCollections.Add(DrawerBasePosxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(CheckDrawerOpenBasePosxyz);
            this.IniCam_AgvRegister();

            return true;
        }

        private void IniCam_AgvRegister()
        {
            this.ResetCamPositionCmd();
            this.ResetCamState();
            this.ResetCmdToMoveAGV();
            this.AVGState.Value = 1;
            this.WriteAGVState();
            this.MachineState.Value = 1;
            this.WriteMachineState();
        }

        public bool PositionDraw(int index)
        {
            bool rtn = false;
            if (index >= 0 && index < this.AxisPosCollectionList.AxisPosCollections.Count)
            {
                rtn = this.MoveTo(this.AxisPosCollectionList.AxisPosCollections[index]);
                if (this.Parent.ShowYesNoMessageBox("抽屉定位异常，是否重试？", () =>
                {
                    bool rtn1 = this.CamPositionProgram(ECamCmdType.PositionDraw);
                    return rtn1 && this.M2_5DCamPositionResult.Value == 1;
                }))
                {

                    this.GetCurrentDrawerOffset(this.drawIndex, out PointXYZ offset);
                    this.DrawOffset = offset;
                    LogHelper.LogManualOperate($"抽屉偏差：{DrawOffset.X:F3},{DrawOffset.Y:F3},{DrawOffset.Z:F3}");
                }
                else
                    rtn = false;

            }

            return rtn;
        }

        public bool CheckDrawOpenPos()
        {
            bool rtn = false;
            var posClone = this.CheckDrawerOpenBasePosxyz.Clone();
            var posxyz = this.CheckDrawerOpenBasePosxyz.GetPosXYZ();

            var pos = this.AxisPosCollectionList.AxisPosCollections[0].Clone();
            pos.AxisList[0].Pos = posClone.AxisList[0].Pos;
            pos.AxisList[1].Pos = posClone.AxisList[1].Pos;
            pos.AxisList[2].Pos = posClone.AxisList[2].Pos;
            pos.AxisList[3].Pos = this.AxisPosCollectionList.AxisPosCollections[0].AxisList[3].Pos;
            posClone = pos;
            if (posxyz.Count == 3)
            {
                double x = posxyz[0] + this.DrawOffset.X;
                double y = posxyz[1] + this.DrawOffset.Y;
                double z = posxyz[2] + this.DrawOffset.Z;
                posClone.SetXYZ(x, y, z);
                rtn = this.MoveTo(posClone);
                if (rtn) rtn = this.CamPositionProgram(ECamCmdType.CheckDrawPos);

                if (rtn)
                {
                    PointXYZ currentPos = this.GetCurrentPosXYZ();
                    CheckDrawOpenOffset = new PointXYZ(currentPos.X - x, currentPos.Y - y, currentPos.Z - z);
                    LogHelper.LogManualOperate($"高温罩偏差：{CheckDrawOpenOffset.X:F3},{CheckDrawOpenOffset.Y:F3},{CheckDrawOpenOffset.Z:F3}");
                    if (Math.Abs(CheckDrawOpenOffset.X) > this.CheckDrawerOpenThresholdX)
                    {
                        rtn = false;
                        this.Parent.ShowErrMessageBox("高温罩未完全打开，请确认！");
                    }
                    else
                    {
                        rtn = true;
                    }
                }

            }

            return rtn;
        }

        public bool GetCurrentDrawerOffset(int index, out PointXYZ offset)
        {
            offset = new PointXYZ(0, 0, 0);
            bool rtn = false;
            //if (index > 0 && this.AxisPosCollectionList.AxisPosCollections.Count < index)
            {
                var pos = DrawerBasePosxyz.GetPosXYZ();
                var currentPos = this.GetCurrentPosXYZ();

                if (pos.Count == 3)
                    offset = new PointXYZ(
                        currentPos.X - pos[0],
                        currentPos.Y - pos[1],
                        currentPos.Z - pos[2]);
            }

            return rtn;

        }

        public bool ReadCamState()
        {
            bool rtn = false;
            var result = this.NModbusBase.ReadHoldingRegisters((ushort)this.M2_5DCamStateAddr, (ushort)1);
            if (result != null && result.Length >= 1)
            {
                this.M2_5DCamState.Value = result[0];
                rtn = true;
            }

            return rtn;
        }

        public bool WriteCamState()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.M2_5DCamStateAddr, (ushort)this.M2_5DCamState);

            return rtn;
        }

        public bool ResetCamState()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.M2_5DCamStateAddr, (ushort)1);

            return rtn;
        }

        public bool SendCamPositionCmd()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.M2_5DCamPositionCommandAddr, (ushort)ECamCmdType.PositionDraw);
            return rtn;
        }

        public bool SendCamCheckDrawOpenCmd()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.M2_5DCamPositionCommandAddr, (ushort)ECamCmdType.CheckDrawPos);
            return rtn;
        }

        public bool ResetCamPositionCmd()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.M2_5DCamPositionCommandAddr, (ushort)0);

            return rtn;
        }

        public bool ReadCamPositionResultState()
        {
            bool rtn = false;
            var result = this.NModbusBase.ReadHoldingRegisters((ushort)this.M2_5DCamPositionResultAddr, (ushort)1);
            if (result != null && result.Length >= 1)
            {
                this.M2_5DCamPositionResult.Value = result[0];
                rtn = true;
            }

            return rtn;
        }

        bool _isResetCamCmd = false;


        public bool CamPositionProgram(ECamCmdType eCamCmdType)
        {
            bool rtn = false;

            try
            {
                this.RunAgv_CamProgram();
                if (this.Parent.ShowYesNoMessageBox("2.5D定位相机状态异常，是否重试？", () =>
                {
                    bool rtn1 = ReadCamState();
                    return rtn1 && (this.M2_5DCamState.Value == 1 || this.M2_5DCamState.Value == 3);
                }))
                {
                    if (eCamCmdType == ECamCmdType.PositionDraw)
                    {
                        rtn = this.SendCamPositionCmd();
                    }
                    else if (eCamCmdType == ECamCmdType.CheckDrawPos)
                    {
                        rtn = this.SendCamCheckDrawOpenCmd();
                    }
                    else return rtn;

                    this._isResetCamCmd = false;

                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    while (true && rtn)
                    {
                        if (this.StateType == Core.StateType.Stoped) break;
                        //if (stopwatch.ElapsedMilliseconds > this.OvereTime * 1000.0)
                        //{
                        //    rtn = false;
                        //    this.StateType = Core.StateType.Timeout;
                        //    break;
                        //}

                        if (rtn) rtn &= ReadCamState();
                        if (this.M2_5DCamState.Value == 2)
                        {
                            if (!this._isResetCamCmd)
                            {
                                this.ResetCamPositionCmd();//
                                this._isResetCamCmd = true;
                            }

                            continue;
                        }
                        else if (this.M2_5DCamState.Value == 3)
                        {
                            this.ReadCamPositionResultState();
                            this.ResetCamState();
                            rtn = true;
                            break;
                        }

                        Thread.Sleep(100);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.StopAgv_CamProgram();
            }

            return rtn;
        }

        public bool SendCmdToMoveAGV()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.AVGMoveCmdAddr, (ushort)this.AVGMoveCmd.Value);//测试阶段只用走位置1

            return rtn;
        }

        public bool ResetCmdToMoveAGV()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.AVGMoveCmdAddr, (ushort)0);//0为不去任何位置

            return rtn;
        }

        public bool ReadAGVState()
        {
            bool rtn = true;
            var result = this.NModbusBase.ReadHoldingRegisters((ushort)this.AVGStateAddr, (ushort)1);
            if (result != null && result.Length >= 1)
            {
                this.AVGState.Value = result[0];
                rtn = true;
            }

            return rtn;
        }

        public bool WriteAGVState()
        {
            bool rtn = false;
            var result = this.NModbusBase.ReadHoldingRegisters((ushort)this.AVGStateAddr, (ushort)this.AVGState.Value);
            if (result != null && result.Length >= 1)
            {
                this.AVGState.Value = result[0];
                rtn = true;
            }

            return rtn;
        }

        public bool WriteMachineState()
        {
            bool rtn = true;
            this.NModbusBase.WriteSingleRegister((ushort)this.MachineStateAddr, (ushort)this.MachineState);
            return rtn;
        }

        public bool CheckAGVPosition()
        {
            if (IsSkipAGV.Value)
            {
                this.AddInfo("已启用[跳过小车(AGV)调度]，跳过AGV到位检查");
                return true;
            }
            bool rtn = false;
            try
            {
                this.RunAgv_CamProgram();
                this.SendCmdToMoveAGV();//

                rtn = WaitAgvState(EAGVState.Position);

                if (rtn)
                {
                    this.MachineState.Value = 2;
                    rtn &= this.WriteMachineState();

                    rtn = WaitAgvState(EAGVState.WaitMachineWorked);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.StopAgv_CamProgram();
            }

            return rtn;
        }

        public bool MachineWorkCompleted()
        {
            if (IsSkipAGV.Value)
            {
                this.AddInfo("已启用[跳过小车(AGV)调度]，跳过通知AGV工作完成");
                return true;
            }
            bool rtn = false;
            try
            {
                rtn = this.RunAgv_CamProgram();

                if (rtn)
                {
                    this.MachineState.Value = 3;
                    rtn &= this.WriteMachineState();
                }

                if (rtn) rtn = WaitAgvState(EAGVState.Idea);

                if (rtn)
                {
                    this.MachineState.Value = 1;
                    rtn &= this.WriteMachineState();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.StopAgv_CamProgram();
            }

            return rtn;
        }

        public bool AGVPositionProgram()
        {
            bool rtn = false;
            try
            {
                this.RunAgv_CamProgram();
                this.SendCmdToMoveAGV();//

                rtn = WaitAgvState(EAGVState.Position);

                if (rtn)
                {
                    this.MachineState.Value = 2;
                    rtn &= this.WriteMachineState();

                    rtn = WaitAgvState(EAGVState.WaitMachineWorked);


                    //上位机工作流程，暂时用Sleep代替
                    Thread.Sleep(3000);

                    this.MachineState.Value = 3;
                    rtn &= this.WriteMachineState();
                }

                rtn = WaitAgvState(EAGVState.Idea);

                if (rtn)
                {
                    this.MachineState.Value = 1;
                    rtn &= this.WriteMachineState();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.StopAgv_CamProgram();
            }

            return rtn;
        }

        string _2_5DAndAgvProgramName = "20260721AGVtest";
        public bool RunAgv_CamProgram()
        {
            bool rtn = false;
            SixAxisRobotArmBase sixAxisRobotArmBase = ((SixAxisRobotArmBase)(this.MotionCard));
            if (sixAxisRobotArmBase != null)
            {
                rtn = sixAxisRobotArmBase.StartProgram(this._2_5DAndAgvProgramName);
                Thread.Sleep(100);
            }

            return rtn;
        }

        public void StopAgv_CamProgram()
        {
            ((SixAxisRobotArmBase)(this.MotionCard))?.StopProgram();
        }

        private bool WaitAgvState(EAGVState state)
        {
            bool rtn;
            while (true)
            {
                rtn = ReadAGVState();
                if (this.StateType == Core.StateType.Stoped)
                {
                    rtn = false;
                    break;
                }
                if (rtn && this.AVGState == (int)state)
                {
                    rtn = true;
                    break;
                }
                else rtn = false;

                Thread.Sleep(50);
            }

            return rtn;
        }

        [Buttonable("抽屉定位", Category = CategoryCommon)]
        public void GetPositionDrawer()
        {
            this.Reset();
            this.PositionDraw(this.drawIndex);
        }

        [Buttonable("抽屉打开检查", Category = CategoryCommon)]
        public void CheckDrawOpenPosForBtn()
        {
            this.Reset();
            this.CheckDrawOpenPos();
        }

        [Buttonable("获取抽屉偏差", Category = CategoryCommon)]
        public void GetCurrentDrawerOffset()
        {
            this.Reset();
            this.GetCurrentDrawerOffset(this.drawIndex, out PointXYZ offset);
            this.DrawOffset = offset;
        }
        [Buttonable("清除抽屉偏差", Category = CategoryCommon)]
        public void ClearCurrentDrawerOffset()
        {
            this.Reset();
                    this.DrawOffset = new PointXYZ(0,0,0);
        }

        [Buttonable("停止", Category = CategoryCommon)]
        public void StopForBtn()
        {
            this.Stop();
            this.StopAgv_CamProgram();
        }

        [Buttonable("获取2.5D相机状态", Category = Category2_5DCamState)]
        public void ReadCamStateForBtn()
        {
            this.Reset();
            this.ReadCamState();
        }

        [Buttonable("写入2.5D相机状态", Category = Category2_5DCamState)]
        public void WriteCamStateForBtn()
        {
            this.Reset();
            this.WriteCamState();
        }


        [Buttonable("2.5D相机抽屉定位", Category = Category2_5DCamState)]
        public void CamPositionProgramForBtn()
        {
            this.Reset();
            this.CamPositionProgram(ECamCmdType.PositionDraw);
        }

        [Buttonable("2.5D相机抽屉打开检查定位", Category = Category2_5DCamState)]
        public void CamCheckDrawOpenProgramForBtn()
        {
            this.Reset();
            this.CamPositionProgram(ECamCmdType.CheckDrawPos);
        }

        [Buttonable("发送相机定位", Category = Category2_5DCamState)]
        public void SendCamPositionCmdForBtn()
        {
            this.Reset();
            this.SendCamPositionCmd();
        }
        [Buttonable("重置相机定位命令", Category = Category2_5DCamState)]
        public void ResetCamPositionCmdForBtn()
        {
            this.Reset();
            this.ResetCamPositionCmd();
        }
        [Buttonable("读取相机定位结果状态", Category = Category2_5DCamPositionResult)]
        public void ReadCamPositionResultStateForBtn()
        {
            this.Reset();
            this.ReadCamPositionResultState();
        }


        [Buttonable("读取AGV状态", Category = CategoryAVGState, Order = 1)]
        public void ReadAGVStateForBtn()
        {
            this.Reset();
            this.ReadAGVState();
        }

        [Buttonable("写AGV状态", Category = CategoryAVGState, Order = 2)]
        public void WriteAGVStateForBtn()
        {
            this.Reset();
            this.WriteAGVState();
        }

        [Buttonable("发送指令运动AGV", Category = CategoryAVGState, Order = 3)]
        public void SendCmdToMoveAGVForBtn()
        {
            this.Reset();
            this.SendCmdToMoveAGV();
        }


        [Buttonable("检查AGV到位", Category = CategoryAVGState, Order = 4)]
        public void CheckAGVPositionForBtn()
        {
            this.Reset();
            this.CheckAGVPosition();
        }

        [Buttonable("上位机工作完成", Category = CategoryAVGState, Order = 5)]
        public void MachineWorkCompletedForBtn()
        {
            this.Reset();
            this.MachineWorkCompleted();
        }

        [Buttonable("AGV定位", Category = CategoryAVGState, Order = 6)]
        public void AGVPositionProgramForBtn()
        {
            this.Reset();
            this.AGVPositionProgram();
        }

        [Buttonable("写入上位机状态", Category = CategoryMachineState)]
        public void WriteMachineStateForBtn()
        {
            this.Reset();
            this.WriteMachineState();
        }

        [Buttonable("运行Avg_相机程序", Category = CategoryMachineState)]
        public void RunAgv_CamProgramForBtn()
        {
            this.Reset();
            this.RunAgv_CamProgram();
        }

        [Buttonable("停止Avg_相机程序", Category = CategoryMachineState)]
        public void StopAgv_CamProgramForBtn()
        {
            this.Reset();
            this.StopAgv_CamProgram();
        }

    }

    public enum EAGVState
    {
        None = 0,
        Idea = 1,                          //空闲
        Moving = 2,                        //运动中
        Position = 3,                      //到位完成
        WaitMachineWorked = 4,             //等待上位机工作完成
    }

    public enum ECamCmdType
    {
        None = 0,
        PositionDraw = 1,
        CheckDrawPos = 2,
    }
}
