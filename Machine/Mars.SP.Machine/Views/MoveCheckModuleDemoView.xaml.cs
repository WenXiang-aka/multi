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
    public partial class MoveCheckModuleDemoView
    {
        public MoveCheckModuleDemoView()
        {
            InitializeComponent();
        }

        private MoveCheckModule _moveCheckModule;
        public MoveCheckModuleDemoView(MoveCheckModule moveCheckModule) : this()
        {
            Module = moveCheckModule;
            this._moveCheckModule = moveCheckModule;
        }

        public static readonly DependencyProperty MoveCheckModuleProperty = DependencyProperty.Register("Module",
             typeof(MoveCheckModule), typeof(MoveCheckModuleDemoView), new PropertyMetadata());

        public MoveCheckModule Module
        {
            get => (MoveCheckModule)GetValue(MoveCheckModuleProperty);
            set => SetValue(MoveCheckModuleProperty, value);
        }

        //private void FeedBtn_Click(object sender, RoutedEventArgs e)
        //{
        //    ErrorProcessHelper.AsynCatchAndShowMessage(() =>
        //    {
        //        this._moveModule.Feed();
        //    });
        //}

        private void MoveToBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    this._moveCheckModule.Reset();
                    this._moveCheckModule.TrayMoveModule.MoveToByRowAndCol();
                }), null);

            });
        }
    }
}
