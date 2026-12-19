/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IMeasurePointLaser
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/21 19:26:29
 * 更新时间 :  2025/7/21 19:26:29
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;
using System.Windows.Media.Animation;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public interface IPointMeasureLaser
    {
        bool GetSingleData(int chanel,out double value);
        bool GetMultiData(List<int> chanels, out List<double> values);

        bool SetMeasureMode(int chanel, ELaserSnapType snapType);
        bool SetTrggerSource(int chanel, ETriggerSource triggerSource);
        //bool SetMeasureModeSource(int chanel, ETriggerSource triggerSource);
        bool StartMeasure();
        bool StopMeasure();
        bool ClearData(int chanel);
        bool SetProgramNo(int programNo);
        bool GetProgramNo(ref int programNo);

        event Action<Object, double> PointLaserDataCallBackEvent;
    }

    public class PointMeasureLaserParam : DeviceWithCommunicationParam
    {
        private PointMeasureLaserBase _measurePointLaserBase;
        public PointMeasureLaserParam() { }
        public PointMeasureLaserParam(PointMeasureLaserBase  measurePointLaserBase)
        {
            this._measurePointLaserBase = measurePointLaserBase;
        }

        //private string _name;
        ///// <summary>
        ///// 点激光参数定义名
        ///// </summary>
        //[Category("点激光参数")]
        //[DisplayName("名称")]
        //[PropertyOrder(0)]
        //public string UserDefinedName
        //{
        //    get { return _name; }
        //    set
        //    {
        //        UpdateProperty(ref _name, value);
        //        this._measurePointLaserBase.Name = this._name;
        //    }
        //}

        //private string _displayName;
        ///// <summary>
        ///// 点激光参数定义名
        ///// </summary>
        //[Category("点激光参数")]
        //[DisplayName("显示名称（中文）")]
        //[PropertyOrder(0)]
        //public string DisplayName
        //{
        //    get { return _displayName; }
        //    set
        //    {
        //        UpdateProperty(ref _displayName, value);
        //    }
        //}

        private string _ip;
        /// <summary>
        /// 点激光参数IP
        /// </summary>
        [Category("点激光参数")]
        [DisplayName("点激光IP")]
        [PropertyOrder(1)]

        public string Ip
        {
            get { return _ip; }
            set { UpdateProperty(ref _ip, value); }
        }

        //private string _moduleName;
        //[Category("点激光参数")]
        //[DisplayName("模块名称")]
        //[PropertyOrder(2)]
        //public string ModuleName
        //{
        //    get { return this._moduleName; }
        //    set
        //    {
        //        this._moduleName = value;
        //        this._measurePointLaserBase.ModuleName = this._moduleName;
        //    }
        //}

        [Category("点激光参数")]
        [DisplayName("最大值")]
        [PropertyOrder(2)]
        public double MaxValue { get; set; } = 100;

        [Category("点激光参数")]
        [DisplayName("最小值")]
        [PropertyOrder(2)]
        public double MinValue { get; set; } = 100;

        public int Chanel { get; set; }
        //public bool Read(XmlNode xmlNode)
        //{
        //    if (xmlNode != null)
        //    {
        //        if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
        //        if (xmlNode.Attributes["DisplayName"] != null) this.DisplayName = xmlNode.Attributes["DisplayName"].Value;
        //        if (xmlNode.Attributes["UserDefinedName"] != null) this.UserDefinedName = xmlNode.Attributes["UserDefinedName"].Value;
        //        if (xmlNode.Attributes["Ip"] != null) this.Ip = xmlNode.Attributes["Ip"].Value;
        //        if (xmlNode.Attributes["Chanel"] != null) this.Chanel = int.TryParse(xmlNode.Attributes["Chanel"].Value, out int value) ? value : 0;
        //        if (xmlNode.Attributes["MaxValue"] != null) this.MaxValue = double.TryParse(xmlNode.Attributes["MaxValue"].Value, out double value) ? value : 0;
        //        if (xmlNode.Attributes["MinValue"] != null) this.MinValue = double.TryParse(xmlNode.Attributes["MinValue"].Value, out double value) ? value : 0;
        //    }
        //    return true;
        //}

        //public bool Write(XmlTextWriter writer)
        //{
        //    if (writer != null)
        //    {
        //        writer.WriteAttributeString("ModuleName", this.ModuleName);
        //        writer.WriteAttributeString("DisplayName", this.DisplayName);
        //        writer.WriteAttributeString("UserDefinedName", this.UserDefinedName);
        //        writer.WriteAttributeString("Ip", this.Ip);
        //        writer.WriteAttributeString("MaxValue", this.MaxValue.ToString());
        //        writer.WriteAttributeString("MinValue", this.MinValue.ToString());
        //    }
        //    return true;
        //}
    }
    public  enum ELaserSnapType
    {
        Continuous,
        Single
    }

    public enum ETriggerSource
    {
        Software,
        Line0,
        Line1,
        Line2,
    }
}
