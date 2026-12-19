using Mars.SP.Common;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public abstract class DeviceBase : MLog, IDevice
    {
        #region feild& property

        private string _moduleName;
        public string ModuleName
        {
            get { return _moduleName; }
            set { UpdateProperty(ref _moduleName, value); }
        }

        private string _brandName;
        public string BrandName => _brandName;

        private string _errInfo = string.Empty;
        public string ErrInfo { get => _errInfo; set => _errInfo = value; }
        public virtual Type TypeofDevice => this.GetType();
        public abstract EDeviceType DeviceType { get; }
        [XmlIgnore]
        public abstract IDeviceParam DeviceParam { get; set; }

        private EDeviceState _deviceState;
        public virtual EDeviceState DeviceState
        {
            get { return this._deviceState; }
            set { UpdateProperty(ref this._deviceState, value); }
        }
        [XmlIgnore]
        public abstract ConfigUIBase ParmConfigControl { get; }
        [XmlIgnore]
        public abstract DemoUIBase DemoControl { get; }
        [XmlIgnore]
        public virtual List<List<IDeviceComponent>> DeviceComponents { get; set; } = new List<List<IDeviceComponent>>();
        [XmlIgnore]
        public abstract Bitmap Icon { get; }
        [XmlIgnore]
        public DevicesManager Parent { get; set; }
        public bool IsSelected { get; set; }
        public List<string> ErrInfoList { get; set; }

        #endregion
        public virtual bool Create()
        {
            return true;
        }
        public abstract bool Initialize();
        public virtual bool Close()
        {
            this.DeviceState = EDeviceState.Closed;
            return true;
        }

        public virtual bool SetDefultParam(IDeviceParam defultParm)
        {
            return true;
        }

        public virtual bool SetParam(IDeviceParam parm)
        {
            return true;
        }

        public virtual bool SetParam(string parm)
        {
            return true;
        }

        public virtual bool Stop()
        {
            this.DeviceState = EDeviceState.Stop;
            return true;
        }

        public virtual bool Reset()
        {
            /*if (this.DeviceState == EDeviceState.Stop) */this.DeviceState = EDeviceState.Initialized;
            return true;
        }

        public virtual bool Pause()
        {
            this.DeviceState = EDeviceState.Pause;
            return true;
        }

        public virtual bool Resume()
        {
           /* if (this.DeviceState == EDeviceState.Pause) */this.DeviceState = EDeviceState.Initialized;
            return true;
        }


        #region Read&Write
        public virtual bool Load(XmlNode note)
        {
            bool rtn = true;
            try
            {
                if (note != null)
                {
                    if (note.Attributes["ID"] != null) this._id = note.Attributes["ID"].Value;
                    if (note.Attributes["Name"] != null) this._name = note.Attributes["Name"].Value;
                    if (note.Attributes["BrandName"] != null) this._brandName = note.Attributes["BrandName"].Value;
                    if (note.Attributes["DisplayName"] != null) this.DisplayName = note.Attributes["DisplayName"].Value;
                    this.DeviceComponents.Clear();

                    XmlNode nodeDeviceComponentsCollection = note.SelectSingleNode("DeviceComponentsCollection");
                    if (nodeDeviceComponentsCollection != null)
                    {
                        XmlNodeList xmlListDeviceComponents = nodeDeviceComponentsCollection.SelectNodes("DeviceComponents");
                        if (xmlListDeviceComponents != null)
                        {
                            foreach (XmlNode xmlNodeDeviceComponents in xmlListDeviceComponents)
                            {
                                XmlNodeList xmlListDeviceComponent = xmlNodeDeviceComponents.SelectNodes("DeviceComponent");
                                List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
                                foreach (XmlNode xmlnodeDeviceComponent in xmlListDeviceComponent)
                                {
                                    XmlNode node = xmlnodeDeviceComponent.Attributes["Type"];
                                    if (DevicesManager.Instance.DeviceComponenteNameAndTypeDic.ContainsKey(node.Value))
                                    {
                                        IDeviceComponent deviceComponent = (IDeviceComponent)Activator.CreateInstance(DevicesManager.Instance.DeviceComponenteNameAndTypeDic[node.Value], new object[] { this });
                                        deviceComponent.Read(xmlnodeDeviceComponent);
                                        deviceComponents.Add(deviceComponent);
                                    }
                                }

                                this.DeviceComponents.Add(deviceComponents);
                            }
                        }
                    }

                    XmlNode nodeParam = note.SelectSingleNode("Param");
                    if (nodeParam != null)
                    {
                        this.DeviceParam?.Read(nodeParam);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                rtn = false;
            }

            return rtn;
        }
        public virtual bool Save(XmlTextWriter writer)
        {

            bool rtn = true;
            try
            {
                writer.WriteAttributeString("ID", this._id);
                writer.WriteAttributeString("Name", this._name);
                writer.WriteAttributeString("BrandName", this._brandName);
                writer.WriteAttributeString("TypeofDevice", this.GetType().ToString());
                writer.WriteAttributeString("DisplayName", this.DisplayName);
                writer.WriteStartElement("Param");
                this.DeviceParam.Write(writer);
                writer.WriteEndElement();
                writer.WriteStartElement("DeviceComponentsCollection");
                this.DeviceComponents.ForEach(d =>
                {
                    writer.WriteStartElement("DeviceComponents");
                    d.ForEach(item =>
                    {
                        writer.WriteStartElement("DeviceComponent");
                        writer.WriteAttributeString("Type", item.GetType().ToString());
                        item.Write(writer);
                        writer.WriteEndElement();
                    });
                    writer.WriteEndElement();
                });
                writer.WriteEndElement();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                rtn = false;
            }

            return rtn;
        }

   
        #endregion
    }
}
