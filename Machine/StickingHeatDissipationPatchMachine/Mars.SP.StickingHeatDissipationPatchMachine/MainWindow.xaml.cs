using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.StickingHeatDissipationPatchMachine
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow():base()
        {
            InitializeComponent();
            this.DataContext = this;
            RecipeManager.Instance.LoadCurrentRecipeEvent += Instance_LoadCurrentRecipeEvent;
        }

        private System.Timers.Timer _timer = new System.Timers.Timer();
        Stopwatch stopwatch = new Stopwatch();

        private MUserControl _currentView;
        public MUserControl CurrentView
        { 
            get {return _currentView;}
            set
            {
                UpdateProperty(ref _currentView, value);
            }
        }
        
        private MainView _mainView;
        private DebugView _debugView;
        private ModuleManageView _moduleManageView;
        private HistoricalDataView _historicalDataView;

        private bool _isShowPopupBoxBtn = true;
        public bool IsShowPopupBoxBtn
        {
            get {  return _isShowPopupBoxBtn; }
            set { UpdateProperty(ref _isShowPopupBoxBtn, value); }
        }

        private void MWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // this._mainView = new MainView();

            //this.CurrentView = this._mainView;
          this.Closing += MWindow_Closing;
        }

        private void Instance_LoadCurrentRecipeEvent()
        {
            this.Dispatcher.Invoke(() =>
            {
                this._mainView = new MainView();
                this.CurrentView = this._mainView;
                this._debugView = new DebugView();
            });
        }

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void HomeView_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._timer?.Close();
            if (this._mainView == null) this._mainView = new MainView();
            this._mainView.SetModuleWindow();
            this.CurrentView = this._mainView;
            IsShowPopupBoxBtn = true;
        }

        private MotionCardBase _motionCardBase;
        private void DebugView_Btn_Click(object sender, RoutedEventArgs e)
        {
            IsShowPopupBoxBtn = false;

            if (this._debugView == null)
            {
                this._debugView = new DebugView();
            }

            this.CurrentView = this._debugView;
            _motionCardBase = DevicesManager.Instance.Devices.FirstOrDefault(d => d is MotionCardBase) as MotionCardBase;
            if ((_motionCardBase != null) && (_motionCardBase.DeviceState == EDeviceState.Initialized) &&
                (StationManager.Instance.CountStationState(Core.StateType.Running) <= 1))
            {
                this._timer = new Timer();
                this._timer.Interval = 200;
                this._timer.Elapsed += Timer_Elapsed;
                this._timer.Start();
            }
        }

        private void HistoricalDataView_Btn_Click(object sender, RoutedEventArgs e)
        {
            IsShowPopupBoxBtn = false;
            this._timer?.Close();
            if (this._historicalDataView == null) this._historicalDataView = new HistoricalDataView();
            this.CurrentView = this._historicalDataView;
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {

                stopwatch.Restart();
                for (int i = 0; i < this._motionCardBase.deviceParam.DigitInputs.Count; i++)
                {
                    var item = this._motionCardBase.deviceParam.DigitInputs[i];
                    item.GetInput(out bool value);
                    item.Value = value;
                }

                foreach (var item in this._motionCardBase.deviceParam.Axes)
                {
                    AxisStatus axisStatus = new AxisStatus();
                    item.GetAxisStatus(out axisStatus);
                    item.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;
                    item.AxisParam.AxisStatus.InPos = axisStatus.InPos;
                    item.AxisParam.AxisStatus.SvOn = axisStatus.SvOn;
                    item.AxisParam.AxisStatus.Pel = axisStatus.Pel;
                    item.AxisParam.AxisStatus.Org = axisStatus.Org;
                    item.AxisParam.AxisStatus.Mel = axisStatus.Mel;
                    item.AxisParam.AxisStatus.Moving = axisStatus.Moving;
                    //item.AxisParam.AxisStatus = axisStatus;
                    item.GetEncRule(out double ruler);
                    item.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
                    //if(item.Name=="上料Y轴")
                    //        { Debug.WriteLine($"上料Y轴Pel:{item.AxisParam.AxisStatus.Pel}") ; };
                }

                for (int i = 0; i < this._motionCardBase.deviceParam.AnalogInputs.Count; i++)
                {
                    var item = this._motionCardBase.deviceParam.AnalogInputs[i];
                    item.GetInput(out double value);
                    item.Value = value;
                }
                stopwatch.Stop();
                //Debug.WriteLine($"io，轴状态刷新耗时(ms){stopwatch.ElapsedMilliseconds}");
                //foreach (var item in )
                //{
                //    item.GetInput(out bool value);
                //    item.Value = value;
                //}
            }
            catch (Exception)
            {

            }

            //this._motionCardBase.deviceParam.DigitInputs.ForEach(d => d.GetInput(out bool b));
        }

        private void MWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!MessageBoxHelper.ShowYesNo("是否退出软件！"))
            {
                e.Cancel = true;
            }
        }

        private void ChangeAuthor_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Title = "角色切换";
            if ((bool)loginWindow.ShowDialog())
            {
                AuthorityManager.Instance.CurrentUser = loginWindow.EnumUser;
                GlobalParamHelper.Instance.OnLoginEvent();
            }
        }

        private void ModuleManage_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (this._moduleManageView == null)
            {
                this._moduleManageView = new ModuleManageView();

            }

            this.CurrentView = this._moduleManageView;
        }
    }
}
