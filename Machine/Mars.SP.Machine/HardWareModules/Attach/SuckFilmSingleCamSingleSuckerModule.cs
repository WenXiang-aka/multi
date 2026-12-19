using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using static Unity.Storage.RegistrationSet;

namespace Mars.SP.Machine
{
    public class SuckFilmSingleCamSingleSuckerModule : SuckFilmModule
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new SuckFilmSingleCamSingleSuckerModuleDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        #region Algorithm Param
        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HTPFilmCamWindow;
        [XmlIgnore]
        public HWindow HCheckFilmCamWindow;

        [XmlIgnore]
        public string TPCamAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "TPCam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string TPCamAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(TPCamAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }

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
        public CoordConverterHalcon CheckFilmCamConverter;
        public AlgorithmGetRectCenter TPFilmCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter CheckFilmCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();

        [Browsable(true)]

        public string TPFilmCamConverterName { get; set; } = "FilmTPCameraCalib";
        [Browsable(true)]
        public string CheckFilmCamConverterName { get; set; } = "FilmCheckCameraCalib";

        public CameraCommmonParam TPFilmCameraCommmonParam { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam CheckFilmCameraCommmonParam { get; set; } = new CameraCommmonParam();
        #endregion

        #region 硬件名称

        [Browsable(true)]
        [DisplayName("定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
            WindowTitle = "选择相机")]
        public string TPFilmCameraName { get; set; } = "FilmUpCamera";

        [Browsable(true)]
        [DisplayName("检测相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string CheckSuckFilmCameraName { get; set; } = "FilmUpCamera";

        #endregion


        [XmlIgnore]
        public CameraBase TPFilmCamera { get; set; }

        [XmlIgnore]
        public CameraBase CheckSuckFilmCamera { get; set; }
        [Browsable(true)]
        [DisplayName("真空吸模块名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetSuckerModuleNames",
        WindowTitle = "模块选择")]
        public string SuckerModuleName { get; set; }

        [XmlIgnore]
        public List<string> LogOffsetStrHead = new List<string>();

        private SuckFilmProsessData _currentSuckFilmProsessData = new SuckFilmProsessData();

        private SuckerModule _suckerModule = new SuckerModule();
        [XmlIgnore]
        public SuckerModule SuckerModule
        {
            get => _suckerModule;
            set => _suckerModule = value;
        } 

        //public ObservableCollection<AxisPosCollection> TPAxisPosCollections { get; set; } = new ObservableCollection<AxisPosCollection>();
        //public ObservableCollection<AxisPosCollection> SuckAxisPosCollections { get; set; } = new ObservableCollection<AxisPosCollection>();
        public AxisPosCollection CamTPFilmPosxyzr { get; set; } = new AxisPosCollection() { PosName = "膜定位位置", AxisNum = 3 };
        public AxisPosCollection SuckFilmPosxyr { get; set; } = new AxisPosCollection() { PosName = "吸膜位置" };
        public AxisPosCollection CheckSuckFilmPosxyzr { get; set; } = new AxisPosCollection() { PosName = "复检位置" };

        public PointXYR SuckPos;

        private PointXYR _checkSuckFilmOffset;
        public PointXYR CheckSuckFilmOffset
        {
            get => _checkSuckFilmOffset;
            set => UpdateProperty(ref _checkSuckFilmOffset, value);
        }

        [ShowParameter(Category = CategoryCommon, Order = 10)]
        public ParamDataItemBool IsUseCam { get; set; } = new ParamDataItemBool { Label = "是否使用相机", Value = true };

        //public ParamDataItemBool IsFixedTPCam { get; set; } = new ParamDataItemBool { Label = "固定定位相机", Value = false };
        [ShowParameter(Category = CategorySuck, Order = 1)]
        public ParamDataItenNum SuckFilmManuelOffsetX { get; set; } = new ParamDataItenNum { Label = "吸膜补偿X", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck, Order = 2)]
        public ParamDataItenNum SuckFilmManuelOffsetY { get; set; } = new ParamDataItenNum { Label = "吸膜补偿Y", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck, Order = 3)]
        public ParamDataItenNum SuckFilmManuelOffsetR { get; set; } = new ParamDataItenNum { Label = "吸膜补偿R", DecimalPlaces = 3 };

        [ShowParameter(Category = CategorySuck, Order = 4)]
        public ParamDataItenNum SuckFilmBaseR { get; set; } = new ParamDataItenNum { Label = "吸膜基准R角度", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck, Order = 6)]
        public ParamDataItemBool IsInvertR { get; set; } = new ParamDataItemBool { Label = "R轴方向" };

