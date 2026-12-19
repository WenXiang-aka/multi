/************************************************************************
 * 项目名称 :  Mars.SP.StickingHeatDissipationPatchMachine
 * 项目描述 :     
 * 类 名 称 :  StickFilmMachineStationManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/20 14:33:50
 * 更新时间 :  2025/8/20 14:33:50
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForSLT;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Unity.Injection;

namespace Mars.SP.MachineForCof
{
    public class StickFilmMachineStationManager : NotifyPropertyChanged
    {
        private StickFilmMachineStationManager() { }

        private static readonly Lazy<StickFilmMachineStationManager> lazy = new Lazy<StickFilmMachineStationManager>(() => new StickFilmMachineStationManager());
        public static StickFilmMachineStationManager Instance { get { return lazy.Value; } }

        public event Action IniEvent;

        private string RobotInsert_PulloutStationName = "RobotInsert_PulloutStation";
        private string RobotInsert_PulloutStation_LeftName = "RobotInsert_PulloutStation_Left";
        private string CommonStationName = "CommonStation";
        private string AMRStationName = "AMRStation";

        public RobotInsert_PulloutStation RobotInsert_PulloutStation_Right;
        public RobotInsert_PulloutStation RobotInsert_PulloutStation_Left;
        private CommonStation CommonStation;
        public AMRStation AMRStation;

        private MonolayerTrayModule LoadTray;
        private MonolayerTrayModule UnLoadTray;
        private MonolayerTrayModule TransferLoadTray;
        private MonolayerTrayModule ServerTray;
        private MonolayerTrayModule ServerTray_Left;
        private MonolayerTrayModule TransferUnLoadTray;
        private PositionTrayMoveModule AGVFeedPositionTrayMoveModule;
        private PositionTrayMoveModule AGVTransferLoadPositionTrayMoveModule;
        private PositionTrayMoveModule AGVOutFeedPositionTrayMoveModule;
        private PositionTrayMoveModule AGVTransferUnLoadPositionTrayMoveModule;

        public List<HardwareStationBase> StationBaseList = new List<HardwareStationBase>();
        public List<IStation> StationBaseListExceptTapeConvey = new List<IStation>();

        private List<Task> _tasks = new List<Task>();

        private MachineInitializationModuleForSLT _machineInitializationModule => ModuleManager.Instance.MachineInitialization as MachineInitializationModuleForSLT;
        private FourColourLightModule _tricolourLightModule => ModuleManager.Instance.TricolourLightModule as FourColourLightModule;

        public event Func<bool> FeedTapeEvent;
        public event Func<bool> PreTapeMoveFunc;
        public event Func<bool> PreTapePositioningEvent;
        public event Func<HWindow, double> GetAttach1XOffset;
        public event Func<HWindow, double> GetRecheckXOffset;

        public bool FeedTapeAction() => FeedTapeEvent?.Invoke() ?? false;
        public double Attach1XOffset(HWindow hWindow) => GetAttach1XOffset?.Invoke(hWindow) ?? double.NaN;
        public double RecheckXOffset(HWindow hWindow) => GetRecheckXOffset?.Invoke(hWindow) ?? double.NaN;


        public bool IsPreTapeMoveOk => PreTapeMoveFunc?.Invoke() ?? false;
        public bool PreTapePositioning() => PreTapePositioningEvent?.Invoke() ?? false;
        public Tape Tape => _machineInitializationModule.Tape;

        private string _currentRecipeName;
        public string CurrentRecipeName
        {
            get { return _currentRecipeName; }
            set { UpdateProperty(ref _currentRecipeName, value); }
        }

        public ParamDataItem RobotInsert_PulloutStationType { get; set; } = new ParamDataItemEnum<ERobotInsert_PulloutStationType>() { Label = "插拔站类型", Value = ERobotInsert_PulloutStationType.Right };

        public ParamDataItem DrawerIndex { get; set; } = new ParamDataItemInt() { Label = "抽屉层", Value = 1, Min = 1, Max = 4 };
        public bool IsOffLine()
        {
            try
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                if (config.AppSettings.Settings.AllKeys.ToList<string>().Contains("Demo"))
                {
                    return config.AppSettings.Settings["Demo"].Value.ToLower() == "true" ? true : false;
                }
            }
            catch { }
            return true;
        }

        public void RegisterRecipeEvent()
        {
            //RecipeManager.Instance.LoadCurrentRecipeEvent += Instance_LoadCurrentRecipeEvent; ;
        }

        private void Instance_LoadCurrentRecipeEvent()
        {
            Initialize();
        }

        public void Initialize()
        {
            RobotInsert_PulloutStation_Right = StationManager.Instance.GetStationByName(RobotInsert_PulloutStationName) as RobotInsert_PulloutStation;
            RobotInsert_PulloutStation_Left = StationManager.Instance.GetStationByName(RobotInsert_PulloutStation_LeftName) as RobotInsert_PulloutStation;
            CommonStation = StationManager.Instance.GetStationByName(CommonStationName) as CommonStation;
            AMRStation = StationManager.Instance.GetStationByName(AMRStationName) as AMRStation;
            LoadTray = ModuleManager.Instance.GetModuleByName("LoadTray") as MonolayerTrayModule;
            UnLoadTray = ModuleManager.Instance.GetModuleByName("UnLoadTray") as MonolayerTrayModule;
            TransferLoadTray = ModuleManager.Instance.GetModuleByName("TransferLoadTray") as MonolayerTrayModule;
            ServerTray = ModuleManager.Instance.GetModuleByName("ServerTray") as MonolayerTrayModule;
            ServerTray_Left = ModuleManager.Instance.GetModuleByName("ServerTray_Left") as MonolayerTrayModule;
            TransferUnLoadTray = ModuleManager.Instance.GetModuleByName("TransferUnLoadTray") as MonolayerTrayModule;

            var agvFeedPositionTrayMoveModule =
                ModuleManager.Instance.GetModuleByName("AGVFeedPositionTrayMoveModule") as PositionTrayMoveModule;
            var agvTransferLoadPositionTrayMoveModule =
                ModuleManager.Instance.GetModuleByName("AGVTransferLoadPositionTrayMoveModule") as PositionTrayMoveModule;
            var agvOutFeedPositionTrayMoveModule =
                ModuleManager.Instance.GetModuleByName("AGVOutFeedPositionTrayMoveModule") as PositionTrayMoveModule;
            var agvTransferUnLoadPositionTrayMoveModule =
                ModuleManager.Instance.GetModuleByName("AGVTransferUnLoadPositionTrayMoveModule") as PositionTrayMoveModule;

            agvFeedPositionTrayMoveModule.Tray = LoadTray.Tray.Clone();
            agvTransferLoadPositionTrayMoveModule.Tray = TransferLoadTray.Tray.Clone();
            agvOutFeedPositionTrayMoveModule.Tray = UnLoadTray.Tray.Clone();
            agvTransferUnLoadPositionTrayMoveModule.Tray = TransferUnLoadTray.Tray.Clone();

            RobotInsert_PulloutStation_Right.PositionTrayMoveModule.Tray = ServerTray.Tray.Clone();
            RobotInsert_PulloutStation_Left.PositionTrayMoveModule.Tray = ServerTray_Left.Tray.Clone();
            StationBaseList.Clear();
            //StationBaseList.Add(RobotInsert_PulloutStation_Right);
            StationBaseList.Add(AMRStation);

            //StationBaseListExceptTapeConvey.Add(AttachCOFStation1);
            //StationBaseListExceptTapeConvey.Add(AttachCOFStation2);
            //StationBaseListExceptTapeConvey.Add(RollingStation);
            //StationBaseListExceptTapeConvey.Add(RecheckCofStation);

            //List<IStation> tapeStion = new List<IStation>() { TapeConveyStation };

            //TapeConveyStation.PrevSataionList = null;
            //TapeConveyStation.NextSataionList = StationBaseListExceptTapeConvey;

            //AttachCOFStation1.PrevSataionList = tapeStion;
            //AttachCOFStation2.PrevSataionList = tapeStion;
            //RollingStation.PrevSataionList = tapeStion;
            //RecheckCofStation.PrevSataionList = tapeStion;

            //AttachCOFStation1.NextSataionList = null;
            //AttachCOFStation2.NextSataionList = null;
            //RollingStation.NextSataionList = null;
            //RecheckCofStation.NextSataionList = null;

            //StationBaseList.Clear();
            //StationBaseList.Add(AttachCOFStation1);
            //StationBaseList.Add(AttachCOFStation2);
            //StationBaseList.Add(RollingStation);
            //StationBaseList.Add(RecheckCofStation);
            //StationBaseList.Add(TapeConveyStation);

            var iniModule = this._machineInitializationModule;
            IniModuleUnRegisterEvent(iniModule);
            IniModuleRegisterEvent(iniModule);

            this.CurrentRecipeName = RecipeManager.Instance.CurrentRecipe.Name;

            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                this.SLTTaskList.Clear();
                this.SLTTaskList.Add(new SLTTask() { Index = 1, ESLTTaskType = ESLTTaskType.Load });
                this.SLTTaskList.Add(new SLTTask() { Index = 2, ESLTTaskType = ESLTTaskType.UnLoad });
                this.SLTTaskList.Add(new SLTTask() { Index = 3, ESLTTaskType = ESLTTaskType.FLoadLUnLoad });
                this.SLTTaskList.Add(new SLTTask() { Index = 4, ESLTTaskType = ESLTTaskType.FUnLoadLLoad });
                this.CurrentTask = this.SLTTaskList[0];
            }));


            this.IniEvent?.Invoke();
        }



        private void IniModuleRegisterEvent(MachineInitializationModule iniModule)
        {
            if (iniModule != null)
            {
                iniModule.StartAutoRunEvent += IniModule_StartAutoRunEvent;
                iniModule.StopAutoRunEvent += IniModule_StopAutoRunEvent;
                iniModule.PauseEvent += IniModule_PauseEvent;
                iniModule.ResumeEvent += IniModule_ResumeEvent;
                iniModule.ResetEvent += IniModule_ResetEvent;
            }
        }

        private void IniModuleUnRegisterEvent(MachineInitializationModule iniModule)
        {
            if (iniModule != null)
            {
                iniModule.StartAutoRunEvent -= IniModule_StartAutoRunEvent;
                iniModule.StopAutoRunEvent -= IniModule_StopAutoRunEvent;
                iniModule.PauseEvent -= IniModule_PauseEvent;
                iniModule.ResumeEvent -= IniModule_ResumeEvent;
                iniModule.ResetEvent -= IniModule_ResetEvent;
            }
        }

        private void IniModule_ResetEvent()
        {
            // throw new NotImplementedException();
        }

        private void IniModule_ResumeEvent()
        {
            StickFilmMachineStationManager.Instance.PauseOrReset();
        }

        private void IniModule_PauseEvent()
        {
            StickFilmMachineStationManager.Instance.PauseOrReset();
        }

        private void IniModule_StopAutoRunEvent()
        {
            this.Stop();
        }

        private void IniModule_StartAutoRunEvent()
        {
            this.AutoRun();
        }

        private bool _isBtnAutoRunClick = true;
        public void AutoRun()
        {
            try
            {
                //StationBaseList.Clear();
                if (((ParamDataItemEnum<ERobotInsert_PulloutStationType>)RobotInsert_PulloutStationType).Value == ERobotInsert_PulloutStationType.Left)
                {
                    RobotInsert_PulloutStation_Left.InsertProductModule.DrawerIndex.Value = ((ParamDataItemInt)this.DrawerIndex).Value;
                    RobotInsert_PulloutStation_Left.InsertProductModule.DrawerPosModule.DrawerIndex.Value = ((ParamDataItemInt)this.DrawerIndex).Value;
                    if (StationBaseList.Contains(RobotInsert_PulloutStation_Right))
                        StationBaseList.Remove(RobotInsert_PulloutStation_Right);

                    if (!StationBaseList.Contains(RobotInsert_PulloutStation_Left))
                        StationBaseList.Add(RobotInsert_PulloutStation_Left);
                }
                else
                {
                    RobotInsert_PulloutStation_Right.InsertProductModule.DrawerIndex.Value = ((ParamDataItemInt)this.DrawerIndex).Value;
                    RobotInsert_PulloutStation_Right.InsertProductModule.DrawerPosModule.DrawerIndex.Value = ((ParamDataItemInt)this.DrawerIndex).Value;
                    if (StationBaseList.Contains(RobotInsert_PulloutStation_Left))
                        StationBaseList.Remove(RobotInsert_PulloutStation_Left);

                    if (!StationBaseList.Contains(RobotInsert_PulloutStation_Right))
                        StationBaseList.Add(RobotInsert_PulloutStation_Right);
                }

                this._isStopped = false;
                _isBtnAutoRunClick = true;

                Task.Run(() =>
                {
                    List<bool> preGoodList = new List<bool>();
                    StationBaseList.ForEach(s =>
                    {
                        if (s.StateType != Core.StateType.Running)
                        {
                            if (s.PreDoAction())
                            {
                                preGoodList.Add(true);
                            }
                            else
                            {
                                preGoodList.Add(false);
                            }
                        }
                    });

                    if (preGoodList.Count(p => p) != preGoodList.Count)
                    {
                        MessageBoxHelper.ShowError("设置硬件参数异常,启动失败!");
                        return;
                    }

                    StationBaseList.ForEach(s =>
                    {
                        if (s.StateType != Core.StateType.Running)
                        {
                            if (this._tasks.All(t => t.Status == TaskStatus.Running))
                            {
                                return;
                            }

                            this._tasks.RemoveAll(t => t.IsCompleted);
                        }
                    });

                    //Task.Run(() =>
                    //{
                    //    this._tricolourLightModule?.StartOutputTwinkle();
                    //    this._tricolourLightModule?.SetRuningState();
                    //});


                    StationBaseList.ForEach(s =>
                    {
                        if (!s.IsRunning(true))
                        {
                            StationUnRegisterEvent(s);
                            StationRegisterEvent(s);
                            var t = Task.Run(() =>
                            {
                                try
                                {
                                    s.IsAutoRun.Value = true;
                                    if (s.IsRunning()) return;
                                    while (true)
                                    {
                                        HardwareStationBase stationBase = s.NextSataion as HardwareStationBase;
                                        if ((stationBase == null) || ((stationBase != null) && (_isBtnAutoRunClick || stationBase.IsStateNormal)))
                                        {
                                            s.DoAction();
                                            Thread.Sleep(100);
                                        }

                                        if (s.IsStateStopOrErr) break;
                                    }

                                    MessageBoxHelper.ShowMessage($"{s.DisplayName}流程结束");
                                }
                                catch (Exception ex)
                                {
                                    LogHelper.LogError(ex.Message + ex.StackTrace);
                                    MessageBoxHelper.ShowError(ex.Message);
                                }
                                finally
                                {
                                    s.SetRunSignal(false);
                                }
                            });
                            this._tasks.Add(t);
                        }
                    });

                    if (this._tasks.Count > this.StationBaseList.Count)
                        throw new Exception("站模块重复启动！请点击“停止”按钮后重新启动！或请联系工程师处理！");
                });

                int count = 200;
                while (count >= 0)
                {
                    Thread.Sleep(60);
                    List<bool> list = new List<bool>();
                    this._tasks.ForEach(t =>
                    {
                        if (t.Status == TaskStatus.Running) list.Add(true);
                    });

                    if (this._isStopped)
                    {
                        this._isStopped = false;
                        break;
                    }

                    count--;
                    if (list.Count == this._tasks.Count)
                    {
                        LogHelper.Log("启动", LogType.Test);
                        MessageBoxHelper.ShowMessage("启动成功！");
                        break;
                    }
                }

                if (count <= 0) MessageBoxHelper.ShowError("启动失败！请点击“停止”按钮后，再次启动！");
            }
            catch (Exception ex)
            {
                StationBaseList.ForEach(s => s.IsAutoRun.Value = false);
                LogHelper.LogError(ex.Message + ex.StackTrace);
                throw ex;
            }
            finally
            {

                this._isBtnAutoRunClick = false;
            }


        }

        public void RunCurrentTask()
        {
            //if (this.CurrentTask != null)
            //{
            //    if (this.CurrentTask.ESLTTaskType == ESLTTaskType.Load)
            //    {
            //        this.LoadProduct();
            //    }
            //}

        }

        public ObservableCollection<SLTTask> SLTTaskList { get; set; } = new ObservableCollection<SLTTask>();

        private SLTTask _currentTask;

        public SLTTask CurrentTask
        {
            get { return _currentTask; }
            set { UpdateProperty(ref _currentTask, value); }
        }

        private void StationRegisterEvent(HardwareStationBase s)
        {
            s.StartRunEvent += S_StartRunEvent;
            s.StopRunEvent += S_StopRunEvent;
            s.PauseEvent += S_PauseEvent;
            s.ResumeEvent += S_ResumeEvent;
            s.ErrorEvent += S_ErrorEvent;
            s.WarnEvent += S_WarnEvent;
        }

        private void StationUnRegisterEvent(HardwareStationBase s)
        {
            s.StartRunEvent -= S_StartRunEvent;
            s.StopRunEvent -= S_StopRunEvent;
            s.PauseEvent -= S_PauseEvent;
            s.ResumeEvent -= S_ResumeEvent;
            s.ErrorEvent -= S_ErrorEvent;
            s.WarnEvent -= S_WarnEvent;
        }

        private void S_WarnEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.Warning(true);
            }, "S_WarnEvent", true);
        }

        private void S_ErrorEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.Error(true);
            }, "S_ErrorEvent", true);
        }

        private void S_ResumeEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.NomalRunning(true);
            }, "S_ResumeEvent", true);

        }

        private void S_PauseEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.Warning(true);
            }, "S_PauseEvent", true);

        }

        private void S_StopRunEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.Await(true);
            }, "S_StopRunEvent", true);

        }

        private void S_StartRunEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule?.NomalRunning(true);
            }, "S_StartRunEvent", true);

        }

        private bool _isStopped = false;
        public void Stop(Action action = null)
        {
            _isStopped = true;
            Task.Run(() =>
            {
                StationBaseList.ForEach(s =>
                {
                    s.IsAutoRun.Value = false;
                    s.Stop();
                });

                try
                {
                    Task.WaitAll(this._tasks.ToArray());
                    this._tasks.Clear();
                }
                catch (Exception ex)
                {
                    MessageBoxHelper.ShowMessage($"停止异常{ex.Message}");
                }
                finally
                {
                    _tricolourLightModule?.StopOutputTwinkle();
                    action?.Invoke();
                }
                LogHelper.Log("停止", LogType.Test);
                MessageBoxHelper.ShowMessage("自动运行停止！");

            });
        }

        public void Resume()
        {
            StationBaseList.ForEach(s => s.Resume());
            //DevicesManager.Instance.DeviceResume();
        }


        public void Pause()
        {
            StationBaseList.ForEach(s => s.Pause());
            //DevicesManager.Instance.DevicePause();
        }

        public void Reset()
        {
            try
            {

                foreach (var item in StationBaseList)
                {
                    item.DoActionOld1();
                }

                return;

                if (this.GetStateCount(StateType.Running) > 0)
                {
                    MessageBoxHelper.ShowMessage("请停止后，再复位");
                    return;
                }

                bool rtn = true;
                if (MessageBoxHelper.ShowYesNo($"复位功能即将开始，请确认移载X1、X2、X3轴是否与移载Z1、Z2是否有干涉，如果有请移开，点击“是”，将进行复位操作。" +
                 $"点击“否”将退出复位"))
                {
                    if (MessageBoxHelper.ShowYesNo("是否进行重新初始化硬件！(硬件异常、断电重启需要初始化硬件！)"))
                    {
                        DevicesManager.Instance.DeviceClose();
                        Thread.Sleep(1000);
                        rtn = DevicesManager.Instance.Initialize();
                    }

                    if (rtn)
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            rtn &= StationManager.Instance.IniHardware();
                            //RecipeManager.Instance.LoadCurrentRecipe();

                            rtn &= this._machineInitializationModule.IniHardware();
                            //rtn &= this._machineInitializationModule.MoveAxesToSafePos();
                            //rtn &= this._machineInitializationModule.HomeAll();
                            //MAttachStation.MoveWaittCarrayPosX();
                            MessageBoxHelper.ShowMessage($"复位成功！");
                            StationManager.Instance.MachineSate = StateType.Initialized;
                        });

                    }
                    else
                    {
                        DevicesManager.Instance.DeviceClose();
                        MessageBoxHelper.ShowError($"硬件初始化失败请检查硬件是否报警、上电后再初始化！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowMessage($"复位异常：{ex.Message}");
                DevicesManager.Instance.DeviceClose();
            }
        }

        public string PauseOrReset()
        {
            bool isPasue = false;
            string ret = "";
            try
            {

                List<bool> list = new List<bool>();
                StationBaseList.ForEach(s => { if (s.StateType == Core.StateType.Paused) list.Add(true); });
                if (list.Count == StationBaseList.Count)
                {
                    if (MessageBoxHelper.ShowYesNo("是否继续运行？"))
                    {
                        this.Resume();
                    }
                }
                else
                {
                    if (MessageBoxHelper.ShowYesNo("是否暂停？"))
                    {
                        isPasue = true;
                        this.Pause();
                    }
                }

                ret = isPasue ? "继续" : "暂停";
                return ret;
            }
            catch (Exception ex)
            {
                string message = isPasue ? "暂停" : "继续";
                MessageBoxHelper.ShowMessage($"{message}异常：{ex.Message}");
                return ret;
            }
            finally
            {

            }
        }

        public int GetStateCount(StateType type)
        {
            List<bool> list = new List<bool>();
            StationBaseList.ForEach(s => { if (s.StateType == type) list.Add(true); });
            return list.Count;
        }
    }

    public enum ESLTTaskType
    {
        [Description("无任务")]
        None = 0,
        [Description("上料")]
        Load = 1,
        [Description("下料")]
        UnLoad = 2,
        [Description("先上后下")]
        FLoadLUnLoad = 3,
        [Description("先下后上")]
        FUnLoadLLoad = 4,
    }

    public enum ERobotInsert_PulloutStationType
    {
        [Description("右侧站")]
        Right = 1,
        [Description("左侧站")]
        Left = 2,
    }
}