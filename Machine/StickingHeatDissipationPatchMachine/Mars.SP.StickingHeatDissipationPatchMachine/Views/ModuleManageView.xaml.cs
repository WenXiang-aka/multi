using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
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

namespace Mars.SP.StickingHeatDissipationPatchMachine
{
    /// <summary>
    /// ModuleManageView.xaml 的交互逻辑
    /// </summary>
    public partial class ModuleManageView
    {
        private ObservableCollection<CreateObjData> CreateObjDatas = new ObservableCollection<CreateObjData>();
        public ModuleManageView()
        {
            InitializeComponent();
            this.DataContext = this;
            RefershModuleList();
            this.GetCreateObjDatas();
        }

        public IEnumerable<IGrouping<string, IModule>> GroupedModules { get; set; }
        private void GetCreateObjDatas()
        {
            CreateObjDatas.Clear();
            var classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IModule>(ModuleManager.Instance.DllPath).ToList();
            List<IModule>  modules = new List<IModule>();
            foreach (var item in classlist)
            {
                IModule  module = (IModule)Activator.CreateInstance(item);
                modules.Add(module);
            }

            foreach (var item in modules)
            {
                string AssemblyName = item.GetType().Assembly.FullName;
                string displayName = string.Empty;
                if (string.IsNullOrEmpty(item.DisplayName))
                {
                    if (string.IsNullOrEmpty(item.Name))
                        displayName= item.GetType().Name;
                    else
                        displayName= item.Name;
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

        private void RefershModuleList()
        {
            var modules = ModuleManager.Instance.ModuleList;
            ObservableCollection<IModule> values = new ObservableCollection<IModule>();
            foreach (var module in modules)
            {
                Modules.Add(module);
            }

            //GroupedModules= Modules.GroupBy(m => m.TypeName);
            ModulesCollectionView = CollectionViewSource.GetDefaultView(modules);
            ModulesCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("TypeName"));
        }


        private ICollectionView _modulesCalibCollectionView = null;
        public ICollectionView ModulesCollectionView
        {
            get { return _modulesCalibCollectionView; }
            set
            {
                UpdateProperty(ref _modulesCalibCollectionView, value);
            }
        }

        public ObservableCollection<IModule> Modules { get; set; } = new ObservableCollection<IModule>();
     
        private IModule _module;
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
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
                        module.Create();
                        ModuleManager.Instance.Add(module);
                    }
                }

                RefershModuleList();
            }, isShowMessage: true);
        }

        private void DeleteModuleMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this.Module != null)
                {
                    if (MessageBoxHelper.ShowYesNo($"是否删除“{this.Module.DisplayName}”？"))
                    {
                        ModuleManager.Instance.Remove(Module);
                        RefershModuleList();
                    }
                }
                else
                {
                    MessageBox.Show("请选中模块！");
                }
            }, isShowMessage: true);
        }

        private void ModuleConfigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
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
                    MessageBox.Show("请选中硬件！");
                }
            }, isShowMessage: true);
        }
    }
}
