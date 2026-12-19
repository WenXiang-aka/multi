using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Collections.Specialized.BitVector32;

namespace Mars.SP.Machine2510
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView 
    {
        public MainView()
        {
            InitializeComponent();

            this._stationManager.LoadedEvent += StationManager_LoadedEvent;
            this.DataContext = this;
        }

        private bool _isStopped = false;
        private bool _isBtnAutoRunClick = true;
        public List<HardwareStationBase> StationBaseList = new List<HardwareStationBase>();

        private List<Task> _tasks = new List<Task>();

        private bool _autoRunBtnEnable = true;
        public bool AutoRunBtnEnable
        {
            get => this._autoRunBtnEnable;
            set => UpdateProperty(ref this._autoRunBtnEnable, value);
        }

        private bool _pauseOrResetBtnEnable = false;
        public bool PauseOrResetBtnEnable
        {
            get => this._pauseOrResetBtnEnable;
            set => UpdateProperty(ref this._pauseOrResetBtnEnable, value);
        }

        private bool _stopBtnEnable = true;
        public bool StopBtnEnable
        {
            get => this._stopBtnEnable;
            set => UpdateProperty(ref this._stopBtnEnable, value);
        }
        private void StationManager_LoadedEvent()
        {
            foreach (var item in _stationManager.StationList)
            {
                StationBaseList.Add((HardwareStationBase)item);
            }
        }

        private void AutoRun_Btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.AutoRunBtnEnable = false;
                BtnClickLog(sender);
                if (StationManager.Instance.IsAllRuning())
                {
                    string str = "自动运行已启动，请勿重新点击！";
                    LogHelper.LogWarning(str);
                    MessageBoxHelper.ShowYesNo(str);
                    return;
                }
                else
                {
                    if (!MessageBoxHelper.ShowYesNo("是否启动自动运行！")) return;
                }

                this.AutoRun();

            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
            finally
            {
                this.PauseOrResetBtnEnable = true;
                this.AutoRunBtnEnable = true;
            }
        }

   
        private StationManager _stationManager => StationManager.Instance;
        public void AutoRun()
        {
            try
            {
                this._isStopped = false;
                _isBtnAutoRunClick = true;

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


                StationBaseList.ForEach(s =>
                {
                    if (!s.IsRunning(true))
                    {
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
        private void BtnClickLog(object sender)
        {
            Button btn = (Button)sender;
            if (btn != null)
            {
                LogHelper.LogManualOperate($"点击{btn.Content}按钮");
            }
        }


        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                BtnClickLog(sender);
                this.AutoRunBtnEnable = false;
                if (MessageBoxHelper.ShowYesNo("是否停止运行？"))
                {
                    this.PauseOrResetBtnEnable = false;
                    this.Stop(() =>/* this.Dispatcher.Invoke(() => */this.AutoRunBtnEnable = true/*)*/);
                }
            }, "停止", true);
        }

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
                    action?.Invoke();
                }

                MessageBoxHelper.ShowMessage("自动运行停止！");

            });
        }
        private void Test_Btn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
