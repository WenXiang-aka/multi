using Mars.SP.Common;
using Mars.SP.HardwareView.MotionCard;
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
using static Mars.SP.HardwareView.MotionCard.AxisAndPosStackPanelView;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// AxisPosCollectionListView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisPosCollectionListView : UserControl
    {
        public AxisPosCollectionListView()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty AxisPosCollectionListProperty = DependencyProperty.Register(
            "AxisPosCollectionList", typeof(AxisPosCollectionList), typeof(AxisPosCollectionListView), new PropertyMetadata(AxisPosListCallBack));


        public AxisPosCollectionList AxisPosCollectionList
        {
            get { return GetValue(AxisPosCollectionListProperty) as AxisPosCollectionList; }
            set { SetValue(AxisPosCollectionListProperty, value); }
        }

        private AxisPosCollection _currentAxisPosList;
        public AxisPosCollection CurrentAxisPosList
        {
            get { return _currentAxisPosList; }
            set
            {
                _currentAxisPosList = value;
            }
        }

        public void RefershCurrentAxisPos()
        {
            if (CurrentAxisPosList != null)
            {
                CurrentAxisPosList.AxisList.ToList().ForEach(a =>
                {
                    if (a.Axis.GetEncRule(out double pos))
                    {
                        a.Pos = pos;
                    }
                });
            }
        }

        //1、声明并注册路由事件，使用冒泡策略
        public static readonly RoutedEvent MoveToPosEventClick = EventManager.RegisterRoutedEvent("MoveToPosClick",
            RoutingStrategy.Bubble, typeof(EventHandler<AxisPosListMoveRoutedEventArgs>), typeof(AxisPosCollectionListView));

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
            AxisPosListMoveRoutedEventArgs arg = new AxisPosListMoveRoutedEventArgs(MoveToPosEventClick, this);
            arg.AxisPosCollection = this.CurrentAxisPosList;
            
            var collection = this.CurrentAxisPosList;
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
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                RefershCurrentAxisPos();
            });
        }

        private void MovePosMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                MoveToCurrentAxisPos();
            });
        }

        private void AddPosMenuItem_Click(object sender, RoutedEventArgs e)
        {
            int? count = this.AxisPosCollectionList?.AxisPosCollections?.Count ;
            if (count > 0)
            {
                var item = CloneHelper.DeepCopyXML(this.AxisPosCollectionList.AxisPosCollections[0]);
                for (int i = 0; i < item.AxisList.Count; i++)
                {
                    item.AxisList[i].Axis = this.AxisPosCollectionList.AxisPosCollections[0].AxisList[i].Axis;
                }

                item.PosName = $"{count + 1}";
                this.AxisPosCollectionList.AxisPosCollections.Add(item);
            }
        }

        private void DelPosMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentAxisPosList != null)
                this.AxisPosCollectionList.AxisPosCollections.Remove(CurrentAxisPosList);
        }
    }
}
