using Mars.SP.HardWare;

namespace Mars.SP.MachineForSLT
{
    public class AGVGetPutProductModuleView : DemoUIBaseG<AGVGetPutProductModule>
    {
    }

    public partial class AGVGetPutProductModuleDemoView : AGVGetPutProductModuleView
    {
        public AGVGetPutProductModuleDemoView()
        {
            InitializeComponent();
        }

        public AGVGetPutProductModuleDemoView(AGVGetPutProductModule module) : this()
        {
            this.Module = module;
            this._module = module;

            module.RefreshModules();

            MainCommandView.Module = module;

            if (module.AGVGetPutProductPosModule != null)
            {
                PosCommandView.Module = module.AGVGetPutProductPosModule;

                VisionDemo.AxisX = module.AGVGetPutProductPosModule.AxisX;
                VisionDemo.AxisY = module.AGVGetPutProductPosModule.AxisY;
                VisionDemo.AxisZ = module.AGVGetPutProductPosModule.AxisZ;
            }
        }
    }
}