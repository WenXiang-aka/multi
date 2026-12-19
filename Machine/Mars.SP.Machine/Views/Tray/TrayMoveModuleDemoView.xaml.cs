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
    /// TrayMoveModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class TrayMoveModuleDemoView 
    {
        public TrayMoveModuleDemoView()
        {
            InitializeComponent();
        }
        private TrayMoveModule _trayModule;
        public TrayMoveModuleDemoView(TrayMoveModule trayModule) : this()
        {
            Module = trayModule;
            this._trayModule = trayModule;
        }

        public static readonly DependencyProperty TrayModuleModuleProperty = DependencyProperty.Register("Module",
             typeof(TrayMoveModule), typeof(TrayMoveModuleDemoView), new PropertyMetadata());

        public TrayMoveModule Module
        {
            get => (TrayMoveModule)GetValue(TrayModuleModuleProperty);
            set => SetValue(TrayModuleModuleProperty, value);
        }
        private void MoveToBtn_Click(object sender, RoutedEventArgs e)
        {
            this._trayModule = Module;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._trayModule.Reset();
                //this.Dispatcher.BeginInvoke(new Action(() =>
                //{
                this._trayModule.MoveToByRowAndCol();
                //}), null);

            });
        }
    }
}
