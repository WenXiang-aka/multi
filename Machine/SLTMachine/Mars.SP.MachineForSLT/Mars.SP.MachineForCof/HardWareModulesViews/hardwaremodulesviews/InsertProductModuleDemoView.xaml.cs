using Mars.SP.HardWare;
using Mars.SP.Machine;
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
    public class InsertProductModuleView : DemoUIBaseG<InsertProductModule>
    {
    }

    /// <summary>
    /// InsertProductModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class InsertProductModuleDemoView
    {
        public InsertProductModuleDemoView()
        {
            InitializeComponent();
        }

        public InsertProductModuleDemoView(InsertProductModule module) : this()
        {
            this.Module = module;
            this._module = module;
            this.Module.ShowCamWindowEvent += Module_ShowCamWindowEvent;
        }

        private void Module_ShowCamWindowEvent()
        {
            if (this.Module.PositionTrayMoveModule != null)
            {
                this.Module.PositionTrayMoveModule.HTPMarkCamWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
                this.Module.PositionTrayMoveModule.HTPMarkCamWindow2 = this.VisionDemo.SmartWindowControl.HalconWindow;
            }
        }
    }
}

