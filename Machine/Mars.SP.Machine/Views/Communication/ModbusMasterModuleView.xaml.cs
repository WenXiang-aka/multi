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
    /// ModbusMasterModuleView.xaml 的交互逻辑
    /// </summary>
    public partial class ModbusMasterModuleView 
    {
        public ModbusMasterModuleView()
        {
            InitializeComponent();
        }

        private ModbusMasterModule _modbusMaster;
        public ModbusMasterModuleView(ModbusMasterModule  modbusMaster) : this()
        {
            Module = modbusMaster;
            this._modbusMaster = modbusMaster;
        }

        public static readonly DependencyProperty FeederModuleProperty = DependencyProperty.Register("Module",
             typeof(ModbusMasterModule), typeof(ModbusMasterModuleView), new PropertyMetadata());

        public ModbusMasterModule Module
        {
            get => (ModbusMasterModule)GetValue(FeederModuleProperty);
            set => SetValue(FeederModuleProperty, value);
        }
    }
}
