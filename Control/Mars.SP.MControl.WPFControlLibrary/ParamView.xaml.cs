using MaterialDesignThemes.Wpf;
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

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// ParamView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamView : UserControl
    {
        public ParamView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemProperty = DependencyProperty.Register("ParamData", typeof(ParamDataItem), typeof(ParamView));
        public ParamDataItem ParamData
        {
            get => (ParamDataItem)GetValue(ParamDataItemProperty);
            set => SetValue(ParamDataItemProperty, value);
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            myPopup.IsOpen = true;
        }
    }
}
