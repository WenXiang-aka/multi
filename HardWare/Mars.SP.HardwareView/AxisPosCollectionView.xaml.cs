using Mars.SP.HardWare;
using Mars.SP.HardwareView.IOCardView.Views;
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
    /// AxisPosCollectionView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisPosCollectionView : UserControl
    {
        public AxisPosCollectionView()
        {
            InitializeComponent();
        }


        // 定义依赖属性
        public static readonly DependencyProperty AxisPosCollectionsProperty = DependencyProperty.Register("AxisPosCollections",
            typeof(ObservableCollection<AxisPosCollection>), typeof(AxisPosCollectionView), new PropertyMetadata());

        public ObservableCollection<AxisPosCollection>  AxisPosCollections
        {
            get => (ObservableCollection<AxisPosCollection>)GetValue(AxisPosCollectionsProperty);
            set => SetValue(AxisPosCollectionsProperty, value);
        }
    }
}
