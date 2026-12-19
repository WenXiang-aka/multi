using Mars.SP.HardWare;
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

namespace Mars.SP.MachineForSLT
{
    public class RobotPositionTrayMoveModuleView : DemoUIBaseG<RobotPositionTrayMoveModule> { }

    /// <summary>
    /// RobotPositionTrayMoveModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class RobotPositionTrayMoveModuleDemoView
    {
        public RobotPositionTrayMoveModuleDemoView()
        {
            InitializeComponent();
        }

        public RobotPositionTrayMoveModuleDemoView(RobotPositionTrayMoveModule module) : this()
        {
            this.Module = module;
            this._module = module;
            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent;
        }

        private void Module_ShowCamWindowEvent()
        {
            this.Module.HTPMarkCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
            this.Module.HTPMarkCamWindow2 = this.VisionDemo.SmartWindowControl.HalconWindow;
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._module.GetCurrentImage();
        }
    }
}
