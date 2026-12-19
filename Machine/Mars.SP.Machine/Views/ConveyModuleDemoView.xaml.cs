using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.Machine
{
    /// <summary>
    /// AxesMoveModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ConveyModuleDemoView
    {
        public ConveyModuleDemoView()
        {
            InitializeComponent();
        }
        public ConveyModuleDemoView(ConveyModule module) : this()
        {
            ConveyModule = module;
            _conveyModule = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("ConveyModule",
             typeof(ConveyModule), typeof(ConveyModuleDemoView), new PropertyMetadata());

        public ConveyModule ConveyModule
        {
            get => (ConveyModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private ConveyModule _conveyModule;

        private void RunBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _conveyModule.Reset();
                _conveyModule.ConveyMove();
            });
        }

        private void RunAndStopBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                _conveyModule.Reset();
                if (!_conveyModule.ConveyMoveSlowStop())
                { 
                    MessageBoxHelper.ShowError("执行失败！");
                }
            });

        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool isChecked = (bool)btn.IsChecked;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (isChecked == true)
                {
                    this._conveyModule.Pause();
                }
                else
                {
                    this._conveyModule.Resume();
                }
            });
        }
    }
}
