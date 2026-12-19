using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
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
    /// TCPPortDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class TCPPortDemoView 
    {
        public TCPPortDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
        }


        public TCPPortDemoView(CommonCommunicationDeviceBase tCPPortDevice) : this()
        {
            this._tcpPortDevice = tCPPortDevice;
        }

        private CommonCommunicationDeviceBase _tcpPortDevice;


        private string _sendStr;
        public string SendStr
        {
            get => this._sendStr;
            set=> UpdateProperty(ref  _sendStr, value);
        }

        private string _recivedStr;
        public string RecivedStr
        {
            get => this._recivedStr;
            set => UpdateProperty(ref _recivedStr, value);
        }

        private void OpenBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._tcpPortDevice.Initialize();
            }, "打开通信设备", true);
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._tcpPortDevice.Close();
            }, "关闭通信设备", true);

        }

        private void SendBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.SendBtn.IsEnabled = true;
                this._tcpPortDevice.SendMsg(this.SendStr,EMsgMode.Str);
            }, "发送", true);
        }

        private void ReciveBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.ReciveBtn.IsEnabled = true;
                this._tcpPortDevice.ReceiveMsg(EMsgMode.Str,out string msg);
                this.RecivedStr = msg;

            }, "接收", true);
        }
    }
}
