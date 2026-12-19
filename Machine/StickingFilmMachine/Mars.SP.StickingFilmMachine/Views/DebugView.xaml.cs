using Mars.SP.Calibration.Core;
using Mars.SP.Calibration.View;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Mars.SP.Vision.Core.Calib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.StickingFilmMachine
{
    /// <summary>
    /// DebugView.xaml 的交互逻辑
    /// </summary>
    public partial class DebugView
    {
        public DebugView()
        {
            InitializeComponent();
            this.DataContext = this;
            RecipeManager.Instance.LoadCurrentRecipeEvent += Instance_LoadCurrentRecipeEvent;
            GlobalParamHelper.Instance.LoginEvent += Instance_LoginEvent;

            CameraCalibManager.Instance.Load();
            _suckerCalib = CameraCalibManager.Instance.GetCalibByName("AttachSuckerCalib") as SuckerCalib;

            Ini();
        }

        private void Instance_LoginEvent()
        {
            this.RefershModulesByAuthor();
        }

        private void Instance_LoadCurrentRecipeEvent()
        {
            this.Ini();
        }


        private System.Timers.Timer _timer = new System.Timers.Timer();
        TrayModule filmTrayModule = null;
        TrayModule trayModule = null;
        TrayModule ngtrayModule = null;
        TrayModule oktrayModule = null;
        MachineParamModule machineParamModule = null;
        MachineInitializationModule machineInitializationModule = null;
        TricolourLightModule tricolourLightModule = null;
        SuckerCalib _suckerCalib = null;
        public void Ini()
        {
            #region create
            // StationManager.Instance.StationList.ForEach(station => { Stations.Add(station); } );
            // TrayModule trayModule = new TrayModule();
            // trayModule.Name = "ProductTray";
            // trayModule.DisplayName = "产品Tray盘信息";
            // trayModule.Create();
            //ModuleManager.Instance.Add(trayModule);

            //TrayModule oktrayModule = new TrayModule();
            //oktrayModule.Name = "OKProductTray";
            //oktrayModule.DisplayName = "OK产品Tray盘信息";
            //oktrayModule.Create();
            //ModuleManager.Instance.Add(oktrayModule);

            //TrayModule ngtrayModule = new TrayModule();
            //ngtrayModule.Name = "NGProductTray";
            //ngtrayModule.DisplayName = "NG产品Tray盘信息";
            //ngtrayModule.Create();
            //ModuleManager.Instance.Add(ngtrayModule);

            // TrayModule filmTray = new TrayModule();
            // filmTray.Name = "FilmTray";
            // filmTray.DisplayName = "膜供料器信息";
            // filmTray.Create();
            // ModuleManager.Instance.Add(filmTray);
            // ModuleManager.Instance.Save();

            //MachineParamModule machineParamModule = new MachineParamModule();
            //machineParamModule.Name = "MachineParam";
            //machineParamModule.DisplayName = "设备参数";
            //machineParamModule.Create();
            //ModuleManager.Instance.Add(machineParamModule);
            //ModuleManager.Instance.Save();

            //MachineInitializationModule machineInitializationModule = new MachineInitializationModule();
            //machineInitializationModule.Name = "MachineInitializationModule";
            //machineInitializationModule.HomeAxisNameList = new List<string>() { "下料升降轴", "上料升降轴", "贴膜Y轴", "贴膜U轴", "补料U轴", "移载X1轴", "移载X2轴", "移载X3轴", "移载升降1轴", "移载升降2轴" };
            //machineInitializationModule.SafePosAxisNameList = new List<string>() { "上料Z轴", "贴膜Z轴", "补料Z轴", "下料Z轴", };
            //machineInitializationModule.OutPutsNameAndState = new List<IONameAndState>
            //{
            //    new IONameAndState(){ Name="离子风扇控制0", State=true},
            //    new IONameAndState(){ Name="离子风扇控制1", State=true},
            //    new IONameAndState(){ Name="模组吸尘", State=true},

            //};

            //machineInitializationModule.DisplayName = "初始化模块";
            //machineInitializationModule.Create();
            //ModuleManager.Instance.Add(machineInitializationModule);
            //ModuleManager.Instance.Save();



            //TricolourLightModule tricolourLightModule = new TricolourLightModule();
            //tricolourLightModule.Name = "TricolourLightModule";
            //tricolourLightModule.DisplayName = "三色灯";
            //tricolourLightModule.GreenLightOutputName = "三色绿灯";
            //tricolourLightModule.YellowLightOutputName = "三色黄灯";
            //tricolourLightModule.RedLightOutputName = "三色红灯";
            //tricolourLightModule.BuzzerOutputName = "三色蜂鸣器";
            //ModuleManager.Instance.Add(tricolourLightModule);
            //ModuleManager.Instance.Save();

            #endregion

            string filmTray = "FilmTray";
            filmTrayModule = ModuleManager.Instance.GetModuleByName(filmTray) as TrayModule;
            filmTrayModule?.Initialize();

            string productTray = "ProductTray";
            trayModule = ModuleManager.Instance.GetModuleByName(productTray) as TrayModule;
            trayModule?.Initialize();

            string NGProductTray = "NGProductTray";
            ngtrayModule = ModuleManager.Instance.GetModuleByName(NGProductTray) as TrayModule;
            ngtrayModule?.Initialize();

            string OKProductTray = "OKProductTray";
            oktrayModule = ModuleManager.Instance.GetModuleByName(OKProductTray) as TrayModule;
            oktrayModule?.Initialize();

            string machineParam = "MachineParamModule";
            machineParamModule = ModuleManager.Instance.GetModuleByName(machineParam) as MachineParamModule;
            machineParamModule?.Initialize();

            string machineInitialization = "MachineInitializationModule";
            machineInitializationModule = ModuleManager.Instance.GetModuleByName(machineInitialization) as MachineInitializationModule;
            //machineInitializationModule.IniHardware();
            if (machineInitializationModule != null) machineInitializationModule.EnumUser = EnumUser.Administrator;
            machineInitializationModule?.Initialize();

            string tricolourLightModuleName = "TricolourLightModule";
            tricolourLightModule = ModuleManager.Instance.GetModuleByName(tricolourLightModuleName) as TricolourLightModule;
            if (tricolourLightModule != null) tricolourLightModule.EnumUser = EnumUser.Administrator;
            tricolourLightModule?.IniHardware();
            tricolourLightModule?.Initialize();

            this.RefershModulesByAuthor();

        }

        private void RefershModulesByAuthor()
        {
            this.Modules.Clear();
            if (filmTrayModule != null)
            {
                List<IModule> modules = new List<IModule>();
                modules.Add(filmTrayModule);
                modules.Add(trayModule);
                modules.Add(oktrayModule);
                modules.Add(ngtrayModule);
                modules.Add(machineParamModule);
                modules.Add(machineInitializationModule);
                modules.Add(tricolourLightModule);

                foreach (IModule module in modules)
                {
                    if (module.EnumUser <= AuthorityManager.Instance.CurrentUser)
                        this.Modules.Add(module);
                }

                this.Stations.Clear();
                StickFilmMachineStationManager.Instance.StationBaseList.ForEach(station => { this.Stations.Add(station); });
            }
        }

        private MUserControl mUserControl;
        public MUserControl MUserControl
        {
            get { return mUserControl; }
            set { UpdateProperty(ref mUserControl, value); }
        }
        private IStation _mStation;
        public IStation Station
        {
            get { return _mStation; }
            set
            {
                UpdateProperty(ref _mStation, value);
                if (value != null)
                {
                    this.MUserControl = value.DemoUIBase;
                    Module = null;
                }
            }
        }

        private IModule _module;
        public IModule Module
        {
            get { return _module; }
            set
            {
                UpdateProperty(ref _module, value);
                if (value != null)
                {
                    this.MUserControl = value.DemoUIBase;
                    Station = null;
                }
            }
        }

        public ObservableCollection<IStation> Stations { get; set; } = new ObservableCollection<IStation>();

        public ObservableCollection<IModule> Modules { get; set; } = new ObservableCollection<IModule>();
        private void MUserControl_Loaded(object sender, RoutedEventArgs e)
        {

            //this._motionCardBase.deviceParam.DigitInputs.ForEach(d => d.GetInput(out bool b));
        }

        private void NewMethod()
        {
            // SuckerModule suckerModule = new SuckerModule();

            // suckerModule.SuckOutputStates = new List<IONameAndState>()
            // {
            //     new IONameAndState(){  Name="贴膜吸头真空控制0",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空控制1",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空控制2",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= true}
            // };

            // suckerModule.SuckInputStates = new List<IONameAndState>()
            // {
            //     new IONameAndState(){  Name="贴膜吸头真空检测0",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空检测1",State= true},
            //     new IONameAndState(){  Name="贴膜吸头真空检测2",State= true}
            // };




            // suckerModule.IniHardware();
            // suckerModule.Initialize();

            //MUserControl = new SuckerModuleDemoView() { SuckerModule = suckerModule };
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //SuckerMultiBlowChanelModule suckerMultiBlowChanelModule = new SuckerMultiBlowChanelModule();
            //suckerMultiBlowChanelModule.Name = "FilmSucker";
            //suckerMultiBlowChanelModule.SuckOutputStates = new List<IONameAndState>()
            //{
            //    new IONameAndState(){  Name="贴膜吸头真空控制0",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空控制1",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空控制2",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= true}
            //};

            //suckerMultiBlowChanelModule.SuckInputStates = new List<IONameAndState>()
            //{
            //    new IONameAndState(){  Name="贴膜吸头真空检测0",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空检测1",State= true},
            //    new IONameAndState(){  Name="贴膜吸头真空检测2",State= true}
            //};
            //suckerMultiBlowChanelModule.AnalogIONameAndStates = new List<AnalogIONameAndState>()
            //{
            //    new AnalogIONameAndState{Name="贴膜吸头流量设定0",State=5},
            //    new AnalogIONameAndState{Name="贴膜吸头流量设定1",State=5},
            //    new AnalogIONameAndState{Name="贴膜吸头流量设定2",State=5},
            //};
            //suckerMultiBlowChanelModule.ChanelNum.Value = 3;
            //suckerMultiBlowChanelModule.Create();
            //suckerMultiBlowChanelModule.IniHardware();
            //suckerMultiBlowChanelModule.Initialize();

            //MUserControl = MUserControl = new SuckerModuleDemoView() { SuckerModule = suckerMultiBlowChanelModule };
            //ModuleManager.Instance.Add(suckerMultiBlowChanelModule);
            //ModuleManager.Instance.Save();

            //ModuleManager.Instance.Load();
            //SuckerMultiBlowChanelModule suckerMultiBlowChanelModule = (SuckerMultiBlowChanelModule)ModuleManager.Instance.ModuleList[0];
            //MUserControl = new SuckerModuleDemoView() { SuckerModule = suckerMultiBlowChanelModule };

            //AttachModule attachModule = new AttachModule();
            //attachModule.UpFilmCamConverterName = "FilmUpCameraCalib";
            //attachModule.DownFilmCamConverterName = "FilmDownCameraCalib";
            //attachModule.UpProductCamConverterName = "ProductUpCameraCalib";
            //attachModule.DownFilm2UpFilmConverterName = "FilmDownCamera2FilmUpCameraCalib";
            //attachModule.DownFilm2UpProductConverterName = "FilmDownCamera2ProductUpCameraCalib";
            //attachModule.SuckerCenterPosUpFilmConverterName = "AttachSuckerCalib_FilmUpCameraCalib";
            //attachModule.SuckerCenterPosUpProductConverterName = "AttachSuckerCalib_ProductUpCameraCalib";
            //attachModule.MotionCardName  = "MotionCard0";
            //attachModule.AxisXName  = "贴膜X轴";
            //attachModule.AxisYName  = "贴膜Y轴";
            //attachModule.AxisZName = "贴膜Z轴";
            //attachModule.AxisRName  = "贴膜U轴";
            //attachModule.UpFilmCameraName  = "FilmUpCamera";
            //attachModule.DownFilmCameraName = "FilmDownCamera";
            //attachModule.UpProductCameraName = "ProductUpCamera";

            //attachModule.Create();
            //attachModule.IniHardware();
            //attachModule.Initialize();
            //ModuleManager.Instance.Add(attachModule);
            //ModuleManager.Instance.Save();
            //attachModule = ModuleManager.Instance.ModuleList[0] as AttachModule;
            //MUserControl = attachModule.DemoUIBase; //new AttachModuleDemoView() {  AttachModule = attachModule };

            //AttachStation attachStation = new AttachStation();
            //attachStation.Name = "AttachStation";
            //attachStation.DisplayName = "贴膜站";
            //attachStation.AttachModuleName = "AttachModule";
            //attachStation.FeederModuleName = "AttachFilmFeeder";
            //attachStation.TrayMoveModuleName = "AttachProductFeeder";
            //attachStation.SuckerMultiBlowChanelModuleName = "FilmSucker";
            //attachStation.Create();
            //StationManager.Instance.Add(attachStation);
            //StationManager.Instance.Save();
            StationManager.Instance.Load();
            AttachStation attachStation = StationManager.Instance.StationList[0] as AttachStation;
            this.MUserControl = attachStation.DemoUIBase;
        }




        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            //AttachStation attachStation = new AttachStation();
            //attachStation.Name = "AttachStation";
            //attachStation.DisplayName = "贴膜站";
            //attachStation.AttachModuleName = "AttachModule";
            //attachStation.FeederModuleName = "AttachFilmFeeder";
            //attachStation.TrayMoveModuleName = "AttachProductFeeder";
            //attachStation.SuckerMultiBlowChanelModuleName = "FilmSucker";
            //attachStation.PointMeasureLaserModuleName = "PointMeasureLaserModule";
            //attachStation.Create();
            //StationManager.Instance.Add(attachStation);

            //FeedStation feedStation = new FeedStation();
            //feedStation.Name = "FeedStation";
            //feedStation.DisplayName = "上料站";
            //feedStation.Create();
            //StationManager.Instance.Add(feedStation);


            //ReCheckStation reCheckStation = new ReCheckStation();
            //reCheckStation.Name = "ReCheckStation";
            //reCheckStation.DisplayName = "复检站";
            //reCheckStation.Create();
            //StationManager.Instance.Add(reCheckStation);


            //StackStation stackStation = new StackStation();
            //stackStation.Name = "StackStation";
            //stackStation.DisplayName = "下料站";
            //stackStation.Create();
            //StationManager.Instance.Add(stackStation);
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this.MUserControl is RecipeManagerView)
                {
                    RecipeManager.Instance.Save();
                }
                else if (this.MUserControl is SuckerCalibView)
                {
                    _suckerCalib.Save();
                }
                else
                {
                    StationManager.Instance.Save();
                    foreach (var item in Modules)
                    {
                        item.Save();
                    }
                }
            }, isShowMessage: true);
        }

        private RecipeManagerView recipeView = null;
        private void RecipeBtn_Click(object sender, RoutedEventArgs e)
        {
            Station = null;
            Module = null;
            this.MUserControl = null;
            if (recipeView == null) recipeView = new RecipeManagerView();
            this.MUserControl = recipeView;
        }

        private SuckerCalibView suckerCalibView = null;
        private void SuckCalibBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
               {
                   InputWindow inputWindow = new InputWindow();
                   inputWindow.Title = $"当前用户：{AuthorityManager.Instance.CurrentUser.ToString()}";
                   ParamDataItemString paramDataItemString = new ParamDataItemString() { Label = "密码输入" };
                   inputWindow.ParamDataItem = paramDataItemString;
                   if ((bool)inputWindow.ShowDialog())
                   {
                       if (AuthorityManager.Instance.CheckAuthorityPass(AuthorityManager.Instance.CurrentUser, paramDataItemString.Value))
                       {
                           Station = null;
                           Module = null;
                           this.MUserControl = null;
                           if (suckerCalibView == null) suckerCalibView = new SuckerCalibView();
                           suckerCalibView.SuckerCalib = _suckerCalib;
                           this.MUserControl = suckerCalibView;
                       }
                       else
                           MessageBox.Show("密码错误请重试！");
                   }
               }, "", true);

        }
    }
}
