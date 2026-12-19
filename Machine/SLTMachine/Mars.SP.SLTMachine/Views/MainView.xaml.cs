using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MachineForSLT;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Mars.SP.Vision.TwoDView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Net.Mime.MediaTypeNames;
using Color = System.Windows.Media.Color;

namespace Mars.SP.SLTMachine
{
    /// <summary>
    /// MainView.xaml 的交互逻辑
    /// </summary>
    public partial class MainView
    {

        HWindow _amrUpCamWindow => AMRUpCamHSmartWindowControl.HalconWindow;
        HWindow _armDownCamWindow => AMRDownCamHSmartWindowControl.HalconWindow;
        HWindow _robotUpCamWindow => RobotUpCamHSmartWindowControl.HalconWindow;

        public StickFilmMachineStationManager stationManager => StickFilmMachineStationManager.Instance;

        public ObservableCollection<IDeviceComponent> IOBasesCollection = new ObservableCollection<IDeviceComponent>();
        public MachineInitializationModuleForSLT MachineInitializationModule => ModuleManager.Instance.MachineInitialization as MachineInitializationModuleForSLT;
        public MachineParamModule MachineParamModule => ModuleManager.Instance.MachineParam;
        public ObservableCollection<IStation> StationsCollection { get; set; } = new ObservableCollection<IStation>();
        private TricolourLightModule _tricolourLightModule => ModuleManager.Instance.TricolourLightModule;

        public ObservableCollection<SLTTask> TasksCollection => StickFilmMachineStationManager.Instance.SLTTaskList;

        private SLTTask _currentTask;
        public SLTTask CurrentTask
        {
            get => _currentTask;
            set => UpdateProperty(ref this._currentTask, value);
        }

        private bool _isFanOpen = false;
        public bool IsFanOpen
        {
            get => this._isFanOpen;
            set => UpdateProperty(ref this._isFanOpen, value);
        }

        private bool _autoRunBtnEnable = true;
        public bool AutoRunBtnEnable
        {
            get => this._autoRunBtnEnable;
            set => UpdateProperty(ref this._autoRunBtnEnable, value);
        }

