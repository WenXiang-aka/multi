/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  GenDataGridColumn
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/20 13:44:59
 * 更新时间 :  2025/6/20 13:44:59
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class DataGridHelper
    {
        public static List<DataGridColumn> GenDataGridColumn(object obj)
        {
            if (obj == null) return new List<DataGridColumn>();
            DataGridColumn column = null;
            List<DataGridColumn> dataGridColumns = new List<DataGridColumn>();
            Type type = obj.GetType();

            PropertyInfo[] propertyInfos = type.GetProperties();
            List<PropertyInfo> propertyInfoList = new List<PropertyInfo>();
            // 获取所有属性
            foreach (var prop in propertyInfos)
            {
                var attr = prop.GetCustomAttribute<DataGridColumnAttribute>();
                if (attr != null)
                {
                    if (prop.PropertyType == typeof(bool))
                    {
                        column = GenBoolColumn(prop, (DataGridColumnAttribute)attr);
                    }
                    else if (prop.PropertyType.IsEnum)
                    {
                        column = GenEumnColumn(prop, (DataGridColumnAttribute)attr);
                    }
                    else column = GenStringColumn(prop, (DataGridColumnAttribute)attr);

                    dataGridColumns.Add(column);
                }
            }

            return dataGridColumns;
        }

        public static List<DataGridColumn> GenDataGridColumn(PropertyInfo[] propertyInfos)
        {
            DataGridColumn column = null;
            List<DataGridColumn> dataGridColumns = new List<DataGridColumn>();

            // 获取所有属性
            foreach (var prop in propertyInfos)
            {
                if (prop.PropertyType == typeof(bool))
                {
                    column = GenBoolColumn(prop);
                }
                else if (prop.PropertyType.IsEnum)
                {
                    column = GenEumnColumn(prop);
                }
                else column = GenStringColumn(prop);
                dataGridColumns.Add(column);
            }

            return dataGridColumns;
        }

        public static DataGridColumn GenStringColumn(PropertyInfo prop, DataGridColumnAttribute attr)
        {
            return new System.Windows.Controls.DataGridTextColumn
            {
                Header = attr.Header,
                IsReadOnly = attr.IsReadOnly,
                Binding = new Binding(prop.Name)

            };
        }

        public static DataGridColumn GenBoolColumn(PropertyInfo prop, DataGridColumnAttribute attr)
        {
            return new DataGridCheckBoxColumn
            {
                Header = attr.Header,
                IsReadOnly = attr.IsReadOnly,
                Binding = new Binding(prop.Name)
            };
        }

        protected static DataGridColumn GenEumnColumn(PropertyInfo prop, DataGridColumnAttribute attr)
        {
            // 获取枚举类型
            Type enumType = prop.PropertyType;

            // 创建DataGridComboBoxColumn
            System.Windows.Controls.DataGridComboBoxColumn comboColumn = new System.Windows.Controls.DataGridComboBoxColumn();
            comboColumn.Header = attr.Header;
            comboColumn.SelectedItemBinding = new Binding(prop.Name);

            // 创建ObjectDataProvider来获取枚举值
            ObjectDataProvider provider = new ObjectDataProvider();
            provider.MethodName = "GetValues";
            provider.ObjectType = enumType;
            provider.MethodParameters.Add(enumType);

            comboColumn.ItemsSource = (IEnumerable)provider.Data;
            return comboColumn;
        }

        public static DataGridColumn GenStringColumn(PropertyInfo prop)
        {
            Binding binding = new Binding(prop.Name)
            {
                Mode = prop.CanWrite && !IsReadOnly(prop) ? BindingMode.TwoWay : BindingMode.OneWay
            };

            return new System.Windows.Controls.DataGridTextColumn
            {
                Header = GetDisplayName(prop),
                Binding = binding,
                //Width = CalculateColumnWidth(prop),
                IsReadOnly = !prop.CanWrite || IsReadOnly(prop),
            };
        }

        public static DataGridColumn GenBoolColumn(PropertyInfo prop)
        {
            Binding binding = new Binding(prop.Name)
            {
                Mode = prop.CanWrite && !IsReadOnly(prop) ? BindingMode.TwoWay : BindingMode.OneWay
            };
            return new DataGridCheckBoxColumn
            {
                Header = GetDisplayName(prop),
                Binding = binding,
                //Width = CalculateColumnWidth(prop),
                IsReadOnly = !prop.CanWrite || IsReadOnly(prop)
            };
        }

        protected static DataGridColumn GenEumnColumn(PropertyInfo prop)
        {
            Binding binding = new Binding(prop.Name)
            {
                Mode = prop.CanWrite && !IsReadOnly(prop) ? BindingMode.TwoWay : BindingMode.OneWay
            };
            // 获取枚举类型
            Type enumType = prop.PropertyType;

            // 创建DataGridComboBoxColumn
            System.Windows.Controls.DataGridComboBoxColumn comboColumn = new System.Windows.Controls.DataGridComboBoxColumn();
            comboColumn.Header = GetDisplayName(prop);
            comboColumn.SelectedItemBinding = binding;
            //comboColumn.Width = CalculateColumnWidth(prop);
            comboColumn.IsReadOnly = !prop.CanWrite || IsReadOnly(prop);
            // 创建ObjectDataProvider来获取枚举值
            ObjectDataProvider provider = new ObjectDataProvider();
            provider.MethodName = "GetValues";
            provider.ObjectType = enumType;
            provider.MethodParameters.Add(enumType);

            comboColumn.ItemsSource = (IEnumerable)provider.Data;
            return comboColumn;
        }

        /// <summary>
        /// 获取属性的显示名称（优先级：DisplayNameAttribute -> DisplayAttribute -> 属性名称）
        /// </summary>
        /// <param name="prop">属性信息</param>
        /// <returns>属性的显示名称</returns>
        public static string GetDisplayName(PropertyInfo prop)
        {
            if (prop == null)
                return string.Empty;

            try
            {
                // 1. 首先检查 DisplayNameAttribute
                var displayNameAttr = prop.GetCustomAttribute<DisplayNameAttribute>();
                if (displayNameAttr != null && !string.IsNullOrEmpty(displayNameAttr.DisplayName))
                {
                    return displayNameAttr.DisplayName;
                }

                // 2. 检查 DisplayAttribute（更现代的替代方案）
                var displayAttr = prop.GetCustomAttribute<System.ComponentModel.DataAnnotations.DisplayAttribute>();
                if (displayAttr != null)
                {
                    if (!string.IsNullOrEmpty(displayAttr.Name))
                        return displayAttr.Name;

                    if (!string.IsNullOrEmpty(displayAttr.ShortName))
                        return displayAttr.ShortName;
                }

                // 3. 检查 DescriptionAttribute（作为备选）
                var descriptionAttr = prop.GetCustomAttribute<DescriptionAttribute>();
                if (descriptionAttr != null && !string.IsNullOrEmpty(descriptionAttr.Description))
                {
                    return descriptionAttr.Description;
                }

                // 4. 智能格式化属性名作为回退方案
                return FormatPropertyName(prop.Name);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取属性显示名称失败 {prop.Name}: {ex.Message}");
                return FormatPropertyName(prop.Name); // 异常时回退到属性名
            }
        }

        /// <summary>
        /// 将属性名格式化为友好的显示名称
        /// </summary>
        public static string FormatPropertyName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return propertyName;

            // 处理常见的命名约定
            if (propertyName.EndsWith("Id") && propertyName.Length > 2)
                propertyName = propertyName.Substring(0, propertyName.Length - 2);

            if (propertyName.EndsWith("ID") && propertyName.Length > 2)
                propertyName = propertyName.Substring(0, propertyName.Length - 2);

            // 添加空格分隔大写字母（驼峰命名处理）
            System.Text.StringBuilder result = new System.Text.StringBuilder();
            result.Append(propertyName[0]);

            for (int i = 1; i < propertyName.Length; i++)
            {
                if (char.IsUpper(propertyName[i]) && !char.IsUpper(propertyName[i - 1]))
                {
                    result.Append(' ');
                }
                result.Append(propertyName[i]);
            }

            return result.ToString();
        }


        public static DataGridLength CalculateColumnWidth(PropertyInfo property)
        {
            return property.PropertyType switch
            {
                Type t when t == typeof(string) => new DataGridLength(1.5, DataGridLengthUnitType.Star),
                Type t when t == typeof(decimal) || t == typeof(int) => DataGridLength.Auto,
                Type t when t == typeof(DateTime) => new DataGridLength(120),
                _ => new DataGridLength(1, DataGridLengthUnitType.Star)
            };
        }

        public static bool IsReadOnly(PropertyInfo prop)
        {
            var readOnlyAttr = prop.GetCustomAttribute<ReadOnlyAttribute>();
            return (readOnlyAttr == null || (readOnlyAttr != null && !readOnlyAttr.IsReadOnly)) ? false : true;
        }

    }
}