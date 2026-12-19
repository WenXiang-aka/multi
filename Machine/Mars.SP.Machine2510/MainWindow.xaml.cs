using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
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

namespace Mars.SP.Machine2510
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow
    {
        private MainView _mainView;
        private DebugView _debugView;

        private MUserControl _currentView;
        public MUserControl CurrentView
        {
            get { return _currentView; }
            set
            {
                UpdateProperty(ref _currentView, value);
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += MainWindow_Loaded;
            DevicesManager.Instance.DevicesLoaded += Instance_DevicesLoaded;
        }
        private void Instance_DevicesLoaded()
        {
            this.Dispatcher.Invoke(() =>
            {
                this.DeviceBasesCollection.Clear();
                DevicesManager.Instance.Devices.ForEach(device => { DeviceBasesCollection.Add((DeviceBase)device); });
            });
        }

        public ObservableCollection<DeviceBase> DeviceBasesCollection { get; set; } = new ObservableCollection<DeviceBase>();

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.Closing += MainWindow_Closing;
            this._mainView = new MainView(); 
            this.CurrentView = this._mainView;
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!MessageBoxHelper.ShowYesNo("是否退出软件！"))
            {
                e.Cancel = true;
            }
        }

        private void HomeView_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (this._mainView == null) this._mainView = new MainView(); ;
            if (this.CurrentView != this._mainView) this.CurrentView = this._mainView;
        }

        private void DebugView_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (this._debugView == null) this._debugView = new DebugView();
            if (this.CurrentView != this._debugView) this.CurrentView = this._debugView;
        }

        private void HistoricalDataView_Btn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ChangeAuthor_Click(object sender, RoutedEventArgs e)
        {

        }
    }

}
