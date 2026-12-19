using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.MachineForCof
{
    public partial class WidthAdjustModuleDemoView : DemoUIBase
    {
        public WidthAdjustModuleDemoView()
        {
            InitializeComponent();
        }

        public WidthAdjustModuleDemoView(WidthAdjustModule module) : this()
        {
            Module = module;
        }

        public static readonly DependencyProperty ModuleProperty =
            DependencyProperty.Register(
                "Module",
                typeof(WidthAdjustModule),
                typeof(WidthAdjustModuleDemoView),
                new PropertyMetadata(null, OnModuleChanged));

        public WidthAdjustModule Module
        {
            get => (WidthAdjustModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private static void OnModuleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WidthAdjustModuleDemoView view && e.NewValue is WidthAdjustModule module)
            {
                view.DataContext = module;
            }
        }

        private void CalibrateButton_Click(object sender, RoutedEventArgs e)
        {
            if (Module == null) return;

            if (!Module.IsCalibrating)
            {
                Module.StartCalibration();
            }
            else
            {
                Module.CompleteCalibration();
            }
        }

        private void MoveToTarget_Click(object sender, RoutedEventArgs e)
        {
            Module?.MoveToTargetWidth();
        }
    }
}