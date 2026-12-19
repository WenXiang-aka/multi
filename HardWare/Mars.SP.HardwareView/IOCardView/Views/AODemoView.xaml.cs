using Mars.SP.HardWare;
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

namespace Mars.SP.HardwareView.IOCardView
{
    /// <summary>
    /// AODemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AODemoView : UserControl
    {
        public AODemoView()
        {
            InitializeComponent();
        }
      
        // 定义依赖属性
        public static readonly DependencyProperty AnalogOutputProperty = DependencyProperty.Register("AnalogOutput", typeof(IAnalogOutput), typeof(AODemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IAnalogOutput AnalogOutput
        {
            get => (IAnalogOutput)GetValue(AnalogOutputProperty);
            set => SetValue(AnalogOutputProperty, value);
        }

        private void AnalogOutput_Btn_Click(object sender, RoutedEventArgs e)
        {
            this.AnalogOutput.SetOutput(this.AnalogOutput.Value);
        }

        private void GetAnalogOutput_Btn_Click(object sender, RoutedEventArgs e)
        {
            this.AnalogOutput.GetOutput(out double value);
            this.AnalogOutput.Value = value;
        }
    }
}
