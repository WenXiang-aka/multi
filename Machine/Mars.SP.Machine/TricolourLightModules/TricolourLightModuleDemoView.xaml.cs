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

namespace Mars.SP.Machine
{
    /// <summary>
    /// TricolourLightModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class TricolourLightModuleDemoView
    {
        public TricolourLightModuleDemoView()
        {
            InitializeComponent();
        }

        public TricolourLightModuleDemoView(TricolourLightModule module) : this()
        {
            this._module = module;
            this.Module = module;
        }


        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
            typeof(TricolourLightModule), typeof(ProductSupplyControlModuleDemoView), new PropertyMetadata());

        public TricolourLightModule Module
        {
            get => (TricolourLightModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private TricolourLightModule _module;

        private void Twinkle_Btn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = (ToggleButton)sender;
            bool isChecked = (bool)toggleButton.IsChecked;
            if (isChecked)
            {
                Task.Run(() => this._module.StartOutputTwinkle());
            }
                
            else
                this._module.StopOutputTwinkle();
        }

        private void Await_Btn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = (ToggleButton)sender;
            bool isChecked = (bool)toggleButton.IsChecked;
            this._module.Await(isChecked);
        }

        private void NomalRunning_Btn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = (ToggleButton)sender;
            bool isChecked = (bool)toggleButton.IsChecked;
            this._module.NomalRunning(isChecked);
        }

        private void Alert_Btn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = (ToggleButton)sender;
            bool isChecked = (bool)toggleButton.IsChecked;
            this._module.Warning(isChecked);
        }

        private void Error_Btn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = (ToggleButton)sender;
            bool isChecked = (bool)toggleButton.IsChecked;
            this._module.Error(isChecked);
        }
    }
}
