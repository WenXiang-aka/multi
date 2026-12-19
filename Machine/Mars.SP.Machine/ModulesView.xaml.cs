using Mars.SP.Common;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    /// <summary>
    /// ModulesView.xaml 的交互逻辑
    /// </summary>
    public partial class ModulesView
    {
        private ObservableCollection<CreateObjData> CreateObjDatas = new ObservableCollection<CreateObjData>();
        public ModulesView()
        {
            InitializeComponent();
            this.GetCreateObjDatas();
        }

        private void GetCreateObjDatas()
        {
            CreateObjDatas.Clear();
            var classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IModule>(ModuleManager.Instance.DllPath).ToList();
            List<IModule> modules = new List<IModule>();
            foreach (var item in classlist)
            {
                IModule module = (IModule)Activator.CreateInstance(item);
                modules.Add(module);
            }

            foreach (var item in modules)
            {
                string AssemblyName = item.GetType().Assembly.FullName;
                string displayName = string.Empty;
                if (string.IsNullOrEmpty(item.DisplayName))
                {
                    if (string.IsNullOrEmpty(item.Name))
                        displayName = item.GetType().Name;
                    else
                        displayName = item.Name;
                }
                else
                {
                    displayName = item.DisplayName;
                }

                CreateObjDatas.Add(new CreateObjData()
                {
                    DisplayName = displayName,
                    AssemblyName = item.GetType().Assembly.GetName().Name,
                    TypeName = item.GetType().FullName
                });
            }
        }


        // 定义依赖属性
        public static readonly DependencyProperty ModulesProperty = DependencyProperty.Register("Modules",
            typeof(ObservableCollection<IModule>), typeof(ModulesView), new PropertyMetadata(CalibVerifyChangedCallback));

        public ObservableCollection<IModule> Modules
        {
            get => (ObservableCollection<IModule>)GetValue(ModulesProperty);
            set => SetValue(ModulesProperty, value);
        }
        private static void CalibVerifyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ModulesView view = (ModulesView)d;
            view.ItemsView = CollectionViewSource.GetDefaultView(view.Modules);
        }


        // 定义依赖属性
        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
            typeof(IModule), typeof(ModulesView), new PropertyMetadata());

        public IModule Module
        {
            get => (IModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty StationProperty = DependencyProperty.Register("Station",
            typeof(IStation), typeof(ModulesView), new PropertyMetadata());

        public IStation Station
        {
            get => (IStation)GetValue(StationProperty);
            set => SetValue(StationProperty, value);
        }

        private ICollectionView _collectionView;
        public ICollectionView ItemsView
        {
            get => _collectionView;
            set
            {
                _collectionView = value;
                OnPropertyChanged(nameof(ItemsView));
            }
        }

        private bool _isFiter;
        public bool IsFiter
        {
            get => _isFiter;
            set
            {
                _isFiter = value;
                if (value)
                {
                    ItemsView.Filter = m =>
                    {
                        if (m is CylinderModule)
                        {
                            return false;
                        }
                        return true;
                    };
                }
                else
                {
                    ItemsView.Filter = null;
                }

                UpdateProperty(ref _isFiter, value);
                //OnPropertyChanged(nameof(ItemsView));
                ItemsView.Refresh();
            }
        }
        private void AddModuleMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                CreateObjAndConfigWindow createObjAndConfigWindow = new CreateObjAndConfigWindow();
                createObjAndConfigWindow.IsBrowsableShow = true;
                createObjAndConfigWindow.DataSource = this.CreateObjDatas;
                createObjAndConfigWindow.Title = "添加模块";
                bool? dialogResult = createObjAndConfigWindow.ShowDialog();

                if (dialogResult == true)
                {
                    IModule module = createObjAndConfigWindow.Objs?[0] as IModule;
                    if (module != null)
                    {
                        module.Parent = this.Station as StationBase;
                        module.Create();
                        try
                        {
                            if (module is HardwareModuleBase hardwareModule)
                            {
                                hardwareModule.IniHardware();
                            }

                            module.Initialize();
                        }
                        catch (Exception ex)
                        {
                            MessageBoxHelper.ShowError(ex.Message);
                        }
                       

                        if (!this.Station.ModulesName.Contains(module.Name)) 
                            this.Station.ModulesName.Add(module.Name);
                        ModuleManager.Instance.Add(module);
                    }
                }

                RefershModuleList();
            }, isShowMessage: true);
        }

        private void RefershModuleList()
        {
            this.Modules.Clear();
            var modules = ModuleManager.Instance.ModuleList;
            ObservableCollection<IModule> values = new ObservableCollection<IModule>();
            foreach (var module in modules)
            {
                if (module.Parent != null && module.Parent == this.Station)
                    Modules.Add(module);
            }
        }


        private void DeleteModuleMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (this.Module != null)
            {
                if (MessageBoxHelper.ShowYesNo($"是否删除“{this.Module.DisplayName}”？"))
                {
                    ModuleManager.Instance.Remove(Module);
                    this.Station.ModulesName.Remove(Module.Name);
                    RefershModuleList();
                }
            }
            else
            {
                MessageBox.Show("请选中模块！");
            }
        }

        private void ModuleConfigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (this.Module != null)
            {
                MWindow mWindow = new MWindow();
                mWindow.Title = "参数配置";
                mWindow.Height = 700;
                mWindow.Width = 500;
                MyPropertyGrid myPropertyGrid = new MyPropertyGrid();
                myPropertyGrid.IsBrowsableShow = true;
                myPropertyGrid.SelectedObject = this.Module;
                mWindow.Content = myPropertyGrid;
                mWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("请选中模块！");
            }
        }

        private void ModuleImportMenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
