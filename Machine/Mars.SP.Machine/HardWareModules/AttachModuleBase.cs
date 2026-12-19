/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AttachModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 14:47:44
 * 更新时间 :  2025/7/15 14:47:44
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using HandyControl.Tools.Extension;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using MaterialDesignColors;
using Microsoft.Xaml.Behaviors.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using static Unity.Storage.RegistrationSet;

namespace Mars.SP.Machine
{
    public class AttachModuleBase : HardwareModuleWithMulitAxisAndZ
    {
        public AttachModuleBase()
        {
            this.Name = "AttachModuleBase";
            this.DisplayName = "贴膜模块基础类";
            //this.DemoUIBase = new AttachModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = null; //new AttachModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public event Func<bool> SuckEvent;
        public event Func<bool> BlowEvent;
        public event Func<bool> BeforBlowEvent;
        public event Func<bool> AfterCloseBlowEvent;
        public event Func<double> GetLaserMeasureEvent;
        public event Action ClearLaserDataEvent;

        public string AlgorParamPath
        {
            get
            {
                string path = Path.Combine(_moduleFilePath + "AlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string UpFilmAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "UpFilm");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string UpFilmAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(UpFilmAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }


        public string DownFilmAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "DownFilm");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string DownFilmAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(DownFilmAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }

        public string UpProductAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "UpProduct");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string UpProductAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(UpProductAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }

        public string AttachTestUpProductAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "AttachTestUpProduct");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

     
        private HImage _currentImage;
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }

        public AlgorithmGetRectCenter UpFilmCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter DownFilmCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter UpProductCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter AttachTestUpProductAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        [XmlIgnore]
        public bool IsUpFilmCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsFilmSuckSucceed = false;
        [XmlIgnore]
        public bool IsDownFilmCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsUpProductCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsLaserMeaserExcuteSucceed = false;

        [XmlIgnore]
        public bool IsAttachedSucceed = false;

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HWindow;
        [XmlIgnore]
        public HWindow HUpFilmCamWindow;
        [XmlIgnore]
        public HWindow HDownFilmCamWindow;
        [XmlIgnore]
        public HWindow HUpProductCamWindow;

        [Persistence]
        public string UpFilmCamConverterName = "FilmUpCameraCalib";
        [Persistence]
        public string DownFilmCamConverterName = "FilmDownCameraCalib";
        [Persistence]
        public string UpProductCamConverterName = "ProductUpCameraCalib";
        [Persistence]
        public string DownFilm2UpFilmConverterName = "FilmDownCamera2FilmUpCameraCalib";
        [Persistence]
        public string DownFilm2UpProductConverterName = "FilmDownCamera2ProductUpCameraCalib";
        [Persistence]
        public string SuckerCenterPosUpFilmConverterName = "AttachSuckerCalib_FilmUpCameraCalib";
        [Persistence]
        public string SuckerCenterPosUpProductConverterName = "AttachSuckerCalib_ProductUpCameraCalib";


        [XmlIgnore]
        public CoordConverterHalcon UpFilmCamConverter;
        [XmlIgnore]
        public CoordConverterHalcon DownFilmCamConverter;
        [XmlIgnore]
        public CoordConverterHalcon UpProductCamConverter;
        [XmlIgnore]
        public CoordConverterCamFusionHalcon DownFilm2UpFilmConverter;
        [XmlIgnore]
        public CoordConverterCamFusionHalcon DownFilm2UpProductConverter;
        [XmlIgnore]
        public CenterPosConverter SuckerCenterPosUpFilmConverter = new CenterPosConverter();
        [XmlIgnore]
        public CenterPosConverter SuckerCenterPosUpProductConverter = new CenterPosConverter();


        #region 硬件名称（按照名称索引硬件）
        [Persistence]
        public string AxisXName { get; set; } = "贴膜X轴";
        [Persistence]
        public string AxisYName { get; set; } = "贴膜Y轴";
        [Persistence]
        public string AxisZName { get; set; } = "贴膜Z轴";
        [Persistence]
        public string AxisRName { get; set; } = "贴膜U轴";
        [Persistence]
        public string UpFilmCameraName { get; set; } = "FilmUpCamera";
        [Persistence]
        public string DownFilmCameraName { get; set; } = "FilmDownCamera";
        [Persistence]
        public string UpProductCameraName { get; set; } = "ProductUpCameraCalib";
        [Persistence]
        public List<string> DigitalOutputsNameList { get; set; } = new List<string>();

        #endregion

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
        [XmlIgnore]
        public AxisBase AxisR { get; set; }
        [XmlIgnore]
        public CameraBase UpFilmCamera { get; set; }
        public CameraCommmonParam UpFilmCameraCommmonParam { get; set; } = new CameraCommmonParam();

        [XmlIgnore]
        public CameraBase DownFilmCamera { get; set; }

        public CameraCommmonParam DownFilmCameraCommmonParam { get; set; } = new CameraCommmonParam();

        [XmlIgnore]
        public CameraBase UpProductCamera { get; set; } // 上产品相机

        public CameraCommmonParam UpProductCameraCommmonParam { get; set; } = new CameraCommmonParam();
        [XmlIgnore]
        public ObservableCollection<CameraBase> CameraBaseList { get; set; } = new ObservableCollection<CameraBase>();

        private CameraBase _currentCam;
        [XmlIgnore]
        public CameraBase CurrentCam
        {
            get { return _currentCam; }
            set
            {
                if (_currentCam != null) _currentCam.CameraStopGrab();
                UpdateProperty(ref _currentCam, value);
            }
        }

        [XmlIgnore]
        public ObservableCollection<DigitalOutputBase> DigitalOutputs { get; set; } = new ObservableCollection<DigitalOutputBase>();

        public AxisPosCollection UpTPFilmPosxyz { get; set; } = new AxisPosCollection() { PosName = "上相机拍膜位置", AxisNum = 3 };
        public AxisPosCollection DownTPFilmPosxyzr { get; set; } = new AxisPosCollection() { PosName = "下相机拍膜位置", AxisNum = 3 };
        public AxisPosCollection UpTPProductPosxyz { get; set; } = new AxisPosCollection() { PosName = "上相机拍产品位置", AxisNum = 3 };

        public AxisPosCollection MeasureProductHeight { get; set; } = new AxisPosCollection() { PosName = "产品测高位置", AxisNum = 2 };
        public AxisPosCollection SuckFilmPosxyr { get; set; } = new AxisPosCollection() { PosName = "吸膜位置" };
        public AxisPosCollection AttchFimPosxyr { get; set; } = new AxisPosCollection() { PosName = "贴膜位置" };
        public AxisPosCollection LaserMeasurePosxy { get; set; } = new AxisPosCollection() { PosName = "激光测量位置" };
        public AxisPosCollection AttchFilmTestPosxyr { get; set; } = new AxisPosCollection() { PosName = "贴膜测试位置" };
        public AxisPosCollection AttchFilmTestResultPosxyr { get; set; } = new AxisPosCollection() { PosName = "贴膜测试结果位置" };
        public AxisPosCollection AttchFilmTestVerifiyResultPosxyr { get; set; } = new AxisPosCollection() { PosName = "贴膜测试验证位置" };

