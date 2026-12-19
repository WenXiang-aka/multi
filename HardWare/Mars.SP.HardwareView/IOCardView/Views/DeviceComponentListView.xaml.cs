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

namespace Mars.SP.HardwareView.IOCardView.Views
{
    /// <summary>
    /// IOListView.xaml 的交互逻辑
    /// </summary>
    public partial class DeviceComponentListView : UserControl
    {
        public DeviceComponentListView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty IOBasesCollectionProperty = DependencyProperty.Register("IOBasesCollection", typeof(ObservableCollection<IDeviceComponent>), typeof(DeviceComponentListView), new PropertyMetadata());

        public ObservableCollection<IDeviceComponent> IOBasesCollection
        {
            get => (ObservableCollection<IDeviceComponent>)GetValue(IOBasesCollectionProperty);
            set => SetValue(IOBasesCollectionProperty, value);
        }
    }
}
