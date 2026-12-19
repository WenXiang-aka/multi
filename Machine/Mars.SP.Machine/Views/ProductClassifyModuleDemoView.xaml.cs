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

namespace Mars.SP.Machine
{
    /// <summary>
    /// ProductClassifyModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ProductClassifyModuleDemoView
    {
        public ProductClassifyModuleDemoView()
        {
            InitializeComponent();
        }

        public ProductClassifyModuleDemoView(ProductClassifyModule  module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        // 定义依赖属性
        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
            typeof(ProductClassifyModule), typeof(ProductClassifyModuleDemoView), new PropertyMetadata());

        public ProductClassifyModule Module
        {
            get => (ProductClassifyModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private ProductClassifyModule _module;

        private void MoveToSafeZ_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToSafeZ();
            });
        }

        private void MoveToGetOKZ_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToGetOKZ();
            });
        }

        private void MoveToPutOKZ_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToPutOKZ();
            });
        }
        private void MoveToGetNGZ_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToGetNGZ();
            });
        }

        private void MoveToPutNGZ_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToPutNGZ();
            });
        }

        private void GetNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetNGProduct();
            });
        }

      

        private void PutNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.PutNGProduct();
            });
        }

        private void GetOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetOKProduct();
            });
        }

        private void TPOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.IsDemo = true;
                this._module.DownCamProductTPFilmAndCalculate( EProductType.OK);
                this._module.IsDemo = false;
            });

        }

        private void TPNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.IsDemo = true;
                this._module.DownCamProductTPFilmAndCalculate(EProductType.NG);
                this._module.IsDemo = false;
            },isShowMessage:true);
        }

        private void PutOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.PutOKProduct();
            });
        }

        private void GetAndPutNGProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetAndPutNGProduct();
            });
        }

        private void GetAndPutOKProductBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetAndPutOKProduct();
            });
        }

        private void MoveToChangeOKTrayPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToChangeOKTrayPos();
            });
        }

        private void MoveToChangeNGTrayPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.MoveToChangeNGTrayPos();
            });
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            this._module.GetCurrentImage();
        }
    }
}
