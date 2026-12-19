using Mars.SP.Common;
using Mars.SP.MControl.WPFControlLibrary;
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

namespace Mars.SP.Machine
{
    /// <summary>
    /// MachineParamModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MachineParamModuleDemoView
    {
        public MachineParamModuleDemoView()
        {
            StationsParamManager.Instance.ReadParam();
            InitializeComponent();
            this.Loaded += MachineParamModuleDemoView_Loaded;
        }

        private void MachineParamModuleDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            StationsParamManager.Instance.RefershStationParamsItemByAuthorEvent += Instance_RefershStationParamsItemByAuthorEvent;
        }

        private void Instance_RefershStationParamsItemByAuthorEvent()
        {
            this.Module.GetStationParamsItemByAuthor();
        }

        public MachineParamModuleDemoView(MachineParamModule module) : this()
        {
            this.Module = module;
            this._module = module;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
           typeof(MachineParamModule), typeof(MachineParamModuleDemoView), new PropertyMetadata());

        public MachineParamModule Module
        {
            get => (MachineParamModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }

        private MachineParamModule _module;

        private void StationParamManageBtn_Click(object sender, RoutedEventArgs e)
        {
            MWindow mWindow = new MWindow() { Width = 1200, Height = 800 };
            MachineParamManagerView machineParamManagerView = new MachineParamManagerView();
            mWindow.Title = "角色参数管理";
            mWindow.Content = machineParamManagerView;
            mWindow.Show();
        }

       
        
    }
}