        private bool _initializeBtnEnable = true;
        public bool InitializeBtnEnable
        {
            get => this._initializeBtnEnable;
            set => UpdateProperty(ref this._initializeBtnEnable, value);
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

        private bool _resetBtnEnable = true;
        public bool ResetBtnEnable
        {
            get => this._resetBtnEnable;
            set => UpdateProperty(ref this._resetBtnEnable, value);
        }

        private Tape Tape => MachineInitializationModule?.Tape;
        //private ObservableCollection<FilmItem> _filmItems = new ObservableCollection<FilmItem>();
        public MainView()
        {
            InitializeComponent();

            //hrj0708,需要获取相机图片大小
            double width500w = 2448, height500w = 2048;
            SetHWindowSize(AMRUpCamHSmartWindowControl, width500w, height500w);
            SetHWindowSize(RobotUpCamHSmartWindowControl, width500w, height500w);

            double width1200w = 4024, height1200w = 3036;

            double width2500w = 5120, height2500w = 5120;
            SetHWindowSize(AMRDownCamHSmartWindowControl, width2500w, height2500w);


            StationManager.Instance.MachineInitializedEvent += Instance_MachineInitializedEvent;
            StickFilmMachineStationManager.Instance.IniEvent += Instance_IniEvent;
            this.DataContext = this;

        }

        private void Instance_IniEvent()
        {
            //var a = TasksCollection;
            var b = CurrentTask;

            //this.Dispatcher.Invoke(new Action(() => {
            //    StickFilmMachineStationManager.Instance.SLTTaskList.ToList().ForEach(task =>
            //    {
            //        TasksCollection.Add(task);
            //    });
            //}));
           
        }


        private void MainView_Loaded(object sender, RoutedEventArgs e)
        {
            
        }

        private void Instance_MachineInitializedEvent()
        {
            this.AutoRunBtnEnable = StationManager.Instance.MachineSate == StateType.Initialized;
  
        }

        private void SetHWindowSize(HSmartWindowControlWPF hSmartWindowControl, double width, double height)
        {
            hSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            hSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
        }

        private void AutoRun_Btn_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                this.AutoRunBtnEnable = false;
                BtnClickLog(sender);
                SetModuleWindow();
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

                if (!this.MachineInitializationModule.CheckStartRunInput())
                    return;

               // if (stationManager.MFeedStation.IsOpenForeVisionCheck.Value || stationManager.MRecheckStation.IsOpenRecheck.Value)
                {
                    //bool isVisionTcpClient = this.MachineInitializationModule.CheckTcpClientConnect();
                    //if (!isVisionTcpClient)
                    //{
                    //    this.MachineInitializationModule.TcpClientConnect();
                    //}

                    //if (!isVisionTcpClient && !this.MachineInitializationModule.CheckTcpClientConnect())
                    //{
                    //    // string mes = stationManager.MFeedStation.IsOpenForeVisionCheck.Value ? "视觉预检已开启!，" : string.Empty;
                    //    // mes += stationManager.MRecheckStation.IsOpenRecheck.Value ? "视觉复检已开启！" : string.Empty;
                    //    // MessageBoxHelper.ShowMessage($"视觉系统未链接已断开！{mes}请确认，即将退出。");
                    //    return;
                    //}
                }
                SetModuleWindow();
                stationManager.AutoRun();

                
                this.StationsCollection.Clear();
                stationManager.StationBaseList.ForEach(station => { this.StationsCollection.Add(station); });

            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
            finally
            {
                this.ResetBtnEnable = false;
                this.PauseOrResetBtnEnable = true;
                this.AutoRunBtnEnable = true;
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

        public void SetModuleWindow()
        {
            stationManager.AMRStation.AGVFeedGetPutProductModule.SourceTrayPositionModule.SetHWindow(this._amrUpCamWindow, this._amrUpCamWindow);
            stationManager.AMRStation.AGVFeedGetPutProductModule.SetScanCodeWindow(this._amrUpCamWindow);
            stationManager.AMRStation.AGVOutFeedGetPutProductModule.TargetTrayPositionModule.SetHWindow(this._amrUpCamWindow, this._amrUpCamWindow);
            stationManager.AMRStation.AGVOutFeedGetPutProductModule.SetScanCodeWindow(this._amrUpCamWindow);
            stationManager.RobotInsert_PulloutStation_Right.PositionTrayMoveModule.SetHWindow(this._robotUpCamWindow, this._robotUpCamWindow);
            stationManager.RobotInsert_PulloutStation_Right.InsertProductModule.DownCamLocateModule.SetHWindow(this._armDownCamWindow);
            stationManager.RobotInsert_PulloutStation_Left.PositionTrayMoveModule.SetHWindow(this._robotUpCamWindow, this._robotUpCamWindow);
            stationManager.RobotInsert_PulloutStation_Left.InsertProductModule.DownCamLocateModule.SetHWindow(this._armDownCamWindow);
        }

        private void Pause_ReStart_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                BtnClickLog(sender);
                this.PauseOrResetBtnEnable = false;
                Button button = sender as Button;
                button.Content = stationManager.PauseOrReset();
                this.PauseOrResetBtnEnable = true;
            }, "暂停", true);
        }

        private void Reset_Btn_Click(object sender, RoutedEventArgs e)
        {
            BtnClickLog(sender);
            Task.Run(() =>
            {
                stationManager.Reset();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                BtnClickLog(sender);
                this.AutoRunBtnEnable = false;
                if (MessageBoxHelper.ShowYesNo("是否停止运行？"))
                {
                    this.ResetBtnEnable = true;
                    this.PauseOrResetBtnEnable = false;
                    stationManager.Stop(() =>/* this.Dispatcher.Invoke(() => */this.AutoRunBtnEnable = true/*)*/);
                }
            }, "停止", true);
        }