        public ParamDataItemBool IsEnbleFlySnap { get; set; } = new ParamDataItemBool { Label = "启用飞拍", Value = false };
        public ParamDataItemBool IsEnbleSaveImgSnap { get; set; } = new ParamDataItemBool { Label = "保存图片", Value = false };
        public ParamDataItemBool IsEnbleMeasureHeight { get; set; } = new ParamDataItemBool { Label = "启用测高", Value = false };
        public ParamDataItenNum SuckFilmManuelOffsetX { get; set; } = new ParamDataItenNum { Label = "吸膜补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum SuckFilmManuelOffsetY { get; set; } = new ParamDataItenNum { Label = "吸膜补偿Y", DecimalPlaces = 3 };
        public ParamDataItenNum SuckFilmManuelOffsetR { get; set; } = new ParamDataItenNum { Label = "吸膜补偿R", DecimalPlaces = 3 };
        public ParamDataItenNum SuckFilmManuelOffsetXByFlySnap { get; set; } = new ParamDataItenNum { Label = "吸膜飞拍补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum SuckFilmManuelOffsetYByFlySnap { get; set; } = new ParamDataItenNum { Label = "吸膜飞拍补偿Y", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetX { get; set; } = new ParamDataItenNum { Label = "贴膜补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetY { get; set; } = new ParamDataItenNum { Label = "贴膜补偿Y", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetR { get; set; } = new ParamDataItenNum { Label = "贴膜补偿R", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetZ { get; set; } = new ParamDataItenNum { Label = "贴膜高度", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetXByFlySnap { get; set; } = new ParamDataItenNum { Label = "贴膜飞拍补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmManuelOffsetYByFlySnap { get; set; } = new ParamDataItenNum { Label = "贴膜飞拍补偿Y", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmByFilm1ManuelOffsetXByFlySnap { get; set; } = new ParamDataItenNum { Label = "基于膜1贴膜飞拍补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum AttachFilmByFilm2ManuelOffsetXByFlySnap { get; set; } = new ParamDataItenNum { Label = "基于膜2贴膜飞拍补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum ZSafePos { get; set; } = new ParamDataItenNum { Label = "Z安全高度", DecimalPlaces = 3 };
        public ParamDataItenNum AtachFilmZPos { get; set; } = new ParamDataItenNum { Label = "贴附Z高度", DecimalPlaces = 3 };
        public ParamDataItenNum AtachFilmTestZPos { get; set; } = new ParamDataItenNum { Label = "测试贴附Z高度", DecimalPlaces = 3 };
        public ParamDataItenNum ActualAtachFilmZValue { get; set; } = new ParamDataItenNum { Label = "实际贴膜高度", DecimalPlaces = 3 };
        public ParamDataItenNum SuckFilmZPos { get; set; } = new ParamDataItenNum { Label = "吸膜Z高度", DecimalPlaces = 3 };
        public ParamDataItenNum BlendRatio { get; set; } = new ParamDataItenNum { Label = "插补叠加因子", DecimalPlaces = 3, Max = 1, Min = 0 };
        public ParamDataItenNum MeasureHeightThresholdValue { get; set; } = new ParamDataItenNum { Label = "测高阈值设定", Value = 0.5, Min = 0.1, DecimalPlaces = 3 };
        public ParamDataItenNum MeasureHeightValue { get; set; } = new ParamDataItenNum { Label = "测高值", DecimalPlaces = 3 };
        public ParamDataItenNum BlowWaitTime { get; set; } = new ParamDataItenNum { Label = "两侧吹气时间(ms)", DecimalPlaces = 3 };
        public ParamDataItemBool IsPasud { get; set; } = new ParamDataItemBool { Label = "是否暂停", Value = false };
        public ParamDataItemBool IsBeforeBlow { get; set; } = new ParamDataItemBool { Label = "是否提前吹气", Value = true };
        public ParamDataItenNum VisionCalculateOvetimeByFlySnap { get; set; } = new ParamDataItenNum { Label = "飞拍计算超时（s）", Value = 5, DecimalPlaces = 2 };
        public ParamDataItenNum LaserMeaserOffsetYByFlySnap { get; set; } = new ParamDataItenNum { Label = "飞拍测距仪偏移Y", Value = 4, DecimalPlaces = 2 };
        private double _blendRatio => BlendRatio.Value;
        private double _tpRpos = 0; // 拍照R轴位置

        private bool _isUpFilmCamAlgorExcuted = false;
        private PointXYR _upFilmCamAlgorResult = new PointXYR();

        private bool _isDownFilmCamAlgorExcuted = false;
        private PointXYR _downFilmCamAlgorResult = new PointXYR();

        private bool _isUpProductCamAlgorExcuted = false;
        private PointXYR _upProductCamAlgorResult = new PointXYR();

        private bool _isLaserMeaserExcuted = false;
        private double _laserMeaserResult = 0;

        public bool IsAutoMode = false;
        public bool IsAttachFilmTestMode = false; // 是否测试贴膜模式
        [XmlIgnore]
        public bool IsManualJump = false;

        [XmlIgnore]
        public Product CurrentProduct = null;
        string _currentProductRowColStr => $"行_{CurrentProduct?.RowIndex}列_{CurrentProduct?.ColIndex}";

        #region Log数据
        [XmlIgnore]
        public List<string> LogOffsetStrHead  = new List<string>();
        [XmlIgnore]
        public List<AttachProsessData> LogAttachProsessDataList  = new List<AttachProsessData>();

        private AttachProsessData _currentAttachProsessData = new AttachProsessData();

        private int _currentAttachProsessDataIndex = 1;

        private int _errExTimes = 3;
        #endregion

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);
            this.HardWaresAndParams.DevicesNameList.Add(UpFilmCameraName);
            this.HardWaresAndParams.DevicesNameList.Add(DownFilmCameraName);
            this.HardWaresAndParams.DevicesNameList.Add(UpProductCameraName);

            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisRName);

            IniAxisPosCollectionList();
            foreach (var item in this.HardWaresAndParams.AxisPosCollections)
            {
                item.Initialize();
            }

            DownTPFilmPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            SuckFilmPosxyr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };
            AttchFimPosxyr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            AttchFilmTestPosxyr.AxisList = new ObservableCollection<AxisPos>()
            {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            AttchFilmTestResultPosxyr.AxisList = new ObservableCollection<AxisPos>()
            {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            AttchFilmTestVerifiyResultPosxyr.AxisList = new ObservableCollection<AxisPos>()
            {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            LaserMeasurePosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.HardWaresAndParams.AxisPosCollections.Add(DownTPFilmPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(SuckFilmPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFimPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(LaserMeasurePosxy);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestResultPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestVerifiyResultPosxyr);

            return true;
        }
        private void IniAxisPosCollectionList()
        {
            this.HardWaresAndParams.AxisPosCollections.Clear();
            this.HardWaresAndParams.AxisPosCollections.Add(UpTPFilmPosxyz);
            //this.HardWaresAndParams.AxisPosCollections.Add(DownTPFilmPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(UpTPProductPosxyz);
        }

        public override bool IniHardware()
        {
            bool rtn = true;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                IDevice cam0 = devices.FirstOrDefault(d => d.Name == UpFilmCameraName);
                UpFilmCamera = cam0 as CameraBase;
                if (UpFilmCamera == null)
                    throw new ArgumentNullException(nameof(UpFilmCamera), "UpFilmCamera cannot be null.");
                IDevice cam1 = devices.FirstOrDefault(d => d.Name == DownFilmCameraName);
                DownFilmCamera = cam1 as CameraBase;
                if (DownFilmCamera == null)
                    throw new ArgumentNullException(nameof(DownFilmCamera), "DownFilmCamera cannot be null.");

                IDevice cam2 = devices.FirstOrDefault(d => d.Name == UpProductCameraName);
                UpProductCamera = cam2 as CameraBase;
                if (UpProductCamera == null)
                    throw new ArgumentNullException(nameof(UpProductCamera), "UpProductCamera cannot be null.");

                CameraBaseList.Add(UpFilmCamera);
                CameraBaseList.Add(DownFilmCamera);
                CameraBaseList.Add(UpProductCamera);


                AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
                AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);
                AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);
                AxisR = (AxisBase)MotionCard.GetAxis(AxisRName);

                if (AxisX == null || AxisY == null || AxisZ == null || AxisR == null)
                    throw new Exception("One or more axes are not found in the motion card.");

                foreach (var item in DigitalOutputsNameList)
                {
                    DigitalOutputBase digitalOutputBase = DevicesManager.Instance.GetDeviceComponentbyName<DigitalOutputBase>(item) as DigitalOutputBase;
                    this.DigitalOutputs.Add(digitalOutputBase);
                }
            }
            return rtn;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            bool rtn = true;
            //IniAxisPosCollectionList();
            //foreach (var item in this.HardWaresAndParams.AxisPosCollections)
            //{
            //    item.AxisList[0].Axis = this.AxisX;
            //    item.AxisList[1].Axis = this.AxisY;
            //    item.AxisList[2].Axis = this.AxisZ;
            //}
            UpTPFilmPosxyz.AxisList[0].Axis = this.AxisX;
            UpTPFilmPosxyz.AxisList[1].Axis = this.AxisY;
            UpTPFilmPosxyz.AxisList[2].Axis = this.AxisZ;

            DownTPFilmPosxyzr.AxisList[0].Axis = this.AxisX;
            DownTPFilmPosxyzr.AxisList[1].Axis = this.AxisY;
            DownTPFilmPosxyzr.AxisList[2].Axis = this.AxisZ;
            DownTPFilmPosxyzr.AxisList[3].Axis = this.AxisR;

            UpTPProductPosxyz.AxisList[0].Axis = this.AxisX;
            UpTPProductPosxyz.AxisList[1].Axis = this.AxisY;
            UpTPProductPosxyz.AxisList[2].Axis = this.AxisZ;

            SuckFilmPosxyr.AxisList[0].Axis = this.AxisX;
            SuckFilmPosxyr.AxisList[1].Axis = this.AxisY;
            SuckFilmPosxyr.AxisList[2].Axis = this.AxisR;


            AttchFimPosxyr.AxisList[0].Axis = this.AxisX;
            AttchFimPosxyr.AxisList[1].Axis = this.AxisY;
            AttchFimPosxyr.AxisList[2].Axis = this.AxisR;


            //AttchFilmTestPosxyr.AxisList = new ObservableCollection<AxisPos>()
            //{
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    new AxisPos() { AxisName = "R", Pos = 0 },
            //};

            //AttchFilmTestResultPosxyr.AxisList = new ObservableCollection<AxisPos>()
            //{
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    new AxisPos() { AxisName = "R", Pos = 0 },
            //};

            //AttchFilmTestVerifiyResultPosxyr.AxisList = new ObservableCollection<AxisPos>()
            //{
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    new AxisPos() { AxisName = "R", Pos = 0 },
            //};

            AttchFilmTestPosxyr.AxisList[0].Axis = this.AxisX;
            AttchFilmTestPosxyr.AxisList[1].Axis = this.AxisY;
            AttchFilmTestPosxyr.AxisList[2].Axis = this.AxisR;

            AttchFilmTestResultPosxyr.AxisList[0].Axis = this.AxisX;
            AttchFilmTestResultPosxyr.AxisList[1].Axis = this.AxisY;
            AttchFilmTestResultPosxyr.AxisList[2].Axis = this.AxisR;

            AttchFilmTestVerifiyResultPosxyr.AxisList[0].Axis = this.AxisX;
            AttchFilmTestVerifiyResultPosxyr.AxisList[1].Axis = this.AxisY;
            AttchFilmTestVerifiyResultPosxyr.AxisList[2].Axis = this.AxisR;

            LaserMeasurePosxy.AxisList[0].Axis= this.AxisX;
            LaserMeasurePosxy.AxisList[1].Axis = this.AxisY;

            this.HardWaresAndParams.AxisPosCollections.Add(UpTPFilmPosxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownTPFilmPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(UpTPProductPosxyz);
            this.HardWaresAndParams.AxisPosCollections.Add(SuckFilmPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFimPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(LaserMeasurePosxy);

            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestResultPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttchFilmTestVerifiyResultPosxyr);

            this.HardWaresAndParams.DeviceComponents.Add(AxisX);
            this.HardWaresAndParams.DeviceComponents.Add(AxisY);
            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.HardWaresAndParams.DeviceComponents.Add(AxisR);

            this.HardWaresAndParams.Params.Add(IsEnbleFlySnap);
            this.HardWaresAndParams.Params.Add(IsEnbleMeasureHeight);
            this.HardWaresAndParams.Params.Add(IsEnbleSaveImgSnap);
            this.HardWaresAndParams.Params.Add(BlendRatio);
            this.HardWaresAndParams.Params.Add(MeasureHeightThresholdValue);
            this.HardWaresAndParams.Params.Add(MeasureHeightValue);
            this.HardWaresAndParams.Params.Add(ActualAtachFilmZValue);
            this.HardWaresAndParams.Params.Add(SuckFilmManuelOffsetX);
            this.HardWaresAndParams.Params.Add(SuckFilmManuelOffsetY);
            this.HardWaresAndParams.Params.Add(SuckFilmManuelOffsetR);
            this.HardWaresAndParams.Params.Add(SuckFilmManuelOffsetXByFlySnap);
            this.HardWaresAndParams.Params.Add(SuckFilmManuelOffsetYByFlySnap);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetX);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetY);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetR);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetZ);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetXByFlySnap);
            this.HardWaresAndParams.Params.Add(AttachFilmManuelOffsetYByFlySnap);
            this.HardWaresAndParams.Params.Add(AttachFilmByFilm1ManuelOffsetXByFlySnap);
            this.HardWaresAndParams.Params.Add(AttachFilmByFilm2ManuelOffsetXByFlySnap);
            this.HardWaresAndParams.Params.Add(ZSafePos);
            this.HardWaresAndParams.Params.Add(AtachFilmZPos);
            this.HardWaresAndParams.Params.Add(SuckFilmZPos);
            this.HardWaresAndParams.Params.Add(AtachFilmTestZPos);
            this.HardWaresAndParams.Params.Add(BlowWaitTime);
            this.HardWaresAndParams.Params.Add(IsPasud);
            this.HardWaresAndParams.Params.Add(IsBeforeBlow);
            this.HardWaresAndParams.Params.Add(VisionCalculateOvetimeByFlySnap);
            this.HardWaresAndParams.Params.Add(LaserMeaserOffsetYByFlySnap);
            base.Initialize();

            InitializeConverter();
            InitializeCamAlgor();
            return rtn;
        }

        private void InitializeConverter()
        {
            UpFilmCamConverter = new CoordConverterHalcon();
            UpFilmCamConverter.Initialize(UpFilmCamConverterName);
            DownFilmCamConverter = new CoordConverterHalcon();
            DownFilmCamConverter.Initialize(DownFilmCamConverterName);
            UpProductCamConverter = new CoordConverterHalcon();
            UpProductCamConverter.Initialize(UpProductCamConverterName);
            DownFilm2UpFilmConverter = new CoordConverterCamFusionHalcon();
            DownFilm2UpFilmConverter.Initialize(DownFilm2UpFilmConverterName);
            DownFilm2UpProductConverter = new CoordConverterCamFusionHalcon();
            DownFilm2UpProductConverter.Initialize(DownFilm2UpProductConverterName);
            SuckerCenterPosUpFilmConverter = new CenterPosConverter();
            SuckerCenterPosUpFilmConverter.Initialize(SuckerCenterPosUpFilmConverterName);
            SuckerCenterPosUpProductConverter = new CenterPosConverter();
            SuckerCenterPosUpProductConverter.Initialize(SuckerCenterPosUpProductConverterName);
        }
        private void InitializeCamAlgor()
        {
            UpFilmCamAlgorParam.AlgorParamPath = UpFilmAlgorParamPath;
            UpFilmCamAlgorParam.MHalcon = new MHalcon();
            UpFilmCamAlgorParam.SelfConverterHalcon = UpFilmCamConverter;
            UpFilmCamAlgorParam.Initialize();

            DownFilmCamAlgorParam.AlgorParamPath = DownFilmAlgorParamPath;
            DownFilmCamAlgorParam.MHalcon = new MHalcon();
            DownFilmCamAlgorParam.SelfConverterHalcon = DownFilmCamConverter;
            DownFilmCamAlgorParam.TragetConverterHalcon = UpProductCamConverter;
            DownFilmCamAlgorParam.CoordConverterCamFusionHalcon = DownFilm2UpProductConverter;
            DownFilmCamAlgorParam.Initialize();

            UpProductCamAlgorParam.AlgorParamPath = UpProductAlgorParamPath;
            UpProductCamAlgorParam.MHalcon = new MHalcon();
            UpProductCamAlgorParam.SelfConverterHalcon = UpProductCamConverter;
            UpProductCamAlgorParam.Initialize();

            AttachTestUpProductAlgorParam.AlgorParamPath = AttachTestUpProductAlgorParamPath;
            AttachTestUpProductAlgorParam.MHalcon = new MHalcon();
            AttachTestUpProductAlgorParam.SelfConverterHalcon = UpProductCamConverter;
            AttachTestUpProductAlgorParam.Initialize();

        }



