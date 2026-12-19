using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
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

namespace Mars.SP.HardwareView.IOCardView
{
    /// <summary>
    /// DODemoView.xaml 的交互逻辑
    /// </summary>
    public partial class DODemoView : UserControl
    {
        public DODemoView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty DigitOutputProperty = DependencyProperty.Register("DigitOutput", typeof(IDigitOutput), typeof(DODemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IDigitOutput DigitOutput
        {
            get => (IDigitOutput)GetValue(DigitOutputProperty);
            set => SetValue(DigitOutputProperty, value);
        }

        private void DigitOutput_Btn_Click(object sender, RoutedEventArgs e)
        {
            DigitOutput.SetOutput(DigitOutput.Value);
        }
    }
}
