using Mars.SP.HardWare;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// RobotArmConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class RobotArmConfigView 
    {
        public RobotArmConfigView()
        {
            InitializeComponent();
        }

        private MotionCardBase _motionCardBase;
        public MotionCardBase MotionCardBase
        {
            get => this._motionCardBase;
            set => UpdateProperty(ref this._motionCardBase, value);
        }

        public RobotArmConfigView(SixAxisRobotArmBase sixAxisRobotArmBase) : this()
        {
            this.MotionCardBase = sixAxisRobotArmBase;
            this.CommonConfig.SetDevice(sixAxisRobotArmBase);
        }
        private void VisualIniBtn_Click(object sender, RoutedEventArgs e)
        {
            List<string> strings = new List<string>() { "1", "2", "3", "4", "5", "6" };
            List<string> lAxis = new List<string>() { "X", "Y", "Z", "Rx", "Ry", "Rz" };

            this._motionCardBase.VirtualInitialize(lAxis, strings, strings, new List<string>(), new List<string>());
            this.ComponentsConfigView.IniUI();
        }
    }
}
