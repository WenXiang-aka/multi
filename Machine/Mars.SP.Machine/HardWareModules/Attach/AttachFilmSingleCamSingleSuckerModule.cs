using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine.HardWareModules;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using MaterialDesignThemes.Wpf.Converters.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class AttachFilmSingleCamSingleSuckerModule : AttachFilmModule
    {

        #region Algorithm Param

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new AttachFilmSingleCamSingleSuckerModuleDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HTPFilmCamWindow;

        [XmlIgnore]
        public HWindow HTPProductCamWindow;

        [XmlIgnore]
        public HWindow HCheckAttachCamWindow;

        [XmlIgnore]
        public string TPFilmCamAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPFilmCam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }


        [XmlIgnore]
        public string TPFilmCamAlgorParamModelPath=> Path.Combine(TPFilmCamAlgorParamPath, this.MHalcon.ModelFileName);

        [XmlIgnore]
        public string TPProductCamAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPProductCam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string TPProductCamAlgorParamModelPath => Path.Combine(TPProductCamAlgorParamPath, this.MHalcon.ModelFileName);

        [XmlIgnore]
        public string CheckCamAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "CheckCam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string CheckAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(CheckCamAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }

        [XmlIgnore]
        public CoordConverterHalcon TPFilmCamConverter;
        [XmlIgnore]
        public CoordConverterHalcon TPProductCamConverter;
        [XmlIgnore]
        public CoordConverterHalcon CheckAttachCamConverter;
        public AlgorithmGetRectCenter TPFilmCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter TPProductCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter CheckAttachCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();

        [Browsable(true)]
        public string TPFilmCamConverterName { get; set; } = "FilmTPCameraCalib";
        [Browsable(true)]
        public string TPProductCamConverterName { get; set; } = "FilmTPCameraCalib";
        [Browsable(true)]
        public string CheckAttachCamConverterName { get; set; } = "FilmCheckCameraCalib";

        public CameraCommmonParam TPFilmCameraCommmonParam { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam TPProductCameraCommmonParam { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam CheckAttachCameraCommmonParam { get; set; } = new CameraCommmonParam();

        #endregion

        #region 硬件名称

        [Browsable(true)]
        [DisplayName("膜定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string TPFilmCameraName { get; set; } = "FilmUpCamera";

        [Browsable(true)]
        [DisplayName("产品定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string TPProductCameraName { get; set; } = "FilmUpCamera";

        [Browsable(true)]
        [DisplayName("检测相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string CheckAttachFilmCameraName { get; set; } = "FilmUpCamera";

        #endregion

        [XmlIgnore]
        public CameraBase TPFilmCamera { get; set; }
        [XmlIgnore]
        public CameraBase TPProductCamera { get; set; }

        [XmlIgnore]
        public CameraBase CheckAttachFilmCamera { get; set; }

        [Browsable(true)]
        [DisplayName("真空吸模块名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetSuckerModuleNames",
            WindowTitle = "模块选择")]
        public string SuckerModuleName { get; set; }

        private SuckerModule _suckerModule = new SuckerModule();
        [XmlIgnore]
        public SuckerModule SuckerModule
        {
            get => _suckerModule;
            set => _suckerModule = value;
        }


        public AxisPosCollection CamTPFilmPosxyzr { get; set; } = new AxisPosCollection() { PosName = "膜定位位置", AxisNum = 3 };
        public AxisPosCollection CamTPProductPosxyzr { get; set; } = new AxisPosCollection() { PosName = "产品定位位置", AxisNum = 3 };
        public AxisPosCollection AttachFilmPosxyr { get; set; } = new AxisPosCollection() { PosName = "贴膜位置" };
        public AxisPosCollection CheckAttachFilmPosxyzr { get; set; } = new AxisPosCollection() { PosName = "复检位置" };

        public PointXYR AttachPos;

        private PointXYR _checkAttachFilmOffset;
        public PointXYR CheckAttachFilmOffset
        {
            get => _checkAttachFilmOffset;
            set => UpdateProperty(ref _checkAttachFilmOffset, value);
        }

        [ShowParameter(Category = CategoryCommon, Order = 10)]
        public ParamDataItemBool IsUseCam { get; set; } = new ParamDataItemBool { Label = "是否使用相机", Value = true };

        [ShowParameter(Category = CategoryAttach, Order = 100)]
        public ParamDataItenNum AttachOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "贴附偏差阈值X", DecimalPlaces = 3, Min = 0, Value = 0.3 };

        [ShowParameter(Category = CategoryAttach, Order = 101)]
        public ParamDataItenNum AttachOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "贴附偏差阈值Y", DecimalPlaces = 3 ,Min = 0, Value = 0.3 };

        [ShowParameter(Category = CategoryAttach, Order = 102)]
        public ParamDataItenNum AttachOffsetThresholdR { get; set; } = new ParamDataItenNum { Label = "贴附偏差阈值R", DecimalPlaces = 3, Min = 0, Value = 0.3 };

        [ShowParameter(Category = CategoryAttach, Order = 103)]
        [XmlIgnore]
        public ParamDataItemBool IsAttachOffsetOK { get; set; } = new ParamDataItemBool { Label = "贴附偏移结果", IsReadOnly = true };

        //public ParamDataItemBool IsFixedTPCam { get; set; } = new ParamDataItemBool { Label = "固定定位相机", Value = false };
        #region 膜位置参数

        [ShowParameter(Category = CategoryTPFilm, Order = 100)]
        public ParamDataItenNum FilmPosBaseX { get; set; } = new ParamDataItenNum { Label = "膜基准位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPFilm, Order = 101)]
        public ParamDataItenNum FilmPosBaseY { get; set; } = new ParamDataItenNum { Label = "膜基准位置", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryTPFilm, Order = 102)]
        public ParamDataItenNum FilmOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "膜偏差阈值X", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPFilm, Order = 103)]
        public ParamDataItenNum FilmOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "膜偏差阈值Y", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPFilm, Order = 104)]
        public ParamDataItenNum FilmOffsetX { get; set; } = new ParamDataItenNum { Label = "膜偏移X", DecimalPlaces = 3, IsReadOnly = true };
      
        [ShowParameter(Category = CategoryTPFilm, Order = 105)]
        public ParamDataItenNum FilmOffsetY { get; set; } = new ParamDataItenNum { Label = "膜偏移Y", DecimalPlaces = 3, IsReadOnly = true };

        #endregion

        #region 产品位置参数

        [ShowParameter(Category = CategoryTPProduct, Order = 100)]
        public ParamDataItenNum ProdutPosBaseX { get; set; } = new ParamDataItenNum { Label = "产品基准位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPProduct, Order = 101)]
        public ParamDataItenNum ProdutPosBaseY { get; set; } = new ParamDataItenNum { Label = "产品基准位置", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryTPProduct, Order = 102)]
        public ParamDataItenNum ProdutOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "产品偏差阈值X", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPProduct, Order = 103)]
        public ParamDataItenNum ProdutOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "产品偏差阈值Y", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryTPProduct, Order = 104)]
        public ParamDataItenNum ProdutOffsetX { get; set; } = new ParamDataItenNum { Label = "产品偏移X", DecimalPlaces = 3, IsReadOnly = true };
        [ShowParameter(Category = CategoryTPProduct, Order = 105)]
        public ParamDataItenNum ProdutOffsetY { get; set; } = new ParamDataItenNum { Label = "产品偏移Y", DecimalPlaces = 3, IsReadOnly = true };

        #endregion

        [ShowParameter(Category = CategoryAttach, Order = 1)]
        public ParamDataItenNum AttachFilmManuelOffsetX { get; set; } = new ParamDataItenNum { Label = "贴膜补偿X", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryAttach, Order = 2)]
        public ParamDataItenNum AttachFilmManuelOffsetY { get; set; } = new ParamDataItenNum { Label = "贴膜补偿Y", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryAttach, Order = 3)]
        public ParamDataItenNum AttachFilmManuelOffsetR { get; set; } = new ParamDataItenNum { Label = "贴膜补偿R", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryAttach, Order = 4)]
        public ParamDataItemInt BlowTime { get; set; } = new ParamDataItemInt { Label = "吹气时间(ms)", Value = 100 };
        [ShowParameter(Category = CategoryAttach, Order = 5)]
        public ParamDataItemBool IsReCheck { get; set; } = new ParamDataItemBool { Label = "复检" };
        [ShowParameter(Category = CategoryAttach, Order = 6)]
        public ParamDataItemBool IsPasud { get; set; } = new ParamDataItemBool { Label = "贴膜暂停", Value = false };
        [ShowParameter(Category = CategoryAttach, Order = 7)]
        public ParamDataItemBool IsInvertR { get; set; } = new ParamDataItemBool { Label = "R轴方向" };

        [XmlIgnore]
        public ParamDataAndCommandItemCollection TPFilmDataAndCommandItem { get; set; }
        [XmlIgnore]
        public ParamDataAndCommandItemCollection TPProductDataAndCommandItem { get; set; }
        [XmlIgnore]
        public ParamDataAndCommandItemCollection AttachDataAndCommandItem { get; set; }
        [XmlIgnore]
        public ParamDataAndCommandItemCollection CheckAttachDataAndCommandItem { get; set; }


        [XmlIgnore]
        public bool IsUpFilmCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsProductCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsFilmSuckSucceed = false;
        public override bool Create()
        {
            CamTPFilmPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            CamTPProductPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            AttachFilmPosxyr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            CheckAttachFilmPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            return base.Create();
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                IDevice cam0 = devices.FirstOrDefault(d => d.Name == TPFilmCameraName);
                TPFilmCamera = cam0 as CameraBase;
                if (TPFilmCamera == null)
                    throw new ArgumentNullException(nameof(TPFilmCamera), "TPFilmCamera cannot be null.");

                IDevice cam1 = devices.FirstOrDefault(d => d.Name == TPProductCameraName);
                TPProductCamera = cam1 as CameraBase;
                if (TPProductCamera == null)
                    throw new ArgumentNullException(nameof(TPProductCamera), "TPProductCamera cannot be null.");

                IDevice cam2 = devices.FirstOrDefault(d => d.Name == CheckAttachFilmCameraName);
                CheckAttachFilmCamera = cam2 as CameraBase;
                if (CheckAttachFilmCamera == null)
                    throw new ArgumentNullException(nameof(CheckAttachFilmCamera), "CheckSuckFilmCamera cannot be null.");

                List<CameraBase> cameraBases = new List<CameraBase>();
                cameraBases.Add(TPFilmCamera);
                cameraBases.Add(TPProductCamera);
                cameraBases.Add(CheckAttachFilmCamera);
                CameraBaseList.AddRange(cameraBases.Distinct());
            }

            return rtn;
        }

        public override bool Initialize()
        {
            base.Initialize();

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.TPFilmDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "膜定位相机参数操作", CategoryTPFilm);
            this.TPProductDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "产品定位相机参数操作", CategoryTPProduct);
            this.AttachDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "贴膜参数操作", CategoryAttach);
            this.CheckAttachDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "贴膜检测参数操作", CategoryCheckAttach);

            this.HardwareModuleBaseList.Clear();
            this.SuckerModule = ModuleManager.Instance.GetModuleByName(this.SuckerModuleName) as SuckerModule;
            this.HardwareModuleBaseList.Add(SuckerModule);
            this.HardWaresAndParams.AxisPosCollections.Add(CamTPFilmPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(CamTPProductPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(AttachFilmPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(CheckAttachFilmPosxyzr);

            CamTPFilmPosxyzr.AxisList[0].Axis = this.AxisX;
            CamTPFilmPosxyzr.AxisList[1].Axis = this.AxisY;
            CamTPFilmPosxyzr.AxisList[2].Axis = this.AxisZ;
            CamTPFilmPosxyzr.AxisList[3].Axis = this.AxisR;

            CamTPProductPosxyzr.AxisList[0].Axis = this.AxisX;
            CamTPProductPosxyzr.AxisList[1].Axis = this.AxisY;
            CamTPProductPosxyzr.AxisList[2].Axis = this.AxisZ;
            CamTPProductPosxyzr.AxisList[3].Axis = this.AxisR;

            AttachFilmPosxyr.AxisList[0].Axis = this.AxisX;
            AttachFilmPosxyr.AxisList[1].Axis = this.AxisY;
            AttachFilmPosxyr.AxisList[2].Axis = this.AxisR;

            CheckAttachFilmPosxyzr.AxisList[0].Axis = this.AxisX;
            CheckAttachFilmPosxyzr.AxisList[1].Axis = this.AxisY;
            CheckAttachFilmPosxyzr.AxisList[2].Axis = this.AxisZ;
            CheckAttachFilmPosxyzr.AxisList[3].Axis = this.AxisR;


            InitializeConverter();
            InitializeCamAlgor();

            if (!CameraAndConverterDic.ContainsKey(TPFilmCamera)) CameraAndConverterDic.Add(TPFilmCamera, TPFilmCamConverter);
            if (!CameraAndConverterDic.ContainsKey(TPProductCamera)) CameraAndConverterDic.Add(TPProductCamera, TPProductCamConverter);
            if (!CameraAndConverterDic.ContainsKey(CheckAttachFilmCamera)) CameraAndConverterDic.Add(CheckAttachFilmCamera, CheckAttachCamConverter);

            return true;
        }

        private void InitializeConverter()
        {
            TPFilmCamConverter = new CoordConverterHalcon();
            TPFilmCamConverter.Initialize(TPFilmCamConverterName.Trim());;

            TPProductCamConverter = new CoordConverterHalcon();
            TPProductCamConverter.Initialize(TPProductCamConverterName.Trim());

            CheckAttachCamConverter = new CoordConverterHalcon();
            CheckAttachCamConverter.Initialize(CheckAttachCamConverterName.Trim());
        }
        private void InitializeCamAlgor()
        {
            TPFilmCamAlgorParam.AlgorParamPath = TPFilmCamAlgorParamPath;
            TPFilmCamAlgorParam.MHalcon = new MHalcon();
            TPFilmCamAlgorParam.SelfConverterHalcon = TPFilmCamConverter;
            TPFilmCamAlgorParam.Initialize();

            TPProductCamAlgorParam.AlgorParamPath = TPProductCamAlgorParamPath;
            TPProductCamAlgorParam.MHalcon = new MHalcon();
            TPProductCamAlgorParam.SelfConverterHalcon = TPProductCamConverter;
            TPProductCamAlgorParam.Initialize();

            CheckAttachCamAlgorParam.AlgorParamPath = CheckCamAlgorParamPath;
            CheckAttachCamAlgorParam.MHalcon = new MHalcon();
            CheckAttachCamAlgorParam.SelfConverterHalcon = CheckAttachCamConverter;
            CheckAttachCamAlgorParam.Initialize();
        }

        public virtual bool MoveCameraTPFilmPos()
        {
            bool rtn = false;
            rtn = MoveToCameraTPFilmZ();
            if (rtn) rtn = MoveTo(this.CamTPFilmPosxyzr);
            return rtn;
        }

        public override bool CameraTPFilm(bool isMove = true)
        {
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= MoveCameraTPFilmPos();
            }

            if (!this.IsUseCam.Value)
            {
                FilmCurrentPiontxyr = new PointXYR(this.FilmPosBaseX.Value, this.FilmPosBaseY.Value, 0);
                this.IsProductCamAlgorExcuteSucceed = true;
                return true;
            }


            rtn &= this.TPFilmCameraCommmonParam.SetCommonParamToCamera(TPFilmCamera);
            int num = TPFilmCamAlgorParam.IsManualAction ? 1 : this._errExTimes;

            if (rtn)
            {
                for (int i = 0; i < num; i++)
                {
                    if (this.StateType == StateType.Stoped) return false;
                    //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                    Thread.Sleep(InPosWaitTime);

                    string camName = this.DisplayName + "吸膜拍膜相机";
                    var cam = TPFilmCamera;
                    MImage upFilmImage = GetImage(i, camName, cam);
                    if (upFilmImage == null)
                        continue;

                    if (upFilmImage != null)
                    {
                        //拍照位置、飞拍时为锁存位置
                        FilmTPPiontxyr = GetCurrentPosXYR();

                        TPFilmCamCalculate(upFilmImage, FilmTPPiontxyr, out FilmCurrentPiontxyr);
                        if (this.IsUpFilmCamAlgorExcuteSucceed)
                        {
                            this.FilmOffsetX.Value = FilmCurrentPiontxyr.X - this.FilmPosBaseX.Value;
                            this.FilmOffsetY.Value = FilmCurrentPiontxyr.Y - this.FilmPosBaseY.Value;
                            break;
                        }
                    }
                }
            }

            return rtn;
        }

        public PointXYR FilmTPPiontxyr;
        public PointXYR FilmCurrentPiontxyr;
        public PointXYR FilmAfterRotatePiontxyr;
        public PointXYR ProductPointxyr;

        private void TPFilmCamCalculate(MImage tpFilmImage, PointXYR tpPos, out PointXYR filmPiontxyr)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(tpFilmImage, this.DisplayName + "tpFilm" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPFilmCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            TPFilmCamAlgorParam.IsConverter.Value = true;
            TPFilmCamAlgorParam.IsFushionConverter.Value = false;
            TPFilmCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            filmPiontxyr = new PointXYR();
            double centerX = 0;
            double centerY = 0;
            double phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsUpFilmCamAlgorExcuteSucceed = true;

            Application.Current.Dispatcher.Invoke(() =>
            {
                TPFilmCamAlgorParam.GetFeaturePoint(HTPFilmCamWindow, tpFilmImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(tpFilmImage, this.DisplayName + "NGtpFilm" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                tpFilmImage.Bitmap.Dispose();
                this.IsUpFilmCamAlgorExcuteSucceed = false;
                return;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }

            filmPiontxyr = new PointXYR(centerX, centerY, phi);
        }

        public virtual bool MoveToTPProductPos()
        {
            return MoveTo(this.CamTPFilmPosxyzr);
        }

        public override bool CameraTPProduct(bool isMove = true)
        {
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= MoveToTPProductPos();
            }

            if (!this.IsUseCam.Value)
            {
                ProductPointxyr = new PointXYR(this.ProdutPosBaseX.Value, this.ProdutPosBaseY.Value, 0);
                this.IsProductCamAlgorExcuteSucceed = true;
                return true;
            }

            rtn &= this.TPProductCameraCommmonParam.SetCommonParamToCamera(TPProductCamera);
            int num = TPProductCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                if (this.StateType == StateType.Stoped) return false;
                //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                Thread.Sleep(InPosWaitTime);

                string camName = this.DisplayName + "拍产品相机";
                var cam = TPProductCamera;
                MImage upProductImage = GetImage(i, camName, cam);
                if (upProductImage == null)
                    continue;

                if (upProductImage != null)
                {  //拍照位置、飞拍时为锁存位置
                    var tpPos = GetCurrentPosXYR();

                    TPProductCamCalculate(upProductImage, tpPos, out ProductPointxyr);
                    if (this.IsProductCamAlgorExcuteSucceed)
                    {
                        this.ProdutOffsetX.Value = this.ProdutPosBaseX.Value - ProductPointxyr.X;
                        this.ProdutOffsetY.Value = this.ProdutPosBaseY.Value - ProductPointxyr.Y;
                        break;
                    } 
                }
            }
            if (!this.Parent.IsAutoRun.Value) rtn &= CalculateAttachPos();
            return rtn;
        }

        private void TPProductCamCalculate(MImage tpProductImage, PointXYR tpPos, out PointXYR filmPiontxyr)
        {
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(tpProductImage, this.DisplayName + "tpProduct" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPProductCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            TPProductCamAlgorParam.IsConverter.Value = true;
            TPProductCamAlgorParam.IsFushionConverter.Value = false;
            TPProductCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            filmPiontxyr = new PointXYR();
            double centerX = 0;
            double centerY = 0;
            double phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsProductCamAlgorExcuteSucceed = true;

            Application.Current.Dispatcher.Invoke(() =>
            {
                TPProductCamAlgorParam.GetFeaturePoint(HTPProductCamWindow, tpProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                SaveImg(tpProductImage, this.DisplayName + "NGtpProduct" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
                tpProductImage.Bitmap.Dispose();
                this.IsProductCamAlgorExcuteSucceed = false;
                return;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }

            filmPiontxyr = new PointXYR(centerX, centerY, phi);
        }

        public virtual PointF CalculateFilmRotationCenterPointPoint(double offsetR)
        {
            return MHalcon.GetRotatePointByOnePointAbs(new PointF((float)FilmTPPiontxyr.X, (float)FilmTPPiontxyr.Y),
              new PointF((float)FilmCurrentPiontxyr.X, (float)FilmCurrentPiontxyr.Y), offsetR);
        }

        private bool CalculateAttachPos()
        {
            double offsetR = this.ProductPointxyr.R - this.FilmCurrentPiontxyr.R;
            if (this.IsInvertR.Value) offsetR = -offsetR;
            PointF filmRotationCenterPoint = CalculateFilmRotationCenterPointPoint(offsetR);

            HOperatorSet.TupleRad(AttachFilmManuelOffsetR.Value, out HTuple manuelOffsetRad);
            PointF attachFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
             new PointF((float)AttachFilmManuelOffsetX.Value, (float)AttachFilmManuelOffsetY.Value),
             manuelOffsetRad);

            // 贴附位置
            double attachx = FilmTPPiontxyr.X + (ProductPointxyr.X - filmRotationCenterPoint.X) + attachFilmManuelOffset.X;
            double attachy = FilmTPPiontxyr.Y + (ProductPointxyr.Y - filmRotationCenterPoint.Y) + attachFilmManuelOffset.Y;


            HOperatorSet.TupleDeg( offsetR, out HTuple deg);
            //HOperatorSet.TupleRad(offsetR, out HTuple rad);
            double attachr = AttachFilmManuelOffsetR.Value + deg + FilmTPPiontxyr.R;
            deg.Dispose();
            //rad.Dispose();
            //HOperatorSet.TupleDeg(attachr, out HTuple degattachr);

            this.AttachFilmPosxyr.SetXYZ(attachx, attachy, attachr);
            AttachPos = new PointXYR(attachx, attachy, attachr);
            return true;
        }

        public override bool AttachFilm()
        {
            bool rtn = true;
            if (IsUpFilmCamAlgorExcuteSucceed && this.IsProductCamAlgorExcuteSucceed)
            {
                this.Parent.AddInfo("视觉检测成功开始贴膜...");
               /* if (this.Parent.IsAutoRun.Value)*/ rtn &= CalculateAttachPos();
                if (rtn) rtn &= this.MoveToTragetXYR(this.AttachPos.X, this.AttachPos.Y, this.AttachPos.R);

                if (rtn) rtn &= this.MoveToAttachFilmZ();
                Stopwatch swatch = new Stopwatch();
                swatch.Start();
                if (this.IsPasud.Value) this.Parent.ShowWarnMessageBox($"{rtn}{this.DisplayName}贴膜手动暂停!");

                //吹气
                if (rtn) rtn = this.SuckerModule.BlowAction(this.BlowTime.Value);

                if (rtn) rtn = MoveTo(AxisZ, this.ZSafePos.Value);
                this.Parent.AddInfo($"{rtn}{this.DisplayName}贴膜结束。");
                this.IsUpFilmCamAlgorExcuteSucceed = false;
                this.IsProductCamAlgorExcuteSucceed = false;
                rtn = true;
            }
            else
            {
                rtn = false;
            }

            return rtn;
        }

        public override bool CamCheckAttach(bool isMove = true)
        {
          
            bool rtn = true;

            if (rtn && isMove) rtn &= MoveTo(this.CheckAttachFilmPosxyzr);

            if (!this.IsUseCam.Value) return true;

            this.IsAttachOffsetOK.Value = false;
            this.CheckAttachCameraCommmonParam.SetCommonParamToCamera(CheckAttachFilmCamera);

            Thread.Sleep(InPosWaitTime);
            MImage upProductImage = this.GetImage(1, this.DisplayName + "复检相机", this.CheckAttachFilmCamera);

            // 拍照位置、飞拍时为锁存位置
            var tpPos = GetCurrentPosXYR();
            CheckAttachCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            CheckAttachCamAlgorParam.IsConverter.Value = true;
            CheckAttachCamAlgorParam.IsFushionConverter.Value = false;
            CheckAttachCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            var filmPos = new PointXYR();
            double centerXProduct = 0, centerYProduct = 0, phiProduct = 0;
            Application.Current.Dispatcher.Invoke(() =>
            {
                CheckAttachCamAlgorParam.GetFeaturePoint(HCheckAttachCamWindow, upProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXProduct, out centerYProduct, out phiProduct);

            });

            if (centerXProduct == 0 && centerYProduct == 0 && phiProduct == 0)
            {
                rtn = false;
            }


            filmPos = new PointXYR(centerXProduct, centerYProduct, phiProduct);


            double xoffset = centerXProduct - this.ProductPointxyr.X;
            double yoffset = centerYProduct - this.ProductPointxyr.Y;
            double phioffset = phiProduct - this.ProductPointxyr.R;

            HOperatorSet.TupleDeg(phioffset, out HTuple deg);
            Debug.WriteLine($"贴膜偏差：x:{xoffset},y:{yoffset},phi:{deg}");
            this.CheckAttachFilmOffset = new PointXYR(xoffset, yoffset, deg);
            bool xoffsetOK = this.AttachOffsetThresholdX.Value - Math.Abs(xoffset) > 0;
            bool yoffsetOK = this.AttachOffsetThresholdY.Value - Math.Abs(yoffset) > 0;
            bool phioffsetOK = this.AttachOffsetThresholdR.Value - Math.Abs(deg.D) > 0;
            this.IsAttachOffsetOK.Value = xoffsetOK && yoffsetOK && phioffsetOK;
            return rtn;
        }

        [Buttonable("拍膜", Category = CategoryTPFilm,Order =1)]
        public void CameraTPFilmForBtn()
        {
            this.Reset();
            this.CameraTPFilm();
        }

        [Buttonable("移动到拍膜Z", Category = CategoryTPFilm, Order = 2)]
        public void MoveToCameraTPFilmZForBtn()
        {
            this.Reset();
            this.MoveToCameraTPFilmZ();
        }

        [Buttonable("注册膜基准位置", Category = CategoryTPFilm, Order = 3)]
        public void RegisterFilmBasePos()
        {
            this.CameraTPFilmForBtn();
            if (this.IsUpFilmCamAlgorExcuteSucceed)
            {
                this.FilmPosBaseX.Value = FilmCurrentPiontxyr.X;
                this.FilmPosBaseY.Value = FilmCurrentPiontxyr.Y;
                this.Parent.ShowInfoMessageBox("注册膜基准位置成功!");
            }
            else
            {
                this.Parent.ShowInfoMessageBox("注册膜基准位置失败!");
            }
        }

        [Buttonable("拍产品", Category = CategoryTPProduct)]
        public void CameraTPProductForBtn()
        {
            this.Reset();
            this.CameraTPProduct();
           
        }

        [Buttonable("移动到拍产品Z", Category = CategoryTPProduct)]
        public void MoveToCameraTPProductZForBtn()
        {
            this.Reset();
            this.MoveToCameraTPProductZ();
        }

        [Buttonable("注册产品基准位置", Category = CategoryTPProduct, Order = 3)]
        public void RegisterProducBasePos()
        {
            this.CameraTPProductForBtn();
            if (this.IsProductCamAlgorExcuteSucceed)
            {
                this.ProdutPosBaseX.Value = ProductPointxyr.X;
                this.ProdutPosBaseY.Value = ProductPointxyr.Y;
                this.Parent.ShowInfoMessageBox("注册产品基准位置成功!");
            }
            else
            {
                this.Parent.ShowInfoMessageBox("注册产品基准位置失败!");
            }
        }

        [Buttonable("贴膜", Category = CategoryAttach)]
        public void AttachFilmForBtn()
        {
            this.Reset();
            this.AttachFilm();
        }


        [Buttonable("移动到贴膜Z", Category = CategoryAttach)]
        public void MoveToAttachFilmZForBtn()
        {
            this.Reset();
            this.MoveToAttachFilmZ();
        }

        [Buttonable("检测贴膜", Category = CategoryCheckAttach)]
        public void CamCheckAttachForBtn()
        {
            this.Reset();
            this.CamCheckAttach();
        }

        [Buttonable("移动到检测Z", Category = CategoryCheckAttach)]
        public void MoveToCheckAttachFilmZForBtn()
        {
            this.Reset();
            this.MoveToCheckAttachFilmZ();
        }

        public bool MoveToCameraTPFilmZ() => this.MoveTo(this.AxisZ, this.CamTPFilmPosxyzr.GetZ());
        public bool MoveToCameraTPProductZ() => this.MoveTo(this.AxisZ, this.CamTPProductPosxyzr.GetZ());
        public bool MoveToAttachFilmZ() => this.MoveTo(this.AxisZ, this.AttachZPos.Value);
        public bool MoveToCheckAttachFilmZ() => this.MoveTo(this.AxisZ, this.CheckAttachFilmPosxyzr.GetZ());
        public bool SetHardWareParam()
        {
            bool rtn = true;
            rtn &= this.TPFilmCameraCommmonParam.SetCommonParamToCamera(TPFilmCamera);
            rtn &= this.TPProductCameraCommmonParam.SetCommonParamToCamera(TPProductCamera);
            //rtn &= this.CheckAttachCameraCommmonParam.SetCommonParamToCamera(CheckAttachFilmCamera);
            return rtn;
        }

        public bool SetAlgorParam()
        {
            bool rtn = true;
            this.TPFilmCamAlgorParam.SetHalconAlgorParam();
            this.TPProductCamAlgorParam.SetHalconAlgorParam();
            this.CheckAttachCamAlgorParam.SetHalconAlgorParam();
            return rtn;
        }

        [Buttonable("运行", Category = CategoryCommon)]

        public void RunForBtn()
        {
            this.Reset();
            this.SetHardWareParam();
            this.SetAlgorParam();
            this.DoAction();
        }

        public override void DoAction()
        {
            bool rtn = true;
            if (rtn) rtn &= CameraTPFilm();
            if (rtn) rtn &= CameraTPProduct(false);
            if (rtn) rtn &= AttachFilm();
            if (IsReCheck.Value)
            {
                if (rtn) rtn &= CamCheckAttach();
            }
        }

        public void SetHWindow(HWindow tpFilmWindow, HWindow tpProductWindow, HWindow checkAttachWindow)
        {
            this.HTPFilmCamWindow = tpFilmWindow;
            this.HTPProductCamWindow= tpProductWindow;
            this.HCheckAttachCamWindow = checkAttachWindow;
        }
    }
}
