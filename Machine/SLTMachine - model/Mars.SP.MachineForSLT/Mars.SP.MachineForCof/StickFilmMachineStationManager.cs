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
        private string AttachStation1Name = "AttachFilmStation1";
        private string AttachStation2Name = "AttachFilmStation2";
        private string RollingStationName = "RollingStation";
        private string TapeConveyStationName = "TapeConveyStation";
        private string RecheckCofStationName = "RecheckCofStation";
       // private string StackStationName = "StackStation";
        //public AttachCOFStation AttachCOFStation1;
        //public AttachCOFStation AttachCOFStation2;
        //public TapeConveyStation TapeConveyStation;
        //public RecheckCofStation RecheckCofStation;
        //public RollingStation  RollingStation;
        //public RollStaion MRecheckStation;
        // public ReCheckStation MStackStation;

        public List<HardwareStationBase> StationBaseList = new List<HardwareStationBase>();
        public List<IStation> StationBaseListExceptTapeConvey = new List<IStation>();

        private List<Task> _tasks = new List<Task>();

        private MachineInitializationModuleForSLT _machineInitializationModule => ModuleManager.Instance.MachineInitialization as  MachineInitializationModuleForSLT;
        private FourColourLightModule _tricolourLightModule => ModuleManager.Instance.TricolourLightModule as FourColourLightModule;

        public event Func<bool> FeedTapeEvent;
        public event Func<bool> PreTapeMoveFunc;
        public event Func<bool> PreTapePositioningEvent;
        public event Func<HWindow, double> GetAttach1XOffset;
        public event Func<HWindow, double> GetRecheckXOffset;

        public bool FeedTapeAction() => FeedTapeEvent?.Invoke() ?? false;
        public double Attach1XOffset(HWindow hWindow) => GetAttach1XOffset?.Invoke(hWindow) ?? double.NaN;
        public double RecheckXOffset(HWindow hWindow) => GetRecheckXOffset?.Invoke(hWindow) ?? double.NaN;
        //public double TapeMoveDistance
        //{
        //    get
        //    {
        //        int n = 0;
        //        if (this.AttachCOFStation1.EnbleAttach) n++;
        //        if (this.AttachCOFStation2.EnbleAttach) n++;
        //        return n * this._machineInitializationModule.Tape.Width.Value* this._machineInitializationModule.Tape.TapePitch.Value;
        //    }
        //}
        //public double TapeMoveProductCount
        //{
        //    get
        //    {
        //        int n = 0;
        //        if (!this.AttachCOFStation1.EnableUpAttach.Value && this.AttachCOFStation2.EnableUpAttach.Value &&
        //           this.AttachCOFStation1.EnableDownAttach.Value && !this.AttachCOFStation2.EnableDownAttach.Value)
        //            return 1;
        //        if (this.AttachCOFStation1.EnableUpAttach.Value && !this.AttachCOFStation2.EnableUpAttach.Value &&
        //           !this.AttachCOFStation1.EnableDownAttach.Value && this.AttachCOFStation2.EnableDownAttach.Value)
        //            return 1;
        //        if (this.AttachCOFStation1.EnbleAttach) n++;
        //        if (this.AttachCOFStation2.EnbleAttach) n++;
        //        return n;
        //    }
        //}


        public bool IsPreTapeMoveOk => PreTapeMoveFunc?.Invoke() ?? false;
        public bool PreTapePositioning() => PreTapePositioningEvent?.Invoke() ?? false;
        public Tape Tape => _machineInitializationModule.Tape;

        private string _currentRecipeName;
        public string CurrentRecipeName
        {
            get { return _currentRecipeName; }
            set { UpdateProperty(ref _currentRecipeName, value); }
        }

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
            RecipeManager.Instance.LoadCurrentRecipeEvent += Instance_LoadCurrentRecipeEvent; ;
        }

        private void Instance_LoadCurrentRecipeEvent()
        {
            Initialize();
        }

        public void Initialize()
        {
            //AttachCOFStation1 = StationManager.Instance.GetStationByName(AttachStation1Name) as AttachCOFStation;
            //AttachCOFStation2 = StationManager.Instance.GetStationByName(AttachStation2Name) as AttachCOFStation;
            //RollingStation = StationManager.Instance.GetStationByName(RollingStationName) as RollingStation;
            //RecheckCofStation = StationManager.Instance.GetStationByName(RecheckCofStationName) as RecheckCofStation;

            //TapeConveyStation = StationManager.Instance.GetStationByName(TapeConveyStationName) as TapeConveyStation;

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
        }



        private void IniModuleRegisterEvent(MachineInitializationModule iniModule)
        {
            iniModule.StartAutoRunEvent += IniModule_StartAutoRunEvent;
            iniModule.StopAutoRunEvent += IniModule_StopAutoRunEvent;
            iniModule.PauseEvent += IniModule_PauseEvent;
            iniModule.ResumeEvent += IniModule_ResumeEvent;
            iniModule.ResetEvent += IniModule_ResetEvent;
        }

        private void IniModuleUnRegisterEvent(MachineInitializationModule iniModule)
        {
            iniModule.StartAutoRunEvent -= IniModule_StartAutoRunEvent;
            iniModule.StopAutoRunEvent -= IniModule_StopAutoRunEvent;
            iniModule.PauseEvent -= IniModule_PauseEvent;
            iniModule.ResumeEvent -= IniModule_ResumeEvent;
            iniModule.ResetEvent -= IniModule_ResetEvent;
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
                this._isStopped = false;
                _isBtnAutoRunClick = true;

                if (_machineInitializationModule.Tape.FPCCollection.Count > 0)
                {
                    //if (MessageBoxHelper.ShowYesNo("是否清空产品列表？"))
                    //{
                    //    _machineInitializationModule.Tape.FPCCollection.Clear();
                    //}

                    if (MessageBoxHelper.ShowYesNo("是否重新初始化列表？"))
                    {
                        _machineInitializationModule.Tape.FPCCollectionClear();

                        for (int i = 0; i < 28; i++)
                        {
                            FPC fpc = new FPC();
                            fpc.IsPreCheckOK = true;
                            _machineInitializationModule.Tape.FPCCollection.Add(fpc);
                        }

                        //for (int i = 0; i < 20; i++)
                        //{
                        //    FPC fpc = new FPC();
                        //    fpc.IsPreCheckOK = true;
                        //    _machineInitializationModule.Tape.FPCCollection.Add(fpc);
                        //}
                    }
                }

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

                Task.Run(() =>
                {
                    this._tricolourLightModule?.StartOutputTwinkle();
                    this._tricolourLightModule?.SetRuningState();
                });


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
                        MessageBoxHelper.ShowMessage("启动成功！");
                        break;
                    }
                }

                if (count <= 0) MessageBoxHelper.ShowError("启动失败！请点击“停止”按钮后，再次启动！");
            }
            catch (Exception ex)
            {
                LogHelper.LogError(ex.Message + ex.StackTrace);
                throw ex;
            }
            finally
            {
                this._isBtnAutoRunClick = false;
            }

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
                _tricolourLightModule.Warning(true);
            }, "S_WarnEvent", true);
        }

        private void S_ErrorEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule.Error(true);
            }, "S_ErrorEvent", true);
        }

        private void S_ResumeEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule.NomalRunning(true);
            }, "S_ResumeEvent", true);
         
        }

        private void S_PauseEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule.Warning(true);
            }, "S_PauseEvent", true);
          
        }

        private void S_StopRunEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule.Await(true);
            }, "S_StopRunEvent", true);
         
        }

        private void S_StartRunEvent(string obj)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _tricolourLightModule.NomalRunning(true);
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
}