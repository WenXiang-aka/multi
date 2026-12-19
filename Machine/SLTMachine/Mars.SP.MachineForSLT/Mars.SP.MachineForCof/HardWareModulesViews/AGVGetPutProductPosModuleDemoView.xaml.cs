using Mars.SP.HardWare;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Mars.SP.MachineForSLT
{
    public class AGVGetPutProductPosModuleView : DemoUIBaseG<AGVGetPutProductPosModule>
    {
    }

    public partial class AGVGetPutProductPosModuleDemoView : AGVGetPutProductPosModuleView
    {
        public AGVGetPutProductPosModuleDemoView()
        {
            InitializeComponent();
            Loaded += AGVGetPutProductPosModuleDemoView_Loaded;
        }

        public AGVGetPutProductPosModuleDemoView(AGVGetPutProductPosModule module) : this()
        {
            Module = module;
        }

        private void AGVGetPutProductPosModuleDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ExpandAllExpanders(CommonModuleView);
                CommonModuleView.InvalidateMeasure();
                CommonModuleView.UpdateLayout();
            }), DispatcherPriority.ApplicationIdle);
        }

        private void ExpandAllExpanders(DependencyObject parent)
        {
            if (parent == null)
                return;

            if (parent is Expander expander)
                expander.IsExpanded = true;

            int count = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                ExpandAllExpanders(child);
            }
        }
    }
}