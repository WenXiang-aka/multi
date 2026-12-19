using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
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
            Module = module;
            _module = module;
        }

        private void ReCreate_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                _module.Create();
                _module.IniHardware();
                _module.Initialize();
            });
        }

        private void GetProduct_Btn_Click(object sender, RoutedEventArgs e)
        {
            int index = _module.InsertOrPullOutIndex.Value - 1;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (!_module.GetProduct(index)) throw new Exception($"夹爪{index + 1}取料失败。");
            });
        }

        private void PutProduct_Btn_Click(object sender, RoutedEventArgs e)
        {
            int index = _module.InsertOrPullOutIndex.Value - 1;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (!_module.PutProduct(index)) throw new Exception($"夹爪{index + 1}放料失败。");
            });
        }

        private void GetAllProduct_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (!_module.GetAllProduct()) throw new Exception("全部夹爪取料失败。");
            });
        }

        private void PutAllProduct_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (!_module.PutAllProduct()) throw new Exception("全部夹爪放料失败。");
            });
        }

        private void RefreshGripperDisDic_Btn_Click(object sender, RoutedEventArgs e)
        {
            _module.RefreshGripperDisDic();
        }
    }
}