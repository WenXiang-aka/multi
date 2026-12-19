using Mars.SP.HardWare;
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
    /// DeviceListStateView.xaml 的交互逻辑
    /// </summary>
    public partial class DeviceListStateView
    {
        public DeviceListStateView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty DevicesProperty = DependencyProperty.Register("Devices", typeof(ObservableCollection<DeviceBase>), typeof(DeviceListStateView), new PropertyMetadata());

        public ObservableCollection<DeviceBase>  Devices
        {
            get => (ObservableCollection<DeviceBase>)GetValue(DevicesProperty);
            set => SetValue(DevicesProperty, value);
        }  
    }
}
