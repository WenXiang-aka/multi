using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// CommomConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class CommomConfigView 
    {
        public CommomConfigView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += CameraConfigView_Loaded; ;
        }

      
        private DeviceBase _device;
        public CommomConfigView(DeviceBase device) : this()
        {
            this._device = device;
        }

        private bool _isShowSaveBtn = true;
        public bool IsShowSaveBtn
        {
            get => this._isShowSaveBtn;
            set => UpdateProperty(ref this._isShowSaveBtn, value);
        }
        public void SetDevice(DeviceBase device)
        {
            this._device = device;
        }
        private void CameraConfigView_Loaded(object sender, RoutedEventArgs e)
        {
            this.RefreshView();
        }

        public void RefreshView()
        {
            if (this._device != null && this._device.DeviceParam != null)
            {
                this.MyPropertyGrid.SelectedObject = null;
                this.MyPropertyGrid.SelectedObject = this._device.DeviceParam;
            }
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
