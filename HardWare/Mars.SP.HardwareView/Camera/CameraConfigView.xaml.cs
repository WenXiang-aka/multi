using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Mars.SP.HardwareView.Camera
{
    /// <summary>
    /// CameraConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraConfigView 
    {
        public CameraConfigView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += CameraConfigView_Loaded; ;
        }

        private CameraBase _camera;
        public CameraConfigView(CameraBase camera) : this()
        {
            this._camera = camera;
        }

        private void CameraConfigView_Loaded(object sender, RoutedEventArgs e)
        {
            this.MyPropertyGrid.SelectedObject = this._camera.DeviceParam;
        }

        private void ParamSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // 模拟按下Tab键，切换到下一个可聚焦控件
            var request = new TraversalRequest(FocusNavigationDirection.Next);
            MoveFocus(request); // 焦点移至下一单元格

            // 提交参数保存
            DevicesManager.Instance.Save();
        }

        // 辅助方法：递归查找所有子元素
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
    }
}
