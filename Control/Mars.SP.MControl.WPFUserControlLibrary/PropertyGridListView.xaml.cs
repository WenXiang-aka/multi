using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    /// <summary>
    /// PropertyGridListView.xaml 的交互逻辑
    /// </summary>
    public partial class PropertyGridListView : UserControl
    {
        public PropertyGridListView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ObjProperty =
          DependencyProperty.Register("Obj", typeof(object), typeof(PropertyGridListView));

        public static readonly DependencyProperty ObjsProperty =
           DependencyProperty.Register("Objs", typeof(ObservableCollection<object>), typeof(PropertyGridListView));

        public static readonly DependencyProperty IsBrowsableShowProperty =
        DependencyProperty.Register("IsBrowsableShow", typeof(bool), typeof(CreateObjAndConfigWindow));
        public object Objs
        {
            get => GetValue(ObjsProperty);
            set => SetValue(ObjsProperty, value);
        }

        public object Obj
        {
            get => GetValue(ObjProperty);
            set => SetValue(ObjProperty, value);
        }
        /// <summary>
        /// 为true时，标记BrowsableAttribute且为True时，属性才会显示
        /// </summary>
        public bool IsBrowsableShow
        {
            get => (bool)GetValue(IsBrowsableShowProperty);
            set => SetValue(IsBrowsableShowProperty, value);
        }
    }
}
