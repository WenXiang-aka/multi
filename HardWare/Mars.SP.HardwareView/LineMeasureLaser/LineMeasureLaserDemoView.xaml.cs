using Mars.SP.HardWare;
using Mars.SP.MControl;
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
    /// LineMeasureLaserDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class LineMeasureLaserDemoView
    {
        private LineMeasureLaserBase  _lineMeasureLaserBase;
        public LineMeasureLaserBase LineMeasureLaserBase
        {
            get => _lineMeasureLaserBase;
            set => UpdateProperty(ref _lineMeasureLaserBase, value);
        }
        public LineMeasureLaserDemoView()
        {
            InitializeComponent();
        }

        public LineMeasureLaserDemoView(LineMeasureLaserBase lineMeasureLaserBase) : this()
        {
            this.LineMeasureLaserBase = lineMeasureLaserBase;
            this.DataContext = this;
        }
        private void OpenLineLaser_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._lineMeasureLaserBase.Initialize();
            }, "打开相机", true);
        }

        private void CloseLineLaser_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._lineMeasureLaserBase.Close();
            }, "关闭相机", true);

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Camera3DSimpleView.ShowAndTrasfer3D(this.XNumericUpDown.Value, this.YNumericUpDown.Value, this.ZNumericUpDown.Value);
        }

        private void Stop3DShow_Click(object sender, RoutedEventArgs e)
        {
            Camera3DSimpleView.Stop3D();
        }
    }
}
