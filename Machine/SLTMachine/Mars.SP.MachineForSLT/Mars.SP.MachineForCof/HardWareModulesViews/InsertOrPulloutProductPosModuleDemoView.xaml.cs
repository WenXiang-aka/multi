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

namespace Mars.SP.MachineForSLT
{
    public class InsertOrPulloutProductPosModuleView : DemoUIBaseG<InsertOrPulloutProductPosModule>
    {
    }
    /// <summary>
    /// InsertOrPulloutProductPosModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class InsertOrPulloutProductPosModuleDemoView 
    {
        public InsertOrPulloutProductPosModuleDemoView()
        {
            InitializeComponent();
        }

        public InsertOrPulloutProductPosModuleDemoView(InsertOrPulloutProductPosModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }
    }
}
