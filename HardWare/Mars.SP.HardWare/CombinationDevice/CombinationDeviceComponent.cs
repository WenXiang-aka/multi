/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.CombinationDevice
 * 项目描述 :     
 * 类 名 称 :  CombinationDeviceComponent
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:51:18
 * 更新时间 :  2025/6/16 9:51:18
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mars.SP.HardWare
{
    public abstract class CombinationDeviceComponent : IDeviceComponent
    {
        #region Event
        #endregion

        #region Fields
        #endregion

        #region Properties
        #endregion

        #region Constructor
        #endregion

        #region  Methods
        #endregion

        [DisplayName("名称")]
        public virtual string Name { get; set; }

        [Browsable(false)]
        public virtual string ModuleName { get; set; }

        private string _id = Guid.NewGuid().ToString();

        [Browsable(false)]
        public string ID
        {
            set { _id = value; }
            get { return _id; }
        }

        [Browsable(false)]
        public Type DviceComponentType { get; }

        [Browsable(false)]
        public IDevice Parent { get; set; }

        [Browsable(false)]
        public List<IDevice> Devices { get; set; }

        [Browsable(false)]
        public List<IDeviceComponent> DeviceComponents { get; set; }

        [Browsable(false)]
        public EDeviceComponent EDeviceComponent { get; }

        [Browsable(false)]
        public abstract ECombinDeviceComponent ECombinDeviceComponent { get; }

        [Browsable(false)]
        public abstract DemoUIBase DemoControl { get; }

        [Browsable(false)]
        public abstract ConfigUIBase ConfigControl { get; }

        public virtual bool Read(XmlNode node)
        {
            bool rtn = false;
            if (node != null)
            {
                if (node.Attributes["ID"] != null) this.ID = node.Attributes["ID"].Value;
                else this.ID = Guid.NewGuid().ToString();
                if (node.Attributes["Name"] != null) this.Name = node.Attributes["Name"].Value;
                if (node.Attributes["ModuleName"] != null) this.ModuleName = node.Attributes["ModuleName"].Value;
            }

            return rtn;
        }
        public virtual bool Write(XmlTextWriter writer)
        {
            bool rtn = false;
            if (writer != null)
            {
                writer.WriteAttributeString("ID", this.ID);
                writer.WriteAttributeString("Name", this.Name);
                writer.WriteAttributeString("BrandName", this.ModuleName);
            }

            return rtn;
        }
    }

    public enum ECombinDeviceComponent
    {
        Cylinder = 0,
        TricolourLight = 1,
    }
}