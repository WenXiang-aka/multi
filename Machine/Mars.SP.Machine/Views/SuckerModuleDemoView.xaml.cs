using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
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
    /// SuckerModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class SuckerModuleDemoView
    {
        public SuckerModuleDemoView()
        {
            InitializeComponent();
        }

        public SuckerModuleDemoView(SuckerModule suckerModule) : this()
        {
            this.SuckerModule = suckerModule;
        }

        // 定义依赖属性
        public static readonly DependencyProperty SuckerModuleProperty = DependencyProperty.Register("SuckerModule", typeof(SuckerModule), typeof(SuckerModuleDemoView), new PropertyMetadata());

        public SuckerModule SuckerModule
        {
            get => (SuckerModule)GetValue(SuckerModuleProperty);
            set => SetValue(SuckerModuleProperty, value);
        }

        private void Suck_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (SuckerModule != null && sender is ToggleButton btn)
            {
                SuckerModule.Reset();
                if (btn.IsChecked == true)
                {
                    SuckerModule.Suck();
                }
                else
                {
                    SuckerModule.StopSuck();
                }
            }
        }

        private void Blow_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (SuckerModule != null && sender is ToggleButton btn)
            {
                SuckerModule.Reset();
                SuckerModule.Blow(false, btn.IsChecked == true);
            }
        }
    }
}
