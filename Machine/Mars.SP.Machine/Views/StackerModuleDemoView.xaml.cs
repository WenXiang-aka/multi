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
    /// StackerModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class StackerModuleDemoView 
    {
        public StackerModuleDemoView()
        {
            InitializeComponent();
        }

        public StackerModuleDemoView(StackerModule module) : this()
        {
            this.StackerModule = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("StackerModule",
            typeof(StackerModule), typeof(StackerModuleDemoView), new PropertyMetadata());

        public  StackerModule StackerModule
        {
            get => (StackerModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }
        private StackerModule _module;

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.StackTray();
            });
        }
    }
}
