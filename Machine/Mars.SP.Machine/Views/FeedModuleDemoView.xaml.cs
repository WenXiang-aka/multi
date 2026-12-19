using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// AxesMoveModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class FeedModuleDemoView
    {
        public FeedModuleDemoView()
        {
            InitializeComponent();
        }
        public FeedModuleDemoView(FeedModule module) : this()
        {
            FeedModule = module;
            _module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("FeedModule",
             typeof(FeedModule), typeof(FeedModuleDemoView), new PropertyMetadata());

        public FeedModule FeedModule
        {
            get => (FeedModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }
        private FeedModule _module;
        private void CylinderExtendBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.CylinderModule.Stretch();
            });
        }

        private void CylinderRetractBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.CylinderModule.Retract();
            });
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.Action();
            });
        }
    }
}
