using HandyControl.Controls;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using ComboBox = System.Windows.Controls.ComboBox;
using PropertyItem = Mars.SP.MControl.WPFControlLibrary.PropertyItem;

public class NumberPropertyEditor : Mars.SP.MControl.WPFControlLibrary.PropertyEditorBase
{
    public override FrameworkElement CreateElement(PropertyItem propertyItem)
    {
        // 根据属性类型创建合适的编辑器
        if (propertyItem.PropertyType == typeof(bool))
        {
            // 布尔类型使用 CheckBox
            var checkBox = new CheckBox
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsEnabled = !propertyItem.IsReadOnly
            };
            return checkBox;
        }
        else if (propertyItem.PropertyType.IsEnum)
        {
            // 枚举类型使用 ComboBox
            var comboBox = new ComboBox
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsEnabled = !propertyItem.IsReadOnly,
                ItemsSource = System.Enum.GetValues(propertyItem.PropertyType)
            };
            return comboBox;
        }
        else
        {
            // 数值类型使用 NumericUpDown（需要引用 HandyControl）
            return CreateNumericUpDown(propertyItem);
        }
    }

    public override void Bind(PropertyItem propertyItem, FrameworkElement element)
    {
        var binding = CreateBinding(propertyItem);

        if (element is CheckBox checkBox)
        {
            checkBox.SetBinding(CheckBox.IsCheckedProperty, binding);
        }
        else if (element is ComboBox comboBox)
        {
            comboBox.SetBinding(Selector.SelectedItemProperty, binding);
        }
        else if (element is NumericUpDown numericUpDown)
        {
            ConfigureNumericUpDown(numericUpDown, propertyItem);
            numericUpDown.SetBinding(NumericUpDown.ValueProperty, binding);
        }
    }

    private FrameworkElement CreateNumericUpDown(PropertyItem propertyItem)
    {
        var numericUpDown = new NumericUpDown
        {
            VerticalAlignment = VerticalAlignment.Center,
            IsReadOnly = propertyItem.IsReadOnly,
            Increment = GetDefaultIncrement(propertyItem.PropertyType)
        };

        // 设置数值范围约束
        SetValueConstraints(numericUpDown, propertyItem);

        return numericUpDown;
    }

    private void ConfigureNumericUpDown(NumericUpDown numericUpDown, PropertyItem propertyItem)
    {
        // 根据属性类型设置格式和精度
        if (propertyItem.PropertyType == typeof(decimal) ||
            propertyItem.PropertyType == typeof(float) ||
            propertyItem.PropertyType == typeof(double))
        {
            numericUpDown.DecimalPlaces = 2;
        }
        else
        {
            numericUpDown.DecimalPlaces = 0;
        }
    }

    private double GetDefaultIncrement(Type propertyType)
    {
        return propertyType switch
        {
            Type t when t == typeof(byte) || t == typeof(sbyte) => 1,
            Type t when t == typeof(short) || t == typeof(ushort) => 1,
            Type t when t == typeof(int) || t == typeof(uint) => 1,
            Type t when t == typeof(long) || t == typeof(ulong) => 1,
            Type t when t == typeof(float) => 0.1,
            Type t when t == typeof(double) => 0.1,
            Type t when t == typeof(decimal) => 0.01,
            _ => 1
        };
    }

    private void SetValueConstraints(NumericUpDown numericUpDown, PropertyItem propertyItem)
    {
        // 可以在这里添加基于特性的范围约束检查
        // 例如通过反射检查属性是否具有 [Range] 特性

        // 设置合理的默认范围
        numericUpDown.Minimum = GetMinimumValue(propertyItem.PropertyType);
        numericUpDown.Maximum = GetMaximumValue(propertyItem.PropertyType);
    }

    private double GetMinimumValue(Type propertyType)
    {
        if (propertyType == typeof(byte) || propertyType == typeof(sbyte) ||
            propertyType == typeof(short) || propertyType == typeof(ushort) ||
            propertyType == typeof(int) || propertyType == typeof(uint) ||
            propertyType == typeof(long) || propertyType == typeof(ulong))
        {
            return double.MinValue;
        }
        return 0; // 非负数的默认最小值
    }

    private double GetMaximumValue(Type propertyType)
    {
        return propertyType switch
        {
            Type t when t == typeof(byte) => byte.MaxValue,
            Type t when t == typeof(sbyte) => sbyte.MaxValue,
            Type t when t == typeof(short) => short.MaxValue,
            Type t when t == typeof(ushort) => ushort.MaxValue,
            Type t when t == typeof(int) => int.MaxValue,
            Type t when t == typeof(uint) => uint.MaxValue,
            Type t when t == typeof(long) => long.MaxValue,
            Type t when t == typeof(ulong) => ulong.MaxValue,
            _ => double.MaxValue
        };
    }

    public override DependencyProperty GetDependencyProperty() => NumericUpDown.ValueProperty;
}