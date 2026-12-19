using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class PropertyResolver
    {
        private  Dictionary<Type, PropertyEditorBase> _editorMappings = new Dictionary<Type, PropertyEditorBase>();

        public void SetEdiorMappings(Dictionary<Type, PropertyEditorBase> editorMappings)
        {
            _editorMappings = editorMappings;
        }

        /// <summary>
        /// 为true时，标记BrowsableAttribute且为True时，属性才会显示
        /// </summary>
        public bool IsBrowsableShow = false;

        public IEnumerable<PropertyItem> GetProperties(object selectedObject)
        {
            if (selectedObject == null) yield break;

            var properties = selectedObject.GetType().GetProperties(
                BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                // 跳过不可读属性
                if (!prop.CanRead) continue;

                // 检查Browsable特性
                var browsableAttr = prop.GetCustomAttribute<BrowsableAttribute>();
                if (this.IsBrowsableShow)
                {
                    if (browsableAttr == null || !browsableAttr.Browsable) continue;
                }
                else
                {
                    if (browsableAttr != null && !browsableAttr.Browsable) continue;
                }


                var propertyItem = new PropertyItem(selectedObject, prop)
                {
                    Name = prop.Name,
                    DisplayName = GetDisplayName(prop),
                    Category = GetCategory(prop),
                    Description = GetDescription(prop),
                    PropertyType = prop.PropertyType,
                    IsReadOnly = !prop.CanWrite || IsReadOnly(prop),
                    Editor = ResolveEditor(prop),
                    Order = GetOrder(prop),
                    Value = prop.GetValue(selectedObject)
                };


                yield return propertyItem;
            }
        }

        private string GetDisplayName(PropertyInfo prop)
        {
            var displayAttr = prop.GetCustomAttribute<DisplayNameAttribute>();
            return displayAttr?.DisplayName ?? prop.Name;
        }
        private string GetDescription(PropertyInfo prop)
        {
            var displayAttr = prop.GetCustomAttribute<DescriptionAttribute>();
            return displayAttr?.Description ?? prop.Name;
        }

        private string GetCategory(PropertyInfo prop)
        {
            var categoryAttr = prop.GetCustomAttribute<CategoryAttribute>();
            return categoryAttr?.Category ?? "杂项";
        }
        private bool IsReadOnly(PropertyInfo prop)
        {
            var readOnlyAttr = prop.GetCustomAttribute<ReadOnlyAttribute>();
            return (readOnlyAttr == null || (readOnlyAttr != null && !readOnlyAttr.IsReadOnly)) ? false : true;
        }

        private int GetOrder(PropertyInfo prop)
        {
            var orderAttr = prop.GetCustomAttribute<OrderAttribute>();
            return orderAttr?.Order ?? 0;
        }

        public PropertyEditorBase ResolveEditor(PropertyInfo prop)
        {
            //PropertyDescriptor propertyDescriptor = TypeDescriptor.GetAttributes(prop.PropertyType).OfType<PropertyDescriptor>().FirstOrDefault();
            var editorAttribute = prop.GetCustomAttribute<EditorAttribute>();//< >()?.FirstOrDefault();
            var editor = editorAttribute == null || string.IsNullOrEmpty(editorAttribute.EditorTypeName)
                ? GetEditorForType(prop.PropertyType)
                : CreateEditor(Type.GetType(editorAttribute.EditorTypeName));

            return editor;
        }


        public virtual PropertyEditorBase CreateEditor(Type type)
        {
            return Activator.CreateInstance(type) as PropertyEditorBase ?? new TextPropertyEditor();
        }

         private PropertyEditorBase GetEditorForType(Type propertyType)
        {
            if (_editorMappings.ContainsKey(propertyType))
                return _editorMappings[propertyType];

            if (propertyType.IsEnum)
                return _editorMappings[typeof(Enum)];

            // 查找兼容的基类或接口
            foreach (var mapping in _editorMappings)
            {
                if (mapping.Key.IsAssignableFrom(propertyType))
                    return mapping.Value;
            }

            //return Activator.CreateInstance(propertyType) as PropertyEditorBase ?? new TextPropertyEditor();
            return new TextPropertyEditor(); // 默认回退到文本编辑器
        }
    }
}