        private PointXYR _suckFilmpointXYR;
        PointXYR _filmDownInUpProductCamRuler;
        PointXYR _currentDownTPPos;
        InsPoint _suckerInUpProductCenter;
        PointXYR attachPoint;
        PointXYR productPos;
        public void Start()
        {
            FilmTpAndSuck();

            FilmTpAndAttachToProduct();
        }

        [XmlIgnore]
        public bool isPreparedFlySnap = false;
        public bool PrepareFlySnap()
        {
            bool rtn = true;
            if (!isPreparedFlySnap)
            {
                for (int j = 0; j < 3; j++)
                {
                    rtn &= this.UpFilmCamera.SetCamExLine0AndGrab();
                    if (rtn) break;
                }
                Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置上相机触发参数");

                this.UpFilmCamera.ImageCallBackEvent -= UpFilmCamera_ImageCallBackEvent;
                this.UpFilmCamera.ImageCallBackEvent += UpFilmCamera_ImageCallBackEvent;

                Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置下相机拍膜相机参数");
                for (int j = 0; j < 3; j++)
                {
                    rtn &= this.DownFilmCamera.SetCamExLine0AndGrab();
                    rtn &= this.UpProductCamera.SetCamExLine0AndGrab();
                    if (rtn) break;
                }


                Debug.WriteLine($"{rtn}{this.DisplayName}Fly初始化插补");
                rtn &= this.MotionCard.IniCoord(_coordNumb, dimension, axes, this._vel, this._acc);
                rtn &= this.MotionCard.StartCoord(_coordNumb);
                Debug.WriteLine($"{rtn}{this.DisplayName}Fly插补开始");

                this.DownFilmCamera.ImageCallBackEvent -= DownFilmCamera_ImageCallBackEvent;
                this.DownFilmCamera.ImageCallBackEvent += DownFilmCamera_ImageCallBackEvent;

                Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置产品相机拍膜相机参数");
                this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                this.UpProductCamera.ImageCallBackEvent += UpProductCamera_ImageCallBackEvent;

                isPreparedFlySnap = true;
            }

            return rtn;
        }

        public bool EndFlySnap()
        {
            bool rtn = true;

            //if (this.IsEnbleFlySnap.Value)
            {
                rtn = this.MotionCard.StopCoord(_coordNumb);
                this.UpFilmCamera.ImageCallBackEvent -= UpFilmCamera_ImageCallBackEvent;
                this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                this.UpProductCamera.ImageCallBackEvent += UpProductCamera_ImageCallBackEvent;

                isPreparedFlySnap = false;
            }

            return rtn;
        }

        #region 上相机拍膜&吸膜

        public bool FilmTpAndSuck()
        {
            bool rtn = true;
            if (this.IsEnbleFlySnap.Value)
            {
                rtn = FilmTpAndSuckByFlySnap();
            }
            else
            {
                if (UpCameraTPFilmAndCalculate())
                {
                    // throw new Exception("上拍膜相机拍照失败，相机是否异常！");
                }

                if (this.IsUpFilmCamAlgorExcuteSucceed)
                {
                    if (!SuckFilmAction())
                        throw new Exception("吸膜失败，请检查真空是否异常！");
                }

            }

            return rtn;
        }
        public bool UpCameraTPFilmAndCalculate()
        {
            MoveTo(this.UpTPFilmPosxyz);
            int num = UpFilmCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                if (this.StateType == StateType.Stoped) return false;
                //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                IsAttachFilmTestMode = false;
                Thread.Sleep(InPosWaitTime);

                string camName = "拍膜上相机";
                var cam = UpFilmCamera;
                MImage upFilmImage = GetImage(i, camName, cam);
                if (upFilmImage == null)
                    continue;

                if (upFilmImage != null)
                {  //拍照位置、飞拍时为锁存位置
                    var tpPos = GetCurrentPosXYR();

                    double centerX, centerY, phi;
                    UpFilmCamCalculate(upFilmImage, tpPos, out centerX, out centerY, out phi);
                    this._upFilmCamAlgorResult = new PointXYR(centerX, centerY, phi);
                    CalSuckFilmPos(centerX, centerY, phi, out _suckFilmpointXYR);
                    if (IsUpFilmCamAlgorExcuteSucceed)
                    {
                        this.SuckFilmPosxyr.SetXYZ((double)_suckFilmpointXYR.X, (double)_suckFilmpointXYR.Y, (double)_suckFilmpointXYR.R);
                        return true;
                    }
                }
            }

            //throw new Exception("上拍膜相机拍照失败，相机是否异常！");
            return false;
        }

        private void UpFilmCamSnapAndCalculate(out PointXYR suckFilmpointXYR)
        {
            IsAttachFilmTestMode = false;
            suckFilmpointXYR = new PointXYR();
            Thread.Sleep(InPosWaitTime);
            MImage upFilmImage = UpFilmCamera.GetOneImage();
            //拍照位置、飞拍时为锁存位置
            var tpPos = GetCurrentPosXYR();

            double centerX, centerY, phi;
            UpFilmCamCalculate(upFilmImage, tpPos, out centerX, out centerY, out phi);
            this._upFilmCamAlgorResult = new PointXYR(centerX, centerY, phi);
            CalSuckFilmPos(centerX, centerY, phi, out suckFilmpointXYR);
        }

