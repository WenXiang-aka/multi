using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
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

namespace Mars.SP.StickingFilmMachine
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App
    {
        WaitWindow waitWindow = new WaitWindow();
        protected override void OnStartup(StartupEventArgs e)
        {
            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(processName);

            if (processes.Length > 1)
            {
                MessageBox.Show("程序已经在运行中", "系统提示");
                Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown());
            }

            base.OnStartup(e);
        }

        bool isDemo => StickFilmMachineStationManager.Instance.IsOffLine();
        public void IniHardWares()
        {
           

            DevicesManager.Instance.GetDevicesByDll();
            DevicesManager.Instance.Load();
          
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

            try
            {
                if (!isDemo)
                {
                    bool rtn = Machine.ModuleManager.Instance.MachineInitialization.IniHardware();
                    rtn = Machine.ModuleManager.Instance.MachineInitialization.MoveAxesToSafePos();
                    rtn = Machine.ModuleManager.Instance.MachineInitialization.HomeAll();
                    StickFilmMachineStationManager.Instance.MAttachStation.MoveWaittCarrayPosX();
                    //MessageBoxHelper.ShowMessage("初始化完成！");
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
                //waitWindow.Show(() => this.IniHardWares(), () => { MessageBoxHelper.ShowMessage("初始化完成！"); }, "");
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
