using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class TextPropertyEditor : PropertyEditorBase
    {
        public override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            return new TextBox
            {
                IsReadOnly = propertyItem.IsReadOnly,
                VerticalContentAlignment = VerticalAlignment.Center
            };
        }

        public override void Bind(PropertyItem propertyItem, FrameworkElement element)
        {
            var textBox = (TextBox)element;
            textBox.SetBinding(TextBox.TextProperty, CreateBinding(propertyItem));
        }
        public override DependencyProperty GetDependencyProperty() => TextBox.TextProperty;

    }
}
