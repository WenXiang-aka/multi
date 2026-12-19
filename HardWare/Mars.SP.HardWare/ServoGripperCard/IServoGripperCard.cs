using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.WpfPropertyGrid;
using System.Windows.Media.Animation;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public interface IServoGripperCard
    {
        bool Connect();
        void Disconnect();
        bool ClearError(List<IServoGripper> servoGrippers);
        bool Enable(List<IServoGripper> servoGrippers, bool enable);
        bool Home(List<IServoGripper> servoGrippers);
        bool VirtualInitialize(List<String> gripperNames);
    }

    public class ServoGripperCardParam : DeviceParamBase
    {
        public ServoGripperCardParam()
        {
        }

        public ServoGripperCardParam(ServoGripperCardBase servoGripperCardBase)
        {
            RefreshParam(servoGripperCardBase);
        }

        public void RefreshParam(ServoGripperCardBase servoGripperCardBase)
        {
            this._servoGripperCardBase = servoGripperCardBase;
            if (servoGripperCardBase != null)
            {
                this.CommunicationParam = servoGripperCardBase.CommonCommunicationDevice?.DeviceParam as ConmonCommunicationParam;
                if (servoGripperCardBase.DeviceComponents != null && servoGripperCardBase.DeviceComponents.Count > 0)
                {
                    ServoGrippers.Clear();
                    this._servoGripperCardBase.DeviceComponents[0].ForEach(d => ServoGrippers.Add(d as ServoGripperBase));
                }
            }
        }

        [Browsable(false)]
        [XmlIgnore]

        public ConmonCommunicationParam  CommunicationParam { get; set; } 

        private ServoGripperCardBase _servoGripperCardBase;
        [DisplayName("夹爪个数")]
        public int GripperNo {  get; set; }
        [XmlIgnore]
        [Browsable(false)]
        public List<ServoGripperBase> ServoGrippers { get; set; } = new List<ServoGripperBase>();
    }
}