        [ShowParameter(Category = CategorySuck, Order = 7)]
        public ParamDataItemBool IsReCheck { get; set; } = new ParamDataItemBool { Label = "复检" };


        #region 膜位置参数

        [ShowParameter(Category = CategorySuck, Order = 100)]
        public ParamDataItenNum FilmPosBaseX { get; set; } = new ParamDataItenNum { Label = "拍膜基准位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategorySuck, Order = 101)]
        public ParamDataItenNum FilmPosBaseY { get; set; } = new ParamDataItenNum { Label = "拍膜基准位置", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck, Order = 102)]
        public ParamDataItenNum FilmOffsetThresholdX { get; set; } = new ParamDataItenNum { Label = "拍膜偏差阈值X", DecimalPlaces = 3 };

        [ShowParameter(Category = CategorySuck, Order = 103)]
        public ParamDataItenNum FilmOffsetThresholdY { get; set; } = new ParamDataItenNum { Label = "拍膜偏差阈值Y", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck, Order = 104)]
        public ParamDataItenNum FilmOffsetX { get; set; } = new ParamDataItenNum { Label = "拍膜偏移X", DecimalPlaces = 3, IsReadOnly = true };

        [ShowParameter(Category = CategorySuck, Order = 105)]
        public ParamDataItenNum FilmOffsetY { get; set; } = new ParamDataItenNum { Label = "拍膜偏移Y", DecimalPlaces = 3, IsReadOnly = true };

        [XmlIgnore]
        public ParamDataItemBool IsFilmOffsetOK { get; set; } = new ParamDataItemBool { Label = "出膜偏移结果", IsReadOnly = true };
        #endregion


        [ShowParameter(Category = CategoryCheckSuck, Order = 2)]
        public ParamDataItemBool IsSaveReCheckData { get; set; } = new ParamDataItemBool { Label = "复检数据保存" };

        [XmlIgnore]
        public ParamDataAndCommandItemCollection SuckAndCommandItem { get; set; }
        [XmlIgnore]
        public ParamDataAndCommandItemCollection CheckSuckAndCommandItem { get; set; }

        [XmlIgnore]
        public bool IsUpFilmCamAlgorExcuteSucceed = false;
        [XmlIgnore]
        public bool IsFilmSuckSucceed = false;
        public SuckFilmSingleCamSingleSuckerModule()
        {
        }

        public override bool Create()
        {
            CamTPFilmPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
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

            CheckSuckFilmPosxyzr.AxisList = new ObservableCollection<AxisPos>() {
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
                IDevice cam1 = devices.FirstOrDefault(d => d.Name == CheckSuckFilmCameraName);
                CheckSuckFilmCamera = cam1 as CameraBase;
                if (CheckSuckFilmCamera == null)
                    throw new ArgumentNullException(nameof(CheckSuckFilmCamera), "CheckSuckFilmCamera cannot be null.");


                CameraBaseList.Add(TPFilmCamera);
                CameraBaseList.Add(CheckSuckFilmCamera);
            }

            return rtn;
        }

        public override bool Initialize()
        {
            base.Initialize();

            //this.AddCommandAndParam(commands, paramItems, "吸膜参数操作", CategorySuck);
            //this.AddCommandAndParam(commands, paramItems, "吸检测参数操作", CategoryCheckSuck);
            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.SuckAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "吸膜参数操作", CategorySuck);
            this.CheckSuckAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "吸膜检测参数操作", CategoryCheckSuck);

            this.HardwareModuleBaseList.Clear();
            this.SuckerModule = ModuleManager.Instance.GetModuleByName(this.SuckerModuleName) as SuckerModule;
            this.HardwareModuleBaseList.Add(SuckerModule);
            this.HardWaresAndParams.AxisPosCollections.Add(CamTPFilmPosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(SuckFilmPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(CheckSuckFilmPosxyzr);

            CamTPFilmPosxyzr.AxisList[0].Axis = this.AxisX;
            CamTPFilmPosxyzr.AxisList[1].Axis = this.AxisY;
            CamTPFilmPosxyzr.AxisList[2].Axis = this.AxisZ;
            CamTPFilmPosxyzr.AxisList[3].Axis = this.AxisR;

            SuckFilmPosxyr.AxisList[0].Axis = this.AxisX;
            SuckFilmPosxyr.AxisList[1].Axis = this.AxisY;
            SuckFilmPosxyr.AxisList[2].Axis = this.AxisR;

            CheckSuckFilmPosxyzr.AxisList[0].Axis = this.AxisX;
            CheckSuckFilmPosxyzr.AxisList[1].Axis = this.AxisY;
            CheckSuckFilmPosxyzr.AxisList[2].Axis = this.AxisZ;
            CheckSuckFilmPosxyzr.AxisList[3].Axis = this.AxisR;

            InitializeConverter();
            InitializeCamAlgor();

            if (!CameraAndConverterDic.ContainsKey(TPFilmCamera)) CameraAndConverterDic.Add(TPFilmCamera, TPFilmCamConverter);
            if (!CameraAndConverterDic.ContainsKey(CheckSuckFilmCamera)) CameraAndConverterDic.Add(CheckSuckFilmCamera, CheckFilmCamConverter);
   
            return true;
        }
        private void InitializeConverter()
        {
            TPFilmCamConverter = new CoordConverterHalcon();
            TPFilmCamConverter.Initialize(TPFilmCamConverterName);
            CheckFilmCamConverter = new CoordConverterHalcon();
            CheckFilmCamConverter.Initialize(CheckFilmCamConverterName);
        }
        private void InitializeCamAlgor()
        {
            TPFilmCamAlgorParam.AlgorParamPath = TPCamAlgorParamPath;
            TPFilmCamAlgorParam.MHalcon = new MHalcon();
            TPFilmCamAlgorParam.SelfConverterHalcon = TPFilmCamConverter;
            TPFilmCamAlgorParam.Initialize();


            CheckFilmCamAlgorParam.AlgorParamPath = CheckCamAlgorParamPath;
            CheckFilmCamAlgorParam.MHalcon = new MHalcon();
            CheckFilmCamAlgorParam.SelfConverterHalcon = CheckFilmCamConverter;
            CheckFilmCamAlgorParam.Initialize();
        }

        [Buttonable("运行", Category = CategorySuck, Order = 0)]

        public void DoActionForBtn()
        {
            this.Reset();
            this.SetHardWareParam();
            this.SetAlgorParam();
            this.DoAction();
        }
        public override void DoAction()
        {
            bool rtn = true;
            if (rtn) rtn &= this.CameraTPFilm();
            if (rtn) rtn &= this.SuckFilm();
            if (IsReCheck.Value)
            {
                if (rtn) rtn &= this.CamCheckFilm();
            }
        }

        public override bool CameraTPFilm(bool isMove = true)
        {
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= this.MoveTo(CamTPFilmPosxyzr);
            }

            if (!this.IsUseCam.Value)
            {
                SuckPos = new PointXYR(this.FilmPosBaseX.Value, this.FilmPosBaseY.Value, 0);
                this.SuckFilmPosxyr.SetXYZ((double)SuckPos.X, (double)SuckPos.Y, (double)SuckPos.R);
                this.IsUpFilmCamAlgorExcuteSucceed = true;
                return true;
            }


            rtn &= this.TPFilmCameraCommmonParam.SetCommonParamToCamera(TPFilmCamera);
            int num = TPFilmCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                if (this.StateType == StateType.Stoped) return false;
                //UpFilmCamSnapAndCalculate(out _suckFilmpointXYR);

                Thread.Sleep(InPosWaitTime);

                string camName = "吸膜拍膜相机";
                var cam = TPFilmCamera;
                MImage upFilmImage = GetImage(i, camName, cam);
                if (upFilmImage == null)
                    continue;

                if (upFilmImage != null)
                {  //拍照位置、飞拍时为锁存位置
                    var tpPos = GetCurrentPosXYR();

                    double centerX = 0, centerY = 0, phi = 0;
                    if (rtn) rtn &= UpFilmCamCalculate(upFilmImage, tpPos, out centerX, out centerY, out phi);
                    CalSuckFilmPos(centerX, centerY, phi, out this.SuckPos);
                    if (IsUpFilmCamAlgorExcuteSucceed)
                    {
                        this.SuckFilmPosxyr.SetXYZ((double)SuckPos.X, (double)SuckPos.Y, (double)SuckPos.R);
                        this.FilmOffsetX.Value = SuckPos.X - this.FilmPosBaseX.Value;
                        this.FilmOffsetY.Value = SuckPos.Y - this.FilmPosBaseY.Value;

                        bool xoffsetOK = this.FilmOffsetThresholdX.Value - Math.Abs(this.FilmOffsetX.Value) > 0;
                        bool yoffsetOK = this.FilmOffsetThresholdY.Value - Math.Abs(this.FilmOffsetY.Value) > 0;
                        this.IsFilmOffsetOK.Value = xoffsetOK && yoffsetOK;
                        return true;
                    }
                }
            }

            //throw new Exception("上拍膜相机拍照失败，相机是否异常！");
            return rtn;
        }

        private bool UpFilmCamCalculate(MImage tpFilmImage, PointXYR tpPos, out double centerX, out double centerY, out double phi)
        {
            bool rtn = false;
            if (this.IsEnbleSaveImgSnap.Value) SaveImgAsyn(tpFilmImage, this.DisplayName + "tpFilm" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            TPFilmCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            TPFilmCamAlgorParam.IsConverter.Value = true;
            TPFilmCamAlgorParam.IsFushionConverter.Value = false;
            TPFilmCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };
            centerX = 0;
            centerY = 0;
            phi = 0;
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
                rtn = false;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }

            return rtn;
        }

        private void CalSuckFilmPos(double centerX, double centerY, double phi, out PointXYR suckFilmpointXYR)
        {

            InsPoint filmRulerPos = new InsPoint(centerX, centerY, phi);

            //计算时停止位置
            var currentPos = GetCurrentPosXYR();
            HOperatorSet.TupleDeg(phi, out HTuple deg);
            if (this.IsInvertR.Value)
            {
                phi = -phi;
                deg = -deg;
            }

            #region log

            this._currentSuckFilmProsessData.LogFilmX = centerX;
            this._currentSuckFilmProsessData.LogFilmY = centerY;
            this._currentSuckFilmProsessData.LogFilmR = deg;

            #endregion

            PointF suckFilmManuelOffset = MHalcon.GetRotatePointByOnePoint(new PointF(0, 0),
                new PointF((float)SuckFilmManuelOffsetX.Value, (float)SuckFilmManuelOffsetY.Value), phi);
            double suckFilmx, suckFilmy, suckFilmr;


            suckFilmx = filmRulerPos.x + suckFilmManuelOffset.X;
            suckFilmy = filmRulerPos.y + suckFilmManuelOffset.Y;

            suckFilmr = deg + this.SuckFilmManuelOffsetR.Value + this.SuckFilmBaseR.Value ;

            suckFilmpointXYR = new PointXYR(suckFilmx, suckFilmy, suckFilmr);
            deg.Dispose();
        }

        public override bool SuckFilm()
        {
            bool rtn = true;
            bool? isSuckOK = false;
            if (rtn) rtn = MoveToCamCheckZ();
            if (rtn) rtn = MoveToTragetXYR(this.SuckPos.X, SuckPos.Y, SuckPos.R);
            for (int i = 0; i < _errExTimes; i++)
            {
                if (this.StateType == StateType.Stoped) return false;
                if (isSuckOK == true)
                {
                    IsFilmSuckSucceed = rtn && (isSuckOK == true);
                    return true;
                }

                if (rtn) rtn = MoveTo(AxisZ, SuckZPos.Value);
                Thread.Sleep(InPosWaitTime);
                // 吸膜
                isSuckOK = SuckerModule.SuckAction();

                //// 吸膜Z轴上升
                if (rtn) rtn = this.MoveToCamCheckZ();
            }

            if (rtn) rtn = MoveTo(this.CheckSuckFilmPosxyzr);

            IsFilmSuckSucceed = rtn && (isSuckOK == true);
            return rtn && (isSuckOK == true);
        }

        public override bool CamCheckFilm(bool isMove = true)
        {
          
            bool rtn = true;
            if (rtn && isMove)
            {
                rtn &= MoveTo(this.CheckSuckFilmPosxyzr);
            }

            if (!this.IsUseCam.Value) return true;

            rtn &= this.CheckFilmCameraCommmonParam.SetCommonParamToCamera(CheckSuckFilmCamera);
            Thread.Sleep(InPosWaitTime);
            MImage upProductImage = this.GetImage(1, this.DisplayName + "复检相机", this.CheckSuckFilmCamera);

            // 拍照位置、飞拍时为锁存位置
            var tpPos = GetCurrentPosXYR();
            CheckFilmCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            CheckFilmCamAlgorParam.IsConverter.Value = true;
            CheckFilmCamAlgorParam.IsFushionConverter.Value = false;
            CheckFilmCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { true, false };
            var filmPos = new PointXYR();
            double centerXProduct = 0, centerYProduct = 0, phiProduct = 0;
            Application.Current.Dispatcher.Invoke(() =>
            {
                CheckFilmCamAlgorParam.GetFeaturePoint(HCheckFilmCamWindow, upProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXProduct, out centerYProduct, out phiProduct);

            });

            if (centerXProduct == 0 && centerYProduct == 0 && phiProduct == 0)
            {
                rtn = false;
            }

            filmPos = new PointXYR(centerXProduct, centerYProduct, phiProduct);
            HOperatorSet.TupleDeg(phiProduct, out HTuple deg);

            //if (this.IsInvertR.Value)
            //{
            //    phiProduct = -phiProduct;
            //    deg = -deg;
            //}

            double xoffset = centerXProduct - this.CheckSuckFilmPosxyzr.GetX();
            double yoffset = centerYProduct - this.CheckSuckFilmPosxyzr.GetY();
            double phioffset = deg.D;

            #region log

            this._currentSuckFilmProsessData.LogSuckFilmCheckOffsetX = xoffset;
            this._currentSuckFilmProsessData.LogSuckFilmCheckOffsetY = yoffset;
            this._currentSuckFilmProsessData.LogSuckFilmCheckOffsetR = phioffset;

            #endregion

            Debug.WriteLine($"吸膜偏差：x:{xoffset},y:{yoffset},phi:{phioffset}");
            this.CheckSuckFilmOffset = new PointXYR(xoffset, yoffset, phioffset);
            if (this.IsSaveReCheckData.Value) this.SaveProcessData();
            return rtn;
        }

        public bool SetHardWareParam()
        {
            bool rtn = true;
            //rtn &= this.TPFilmCameraCommmonParam.SetCommonParamToCamera(TPFilmCamera);
            //rtn &= this.CheckFilmCameraCommmonParam.SetCommonParamToCamera(CheckSuckFilmCamera);

            return rtn;
        }

        public bool SetAlgorParam()
        {
            bool rtn = true;
            this.TPFilmCamAlgorParam.SetHalconAlgorParam();
            this.CheckFilmCamAlgorParam.SetHalconAlgorParam();
            return rtn;
        }

        private void SaveProcessData()
        {
            string fileName = LogHelper.Path + $"吸膜过程数据{DateTime.Now.ToString("MM_dd")}.csv";
            List<string> logs = new List<string>();
            if (!File.Exists(fileName)) logs.Add("序号,膜位置X,膜位置Y,膜位置R,吸膜补偿X,吸膜补偿Y,吸膜补偿R,吸膜精度X,吸膜精度Y,吸膜精度R");
            var data = this._currentSuckFilmProsessData;
            logs.Add($"{data.Index}," +
                  $"{data.LogFilmX},{data.LogFilmY},{data.LogFilmR}," +
                $"{data.LogSuckFilmOffsetX},{data.LogSuckFilmOffsetY},{data.LogSuckFilmOffsetR}," +
                $"{data.LogSuckFilmCheckOffsetX},{data.LogSuckFilmCheckOffsetY},{data.LogSuckFilmCheckOffsetR}");


            LogHelper.WriteFile(logs, fileName);
        }

        public bool MoveToCamCheckZ() => this.MoveTo(this.AxisZ, this.CheckSuckFilmPosxyzr.GetZ());

        public void SetHWindow(HWindow tpFilmWindow, HWindow checkFilmWindow)
        {
            this.HTPFilmCamWindow = tpFilmWindow;
            this.HCheckFilmCamWindow = checkFilmWindow;
        }
        public bool SuckerIsHaveFilm(out bool isHaveFilm)
        {
            return SuckerModule.IsSucked(out isHaveFilm);
        }

        [Buttonable("定拍拍照", Category = CategorySuck)]
        public void CameraTPFilmForBtn()
        {
            this.Reset();
            this.CameraTPFilm();
        }

        [Buttonable("吸膜", Category = CategorySuck)]
        public void SuckFilmForBtn()
        {
            this.Reset();
            this.SuckFilm();
        }
        [Buttonable("注册膜基准位置", Category = CategorySuck)]
        public void RegisterFilmBasePos()
        {
            this.CameraTPFilmForBtn();
            if (this.IsUpFilmCamAlgorExcuteSucceed)
            {
                this.FilmPosBaseX.Value = SuckPos.X;
                this.FilmPosBaseY.Value = SuckPos.Y;
                this.Parent.ShowInfoMessageBox("注册膜基准位置成功!");
            }
            else
            {
                this.Parent.ShowInfoMessageBox("注册膜基准位置失败!");
            }
        }

        [Buttonable("复检", Category = CategoryCheckSuck)]
        public void CamCheckFilmForBtn()
        {
            this.Reset();
            this.CamCheckFilm();
        }

        [Buttonable("移动到复检高度", Category = CategoryCheckSuck)]
        public void MoveToCamCheckZForBtn()
        {
            this.Reset();
            MoveToCamCheckZ();
        }
    }
}
