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
    public class GripperModuleView : DemoUIBaseG<GripperModule>
    {
    }
    /// <summary>
    /// GripperModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class GripperModuleDemoView
    {
        public GripperModuleDemoView()
        {
            InitializeComponent();
        }

        public GripperModuleDemoView(GripperModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void MoveStretchPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToStretchPos();
            });
        }

        private void MoveRetractPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToRetractPos();
            });
        }

        private void StretchPosMoveParamGetCurrentPos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                if (this._module.ServoGripper.GetEncRule(out double rule))
                {
                    if (this._module.StretchMoveType.Value == EGripperMoveType.Abs)
                        this._module.StretchPosMoveParam.pos.Value = rule;
                }
            });
        }

        private void RetractPosMoveParamGetCurrentPos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                if (this._module.ServoGripper.GetEncRule(out double rule))
                {
                    if (this._module.RetractMoveType.Value == EGripperMoveType.Abs)
                        this._module.RetractPosMoveParam.pos.Value = rule;
                }
            });
        }

        private void GoHomeBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                //this._module.GoHome();
            });
        }
    }
}
