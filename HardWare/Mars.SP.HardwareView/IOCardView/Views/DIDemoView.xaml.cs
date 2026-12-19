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
    /// DIDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class DIDemoView : UserControl
    {
        public DIDemoView()
        {
            InitializeComponent();
        }
        // 定义依赖属性
        public static readonly DependencyProperty AxisProperty = DependencyProperty.Register("DigitInput", typeof(IDigitInput), typeof(DIDemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IDigitInput DigitInput
        {
            get => (IDigitInput)GetValue(AxisProperty);
            set => SetValue(AxisProperty, value);
        }
    }
}
