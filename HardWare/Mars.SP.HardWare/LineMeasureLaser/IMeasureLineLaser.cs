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
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Xml;
using System.Xml.Linq;

namespace Mars.SP.HardWare
{
    public interface ILineMeasureLaser
    {
        bool GetSingleData(out double[] value);
        bool GetMultiData(int scanNum, List<double[]> values);

        bool SetMeasureMode(ELineLaserSnapType snapType);
        bool SetTrggerSource(ELineLaserTriggerSource triggerSource);
        //bool SetMeasureModeSource(int chanel, ETriggerSource triggerSource);
        bool StartMeasure();
        bool StopMeasure();
        bool ClearData(int chanel);
        bool SetProgramNo(int programNo);
        bool GetProgramNo(ref int programNo);

        event Action<Object, float[], PointCloudHead> LineLaserDataCallBackEvent;
    }

    public class LineMeasureLaserParam : NotifyPropertyChanged, IDeviceParam
    {
        private LineMeasureLaserBase _measureLineLaserBase;
        public LineMeasureLaserParam(LineMeasureLaserBase measureLineLaserBase)
        {
            this._measureLineLaserBase = measureLineLaserBase;
        }

        private string _name;
        /// <summary>
        /// 线激光参数定义名
        /// </summary>
        [Category("线激光参数")]
        [DisplayName("名称")]
        [PropertyOrder(0)]
        public string UserDefinedName
        {
            get { return _name; }
            set
            {
                UpdateProperty(ref _name, value);
                this._measureLineLaserBase.Name = this._name;
            }
        }

        private string _displayName;
        /// <summary>
        /// 线激光参数定义名
        /// </summary>
        [Category("线激光参数")]
        [DisplayName("显示名称（中文）")]
        [PropertyOrder(0)]
        public string DisplayName
        {
            get { return _displayName; }
            set
            {
                UpdateProperty(ref _displayName, value);
            }
        }

        private string _ip;
        /// <summary>
        /// 线激光参数IP
        /// </summary>
        [Category("线激光参数")]
        [DisplayName("线激光IP")]
        [PropertyOrder(1)]

        public string Ip
        {
            get { return _ip; }
            set { UpdateProperty(ref _ip, value); }
        }

        private string _moduleName;
        [Category("线激光参数")]
        [DisplayName("模块名称")]
        [PropertyOrder(2)]
        public string ModuleName
        {
            get { return this._moduleName; }
            set
            {
                this._moduleName = value;
                this._measureLineLaserBase.ModuleName = this._moduleName;
            }
        }

        [Category("线激光参数")]
        [DisplayName("触发方式")]
        [PropertyOrder(3)]
        public ELineLaserTriggerSource TriggerSource { get; set; } = ELineLaserTriggerSource.Software;

        private ELineLaserCallBackType _callBackType;
        [Category("线激光参数")]
        [DisplayName("回调方式")]
        [PropertyOrder(3)]
        public ELineLaserCallBackType CallBackType
        {
            get { return _callBackType; }
            set { UpdateProperty(ref _callBackType, value); }
        }

        [ReadOnly(true)]
        [Category("线激光参数")]
        [DisplayName("轮廓宽度")]
        [PropertyOrder(4)]
        public int ProfileDataWidth { get; set; }
        [Category("线激光参数")]
        [DisplayName("轮廓X间距")]
        [PropertyOrder(5)]
        [NumberRange(0, 100, 0.001, 3)]
        public double ProfileData_XPitch { get; set; } = 0.012;

        [Category("线激光参数")]
        [DisplayName("轮廓Y间距(触发间距)")]
        [PropertyOrder(6)]
        [NumberRange(0,100,0.001,3)]
        public double ProfileData_YPitch
        {
            get;
            set;
        } = 0.005;


        private int _scanNum = 10000;
        [Category("线激光参数")]
        [DisplayName("扫描行数")]
        [PropertyOrder(7)]
        public int ScanNum 
        { 
            get { return _scanNum; }
            set { UpdateProperty(ref _scanNum, value); }
        }

        private int _calBackNum = 100;
        [Category("线激光参数")]
        [DisplayName("回调行数")]
        [PropertyOrder(8)]
        public int CalBackNum
        {
            get { return _calBackNum; }
            set { UpdateProperty(ref _calBackNum, value); }
        }
        public int Chanel { get; set; }
        public bool Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
                if (xmlNode.Attributes["DisplayName"] != null) this.DisplayName = xmlNode.Attributes["DisplayName"].Value;
                if (xmlNode.Attributes["UserDefinedName"] != null) this.UserDefinedName = xmlNode.Attributes["UserDefinedName"].Value;
                if (xmlNode.Attributes["Ip"] != null) this.Ip = xmlNode.Attributes["Ip"].Value;
                if (xmlNode.Attributes["Chanel"] != null) this.Chanel = int.TryParse(xmlNode.Attributes["Chanel"].Value, out int value) ? value : 0;
                if (xmlNode.Attributes["TriggerSource"] != null) this.TriggerSource = Enum.TryParse(xmlNode.Attributes["TriggerSource"].Value, out ELineLaserTriggerSource value) ? value : 0;
                if (xmlNode.Attributes["CallBackType"] != null) this.CallBackType = Enum.TryParse(xmlNode.Attributes["CallBackType"].Value, out ELineLaserCallBackType value) ? value : 0;
                if (xmlNode.Attributes["ProfileData_YPitch"] != null) this.ProfileData_YPitch = double.TryParse(xmlNode.Attributes["ProfileData_YPitch"].Value, out double value) ? value : 1;
                if (xmlNode.Attributes["ScanNum"] != null) this.ScanNum = int.TryParse(xmlNode.Attributes["ScanNum"].Value, out int value) ? value : 8000;
                if (xmlNode.Attributes["CalBackNum"] != null) this.CalBackNum = int.TryParse(xmlNode.Attributes["CalBackNum"].Value, out int value) ? value : 100;
            }
            return true;
        }

        public bool Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("DisplayName", this.DisplayName);
                writer.WriteAttributeString("UserDefinedName", this.UserDefinedName);
                writer.WriteAttributeString("Ip", this.Ip);
                writer.WriteAttributeString("Chanel", this.Chanel.ToString());
                writer.WriteAttributeString("TriggerSource", this.TriggerSource.ToString());
                writer.WriteAttributeString("CallBackType", this.CallBackType.ToString());
                writer.WriteAttributeString("ProfileData_YPitch", this.ProfileData_YPitch.ToString());
                writer.WriteAttributeString("ScanNum", this.ScanNum.ToString());
                writer.WriteAttributeString("CalBackNum", this.CalBackNum.ToString());
            }
            return true;
        }
    }

    public enum ELineLaserSnapType
    {
        Continuous,
        Single
    }

    public enum ELineLaserTriggerSource
    {
        [Description("软触发")]
        Software,
        [Description("硬触发")]
        Hardware,
    }

    public enum ELineLaserCallBackType
    {
        OneTime,
        Sync,
        InfiniteLoop
    }
}
