using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MachineForCof;
using Mars.SP.MControl;
using System.Windows;
using static Mars.SP.HardwareView.MotionCard.AxisAndPosStackPanelView;

namespace Mars.SP.MachineForCof
{
    public partial class RollingModuleDemoView : DemoUIBase
    {
        public RollingModuleDemoView()
        {
            InitializeComponent();
        }

        public RollingModuleDemoView(RollingModule module) : this()
        {
            Module = module;
        }

        public static readonly DependencyProperty ModuleProperty =
            DependencyProperty.Register(
                "Module",
                typeof(RollingModule),
                typeof(RollingModuleDemoView),
                new PropertyMetadata(null, OnModuleChanged));

        public RollingModule Module
        {
            get => (RollingModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private static void OnModuleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is RollingModuleDemoView view && e.NewValue is RollingModule module)
            {
                view.DataContext = module;
            }
        }
        private void AxisPosListView_MoveToPosClick(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (e is AxisPosListMoveRoutedEventArgs args &&
                    args.AxisPosCollection != null &&
                    DataContext is RollingModule module)
                {
                    module.MoveTo(args.AxisPosCollection);
                }
            }, "移动到点位");
        }
        //private void AddRollingPoint_Click(object sender, RoutedEventArgs e)
        //{
        //    var module = DataContext as RollingModule;
        //    if (module == null) return;
        //    var newPos = new AxisPosCollection
        //    {
        //        PosName = $"滚压点{module.RollingPositionsList.AxisPosCollections.Count + 1}",
        //        AxisNum = 1
        //    };
        //    newPos.AxisList.Add(new AxisPos { Axis = module.RollerYAxis, AxisName = "Y", Pos = 0 });
        //    module.RollingPositionsList.AxisPosCollections.Add(newPos);
        //}

        //private void RemoveRollingPoint_Click(object sender, RoutedEventArgs e)
        //{
        //    var module = DataContext as RollingModule;
        //    if (module?.RollingPositionsList.AxisPosCollections.Count > 0)
        //    {
        //        module.RollingPositionsList.AxisPosCollections.RemoveAt(
        //            module.RollingPositionsList.AxisPosCollections.Count - 1);
        //    }
        //}
    }
}