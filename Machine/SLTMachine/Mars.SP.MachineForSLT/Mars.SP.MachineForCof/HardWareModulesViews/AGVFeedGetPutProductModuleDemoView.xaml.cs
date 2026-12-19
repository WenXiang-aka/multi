using Mars.SP.HardWare;

namespace Mars.SP.MachineForSLT
{
    public class AGVFeedGetPutProductModuleView : DemoUIBaseG<AGVFeedGetPutProductModule>
    {
    }

    public partial class AGVFeedGetPutProductModuleDemoView : AGVFeedGetPutProductModuleView
    {
        public AGVFeedGetPutProductModuleDemoView()
        {
            InitializeComponent();
        }

        public AGVFeedGetPutProductModuleDemoView(AGVFeedGetPutProductModule module) : this()
        {
            Module = module;
            _module = module;
            MainCommandView.Module = module;

            if (module.GetPutProductPosModule != null)
            {
                PosCommandView.Module = module.GetPutProductPosModule;
                VisionDemo.AxisX = module.GetPutProductPosModule.AxisX;
                VisionDemo.AxisY = module.GetPutProductPosModule.AxisY;
                VisionDemo.AxisZ = module.GetPutProductPosModule.AxisZ;
            }
            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent;
        }

        private void Module_ShowCamWindowEvent()
        {
            if (this.Module.SourceTrayPositionModule != null)
            {
                this.Module.SourceTrayPositionModule.SetHWindow(this.VisionDemo.SmartWindowControl.HalconWindow, this.VisionDemo.SmartWindowControl.HalconWindow);
                this.Module.SetScanCodeWindow(this.VisionDemo.SmartWindowControl.HalconWindow);
            }
        }
    }
}