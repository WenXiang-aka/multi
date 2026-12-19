using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public static class EditorManager
    {
        private static readonly Dictionary<Type, PropertyEditorBase> _editors = new Dictionary<Type, PropertyEditorBase>
        {
            [typeof(string)] = new TextPropertyEditor(),
            [typeof(int)] = new NumberPropertyEditor(),
            [typeof(double)] = new NumberPropertyEditor(),
            [typeof(bool)] = new BoolPropertyEditor(),
            [typeof(Enum)] = new EnumPropertyEditor(),
            //[typeof(DateTime)] = new DateTimePropertyEditor()
        };

        public static void RegisterEditor(Type propertyType, PropertyEditorBase editor)
        {
            _editors[propertyType] = editor;
        }

        public static PropertyEditorBase GetEditor(Type propertyType)
        {
            if (_editors.TryGetValue(propertyType, out var editor))
                return editor;

            if (propertyType.IsEnum)
                return _editors[typeof(Enum)];

            return _editors.ContainsKey(propertyType) ? _editors[propertyType] : new TextPropertyEditor();
        }
    }
}
