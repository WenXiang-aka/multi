using Mars.SP.Core;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;
using System.Xml;

namespace Mars.SP.HardWare
{
    /// <summary>
    /// 接口
    /// </summary>
    public interface ICamera
    {
        /// <summary>
        /// 打开相机参数
        /// </summary>
        /// <param name="device">相机参数信息</param>
        /// <returns></returns>
        bool CameraOpen();

        bool CameraClose();

        bool CameraDispose();

        /// <summary>
        /// 相机参数开始采图
        /// </summary>
        /// <returns></returns>
        bool CameraStartGrab(bool isRegisterEvent = true);

        /// <summary>
        /// 相机参数停止采图
        /// </summary>
        /// <returns></returns>
        bool CameraStopGrab();

        bool Snapshot(out MImage image);

        bool SetSnapType(ECameraSnapType snapType);

        bool SetTriggerMode(bool isOn);

        bool SetTrigerSoure(ECameraTriggerSource triggerSource);

        bool ExTriggerSoftware();

        bool SetExposureTimeMode(ECameraExposureTimeMode eExposureTimeMode);
        bool GetExposureTimeMode(out ECameraExposureTimeMode eExposureTimeMode);

        /// <summary>
        /// 相机参数参数设置
        /// </summary>
        /// <param name="paraType"></param>
        /// <returns></returns>
        bool CameraParaSet(ECameraParaType paraType, float para);
        bool CameraParaRead(ECameraParaType paraType, out float para);

        /// <summary>
        /// 单个相机参数参数读取
        /// </summary>
        /// <param name="FrameRate">帧率</param>
        /// <param name="ExposureTime">曝光</param>
        /// <param name="Gain">增益</param>
        /// <param name="Gamma">伽马</param>
        /// <returns></returns>
        bool CameraParaRead(out float ExposureTime, out float Gain);

        /// <summary>
        /// 相机参数枚举参数设置
        /// </summary>
        /// <param name="strKey"></param>
        /// <param name="nValue"></param>
        /// <returns></returns>
        int CameraEnumParaSet(string strKey, uint nValue);

        /// <summary>
        /// 相机参数命令设置
        /// </summary>
        /// <param name="strKey"></param>
        /// <returns></returns>
        int CameraCommandValSet(string strKey);

        event Action<Object, MImage> ImageCallBackEvent;

    }


    /// <summary>
    /// 相机参数参数
    /// </summary>
    public class CameraParam : NotifyPropertyChanged, IDeviceParam
    {
        private CameraBase _cameraBase;

        public CameraParam()
        {
        }
        public CameraParam(CameraBase cameraBase)
        {
            this._cameraBase = cameraBase;
        }

        private string _name;
        /// <summary>
        /// 相机参数定义名
        /// </summary>
        [Category("相机参数")]
        [DisplayName("名称")]
        [PropertyOrder(0)]
        public string UserDefinedName
        {
            get { return _name; }
            set
            {
                _name = value;
                //this._cameraBase.Name = this._name;
            }
        }

        private string _displayName;
        /// <summary>
        /// 相机参数定义名
        /// </summary>
        [Category("相机参数")]
        [DisplayName("显示名称（中文）")]
        [PropertyOrder(0)]
        public string DisplayName
        {
            get { return _displayName; }
            set
            {
                _displayName = value;
               // this._cameraBase.DisplayName = this._displayName;
            }
        }

        /// <summary>
        /// 相机参数IP
        /// </summary>
        [Category("相机参数")]
        [DisplayName("相机IP")]
        [PropertyOrder(1)]

        public string Ip {  get; set; }


        private string _moduleName;
        [Category("相机参数")]
        [DisplayName("模块名称")]
        [PropertyOrder(2)]
        public string ModuleName
        {
            get { return this._moduleName; }
            set
            {
                this._moduleName = value;
                //this._cameraBase.ModuleName = this._moduleName;
            }
        }

        /// <summary>
        /// 序列号
        /// </summary>
        [PropertyOrder(3)]
        [Category("相机参数")]
        [DisplayName("序列号")]
        public string SerialNumber { get; set; } = "";

        /// <summary>
        /// 制造商
        /// </summary>
        [Category("相机参数")]
        [DisplayName("制造商"), ReadOnly(true)]
        [PropertyOrder(8)]

        public string ManufacturerName { get; set; } = "";
        /// <summary>
        /// 硬件版本
        /// </summary>

        [Category("相机参数")]
        [DisplayName("硬件版本"), ReadOnly(true)]
        [PropertyOrder(8)]
        public string DeviceVersion { get; set; } = "";
       

        [Category("相机参数")]
        [DisplayName("帧率"), ReadOnly(true)]
        [PropertyOrder(8)]
        public float FrameRate { get; set; } = 10;

        [Category("相机参数")]
        [DisplayName("曝光"), ReadOnly(true)]
        [PropertyOrder(8)]
        public float ExposureTime { get; set; } = 15000;

        [Category("相机参数")]
        [DisplayName("是否支持超小曝光")]
        [PropertyOrder(8)]
        public bool IsSupportUltraShortExposure { get; set; } = false;

        [Category("相机参数")]
        [PropertyOrder(8)]
        [DisplayName("增益"), ReadOnly(true)]
        public float Gain { get; set; } = 10;

        [Category("相机参数")]
        [PropertyOrder(8)]
        [DisplayName("伽马"), ReadOnly(true)]
        public float Gamma { get; set; }

        [Category("相机参数")]
        [DisplayName("图像宽度")]
        [PropertyOrder(8)]
        public int ImgWidth { get; set; } = 2448;//hrj0709

        [Category("相机参数")]
        [DisplayName("图像高度")]
        [PropertyOrder(8)]
        public int ImgHeigh {  get; set; } = 2048;


