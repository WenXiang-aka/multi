using Mars.SP.HardWare;
using Mars.SP.MControl;
using System.Windows;

namespace Mars.SP.MachineForSLT
{
    public class AMRGripperModuleView : DemoUIBaseG<AMRGripperModule>
    {
    }

    public partial class AMRGripperModuleDemoView
    {
        public AMRGripperModuleDemoView()
        {
            InitializeComponent();
        }

        public AMRGripperModuleDemoView(AMRGripperModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void ReCreate_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this._module == null)
                    return;

                this._module.Create();
            });
        }

        private void InsertAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._module == null)
                    return;

                this._module.Insert();
            });
        }

        private void PullOutAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._module == null)
                    return;

                this._module.PullOut();
            });
        }

        private void InsertAllAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._module == null)
                    return;

                this._module.InsertAll();
            });
        }

        private void PullOutAllAction_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (this._module == null)
                    return;

                this._module.PullOutAll();
            });
        }
    }
}