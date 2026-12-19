using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// AxesMoveModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ModuleBaseWithCommandDemoView
    {
        public ModuleBaseWithCommandDemoView()
        {
            InitializeComponent();
        }
        public ModuleBaseWithCommandDemoView(IModule module) : this()
        {
            Module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
             typeof(IModule), typeof(ModuleBaseWithCommandDemoView), new PropertyMetadata());

        public IModule Module
        {
            get => (IModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }
    }
}
