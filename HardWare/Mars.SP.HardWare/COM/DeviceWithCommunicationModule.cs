using MvCameraControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Odbc;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public abstract class DeviceWithCommunicationModule : DeviceBase
    {
        public CommonCommunicationDeviceBase CommonCommunicationDevice { get; set; }

        public List<CommonCommunicationDeviceBase> CommonCommunicationDeviceList { get; set; } = new List<CommonCommunicationDeviceBase>();

        [DisplayName("通讯类型)")]
        [Browsable(true)]
        public EDeviceCommunicationModuleType EDeviceCommunicationModuleType { get; set; }
        [Browsable(true)]
        public bool IsCommunicationDeviceList { get; set; } = false;

        public override bool Save(XmlTextWriter writer)
        {
            bool rtn = false;
            rtn = base.Save(writer);
            writer.WriteStartElement("DeviceWithCommunicationModuleParam");
            writer.WriteAttributeString("EDeviceCommunicationModuleType", this.EDeviceCommunicationModuleType.ToString());
            writer.WriteAttributeString("IsCommunicationDeviceList", this.IsCommunicationDeviceList.ToString());
            writer.WriteEndElement();

            writer.WriteStartElement("CommonCommunicationDevice");
            rtn &= this.CommonCommunicationDevice.Save(writer);
            writer.WriteEndElement();

            return rtn;
        }

        public override bool Load(XmlNode note)
        {
            bool rtn = false;
            rtn = base.Load(note);
            XmlNode nodeDeviceWithCommunicationModuleParam = note.SelectSingleNode("DeviceWithCommunicationModuleParam");
            if (nodeDeviceWithCommunicationModuleParam != null)
            {
                if (nodeDeviceWithCommunicationModuleParam.Attributes["EDeviceCommunicationModuleType"] != null) this.EDeviceCommunicationModuleType = Enum.TryParse(nodeDeviceWithCommunicationModuleParam.Attributes["EDeviceCommunicationModuleType"].Value, out EDeviceCommunicationModuleType value) ? value : EDeviceCommunicationModuleType.ModbusRTU;
                if (nodeDeviceWithCommunicationModuleParam.Attributes["IsCommunicationDeviceList"] != null) this.IsCommunicationDeviceList = bool.TryParse(nodeDeviceWithCommunicationModuleParam.Attributes["IsCommunicationDeviceList"].Value, out bool value) ? value : false;
            }
            XmlNode nodeDeviceComponentsCollection = note.SelectSingleNode("CommonCommunicationDevice");
            if (nodeDeviceComponentsCollection != null)
            {
                XmlNode node = nodeDeviceComponentsCollection.Attributes["TypeofDevice"];
                if (node != null)
                {
                    var dic = DevicesManager.Instance.DeviceNameAndTypeDic;
                    if (dic.ContainsKey(node.Value))
                    {
                        this.CommonCommunicationDevice = (CommonCommunicationDeviceBase)Activator.CreateInstance(dic[node.Value], new object[] { DevicesManager.Instance });
                        this.CommonCommunicationDevice.Load(nodeDeviceComponentsCollection);
                    }
                }
            }

            return rtn;
        }

    }

    public class DeviceWithCommunicationParam : DeviceParamBase
    {
        public DeviceWithCommunicationParam() { }
        public DeviceWithCommunicationParam(DeviceWithCommunicationModule deviceWithCommunicationModule)
        {
            this._deviceWithCommunication = deviceWithCommunicationModule;
            if (_deviceWithCommunication != null)
            {
                this.CommunicationParam = _deviceWithCommunication.CommonCommunicationDevice?.DeviceParam as ConmonCommunicationParam;
            }
        }

        private DeviceWithCommunicationModule _deviceWithCommunication;


        [Browsable(false)]
        [XmlIgnore]
        public ConmonCommunicationParam CommunicationParam { get; set; }

    }

    public enum EDeviceCommunicationModuleType
    {
        ModbusRTU,
        ModbusTCP,
        Com,
        TCP
    }
}
