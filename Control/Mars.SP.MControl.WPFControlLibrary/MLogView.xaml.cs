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
    /// MLogView.xaml 的交互逻辑
    /// </summary>
    public partial class MLogView : UserControl
    {
        public MLogView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemProperty = DependencyProperty.Register("LogEntries", typeof(LogEntryCollection), typeof(MLogView));
        public LogEntryCollection LogEntries
        {
            get => (LogEntryCollection)GetValue(ParamDataItemProperty);
            set => SetValue(ParamDataItemProperty, value);
        }

        private void ClearLogBtn_Click(object sender, RoutedEventArgs e)
        {
            LogEntries.ClearLog();
        }
    }
}
