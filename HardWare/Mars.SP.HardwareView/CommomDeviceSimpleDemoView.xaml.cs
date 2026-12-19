using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// CommomDeviceSimpleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CommomDeviceSimpleDemoView 
    {
        public CommomDeviceSimpleDemoView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty DeviceProperty = DependencyProperty.Register("Device", typeof(DeviceBase), typeof(CommomDeviceSimpleDemoView), new PropertyMetadata());

        public DeviceBase Device
        {
            get => (DeviceBase)GetValue(DeviceProperty);
            set => SetValue(DeviceProperty, value);
        }

        private void DeviceIniBtn_Click(object sender, RoutedEventArgs e)
        {
           
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {

                if (MessageBoxHelper.ShowYesNo("确定初始化硬件？"))
                {

                    if (this.Device?.DeviceState == EDeviceState.Initialized)
                        throw new Exception($"{this.Device?.Name}已经初始化！");
                    if (this.Device?.DeviceState == EDeviceState.Initializing)
                        throw new Exception($"{this.Device?.Name}正在初始化！");
                    this.Device?.Initialize();
                }
              
            }, isShowMessage: true);
        }

        private void DeviceCloseBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() => { this.Device?.Close(); }, isShowMessage: true);
        }

        private void ShowDemoViewBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() => 
            {
                MWindow window = new MWindow();
                window.Title = this.Device.Name + "调试界面";
                window.Content = this.Device.DemoControl;
                window.Show();
            }, isShowMessage: true);
        }
    }
}
