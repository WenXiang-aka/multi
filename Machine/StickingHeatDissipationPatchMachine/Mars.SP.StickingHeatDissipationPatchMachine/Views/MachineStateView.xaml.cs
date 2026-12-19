using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MControl.WPFUserControlLibrary;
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

namespace Mars.SP.StickingHeatDissipationPatchMachine
{
    /// <summary>
    /// MachineStateView.xaml 的交互逻辑
    /// </summary>
    public partial class MachineStateView
    {
        public MachineStateView()
        {
            InitializeComponent();
            RecipeManager.Instance.LoadCurrentRecipeEvent += Instance_LoadCurrentRecipeEvent; ;
            this.DataContext = this;
        }

        private void Instance_LoadCurrentRecipeEvent()
        {
            this.Dispatcher.Invoke(() =>
            {
                this.DeviceBasesCollection.Clear();
                DevicesManager.Instance.Devices.ForEach(device => { DeviceBasesCollection.Add((DeviceBase)device); });
                MachineInitializationModule = ModuleManager.Instance.MachineInitialization;
            });

        }

        public StickFilmMachineStationManager stationManager => StickFilmMachineStationManager.Instance;

        public RecipeManager RecipeManager => RecipeManager.Instance;
        public ObservableCollection<DeviceBase> DeviceBasesCollection { get; set; } = new ObservableCollection<DeviceBase>();

        private MachineInitializationModule _machineInitializationModule;
        public MachineInitializationModule MachineInitializationModule
        {
            get { return _machineInitializationModule; }
            set { UpdateProperty(ref _machineInitializationModule, value); }
        }

        public AuthorityManager AuthorityManager => AuthorityManager.Instance;
    }
}
