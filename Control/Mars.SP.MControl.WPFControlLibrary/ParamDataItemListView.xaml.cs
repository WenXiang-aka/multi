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
using static MaterialDesignThemes.Wpf.Theme;

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// ParamDataItemListView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamDataItemListView 
    {
        public ParamDataItemListView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemCollectionProperty = DependencyProperty.Register("ParamDataItemCollection",
            typeof(ObservableCollection<ParamDataItem>), typeof(ParamDataItemListView), new PropertyMetadata());

        public ObservableCollection<ParamDataItem> ParamDataItemCollection
        {
            get => (ObservableCollection<ParamDataItem>)GetValue(ParamDataItemCollectionProperty);
            set => SetValue(ParamDataItemCollectionProperty, value);
        }
    }
}
