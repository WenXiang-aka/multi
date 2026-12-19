using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.Machine2510
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App
    {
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
            base.OnStartup(e);
        }
        WaitWindow waitWindow;

        public void IniHardWares()
        {
            DevicesManager.Instance.GetDevicesByDll();
            DevicesManager.Instance.Load();
            if (!DevicesManager.Instance.Initialize())
            {
                //DevicesManager.Instance.DeviceClose();
                //waitWindow.CloseWindow();
                //MessageBoxHelper.ShowError(DevicesManager.Instance.IniErrSb.ToString());
                //Application.Current.Dispatcher.Invoke(() => Application.Current.Shutdown());
            }

            ModuleManager.Instance.ModuleFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations2510\\Module\\");
            StationManager.Instance.StationFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations2510\\Station\\");
            StationManager.Instance.Load();
        }
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }


        bool isDemo = true;
        protected override void InitializeShell(Window shell)
        {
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
                WaitWindowHelper.WaitWindowShow(waitWindow,() => this.IniHardWares(), () => { MessageBoxHelper.ShowMessage("初始化完成！"); }, "");
                base.InitializeShell(shell);
            }
            else
            {
                Application.Current.Shutdown(-1);
            }
        }
        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
        }

        private void PrismApplication_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogHelper.LogError($"【DispatcherUnhandledException】{e.Exception.Message},{e.Exception.StackTrace}");
        }

        private void PrismApplication_Exit(object sender, ExitEventArgs e)
        {
            //demo
        }
    }
}
