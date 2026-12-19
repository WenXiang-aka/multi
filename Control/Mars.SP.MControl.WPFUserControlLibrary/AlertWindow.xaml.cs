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
    /// AlertWindow.xaml 的交互逻辑
    /// </summary>
    public partial class AlertWindow : Window
    {
        public AlertWindow()
        {
            InitializeComponent();
            // 设置窗口为全屏，覆盖整个工作区
            this.WindowStyle = WindowStyle.None;
            this.WindowState = WindowState.Maximized;
            //this.Topmost = true; // 确保在最前端
            this.AllowsTransparency = true; // 允许透明背景以实现自定义视觉效果
        }

        public static readonly DependencyProperty AlertMessageProperty =
           DependencyProperty.Register("AlertMessage", typeof(string), typeof(AlertWindow), new PropertyMetadata("警报！"));

        public string AlertMessage
        {
            get { return (string)GetValue(AlertMessageProperty); }
            set { SetValue(AlertMessageProperty, value); }
        }

        // 启动闪烁动画
        public void StartBlinking()
        {
            // 动画在XAML中通过触发器或事件驱动，这里也可以包含启动逻辑
        }

        // 关闭报警窗口
        private void CloseAlert_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
