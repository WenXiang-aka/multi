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
    /// MHSMSModuleView.xaml 的交互逻辑
    /// </summary>
    public partial class MHSMSModuleView 
    {
        public MHSMSModuleView()
        {
            InitializeComponent();
        }


        private MHSMSModule _mHSMSModule;
        public MHSMSModuleView(MHSMSModule mHSMSModule) : this()
        {
            Module = mHSMSModule;
            this._mHSMSModule = mHSMSModule;
        }

        public static readonly DependencyProperty ModuleProperty = DependencyProperty.Register("Module",
             typeof(MHSMSModule), typeof(MHSMSModuleView), new PropertyMetadata());

        public MHSMSModule Module
        {
            get => (MHSMSModule)GetValue(ModuleProperty);
            set => SetValue(ModuleProperty, value);
        }
    }
}
