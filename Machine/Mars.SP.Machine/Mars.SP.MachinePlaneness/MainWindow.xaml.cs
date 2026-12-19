using Mars.SP.HardWare;
using Mars.SP.Machine;
using System;
using System.Collections.Generic;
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

namespace Mars.SP.MachinePlaneness
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DevicesManager.Instance.GetDevicesByDll();
            DevicesManager.Instance.Load();
            DevicesManager.Instance.Initialize();
            RecipeManager.Instance.Load();
            RecipeManager.Instance.LoadCurrentRecipe();

           

            StationBase stationBase = StationManager.Instance.GetStationByName("PlanenessStation") as StationBase;
            PlanenessInspectionModule planenessInspectionModule = stationBase.Modules.FirstOrDefault(m => m.Name == "PlanenessInspectionModule") as PlanenessInspectionModule;
            planenessInspectionModule.PrepareMeasere();
            this.Content = planenessInspectionModule.DemoUIBase;
        }
    }
}
