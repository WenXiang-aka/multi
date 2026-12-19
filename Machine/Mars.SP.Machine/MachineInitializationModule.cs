/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MachineInitializationModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/13 18:47:21
 * 更新时间 :  2025/8/13 18:47:21
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Machine
{
    public class MachineInitializationModule : HardwareModuleBase
    {
        public MachineInitializationModule()
        {
            this.Name = "MachineInitializationModule";
            this.DisplayName = "初始化模块";

            //this.DemoUIBase = new MachineInitializationModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MachineInitializationModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public event Action<string> TCPOnDataReceivedEvent;
        public virtual event Action StartAutoRunEvent;
        public virtual event Action StopAutoRunEvent;
        public virtual event Action ResetEvent;
        public virtual event Action PauseEvent;
        public virtual event Action ResumeEvent;

        public List<string> HomeAxisNameList { get; set; } //= new List<string>() { "下料升降轴", "上料升降轴", "贴膜Y轴", "贴膜U轴", "补料U轴", "移载X1轴", "移载X2轴", "移载X3轴", "移载升降1轴", "移载升降2轴" };

        protected List<AxisBase> _homeAxisList = new List<AxisBase>();
        public List<string> SafePosAxisNameList { get; set; }// = new List<string>() { "夹爪1", "夹爪2", "夹爪3", "夹爪4", "夹爪5", "电缸1","电缸2" ,"电缸3"};
        protected List<IAxis> _safePosAxisList = new List<IAxis>();
        public List<AxisPosCollection> SafeAxisCollection { get; set; } = new List<AxisPosCollection>();

        public List<IONameAndState> OutPutsNameAndState = new List<IONameAndState>();
        protected List<(DigitalOutputBase, bool)> _digitalOutputBases = new List<(DigitalOutputBase, bool)>();

        protected List<string> _fanOutNameList = new List<string>() { "入口离子风控制", "出口离子风控制" };
        protected List<DigitalOutputBase> _fanOutputList = new List<DigitalOutputBase>();
        protected List<string> _sunLightNameList = new List<string>() { "日光灯" };
        protected List<DigitalOutputBase> _sunLightOutputList = new List<DigitalOutputBase>();

        public List<IONameAndState> SafeDoorInputNameAndStates = new List<IONameAndState>()
        {
            new IONameAndState(){ Name="前安全门1",State=true},
            new IONameAndState(){ Name="前安全门2",State=true},
            new IONameAndState(){ Name="后安全门1",State=true},
            new IONameAndState(){ Name="后安全门2",State=true},
        };
        private List<(DigitalInputBase, bool)> _safeDoorInputs= new List<(DigitalInputBase, bool)>();

        public IONameAndState StartBtnInputName = new IONameAndState() { Name = "启动按钮", State = true };
        public IONameAndState StopBtnInputName = new IONameAndState() { Name = "停止按钮", State = false };
        public IONameAndState EmgStopBtnInputName = new IONameAndState() { Name = "急停反馈", State = false };
        public IONameAndState PasueBtnInputName = new IONameAndState() { Name = "复位按钮", State = true };
        public IONameAndState ResumeBtnInputName = new IONameAndState() { Name = "复位按钮", State = true };
        public IONameAndState ResetBtnInputName = new IONameAndState() { Name = "复位按钮", State = true };

        protected (DigitalInputBase, bool) _startBtnDI;
        protected (DigitalInputBase, bool) _stopBtnDI;
        protected (DigitalInputBase, bool) _emgBtnBtnDI;
        protected (DigitalInputBase, bool) _pasueBtnDI;
        protected (DigitalInputBase, bool) _resumeBtnDI;
        protected (DigitalInputBase, bool) _resetBtnDI;

        public string MotionCardName { get; set; } = "MotionCard0";
        protected MotionCardBase _motionCard;
        public double PosAccuracy { get; set; } = 0.005; // 位置精度
        public ParamDataItenNum VelParam { get; set; } = new ParamDataItenNum { Label = "速度", Value = 10, DecimalPlaces = 1 };
        private double _vel => VelParam.Value;
        public ParamDataItenNum AccTimeParam { get; set; } = new ParamDataItenNum { Label = "加速时间", Value = 0.1, DecimalPlaces = 3 };
        private double _accTime => AccTimeParam.Value;
        private double _acc => this._vel / _accTime;

        public TcpClientHelper TcpClientHelper = new TcpClientHelper();

        private bool _isTCPClientConnect = false;
        public bool IsTCPClientConnect
        {
            get { return _isTCPClientConnect; }
            set { UpdateProperty(ref _isTCPClientConnect, value); }
        }

        private bool _isDisableSafeDoor = false;
        public bool IsDisableSafeDoor
        {
            get { return _isDisableSafeDoor; }
            set { UpdateProperty(ref _isDisableSafeDoor, value); }
        }

        protected List<IDigitOutput> digitalOutputBases;
        protected List<IDigitInput> digitInputtBases;
        public override bool Create()
        {
            this.HardWaresAndParams.AxisPosCollections.Clear();
            SafeAxisCollection.Clear();
            foreach (var item in SafePosAxisNameList)
            {
                AxisPosCollection axisPosCollection = new AxisPosCollection() { PosName = item + "安全位置", AxisList = new ObservableCollection<AxisPos>() { new AxisPos() { AxisName = "Z", Pos = 0 } } };
                SafeAxisCollection.Add(axisPosCollection);
            }

            this.HardWaresAndParams.AxisPosCollections.AddRange(SafeAxisCollection);
            return true;
        }

        public override bool IniHardware()
        {
            List<AxisBase> axisList = new List<AxisBase>();
            IDevice device = DevicesManager.Instance.Devices.FirstOrDefault(d => d.Name == MotionCardName);
            _motionCard = device as MotionCardBase;

            bool rtn = this.SvonAxes();

            if (_motionCard != null)
            {
                #region 安全轴系初始化
                this._safePosAxisList.Clear();
                foreach (var item in SafePosAxisNameList)
                {
                    IAxis axisBase = this._motionCard.GetAxis(item);
                    if (axisBase != null)
                    {
                        _safePosAxisList.Add(axisBase);
                    }
                }

                if (SafeAxisCollection.Count == _safePosAxisList.Count)
                {
                    for (int i = 0; i < SafeAxisCollection.Count; i++)
                    {
                        SafeAxisCollection[i].AxisList[0].Axis = _safePosAxisList[i];
                    }
                }

                #endregion
                //return true;


                digitalOutputBases = _motionCard.deviceParam.DigitOutputs;
                digitInputtBases = _motionCard.deviceParam.DigitInputs;

                #region 日光灯/风扇

                this._fanOutputList.Clear();
                foreach (var f in _fanOutNameList)
                {
                    var fan = digitalOutputBases.FirstOrDefault(d => d.Name.Equals(f));
                    if (fan != null)
                        this._fanOutputList.Add((DigitalOutputBase)fan);
                }

                this.SunLightOutIni();

                this.IniOutput();
                this.SetIniOutput();

                #endregion

                #region 按钮启动/停止/复位,安全门
                this._safeDoorInputs.Clear();
                foreach (var item in this.SafeDoorInputNameAndStates)
                {
                    if (digitInputtBases.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this._safeDoorInputs.Add((input, item.State));
                    }
                }

                this._startBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StartBtnInputName.Name), StartBtnInputName.State);
                this._stopBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StopBtnInputName.Name), StopBtnInputName.State);
                this._emgBtnBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == EmgStopBtnInputName.Name), EmgStopBtnInputName.State);
                this._pasueBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == PasueBtnInputName.Name), PasueBtnInputName.State);
                this._resetBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResetBtnInputName.Name), ResetBtnInputName.State);
                this._resumeBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResumeBtnInputName.Name), ResumeBtnInputName.State);

                #endregion

                #region 三色灯
                ModuleManager.Instance.TricolourLightModule.IniHardware();
                ModuleManager.Instance.TricolourLightModule.Await(true);
                #endregion
            }

            this._isStartCheckInputState = true;

            this.StartCheckInputState();

            this.TcpClientConnect();

            this.OpenFan(true);

            return true;
        }

        protected void SunLightOutIni()
        {
            this._sunLightOutputList.Clear();
            foreach (var l in _sunLightNameList)
            {
                var light = digitalOutputBases.FirstOrDefault(d => d.Name.Equals(l));
                if (light != null)
                    this._sunLightOutputList.Add((DigitalOutputBase)light);
            }
        }

        protected void IniOutput()
        {
            this._digitalOutputBases.Clear();
            foreach (var item in this.OutPutsNameAndState)
            {
                if (digitalOutputBases.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                {
                    this._digitalOutputBases.Add((output, item.State));
                }

            }
        }

        protected bool SvonAxes()
        {
            bool rtn = false;
            #region 所有轴使能
            if (_motionCard != null)
            {

                foreach (var item in _motionCard.deviceParam.Axes)
                {
                    item.ServoOn(true);
                    Thread.Sleep(100);
                }

                int count = 100;
                while (true)
                {
                    List<bool> bools = new List<bool>();
                    foreach (var item in _motionCard.deviceParam.Axes)
                    {
                        if (item.GetAxisStatus(out AxisStatus axisStatus))
                        {
                            if (axisStatus.SvOn)
                                bools.Add(true);
                        }
                        else
                        {
                            rtn= false;
                        }
                    }

                    Thread.Sleep(100);
                    if (bools.Count == _motionCard.deviceParam.Axes.Count)
                    {
                        rtn = true;
                        break;
                    }

                    if (count <= 0)
                    {
                        rtn = false;
                        break;
                    }
  
                    count--;
                }
            }

            return rtn;

            #endregion
        }

        public override bool Initialize()
        {
            this.InitialParams();

            this.HardWaresAndParams.AxisPosCollections.AddRange(SafeAxisCollection);

            this.HardWaresAndParams.DeviceComponents.AddRange(_safePosAxisList);
            this.HardWaresAndParams.DeviceComponents.AddRange(this._homeAxisList);
            this.HardWaresAndParams.DeviceComponents.AddRange(this._safeDoorInputs.Select(s => s.Item1));
            this.HardWaresAndParams.DeviceComponents.AddRange(this._digitalOutputBases.Select(s => s.Item1));

            this.HardWaresAndParams.Params.Add(VelParam);
            this.HardWaresAndParams.Params.Add(AccTimeParam);

            return true;
        }

        public bool TcpClientConnect()
        {
            return IsTCPClientConnect = TcpClientHelper.Connect("192.168.20.10", 8080);
        }


        public void TcpClientDisConnect()
        {
            TcpClientHelper.Disconnect();
            IsTCPClientConnect = false;
        }

        public bool CheckTcpClientConnect()
        {
            IsTCPClientConnect = TcpClientHelper.IsSocketConnected();
            return IsTCPClientConnect;
        }

        private void TcpClientHelper_OnDataReceived(string obj)
        {
            TCPOnDataReceivedEvent?.Invoke(obj);
        }


        public virtual bool MoveAxesToSafePos()
        {
            bool rtn = true;
            Thread.Sleep(1000);
            foreach (var item in SafeAxisCollection)
            {
                Thread.Sleep(100);
                rtn &= MoveTo(item, true);
            }

            return rtn;
        }

        public virtual bool HomeAll()
        {
            bool rtn = true;
            this._homeAxisList.Clear();
            foreach (var item in HomeAxisNameList)
            {
                AxisBase axis = _motionCard.GetAxis(item) as AxisBase;
                this._homeAxisList.Add(axis);
            }

            rtn &= this._motionCard.Home(this._homeAxisList);

            return rtn;
        }

        public bool MoveTo(AxisPosCollection axisPosCollection, bool isWait)
        {
            var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            return this._motionCard.Move(axes, poslist, _vel, _vel / _accTime, EMoveMode.Abs, isWait);
        }

        public void SetIniOutput()
        {
            foreach (var item in this._digitalOutputBases)
            {
                item.Item1.SetOutput(item.Item2);
            }
        }

        public void OpenSunLight(bool isOn)
        {
            this._sunLightOutputList.ForEach(a => { a.SetOutput(isOn); });
        }

        public void OpenFan(bool isOn)
        {
            this._fanOutputList.ForEach(a => { a.SetOutput(isOn); });
        }

        public bool IsOpenFan()
        {
            return this._fanOutputList.FindAll(a => a.GetOutput(out bool value) && value).Count == this._fanOutputList.Count();
        }


        private bool _isStartCheckInputState;

        //private System.Timers.Timer _timer = new System.Timers.Timer();
        //public void StartCheckInputState()
        //{
        //    if (!_isStartCheckInputState)
        //    {
        //        _isStartCheckInputState = true;
        //        this._timer = new System.Timers.Timer();
        //        this._timer.Interval = 200;
        //        this._timer.Elapsed += Timer_Elapsed;
        //        this._timer.Start();
        //    }
        //}

        private Task _checkInputStateTask;
        public void StartCheckInputState()
        {
            _checkInputStateTask = Task.Run(() =>
            {
                while (_isStartCheckInputState)
                {
                    CheckInputs(); ;
                    Thread.Sleep(200);
                }
            });
        }

        StateType _stateType = StateType.Normal;
        StateType _stateSafeDoorType = StateType.Normal;
        AlertWindow alertWindow = null;
        //private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        //{
        //    CheckInputs();
        //}

        private void CheckInputs()
        {
            if (this._emgBtnBtnDI.Item1.GetInput(out bool emgvalue))
            {
                if ((emgvalue == this._emgBtnBtnDI.Item2) && !(_stateType == StateType.Stoped))
                {
                    _stateType = StateType.Stoped;
                    this.StopAutoRunEvent.Invoke();
                    string s = "急停实体按钮按下";
                    Debug.WriteLine(s);
                    LogHelper.LogManualOperate(s);
                    return;
                }
            }

            if (this._startBtnDI.Item1.GetInput(out bool startvalue))
            {
                if ((startvalue == this._startBtnDI.Item2) && !(_stateType == StateType.Running))
                {
                    _stateType = StateType.Running;
                    this.StartAutoRunEvent?.Invoke();
                    string s = "启动实体按钮按下";
                    Debug.WriteLine(s);
                    LogHelper.LogManualOperate(s);
                }
            }

            if (this._stopBtnDI.Item1.GetInput(out bool stopvalue))
            {
                if ((stopvalue == this._stopBtnDI.Item2) && !(_stateType == StateType.Stoped))
                {
                
                    _stateType = StateType.Stoped;
                    this.StopAutoRunEvent?.Invoke();
                    string s = "停止实体按钮按下";
                    Debug.WriteLine(s);
                    LogHelper.LogManualOperate(s);
                }
            }

            if (AuthorityManager.Instance.CurrentUser >= EnumUser.Administrator)
            {
                if (this._resetBtnDI.Item1.GetInput(out bool resetvalue))
                {
                    if ((resetvalue == this._resetBtnDI.Item2) && !(_stateType == StateType.Normal))
                    {
                        _stateType = StateType.Normal;
                        this.ResetEvent.Invoke();
                        string s = "复位实体按钮按下";
                        Debug.WriteLine(s);
                        LogHelper.LogManualOperate(s);
                    }
                }

                if (this._pasueBtnDI.Item1.GetInput(out bool pasuevalue))
                {

                    if ((pasuevalue == this._pasueBtnDI.Item2) && !(_stateType == StateType.Paused) && !(_stateSafeDoorType == StateType.Paused))
                    {
                        _stateType = StateType.Paused;
                        this.PauseEvent?.Invoke();
                        string s = "暂停实体按钮按下";
                        Debug.WriteLine(s);
                        LogHelper.LogManualOperate(s);
                    }
                }


                if (this._resumeBtnDI.Item1.GetInput(out bool resumevalue))
                {
                    if ((resumevalue == this._resumeBtnDI.Item2) && (_stateType == StateType.Paused))
                    {
                        _stateType = StateType.Normal;
                        this.ResumeEvent?.Invoke();
                        string s = "继续实体按钮按下";
                        Debug.WriteLine(s);
                        LogHelper.LogManualOperate(s);
                    }
                }
            }

            if (!this.IsDisableSafeDoor && StationManager.Instance.IsAllStationState(StateType.Running) || (StationManager.Instance.IsAnyStationState(StateType.Paused)))
            {
                if (this._safeDoorInputs.Count == 4)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        this._safeDoorInputs[0].Item1.GetInput(out bool frontDoor1);
                        this._safeDoorInputs[1].Item1.GetInput(out bool frontDoor2);
                        this._safeDoorInputs[2].Item1.GetInput(out bool behindDoor1);
                        this._safeDoorInputs[3].Item1.GetInput(out bool behindDoor2);

                        if ((frontDoor1 != this._safeDoorInputs[0].Item2) ||
                           (frontDoor2 != this._safeDoorInputs[1].Item2) ||
                           (behindDoor1 != this._safeDoorInputs[2].Item2) ||
                           (behindDoor2 != this._safeDoorInputs[3].Item2))
                        {
                            //string FeedStationName = "FeedStation";
                            //string AttachStationName = "AttachStation";
                            //string RecheckStationName = "ReCheckStation";
                            //string StackStationName = "StackStation";
                            //var MFeedStation = StationManager.Instance.GetStationByName(FeedStationName) as FeedStation;
                            //var MAttachStation = StationManager.Instance.GetStationByName(AttachStationName) as AttachStation;
                            //var MRecheckStation = StationManager.Instance.GetStationByName(RecheckStationName) as ReCheckStation;
                            //var MStackStation = StationManager.Instance.GetStationByName(StackStationName) as StackStation;

                            string str = "安全门被打开！";
                            if (!(_stateSafeDoorType == StateType.Paused) && !(_stateType == StateType.Paused))
                            {
                                if (!StationManager.Instance.IsAnyStationState(StateType.Warning))
                                {
                                    alertWindow = new AlertWindow();
                                    alertWindow.AlertMessage = str;
                                    _stateSafeDoorType = StateType.Paused;
                                    alertWindow.Show();
                                    this.PauseEvent?.Invoke();
                                    LogHelper.Log(str, LogType.Warning);
                                    Debug.WriteLine(str);
                                }
                            }
                        }
                        else
                        {
                            if (_stateSafeDoorType == StateType.Paused)
                            {
                                alertWindow?.Close();
                                LogHelper.Log("安全门已关闭", LogType.Warning);
                                if (MessageBoxHelper.ShowYesNo("是否继续运行？点击“是”设备将继续运行，点击“否”软件将保存暂停状态。"))
                                {
                                    _stateSafeDoorType = StateType.Normal;
                                    LogHelper.Log("手动点击确认按钮，软件继续运行!", LogType.Warning);
                                    this.ResumeEvent?.Invoke();
                                }
                            }
                        }
                    });
                }
            }
        }

        //public void StopCheckInputState()
        //{
        //    this._timer?.Close();
        //    _isStartCheckInputState = false;
        //}

        public void StopCheckInputState()
        {
            //this._timer?.Close();
            _isStartCheckInputState = false;
            this._checkInputStateTask?.Wait();
        }

        public bool CheckStartRunInput()
        {
            bool rtn = true;


            var deviceIni = DevicesManager.Instance.Devices.FirstOrDefault(d => d.DeviceState != EDeviceState.Initialized);
            if (deviceIni != null)
            {
                DevicesManager.Instance.Devices.ForEach(d => d.Reset());
                MessageBoxHelper.ShowError("硬件初始化异常！请复位/重启软件后再运行。");
                rtn = false;
                return rtn;
            }

            //急停/停止按钮
            if (this._emgBtnBtnDI.Item1.GetInput(out bool emgvalue))
            {
                if (emgvalue == this._emgBtnBtnDI.Item2)
                {
                    MessageBoxHelper.ShowError("急停被按下！请复位/重启软件后再运行。");
                    rtn = false;
                    return rtn;
                }
            }

            //if (this.IsDisableSafeDoor)
            //{
            //    if(MessageBoxHelper.ShowYesNo("安全门已屏蔽,是否启用安全门？点击“是”将启用安全门，点击“否”将不启用安全门，继续启动运行！【请勿屏蔽安全门，屏蔽安全门存在安全风险！】"))
            //    {
            //        this.IsDisableSafeDoor = false;
            //    }
            //} 
            //else
            //{
            //    if (this._safeDoorInputs.Count == 4)
            //    {
            //        this._safeDoorInputs[0].Item1.GetInput(out bool frontDoor1);
            //        this._safeDoorInputs[1].Item1.GetInput(out bool frontDoor2);
            //        this._safeDoorInputs[2].Item1.GetInput(out bool behindDoor1);
            //        this._safeDoorInputs[3].Item1.GetInput(out bool behindDoor2);

            //        string str = string.Empty;
            //        if (frontDoor1 != this._safeDoorInputs[0].Item2)
            //        {
            //            str += this._safeDoorInputs[0].Item1.Name + ",";
            //        }

            //        if (frontDoor2 != this._safeDoorInputs[1].Item2)
            //        {
            //            str += this._safeDoorInputs[1].Item1.Name + ",";
            //        }

            //        if (behindDoor1 != this._safeDoorInputs[2].Item2)
            //        {
            //            str += this._safeDoorInputs[2].Item1.Name + ",";
            //        }

            //        if (behindDoor2 != this._safeDoorInputs[3].Item2)
            //        {
            //            str += this._safeDoorInputs[3].Item1.Name + ",";
            //        }

            //        if (!string.IsNullOrEmpty(str))
            //        {
            //            MessageBoxHelper.ShowError($"{str}打开，请关闭安全门后再启动！");
            //            rtn = false;
            //            return rtn;
            //        }
            //    }
            //}

            return rtn;
        }

        public override bool Dispose()
        {
            this.StopCheckInputState();
            this.TcpClientHelper.Disconnect();
            return base.Dispose();
        }
    }
}