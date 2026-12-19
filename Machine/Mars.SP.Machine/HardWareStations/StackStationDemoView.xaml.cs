using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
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

namespace Mars.SP.Machine
{
    /// <summary>
    /// StackStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class StackStationDemoView
    {
        StackStation _stackStation = null;
        public StackStationDemoView() : base()
        {
            InitializeComponent();
            GlobalParamHelper.Instance.LoginEvent += Instance_LoginEvent;
        }

        private void Instance_LoginEvent()
        {
           StackStation.UpdatePropertyEnumUser();
        }

        public StackStationDemoView(StackStation stackStation):this()
        {
            this.StackStation = stackStation;
            this._stackStation = stackStation;
        }

        // 定义依赖属性
        public static readonly DependencyProperty StackStationProperty = DependencyProperty.Register("StackStation",
            typeof(StackStation), typeof(StackStationDemoView), new PropertyMetadata());

        public StackStation StackStation
        {
            get => (StackStation)GetValue(StackStationProperty);
            set => SetValue(StackStationProperty, value);
        }


        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._stackStation.IsAutoRun.Value) if (!MessageBoxHelper.ShowYesNo("目前是多站联调模式，是否继续运行！")) return;

                if (this._stackStation.IsAutoRun.Value)
                {
                    //this._stackStation.TrayQueue.Clear();
                }
                else
                {
                    //Tray tray = new Tray() { XNumb = new ParamDataItenNum() { Value = 10 }, YNumb = new ParamDataItenNum() { Value = 20 } };
                    //tray.GetProductList();
                    //this._stackStation.TrayQueue.Enqueue(tray);
                    this._stackStation.TrayQueue.Enqueue(new Tray());
                }
                    

                this._stackStation.DoAction();
                this._stackStation.TrayQueue.Clear();
                this._stackStation.ShowInfoMessageBox(this._stackStation.DisplayName + "已完成！");
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._stackStation.Stop();
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool isChecked = btn.IsChecked == true;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (isChecked)
                {
                    this._stackStation.Pause();
                    DevicesManager.Instance.DevicePause();
                }
                else
                {
                    this._stackStation.Resume();
                    DevicesManager.Instance.DeviceResume();
                }
                   
            });
        }
    }
}
