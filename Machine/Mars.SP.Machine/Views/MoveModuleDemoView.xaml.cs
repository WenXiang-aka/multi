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
    public partial class MoveModuleDemoView
    {
        public MoveModuleDemoView()
        {
            InitializeComponent();
        }

        private MoveModule _moveModule;
        public MoveModuleDemoView(MoveModule moveModule) : this()
        {
            Module = moveModule;
            this._moveModule = moveModule;
        }

        public static readonly DependencyProperty MoveModuleProperty = DependencyProperty.Register("Module",
             typeof(MoveModule), typeof(MoveModuleDemoView), new PropertyMetadata());

        public MoveModule Module
        {
            get => (MoveModule)GetValue(MoveModuleProperty);
            set => SetValue(MoveModuleProperty, value);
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
                    this._moveModule.TrayMoveModule.MoveToByRowAndCol();
                }), null);

            });
        }
    }
}