        private void UpFilmCamCalculate(MImage upFilmImage, PointXYR tpPos, out double centerX, out double centerY, out double phi)
        {

            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(upFilmImage, "upFilm" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            UpFilmCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            UpFilmCamAlgorParam.IsConverter.Value = true;
            UpFilmCamAlgorParam.IsFushionConverter.Value = false;
            UpFilmCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            centerX = 0;
            centerY = 0;
            phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsUpFilmCamAlgorExcuteSucceed = true;

            Application.Current.Dispatcher.Invoke(() =>
            {
                UpFilmCamAlgorParam.GetFeaturePoint(HUpFilmCamWindow, upFilmImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(upFilmImage, "NGupFilm" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                upFilmImage.Bitmap.Dispose();
                this.IsUpFilmCamAlgorExcuteSucceed = false;
                return;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }
        }

        private void CalSuckFilmPos(double centerX, double centerY, double phi, out PointXYR suckFilmpointXYR)
        {

            InsPoint filmRulerPos = new InsPoint(centerX, centerY, phi);

            //计算时停止位置
            var currentPos = GetCurrentPosXYR();
            //PointXYR suckerPos = SuckerCenterPosUpFilmConverter.GetGeometryCenterByCurrentPos(currentPos, phi, true);
            //PointXYR suckOffset = new PointXYR(filmRulerPos.x - suckerPos.X, filmRulerPos.y - suckerPos.Y, suckerPos.R);
            //PointF suckFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
            //    new PointF((float)SuckFilmManuelOffsetX.Value, (float)SuckFilmManuelOffsetY.Value),
            //    -suckerPos.R);

            //double suckFilmx, suckFilmy, suckFilmr;
            //suckFilmx = suckOffset.X + currentPos.X + suckFilmManuelOffset.X;
            //suckFilmy = suckOffset.Y + currentPos.Y + suckFilmManuelOffset.Y;

            var suckposxy = SuckerCenterPosUpFilmConverter.GetSuckMoveToCurrentPos(new InsPoint(filmRulerPos.x, filmRulerPos.y));
            PointXYR suckerPosRotationoffset = SuckerCenterPosUpFilmConverter.GetGeometryCenterByRotationCenter(new PointXYR(suckposxy.x, suckposxy.y, 0), phi, true);

            PointF suckFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
                new PointF((float)SuckFilmManuelOffsetX.Value, (float)SuckFilmManuelOffsetY.Value),
                suckerPosRotationoffset.R);
            double suckFilmx, suckFilmy, suckFilmr;

            double flySuckFilmManuelOffsetX = this.IsEnbleFlySnap.Value ? SuckFilmManuelOffsetXByFlySnap.Value : 0;
            double flySuckFilmManualOffsetY = this.IsEnbleFlySnap.Value ? SuckFilmManuelOffsetYByFlySnap.Value : 0;
            suckFilmx = suckposxy.x - suckerPosRotationoffset.X + suckFilmManuelOffset.X + flySuckFilmManuelOffsetX;
            suckFilmy = suckposxy.y - suckerPosRotationoffset.Y + suckFilmManuelOffset.Y + flySuckFilmManualOffsetY;

            HOperatorSet.TupleDeg(suckerPosRotationoffset.R, out HTuple deg);
            suckFilmr = -deg.D + SuckFilmManuelOffsetR.Value;//和旋转轴镜像
            suckFilmpointXYR = new PointXYR(suckFilmx, suckFilmy, suckFilmr);
            deg.Dispose();

            _currentAttachProsessData = new AttachProsessData();
            _currentAttachProsessData.Index = this._currentAttachProsessDataIndex++;
            _currentAttachProsessData.LogSuckFilmOffsetX = suckerPosRotationoffset.X;
            _currentAttachProsessData.LogSuckFilmOffsetY = suckerPosRotationoffset.Y;
            _currentAttachProsessData.LogSuckFilmOffsetR = -deg.D;
        }

        public bool SuckFilmAction()
        {
            bool rtn = true;
            bool? isSuckOK = false;
            if (rtn) rtn = MoveToTragetXYR(_suckFilmpointXYR.X, _suckFilmpointXYR.Y, _suckFilmpointXYR.R);
            for (int i = 0; i < _errExTimes; i++)
            {
                if (this.StateType == StateType.Stoped) return false;
                if (isSuckOK == true)
                {
                    IsFilmSuckSucceed = rtn && (isSuckOK == true);
                    return true;
                }

                if (rtn) rtn = MoveTo(AxisZ, SuckFilmZPos.Value);
                Thread.Sleep(InPosWaitTime);
                // 吸膜
                isSuckOK = SuckEvent?.Invoke();
                // 吸膜Z轴上升
                if (rtn) rtn = MoveTo(AxisZ, this.DownTPFilmPosxyzr.AxisList[2].Pos);
                if (rtn) rtn = MoveTo(this.DownTPFilmPosxyzr);
            }

            IsFilmSuckSucceed = rtn && (isSuckOK == true);
            return rtn && (isSuckOK == true);
        }


        private short _coordNumb = 0;
        private short dimension = 4;

        private List<AxisBase> axisList;
        private List<AxisBase> axes
        {
            get
            {
                if (axisList == null)
                {
                    return axisList = new List<AxisBase> { AxisX, AxisY, AxisZ, AxisR };
                }
                else return axisList;
            }
        }
        public bool FilmTpAndSuckByFlySnap()
        {
            this.ErrorInfo = string.Empty;
            IsAttachFilmTestMode = false;
            short compPortNo = (short)TriggerPort.UpFilmCam;
           
            double valrate = this.ZVelRate.Value;
            
            List<double> upTPFilmPos = this.UpTPFilmPosxyz.AxisList.Select(a => a.Pos).ToList();
            upTPFilmPos.Add(_tpRpos); // 添加R轴位置

            // 上拍膜相机吸膜拍照位置前增加一个点位在Y轴在吸膜拍照位置前-20mm将X轴提后走到位置，
            double yoffset = -80;
            List<double> frontTPFilmPos = new List<double>() { upTPFilmPos[0], upTPFilmPos[1] + yoffset, upTPFilmPos[2], upTPFilmPos[3] };


            PointXYR currentTpPos = new PointXYR(upTPFilmPos[0], upTPFilmPos[1], _tpRpos);
            var theorySuckPos = this.SuckerCenterPosUpFilmConverter.GetSuckMoveToCurrentPos(new InsPoint(upTPFilmPos[0], upTPFilmPos[1]));
            List<double> theorySuckPosList = new List<double>() { theorySuckPos.x, theorySuckPos.y, upTPFilmPos[2], 0 };

            ////防止Y轴反向
            List<double> theorySuckPosFrontList = new List<double>() { theorySuckPos.x, theorySuckPos.y - 1, upTPFilmPos[2], 0 };

            //相机拍膜触发位置
            List<double> compos = new List<double>() { upTPFilmPos[1] };

            bool rtn = true;
            IsFilmSuckSucceed = false;
            try
            {
                int errcount = 0;
                bool isOverTime = false;
                this.Parent.AddInfo("飞拍吸膜开始...");
                Debug.WriteLine($"{rtn}{this.DisplayName}Fly拍吸膜开始...");
                for (int i = 0; i < 1; i++)
                {
                    rtn = true;
                    //如果当前位置Y轴大于拍照位置则先移动到拍照位置之前
                    var currentpos = this.GetCurrentPosXY();

                    if (currentpos.y > compos.Min() || currentpos.y > frontTPFilmPos[1])
                    {
                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly当前位置小于触发位置，移动至触发位置之前");
                        rtn = this.EndFlySnap();
                        Debug.WriteLine($"{rtn}{this.DisplayName} FlyFilmTpAndSuck当前位置小于触发位置，移动至触发位置之前,插补停止：{rtn}");
                        rtn = this.MotionCard.PosCompareStop(_coordNumb);
                        this.MoveTo(AxisY, frontTPFilmPos[1]);
                        Thread.Sleep(200);
                        this.PrepareFlySnap();
                    }

                    //for (int j = 0; j < 3; j++)
                    //{
                    //    rtn &= this.UpFilmCamera.SetCamExLine0AndGrab();
                    //    if (rtn) break;
                    //}
                   
                  
                    //Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置上相机触发参数");

                    //this.UpFilmCamera.ImageCallBackEvent -= UpFilmCamera_ImageCallBackEvent;
                    //this.UpFilmCamera.ImageCallBackEvent += UpFilmCamera_ImageCallBackEvent;

                    rtn &= SetCompareTrigAndStart(compPortNo, 100, compos);

                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置触发参数并开始比较：{compPortNo}，{compos.Count}个点");
                    //rtn &= this.MotionCard.IniCoord(_coordNumb, dimension, axes, this._vel, this._acc);

                    //Debug.WriteLine($"{rtn}{this.DisplayName}Fly初始化插补");
     
                    rtn &= this.MotionCard.Line(_coordNumb, axes, frontTPFilmPos, this._vel, this._acc, this._blendRatio);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入拍照前点位");
                    rtn &= this.MotionCard.Line(_coordNumb, axes, upTPFilmPos, this._vel, this._acc, this._blendRatio);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入拍照点位");
                    //this.MotionCard.Line(coordNumb, axes, theorySuckPosList, this._vel, this._acc, 0.2);
                    rtn &= this.MotionCard.Line(_coordNumb, axes, theorySuckPosFrontList, this._vel, this._acc, this._blendRatio);//防止Y轴反向
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly理论贴装点位前位置");
                    //rtn &= this.MotionCard.StartCoord(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly开始数据上相机拍照和理论位置");
                    this._isUpFilmCamAlgorExcuted = false;
                    this.IsUpFilmCamAlgorExcuteSucceed = false;

                    //bool isOverTime = IsOverTime(() => this._isUpFilmCamAlgorExcuted, 10);
                    //if(isOverTime)
                    //    throw new TimeoutException("上相机拍膜算法执行超时!");
                    float interval = 5f;
                    int count = (int)(this.VisionCalculateOvetimeByFlySnap.Value * 1000.0 / interval);
                    isOverTime = false;
                    while (true)
                    {
                        if (this._isUpFilmCamAlgorExcuted) break;

                        this.WaitOne();
                        if (this.StateType == StateType.Stoped) break;
                        Thread.Sleep((int)interval);
                        count--;
                        if (count <= 0)
                        {
                            isOverTime = true;
                        }
                    }

                    if (isOverTime)
                    {
                        this.Parent.AddError("上相机触发超时！");
                    }

                    this._isUpFilmCamAlgorExcuted = false;

                    if (!isOverTime && this.IsUpFilmCamAlgorExcuteSucceed)
                    {
                        this.Parent.AddInfo("飞拍拍膜OK");
                        break;
                    }
                       

                    if (isOverTime || !this.IsUpFilmCamAlgorExcuteSucceed)
                    {
                        this.Parent.AddError("飞拍拍膜NG");
                        errcount++;

                        rtn = this.MotionCard.CheckCoordMoveDone(_coordNumb);
                        Debug.WriteLine($"{rtn}{this.DisplayName} 上视觉拍照异常后检查位置到位：{rtn}");
                        //rtn = this.MotionCard.StopCoord(_coordNumb);
                        //Debug.WriteLine($"{rtn}{this.DisplayName} 上视觉拍照异常后StopCoord结果：{rtn}");
                        rtn = this.MotionCard.PosCompareStop(_coordNumb);
                        Debug.WriteLine($"{rtn}{this.DisplayName} 上视觉拍照异常后PosCompareStop结果：{rtn}");

                    }
                        //throw new TimeoutException("下相机拍膜/上相机拍产品算法执行超时!");
                }

                //if (errcount >= this._errExTimes)
                //{
                //    this.Parent.AddError("上相机拍膜执行次数超过预设值！");
                //    if (isOverTime)
                //        this.Parent.AddError("上拍膜相机触发超时！");
                //    if (!this.IsUpFilmCamAlgorExcuteSucceed)
                //        this.Parent.AddError("上拍膜相机算法计算异常！");
                //}
               
              

                if (this.IsUpFilmCamAlgorExcuteSucceed && rtn)
                {
                    //this.MotionCard.CheckPosCompareDone(compPortNo, compos.Count);
                    //this.MotionCard.PosCompareStop(compPortNo);

                    PointXYR suckFilmpointXYR;
                    CalSuckFilmPos(this._upFilmCamAlgorResult.X, this._upFilmCamAlgorResult.Y, this._upFilmCamAlgorResult.R, out suckFilmpointXYR);

                   

                    bool? isSuckOK = false;
                    for (int i = 0; i < _errExTimes; i++)
                    {
                        if (isSuckOK == true) break;
                        List<double> actualSuckFilmPosList = new List<double>() { suckFilmpointXYR.X, suckFilmpointXYR.Y, this.SuckFilmZPos.Value, suckFilmpointXYR.R };
                        List<double> actualSuckFilmUpPosList = new List<double>() { suckFilmpointXYR.X, suckFilmpointXYR.Y, this.UpTPFilmPosxyz.GetZ(), suckFilmpointXYR.R };
                        rtn &= this.MotionCard.Line(_coordNumb, axes, actualSuckFilmUpPosList, this._vel * valrate * 0.3, this._acc * valrate * 0.3, this._blendRatio);
                        rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                        rtn &= this.MotionCard.Line(_coordNumb, axes, actualSuckFilmPosList, this._vel * valrate, this._acc * valrate, this._blendRatio);
                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜位置压入{rtn}");
                        rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜检查到位：{rtn}");
                        Thread.Sleep(this.InPosWaitTime);
                        // 吸膜
                        isSuckOK = SuckEvent?.Invoke();
                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜完成");

                        double offsetZ = (this.UpTPFilmPosxyz.GetZ() - this.SuckFilmZPos.Value) / 5;
                        List<double> actualSuckFilmMidZPosList = new List<double>() { suckFilmpointXYR.X, suckFilmpointXYR.Y, this.SuckFilmZPos.Value + offsetZ, suckFilmpointXYR.R };
                        List<double> actualSuckFilmUpAndDownTPFilmYPosList = new List<double>() { this.DownTPFilmPosxyzr.GetX(), suckFilmpointXYR.Y, this.UpTPFilmPosxyz.GetZ(), suckFilmpointXYR.R };
                        if ((bool)isSuckOK)
                        {
                            Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜抬起开始，距离{offsetZ}");
                            rtn &= this.MotionCard.Line(_coordNumb, axes, actualSuckFilmMidZPosList, this._vel * valrate, this._acc * valrate, this._blendRatio * valrate);
                            rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                            Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜抬起到位");
                            Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜抬起到拍照X");
                            rtn &= this.MotionCard.Line(_coordNumb, axes, actualSuckFilmUpAndDownTPFilmYPosList, this._vel * valrate, this._acc * valrate, this._blendRatio * valrate);
                        }


                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入贴膜抬起位置{rtn}");
                    }

                    if (isSuckOK != true)
                    {
                        this.Parent.AddError("吸膜动作执行次数超过限定，吸膜失败！");
                    }

                    IsFilmSuckSucceed = (bool)isSuckOK;
                    rtn = rtn && (isSuckOK == true);
                }
                else
                {
                    rtn = false;
                    this.ErrorInfo = "上相机拍膜/算法执行失败!";
                    return rtn;
                }

                rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                Debug.WriteLine($"{rtn}{this.DisplayName}Fly吸膜抬起到拍照X到位：{rtn}");
               
                return rtn;
            }
            catch (Exception ex)
            {
                rtn = false;
                this.ErrorInfo += ex.Message;
                this.Parent.AddError(ErrorInfo, LogType.Exception);

                rtn = this.MotionCard.StopCoord(_coordNumb);
                Debug.WriteLine($"{rtn}{this.DisplayName} Fly FilmTpAndSuckException后插补停止：{rtn}");
                this.UpFilmCamera.ImageCallBackEvent -= UpFilmCamera_ImageCallBackEvent;
                throw ex;
            }
            finally
            {
                //if (!IsAutoMode)
                {
                    rtn = this.MotionCard.CheckCoordMoveDone(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally后检查位置到位：{rtn}");
                    rtn = this.MotionCard.PosCompareStop(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally后PosCompareStop结果：{rtn}");

                    //rtn = this.MotionCard.StopCoord(_coordNumb);
                    //Debug.WriteLine($"{rtn}{this.DisplayName} finally后StopCoord结果：{rtn}");
                }
                //this.UpFilmCamera.ImageCallBackEvent -= UpFilmCamera_ImageCallBackEvent;
            }
        }

        private void UpFilmCamera_ImageCallBackEvent(object arg1, MImage arg2)
        {
            Debug.WriteLine($"{this.DisplayName} Fly上相机拍膜计算开始");
            double centerX, centerY, phi;
            List<double> upTPFilmPos = this.UpTPFilmPosxyz.AxisList.Select(a => a.Pos).ToList();
            UpFilmCamCalculate(arg2, new PointXYR(upTPFilmPos[0], upTPFilmPos[1], _tpRpos), out centerX, out centerY, out phi);
            this._upFilmCamAlgorResult = new PointXYR(centerX, centerY, phi);
            this._isUpFilmCamAlgorExcuted = true;
            Debug.WriteLine($"{this.DisplayName} Fly上相机拍膜计算结束");
        }

        #endregion

        #region 下相机拍膜&上相机拍膜&贴膜

        public void DownCameraTPAndCalculate()
        {
            //下视觉拍膜
            MoveTo(this.DownTPFilmPosxyzr);
            if (!DownFilmCamSnapAndCalculate(out _filmDownInUpProductCamRuler, out _currentDownTPPos, out _suckerInUpProductCenter))
            {
                //throw new Exception("下相机拍膜失败，请检查相机是否异常！");
            }

        }

    
        public bool DownFilmCamSnapAndCalculate(out PointXYR filmDownInUpProductCamRuler, out PointXYR currentDownTPPos, out InsPoint suckerRatationCenter)
        {
            this.Parent.AddInfo("下相机采图并计算开始..."); 
            filmDownInUpProductCamRuler = new PointXYR();
            suckerRatationCenter = new InsPoint();
            currentDownTPPos = new PointXYR();
            Thread.Sleep(InPosWaitTime);

            int num = DownFilmCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                string camName = "拍膜下相机";
                var cam = DownFilmCamera;
                MImage downFilmImage = GetImage(i, camName, cam);
                if (downFilmImage == null)
                    continue;

                //获取拍照位置在上产品相机坐标系下吸嘴的旋转中心
                currentDownTPPos = GetCurrentPosXYR();

                if (downFilmImage != null)
                {
                    DownFilmCamCalculate(downFilmImage, currentDownTPPos, ref filmDownInUpProductCamRuler);
                    if (IsDownFilmCamAlgorExcuteSucceed)
                    {
                        suckerRatationCenter = SuckerCenterPosUpProductConverter.GetRotationCenter(new InsPoint(currentDownTPPos.X, currentDownTPPos.Y));


                        HOperatorSet.TupleDeg(filmDownInUpProductCamRuler.R - SuckerCenterPosUpProductConverter.GeometryCalibAngleRad, out HTuple deg);
                        _currentAttachProsessData.LogSuckFilmCheckOffsetX = filmDownInUpProductCamRuler.X - suckerRatationCenter.x;
                        _currentAttachProsessData.LogSuckFilmCheckOffsetY = filmDownInUpProductCamRuler.Y - suckerRatationCenter.y;
                        _currentAttachProsessData.LogSuckFilmCheckOffsetR = -deg;
                        deg.Dispose();
                        return true;
                    }
                } 
            }

            //throw new Exception("下相机拍膜失败，请检查相机是否异常！");
            return false;
        }

        private MImage GetImage(int i, string camName, CameraBase cam)
        {
            this.Parent.AddInfo("采图开始...");
            MImage downFilmImage = cam.GetOneImage();

            if (downFilmImage != null)
            {
                this.Parent.AddInfo($"{camName}采图OK");
            }
            else
            {
                this.Parent.AddInfo($"{camName}采图NG");
                if ((i + 1) >= this._errExTimes)
                {
                    throw new Exception($"{camName}取图异常！");
                }
            }

            return downFilmImage;
        }

        private void DownFilmCamCalculate(MImage downFilmImage, PointXYR currentDownTPPos, ref PointXYR filmDownInUpProductCamRuler)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(downFilmImage, "DownFilm" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            DownFilmCamAlgorParam.CurrentTpPos = new PointF((float)currentDownTPPos.X, (float)currentDownTPPos.Y);
            DownFilmCamAlgorParam.IsConverter.Value = true;
            DownFilmCamAlgorParam.IsFushionConverter.Value = true;
            DownFilmCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            double centerXDown = 0, centerYDown = 0, phiDown = 0;
            this.IsDownFilmCamAlgorExcuteSucceed = true;
            Application.Current.Dispatcher.Invoke(() =>
            {
                //获取下膜相机的特征点在上产品相机的坐标系下的中心坐标和角度
                DownFilmCamAlgorParam.GetFeaturePoint(HDownFilmCamWindow, downFilmImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXDown, out centerYDown, out phiDown);
            });

            if (centerXDown == 0 && centerYDown == 0 && phiDown == 0)
            {
                SaveImg(downFilmImage, "NGDownFilm" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                downFilmImage.Bitmap.Dispose();
                this.IsDownFilmCamAlgorExcuteSucceed = false;
                return;
            }

            filmDownInUpProductCamRuler = new PointXYR(centerXDown, centerYDown, phiDown);
        }

        public bool FilmTpAndAttachToProduct(int filmIndex = 0)
        {
            bool rtn = true;
            if (this.IsEnbleFlySnap.Value)
            {
                rtn = FilmTpAndAttachToProductByFlySnap(filmIndex);
            }
            else
            {
                DownCameraTPAndCalculate();

                if (this.IsEnbleMeasureHeight.Value)
                    this.MoveAndMesureProductHeight();

                //产品相机拍产品
                if (UpCameraTPProduterAndCalculate())
                {
                    AttachFilm();
                    // throw new Exception("上相机拍产品失败，请检查相机是否异常！");
                }

            }

            return rtn;
        }

        public bool UpCameraTPProduterAndCalculate()
        {
            MoveTo(this.UpTPProductPosxyz);
            int num = UpProductCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                //UpProductCamSnapAndCalculate(out productPos);
                Thread.Sleep(InPosWaitTime);

                string camName = "产品上相机";
                var cam = UpProductCamera;
                MImage upProductImage = GetImage(i, camName, cam);
                if (upProductImage == null)
                    continue;

                if (upProductImage != null)
                {      // 拍照位置、飞拍时为锁存位置
                    var tpPos = GetCurrentPosXYR();
                    UpProductCamCalculate(upProductImage, tpPos, out productPos);

                    if (IsUpProductCamAlgorExcuteSucceed && IsDownFilmCamAlgorExcuteSucceed)
                    {
                        //currentattachPos = GetCurrentPosXYR();
                        ////计算膜绕旋转中心旋转到产品角度的产品中心坐标

                        CalculateAttachPoint(_filmDownInUpProductCamRuler, _currentDownTPPos, _suckerInUpProductCenter, productPos, out attachPoint);

                        this.AttchFimPosxyr.SetXYZ(attachPoint.X, attachPoint.Y, attachPoint.R);

                        return true;
                    }
                }
            }

            //throw new Exception("上相机拍产品失败，请检查相机是否异常！");
            return false;
        }

        private void CalculateAttachPoint(PointXYR filmDownInUpProductCamRuler, PointXYR currentDownTPPos, InsPoint suckerRatationCenter, PointXYR productPos, out PointXYR pointXYR, int filmIndex = 0)
        {
            double angleOffset = productPos.R - filmDownInUpProductCamRuler.R;
            HOperatorSet.TupleDeg(filmDownInUpProductCamRuler.R, out HTuple deg1);
            HOperatorSet.TupleDeg(productPos.R, out HTuple deg5);
            //HOperatorSet.TupleDeg(filmDownInUpProductCamRuler.R, out HTuple deg2);
            //HOperatorSet.TupleDeg(angleOffset, out HTuple deg3);

            var attachposxy = SuckerCenterPosUpProductConverter.GetSuckMoveToCurrentPos(new InsPoint(productPos.X, productPos.Y));
            PointF rotationCenterAndFilmOffset = new PointF((float)(filmDownInUpProductCamRuler.X - suckerRatationCenter.x),
                (float)(filmDownInUpProductCamRuler.Y - suckerRatationCenter.y));
            PointF filmRotationCenterOffsetPoint = MHalcon.GetRotatePointByOnePoint(new PointF(suckerRatationCenter.x, suckerRatationCenter.y),
                new PointF((float)filmDownInUpProductCamRuler.X, (float)filmDownInUpProductCamRuler.Y), angleOffset);


            PointF attachFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
                new PointF((float)AttachFilmManuelOffsetX.Value, (float)AttachFilmManuelOffsetY.Value),
                angleOffset);

            //飞拍补偿
            double flyAttachFilmManuelOffsetX = IsEnbleFlySnap.Value ? AttachFilmManuelOffsetXByFlySnap.Value : 0;
            double flyAttachFilmManuelOffsetY = IsEnbleFlySnap.Value ? AttachFilmManuelOffsetYByFlySnap.Value : 0;

            double flyAttachFilmManuelOffsetXByFilmIndex = 0;
            if (IsEnbleFlySnap.Value)
            {
                if (filmIndex == 0)
                {
                    flyAttachFilmManuelOffsetXByFilmIndex = this.AttachFilmByFilm1ManuelOffsetXByFlySnap.Value;
                }
                else if (filmIndex == 1)
                {
                    flyAttachFilmManuelOffsetXByFilmIndex = this.AttachFilmByFilm2ManuelOffsetXByFlySnap.Value;
                }
            }

            // 贴附位置
            double attachx = attachposxy.x - filmRotationCenterOffsetPoint.X + attachFilmManuelOffset.X + flyAttachFilmManuelOffsetX + flyAttachFilmManuelOffsetXByFilmIndex;
            double attachy = attachposxy.y - filmRotationCenterOffsetPoint.Y + attachFilmManuelOffset.Y + flyAttachFilmManuelOffsetY;
            HOperatorSet.TupleDeg(angleOffset, out HTuple deg);
            HOperatorSet.TupleRad(currentDownTPPos.R, out HTuple rad);
            double attachr = rad.D - angleOffset;
            deg.Dispose();
            rad.Dispose();
            HOperatorSet.TupleDeg(attachr, out HTuple degattachr);
            pointXYR = new PointXYR(attachx, attachy, degattachr);
            degattachr.Dispose();


            this._currentAttachProsessData.LogAttachFilmOffsetX = filmRotationCenterOffsetPoint.X;
            this._currentAttachProsessData.LogAttachFilmOffsetY = filmRotationCenterOffsetPoint.Y;
            this._currentAttachProsessData.LogAttachFilmOffsetR = -deg;
            if (!IsAttachFilmTestMode) this.LogAttachProsessDataList.Add(_currentAttachProsessData);
        }


        public void UpProductCamSnapAndCalculate(out PointXYR productPos)
        {
            Thread.Sleep(InPosWaitTime);
            MImage upProductImage = UpProductCamera.GetOneImage();

            // 拍照位置、飞拍时为锁存位置
            var tpPos = GetCurrentPosXYR();
            UpProductCamCalculate(upProductImage, tpPos, out productPos);
        }

        private void UpProductCamCalculate(MImage upProductImage, PointXYR tpPos, out PointXYR productPos)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(upProductImage, "upProduct" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            UpProductCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            UpProductCamAlgorParam.IsConverter.Value = true;
            UpProductCamAlgorParam.IsFushionConverter.Value = false;
            UpProductCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { true, false };
            productPos = new PointXYR();
            double centerXProduct = 0, centerYProduct = 0, phiProduct = 0;
            this.IsUpProductCamAlgorExcuteSucceed = true;
            Application.Current.Dispatcher.Invoke(() =>
            {
                UpProductCamAlgorParam.GetFeaturePoint(HUpProductCamWindow, upProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXProduct, out centerYProduct, out phiProduct);
            });

            if (centerXProduct == 0 && centerYProduct == 0 && phiProduct == 0)
            {
                this.IsUpProductCamAlgorExcuteSucceed = false;
                SaveImg(upProductImage, "NGupProduct" + _currentProductRowColStr + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                return;
            }

            upProductImage.Bitmap.Dispose();

            productPos = new PointXYR(centerXProduct, centerYProduct, phiProduct); ;
        }

        public bool MoveAndMesureProductHeight()
        {
            bool rtn = MoveTo(this.LaserMeasurePosxy);
            for (int j = 0; j < 3; j++)
            {
                if (j == 0)
                { }
                if (j == 1)
                {
                    this.LaserMeasurePosxy.SetY(this.LaserMeasurePosxy.GetY() + this.LaserMeaserOffsetYByFlySnap.Value / 2.0);
                    rtn = MoveTo(this.LaserMeasurePosxy);
                }
                if (j == 2)
                {
                    this.LaserMeasurePosxy.SetY(this.LaserMeasurePosxy.GetY() - this.LaserMeaserOffsetYByFlySnap.Value);
                    rtn = MoveTo(this.LaserMeasurePosxy);
                }

                List<double> doubles = new List<double>();
                for (int i = 0; i < 5; i++)
                {
                    double? height = this.GetLaserMeasureEvent?.Invoke();
                    if (height != null && !double.IsNaN((double)height) && !double.IsInfinity((double)height))
                    {
                        doubles.Add((double)height);
                    }
                }

                if ((doubles.Count > 1)|| (j == 2))
                {
                    rtn &= MeasereProductHeight(doubles);
                    break;
                }
            }

            return rtn;
        }

        public bool MeasereProductHeight(List<double> doubles)
        {
            bool rtn = false;
            Thread.Sleep(InPosWaitTime);
            if (doubles.Count > 1)
            { 
                _laserMeaserResult = doubles.Average();
                if (Math.Abs(_laserMeaserResult) > this.MeasureHeightThresholdValue.Value)
                {
                    if (this.Parent.ShowYesNoMessageBox($"激光测距仪测量值：{_laserMeaserResult},超过设定阈值:{this.MeasureHeightThresholdValue.Value}" +
                         $"请检查是否有产品，有产品请取出，后续将不处理该产品，点击“是”则跳过该产品,，点击“否”则退出运行！"))
                    {
                        this.IsManualJump = true;
                        rtn = false;
                    }
                    else
                    {
                        this.Parent.AddWarning("人员主动点击“否”退出，运行停止！");
                        throw new Exception("激光测距仪测量失败!");
                    }
                }
                else
                {
                    rtn = true;
                }          
            }
            else
            {
                _laserMeaserResult = 0;
                rtn = LaserMeasureErrShowMessageBox();
            }

            MeasureHeightValue.Value = _laserMeaserResult;
            
            return rtn;
        }

        private bool LaserMeasureErrShowMessageBox()
        {
            bool rtn;
            if (this.Parent.ShowYesNoMessageBox($"激光测距仪测异常！请检查是否有产品，有产品请取出，后续将不处理该产品，点击“是”则跳过该产品，点击“否”则退出运行！"))
            {
                this.IsManualJump = true;
                rtn = false;
            }
            else
            {
                this.Parent.AddWarning("人员主动点击“否”退出，运行停止！");
                throw new Exception("激光测距仪测量失败!");
            }

            return rtn;
        }

        public bool AttachFilm()
        {
            bool rtn = true;
            if (IsUpProductCamAlgorExcuteSucceed && IsDownFilmCamAlgorExcuteSucceed)
            {
                this.Parent.AddInfo("视觉检测成功开始贴膜...");
                if (rtn) rtn = MoveToTragetXYR(attachPoint.X, attachPoint.Y, attachPoint.R);
                double attchZ = CalculateAttachHeight();
                MeasureHeightValue.Value = attchZ;

                if (this.IsBeforeBlow.Value)
                {
                    this.BeforBlowEvent?.Invoke();
                } 

                if (rtn) rtn = MoveTo(AxisZ, attchZ);
                Stopwatch swatch = new Stopwatch();
                swatch.Start();
                if (this.IsPasud.Value) this.Parent.ShowWarnMessageBox($"{rtn}{this.DisplayName}贴膜手动暂停!");

                //吹气
                if (rtn) rtn = (bool)this.BlowEvent?.Invoke();

                if (this.IsBeforeBlow.Value)
                {
                    Thread.Sleep((int)this.BlowWaitTime.Value);
                    if (rtn) rtn = (bool)this.AfterCloseBlowEvent?.Invoke();
                }

                swatch.Stop();
                if (rtn) rtn = MoveTo(AxisZ, this.DownTPFilmPosxyzr.AxisList[2].Pos);
                this.Parent.AddInfo($"{rtn}{this.DisplayName}贴膜结束。");
                rtn = true;
            }
            else
            {
                rtn = false;
            }

            return rtn;
        }

        private double CalculateAttachHeight()
        {
            double attchZ = 0;
            if (this.IsEnbleMeasureHeight.Value)
                attchZ = AtachFilmZPos.Value + this._laserMeaserResult + this.AttachFilmManuelOffsetZ.Value;
            else
                attchZ = AtachFilmZPos.Value + this.AttachFilmManuelOffsetZ.Value; ;
            return attchZ;
        }

        private double _laserDatabuffer = 0;
        public bool FilmTpAndAttachToProductByFlySnap(int filmIndex = 0)
        {
            bool rtn = true;
            this.ErrorInfo = string.Empty;
            
            this.IsAttachedSucceed = false;
            short comDownFilmCamPortNo = (short)TriggerPort.DownFilmCam;
            short comUpProductCamPortNo = (short)TriggerPort.UpProductCam;
            short comLaserPortNo = (short)TriggerPort.Laser;

            //short dimension = 4;
            double valrate = this.ZVelRate.Value;
            //List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisZ, AxisR };
            List<double> downTPFilmPos = this.DownTPFilmPosxyzr.AxisList.Select(a => a.Pos).ToList();

            // 下相机拍膜前增加一个点位在Y轴在下相机拍膜前80mm将X轴提前走到位置，
            double yoffset = 80;
            List<double> frontdownTPFilmPos = new List<double>() { downTPFilmPos[0], downTPFilmPos[1] + yoffset, downTPFilmPos[2], downTPFilmPos[3] };

            List<double> upTPProductPos = this.UpTPProductPosxyz.AxisList.Select(a => a.Pos).ToList();
            upTPProductPos.Add(downTPFilmPos[3]);

            // 激光测量位置
            List<double> laserMeasurePosList = this.LaserMeasurePosxy.GetPosXY();
            laserMeasurePosList.Add(downTPFilmPos[2]);
            laserMeasurePosList.Add(downTPFilmPos[3]);

            double laserOffset =this.LaserMeaserOffsetYByFlySnap.Value; // 激光测量位置偏移
            List<double> laserMeasurePosList1 = new List<double>() { laserMeasurePosList[0], laserMeasurePosList[1] + laserOffset, laserMeasurePosList[2], laserMeasurePosList[3] };
            List<double> laserMeasurePosList2 = new List<double>() { laserMeasurePosList[0], laserMeasurePosList[1] - laserOffset, laserMeasurePosList[2], laserMeasurePosList[3] };

            List<List<double>> trigPOsList = new List<List<double>>() { frontdownTPFilmPos, downTPFilmPos, upTPProductPos, laserMeasurePosList1, laserMeasurePosList2 };
            var trigListOrBy = trigPOsList.OrderByDescending(list => list[1]);

            //理论贴膜位置
            var theoryAttachPos = this.SuckerCenterPosUpProductConverter.GetSuckMoveToCurrentPos(new InsPoint(upTPProductPos[0], upTPProductPos[1]));
            List<double> theoryAttachPosList = new List<double>() { upTPProductPos[0], theoryAttachPos.y, upTPProductPos[2], downTPFilmPos[3] };

            ////防止Y轴反向
            List<double> theoryAttachPosFrontList = new List<double>() { upTPProductPos[0], theoryAttachPos.y - 1, upTPProductPos[2], downTPFilmPos[3] };


            //触发位置
            List<double> comDownFilmCampos = new List<double>() { downTPFilmPos[1] };
            List<double> comUpProductCamCampos = new List<double>() { upTPProductPos[1] };
            List<double> comLaserPos = new List<double>() { laserMeasurePosList1[1], laserMeasurePosList2[1] };

            try
            {
                int errcount = 0;
                bool isOverTime = false;
                for (int i = 0; i < 1; i++)
                {
                    rtn = true;
                    IsLaserMeaserExcuteSucceed = false;
                    //如果当前位置Y轴大于拍照位置则先移动到拍照位置之前
                    var currentpos = this.GetCurrentPosXY();
                    if (currentpos.y < comDownFilmCampos.Min() || currentpos.y < frontdownTPFilmPos[1])
                    {
                        Debug.WriteLine($"Fly当前位置小于触发位置，移动至触发位置之前");
                        rtn = rtn = this.EndFlySnap(); ;
                        Debug.WriteLine($"{rtn}{this.DisplayName} Fly FilmTpAndAttach当前位置小于触发位置，移动至触发位置之前,插补停止：{rtn}");
                        this.MoveTo(AxisY, frontdownTPFilmPos[1]);
                        Thread.Sleep(200);
                        this.PrepareFlySnap();
                    }


                    //Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置下相机拍膜相机参数");
                    //for (int j = 0; j < 3; j++)
                    //{
                    //    rtn &= this.DownFilmCamera.SetCamExLine0AndGrab();
                    //    rtn &= this.UpProductCamera.SetCamExLine0AndGrab();
                    //    if (rtn) break;
                    //}
                    
                    
                    //this.DownFilmCamera.ImageCallBackEvent -= DownFilmCamera_ImageCallBackEvent;
                    //this.DownFilmCamera.ImageCallBackEvent += DownFilmCamera_ImageCallBackEvent;
                  
                    //Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置产品相机拍膜相机参数");
                    //this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                    //this.UpProductCamera.ImageCallBackEvent += UpProductCamera_ImageCallBackEvent;


                    rtn &= SetCompareTrigAndStart(comDownFilmCamPortNo, 100, comDownFilmCampos);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置下膜相机拍膜触发参数并开始");
                    rtn &= SetCompareTrigAndStart(comUpProductCamPortNo, 100, comUpProductCamCampos);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置产品相机拍膜触发参数并开始");
                    rtn &= SetCompareTrigAndStart(comLaserPortNo, 1000, comLaserPos);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly设置激光测距触发参数并开始");
                    //rtn &= this.MotionCard.IniCoord(_coordNumb, dimension, axes, this._vel, this._acc);
                    //Debug.WriteLine($"{rtn}{this.DisplayName}Fly初始化插补");

                    //贴膜X轴异响第一个点位降速
                    //for (int j = 0; j < trigListOrBy.Count(); j++)
                    //{
                    //    var item= trigListOrBy.ElementAt(j);
                    //    double acc = j == 0 ? this._acc / 1.0 : this._acc;
                    //    rtn &= this.MotionCard.Line(_coordNumb, axes, item, this._vel, acc, this._blendRatio);
                    //    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入插补数据");
                    //}
                    foreach (var item in trigListOrBy)
                    {
                        rtn &= this.MotionCard.Line(_coordNumb, axes, item, this._vel, this._acc, this._blendRatio);
                        Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入插补数据");
                    }

                    rtn &= this.MotionCard.Line(_coordNumb, axes, theoryAttachPosFrontList, this._vel, this._acc, this._blendRatio);//防止Y轴反向
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入理论贴膜位置");
                    //rtn &= this.MotionCard.StartCoord(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly插补开始");

                    this._isDownFilmCamAlgorExcuted = false;
                    this._isUpProductCamAlgorExcuted = false;
                    this._isLaserMeaserExcuted = false;

                    //bool isOverTime = IsOverTime(() => (this._isDownFilmCamAlgorExcuted && this._isUpProductCamAlgorExcuted)/* && IsLaserMeaserExcuteSucceed*/, 10);
                    //if (isOverTime)
                    float interval = 5f;
                    int count = (int)(this.VisionCalculateOvetimeByFlySnap.Value * 1000.0 / interval);
                    isOverTime = false;
                    while (true)
                    {
                        if (this._isDownFilmCamAlgorExcuted && this._isUpProductCamAlgorExcuted/* && IsLaserMeaserExcuteSucceed*/) break;
                        if (this.StateType == StateType.Stoped) break;

                        Thread.Sleep((int)interval);
                        count--;
                        if (count <= 0)
                        {
                            isOverTime = true;
                        }
                    }

                    if (isOverTime)
                        this.Parent.AddError("下相机拍膜/上相机拍产品触发异常执行超时!");

                    this._isDownFilmCamAlgorExcuted = false;
                    this._isUpProductCamAlgorExcuted = false;

                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly获取测距仪结果");
                    _laserMeaserResult = this.GetLaserMeasureEvent?.Invoke() ?? double.NaN;
                    if (!double.IsNaN(_laserMeaserResult) && !double.IsInfinity((double)_laserMeaserResult))
                    {
                        this.IsLaserMeaserExcuteSucceed = true;
                        MeasureHeightValue.Value = _laserMeaserResult;
                        _laserDatabuffer = _laserMeaserResult;
                        Debug.WriteLine("Fly飞拍激光测高结果：" + _laserMeaserResult.ToString("F3"));
                    }
                    else
                    {
                        _laserMeaserResult = _laserDatabuffer;
                        this.IsLaserMeaserExcuteSucceed = false;
                        //this.LaserMeasureErrShowMessageBox();
                        this.Parent.AddError($"飞拍激光失败{_currentProductRowColStr}！");
                    }


                    if (this.IsDownFilmCamAlgorExcuteSucceed && this.IsUpProductCamAlgorExcuteSucceed/* && IsLaserMeaserExcuteSucceed*/)
                        break;
                    else
                    {

                        if (!this.IsDownFilmCamAlgorExcuteSucceed)
                        {
                            this.Parent.AddError("飞拍下相机拍膜失败！");
                        }
                        if (!this.IsUpProductCamAlgorExcuteSucceed)
                        {
                            this.Parent.AddError("飞拍上相机拍产品失败！");
                        }

                        if (!this.IsLaserMeaserExcuteSucceed)
                        {
                            this.Parent.AddError($"飞拍激光失败{_currentProductRowColStr}！");
                        }

                        rtn = this.MotionCard.CheckCoordMoveDone(_coordNumb);
                        Debug.WriteLine($"{rtn}{this.DisplayName} Fly下相机拍膜或上相机拍产品失败后检查位置到位：{rtn}");
                        rtn = this.MotionCard.PosCompareStop(comDownFilmCamPortNo);
                        Debug.WriteLine($"{rtn}{this.DisplayName} Fly下相机拍膜或上相机拍产品失败后下相机比较停止");
                        rtn = this.MotionCard.PosCompareStop(comUpProductCamPortNo);
                        Debug.WriteLine($"{rtn}{this.DisplayName} Fly下相机拍膜或上相机拍产品失败后上相机比较停止");
                        rtn = this.MotionCard.PosCompareStop(comLaserPortNo);
                        Debug.WriteLine($"{rtn}{this.DisplayName} Fly下相机拍膜或上相机拍产品失败后激光比较停止");
                        //rtn = this.MotionCard.StopCoord(_coordNumb);
                        //Debug.WriteLine($"{rtn}{this.DisplayName} Fly下相机拍膜或上相机拍产品失败后插补停止：{rtn}");
                        //this.DownFilmCamera.ImageCallBackEvent -= DownFilmCamera_ImageCallBackEvent;
                        //this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                        this.ClearLaserDataEvent?.Invoke();//清除激光数据
                    }
                }

                //if (errcount >= this._errExTimes)
                //{
                //    this.Parent.AddError("上相机拍膜执行次数超过预设值！");
                //    if (isOverTime)
                //        this.Parent.AddError("下相机拍膜/上相机拍产品/触发超时！");
                //}

                if (this.IsDownFilmCamAlgorExcuteSucceed && this.IsUpProductCamAlgorExcuteSucceed /*&& IsLaserMeaserExcuteSucceed*/)
                {
                    var points = this.DownTPFilmPosxyzr.GetPosXYZR();
                    _currentDownTPPos = new PointXYR(points[0], points[1], points[3]);
                    this.CalculateAttachPoint(_filmDownInUpProductCamRuler, _currentDownTPPos, _suckerInUpProductCenter, productPos, out attachPoint, filmIndex);
                    this.AttchFimPosxyr.SetXYZ(attachPoint.X, attachPoint.Y, attachPoint.R);

                    double attchZ = CalculateAttachHeight();
                    MeasureHeightValue.Value = attchZ;

                    List<double> attachFilmPosListup = new List<double>() { attachPoint.X, attachPoint.Y, upTPProductPos[2], attachPoint.R };
                    List<double> attachFilmPosListDown = new List<double>() { attachPoint.X, attachPoint.Y, attchZ, attachPoint.R };

                    rtn &= this.MotionCard.Line(_coordNumb, axes, attachFilmPosListup, this._vel * valrate * 0.3, this._acc * valrate * 0.3, this._blendRatio);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入实际贴膜位置上");
                    rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly等待实际贴膜位置到位上");

                    if (this.IsBeforeBlow.Value)
                    {
                        this.BeforBlowEvent?.Invoke();
                    } 

                    rtn &= this.MotionCard.Line(_coordNumb, axes, attachFilmPosListDown, this._vel * valrate, this._acc * valrate, this._blendRatio);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入实际贴膜位置下");
                    rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly等待实际贴膜位置到位下");
                    Thread.Sleep(this.InPosWaitTime);
                
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly贴附高度：{AtachFilmZPos.Value},手动贴膜补偿：{this.AttachFilmManuelOffsetZ.Value},激光测量值：{this._laserMeaserResult}," +
                        $"实际贴膜高度：{attchZ},编码反馈高度：{this.GetAxisPos(this.AxisZ)}");
                    Stopwatch swatch = new Stopwatch();
                    swatch.Start();
                    if (this.IsPasud.Value) this.Parent.ShowWarnMessageBox($"{rtn}{this.DisplayName}贴膜手动暂停!");
                    //吹气
                    if (rtn) rtn = (bool)this.BlowEvent?.Invoke();

                    if (this.IsBeforeBlow.Value)
                    {
                        Thread.Sleep((int)this.BlowWaitTime.Value);
                        if (rtn) rtn = (bool)this.AfterCloseBlowEvent?.Invoke();
                    }

                    swatch.Stop();
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly贴膜时间:{swatch.ElapsedMilliseconds}ms");
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly吹气完成");
                    rtn &= this.MotionCard.Line(_coordNumb, axes, attachFilmPosListup, this._vel * valrate, this._acc * valrate, this._blendRatio);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly压入抬起位置");
                    rtn &= this.MotionCard.CheckCoordMoveDone(_coordNumb);
                    Debug.WriteLine($"{rtn}{this.DisplayName}Fly等待抬起位置到位");

                    this.IsAttachedSucceed = rtn;
                }
                else
                {
                    rtn = false;

                    if (this.IsDownFilmCamAlgorExcuteSucceed)
                    {
                        this.ErrorInfo = "下相机拍膜/算法执行失败!";
                        this.Parent.AddError(this.ErrorInfo);
                    }

                    if (this.IsUpProductCamAlgorExcuteSucceed)
                    {
                        this.ErrorInfo += ",上相机拍膜/算法执行失败!";
                        this.Parent.AddError(this.ErrorInfo);
                    }

                    if (this.IsLaserMeaserExcuteSucceed)
                    {
                        this.ErrorInfo += ",激光测距仪测量失败!";
                        this.Parent.AddError(this.ErrorInfo);
                    }
                }

                return rtn;

            }
            catch (Exception ex)
            {
                rtn = false;
                this.ErrorInfo += ("," + ex.Message);
                this.DownFilmCamera.ImageCallBackEvent -= DownFilmCamera_ImageCallBackEvent;
                this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                rtn = this.MotionCard.StopCoord(_coordNumb);
                Debug.WriteLine($"{rtn}{this.DisplayName}  FlyFilmTpAndAttachException后插补停止：{rtn}");
                throw ex;
            }
            finally
            {
                rtn = this.MotionCard.CheckCoordMoveDone(_coordNumb);
                Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally后检查位置到位：{rtn}");
                rtn = this.MotionCard.PosCompareStop(comDownFilmCamPortNo);
                Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally下相机比较停止");
                rtn = this.MotionCard.PosCompareStop(comUpProductCamPortNo);
                Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally上相机比较停止");
                rtn = this.MotionCard.PosCompareStop(comLaserPortNo);
                Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally激光比较停止");
                //rtn = this.MotionCard.StopCoord(_coordNumb);
                //Debug.WriteLine($"{rtn}{this.DisplayName} Flyfinally插补停止：{rtn}");
                //this.DownFilmCamera.ImageCallBackEvent -= DownFilmCamera_ImageCallBackEvent;
                //this.UpProductCamera.ImageCallBackEvent -= UpProductCamera_ImageCallBackEvent;
                this.ClearLaserDataEvent?.Invoke();//清除激光数据
            }
        }

        private void DownFilmCamera_ImageCallBackEvent(object arg1, MImage arg2)
        {
            Debug.WriteLine($"{this.DisplayName} Fly下相机拍膜计算开始");
            //获取拍照位置在上产品相机坐标系下吸嘴的旋转中心
            var currentDownTPPos = this.DownTPFilmPosxyzr.GetPosXYZR();
            DownFilmCamCalculate(arg2, new PointXYR(currentDownTPPos[0], currentDownTPPos[1], currentDownTPPos[3]), ref _filmDownInUpProductCamRuler);
            _suckerInUpProductCenter = SuckerCenterPosUpProductConverter.GetRotationCenter(new InsPoint(currentDownTPPos[0], currentDownTPPos[1]));
            this._isDownFilmCamAlgorExcuted = true;
            Debug.WriteLine($"{this.DisplayName} Fly下相机拍膜计算结束");
        }

        private void UpProductCamera_ImageCallBackEvent(object arg1, MImage arg2)
        {
            Debug.WriteLine($"{this.DisplayName} Fly上相机拍产品计算开始");
            // 拍照位置、飞拍时为锁存位置
            var tpPos = this.UpTPProductPosxyz.GetPosXYZ();
            UpProductCamCalculate(arg2, new PointXYR(tpPos[0], tpPos[1], 0), out productPos);
            this._isUpProductCamAlgorExcuted = true;
            Debug.WriteLine($"{this.DisplayName} Fly上相机拍产品计算结束");
        }


        #endregion

        #region 贴膜测试

        public bool TestAttachFilm()
        {
            bool rtn = true;
            if (IsDownFilmCamAlgorExcuteSucceed)
            {

                if (rtn) rtn &= MoveToTragetXYR(AttchFilmTestResultPosxyr.AxisList[0].Pos, AttchFilmTestResultPosxyr.AxisList[1].Pos,
                         AttchFilmTestResultPosxyr.AxisList[2].Pos);
                if (rtn) rtn &= MoveTo(AxisZ, AtachFilmZPos.Value);

                Thread.Sleep(InPosWaitTime);
                //吹气
                if (rtn) rtn &= this.BlowEvent.Invoke();

                if (rtn) rtn &= MoveTo(AxisZ, this.DownTPFilmPosxyzr.AxisList[2].Pos);
            }

            return rtn;
        }
        public void TestAttachUpProductCamCalculate()
        {
            MoveTo(this.AttchFilmTestPosxyr);
            Thread.Sleep(InPosWaitTime);
            MImage upProductImage = UpProductCamera.GetOneImage();

            // 拍照位置、飞拍时为锁存位置
            var tpPos = GetCurrentPosXYR();
            AttachTestUpProductAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            AttachTestUpProductAlgorParam.IsConverter.Value = true;
            AttachTestUpProductAlgorParam.IsFushionConverter.Value = false;
            AttachTestUpProductAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            productPos = new PointXYR();
            double centerXProduct = 0, centerYProduct = 0, phiProduct = 0;
            this.IsUpProductCamAlgorExcuteSucceed = true;
            Application.Current.Dispatcher.Invoke(() =>
            {
                AttachTestUpProductAlgorParam.GetFeaturePoint(HUpProductCamWindow, upProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXProduct, out centerYProduct, out phiProduct);

            });

            if (centerXProduct == 0 && centerYProduct == 0 && phiProduct == 0)
            {

            }

            productPos = new PointXYR(centerXProduct, centerYProduct, phiProduct);
            HOperatorSet.TupleDeg(phiProduct, out HTuple deg);
            AttchFilmTestVerifiyResultPosxyr.SetXYZ(centerXProduct, centerYProduct, deg.D);
            double xoffset = centerXProduct - this.AttchFilmTestPosxyr.GetX();
            double yoffset = centerYProduct - this.AttchFilmTestPosxyr.GetY();
            double phioffset = deg.D - this.AttchFilmTestPosxyr.GetZ();
            Debug.WriteLine($"贴膜偏差：x:{xoffset},y:{yoffset},phi:{phioffset}");
            this._currentAttachProsessData.LogAttachCheckOffsetX = xoffset;
            this._currentAttachProsessData.LogAttachCheckOffsetY = yoffset;
            this._currentAttachProsessData.LogAttachCheckOffsetR = phioffset;

            if (IsAttachFilmTestMode) this.LogAttachProsessDataList.Add(_currentAttachProsessData);
            IsAttachFilmTestMode = false;
        }
        public void TestAttachTPAndCalculate()
        {
            IsAttachFilmTestMode = true;
            //下视觉拍膜
            MoveTo(this.DownTPFilmPosxyzr);
            DownFilmCamSnapAndCalculate(out _filmDownInUpProductCamRuler, out _currentDownTPPos, out _suckerInUpProductCenter);

            if (IsDownFilmCamAlgorExcuteSucceed)
            {
                //currentattachPos = GetCurrentPosXYR();
                ////计算膜绕旋转中心旋转到产品角度的产品中心坐标
                List<double> points = this.AttchFilmTestPosxyr.GetPosXYZ();
                HOperatorSet.TupleRad(points[2], out HTuple rad);
                PointXYR testPoint = new PointXYR(points[0], points[1], rad);
                CalculateAttachPoint(_filmDownInUpProductCamRuler, _currentDownTPPos, _suckerInUpProductCenter, testPoint, out attachPoint);
                this.AttchFilmTestResultPosxyr.SetXYZ(attachPoint.X, attachPoint.Y, attachPoint.R);
            }
        }

        //private void CalculateAttachPoint(PointXYR filmDownInUpProductCamRuler, PointXYR currentDownTPPos, InsPoint suckerRatationCenter, PointXYR productPos, PointXYR currentattachPos, out PointXYR pointXYR)
        //{
        //    double angleOffset = productPos.R - filmDownInUpProductCamRuler.R;
        //    HOperatorSet.TupleDeg(productPos.R, out HTuple deg1);
        //    HOperatorSet.TupleDeg(filmDownInUpProductCamRuler.R, out HTuple deg2);
        //    HOperatorSet.TupleDeg(angleOffset, out HTuple deg3);
        //    PointF filmCenterPoint = MHalcon.GetRotatePointByOnePoint(new PointF(suckerRatationCenter.x, suckerRatationCenter.y),
        //           new PointF((float)filmDownInUpProductCamRuler.X, (float)filmDownInUpProductCamRuler.Y), angleOffset);

        //    当前膜的位置
        //    double filmx = filmCenterPoint.X + (currentattachPos.X - currentDownTPPos.X);
        //    double filmy = filmCenterPoint.Y + (currentattachPos.Y - currentDownTPPos.Y);

        //    贴附位置

        //    double attachx = currentattachPos.X + productPos.X - filmx;
        //    double attachy = currentattachPos.Y + productPos.Y - filmy;
        //    HOperatorSet.TupleDeg(angleOffset, out HTuple deg);
        //    double attachr = currentDownTPPos.R - deg.D;
        //    deg.Dispose();

        //    pointXYR = new PointXYR(attachx, attachy, attachr);
        //}


        //private void CalSuckFilmPos(double centerX, double centerY, double phi, out PointXYR suckFilmpointXYR)
        //{

        //    InsPoint filmRulerPos = new InsPoint(centerX, centerY, phi);

        //    //计算时停止位置
        //    var currentPos = GetCurrentPosXYR();
        //    PointXYR suckerPos = SuckerCenterPosUpFilmConverter.GetGeometryCenterByCurrentPos(currentPos, phi, true);
        //    PointXYR suckOffset = new PointXYR(filmRulerPos.x - suckerPos.X, filmRulerPos.y - suckerPos.Y, suckerPos.R);

        //    PointF suckFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
        //        new PointF((float)SuckFilmManuelOffsetX.Value, (float)SuckFilmManuelOffsetY.Value),
        //        -suckerPos.R);

        //    double suckFilmx, suckFilmy, suckFilmr;
        //    suckFilmx = suckOffset.X + currentPos.X + suckFilmManuelOffset.X;
        //    suckFilmy = suckOffset.Y + currentPos.Y + suckFilmManuelOffset.Y;
        //    HOperatorSet.TupleDeg(suckOffset.R, out HTuple deg);
        //    suckFilmr = -deg.D;//和旋转轴镜像
        //    deg.Dispose();
        //    suckFilmpointXYR = new PointXYR(suckFilmx, suckFilmy, suckFilmr);
        //}

        #endregion


        private bool SetCompareTrigAndStart(short comUpProductCamPortNo, short comPulseWidth, List<double> comDownFilmCampos)
        {
            bool rtn = true;
            PosCompareParam posUpProductCamCompareParam = new PosCompareParam
            {
                CompPortNo = comUpProductCamPortNo,
                CompPulseWidth = comPulseWidth
            };
            rtn &= this.MotionCard.SetPosCompareParam(posUpProductCamCompareParam);
            rtn &= this.MotionCard.SetSingleAxisCompareData(comUpProductCamPortNo, AxisY, comDownFilmCampos, new List<double>());
            rtn &= this.MotionCard.PosCompareStart(comUpProductCamPortNo);
            return rtn;
        }

        public bool MoveToSafeZ()
        {
            if (MotionCard != null)
            {
                return MoveTo(AxisZ, ZSafePos.Value);
            }
            else return false;
        }

        public void MoveToAttachFilmZ()
        {
            if (MotionCard != null)
            {
                MoveTo(AxisZ, AtachFilmZPos.Value);
            }
        }

        public void MoveToSuckFilmZ()
        {
            if (MotionCard != null)
            {
                MoveTo(AxisZ, SuckFilmZPos.Value);
            }
        }

        public void MoveToTragetXY(double x, double y, out double xout, out double yout)
        {
            xout = 0;
            yout = 0;
            if (MotionCard != null)
            {
                List<double> pos = new List<double> { x, y };
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
                MotionCard.Move(axes, pos, _vel, _acc, EMoveMode.Abs);
                System.Threading.Thread.Sleep(InPosWaitTime);
                if (MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> posOut))
                {
                    if (posOut.Count == 2)
                    {
                        xout = posOut[0];
                        yout = posOut[1];
                    }
                }
            }
        }

        public void MoveToTragetXYZ(double x, double y, double z)
        {
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisZ };
                List<double> pos = new List<double> { x, y, z };
                MotionCard.Move(axes, pos, _vel, _acc, EMoveMode.Abs);
            }
        }

