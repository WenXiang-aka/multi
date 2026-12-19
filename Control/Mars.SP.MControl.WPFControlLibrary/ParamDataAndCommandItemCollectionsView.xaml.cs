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
    /// ParamDataAndCommandItemCollectionsView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamDataAndCommandItemCollectionsView 
    {
        public ParamDataAndCommandItemCollectionsView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataAndCommandItemCollectionsProperty = DependencyProperty.Register("ParamDataAndCommandItemCollections",
            typeof(ObservableCollection<ParamDataAndCommandItemCollection>), typeof(ParamDataAndCommandItemCollectionsView), new PropertyMetadata());

        public ObservableCollection<ParamDataAndCommandItemCollection>  ParamDataAndCommandItemCollections
        {
            get => (ObservableCollection<ParamDataAndCommandItemCollection>)GetValue(ParamDataAndCommandItemCollectionsProperty);
            set => SetValue(ParamDataAndCommandItemCollectionsProperty, value);
        }
    }
}
