using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace Mars.SP.MachineForSLT
{
    /// <summary>
    /// SLTTaskListView.xaml 的交互逻辑
    /// </summary>
    public partial class SLTTaskListView
    {
        public SLTTaskListView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty SLTTaskListProperty = DependencyProperty.Register(
          "SLTTaskList", typeof(ObservableCollection<SLTTask>), typeof(SLTTaskListView), new PropertyMetadata());


        public ObservableCollection<SLTTask>  SLTTaskList
        {
            get { return GetValue(SLTTaskListProperty) as ObservableCollection<SLTTask>; }
            set { SetValue(SLTTaskListProperty, value); }
        }

        public static readonly DependencyProperty CurrentTaskProperty = DependencyProperty.Register(
        "CurrentTask", typeof(SLTTask), typeof(SLTTaskListView), new PropertyMetadata());

        private static void test(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            SLTTaskListView sLTTaskListView = d as SLTTaskListView;
            sLTTaskListView.CurrentTask = e.NewValue as SLTTask;
        }
        public SLTTask CurrentTask
        {
            get { return GetValue(CurrentTaskProperty) as SLTTask; }
            set { SetValue(CurrentTaskProperty, value); }
        }

        private void AddTaskMenuItem_Click(object sender, RoutedEventArgs e)
        {

        }

        private void InsertTaskMenuItem_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DelTaskMenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
