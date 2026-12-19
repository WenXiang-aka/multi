using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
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

namespace Mars.SP.MachineForCof
{
    public class CheckIsHaveFilmModuleView : DemoUIBaseG<CheckIsHaveFilmModule>
    {
    }

    /// <summary>
    /// CheckIsHaveFilmModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class CheckIsHaveFilmModuleDemoView
    {
        public CheckIsHaveFilmModuleDemoView()
        {
            InitializeComponent();
        }

        public CheckIsHaveFilmModuleDemoView(CheckIsHaveFilmModule module) : this()
        {
            this._module = module;
            this.Module = module;
            this.Module.HUpCheckFilmWindow = this.VisionDemo.SmartWindowControl.HalconWindow;
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._module.GetCurrentImage();
        }

        private void IsHaveFilmCheckBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(()=>
            {
                this._module.Reset();
                this._module.UpCamCheckIsHaveFilm();
            });
        }

        private void ProductPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.UpCamTPProductPosOffset();
            });
        }

        private void GetProductBasePosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetUpCamProductBasePose();
            });
        }
    }
}
