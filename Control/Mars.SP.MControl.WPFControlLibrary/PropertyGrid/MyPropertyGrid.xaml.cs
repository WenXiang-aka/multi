using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// MyPropertyGrid.xaml 的交互逻辑
    /// </summary>
    public partial class MyPropertyGrid : UserControl
    {
        public static readonly DependencyProperty SelectedObjectProperty =
            DependencyProperty.Register("SelectedObject", typeof(object), typeof(MyPropertyGrid),
          new PropertyMetadata(null, OnSelectedObjectChanged));

        public static readonly DependencyProperty IsBrowsableShowProperty =
            DependencyProperty.Register("IsBrowsableShow", typeof(bool), typeof(MyPropertyGrid));
       
        private readonly PropertyResolver _propertyResolver = new PropertyResolver();
        private readonly Dictionary<Type, PropertyEditorBase> _editorMappings = new Dictionary<Type, PropertyEditorBase>();

        public object SelectedObject
        {
            get => GetValue(SelectedObjectProperty);
            set => SetValue(SelectedObjectProperty, value);
        }

        /// <summary>
        /// 为true时，标记BrowsableAttribute且为True时，属性才会显示
        /// </summary>
        public bool IsBrowsableShow
        {
            get => (bool)GetValue(IsBrowsableShowProperty);
            set => SetValue(IsBrowsableShowProperty, value);
        }

        public MyPropertyGrid()
        {
            InitializeComponent();
            InitializeEditorMappings();
            Loaded += MyPropertyGrid_Loaded; ;
        }

        private void MyPropertyGrid_Loaded(object sender, RoutedEventArgs e)
        {
            // 确保在加载时刷新属性
            if (SelectedObject != null)
            {
                RefreshProperties();
            }
        }

        private void InitializeEditorMappings()
        {
            // 注册默认编辑器映射
            _editorMappings[typeof(string)] = new TextPropertyEditor();
            _editorMappings[typeof(bool)] = new BoolPropertyEditor();
            _editorMappings[typeof(int)] = new NumberPropertyEditor();
            _editorMappings[typeof(double)] = new NumberPropertyEditor();
            _editorMappings[typeof(Enum)] = new EnumPropertyEditor();
            // 可以继续添加更多类型映射

        }

        private static void OnSelectedObjectChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (MyPropertyGrid)d;
            control.RefreshProperties();
        }

        private void RefreshProperties()
        {
            if (SelectedObject == null) return;
            _propertyResolver.SetEdiorMappings(_editorMappings);
            _propertyResolver.IsBrowsableShow = this.IsBrowsableShow;
            var properties = _propertyResolver.GetProperties(SelectedObject).ToList();
            var categorizedProperties = properties.OrderBy(p => p.Category).ThenBy(p => p.Order).GroupBy(p => p.Category)
                                                .Select(g => new PropertyCategory
                                                {
                                                    Name = g.Key,
                                                    Properties = g.ToList()
                                                });

            ItemsControl.ItemsSource = categorizedProperties;

            // 为每个属性创建编辑器
            foreach (var prop in properties)
            {
                var editor = prop.Editor;
                if (editor != null)
                {
                    var editorElement = editor.CreateElement(prop);
                    editor.Bind(prop, editorElement);
                    prop.FrameworkElement = editorElement;
                }
            }
        }

        private void CreateEditorForProperty(PropertyItem propertyItem)
        {
            var editor = GetEditorForType(propertyItem.PropertyType);
            if (editor != null)
            {
                var editorElement = editor.CreateElement(propertyItem);
                editor.Bind(propertyItem, editorElement);
                propertyItem.FrameworkElement = editorElement;
            }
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

        public PropertyEditorBase ResolveEditor(PropertyDescriptor propertyDescriptor)
        {
            var editorAttribute = propertyDescriptor.Attributes.OfType<EditorAttribute>().FirstOrDefault();
            var editor = editorAttribute == null || string.IsNullOrEmpty(editorAttribute.EditorTypeName)
                ? GetEditorForType(propertyDescriptor.PropertyType)
                : GetEditorForType(Type.GetType(editorAttribute.EditorTypeName));

            return editor;
        }
        public virtual PropertyEditorBase CreateEditor(Type type) => Activator.CreateInstance(type) as PropertyEditorBase ?? new TextPropertyEditor();
    }

    // 定义 PropertyCategory 类用于属性分组
    public class PropertyCategory : INotifyPropertyChanged
    {
        private string _name;
        private List<PropertyItem> _properties;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public List<PropertyItem> Properties
        {
            get => _properties;
            set
            {
                if (_properties != value)
                {
                    _properties = value;
                    OnPropertyChanged(nameof(Properties));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
