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

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// ParamDataItemCollectionsView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamDataItemCollectionsView
    {
        public ParamDataItemCollectionsView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemCollectionsProperty = DependencyProperty.Register("ParamDataItemCollections",
            typeof(ObservableCollection<ParamDataItemCollection>), typeof(ParamDataItemCollectionsView), new PropertyMetadata());

        public ObservableCollection<ParamDataItemCollection> ParamDataItemCollections
        {
            get => (ObservableCollection<ParamDataItemCollection>)GetValue(ParamDataItemCollectionsProperty);
            set => SetValue(ParamDataItemCollectionsProperty, value);
        }
    }
}
