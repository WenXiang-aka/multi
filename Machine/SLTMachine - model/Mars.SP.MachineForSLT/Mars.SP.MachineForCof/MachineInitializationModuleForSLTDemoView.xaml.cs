using Mars.SP.Machine;
using Mars.SP.MachineForSLT;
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

namespace Mars.SP.MachineForCof
{
    /// <summary>
    /// MachineInitializationMachineForSLTDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MachineInitializationMachineForSLTDemoView 
    {
        public MachineInitializationMachineForSLTDemoView()
        {
            InitializeComponent();
        }

        public MachineInitializationMachineForSLTDemoView(MachineInitializationModuleForSLT module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
           typeof(MachineInitializationModuleForSLT), typeof(MachineInitializationMachineForSLTDemoView), new PropertyMetadata());

        public MachineInitializationModuleForSLT Module
        {
            get => (MachineInitializationModuleForSLT)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private MachineInitializationModuleForSLT _module;

        private void windowTest_Click(object sender, RoutedEventArgs e)
        {
            _module.SafePosDataForCofAttach1.ShowAxisDemoView();
        }

        private void HandleSafe1Pos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Reset();
                _module.SafePosDataForCofAttach1.SafePosHandle();
            });
        }

        private void HandleSafePos2_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Reset();
                _module.SafePosDataForCofAttach2.SafePosHandle();
            });

        }

        private void StopButton1_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module?.Stop();
            });
        }
    }
}
