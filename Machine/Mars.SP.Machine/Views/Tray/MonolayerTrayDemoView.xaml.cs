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

namespace Mars.SP.Machine
{
    public class MonolayerTrayView : DemoUIBaseG<MonolayerTrayModule>
    {
    }

    /// <summary>
    /// MonolayerTrayDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MonolayerTrayDemoView
    {
        public MonolayerTrayDemoView()
        {
            InitializeComponent();
        }

        public MonolayerTrayDemoView(MonolayerTrayModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        private void Generate_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._module.Tray.GenProducts();
        }

        private void AddMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this._module.Tray.Products.Add(new Product() { Index = this._module.Tray.Products.Count + 1 });
        }

        private void RemoveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            this._module.Tray.Products.Remove(this._module.Tray.CurrentProduct);
        }
    }
}
