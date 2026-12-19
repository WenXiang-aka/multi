using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.Vision.TwoDView;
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
    public class GripperPosCalibModuleView : DemoUIBaseG<GripperPosCalibModule>
    {
    }
    /// <summary>
    /// GripperPosCalibModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class GripperPosCalibModuleDemoView 
    {
        private HWindow DrawIOWindow => this.DrawingObj.HWindow;
        public GripperPosCalibModuleDemoView()
        {
            InitializeComponent();
        }

        public GripperPosCalibModuleDemoView(GripperPosCalibModule module) : this()
        {
            this.Module = module;
            this._module = module;
            this.DrawingObj.DelCurrentObjectEvent += DrawingObj_DelCurrentObjectEvent;
            this.DrawingObj.AddDrawObjEvent += DrawingObj_AddDrawObjEvent;
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this._module != null)
                {
                    this._module.GetCurrentImage();
                    if (this._module.CurrentImage != null) this.DrawingObj.SetImg(this._module.CurrentImage);
                    if (this._module.CurrentROI != null) this._module.CurrentROI.HDrawObjs.Clear();
                    e.Handled = true;
                    //if (this._module.CurrentROI != null || this._module.CurrentROI.HDrawObjs.Count != 0) this.DrawingObj.SetHDrawObjs(this._module.CurrentROI);
                }
            });
        }

        private void DrawingObj_AddDrawObjEvent(HDrawObj obj)
        {
            this._module.CurrentROI.HDrawObjs.Add(obj);
        }

        private void DrawingObj_DelCurrentObjectEvent(HDrawObj obj)
        {
            this._module.CurrentROI.HDrawObjs.Remove(obj);
        }
    }
}
