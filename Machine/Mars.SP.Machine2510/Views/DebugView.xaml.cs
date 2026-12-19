using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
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

namespace Mars.SP.Machine2510
{
    /// <summary>
    /// DebugView.xaml 的交互逻辑
    /// </summary>
    public partial class DebugView
    {
        public ObservableCollection<IStation> Stations { get; set; } = new ObservableCollection<IStation>();

        private MUserControl mUserControl;
        public MUserControl MUserControl
        {
            get { return mUserControl; }
            set { UpdateProperty(ref mUserControl, value); }
        }

        private IStation _mStation;
        public IStation Station
        {
            get { return _mStation; }
            set
            {
                UpdateProperty(ref _mStation, value);
                if (value != null)
                {
                    this.MUserControl = value.DemoUIBase;
                }
            }
        }

        public DebugView()
        {
            InitializeComponent();
            this.DataContext = this;
            StationManager.Instance.StationList.ForEach(station => {this.Stations.Add(station);});
        }

        public void Ini()
        {
            #region create
            //StationManager.Instance.StationList.ForEach(station => { Stations.Add(station); });
            //TrayModule trayModule = new TrayModule();
            //trayModule.Name = "ProductTray";
            //trayModule.DisplayName = "产品Tray盘信息";
            //trayModule.Create();
            //ModuleManager.Instance.Add(trayModule);
            #endregion
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            //ModuleManager.Instance.ModuleFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations2510\\Module\\");
            //StationManager.Instance.StationFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations2510\\Station\\");
            //MesStation mesStation = new MesStation();
            //mesStation.Name = "MesStation";
            //mesStation.DisplayName = "通讯站";
            //mesStation.Create();
            //StationManager.Instance.Add(mesStation);

            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                StationManager.Instance.Save();
            }, isShowMessage: true);
        }
    }
}
