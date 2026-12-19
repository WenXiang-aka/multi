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
    /// CarryModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CarryModuleDemoView 
    {
        public CarryModuleDemoView()
        {
            InitializeComponent();
        }

        public CarryModuleDemoView(CarryModule module):this()
        {
            this.Module = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
           typeof(CarryModule), typeof(CarryModuleDemoView), new PropertyMetadata());

        public CarryModule Module
        {
            get => (CarryModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private CarryModule _module;

        private void GetCarryStateBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.IsTrayPutOK(out bool isOK);
            });
        }
    }
}
