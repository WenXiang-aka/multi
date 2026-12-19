using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class BoolPropertyEditor : PropertyEditorBase
    {
        public override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            return new CheckBox
            {
                IsEnabled = !propertyItem.IsReadOnly,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        public override void Bind(PropertyItem propertyItem, FrameworkElement element)
        {
            var checkBox = (CheckBox)element;
            checkBox.SetBinding(CheckBox.IsCheckedProperty, CreateBinding(propertyItem));
        }
        public override DependencyProperty GetDependencyProperty() => CheckBox.IsCheckedProperty;

    }
}
