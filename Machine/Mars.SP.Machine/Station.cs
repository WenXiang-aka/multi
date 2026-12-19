/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  Station
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 16:28:52
 * 更新时间 :  2025/7/15 16:28:52
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public interface IStation : IInfo
    {
        event Action<string> StartRunEvent;
        event Action<string> StopRunEvent;
        event Action<string> WarnEvent;
        event Action<string> ErrorEvent;

        StateType StateType { get; set; }
        RunType RunType { get; set; }
        ParamDataItemBool IsAutoRun { get; set; }
        List<string> ModulesName { get; set; }
        IStation PrevSataion { get; set; }
        IStation NextSataion { get; set; }
        ObservableCollection<IModule> Modules { get; set; }
        Queue<Tray> TrayQueue { get; set; }
        bool IsBusy { get; set; }
        bool GetPrevStationListAllIsBusy();
        bool GetPrevStationListAnyIsBusy();
        bool GetNextStationListAllIsBusy();
        bool GetNextStationListAnyIsBusy();
        ConfigUIBase ConfigControl { get; set; }
        DemoUIBase DemoUIBase { get; set; }
        ManualResetEvent ManualResetEvent { get; set; }
        LogEntryCollection LogEntryCollection { get; set; }
        bool IsGettingProduct { get; set; }
        bool IsGetProductCompleted { get; set; }

        bool IsPuttingProduct { get; set; }
        bool IsPutProductCompleted { get; set; }
        bool IsRunning(bool isOnlyCheck = false);

        bool Create();
        bool Initialize();
        void DoAction(bool isContinual);

        bool PreAction();
        bool Action(bool isContinual);
        void DoActionFinally(bool isOK);
        bool PreDoAction();
        void Stop();
        void Resume();
        void Pause();
        void Save();
        bool Load(string path, out IStation station);
        bool Dispose();
        EnumUser EnumUser { get; set; }
    }

    public interface IHardwareStation : IStation
    {
        bool IniHardware();
        HardWaresAndParams HardWaresAndParams { get; set; }
    }

    public abstract class StationBase : MLog, IStation
    {

        protected readonly object _locker = new object();
        protected bool _isRunning = false;

        [DisplayName("基元屏蔽")]
        [Category("基本设置")]
        public bool IsPrimShield { get; set; } = false;
        public string ErrorInfo { get; set; }

        private StateType _stateType = StateType.Normal;
        [XmlIgnore]
        public StateType StateType
        {
            get => this._stateType;
            set => UpdateProperty(ref this._stateType, value);
        }
        [XmlIgnore]
        public ConfigUIBase ConfigControl { get; set; }

        [XmlIgnore]
        public abstract DemoUIBase DemoUIBase { get; set; }

        [XmlIgnore]
        public ObservableCollection<IModule> Modules { get; set; } = new ObservableCollection<IModule>();

        [XmlIgnore]
        public ObservableCollection<IModule> ModulesSelectedByAuthor{ get; set; } = new ObservableCollection<IModule>();

        [Browsable(true)]
        [DisplayName("模块名称集合")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(StationBase), SourceMethod = "GetModulesName",
              WindowTitle = "选择模块")]
        public List<string> ModulesName { get; set; } = new List<string>();

        public static List<string> GetModulesName()
        { 
            return ModuleManager.Instance.GetModuleNames<IModule>();
        }

        [XmlIgnore]
        public ManualResetEvent ManualResetEvent { get; set; }

        [XmlIgnore]
        public IStation PrevSataion { get; set; }
        [XmlIgnore]
        public List<IStation> PrevSataionList { get; set; }

        [XmlIgnore]
        public IStation NextSataion { get; set; }
        [XmlIgnore]
        public List<IStation> NextSataionList { get; set; }

        [XmlIgnore]
        public bool IsGetProductCompleted { get; set; } = false;
        [XmlIgnore]
        public bool IsGettingProduct { get; set; } = false;
        [XmlIgnore]
        public bool IsPuttingProduct { get; set; } = false;
        [XmlIgnore]
        public bool IsPutProductCompleted { get; set; } = false;

        [XmlIgnore]
        public  bool IsBusy { get; set; } = false;

        public virtual bool GetIsImmediatelyBusy()
        {
            return false;
        }

        [XmlIgnore]
        public Queue<Tray> TrayQueue { get; set; } = new Queue<Tray>();

        [XmlIgnore]
        public RunType RunType { get; set; }

        [XmlIgnore]
        public ParamDataItemBool IsAutoRun { get; set; } = new ParamDataItemBool() { Label = "多站连调", Value = false };
        protected string _moduleFilePath => StationManager.Instance.StationFilePath + this.Name;

        public event Action<string> StartRunEvent;
        public event Action<string> StopRunEvent;
        public event Action<string> PauseEvent;
        public event Action<string> ResumeEvent;
        public event Action<string> WarnEvent;
        public event Action<string> ErrorEvent;

        public abstract bool Create();

        public virtual bool Dispose()
        {
            return true;
        }

        public virtual void DoAction(bool isContinual = false)
        {
            bool rtn = false;
            try
            {
                if (this.StateType == Core.StateType.Running) return;
                rtn = this.BaseAction();
                if (rtn) rtn = this.PreAction();
                if (rtn) rtn = this.Action(isContinual);
            }
            catch (Exception ex)
            {
                rtn = false;
                this.StateType = Core.StateType.Error;
                this.IsBusy = true;

                this.AddError($"{ex.Message}", LogType.Exception);
                //MessageBoxHelper.ShowMessage(ex.Message + this._trayModule.ErrorInfo + this._attachModule.ErrorInfo + _feederModule.ErrorInfo);
                throw ex;
            }
            finally
            {
                if (rtn && this.IsStateNormal)
                {
                    this.IsBusy = false;
                    this.StateType = Core.StateType.Completed;
                }
                else
                {
                    this.IsBusy = true;
                }

                if (!rtn) this.Stop();

                this.AddInfo($"执行结束:状态{this.StateType.ToString()}");
                this.DoActionFinally(rtn);
            }

        }

     
        public bool IsRunning(bool isOnlyCheck = false)
        {
            lock (this._locker)
            {
                if (this._isRunning)
                {
                    this.AddError($"{this.DisplayName}正在运行中，无法重复启动！");
                    return true;
                }
                else
                {
                    if (!isOnlyCheck)
                    {
                        this._isRunning = true;
                        this.AddError($"{this.DisplayName}启动！");
                    }
                    return false;
                }
            }
        }

        public void SetRunSignal(bool isRunning)
        {
            lock (this._locker)
            {
                this._isRunning = isRunning;
            }
        }

        public void RefershModulesSelectedByAuthor()
        {
            this.ModulesSelectedByAuthor.Clear();
            foreach (var item in this.Modules)
            {
                if (item.EnumUser <= AuthorityManager.Instance.CurrentUser)
                    ModulesSelectedByAuthor.Add(item);
            }
        }

        private readonly object _lockObj = new object();
        public bool BaseAction()
        {
            bool rtn = true;
            if (this.StateType == Core.StateType.Paused) return rtn;
            this.StateType = Core.StateType.Running;
            foreach (var item in Modules)
            {
                item.SetRuningState();
                item.ManualResetEvent.Set();
            }

            string str = $"{this.DisplayName}【开始运行！】";
            this.AddInfo(str);

            return rtn;
        }

        public virtual void Stop()
        {
            try
            {
                if (this.StateType == Core.StateType.Paused)
                {
                    Resume();
                }

                this.StateType = StateType.Stoped;
                foreach (var item in Modules)
                {
                    item.Stop();
                }

                string str = $"{this.DisplayName}【停止运行！】";
                this.AddInfo(str);
                this.StopRunEvent?.Invoke(str);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                SetRunSignal(false);
            }
        }

        public virtual void Pause()
        {
            this.StateType = Core.StateType.Paused;
            this.ManualResetEvent.Reset();
            foreach (var item in Modules)
            {
                item.SetPauseState();
            }

            string str = $"{this.DisplayName}【暂停运行！】";
            this.AddInfo(str);
            this.PauseEvent?.Invoke(str);
        }

        public virtual void Resume()
        {
            this.StateType = Core.StateType.Running;
            this.ManualResetEvent.Set();
            foreach (var item in Modules)
            {
                item.SetNormalState();
            }

            string str = $"{this.DisplayName}【继续运行！】";
            this.AddInfo(str);
            this.ResumeEvent?.Invoke(str);
        }


        public virtual bool Initialize()
        {
            this.LogEntryCollection.Name = this.DisplayName + "日志";
            return true;
        }


        public abstract bool Load(string path, out IStation station);

        public virtual void Save()
        {
            foreach (var item in Modules)
            {
                item?.Save();
            }

            SerializeHelper.Save(this, this._moduleFilePath);
        }
    

        public Action<string> AddInfoAction => ((string s) => { this.AddInfo(s); });
        public Action<string> AddWarningAction => ((string s) =>
        {
            this.AddWarning(s);
            this.WarnEvent?.Invoke(s);
        });
        public Action<string> AddErrAction => ((string s) => { this.AddWarning(s); });

        public EnumUser EnumUser { get; set; }= EnumUser.Engineer;

        public bool ShowYesNoMessageBox(string message, Func<bool> func)
        {
            bool rtn = false;
            string mes = $"{this.Name},{message}";
            bool funcResult = false;
            rtn = MessageBoxHelper.ShowYesNo(mes, func, ref funcResult, this.AddWarningAction);
            if (!funcResult) this.StartRunEvent?.Invoke(mes);
            return rtn;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="func">是否异常判断</param>
        /// <param name="action">异常后动作</param>
        /// <returns></returns>
        public bool ShowYesNoMessageBox(string message, Func<bool> func, Action<string> action)
        {
            bool rtn = false;
            string mes = this.AddWarning(message);
            this.StateType = StateType.Warning;
            bool funcResult = false;
            rtn = MessageBoxHelper.ShowYesNo(mes, func, ref funcResult, action);
            if (!funcResult) this.StartRunEvent?.Invoke(mes);
            this.StateType = StateType.Running;
            return rtn;
        }

        public bool ShowYesNoMessageBox(string message)
        {
            bool rtn = false;
            string mes = this.AddWarning(message);
            var tempState = this.StateType;
            this.StateType = StateType.Warning;
            this.WarnEvent?.Invoke(mes);
            rtn = MessageBoxHelper.ShowYesNo(mes);
            if (rtn) this.StartRunEvent?.Invoke(mes);
            this.StateType = tempState;
            return rtn;
        }

        public void ShowWarnMessageBox(string message)
        {
            string mes = this.AddWarning(message);
            this.WarnEvent?.Invoke(mes);
            this.StateType = StateType.Warning;
            MessageBoxHelper.ShowMessage(mes);
            this.StartRunEvent?.Invoke(mes);
            this.StateType = StateType.Running;
        }
        public void ShowErrMessageBox(string message)
        {
            string mes = this.AddError(message);
            this.ErrorEvent?.Invoke(mes);
            MessageBoxHelper.ShowError(mes);
        }

        public void ShowInfoMessageBox(string message)
        {
            this.AddInfo(message);
            MessageBoxHelper.ShowMessage(message);
        }

        public virtual bool PreDoAction()
        {
            return true;
        }

        public bool GetPrevStationListAllIsBusy()
        {
            if (this.PrevSataionList == null || this.PrevSataionList.Count == 0) return false;
            return this.PrevSataionList.All(s => s.IsBusy);
        }

        public bool GetNextStationListAllIsBusy()
        {
            if (this.NextSataionList == null || this.NextSataionList.Count == 0) return false;
            return this.NextSataionList.All(s => s.IsBusy);
        }

        public bool GetPrevStationListAnyIsBusy()
        {
            if (this.PrevSataionList == null || this.PrevSataionList.Count == 0) return false;
            return this.PrevSataionList.Any(s => s.IsBusy);
        }

        public bool GetNextStationListAnyIsBusy()
        {
            if (this.NextSataionList == null || this.NextSataionList.Count == 0) return false;
            return this.NextSataionList.Any(s => s.IsBusy);
        }

        public bool GetNextStationListAllCompleted()
        {
            if (this.NextSataionList == null || this.NextSataionList.Count == 0) return false;
            return this.NextSataionList.All(s => s.StateType== StateType.Completed);
        }


        public virtual bool Action(bool isContinual)
        {
            return true;
        }

        public virtual void DoActionFinally(bool isOK)
        {
        }

        public virtual bool PreAction()
        {
            return true;
        }

        public bool IsStateNormal => (this.StateType == StateType.Normal || this.StateType == StateType.Running || this.StateType == StateType.Success || this.StateType == StateType.Completed);
    }

    public abstract class HardwareStationBase : StationBase, IHardwareStation
    {
        protected const string CategoryCommon = nameof(CategoryCommon);
        [XmlIgnore]
        protected bool _isGetProductCompleted = false;
        public HardWaresAndParams HardWaresAndParams { get; set; } = new HardWaresAndParams();
        public virtual bool IniHardware()
        {
            List<IDevice> devices = DevicesManager.Instance.Devices;
            List<IDeviceComponent> componentList = DevicesManager.Instance.GetDeviceComponent();
            this.HardWaresAndParams.Devices.Clear();
            foreach (var item in this.HardWaresAndParams.DevicesNameList)
            {
                var device = DevicesManager.Instance.GetDeviceByName(item);
                if (device != null) this.HardWaresAndParams.Devices.Add((DeviceBase)device);
                
            }

            this.HardWaresAndParams.DeviceComponents.Clear();
            foreach (var item in this.HardWaresAndParams.DeviceComponentsNameList)
            {
                var deviceComponent = componentList.FirstOrDefault(c => c.Name == item);
                if (deviceComponent != null) this.HardWaresAndParams.DeviceComponents.Add(deviceComponent);
            }

            foreach (var item in this.Modules)
            {
                HardwareModuleBase hardwareModuleBase = item as HardwareModuleBase;
                if (hardwareModuleBase != null)
                {
                    hardwareModuleBase.IniHardware();
                }
            }

            return true;
        }

        public override bool Create()
        {
            foreach (var item in Modules)
            {
                IHardwareModule hardwareModule = item as IHardwareModule;
                this.HardWaresAndParams.DevicesNameList.AddRange(hardwareModule.HardWaresAndParams.DevicesNameList);
                this.HardWaresAndParams.DeviceComponentsNameList.AddRange(hardwareModule.HardWaresAndParams.DeviceComponentsNameList);
            }
            var deviceListNameList = this.HardWaresAndParams.DevicesNameList.Distinct().ToList();
            var deviceComponentsNameList = this.HardWaresAndParams.DeviceComponentsNameList.Distinct().ToList();
            this.HardWaresAndParams.DevicesNameList.Clear();
            this.HardWaresAndParams.DeviceComponentsNameList.Clear();
            List<IDevice> devices = DevicesManager.Instance.Devices;
            List<IDeviceComponent> componentList = DevicesManager.Instance.GetDeviceComponent();

            foreach (var item in deviceListNameList)
            {
                this.HardWaresAndParams.DevicesNameList.Add(item);
            }

            foreach (var item in deviceComponentsNameList)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item);
            }

            return true;
        }
        public override bool Load(string path, out IStation station)
        {
            bool rtn = false;
            station = SerializeHelper.Load(this, path);
            HardwareStationBase hardwareStionBase = station as HardwareStationBase;
            //CloneHelper.MapProperties(module, this, typeof(PersistenceAttribute));
            //hardwareModuleBase.IniHardware();
            //hardwareModuleBase.Initialize();
            station = hardwareStionBase;
            return rtn;
        }

        public void ChechIsState()
        {
            if (this.StateType == StateType.Stoped)
            { }

            if (!IsStateNormal)
            {
                //string message = Name + "状态异常，无法执行操作！当前状态：" + this.StateType.ToString();
                //MessageBoxHelper.ShowMessage(message, "状态异常");
                //throw new Exception(message);

            }
        }

        public override bool PreAction()
        {
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Reset();
                }
            }

            return true;
        }

        public void DoActionOld(bool isContinual = false)
        {
            base.BaseAction();

            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Reset();
                }
            }
        }

        public void DoActionOld1(bool isContinual = false)
        {
            foreach (var item in Modules)
            {
                item.SetNormalState();
            }

            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Reset();
                }
            }

            foreach (var item in HardWaresAndParams.Devices)
            {
                item.Reset();
            }
        }

        public override void Stop()
        {
            base.Stop();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Stop)
                        axis.Stop();
                }
            }

        }

        public override void Resume()
        {
            base.Resume();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Resume();
                }
            }
        }

        public override void Pause()
        {
            base.Pause();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Pause)
                        axis.Pause();
                }
            }
        }

        public bool IsStop => this.StateType == StateType.Stoped;
        public void WaitOne()
        {
            this.ManualResetEvent.WaitOne();
        }


       
        public bool IsStateStopOrPauseOrErr => (this.StateType == Core.StateType.Error || this.StateType == Core.StateType.Timeout || 
            this.StateType == Core.StateType.Stoped|| this.StateType == Core.StateType.Paused || this.StateType == Core.StateType.Fail);

        public bool IsStateStopOrErr => (this.StateType == Core.StateType.Error || this.StateType == Core.StateType.Timeout ||
           this.StateType == Core.StateType.Stoped ||this.StateType == Core.StateType.Fail);
        [XmlIgnore]
        public Tray CurrentTray;

        private EnumUser _modulesPanelEnumUser = EnumUser.Administrator;
        [XmlIgnore]
        public EnumUser ModulesPanelEnumUser
        {
            get { return _modulesPanelEnumUser; }
            set { UpdateProperty(ref _modulesPanelEnumUser, value); }
        }

        public void UpdatePropertyEnumUser()
        {
            UpdateProperty(nameof(ModulesPanelEnumUser));
        }

        protected bool WaitStationCompleted(Func<bool> func,string log)
        {
            if (func == null) return false;
            bool isWhileLog = false;
            if (this.IsAutoRun.Value)
            {
                isWhileLog = true;
                while (func.Invoke())
                {
                    if (isWhileLog)
                    {
                        this.AddInfo(log);
                        isWhileLog = false;
                    }

                    Thread.Sleep(200);
                    if (this.StateType == Core.StateType.Stoped) return false;
                }
            }

            return true;
        }
    }
}