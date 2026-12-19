using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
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

namespace Mars.SP.Machine
{
    /// <summary>
    /// PointMeasureLaserModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class PointMeasureLaserModuleDemoView
    {
        public PointMeasureLaserModuleDemoView()
        {
            InitializeComponent();
        }

        PointMeasureLaserModule _pointMeasureLaserModule;
        public PointMeasureLaserModuleDemoView(PointMeasureLaserModule  pointMeasureLaser) : this()
        {
            Module = pointMeasureLaser;
            this._pointMeasureLaserModule = pointMeasureLaser;
        }

        public static readonly DependencyProperty PointMeasureLaserModuleProperty = DependencyProperty.Register("Module",
             typeof(PointMeasureLaserModule), typeof(PointMeasureLaserModuleDemoView), new PropertyMetadata());

        public PointMeasureLaserModule Module
        {
            get => (PointMeasureLaserModule)GetValue(PointMeasureLaserModuleProperty);
            set => SetValue(PointMeasureLaserModuleProperty, value);
        }

        private void MoveAndGetLaserDataBtn_Click(object sender, RoutedEventArgs e)
        {
            this._pointMeasureLaserModule.TrayMoveModule.MoveToByRowAndCol();
            Thread.Sleep(200);
            this.Module.GetLaserMeaserData((int)this.Module.Chanel.Value,out double value);
            this.Module.MeasureValue.Value = value;
        }

        private void AllProductLaserMeasureStartBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._pointMeasureLaserModule.Reset();
                this._pointMeasureLaserModule.ProductListPointMeasureLaser();
            });
        }

        private void AllProductLaserMeasureStopBtn_Click(object sender, RoutedEventArgs e)
        {
            this._pointMeasureLaserModule.Stop();
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool isChecked = (bool)btn.IsChecked;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (isChecked == true)
                {
                    this._pointMeasureLaserModule.Pause();
                }
                else
                {
                    this._pointMeasureLaserModule.Resume();
                }
            });
        }

        private void SetProgramNumberBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowResultMessage(() =>
            {
                return this._pointMeasureLaserModule.SetHardWareParam();

            }, "激光测高仪设置参数", true);
        }
    }
}
