using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// RectAxis2DRegionView.xaml 的交互逻辑
    /// </summary>
    public partial class RectAxis2DRegionView : UserControl
    {
        public RectAxis2DRegionView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty RectAxis2DRegionProperty = DependencyProperty.Register("RectAxis2DRegion",
            typeof(RectAxis2DRegion), typeof(RectAxis2DRegionView), new PropertyMetadata());

        public RectAxis2DRegion RectAxis2DRegion
        {
            get => (RectAxis2DRegion)GetValue(RectAxis2DRegionProperty);
            set => SetValue(RectAxis2DRegionProperty, value);
        }
    }
}
