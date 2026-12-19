using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// SuckerMultiBlowChanelModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class SuckerMultiBlowChanelModuleDemoView 
    {
        public SuckerMultiBlowChanelModuleDemoView()
        {
            InitializeComponent();
        }
        public SuckerMultiBlowChanelModuleDemoView(SuckerMultiBlowChanelModule suckerModule) : this()
        {
            this.SuckerModule = suckerModule;
        }

        // 定义依赖属性
        public static readonly DependencyProperty SuckerModuleProperty = DependencyProperty.Register("SuckerModule", typeof(SuckerMultiBlowChanelModule), typeof(SuckerMultiBlowChanelModuleDemoView), new PropertyMetadata());

        public SuckerMultiBlowChanelModule SuckerModule
        {
            get => (SuckerMultiBlowChanelModule)GetValue(SuckerModuleProperty);
            set => SetValue(SuckerModuleProperty, value);
        }

        private void Suck_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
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
            }, "吸气", true);
        }

        private void Blow_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (SuckerModule != null && sender is ToggleButton btn)
                {
                    SuckerModule.Reset();
                    SuckerModule.Blow(false, btn.IsChecked == true);
                }
            }, "吹气", true);
           
        }

        private void SetBlowFlow_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowResultMessage(() =>
            {
                return SuckerModule.SetBlowFlowAnalogValue();
            }, "设置吹气流量", true);
        }
    }
}
