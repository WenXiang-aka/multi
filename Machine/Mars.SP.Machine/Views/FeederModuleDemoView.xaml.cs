using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// FeederModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class FeederModuleDemoView
    {
        public FeederModuleDemoView()
        {
            InitializeComponent();
        }

        private FeederModule _feederModule;
        public FeederModuleDemoView(FeederModule feederModule):this()
        {
            Module = feederModule;
            this._feederModule = feederModule;
        }

        public static readonly DependencyProperty FeederModuleProperty = DependencyProperty.Register("Module",
             typeof(FeederModule), typeof(FeederModuleDemoView), new PropertyMetadata());

        public FeederModule Module
        {
            get => (FeederModule)GetValue(FeederModuleProperty);
            set => SetValue(FeederModuleProperty, value);
        }

        private void FeedBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._feederModule.Reset();
                this._feederModule.Feed();
            });
        }

        private void MoveToBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.Dispatcher.BeginInvoke(new Action(() => 
                {
                    this._feederModule.Reset();
                    this._feederModule.TrayMoveModule.MoveToByRowAndCol();
                }), null);
              
            });
        }
    }
}
