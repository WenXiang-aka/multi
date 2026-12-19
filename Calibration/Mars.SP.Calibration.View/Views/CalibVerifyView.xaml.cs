using Mars.SP.Calibration.Core;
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

namespace Mars.SP.Calibration.View
{
    /// <summary>
    /// CalibVerifyView.xaml 的交互逻辑
    /// </summary>
    public partial class CalibVerifyView 
    {
        public CalibVerifyView()
        {
            InitializeComponent();
            //this.Loaded += CalibVerifyView_Loaded;
          
        }

        private void CalibVerifyView_Loaded(object sender, RoutedEventArgs e)
        {
            //RefreshUI();
        }

        // 定义依赖属性
        public static readonly DependencyProperty CalibVerifyroperty = DependencyProperty.Register("CalibVerify", typeof(CalibVerify), typeof(CalibVerifyView), new PropertyMetadata( CalibVerifyChangedCallback));

        private static void CalibVerifyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            CalibVerifyView view = (CalibVerifyView)d;
            view.RefreshUI();
        }

        public CalibVerify CalibVerify
        {
            get => (CalibVerify)GetValue(CalibVerifyroperty);
            set => SetValue(CalibVerifyroperty, value);
        }

        public void RefreshUI()
        {
            if (CalibVerify == null|| CalibVerify.Station==null) return;
            ContentControl0.Content = CalibVerify.Station.DemoUIBase;
        }
    }
}
