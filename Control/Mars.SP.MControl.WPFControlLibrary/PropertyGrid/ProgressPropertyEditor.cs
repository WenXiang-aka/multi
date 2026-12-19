using HandyControl.Controls;
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
namespace Mars.SP.MControl.WPFControlLibrary
{
    public class ProgressPropertyEditor : PropertyEditorBase
    {
        public override void Bind(PropertyItem propertyItem, FrameworkElement element)
        {
            var progressBar = (ProgressBar)element;
            progressBar.SetBinding(ProgressBar.ValueProperty, CreateBinding(propertyItem));
        }

        public override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            var bar = new ProgressBar();
            Style style = Application.Current.FindResource("ProgressBarBaseStyle") as Style;
            bar.SetValue(ProgressBar.StyleProperty, style);
            bar.Value = 50;
            bar.Maximum = 100;
            return bar;
        }

        // 设置对应实体属性与控件关联的依赖属性
        public override DependencyProperty GetDependencyProperty()
        {
            return System.Windows.Controls.ProgressBar.ValueProperty;
        }

        protected override IValueConverter GetConverter(PropertyItem propertyItem)
        {
            return new ProgressValueConverter();
        }
    }


    public class ProgressValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return 0;

            try
            {
                if (DataTypeDetermineHelper.IsNumericType(value.GetType()))
                    return System.Convert.ToDouble(value);
                else
                    return 0.0;
            }
            catch
            {
                return 0;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

  
    }
}
