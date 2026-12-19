using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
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
    /// CameraCommonConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraCommonConfigView 
    {
        public CameraCommonConfigView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty GroupBoxHeaderProperty = DependencyProperty.Register("GroupBoxHeader", typeof(string), typeof(CameraCommonConfigView));
        public string GroupBoxHeader
        {
            get => (string)GetValue(GroupBoxHeaderProperty);
            set => SetValue(GroupBoxHeaderProperty, value);
        }

        public static readonly DependencyProperty CameraProperty = DependencyProperty.Register("Camera", typeof(CameraBase), typeof(CameraCommonConfigView));
        public CameraBase Camera
        {
            get => (CameraBase)GetValue(CameraProperty);
            set => SetValue(CameraProperty, value);

        }

        public static readonly DependencyProperty CameraCommmonParamProperty = DependencyProperty.Register("CameraCommmonParam", typeof(CameraCommmonParam), typeof(CameraCommonConfigView));
        public CameraCommmonParam CameraCommmonParam
        {
            get => (CameraCommmonParam)GetValue(CameraCommmonParamProperty);
            set => SetValue(CameraCommmonParamProperty, value);
        }

        private void CamParamSetBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                bool rtn = CameraCommmonParam.SetCommonParamToCamera(this.Camera);
                if (rtn) MessageBoxHelper.ShowMessage("相机通用参数设置成功！");
                else MessageBoxHelper.ShowError("相机通用参数设置失败！");

            }, "设置相机通用参数", true);

        }
    }
}
