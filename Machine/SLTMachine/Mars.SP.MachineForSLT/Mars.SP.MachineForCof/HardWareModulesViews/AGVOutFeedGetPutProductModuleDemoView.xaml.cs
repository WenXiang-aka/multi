using Mars.SP.HardWare;

namespace Mars.SP.MachineForSLT
{
    public class AGVOutFeedGetPutProductModuleView : DemoUIBaseG<AGVOutFeedGetPutProductModule>
    {
    }

    public partial class AGVOutFeedGetPutProductModuleDemoView : AGVOutFeedGetPutProductModuleView
    {
        public AGVOutFeedGetPutProductModuleDemoView()
        {
            InitializeComponent();
        }

        public AGVOutFeedGetPutProductModuleDemoView(AGVOutFeedGetPutProductModule module) : this()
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

            if (module.TargetTrayPositionModule != null) VisionDemo.Camera = module.TargetTrayPositionModule.CurrentCam;
            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent;
        }

        private void Module_ShowCamWindowEvent()
        {
            if (this.Module.TargetTrayPositionModule != null)
            {
                this.Module.TargetTrayPositionModule.HTPMarkCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
                this.Module.TargetTrayPositionModule.HTPMarkCamWindow2 = this.VisionDemo.SmartWindowControl.HalconWindow;
                this.Module.SetScanCodeWindow(this.VisionDemo.SmartWindowControl.HalconWindow);
            }
        }
    }
}