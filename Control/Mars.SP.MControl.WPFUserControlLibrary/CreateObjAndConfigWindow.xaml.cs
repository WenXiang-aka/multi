using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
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

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    /// <summary>
    /// CreateObjAndConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class CreateObjAndConfigWindow
    {
        public static readonly DependencyProperty DataSourceProperty =
       DependencyProperty.Register("DataSource", typeof(ObservableCollection<CreateObjData>), typeof(CreateObjAndConfigWindow),
           new PropertyMetadata(null, OnDataSourceChanged));

        public static readonly DependencyProperty ObjProperty =
            DependencyProperty.Register("Obj", typeof(object), typeof(CreateObjAndConfigWindow));

        public static readonly DependencyProperty ObjsProperty =
           DependencyProperty.Register("Objs", typeof(ObservableCollection<object>), typeof(CreateObjAndConfigWindow));

        public static readonly DependencyProperty DisplayMemberPathProperty =
            DependencyProperty.Register("DisplayMemberPath", typeof(string), typeof(CreateObjAndConfigWindow));

        public static readonly DependencyProperty ValueMemberPathProperty =
            DependencyProperty.Register("ValueMemberPath", typeof(string), typeof(CreateObjAndConfigWindow));

        //public static readonly DependencyProperty IsBrowsableShowProperty =
        //    DependencyProperty.Register("IsBrowsableShow", typeof(bool), typeof(CreateObjAndConfigWindow));
        public ObservableCollection<CreateObjData> DataSource
        {
            get => (ObservableCollection<CreateObjData>)GetValue(DataSourceProperty);
            set => SetValue(DataSourceProperty, value);
        }

        public ObservableCollection<object> Objs
        {
            get => (ObservableCollection<object>)GetValue(ObjsProperty);
            set => SetValue(ObjsProperty, value);
        }

        public object Obj
        {
            get => GetValue(ObjProperty);
            set => SetValue(ObjProperty, value);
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


        /// <summary>
        /// 为true时，标记BrowsableAttribute且为True时，属性才会显示
        /// </summary>
        //public bool IsBrowsableShow
        //{
        //    get => (bool)GetValue(IsBrowsableShowProperty);
        //    set => SetValue(IsBrowsableShowProperty, value);
        //}

        private bool _isBrowsableShow = true;
        public bool IsBrowsableShow
        {
            get { return _isBrowsableShow; }
            set { UpdateProperty(ref _isBrowsableShow, value); }
        }


        //1、声明并注册路由事件，使用冒泡策略
        public static readonly RoutedEvent CreateObjEvent = EventManager.RegisterRoutedEvent("CreateObjEventClickHandler",
            RoutingStrategy.Bubble, typeof(EventHandler<object>), typeof(CreateObjAndConfigWindow));

        //2、通过.NET事件包装路由事件
        public event RoutedEventHandler CreateObjEventClickHandler
        {
            add
            {
                AddHandler(CreateObjEvent, value);
            }
            remove
            {
                RemoveHandler(CreateObjEvent, value);
            }
        }

        private IDataSourceAdapter _dataAdapter;
        private CollectionViewSource _collectionViewSource;
        public CreateObjAndConfigWindow()
        {
            InitializeComponent();

            _collectionViewSource = new CollectionViewSource();

            // 直接设置ListBox的ItemsSource，而不是通过CollectionViewSource.View
            ObjTypeComboBox.ItemsSource = _collectionViewSource.View;
            this.DataContext = this;
        }
        private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CreateObjAndConfigWindow)d;
            control.HandleDataSourceChanged(e.NewValue);
        }

        public async void HandleDataSourceChanged(object newDataSource)
        {

            try
            {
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
                        ObjTypeComboBox.ItemsSource = _collectionViewSource.View;
                    });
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
                //}
            }
        }

        private IDataSourceAdapter CreateAdapterForDataSource(object dataSource)
        {
            if (dataSource == null) return null;

            if (dataSource is IEnumerable enumerable)
                return new EnumerableDataSourceAdapter(enumerable);

            throw new NotSupportedException($"不支持的数据源类型: {dataSource.GetType()}");
        }

        public event Func<object,object> CreateObjEventHandler;


        public event Func<object,ObservableCollection< object>> CreateObjReturnObjsEventHandler;
        private void CreateObjBtn_Click(object sender, RoutedEventArgs e)
        {
           RoutedEventArgs arg = new RoutedEventArgs(CreateObjEvent, this.ObjTypeComboBox.SelectedValue);
            try
            {
                RaiseEvent(arg);

                if (CreateObjReturnObjsEventHandler != null)
                {
                    Objs = CreateObjReturnObjsEventHandler.Invoke(this.ObjTypeComboBox.SelectedValue);
                    return;
                }

                if (CreateObjEventHandler != null)
                {
                    Obj = CreateObjEventHandler.Invoke(this.ObjTypeComboBox.SelectedValue);
                }
                else
                {
                    if (this.ObjTypeComboBox.SelectedValue is CreateObjData data)
                        Obj = Activator.CreateInstance(data.AssemblyName, data.TypeName).Unwrap();
                }

                Objs = new ObservableCollection<object>() { Obj };

               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }

    public class CreateObjData
    {
        public string DisplayName { get; set; }
        public string AssemblyName { get; set; }
        public string TypeName { get; set; }

        public string FullName => $"{AssemblyName},{TypeName}";
        public override string ToString()
        {
            return $"{AssemblyName},{TypeName}";
        }
    }

    public static class CreateObjAndConfigWindowHelper
    {
        public static ObservableCollection<CreateObjData> GetCreateObjDataFromTypes(IEnumerable<Type> types)
        {
            var list = new ObservableCollection<CreateObjData>();
            foreach (var type in types)
            {
                list.Add(new CreateObjData
                {
                    DisplayName = type.Name,
                    AssemblyName = type.Assembly.FullName,
                    TypeName = type.FullName
                });
            }
            return list;
        }
    }
}
