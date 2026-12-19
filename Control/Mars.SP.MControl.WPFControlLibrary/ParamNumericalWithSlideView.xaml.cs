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
using static MaterialDesignThemes.Wpf.Theme;

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// ParamNumericalWithSlideView.xaml 的交互逻辑
    /// </summary>
    public partial class ParamNumericalWithSlideView : UserControl
    {
        public ParamNumericalWithSlideView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemProperty = DependencyProperty.Register("ParamData", typeof(ParamDataItem), typeof(ParamNumericalWithSlideView));
        public ParamDataItem ParamData
        {
            get => (ParamDataItem)GetValue(ParamDataItemProperty);
            set => SetValue(ParamDataItemProperty, value);
        }


        public static readonly RoutedEvent ManualOperateChangeValueEvent = EventManager.RegisterRoutedEvent(
        "ManualOperateChangeValue",
        RoutingStrategy.Bubble,
        typeof(RoutedEventHandler),
        typeof(ParamNumericalWithSlideView));

        public event RoutedEventHandler ManualOperateChangeValue
        {
            add => AddHandler(ManualOperateChangeValueEvent, value);
            remove => RemoveHandler(ManualOperateChangeValueEvent, value);
        }

       

        protected virtual void OnCustomClick()
        {
            RoutedEventArgs args = new RoutedEventArgs(ManualOperateChangeValueEvent);
            RaiseEvent(args);
        }
        private void Slider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            OnCustomClick();
        }

        private void NumericUpDown_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            OnCustomClick();
        }

        private void NumericUpDown_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            OnCustomClick();
        }
    }
}