        [Category("相机参数")]
        [DisplayName("图像旋转角度")]
        [PropertyOrder(8)]
        public float ImgRotationAngle { get; set; } = 0;

        //private bool _isContinuousSnap = true;

        //public bool IsContinuousSnap
        //{
        //    get => _isContinuousSnap;
        //    set => UpdateProperty(ref _isContinuousSnap, value);
        //}

        //private bool _isSoftwareTrigger = false;
        //public bool IsSoftwareTrigger
        //{
        //    get => _isSoftwareTrigger;
        //    set => UpdateProperty(ref _isSoftwareTrigger, value);
        //}

        //private bool _isHardwareTrigger = false;
        //public bool IsHardwareTrigger
        //{
        //    get => _isHardwareTrigger;
        //    set => UpdateProperty(ref _isHardwareTrigger, value);
        //}

        public MImage CurImage;

        public bool Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("CameraBaseName", this._cameraBase.Name);
                writer.WriteAttributeString("CameraBaseDisplayName", this._cameraBase.DisplayName);
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("UserDefinedName", this.UserDefinedName);
                writer.WriteAttributeString("DisplayName", this.DisplayName);
                writer.WriteAttributeString("IP", this.Ip);
                writer.WriteAttributeString("ManufacturerName", this.ManufacturerName);
                writer.WriteAttributeString("DeviceVersion", this.DeviceVersion);
                writer.WriteAttributeString("SerialNumber", this.SerialNumber);
                writer.WriteAttributeString("FrameRate", this.FrameRate.ToString());
                writer.WriteAttributeString("IsSupportUltraShortExposure", this.IsSupportUltraShortExposure.ToString());
                writer.WriteAttributeString("Gain", this.Gain.ToString());
                writer.WriteAttributeString("Gamma", this.Gamma.ToString());
                writer.WriteAttributeString("ImgWidth", this.ImgWidth.ToString());
                writer.WriteAttributeString("ImgHeigh", this.ImgHeigh.ToString());
                writer.WriteAttributeString("ImgRotationAngle", this.ImgRotationAngle.ToString());
            }
            return true;
        }

        public bool Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["CameraBaseName"] != null) this._cameraBase.Name = xmlNode.Attributes["CameraBaseName"].Value;
                if (xmlNode.Attributes["CameraBaseDisplayName"] != null) this._cameraBase.DisplayName = xmlNode.Attributes["CameraBaseDisplayName"].Value;
                if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
                if (xmlNode.Attributes["UserDefinedName"] != null) this.UserDefinedName = xmlNode.Attributes["UserDefinedName"].Value;
                if (xmlNode.Attributes["DisplayName"] != null) this.DisplayName = xmlNode.Attributes["DisplayName"].Value;
                if (xmlNode.Attributes["IP"] != null) this.Ip = xmlNode.Attributes["IP"].Value;
                if (xmlNode.Attributes["ManufacturerName"] != null) this.ManufacturerName = xmlNode.Attributes["ManufacturerName"].Value;
                if (xmlNode.Attributes["DeviceVersion"] != null) this.DeviceVersion = xmlNode.Attributes["DeviceVersion"].Value;
                if (xmlNode.Attributes["SerialNumber"] != null) this.SerialNumber = xmlNode.Attributes["SerialNumber"].Value;
                if (xmlNode.Attributes["FrameRate"] != null) this.FrameRate = float.TryParse(xmlNode.Attributes["FrameRate"].Value, out float framrate) ? framrate : 0;
                if (xmlNode.Attributes["ExposureTime"] != null) this.ExposureTime = float.TryParse(xmlNode.Attributes["ExposureTime"].Value, out float exposureTime) ? exposureTime : 0;
                if (xmlNode.Attributes["IsSupportUltraShortExposure"] != null) this.IsSupportUltraShortExposure = bool.TryParse(xmlNode.Attributes["IsSupportUltraShortExposure"].Value, out bool isSupportUltraShortExposure) ? isSupportUltraShortExposure : false;
                if (xmlNode.Attributes["Gain"] != null) this.Gain = float.TryParse(xmlNode.Attributes["Gain"].Value, out float gain) ? gain : 0;
                if (xmlNode.Attributes["Gamma"] != null) this.Gamma = float.TryParse(xmlNode.Attributes["Gamma"].Value, out float gamma) ? gamma : 0;
                if (xmlNode.Attributes["ImgWidth"] != null) this.ImgWidth = int.TryParse(xmlNode.Attributes["ImgWidth"].Value, out int value) ? value : 0;
                if (xmlNode.Attributes["ImgHeigh"] != null) this.ImgHeigh = int.TryParse(xmlNode.Attributes["ImgHeigh"].Value, out int value) ? value : 0;
                if (xmlNode.Attributes["ImgRotationAngle"] != null) this.ImgRotationAngle = float.TryParse(xmlNode.Attributes["ImgRotationAngle"].Value, out float value) ? value : 0;
            }

            return true;
        }
    }



    /// <summary>
    /// 图片格式
    /// </summary>
    public enum EPicType
    {
        BMP,
        JPG,
        PNG,
        TIF
    }

    /// <summary>
    /// 相机参数参数类型
    /// </summary>
    public enum ECameraParaType
    {
        FrameRate,
        ExposureTime,
        Gain,
        Gamma
    }

    /// <summary>
    /// 相机参数采集类型
    /// </summary>
    public enum ECameraSnapType
    {
        Continuous,
        Single
    }

    public enum ECameraTriggerSource
    {
        Line0 = 0,
        Line1,
        Line2 = 2,
        Software = 7,//海康定义
    }

    public enum ECameraExposureTimeMode
    {
        Standard = 0,
        UltraShort = 1
    }
}
