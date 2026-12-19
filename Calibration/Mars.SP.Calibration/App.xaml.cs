using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFUserControlLibrary;
using Mars.SP.Vision.Core.Calib;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using ModuleManager = Mars.SP.Machine.ModuleManager;
namespace Mars.SP.Calibration
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App 
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DevicesManager.Instance.GetDevicesByDll();
            DevicesManager.Instance.Load();
            DevicesManager.Instance.Initialize();
            //StationManager.Instance.StationFilePath = StationManager.Instance.ConfigStationFilePath;
            //ModuleManager.Instance.ModuleFilePath = ModuleManager.Instance.ConfigModuleFilePath;
            //CalibManager.Instance.CalibRotationCenterPath = CalibManager.Instance.CalibRotationCenterPartPath;
            //StationManager.Instance.Load();

            RecipeManager.Instance.Load();
            RecipeManager.Instance.LoadCurrentRecipe();

            AuthorityManager.Instance.CurrentUser = EnumUser.Administrator;
            GlobalParamHelper.Instance.OnLoginEvent();

            base.OnStartup(e);
        }
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void InitializeShell(Window shell)
        {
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
            return new ConfigurationModuleCatalog();//加载配置文件模块目录
        }

        private void PrismApplication_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {

        }
    }
}
