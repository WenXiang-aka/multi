using Mars.SP.MControl;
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

namespace Mars.SP.HardwareView.MotionCard
{
    /// <summary>
    /// AxisAndPosStackPanelView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisAndPosStackPanelView : UserControl
    {
        public AxisAndPosStackPanelView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty AxisPosCollectionProperty = DependencyProperty.Register(
            "AxisPosCollection", typeof(IPosCollection), typeof(AxisAndPosStackPanelView), new PropertyMetadata(AxisPosListCallBack));

        public IPosCollection AxisPosCollection
        {
            get { return GetValue(AxisPosCollectionProperty) as IPosCollection; }
            set { SetValue(AxisPosCollectionProperty, value); }
        }

        public void RefershCurrentAxisPos()
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (AxisPosCollection != null)
                {
                    AxisPosCollection.RefreshAxisPos();
                    
                }
            }, "RefershCurrentAxisPos", true);
        }

        //1、声明并注册路由事件，使用冒泡策略
        public static readonly RoutedEvent MoveToPosEventClick = EventManager.RegisterRoutedEvent("MoveToPosClick",
            RoutingStrategy.Bubble, typeof(EventHandler<AxisPosListMoveRoutedEventArgs>), typeof(AxisAndPosStackPanelView));

        //2、通过.NET事件包装路由事件
        public event RoutedEventHandler MoveToPosClick
        {
            add
            {
                AddHandler(MoveToPosEventClick, value);
            }
            remove
            {
                RemoveHandler(MoveToPosEventClick, value);
            }
        }


        public void MoveToCurrentAxisPos()
        {
            //AxisPosListMoveRoutedEventArgs arg = new AxisPosListMoveRoutedEventArgs(MoveToPosEventClick, this);
            //arg.AxisPosCollection = this.AxisPosCollection;
            var collection = this.AxisPosCollection;
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                collection.MoveToContainSingleZAxis();
                //var axislist = AxisPosCollection.AxisList;
                //foreach (var a in axislist)
                //{
                //    a.Axis.Move(a.Pos, 20, 200, HardWare.EMoveMode.Abs);
                //}
            });
        }

        public static void AxisPosListCallBack(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs changedEventArgs)
        {

        }

        private void RefershPosMenuItem_Click(object sender, RoutedEventArgs e)
        {
            RefershCurrentAxisPos();
        }

        private void MovePosMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MoveToCurrentAxisPos();
        }

        public class AxisPosListMoveRoutedEventArgs : RoutedEventArgs
        {
            public AxisPosListMoveRoutedEventArgs(RoutedEvent routedEvent, object source) : base(routedEvent, source) { }

            public AxisPosCollection AxisPosCollection { get; set; }
        }

    }
}
