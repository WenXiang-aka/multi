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
    /// TransferTrayModuleViewModule.xaml 的交互逻辑
    /// </summary>
    public partial class TransferTrayModuleDemoView
    {
        public TransferTrayModuleDemoView()
        {
            InitializeComponent();
        }

        public TransferTrayModuleDemoView(TransferTrayModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }


        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
             typeof(TransferTrayModule), typeof(TransferTrayModuleDemoView), new PropertyMetadata());

        public TransferTrayModule Module
        {
            get => (TransferTrayModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private TransferTrayModule _module;

        private void PutTaryBtn_Click(object sender, RoutedEventArgs e)
        {

            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.PutTray();
            });
        }

        private void TakeTaryBtn_Click(object sender, RoutedEventArgs e)
        {

            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._module.Reset();
                this._module.GetTray();
            });
        }
    }

}
