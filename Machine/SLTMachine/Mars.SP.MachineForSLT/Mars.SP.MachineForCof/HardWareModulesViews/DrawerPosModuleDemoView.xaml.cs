using Mars.SP.HardWare;
using Mars.SP.MControl;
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
using static Mars.SP.HardwareView.MotionCard.AxisAndPosStackPanelView;

namespace Mars.SP.MachineForSLT
{
    public class DrawerPosModuleView : DemoUIBaseG<DrawerPosModule>
    {
    }
    /// <summary>
    /// DrawerPosModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class DrawerPosModuleDemoView
    {
        public DrawerPosModuleDemoView()
        {
            InitializeComponent();
        }

        public DrawerPosModuleDemoView(DrawerPosModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void AxisPosCollectionListView_MoveToPosClick(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                AxisPosListMoveRoutedEventArgs axisPosListMoveRoutedEventArgs = e as AxisPosListMoveRoutedEventArgs;
                if (axisPosListMoveRoutedEventArgs != null)
                    this._module.MoveTo(axisPosListMoveRoutedEventArgs.AxisPosCollection);
            });
        }
    }
}
