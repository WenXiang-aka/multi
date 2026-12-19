using Mars.SP.HardWare;
using System;
using System.Windows;

namespace Mars.SP.MachineForSLT
{
    public class AGVDownCamLocateModuleView : DemoUIBaseG<AGVDownCamLocateModule>
    {
    }

    public partial class AGVDownCamLocateModuleDemoView : AGVDownCamLocateModuleView
    {
        public AGVDownCamLocateModuleDemoView()
        {
            InitializeComponent();
        }

        public AGVDownCamLocateModuleDemoView(AGVDownCamLocateModule module) : this()
        {
            Module = module;
            _module = module;
            this.Loaded += AGVDownCamLocateModuleDemoView_Loaded;
            //_module.SetHWindow(VisionDemo.SmartWindowControl.HalconWindow);
            _module.AlgorithmEditHandler = OpenAlgorithmEditView;
        }

        private void AGVDownCamLocateModuleDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            _module.SetHWindow(VisionDemo.SmartWindowControl.HalconWindow);

        }

        private bool OpenAlgorithmEditView()
        {
            //this._module.GetCurrentImage();
            return AGVDownCamRoiEditView.Edit(_module.CurrentImage, _module.AGVDownCamLocateAlgorParamPath, _module.DownCamAlgorParam, Window.GetWindow(this));
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, EventArgs e)
        {
            this._module.GetCurrentImage();
        }
    }
}