        private void Fan_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                ToggleButton toggleButton = sender as ToggleButton;
                bool isChecked = (bool)toggleButton.IsChecked;
                MachineInitializationModule.OpenFan(isChecked);
            }, "风扇开关", true);
        }

        private void SunLigt_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                ToggleButton toggleButton = sender as ToggleButton;
                bool isChecked = (bool)toggleButton.IsChecked;
                MachineInitializationModule.OpenSunLight(isChecked);
            }, "日灯开关", true);
        }

        private void ClearYields_Btn_Click(object sender, RoutedEventArgs e)
        {
            MachineParamModule?.YieldReset();
        }

        int i = 5;
        private void Test_Btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                //test();
                //string Key = "1eb90e90-57ee-4b70-bb93-1848e02002aa";
                //string b = DesSha256Encryption.EncryptWithSha256Key("ssicon123", Key);
                //string a = DesSha256Encryption.DecryptWithSha256Key(b, Key);
                //var data = DateTime.Now.ToString();
                //InputWindow inputWindow = new InputWindow();
                //ParamDataItemString paramDataItemString=new ParamDataItemString() { Label = "Test" };
                //inputWindow.ParamDataItem = paramDataItemString;
                //if ((bool)inputWindow.ShowDialog())
                //{
                //    string a = paramDataItemString.Value;
                //}

                //MWindow mWindow = new MWindow() { Width = 1200, Height = 800 };
                //var halconModelView = new HalconModelView() { };
                //halconModelView.Loaded += HalconModelView_Loaded;
                //mWindow.Content = halconModelView;
                //mWindow.Loaded += MWindow_Loaded;
                //mWindow.Show();


                //MWindow mWindow = new MWindow() { Width = 1200, Height = 800 };
                //DrawingSimpleMeasureGeometry drawingSimpleMeasureGeometry = new DrawingSimpleMeasureGeometry() { };
                //drawingSimpleMeasureGeometry.Loaded += (s,e1)=> { drawingSimpleMeasureGeometry.LoadImage("D:\\img1.bmp"); };

                //mWindow.Content = drawingSimpleMeasureGeometry;
                //mWindow.Show();

              
            }
            catch (Exception ex)
            {
            }

        }

        private void DrawingSimpleMeasureGeometry_Loaded(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private bool test()
        {
            // 使用方法
            var obj1 = new WorkerObject();
            var obj2 = new WorkerObject();

            // 模拟多次触发执行
            for (int i = 0; i < 5; i++)
            {
                obj1.StartWork();
                obj2.StartWork();
                Thread.Sleep(500); // 模拟触发间隔
            }

            return true;
        }

        private void HalconModelView_Loaded(object sender, RoutedEventArgs e)
        {
            HalconModelView halconModelView = sender as HalconModelView;
            halconModelView.CreateModelParameter.RegisterDataChangeEvent();
            SetModuleWindow();
        }

        //private void Test_Btn_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        MWindow mWindow = new MWindow() { Width = 800, Height = 800 };
        //        var drawobjwpf = new DrawingObjectsWPF() { IsOneObject = true, IsShowToolBar = false };
        //        drawobjwpf.Loaded += Drawobjwpf_Loaded;
        //        drawobjwpf.Unloaded += Drawobjwpf_Unloaded;
        //        mWindow.Content = drawobjwpf;
        //        mWindow.Loaded += MWindow_Loaded;
        //        mWindow.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //    }

        //}

        double row, col, phi;
        private void Drawobjwpf_Unloaded(object sender, RoutedEventArgs e)
        {
            DrawingObjectsWPF drawingObjectsWPF = sender as DrawingObjectsWPF;
            if (drawingObjectsWPF.hDrawObjs.Count > 0)

            {
                HRectangle2 hRectangle2 = drawingObjectsWPF.hDrawObjs[0] as HRectangle2;
                row = hRectangle2.row;
                col = hRectangle2.column;
                phi = hRectangle2.phi;
            }

        }

        private void CloseBuzzerBtn_Click(object sender, RoutedEventArgs e)
        {
            this._tricolourLightModule.BuzzerTwinkle(false);
        }

        private void RunCurrentTask_Btn_Click(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    if (StickFilmMachineStationManager.Instance.CurrentTask != null)
            //    {
            //        if (!MessageBoxHelper.ShowYesNo("是否运行当前任务！")) return;
            //    }
            //    else
            //    {
            //        MessageBoxHelper.ShowMessage("请选择任务！");
            //        return;
            //    }
            //    this.SetModuleWindow();
            //    stationManager.RunCurrentTask();

            //}
            //catch (Exception ex)
            //{
            //    MessageBoxHelper.ShowYesNo(ex.Message + ex.InnerException?.Message);
            //}
            //finally
            //{
            //    stationManager.StationBaseList.ForEach(t =>
            //    {
            //        t.IsAutoRun.Value = false;
            //    });
            //}
        }

        private void MoveRobotToSafePos_Click(object sender, RoutedEventArgs e)
        {
            string s = ((Button)sender).Content.ToString();
            ErrorProcessHelper.AsynCatchAndShowResultMessage(
                () => stationManager.RobotInsert_PulloutStation_Right.MoveToRobotSafePos(), s, true);
        }

        private void MoveAGVAxisToSafePos_Click(object sender, RoutedEventArgs e)
        {
            string s = ((Button)sender).Content.ToString();
            ErrorProcessHelper.AsynCatchAndShowResultMessage(
                () => stationManager.AMRStation.MoveToAGVAxisSafePos(), s, true);
        }

        private void Initialize_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBoxHelper.ShowYesNo("是否进行重新初始化硬件！(硬件异常、断电重启需要初始化硬件！)"))
            {
                DevicesManager.Instance.DeviceClose();
                Thread.Sleep(1000);
                bool state = DevicesManager.Instance.Initialize();

                if (state)
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        state &= StationManager.Instance.IniHardware();
                        //RecipeManager.Instance.LoadCurrentRecipe();

                        state &= this.MachineInitializationModule.IniHardware();
                        //rtn &= this._machineInitializationModule.MoveAxesToSafePos();
                        //rtn &= this._machineInitializationModule.HomeAll();
                        //MAttachStation.MoveWaittCarrayPosX();
                        MessageBoxHelper.ShowMessage($"初始化成功！");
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

        private void Drawobjwpf_Loaded(object sender, RoutedEventArgs e)
        {
            DrawingObjectsWPF drawingObjectsWPF = sender as DrawingObjectsWPF;
            drawingObjectsWPF.AddNewRectangle2(new HRectangle2() { row = 1000, column = 1200, phi = 90 / 180.0 * Math.PI, length1 = 498, length2 = 183 });
        }

        private void MWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //throw new NotImplementedException();
        }
    }

    public class WorkerObject
    {
        private bool _isRunning = false;
        private readonly object _lockObj = new object();

        public void StartWork()
        {
            lock (_lockObj)
            {
                // 检查当前状态，如果正在运行，则直接返回
                if (_isRunning)
                {
                    Console.WriteLine("对象正在运行，跳过此次执行。");
                    return;
                }
                // 设置为运行状态
                _isRunning = true;
            }

            // 在Task中执行实际工作
            Task.Run(async () =>
            {
                try
                {
                    // 模拟实际工作
                    await Task.Delay(2000);
                    Console.WriteLine($"对象 {this.GetHashCode()} 完成工作。");
                }
                finally
                {
                    // 无论成功与否，最终必须重置状态
                    lock (_lockObj)
                    {
                        _isRunning = false;
                    }
                }
            });
        }
    }

    public static class DispatcherHelper
    {
        [SecurityPermissionAttribute(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
        public static void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(ExitFrames), frame);
            try { Dispatcher.PushFrame(frame); }
            catch (InvalidOperationException) { }
        }
        private static object ExitFrames(object frame)
        {
            ((DispatcherFrame)frame).Continue = false;
            return null;
        }
    }
}
