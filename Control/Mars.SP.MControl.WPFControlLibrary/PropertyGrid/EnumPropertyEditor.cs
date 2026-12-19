using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class EnumPropertyEditor : PropertyEditorBase
    {
        public override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            return new ComboBox
            {
                IsEnabled = !propertyItem.IsReadOnly,
                ItemsSource = Enum.GetValues(propertyItem.PropertyType)
            };
        }

        public override void Bind(PropertyItem propertyItem, FrameworkElement element)
        {
            var comboBox = (ComboBox)element;
            comboBox.SetBinding(Selector.SelectedItemProperty, CreateBinding(propertyItem));
        }

        public override DependencyProperty GetDependencyProperty()=>ComboBox.SelectedItemProperty;
    }
}
