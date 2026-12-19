using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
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
using static MaterialDesignThemes.Wpf.Theme;
using ToggleButton = System.Windows.Controls.Primitives.ToggleButton;

namespace Mars.SP.Machine
{
    /// <summary>
    /// ProductSupplyControlModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ProductSupplyControlModuleDemoView 
    {
        public ProductSupplyControlModuleDemoView()
        {
            InitializeComponent();
        }
        public ProductSupplyControlModuleDemoView(ProductSupplyControlModule module) : this()
        {
            this.ProductSupplyControlModule = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("ProductSupplyControlModule",
            typeof(ProductSupplyControlModule), typeof(ProductSupplyControlModuleDemoView), new PropertyMetadata());

        public ProductSupplyControlModule  ProductSupplyControlModule
        {
            get => (ProductSupplyControlModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }
        private ProductSupplyControlModule _module;

        private void CheckInputBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
            {
                bool ischecked = (bool)toggleButton.IsChecked;
                ErrorProcessHelper.AsynCatchAndShowMessage(() =>
                {
                    this._module.Reset();
                    if (ischecked)
                        this._module.StartCheckInputState();
                    else
                        this._module.StopCheckInputState();
                });
            }
        }

        private void OutputTwinkleBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
            {
                bool ischecked = (bool)toggleButton.IsChecked;
                ErrorProcessHelper.AsynCatchAndShowMessage(() =>
                {
                    this._module.Reset();
                    if (ischecked)
                        this._module.StartOutputTwinkle();
                    else
                        this._module.StopOutputTwinkle();
                });
            }
        }

        private void OKSupplyTest_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.OKSupply();
            });
        }

        private void NGSupplyTest_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.NGSupply();
            });
        }
    }
}
