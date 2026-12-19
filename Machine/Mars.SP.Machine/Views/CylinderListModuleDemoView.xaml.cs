using Mars.SP.HardWare;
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
    public class CylinderListModuleView : DemoUIBaseG<CylinderListModule>
    {
    }
    /// <summary>
    /// CylinderListModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CylinderListModuleDemoView 
    {
        public CylinderListModuleDemoView()
        {
            InitializeComponent();
        }

        public CylinderListModuleDemoView(CylinderListModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void StretchMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this._module.Reset();
            this._module.CurrentCylinderSequenceItem?.CylinderModule?.Stretch();
        }

        private void RetractMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this._module.Reset();
            this._module.CurrentCylinderSequenceItem?.CylinderModule?.Retract();
        }

        private void AllCylinderStretch_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(()=>
            {
                this._module.Reset();
                this._module.StretchAll(); 
            });
        }

        private void AllCylinderRetract_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() => 
            {
                this._module.Reset();
                this._module.RetractAll();
            });
        }

        private void RefreshCylinderSequenceItemList_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.RefershCylinderSequenceItemList();
            }, isShowMessage: true);
        }
    }
}
