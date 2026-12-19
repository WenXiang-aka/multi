/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  EnumBindingSourceExtension
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/27 9:57:35
 * 更新时间 :  2025/10/27 9:57:35
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class DynamicEnumBindingExtension : MarkupExtension
    {
        // 属性：用于绑定到 ViewModel 中的类型名称字符串（动态方式）
        public BindingBase TypeNameBinding { get; set; }

        // 属性：直接指定枚举类型的全名（静态方式）
        public string TypeName { get; set; }

        // 是否返回包含 Description 特性的显示文本（增强用户体验）
        public bool UseDescription { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            // 1. 获取 XAML 解析上下文服务
            var provideValueTarget = serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;
            if (provideValueTarget?.TargetObject is DependencyObject targetObject &&
                provideValueTarget.TargetProperty is DependencyProperty targetProperty)
            {
                string resolvedTypeName = null;

                // 2. 优先处理动态绑定方式
                if (TypeNameBinding != null)
                {
                    resolvedTypeName = ResolveBindingValue(targetObject, TypeNameBinding);
                }
                // 3. 备用方案：处理直接指定的类型名称
                else if (!string.IsNullOrEmpty(TypeName))
                {
                    resolvedTypeName = TypeName;
                }

                // 4. 根据类型名称获取枚举值集合
                if (!string.IsNullOrEmpty(resolvedTypeName))
                {
                    Type enumType = Type.GetType(resolvedTypeName, false);
                    if (enumType != null && enumType.IsEnum)
                    {
                        var enumValues = Enum.GetValues(enumType);
                        if (!UseDescription)
                        {
                            return enumValues; // 直接返回枚举值
                        }

                        // 5. 增强：返回包含 Description 的可绑定对象集合
                        return ConvertEnumValuesWithDescription(enumValues);
                    }
                }
            }

            // 6. 降级处理：返回空数组避免绑定错误
            return Array.Empty<object>();
        }

        /// <summary>
        /// 解析绑定路径并获取当前值（关键修正：避免临时绑定导致的时序问题）
        /// </summary>
        private string ResolveBindingValue(DependencyObject targetObject, BindingBase binding)
        {
            try
            {
                // 获取目标对象的数据上下文
                object dataContext = FindDataContext(targetObject);
                if (dataContext == null) return null;

                // 将 BindingBase 转换为具体 Binding 并获取路径
                if (binding is Binding concreteBinding && !string.IsNullOrEmpty(concreteBinding.Path.Path))
                {
                    // 使用反射从数据上下文获取绑定路径对应的属性值
                    var propInfo = dataContext.GetType().GetProperty(concreteBinding.Path.Path);
                    return propInfo?.GetValue(dataContext) as string;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"解析绑定值失败: {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// 在视觉树中查找有效的数据上下文
        /// </summary>
        private object FindDataContext(DependencyObject element)
        {
            var current = element as FrameworkElement;
            while (current != null)
            {
                if (current.DataContext != null)
                    return current.DataContext;
                current = VisualTreeHelper.GetParent(current) as FrameworkElement;
            }
            return null;
        }

        /// <summary>
        /// 将枚举值转换为包含描述信息的对象集合
        /// </summary>
        private object ConvertEnumValuesWithDescription(Array enumValues)
        {
            var items = new System.Collections.Generic.List<object>();
            foreach (var enumValue in enumValues)
            {
                string description = GetEnumDescription(enumValue);
                items.Add(new
                {
                    Value = enumValue,
                    DisplayName = description ?? enumValue.ToString()
                });
            }
            return items;
        }

        /// <summary>
        /// 获取枚举值的 Description 特性内容
        /// </summary>
        private string GetEnumDescription(object enumValue)
        {
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = fieldInfo?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description;
        }
    }
}