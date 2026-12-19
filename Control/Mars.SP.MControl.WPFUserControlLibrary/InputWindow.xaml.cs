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
using System.Windows.Shapes;

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    /// <summary>
    /// InputWindow.xaml 的交互逻辑
    /// </summary>
    public partial class InputWindow 
    {
        public InputWindow()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private ParamDataItem _paramDataItem;
        public ParamDataItem ParamDataItem
        {
            get { return _paramDataItem; }
            set { UpdateProperty(ref _paramDataItem, value); }
        }

        // “确定”按钮点击事件
        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            // 通过设置DialogResult为true来关闭窗口，并指示结果为“确定”
            this.DialogResult = true;
        }

        // “取消”按钮点击事件
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // 设置DialogResult为false，指示结果为“取消”
            this.DialogResult = false;
        }
    }
}
