using Mars.SP.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class SmartSelectorEditor : PropertyEditorBase
    {
        private Button button ;
        public override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            Grid dynamicGrid = new Grid();
            dynamicGrid.HorizontalAlignment = HorizontalAlignment.Stretch;
            dynamicGrid.VerticalAlignment = VerticalAlignment.Center;
            dynamicGrid.ColumnDefinitions.Add(new  ColumnDefinition()
            {
                Width = new GridLength(1, GridUnitType.Star) // 行高平均分配可用空间
                                            // 也可以使用 GridLength.Auto 根据内容自适应
            });

            dynamicGrid.ColumnDefinitions.Add(new ColumnDefinition()
            {
                Width = new GridLength(100, GridUnitType.Auto) // 行高平均分配可用空间                 
            });

            // 显示当前值的文本框
            var textBox = new TextBox
            {
                Margin = new Thickness(5, 0, 5, 0),
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                IsReadOnly = true,
            };

            // 选择按钮
            var selectorAttr = propertyItem.PropertyInfo?.GetCustomAttribute<SelectorDataSourceAttribute>();
            var buttonText = selectorAttr?.ButtonText ?? "选择...";

            button = new Button
            {
                Content = buttonText,
                Margin = new Thickness(5, 0, 0, 0),
                Cursor = Cursors.Hand,
                ToolTip = "打开选择对话框"
            };

            button.Click += (s, e) => OpenSelectorWindow(propertyItem, textBox);
            Grid.SetColumn(textBox, 0);
            dynamicGrid.Children.Add(textBox);
            Grid.SetColumn(button, 1);
            dynamicGrid.Children.Add(button);
            
            return dynamicGrid;
        }

        private void OpenSelectorWindow(PropertyItem propertyItem, TextBox displayTextBox)
        {
            var selectorWindow = new DynamicSelectorWindow();

            bool isList = propertyItem.Value?.GetType() != typeof(string) && DataTypeDetermineHelper.CheckCollectionType(propertyItem.Value);

            // 从特性获取数据源配置
            var selectorAttr = propertyItem.PropertyInfo?
                .GetCustomAttribute<SelectorDataSourceAttribute>();

            if (selectorAttr != null)
            {
                selectorWindow.DisplayPropertyInfos = SmartTypeAnalyzer.AnalyzeType(selectorAttr.SourceItemType, selectorAttr.DisplayProperties)?.DisplayPropertis;
                selectorWindow.DisplayMemberPath = selectorAttr.DisplayMember;
                selectorWindow.ValueMemberPath = selectorAttr.ValueMember;
                selectorWindow.SelectionMode = isList ? SelectionMode.Multiple : SelectionMode.Single;
                if (!string.IsNullOrEmpty(selectorAttr.WindowTitle)) selectorWindow.Title = selectorAttr.WindowTitle;
                // if (!string.IsNullOrEmpty(selectorAttr.ButtonText)) button.Content = selectorAttr.ButtonText;
                selectorWindow.DataSource = GetDataSource(selectorAttr);
            }

            selectorWindow.Owner = Application.Current.MainWindow;

            try
            {
                if (selectorWindow.ShowDialog() == true)
                {
                    propertyItem.Value = selectorWindow.SelectedValue;
                    //displayTextBox.ToolTip = selectorWindow.SelectedValue;
                    //displayTextBox.Text = GetDisplayValue(selectorWindow.SelectedItem, selectorAttr);
                }
            }
            catch (Exception ex)
            {
                ErrorProcessHelper.ShowMessageBox(ex.Message);
            }
        }
        private object GetDataSource(SelectorDataSourceAttribute selectorAttr)
        {
            if (selectorAttr == null) return null;

            try
            {
                // 1. 处理静态数据源（逗号分隔的字符串）
                if (!string.IsNullOrEmpty(selectorAttr.StaticSource))
                {
                    return selectorAttr.StaticSource.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                  .Select(item => item.Trim())
                                                  .Where(item => !string.IsNullOrEmpty(item))
                                                  .ToList();
                }

                // 2. 处理类型方法数据源
                if (selectorAttr.SourceType != null && !string.IsNullOrEmpty(selectorAttr.SourceMethod))
                {
                    var method = selectorAttr.SourceType.GetMethod(selectorAttr.SourceMethod,
                        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

                    if (method != null)
                    {
                        // 调用静态方法获取数据
                        return method.Invoke(null, null);
                    }
                }

                // 3. 处理API数据源
                if (!string.IsNullOrEmpty(selectorAttr.ApiEndpoint))
                {
                    return FetchDataFromApi(selectorAttr.ApiEndpoint);
                }

                //// 4. 默认回退：使用预定义的常见数据源
                //return GetDefaultDataSource(selectorAttr);

                return null;
            }
            catch (Exception ex)
            {
                // 记录日志并返回空数据源
                System.Diagnostics.Debug.WriteLine($"获取数据源失败: {ex.Message}");
                return new List<string>(); // 返回空集合而非null，避免绑定异常
            }
        }

   
       
        public override void Bind(PropertyItem propertyItem, FrameworkElement element)
        {
            if (element is Grid grid && grid.Children.Count >= 2)
            {
                var textBox = grid.Children[0] as TextBox;
                var button = grid.Children[1] as Button;

                if (textBox != null && button != null)
                {
                    BindTextBoxDisplay(propertyItem, textBox);
                    
                    //UpdateControlState(propertyItem, textBox, button);

                    // 根据属性状态设置控件可用性
                    textBox.IsEnabled = !propertyItem.IsReadOnly;
                    button.IsEnabled = !propertyItem.IsReadOnly;
                }
            }
        }
        private void BindTextBoxDisplay(PropertyItem propertyItem, TextBox textBox)
        {
            // 使用转换器智能显示值
            var binding = new Binding("Value")
            {
                Source = propertyItem,
                Mode = BindingMode.OneWay,
                Converter = new SmartDisplayConverter(),
                ConverterParameter = propertyItem
            };

            textBox.SetBinding(TextBox.TextProperty, binding);

            // 使用转换器智能显示值
            var binding1 = new Binding("Value")
            {
                Source = propertyItem,
                Mode = BindingMode.OneWay,
                Converter = new SmartDisplayConverter(),
                ConverterParameter = propertyItem
            };

            textBox.SetBinding(TextBox.ToolTipProperty, binding1);
        }


        public override DependencyProperty GetDependencyProperty()
        {
            throw new NotImplementedException();
        }
        private async Task<object> FetchDataFromApi(string apiEndpoint)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // 设置合理的超时时间
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var response = await client.GetStringAsync(apiEndpoint);

                    // 简单的JSON反序列化（可根据实际API响应结构调整）
                    try
                    {
                        return JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(response);
                    }
                    catch
                    {
                        // 如果反序列化失败，返回原始字符串数组
                        return JsonConvert.DeserializeObject<string[]>(response) ?? new string[0];
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API数据获取失败: {ex.Message}");
                return new List<string>();
            }
        }

        protected override IValueConverter GetConverter(PropertyItem propertyItem)
        {
            return new SmartDisplayConverter();
        }
    }

    public class SmartDisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return string.Empty;

            if (parameter is PropertyItem propertyItem)
            {
                var selectorAttr = propertyItem.PropertyInfo?.GetCustomAttribute<SelectorDataSourceAttribute>();
                return GetSmartDisplayValue(value, selectorAttr, propertyItem.PropertyType);
            }

            return value.ToString();
        }

        private string GetSmartDisplayValue(object value, SelectorDataSourceAttribute selectorAttr, Type propertyType)
        {
            // 简单类型直接显示
            if (value is string || value is ValueType)
                return value.ToString();

            // 处理列表类型 - 显示选中项或项目数量
            if (value is IEnumerable<string> stringCollection)
            {
                var items = stringCollection.ToList();
                if (items.Count == 0) return string.Empty;
                if (items.Count == 1) return items.First();
                string str = string.Empty;
                for (int i = 0; i < items.Count; i++)
                {
                    if (i == items.Count - 1) str += items[i];
                    else str += $"{items[i]};";
                }
                return str;
            }

            // 处理对象集合
            if (value is IEnumerable<object> objectCollection)
            {
                var items = objectCollection.ToList();
                if (items.Count == 0) return "";

                // 如果有DisplayMemberPath，尝试获取显示属性
                if (!string.IsNullOrEmpty(selectorAttr?.DisplayMember) &&
                    !selectorAttr.DisplayMember.Equals("Value", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        var firstItem = items.First();
                        var property = firstItem.GetType().GetProperty(selectorAttr.DisplayMember);
                        if (property != null && property.CanRead)
                        {
                            return property.GetValue(firstItem)?.ToString() ?? string.Empty;
                        }
                    }
                    catch
                    {
                        // 回退到基本显示
                    }
                }


                string str = string.Empty;
                for (int i = 0; i < items.Count; i++)
                {
                    string itemStr = string.Empty;
                    
                    if (items[i].GetType() == typeof(string))
                    {
                        itemStr = items[i].ToString();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(selectorAttr.DisplayMember))
                        {
                            var property = items[i].GetType().GetProperty(selectorAttr.DisplayMember);
                            if (property != null && property.CanRead)
                            
                            {
                                itemStr = property.GetValue(items[i])?.ToString() ?? string.Empty;
                            }
                        }
                        else if (selectorAttr.DisplayProperties != null && selectorAttr.DisplayProperties.Length > 0)
                        {
                            for (int j = 0; j < selectorAttr.DisplayProperties.Length; j++)
                            {
                                string displayProperty = selectorAttr.DisplayProperties[j];
                                var property = items[i].GetType().GetProperty(displayProperty);
                                if (property != null && property.CanRead)
                                {
                                    string str1 = property.GetValue(items[i])?.ToString() ?? string.Empty;
                                    if (j == selectorAttr.DisplayProperties.Length - 1) itemStr += str1;
                                    else itemStr += $"{str1},";
                                }
                            } 
                        }
                    }

                    if (!string.IsNullOrEmpty(itemStr))
                    {
                        if (i == items.Count - 1) str += itemStr;
                        else str += $"{itemStr};";
                    }
                }

                return str;
            }

            return GetDisplayValue(value, selectorAttr);
            return value.ToString();
        }

        private string GetDisplayValue(object selectedValue, SelectorDataSourceAttribute selectorAttr)
        {
            if (selectedValue == null) return string.Empty;

            try
            {
                // 如果未设置DisplayMemberPath或是简单类型，直接返回ToString()
                if (string.IsNullOrEmpty(selectorAttr?.DisplayMember) ||
                    selectedValue is string || selectedValue is ValueType)
                {
                    return selectedValue.ToString();
                }

                // 使用反射获取DisplayMemberPath指定的属性值
                var propertyInfo = selectedValue.GetType().GetProperty(selectorAttr.DisplayMember);
                if (propertyInfo != null && propertyInfo.CanRead)
                {
                    var displayValue = propertyInfo.GetValue(selectedValue);
                    return displayValue?.ToString() ?? string.Empty;
                }

                return selectedValue.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取显示值失败: {ex.Message}");
                return selectedValue.ToString(); // 回退到基本ToString()
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
         {
            throw new NotImplementedException();
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class SelectorDataSourceAttribute : Attribute
    {
        public string WindowTitle { get; set; }
        public string ButtonText { get; set; }
        public Type SourceType { get; set; }
        public Type SourceItemType { get; set; }
        public string SourceMethod { get; set; }
        public string StaticSource { get; set; }
        public string ApiEndpoint { get; set; }
        public string DisplayMember { get; set; } 
        public string ValueMember { get; set; }

        public string[] DisplayProperties { get; set; }

        public SelectorDataSourceAttribute() { }

        public SelectorDataSourceAttribute(string staticSource)
        {
            StaticSource = staticSource;
        }

        public SelectorDataSourceAttribute(Type sourceType, string sourceMethod)
        {
            SourceType = sourceType;
            SourceMethod = sourceMethod;
        }
    }
}




   

