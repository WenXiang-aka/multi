using Mars.SP.HardWare;
using Mars.SP.Machine;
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

namespace Mars.SP.MachineForSLT
{
    public class RobotGripperListModuleView : DemoUIBaseG<RobotGripperListModule>
    {
    }
    /// <summary>
    /// RobotGripperListModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class RobotGripperListModuleDemoView 
    {
        public RobotGripperListModuleDemoView()
        {
            InitializeComponent();
        }

        public RobotGripperListModuleDemoView(RobotGripperListModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void InsertAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Insert();
            });
        }

        private void PullOutAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.PullOut();
            });
        }

        private void InsertAllAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.InsertAll();
            });
        }

        private void PullOutAllAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.PullOutAll();
            });
        }

        private void ReCreate_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Create();
            });
        }

        private void RefreshProdcutList_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.RefreshGripperProductIndexList();
            });

        }

        private void ClearProductList_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.ClearGripperList();
            });
        }
    }
}
