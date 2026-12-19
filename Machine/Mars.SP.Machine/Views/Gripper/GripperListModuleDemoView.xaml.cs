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
    public class GripperListModuleView : DemoUIBaseG<GripperListModule>
    {
    }
    /// <summary>
    /// GripperListModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class GripperListModuleDemoView
    {
        public GripperListModuleDemoView()
        {
            InitializeComponent();
        }

        public GripperListModuleDemoView(GripperListModule gripperListModule) : this()
        {
            this.Module = gripperListModule;
            this._module = gripperListModule;
        }

        private void RefreshServoGrippersList_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.Create();
            });
        }

        private void StretchMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.StretchGripper();
            });
        }

        private void RetractMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.RetractPosGripper();
            });
        }

        private void AllGripperStretch_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.StretchAllGripper();
            });
        }

        private void AllGripperRetract_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.RestractAllGripper();
            });
        }
    }
}
