using Mars.SP.HardWare;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// PointMeasureLaserConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class PointMeasureLaserConfigView
    {
        private PointMeasureLaserBase _pointLaser;
    
        public PointMeasureLaserConfigView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += PointMeasureLaserConfigView_Loaded;
        }

        private void PointMeasureLaserConfigView_Loaded(object sender, RoutedEventArgs e)
        {
            this.MyPropertyGrid.SelectedObject = this._pointLaser.DeviceParam;
        }

        public PointMeasureLaserConfigView(PointMeasureLaserBase pointLaserBase) : this()
        {
            this._pointLaser = pointLaserBase;
        }

        private void ParamSaveBtn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // 模拟按下Tab键，切换到下一个可聚焦控件
            var request = new TraversalRequest(FocusNavigationDirection.Next);
            MoveFocus(request); // 焦点移至下一单元格

            // 提交参数保存
            DevicesManager.Instance.Save();
 
        }

        private void ParamSaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // 模拟按下Tab键，切换到下一个可聚焦控件
            var request = new TraversalRequest(FocusNavigationDirection.Next);
            MoveFocus(request); // 焦点移至下一单元格

            // 提交参数保存
            DevicesManager.Instance.Save();
        }

    }
}
