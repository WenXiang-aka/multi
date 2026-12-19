using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.Camera;
using Mars.SP.HardwareView.MotionCard;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// AxisAndCamera.xaml 的交互逻辑
    /// </summary>
    public partial class VisionDemoView
    {
        public VisionDemoView()
        {
            InitializeComponent();
        }
        // 定义依赖属性
        public static readonly DependencyProperty AxisXProperty = DependencyProperty.Register("AxisX", typeof(IAxis), typeof(VisionDemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IAxis AxisX
        {
            get => (IAxis)GetValue(AxisXProperty);
            set => SetValue(AxisXProperty, value);
        }

        public static readonly DependencyProperty AxisYProperty = DependencyProperty.Register("AxisY", typeof(IAxis), typeof(VisionDemoView), new PropertyMetadata());

        public IAxis AxisY
        {
            get => (IAxis)GetValue(AxisYProperty);
            set => SetValue(AxisYProperty, value);
        }

        public static readonly DependencyProperty AxisZProperty = DependencyProperty.Register("AxisZ", typeof(IAxis), typeof(VisionDemoView), new PropertyMetadata());

        public IAxis AxisZ
        {
            get => (IAxis)GetValue(AxisZProperty);
            set => SetValue(AxisZProperty, value);
        }

        public static readonly DependencyProperty AxisRProperty = DependencyProperty.Register("AxisR", typeof(IAxis), typeof(VisionDemoView), new PropertyMetadata());

        public IAxis AxisR
        {
            get => (IAxis)GetValue(AxisRProperty);
            set => SetValue(AxisRProperty, value);
        }

        public static readonly DependencyProperty AxisProperty = DependencyProperty.Register("Camera", typeof(CameraBase), typeof(VisionDemoView), new PropertyMetadata(null));

        public CameraBase Camera
        {
            get => (CameraBase)GetValue(AxisProperty);
            set => SetValue(AxisProperty, value);
        }

        public CameraSimpleDemoView CameraSimpleDemoView => this.CameraView;

        public HSmartWindowControlWPF SmartWindowControl => this.CameraView.HSmartWindowControl;


    }
}
