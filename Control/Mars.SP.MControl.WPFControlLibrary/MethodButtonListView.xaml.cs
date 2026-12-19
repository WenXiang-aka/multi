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
    /// MethodButtonListView.xaml 的交互逻辑
    /// </summary>
    public partial class MethodButtonListView 
    {
        public MethodButtonListView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty MethodCommandInfoCollectionnProperty = DependencyProperty.Register(nameof(MethodCommandInfoCollection),
            typeof(ObservableCollection<MethodCommandInfo>), typeof(MethodButtonListView), new PropertyMetadata());

        public ObservableCollection<MethodCommandInfo> MethodCommandInfoCollection
        {
            get => (ObservableCollection<MethodCommandInfo>)GetValue(MethodCommandInfoCollectionnProperty);
            set => SetValue(MethodCommandInfoCollectionnProperty, value);
        }
    }
}
