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

namespace Mars.SP.Machine
{
    /// <summary>
    /// MachineInitializationModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MachineInitializationModuleDemoView 
    {
        public MachineInitializationModuleDemoView()
        {
            InitializeComponent();
        }

        public MachineInitializationModuleDemoView(MachineInitializationModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
           typeof(MachineInitializationModule), typeof(MachineInitializationModuleDemoView), new PropertyMetadata());

        public MachineInitializationModule Module
        {
            get => (MachineInitializationModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private MachineInitializationModule _module;

        private void ConnectTCPClientBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.TcpClientConnect();
            });
        }

        private void DisConnectTCPClientBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.TcpClientDisConnect();
            });          
        }

        private void CheckConnectTCPClientBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.CheckTcpClientConnect();
            });           
        }
    }
}
