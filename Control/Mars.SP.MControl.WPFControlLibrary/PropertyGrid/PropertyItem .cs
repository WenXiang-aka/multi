using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class PropertyItem : INotifyPropertyChanged
    {
        private object _value;
        private readonly object _sourceObject; // 源对象引用
        private readonly PropertyInfo _propertyInfo; // 属性元数据
        public PropertyItem(object sourceObject, PropertyInfo propertyInfo)
        {
            _sourceObject = sourceObject;
            _propertyInfo = propertyInfo;
        }

        public PropertyInfo PropertyInfo { get { return _propertyInfo; } }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public Type PropertyType { get; set; }
        public bool IsReadOnly { get; set; }
        public FrameworkElement FrameworkElement { get; set; }
        public PropertyEditorBase Editor { get; set; }
        public int Order { get; set; }
        public object Value
        {
            get => _value;
            set
            {
                if (!Equals(_value, value))
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                    ValueChanged?.Invoke(this, EventArgs.Empty);

                    // 🔑 关键修复：将值写回源对象
                    WriteValueToSource();
                }
            }
        }

        private void WriteValueToSource()
        {
            try
            {
                // 检查属性是否可写
                if (_propertyInfo.CanWrite)
                {
                    // 类型转换：确保值类型匹配
                    object convertedValue = ConvertValueType(_value, _propertyInfo.PropertyType);
                     _propertyInfo.SetValue(_sourceObject, convertedValue);
                }
            }
            catch (Exception ex)
            {
                // 处理设置值时的异常（如类型不匹配）
                System.Diagnostics.Debug.WriteLine($"写回值失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 转换为目标类型
        /// </summary>
        /// <param name="value">输入数据</param>
        /// <param name="targetType">目标类型</param>
        /// <returns>目标类型</returns>
        private object ConvertValueType(object value, Type targetType)
        {
            if (value == null) return null;

            // 如果类型匹配或可赋值，直接返回
            if (targetType.IsInstanceOfType(value) || targetType == value.GetType())
                return value;

            // 类型转换处理
            try
            {
                if (targetType.IsEnum)
                    return Enum.Parse(targetType, value.ToString());

                if (targetType == typeof(string))
                    return value.ToString();

                // 支持任意 IEnumerable（包括数组、List<object> 等）
                if (value is System.Collections.IEnumerable enumerable)
                {
                    var items = new List<object>();

                    foreach (var o in enumerable) items.Add(o);

                    if (items.Count > 0)
                    {
                        var elemType = ReflectHelper.GetCollectionElementType(targetType) ?? items[0].GetType();

                        
                        // 当 items[0] 类型与目标集合元素类型相同时，构造 List<elemType> 并返回
                        if (items[0] != null && items[0].GetType() == elemType)
                        {
                            var listType = typeof(List<>).MakeGenericType(elemType);
                            if (targetType.Name == typeof(ObservableCollection<>).Name)
                            {
                                listType = typeof(ObservableCollection<>).MakeGenericType(elemType);
                            }

                            var list = Activator.CreateInstance(listType);
                            var addMethod = listType.GetMethod("Add");
                            foreach (var it in items)
                            {
                                addMethod.Invoke(list, new object[] { it });
                            }
                            return list;
                        }
                    }

                    // 回退为 List<string>
                    var strings = new List<string>();
                    foreach (var it in items)
                    {
                        if (it != null) strings.Add(it.ToString());
                    }

                    return strings;
                }

                return Convert.ChangeType(value, targetType);
            }
            catch
            {
                return value; // 回退到原始值
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler ValueChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
