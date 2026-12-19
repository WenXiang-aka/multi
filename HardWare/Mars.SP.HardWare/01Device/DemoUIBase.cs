using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;

namespace Mars.SP.HardWare
{
    public class DemoUIBase : DeviceUIBase
    {
        public Size ParentSize { get; set; } = new Size(1000, 800);

        public DemoUIBase() : base()
        {
           
        }
        public virtual void DemoUIInitialize(IDevice device) { }
        public virtual void DemoUIRefersh() { }
        public virtual void DemoUIDispose() { }
    }

    public class DemoUIBaseG<T> : DemoUIBase
    {
        public  DemoUIBaseG() : base()
        {
        }
        public DemoUIBaseG(T module) : this()
        {
            Module = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
             typeof(T),typeof(DemoUIBaseG<T>), new PropertyMetadata(ModulePropertyChangedCallback));

        private static void ModulePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DemoUIBaseG<T> view = (DemoUIBaseG<T>)d;
            view._module = view.Module;
        }

        public T Module
        {
            get => (T)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        protected T _module;

    }

    public class DemoUIBaseS<T> : DemoUIBase
    {
        public DemoUIBaseS() : base()
        {
        }
        public DemoUIBaseS(T station) : this()
        {
            Station = station;
            this._station = station;
        }

        public static readonly DependencyProperty StationProperty = DependencyProperty.Register("Station",
             typeof(T), typeof(DemoUIBaseS<T>), new PropertyMetadata(StationPropertyChangedCallback));
        private static void StationPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DemoUIBaseS<T> view = (DemoUIBaseS<T>)d;
            view._station = view.Station;
        }

        public T Station
        {
            get => (T)GetValue(StationProperty);
            set => SetValue(StationProperty, value);
        }

        protected T _station;

    }
}
