using Prism.Ioc;
using Prism.Modularity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using Prism.Mvvm;

namespace Mars.SP.Hardware.MainWindow
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App
    {
        protected override void OnStartup(StartupEventArgs e)
        {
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

        /// <summary>
        /// 判断端口是否被占用
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        private bool PortInUse(int port)
        {
            bool inUse = false;
            IPGlobalProperties ipProperties = IPGlobalProperties.GetIPGlobalProperties();
            IPEndPoint[] ipEndPoints = ipProperties.GetActiveTcpListeners();
            foreach (IPEndPoint endPoint in ipEndPoints)
            {
                if (endPoint.Port == port)
                {
                    inUse = true;
                    break;
                }
            }
            return inUse;
        }

        private void PrismApplication_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            //Logger.log(ErrLevel.ERROR, e.Exception.Message);
            //Logger.log(ErrLevel.ERROR, e.Exception.StackTrace);
            //LogHelper.LogException(e.Exception);
        }
        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();
            //ViewModelLocationProvider.Register<MainWindow, Foo>();
            //ViewModelLocationProvider.SetDefaultViewTypeToViewModelTypeResolver((viewType) =>
            //{
            //    var viewName = viewType.FullName.Replace(".Viewsb.", ".ViewModelsa.OhMyGod.");
            //    var viewAssemblyName = viewType.GetTypeInfo().Assembly.FullName;
            //    var viewModelName = $"{viewName}Test, {viewAssemblyName}";
            //    return Type.GetType(viewModelName);
            //});
        }
    }
}
