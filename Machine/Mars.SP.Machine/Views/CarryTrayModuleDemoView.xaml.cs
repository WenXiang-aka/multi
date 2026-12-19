using Mars.SP.MControl;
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
    public partial class CarryTrayModuleDemoView
    {
        public CarryTrayModuleDemoView()
        {
            InitializeComponent();
        }
        public CarryTrayModuleDemoView(CarryTrayModule module) : this()
        {
            CarryTrayModule = module;
            _module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("CarryTrayModule",
             typeof(CarryTrayModule), typeof(CarryTrayModuleDemoView), new PropertyMetadata());

        public CarryTrayModule CarryTrayModule
        {
            get => (CarryTrayModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private CarryTrayModule _module;

        private void MoveToTakeZBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToTakeDownZ();
            });
        }

        private void MoveToPutZBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToPutDownZ();
            });
        }

        private void MoveToSafeZBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToSafeZ();
            });
        }

        private void TakeTrayBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetTray();
            });
        }

        private void PutTrayBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.PutTray();
            });
        }

        private void CylinderExtendBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.CarryExtend();
            });
        }

        private void CylinderShrinkBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.CarryShrink();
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
                    this._module.Pause();
                }
                else
                {
                    this._module.Resume();
                }
            });
        }
    }
}
