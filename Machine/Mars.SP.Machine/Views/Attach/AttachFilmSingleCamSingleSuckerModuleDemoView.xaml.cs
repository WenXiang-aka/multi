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
    public class AttachFilmSingleCamSingleSuckerModuleView : DemoUIBaseG<AttachFilmSingleCamSingleSuckerModule>
    {
    }

    /// <summary>
    /// AttachFilmSingleCamSingleSuckerModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AttachFilmSingleCamSingleSuckerModuleDemoView 
    {
        public AttachFilmSingleCamSingleSuckerModuleDemoView()
        {
            InitializeComponent();
            this.VisionDemo.CameraSimpleDemoView.MeasureEvent += CameraSimpleDemoView_MeasureEvent;
        }

        private void CameraSimpleDemoView_MeasureEvent()
        {
            this._module.ShowMeasureGeometryWindow();
        }
        public AttachFilmSingleCamSingleSuckerModuleDemoView(AttachFilmSingleCamSingleSuckerModule module) : this()
        {
            this._module = module;
            this.Module = module;

            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent;
        }

        private void Module_ShowCamWindowEvent()
        {
            this.Module.HTPFilmCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
            this.Module.HCheckAttachCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
            this.Module.HTPProductCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._module.GetCurrentImage();
        }
    }
}
