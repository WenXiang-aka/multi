using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
    public class TrayModuleView : DemoUIBaseG<TrayModule>
    {
    }

    /// <summary>
    /// TrayModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class TrayModuleDemoView
    {
        public TrayModuleDemoView():base()
        {
            InitializeComponent();
        }

        public TrayModuleDemoView(TrayModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void AddTrayLevel_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Tray tray = button.Tag as Tray;
            if (tray != null)
            {
                if (tray.Child == null)
                {
                    Tray tray1= tray.Child;
                    tray.Child = new Tray();
                    tray.Child.Child = tray1;
                    this.Module.GetTrays();
                }
            }
        }

        private void DelTrayLevel_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Tray tray = button.Tag as Tray;
            if (tray != null)
            {
                if (tray.Parent == null)
                {
                }
                else if (tray.Parent != null && tray.Child == null)
                {
                    tray.Parent.Child = null;
                    this.Module.GetTrays();
                }
                else if (tray.Parent != null && tray.Child != null)
                {
                    tray.Parent.Child = tray.Child;
                    this.Module.GetTrays();
                }
            }
        }
        List<ProductVisual> productVisuals=new List<ProductVisual>();
        private void RefreshCanvas_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.ProductsCanvas.ClearProducts();
                productVisuals = new List<ProductVisual>();
                var products = this.Module.Tray.GetAllProducts();
                if (products.Count == 0) return;
                double width = this.Module.Tray.ProductWidth.Value;
                double height = this.Module.Tray.ProducHeight.Value;
                double posMaxX = products.Max(p => p.Position.X);
                double posMaxY = products.Max(p => p.Position.Y);
                int index = 1;
                products.ForEach(p =>
                {
                    ProductVisual pv = new ProductVisual()
                    {
                        Level = p.Level,
                        Index = index,
                        Row = p.RowIndex,
                        Column = p.ColIndex,
                        ProductColor = Colors.Gray,
                        Rect = new Rect(p.Position.X, posMaxY - p.Position.Y, p.Width1, p.Height1)
                    };

                    index++;

                    productVisuals.Add(pv);
                });


                this.ProductsCanvas.AddProductVisual(productVisuals);
            }, isShowMessage: true);

        }

        private void test_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                productVisuals.ForEach(p => {
                    p.ProductColor = Colors.Red;
                    this.ProductsCanvas.UpdateProductVisual(p);
                    Thread.Sleep(10);
                });
            });
            
        }
    }
}

