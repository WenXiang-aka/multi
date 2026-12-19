using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// DynamicSelectorWindow.xaml 的交互逻辑
    /// </summary>
    public partial class DynamicSelectorWindow 
    {
        private IDataSourceAdapter _dataAdapter;
        private CollectionViewSource _collectionViewSource;
        public static readonly DependencyProperty DataSourceProperty =
       DependencyProperty.Register("DataSource", typeof(object), typeof(DynamicSelectorWindow),
           new PropertyMetadata(null, OnDataSourceChanged));


        public static readonly DependencyProperty SelectedValueProperty =
            DependencyProperty.Register("SelectedValue", typeof(object), typeof(DynamicSelectorWindow),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
       
        public static readonly DependencyProperty SelectedItemProperty =
           DependencyProperty.Register("SelectedItem", typeof(object), typeof(DynamicSelectorWindow),
               new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty DisplayMemberPathProperty =
            DependencyProperty.Register("DisplayMemberPath", typeof(string), typeof(DynamicSelectorWindow) );

        public static readonly DependencyProperty ValueMemberPathProperty =
            DependencyProperty.Register("ValueMemberPath", typeof(string), typeof(DynamicSelectorWindow));

        public static readonly DependencyProperty SelectionModeProperty =
            DependencyProperty.Register("SelectionMode", typeof(SelectionMode), typeof(DynamicSelectorWindow));

        public object DataSource
        {
            get => GetValue(DataSourceProperty);
            set => SetValue(DataSourceProperty, value);
        }

        public object SelectedValue
        {
            get => GetValue(SelectedValueProperty);
            set => SetValue(SelectedValueProperty, value);
        }
        public object SelectedItem
        {
            get => GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        public string DisplayMemberPath
        {
            get => (string)GetValue(DisplayMemberPathProperty);
            set => SetValue(DisplayMemberPathProperty, value);
        }

        public string ValueMemberPath
        {
            get => (string)GetValue(ValueMemberPathProperty);
            set => SetValue(ValueMemberPathProperty, value);
        }

        public SelectionMode SelectionMode
        {
            get
            {
                return (SelectionMode)GetValue(SelectionModeProperty);
            }
            set
            {
                SetValue(SelectionModeProperty, value);
            }
        }

        private bool _isShowSimpleDataView = false;
        public bool IsShowSimpleDataView
        { 
            get { return _isShowSimpleDataView; }
            set { UpdateProperty(ref this._isShowSimpleDataView, value); }
        }


        private bool _isShowComplexDataView = false;
        public bool IsShowComplexDataView
        {
            get { return _isShowComplexDataView; }
            set { UpdateProperty(ref this._isShowComplexDataView, value); }
        }
        public PropertyInfo[] DisplayPropertyInfos { get; set; }


        public DynamicSelectorWindow()
        {
            InitializeComponent();
            InitializeView();
           // Loaded += OnWindowLoaded;
        }

        private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var window = (DynamicSelectorWindow)d;
            window.HandleDataSourceChanged(e.NewValue);
        }
        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            // 窗口加载后尝试刷新数据
            if (DataSource != null)
            {
                HandleDataSourceChanged(DataSource);
            }
        }

        private void InitializeView()
        {
            _collectionViewSource = new CollectionViewSource();

            // 直接设置ListBox的ItemsSource，而不是通过CollectionViewSource.View
            ItemsListBox.ItemsSource = _collectionViewSource.View;

            // 配置初始过滤
            ConfigureCollectionView();
        }

        private async void HandleDataSourceChanged(object newDataSource)
        {
            try
            {
                 if (this.DisplayPropertyInfos != null && this.DisplayPropertyInfos.Length > 0)
                {
                    this.IsShowComplexDataView = true;
                    this.IsShowSimpleDataView = false;
                    this.RefershDataGridView(newDataSource);
                }
                else
                {
                    this.IsShowComplexDataView = false;
                    this.IsShowSimpleDataView = true;
                    await RefershListBoxView(newDataSource);
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"数据加载错误: {ex.Message}");
                MessageBox.Show($"数据加载失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async Task RefershListBoxView(object newDataSource)
        {
            SetLoadingState(true);

            _dataAdapter = CreateAdapterForDataSource(newDataSource);

            if (_dataAdapter != null)
            {
                var data = await _dataAdapter.GetDataAsync();

                // 确保在UI线程上更新
                await Dispatcher.InvokeAsync(() =>
                {
                    _collectionViewSource.Source = data as IEnumerable;

                    // 强制刷新视图
                    if (_collectionViewSource.View != null)
                    {
                        _collectionViewSource.View.Refresh();


                    }

                    // 更新ItemsSource以确保绑定更新
                    ItemsListBox.ItemsSource = _collectionViewSource.View;


                    //bonding和后台设置都可以 DisplayMemberPath和SelectedValuePath，未null时相当于没有绑定
                    //if (!string.IsNullOrEmpty(this.DisplayMemberPath))
                    //{
                    //    ItemsListBox.DisplayMemberPath = this.DisplayMemberPath;
                    //}

                    //if (!string.IsNullOrEmpty(this.ValueMemberPath))
                    //{
                    //    ItemsListBox.SelectedValuePath = this.ValueMemberPath;
                    //}

                    // 调试输出
                    System.Diagnostics.Debug.WriteLine($"数据加载完成，项目数: {ItemsListBox.Items.Count}");
                });

                //DataLoaded?.Invoke(this, EventArgs.Empty);
            }
        }

        private void RefershDataGridView(object newDataSource)
        {
            GenerateDataGridColumns(this.DataGrid1, this.DisplayPropertyInfos);
            _collectionViewSource.Source = newDataSource as IEnumerable;
            this.DataGrid1.ItemsSource = _collectionViewSource.View;
            //this.DataGrid1.ItemsSource = newDataSource as IEnumerable;
        }

        private void GenerateDataGridColumns(DataGrid dataGrid, PropertyInfo[] properties)
        {
            this.DataGrid1.Columns.Clear();
            // 添加选择列（多选时）
            if (this.IsShowComplexDataView)
            {
                dataGrid.Columns.Add(new DataGridCheckBoxColumn
                {
                    Header = "选择",
                    //Binding = new Binding("IsSelected")
                });
            }

            // 为重要属性生成显示列
            var displayProperties = properties.ToArray();

            List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(properties);
            foreach (var item in dataGridColumnList)
            {
                this.DataGrid1.Columns.Add(item);
            }
        }


        
        private IDataSourceAdapter CreateAdapterForDataSource(object dataSource)
        {
            if (dataSource == null) return null;

            if (dataSource is IEnumerable enumerable)
                return new EnumerableDataSourceAdapter(enumerable);

            if (dataSource is string url && Uri.IsWellFormedUriString(url, UriKind.Absolute))
                return new ApiDataSourceAdapter(url);

            //if (dataSource is Func<Task<IEnumerable>> asyncFunc)
            //    return new AsyncDataSourceAdapter(asyncFunc);

            throw new NotSupportedException($"不支持的数据源类型: {dataSource.GetType()}");
        }
        private void ConfigureCollectionView()
        {
            if (_collectionViewSource.View != null)
            {
                _collectionViewSource.Filter += OnCollectionFilter;
            }
        }

        private void OnCollectionFilter(object sender, FilterEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchTextBox?.Text))
            {
                e.Accepted = true;
                return;
            }

            var item = e.Item;
            var searchText = SearchTextBox.Text.ToLower();

            if (item == null)
            {
                e.Accepted = false;
                return;
            }

            // 改进的搜索逻辑
            try
            {
                // 如果是简单类型，直接比较
                if (item is string str)
                {
                    e.Accepted = str.ToLower().Contains(searchText);
                    return;
                }

                // 如果是复杂对象，使用反射搜索属性
                var properties = item.GetType().GetProperties();
                e.Accepted = properties.Any(p =>
                {
                    try
                    {
                        var value = p.GetValue(item)?.ToString().ToLower();
                        return value?.Contains(searchText) == true;
                    }
                    catch
                    {
                        return false;
                    }
                });
            }
            catch
            {
                e.Accepted = false;
            }
        }

        // 添加缺失的事件处理程序
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_collectionViewSource.View != null)
            {
                _collectionViewSource.View.Refresh();
            }
        }

        private void OnRefreshClick(object sender, RoutedEventArgs e)
        {
            HandleDataSourceChanged(DataSource);
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 选择变化处理
            if (ItemsListBox.SelectedItem != null)
            {
                if (this.SelectionMode == SelectionMode.Single)
                {
                    SelectedValue = ItemsListBox.SelectedValue;
                    SelectedItem = ItemsListBox.SelectedItem;
                }
                else
                {
                    SelectedValue = ItemsListBox.SelectedItems;
                }   
            }
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;

            if (this.IsShowComplexDataView)
            {
                List<bool> selectedFlags = new List<bool>();
                for (int i = 0; i < DataGrid1.Items.Count; i++)
                {
                    CheckBox checkBox = DataGrid1.Columns[0].GetCellContent(DataGrid1.Items[i]) as CheckBox;
                    if (checkBox != null)
                    {
                        selectedFlags.Add((bool)checkBox.IsChecked);
                    }
                }

                IEnumerable objects = this.DataSource as IEnumerable;
                List<object> objectList = new List<object>();
                foreach (var obj in objects)
                {
                    objectList.Add(obj);
                }

                List<object> selectedItems = new List<object>();
                if (objectList.Count == selectedFlags.Count)
                {
                    for (int i = 0; i < selectedFlags.Count; i++)
                    {
                        if (selectedFlags[i])
                        {
                            selectedItems.Add(objectList[i]);
                        }
                    }
                }

                SelectedValue = selectedItems;
            }

            Close();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SetLoadingState(bool isLoading)
        {
            // 实现加载状态UI更新
            ItemsListBox.Opacity = isLoading ? 0.5 : 1.0;
            ItemsListBox.IsEnabled = !isLoading;
        }
    }

    public interface IDataSourceAdapter
    {
        Task<object> GetDataAsync();
        Type GetItemType();
    }

    // 具体适配器实现
    public class EnumerableDataSourceAdapter : IDataSourceAdapter
    {
        private readonly IEnumerable _data;

        public EnumerableDataSourceAdapter(IEnumerable data)
        {
            _data = data;
        }

        public async Task<object> GetDataAsync()
        {
            return await Task.FromResult(_data);
        }

        public Type GetItemType()
        {
            return _data.GetType().GetGenericArguments().FirstOrDefault() ?? typeof(object);
        }
    }

    public class ApiDataSourceAdapter : IDataSourceAdapter
    {
        private readonly string _apiUrl;

        public ApiDataSourceAdapter(string apiUrl)
        {
            _apiUrl = apiUrl;
        }

        public async Task<object> GetDataAsync()
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetStringAsync(_apiUrl);
                return JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(response);
            }
        }

        public Type GetItemType()
        {
            return typeof(Dictionary<string, object>);
        }
    }

    public class SmartTypeAnalyzer
    {
        public static ObjectTypeInfo AnalyzeType(Type itemType, string[] displayPropertyNames)
        {
            var info = new ObjectTypeInfo { ItemType = itemType };

            if (itemType == null) return info;

            // 识别简单类型
            info.IsSimpleType = itemType.IsPrimitive || itemType == typeof(string)
                || itemType.IsValueType;

            if (!info.IsSimpleType)
            {
                // 分析自定义类型的属性
                var properties = itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                info.Properties = properties.Where(p => p.CanRead).ToArray();
                info.HasComplexStructure = info.Properties.Length > 0;

                // 自动检测显示属性
                info.DisplayPropertis = DetectPrimaryDisplayProperty(properties, displayPropertyNames);
                //info.ValueProperty = DetectValueProperty(properties);
            }

            return info;
        }

        private static PropertyInfo[] DetectPrimaryDisplayProperty(PropertyInfo[] properties, string[] displayPropertyNames)
        {
            List<PropertyInfo> propertyInfos = new List<PropertyInfo>();
            foreach (var name in displayPropertyNames)
            {
                var prop = properties.FirstOrDefault(p =>
                    p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (prop != null)
                    propertyInfos.Add(prop);
            }

            // 返回第一个字符串属性
            return propertyInfos.ToArray();
        }
    }

    public class ObjectTypeInfo
    {
        public Type ItemType { get; set; }
        public bool IsSimpleType { get; set; }
        public bool HasComplexStructure { get; set; }
        public PropertyInfo DisplayProperty { get; set; }
        public PropertyInfo ValueProperty { get; set; }

        public PropertyInfo[] DisplayPropertis { get; set; }
        public PropertyInfo[] Properties { get; set; } = Array.Empty<PropertyInfo>();
    }
}
