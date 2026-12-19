using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class EditorTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is PropertyItem propertyItem && container is FrameworkElement element)
            {
                var editor = EditorManager.GetEditor(propertyItem.PropertyType);
                var editorElement = editor.CreateElement(propertyItem);

                // 创建数据模板
                var dataTemplate = CreateDataTemplate(editor, propertyItem);
                

                return dataTemplate;
            }

            return null;
        }

        private DataTemplate CreateDataTemplate(PropertyEditorBase editor, PropertyItem propertyItem)
        {
            var dt = new DataTemplate();

            // 创建对应的控件工厂（如TextBox、CheckBox等）
            var element= editor.CreateElement(propertyItem);
            Type editorType = element.GetType();
            var factory = new FrameworkElementFactory(editorType);

            // 设置数据绑定而不是直接设置实例
            factory.SetBinding(editor.GetDependencyProperty(),
                             new Binding("Value")
                             {
                                 Mode = propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay,
                                 UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                             });

            // 设置编辑器基本属性
            factory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            factory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);

            dt.VisualTree = factory;
            return dt;
        }

        private Type GetEditorType(Type propertyType)
        {
            return propertyType.Name switch
            {
                nameof(String) => typeof(TextBox),
                nameof(Boolean) => typeof(CheckBox),
                nameof(Int32) or nameof(Double) => typeof(TextBox),
                _ when propertyType.IsEnum => typeof(ComboBox),
                _ => typeof(TextBlock) // 默认回退
            };
        }

        private DependencyProperty GetEditorDependencyProperty(Type editorType)
        {
            if (editorType == typeof(TextBox)) return TextBox.TextProperty;
            if (editorType == typeof(CheckBox)) return CheckBox.IsCheckedProperty;
            if (editorType == typeof(ComboBox)) return Selector.SelectedItemProperty;
            return TextBlock.TextProperty;
        }
    }
}