        public void MoveToTragetXYZR(double x, double y, double z, double r)
        {
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisZ, AxisR };
                List<double> pos = new List<double> { x, y, z, r };
                MotionCard.Move(axes, pos, _vel, _acc, EMoveMode.Abs);
            }
        }
        public bool MoveToTragetXYR(double x, double y, double r)
        {
            WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisR };
                List<double> pos = new List<double> { x, y, r };
                return MotionCard.Move(axes, pos, _vel, _vel / _accTime, EMoveMode.Abs);
            }

            return false;
        }

        public (float x, float y) GetCurrentPosXY()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> posOut);
                if (posOut.Count == 2)
                {
                    return (Convert.ToSingle(posOut[0]), Convert.ToSingle(posOut[1]));
                }
            }
            return (0, 0);
        }

        public double GetAxisPos(AxisBase axisBase)
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { axisBase }, out List<double> posOut);
                if (posOut.Count == 1)
                {
                    return posOut[0];
                }
            }
            return 0;
        }

        public PointXYR GetCurrentPosXYR()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY, AxisR }, out List<double> posOut);
                if (posOut.Count == 3)
                {
                    return new PointXYR(posOut[0], posOut[1], posOut[2]);
                }
            }
            return new PointXYR();
        }

        public void SaveAttachProsessData()
        {

           string fileName = LogHelper.Path + $"贴装过程数据{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();
            LogOffsetStrHead = new List<string>() {  };
            logs.Add("时间,序号,吸膜补偿X, 吸膜补偿Y, 吸膜补偿R, 吸膜精度X, 吸膜精度Y, 吸膜精度R, 贴膜补偿X, 贴膜补偿Y, 贴膜补偿R, 贴膜精度补偿X, 贴膜精度补偿Y, 贴膜精度补偿R");
            for (int i = 0; i < this.LogAttachProsessDataList.Count; i++)
            {
                var data = this.LogAttachProsessDataList[i];
                logs.Add($"{data.CurrentDateTime},{data.Index}," +
                    $"{data.LogSuckFilmOffsetX},{data.LogSuckFilmOffsetY},{data.LogSuckFilmOffsetR}," +
                    $"{data.LogSuckFilmCheckOffsetX},{data.LogSuckFilmCheckOffsetY},{data.LogSuckFilmCheckOffsetR}," +
                    $"{data.LogAttachFilmOffsetX},{data.LogAttachFilmOffsetY},{data.LogAttachFilmOffsetR}," +
                    $"{data.LogAttachCheckOffsetX},{data.LogAttachCheckOffsetY},{data.LogAttachCheckOffsetR},");
            }
            
            LogHelper.WriteFile(logs, fileName);
        }

        public override void Stop()
        {
            if (this.IsEnbleFlySnap.Value)
            {
                this.MotionCard.StopCoord(this._coordNumb);
            }
            base.Stop();
        }

        public void ClearAttachProsessData()
        {
            this.LogAttachProsessDataList.Clear();
            _currentAttachProsessDataIndex = 0;
        }

        public void GetCurrentImage()
        {
            try
            {
                if (this.CurrentCam != null)
                {
                    this.CurrentImage = new HImage(this.CurrentCam.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
                }
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
        }

        public bool SetHardWareParam()
        {
            bool rtn = true;
            rtn &= this.UpFilmCameraCommmonParam.SetCommonParamToCamera(UpFilmCamera);
            rtn &= this.DownFilmCameraCommmonParam.SetCommonParamToCamera(DownFilmCamera);
            rtn &= this.UpProductCameraCommmonParam.SetCommonParamToCamera(UpProductCamera);
            return rtn;
        }

        public bool SetAlgorParam()
        {
            bool rtn = true;
            this.UpFilmCamAlgorParam.SetHalconAlgorParam();
            this.DownFilmCamAlgorParam.SetHalconAlgorParam();
            this.UpProductCamAlgorParam.SetHalconAlgorParam();
            return rtn;
        }

    }


    public enum TriggerPort
    {
        UpFilmCam = 0,
        DownFilmCam = 1,
        Laser = 2,
        UpProductCam = 3,
    }

    public class SuckFilmProsessData
    {
        public int Index;
        public double LogFilmX { get; set; }
        public double LogFilmY { get; set; }
        public double LogFilmR { get; set; }
        public double LogSuckFilmOffsetX { get; set; }
        public double LogSuckFilmOffsetY { get; set; }
        public double LogSuckFilmOffsetR { get; set; }

        public double LogSuckFilmCheckOffsetX { get; set; }
        public double LogSuckFilmCheckOffsetY { get; set; }
        public double LogSuckFilmCheckOffsetR { get; set; }
    }

    public class AttachProsessData
    {
        public string CurrentDateTime => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public int Index;
        public double LogFilmX { get; set; }
        public double LogFilmY { get; set; }
        public double LogFilmR { get; set; }
        public double LogSuckFilmOffsetX { get; set; }
        public double LogSuckFilmOffsetY { get; set; }
        public double LogSuckFilmOffsetR { get; set; }

        public double LogSuckFilmCheckOffsetX { get; set; }
        public double LogSuckFilmCheckOffsetY { get; set; }
        public double LogSuckFilmCheckOffsetR { get; set; }

        public double LogAttachFilmOffsetX { get; set; }
        public double LogAttachFilmOffsetY { get; set; }
        public double LogAttachFilmOffsetR { get; set; }

        public double LogAttachCheckOffsetX { get; set; }
        public double LogAttachCheckOffsetY { get; set; }
        public double LogAttachCheckOffsetR { get; set; }

    }

}
