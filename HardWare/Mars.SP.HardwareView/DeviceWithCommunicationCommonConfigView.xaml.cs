using Mars.SP.HardWare;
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
    /// DeviceWithCommunicationCommonConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class DeviceWithCommunicationCommonConfigView
    {
        public DeviceWithCommunicationCommonConfigView()
        {
            InitializeComponent();
            this.Loaded += DeviceWithCommunicationCommonConfigView_Loaded;
        }

        private void DeviceWithCommunicationCommonConfigView_Loaded(object sender, RoutedEventArgs e)
        {
            this.RefershUI();
        }

        public DeviceWithCommunicationCommonConfigView(DeviceWithCommunicationModule deviceWithCommunicationModule) : this()
        {
            this.DeviceWithCommunicationModule = deviceWithCommunicationModule;
        }

        private DeviceWithCommunicationModule _communicationModule;
        public DeviceWithCommunicationModule DeviceWithCommunicationModule
        {
            get => this._communicationModule;
            set => UpdateProperty(ref this._communicationModule, value);
        }

        public void RefershUI()
        {
            this.DeviceConfig.SetDevice(this.DeviceWithCommunicationModule);
            this.DeviceConfig.RefreshView();
            this.CommuicationConfig.SetDevice(this.DeviceWithCommunicationModule.CommonCommunicationDevice);
            this.CommuicationConfig.RefreshView();
        }
    }
}
