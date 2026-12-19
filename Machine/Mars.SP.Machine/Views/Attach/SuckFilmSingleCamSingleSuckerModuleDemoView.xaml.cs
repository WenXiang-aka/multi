using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.TwoDView;
using System;
using System.Collections.Generic;
using System.Drawing;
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

namespace Mars.SP.Machine
{
    public class SuckFilmSingleCamSingleSuckerModuleView : DemoUIBaseG<SuckFilmSingleCamSingleSuckerModule>
    {
    }
    /// <summary>
    /// SuckFilmSingleCamSingleSuckerModuleView.xaml 的交互逻辑
    /// </summary>
    public partial class SuckFilmSingleCamSingleSuckerModuleDemoView
    {
        public SuckFilmSingleCamSingleSuckerModuleDemoView()
        {
            InitializeComponent();
            this.VisionDemo.CameraSimpleDemoView.MeasureEvent += CameraSimpleDemoView_MeasureEvent;
        }

        private void CameraSimpleDemoView_MeasureEvent()
        {
            this._module.ShowMeasureGeometryWindow();
        }

        public SuckFilmSingleCamSingleSuckerModuleDemoView(SuckFilmSingleCamSingleSuckerModule module) : this()
        {
            this._module = module;
            this.Module = module;
            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent; 
        }

        private void Module_ShowCamWindowEvent()
        {
            this.Module.HTPFilmCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
            this.Module.HCheckFilmCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._module.GetCurrentImage();
        }
    }
}
