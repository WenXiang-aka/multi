using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public abstract class PropertyEditorBase
    {
        public abstract FrameworkElement CreateElement(PropertyItem propertyItem);
        public abstract void Bind(PropertyItem propertyItem, FrameworkElement element);
        public abstract DependencyProperty GetDependencyProperty();
        protected virtual IValueConverter GetConverter(PropertyItem propertyItem) => null;
        protected virtual Binding CreateBinding(PropertyItem propertyItem)
        {
            return new Binding("Value")
            {
                Source = propertyItem,
                Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                Converter = GetConverter(propertyItem),
            };
        }
    }
}
