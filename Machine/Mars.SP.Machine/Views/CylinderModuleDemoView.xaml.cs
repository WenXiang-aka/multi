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

namespace Mars.SP.Machine
{
    public class CylinderModuleView : DemoUIBaseG<CylinderModule>
    {
    }
    /// <summary>
    /// CylinderModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CylinderModuleDemoView 
    {
        public CylinderModuleDemoView()
        {
            InitializeComponent();
        }

        public CylinderModuleDemoView(CylinderModule module):this()
        {
            this.Module = module;
            this._module= module;
        }

        private void StretchBtn_Click(object sender, RoutedEventArgs e)
        {
            this._module.Reset();
            this._module.Stretch();
        }

        private void RetractBtn_Click(object sender, RoutedEventArgs e)
        {
            this._module.Reset();
            this._module.Retract();
        }
    }
}
