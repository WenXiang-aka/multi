using Mars.SP.Common;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using static System.Collections.Specialized.BitVector32;

namespace Mars.SP.Machine
{
    /// <summary>
    /// StatiosDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class StationsDemoView
    {
        private ObservableCollection<CreateObjData> CreateObjDatas = new ObservableCollection<CreateObjData>();

        public StationsDemoView()
        {
            InitializeComponent();
            this.GetCreateObjDatas();
        }


        public static readonly DependencyProperty StationsProperty = DependencyProperty.Register("Stations",
           typeof(ObservableCollection<IStation>), typeof(StationsDemoView), new PropertyMetadata());

        public ObservableCollection<IStation> Stations
        { 
            get => (ObservableCollection<IStation>)GetValue(StationsProperty);
            set => SetValue(StationsProperty, value);
        }

        public static readonly DependencyProperty SelectedStationProperty = DependencyProperty.Register("SelectedStation",
           typeof(IStation), typeof(StationsDemoView), new PropertyMetadata());   

        public IStation SelectedStation
        {
            get => (IStation)GetValue(SelectedStationProperty);
            set => SetValue(SelectedStationProperty, value);
        }

        private void GetCreateObjDatas()
        {
            CreateObjDatas.Clear();
            var classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IStation>(StationManager.Instance.DllPath).ToList();
            List<IStation> stations = new List<IStation>();
            foreach (var item in classlist)
            {
                IStation station = (IStation)Activator.CreateInstance(item);
                stations.Add(station);
            }

            foreach (var item in stations)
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

        private void AddStationMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                CreateObjAndConfigWindow createObjAndConfigWindow = new CreateObjAndConfigWindow();
                createObjAndConfigWindow.IsBrowsableShow = true;
                createObjAndConfigWindow.DataSource = this.CreateObjDatas;
                createObjAndConfigWindow.Title = "添加模块";
                createObjAndConfigWindow.CreateObjReturnObjsEventHandler += CreateObjAndConfigWindow_CreateObjReturnObjsEventHandler;
                bool? dialogResult = createObjAndConfigWindow.ShowDialog();

                if (dialogResult == true)
                {
                    IStation station = createObjAndConfigWindow.Objs[0] as IStation;
                    if (station != null)
                    {
                        station.Create();
                        StationManager.Instance.Add(station);
                    }
                }

                RefershStationsView();
            }, isShowMessage: true);
        }

        private void RefershStationsView()
        {
            this.Stations.Clear();
            StationManager.Instance.StationList.ForEach(station => { this.Stations.Add(station); });

            //StickFilmMachineStationManager.Instance.StationBaseList.ForEach(station => { this.Stations.Add(station); });
        }


        private ObservableCollection<object> CreateObjAndConfigWindow_CreateObjReturnObjsEventHandler(object arg)
        {
            ObservableCollection<object> observableCollection = new ObservableCollection<object>();

            object obj = null;
            if (arg is CreateObjData data)
                obj = Activator.CreateInstance(data.AssemblyName, data.TypeName).Unwrap();
            if (obj is HardwareStationBase stationBase)
            {
                observableCollection.Add(obj);
                observableCollection.Add(stationBase.HardWaresAndParams);
            }
            return observableCollection;
        }

        private void DeleteStationMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this.SelectedStation != null)
                {
                    if (MessageBoxHelper.ShowYesNo($"是否删除“{this.SelectedStation.DisplayName}”？"))
                    {
                        StationManager.Instance.Remove(SelectedStation);
                        RefershStationsView();
                    }
                }
                else
                {
                    MessageBox.Show("请选中站！");
                }
            }, isShowMessage: true);
        }

        private void StationConfigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this.SelectedStation != null)
                {
                    MWindow mWindow = new MWindow();
                    mWindow.Title = "参数配置";
                    mWindow.Height = 700;
                    mWindow.Width = 500;
                    PropertyGridListView propertyGridListView = new PropertyGridListView();
                    propertyGridListView.IsBrowsableShow = true;
                    HardwareStationBase hardwareStationBase = this.SelectedStation as HardwareStationBase;
                    propertyGridListView.Objs = new ObservableCollection<object>() { this.SelectedStation, hardwareStationBase.HardWaresAndParams };
                    mWindow.Content = propertyGridListView;
                    mWindow.ShowDialog();
                }
                else
                {
                    MessageBox.Show("请选中硬件！");
                }
            }, isShowMessage: true);
        }


        private void StationImportMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "导入站文件";
                openFileDialog.InitialDirectory = StationManager.Instance.StationFilePath;
                if (openFileDialog.ShowDialog()== true)
                {
                    StationManager.Instance.ImportStation(openFileDialog.FileName);
                }
            }, isShowMessage: true);
        }

        private void StationExportMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {

            }, isShowMessage: true);
        }
    }
}
