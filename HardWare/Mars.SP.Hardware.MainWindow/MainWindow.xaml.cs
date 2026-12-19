using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardWare.Camera;
using Mars.SP.HardWare.ModbusDevice;
using Mars.SP.HardWare.MotionCard.InovanceCard;
using Mars.SP.HardWare.PointMeasureLaser;
using Mars.SP.HardWare.SecsDevice;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Hardware.MainWindow
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<CreateObjData> CreateObjDatas = new ObservableCollection<CreateObjData>();
        public MainWindow()
        {
            IniHardWare();
            InitializeComponent();
            this.DataContext = this;
            this.Closing += MainWindow_Closing; ;
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DevicesManager.Instance.DeviceClose();
        }

        public ObservableCollection<IDevice> DeviceCollection { get; set; } = new ObservableCollection<IDevice>();
        private void IniHardWare()
        {
            DevicesManager.Instance.GetDevicesByDll();
            DevicesManager.Instance.Load();
            //DevicesManager.Instance.AddDevice(new HikCamera());
            //DevicesManager.Instance.Save();

            //DevicesManager.Instance.AddDevice(new NModbusTCPMasterDevice());
            //DevicesManager.Instance.Save();

            //DevicesManager.Instance.AddDevice(new Secs4NetHSMS());
            //DevicesManager.Instance.Save();

            foreach (var item in DevicesManager.Instance.Devices)
            {
                DeviceCollection.Add(item);
            }

            CreateObjDatas.Clear();


            List<IDevice> cameraCaliblist = new List<IDevice>();
            foreach (var item in DevicesManager.Instance.DeviceNameAndTypeDic)
            {
                IDevice device = (IDevice)Activator.CreateInstance(item.Value, new object[] { DevicesManager.Instance });
                cameraCaliblist.Add(device);
            }

            foreach (var item in cameraCaliblist)
            {
                string AssemblyName = item.GetType().Assembly.FullName;
                CreateObjDatas.Add(new CreateObjData()
                {
                    DisplayName = item.DisplayName,
                    AssemblyName = item.GetType().Assembly.GetName().Name,
                    TypeName = item.GetType().FullName
                });
            }
        }

        public IDevice CurrentDevice;
        public void RefreshDeviceList()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                DeviceCollection.Clear();
                foreach (var item in DevicesManager.Instance.Devices)
                {
                    DeviceCollection.Add(item);
                }
            });
        }

        private void ConfigBtn_Click(object sender, RoutedEventArgs e)
        {
            ButtonBase button = sender as ButtonBase;
            if (button != null)
            {
                IDevice a = button.DataContext as IDevice;
                if (a != null && a.ParmConfigControl != null)
                {
                    CurrentDevice = a;
                    // 假设 MainWindow.xaml 里有一个名为 ContentHost 的 ContentControl
                    this.ContentControl.Content = a.ParmConfigControl;
                    // 可选：初始化参数界面
                    a.ParmConfigControl.LoadConfig();
                }
            }
        }

        private void DemoBtn_Click(object sender, RoutedEventArgs e)
        {
            ButtonBase button = sender as ButtonBase;
            if (button != null)
            {
                IDevice a = button.DataContext as IDevice;
                if (a != null)
                {
                    CurrentDevice = a;
                    //WaitWindow waitWindow = new WaitWindow("加载中...");
                    //waitWindow.Show();
                    //await waitWindow.Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Render);

                    this.ContentControl.Content = a.DemoControl;
                    //a.DemoControl.Loaded += (s, e1) =>
                    //{
                    //    waitWindow.Close();
                    //};
                }
            }
        }

        private void AddDeviceMenuItem_Click(object sender, RoutedEventArgs e)
        {
            CreateObjAndConfigWindow createObjAndConfigWindow = new CreateObjAndConfigWindow();
            createObjAndConfigWindow.IsBrowsableShow = true;
            createObjAndConfigWindow.DataSource = this.CreateObjDatas;
            createObjAndConfigWindow.Title = "添加设备";
            createObjAndConfigWindow.CreateObjEventHandler += CreateObjAndConfigWindow_CreateObjEventHandler;
            bool? dialogResult = createObjAndConfigWindow.ShowDialog();

            if (dialogResult == true)
            {
                IDevice device = createObjAndConfigWindow.Objs?[0] as IDevice;
                if (device != null)
                {
                    device.Create();
                    DevicesManager.Instance.AddDevice(device);
                } 
            }

            RefreshDeviceList();
        }

        private object CreateObjAndConfigWindow_CreateObjEventHandler(object arg)
        {
            if (arg is CreateObjData objData)
            {
                Type type = ReflectHelper.GetTypeByName(objData.TypeName);
                var device = (IDevice)Activator.CreateInstance(type, new object[] { DevicesManager.Instance });
                return device;
            }

            return null;
        }

        private void DeleteDeviceMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentDevice != null)
            {
                if (MessageBoxHelper.ShowYesNo($"是否删除“{this.CurrentDevice.DisplayName}”？"))
                {
                    DevicesManager.Instance.RemoveDevice(CurrentDevice);
                    RefreshDeviceList();
                }
            }
            else
            {
                MessageBox.Show("请选中硬件！");
            }
         
        }

        private void DeviceConfigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentDevice != null)
            {
                MWindow mWindow = new MWindow();
                mWindow.Title = "参数配置";
                mWindow.Height = 700;
                mWindow.Width = 500;
                MyPropertyGrid myPropertyGrid = new MyPropertyGrid();
                myPropertyGrid.IsBrowsableShow = true;
                myPropertyGrid.SelectedObject = this.CurrentDevice;
                mWindow.Content = myPropertyGrid;
                mWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("请选中硬件！");
            }
        }
    }

    public static class Loading
    {
        public static  void Show(string message) =>
             new WaitWindow(message).Show();

        public static void Close() =>
            Application.Current.Windows.OfType<WaitWindow>().FirstOrDefault()?.Close();
    }
}
