using Mars.SP.HardWare;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// ServoGripperCardConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class ServoGripperCardConfigView 
    {
        public ServoGripperCardConfigView()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        public ServoGripperCardConfigView(ServoGripperCardBase servoGripperCardBase) : this()
        {
            this.ServoGripperCardBase = servoGripperCardBase;
         
            this.RefershUI();
        }

        private ServoGripperCardBase _servoGripperCardBase;
        public ServoGripperCardBase ServoGripperCardBase
        {
            get => this._servoGripperCardBase;
            set => UpdateProperty(ref this._servoGripperCardBase, value);
        }

        public ObservableCollection<AxisConfigForUser> AxisConfigForUserCollection { get; set; } = new ObservableCollection<AxisConfigForUser>();
        public ObservableCollection<AxisCongigForGoHome> AxisCongigForGoHomeCollection { get; set; } = new ObservableCollection<AxisCongigForGoHome>();

        private void VisualIniBtn_Click(object sender, RoutedEventArgs e)
        {
            List<string> lAxis = new List<string>() { "夹爪1", "夹爪2" };

            this.ServoGripperCardBase.VirtualInitialize(lAxis);
            this.RefershUI();
           
        }

        private void RefershUI()
        {
            this.CommonConfig.SetDevice(this.ServoGripperCardBase);
            this.CommonConfig.IsShowSaveBtn = false;
            this.CommonConfig.RefreshView();
            this.CommuicationConfig.SetDevice(this.ServoGripperCardBase.CommonCommunicationDevice);
            this.CommuicationConfig.RefreshView();
            if (this.ServoGripperCardBase?.DeviceComponents != null && this.ServoGripperCardBase?.DeviceComponents.Count > 0)
            {

                this.AxisConfigForUserCollection.Clear();
                this.AxisCongigForGoHomeCollection.Clear();
                foreach (IAxis axis in this.ServoGripperCardBase.DeviceComponents[0])
                {
                    this.AxisConfigForUserCollection.Add(axis.AxisParam.AxisCongigForUser);
                    this.AxisCongigForGoHomeCollection.Add(axis.AxisParam.AxisCongigForGoHome);
                }

                this.AxesConfigView.IniUI();
            }
        
        }

    }
}
