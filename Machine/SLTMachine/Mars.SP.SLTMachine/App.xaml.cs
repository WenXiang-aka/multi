using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MachineForSLT;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Prism.Ioc;
using Prism.Modularity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.SLTMachine
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App
    {
        WaitWindow waitWindow;
        LogEntryCollection logEntryCollection;
        protected override void OnStartup(StartupEventArgs e)
        {
            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(processName);

            if (processes.Length > 1)
            {
                MessageBox.Show("程序已经在运行中", "系统提示");
                Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown());
            }
            waitWindow = new WaitWindow();
            logEntryCollection = waitWindow.LogEntryCollection;
            base.OnStartup(e);
          
        }

        bool isDemo => StickFilmMachineStationManager.Instance.IsOffLine();
        bool isHomingAxis = false;
        public void IniHardWares()
        {

            StickFilmMachineStationManager.Instance.RegisterRecipeEvent();
            DevicesManager.Instance.GetDevicesByDll();
            this.logEntryCollection.AddInfo("硬件配置文件加载中...");
            DevicesManager.Instance.Load();
            this.logEntryCollection.AddInfo("硬件配置文件加载完成！");

            DevicesManager.Instance.LogEntryCollection = logEntryCollection;
            if (!DevicesManager.Instance.Initialize())
            {
                if (!isDemo)
                {
                    DevicesManager.Instance.DeviceClose();
                    waitWindow.CloseWindow();
                    MessageBoxHelper.ShowError(DevicesManager.Instance.IniErrSb.ToString());
                    Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown());
                }
            }

            RecipeManager.Instance.Load();
            RecipeManager.Instance.LoadCurrentRecipe();

            StickFilmMachineStationManager.Instance.Initialize();

            if (!isDemo)
            {
                var putProductRobotGripperListModule = Machine.ModuleManager.Instance.GetModuleByName("PutProductRobotGripperListModule") as RobotGripperListModule;
                putProductRobotGripperListModule.ServoGripperRetract();
                putProductRobotGripperListModule.ServoCylinderGoHome();
                putProductRobotGripperListModule.ServoGripperGoHome();
            }

            try
            {
                if (!isDemo)
                {
                    MachineInitializationModuleForSLT machineInitializationModule = Machine.ModuleManager.Instance.MachineInitialization as MachineInitializationModuleForSLT;
                    bool rtn = Machine.ModuleManager.Instance.MachineInitialization.IniHardware();
                    if (isHomingAxis)
                    {

                        rtn = Machine.ModuleManager.Instance.MachineInitialization.MoveAxesToSafePos();
                       if(rtn) rtn = Machine.ModuleManager.Instance.MachineInitialization.HomeAll();

                        //var putProductRobotGripperListModule = Machine.ModuleManager.Instance.GetModuleByName("PutProductRobotGripperListModule") as RobotGripperListModule;
                        //putProductRobotGripperListModule.GoHome();

                        //MessageBoxHelper.ShowMessage("初始化完成！");
                        StationManager.Instance.MachineSate = rtn ? Core.StateType.Initialized : Core.StateType.Normal;
                    }
                    else
                    {
                        StationManager.Instance.MachineSate = Core.StateType.Normal;
                    }
                }
            }
            catch (Exception ex)
            {
                waitWindow.CloseWindow();
                MessageBoxHelper.ShowError("硬件初始化异常!" + ex.Message);
                StationManager.Instance.Dispose();
                DevicesManager.Instance.DeviceClose();
                Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown());
                // throw;
            }
        }
        
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void InitializeShell(Window shell)
        {
     
            //GlobalParamHelper.Instance.WriteParam();
            GlobalParamHelper.Instance.ReadParam();
            LoginWindow loginWindow = null;
            if (!isDemo)
            {
                loginWindow = new LoginWindow();
            } 

            if (isDemo || (bool)loginWindow.ShowDialog())
            {
                AuthorityManager.Instance.CurrentUser = isDemo ? EnumUser.Administrator : loginWindow.EnumUser;
                GlobalParamHelper.Instance.OnLoginEvent();
                if (AuthorityManager.Instance.CurrentUser == EnumUser.Administrator)
                    this.isHomingAxis = MessageBoxHelper.ShowYesNo("是否进行回零操作！");
                else this.isHomingAxis = true;
                WaitWindowHelper.WaitWindowShow(waitWindow,() => {  this.IniHardWares();},() => { MessageBoxHelper.ShowMessage("初始化完成！"); }, "");
                base.InitializeShell(shell);
            }
            else
            {
                Application.Current.Shutdown(-1);
            }



            //LoginHelper.CheckMutex();
            //if (!LoginHelper.CheckRegInfo()) Environment.Exit(-1);
            //LoginWindow loginWindow = new LoginWindow();
            //if ((bool)loginWindow.ShowDialog())
            //{
            //    base.InitializeShell(shell);
            //    //启动AI
            //    if (!PortInUse(GlobalParamHelper.Instance.SystemConfig.Port) && GlobalParamHelper.Instance.SystemConfig.IsAutoStartAI)
            //    {
            //        string aiBatFile = "Config\\Start_Edge_Server.bat";
            //        if (File.Exists(aiBatFile))
            //        {
            //            Process pro = new Process();
            //            FileInfo file = new FileInfo(aiBatFile);
            //            pro.StartInfo.WorkingDirectory = file.Directory.FullName;
            //            pro.StartInfo.FileName = file.FullName;
            //            pro.StartInfo.CreateNoWindow = false;
            //            pro.Start();
            //        }
            //    }
            //}
            //else
            //{
            //    Application.Current.Shutdown(-1);
            //}
            // WaitWindow.Show(() =>
            //this.IniHardWares(), "");
        }
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            ////注册导航
            //containerRegistry.RegisterForNavigation<MainTaskV>();
            //containerRegistry.RegisterForNavigation<SubTaskV>();
            //containerRegistry.RegisterForNavigation<ThreeDSubTaskView>();

            //containerRegistry.RegisterForNavigation<ProductionInterface>();
            //containerRegistry.RegisterForNavigation<EditTaskInterface>();
        }

        protected override IModuleCatalog CreateModuleCatalog()
        { 
           
            //this.IniHardWares();
            return new ConfigurationModuleCatalog();//加载配置文件模块目录
        }

        private void PrismApplication_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogHelper.LogError($"【DispatcherUnhandledException】{e.Exception.Message},{e.Exception.StackTrace}");
        }

        private void PrismApplication_Exit(object sender, ExitEventArgs e)
        {
            StationManager.Instance.Dispose();
            DevicesManager.Instance.DeviceClose();
        }

        

    }
}
