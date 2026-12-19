using Mars.SP.HardWare;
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
    /// FeederModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class VisionCheckModuleDemoView
    {
        public VisionCheckModuleDemoView()
        {
            InitializeComponent();
        }

        private VisionCheckModule _moveModule;
        public VisionCheckModuleDemoView(VisionCheckModule moveModule) : this()
        {
            Module = moveModule;
            this._moveModule = moveModule;
        }

        public static readonly DependencyProperty MoveModuleProperty = DependencyProperty.Register("Module",
             typeof(VisionCheckModule), typeof(VisionCheckModuleDemoView), new PropertyMetadata());

        public VisionCheckModule Module
        {
            get => (VisionCheckModule)GetValue(MoveModuleProperty);
            set => SetValue(MoveModuleProperty, value);
        }

        private void MoveToBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._moveModule.Reset();
                this._moveModule.TrayMoveModule.MoveToByRowAndCol();
            });
        }

        private void VisionCheckBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._moveModule.Reset();
                this._moveModule.BeforOutPutSet();
                Thread.Sleep(200);
                this._moveModule.VisionCheck(out bool isOK, out bool isOK1, out bool isOK2);
                this._moveModule.AfterOutPutSet();
            });
        }

        private void AllProductVisionCheckStartBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._moveModule.Reset();
                this._moveModule.ProductListVision();
            });
        }

        private void AllProductVisionCheckStopBtn_Click(object sender, RoutedEventArgs e)
        {
            this._moveModule.Stop();
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool isChecked = (bool)btn.IsChecked;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                if (isChecked == true)
                {
                    this._moveModule.Pause();
                }
                else
                {
                    this._moveModule.Resume();
                }
            });
        }
    }
}
