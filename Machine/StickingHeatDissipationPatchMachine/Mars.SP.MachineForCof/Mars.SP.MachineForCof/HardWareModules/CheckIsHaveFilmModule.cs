using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class CheckIsHaveFilmModule : HardwareModuleWithCam
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CheckIsHaveFilmModuleDemoView(this); //new AttachFilmSingleCamSingleSuckerModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HUpCheckFilmWindow;

        public AlgorithmGetRectCenter UpCamCheckProductPosAlgorParam { get; set; } = new AlgorithmGetRectCenter();

        [XmlIgnore]
        public string UpCamCheckProductPosAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "UpCamCheckProductPos");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        [XmlIgnore]
        public string UpCamCheckProductPosAlgorParamModelPath => Path.Combine(UpCamCheckProductPosAlgorParamPath, this.MHalcon.ModelFileName);

        [XmlIgnore]
        public CoordConverterHalcon UpCamCheckProductPosConverter;

        [Browsable(true)]
        public string UpCamCheckProductPosConverterName { get; set; }

        [XmlIgnore]
        public string UpCamCheckIsHaveFilmAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "UpCamCheckIsHaveFilm");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }

        }

        [Browsable(true)]
        [DisplayName("膜定位相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string UpCheckFilmCameraName { get; set; }
        [XmlIgnore]
        public CameraBase UpCheckFilmCamera { get; set; }


        [Browsable(true)]
        [DisplayName("上光源控制")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
            WindowTitle = "选择IO")]
        public string UpLightControlOutputName { get; set; }
        [XmlIgnore]
        public DigitalOutputBase UpLightControlOutput { get; set; }

        [Browsable(true)]
        [DisplayName("下光源控制")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
           WindowTitle = "选择IO")]
        public string DownLightControlOutputName { get; set; }
        [XmlIgnore]
        public DigitalOutputBase DownLightControlOutput { get; set; }

        public CameraCommmonParam CheckCamIsHaveFilmCommmonParam { get; set; } = new CameraCommmonParam();
        public CameraCommmonParam CheckCamProductPosCommmonParam { get; set; } = new CameraCommmonParam();

        [ShowParameter(Category = CategoryCommon, Order = 0)]
        public ParamDataItemBool IsUseCam { get; set; } = new ParamDataItemBool { Label = "是否使用相机", Value = true };

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum ProductBaseX { get; set; } = new ParamDataItenNum { Label = "产品基准位置X", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItenNum ProductBaseY { get; set; } = new ParamDataItenNum { Label = "产品基准位置Y", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum ProductOffsetX { get; set; } = new ParamDataItenNum { Label = "产品定位偏差X", DecimalPlaces = 3, IsReadOnly = true };
        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItenNum ProductOffsetY { get; set; } = new ParamDataItenNum { Label = "产品定位偏差Y", DecimalPlaces = 3, IsReadOnly = true };

        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItemBool IsDrawROI { get; set; } = new ParamDataItemBool { Label = "是否绘制ROI" };

        [ShowParameter(Category = CategoryCommon, Order = 6)]
        public ParamDataItemInt RegionNum { get; set; } = new ParamDataItemInt { Label = "区域数量" };

        [ShowParameter(Category = CategoryCommon, Order = 7)]
        public ParamDataItemInt GrayThreshold { get; set; } = new ParamDataItemInt { Label = "灰度阈值", Min = 1, Max = 255 };
        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemInt Region1Gray { get; set; } = new ParamDataItemInt { Label = "区域1灰度值", IsReadOnly = true, Min = 1, Max = 255 };
        [ShowParameter(Category = CategoryCommon, Order = 9)]
        public ParamDataItemInt Region2Gray { get; set; } = new ParamDataItemInt { Label = "区域2灰度值", IsReadOnly = true, Min = 1, Max = 255 };

        [ShowParameter(Category = CategoryCommon, Order = 11)]
        public ParamDataItemBool Region1OK { get; set; } = new ParamDataItemBool { Label = "区域1结果", IsReadOnly = true };
        [ShowParameter(Category = CategoryCommon, Order = 12)]
        public ParamDataItemBool Region2OK { get; set; } = new ParamDataItemBool { Label = "区域2结果", IsReadOnly = true };


        public override bool Create()
        {
            return base.Create();
        }
        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();


                IDevice cam0 = devices.FirstOrDefault(d => d.Name == UpCheckFilmCameraName);
                UpCheckFilmCamera = cam0 as CameraBase;
                if (UpCheckFilmCamera == null)
                    throw new ArgumentNullException(nameof(UpCheckFilmCamera), "UpCheckFilmCamera cannot be null.");
                this.CameraBaseList.Add(UpCheckFilmCamera);

                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                this.UpLightControlOutput = deviceComponents.FirstOrDefault(c => c.Name == this.UpLightControlOutputName) as DigitalOutputBase;

                if (this.UpLightControlOutput != null) this.HardWaresAndParams.DeviceComponents.Add(this.UpLightControlOutput);

                this.DownLightControlOutput = deviceComponents.FirstOrDefault(c => c.Name == this.DownLightControlOutputName) as DigitalOutputBase;

                if (this.DownLightControlOutput != null) this.HardWaresAndParams.DeviceComponents.Add(this.DownLightControlOutput);
                rtn = true;
            }

            return rtn;
        }

        public override bool Initialize()
        {
            bool rtn = false;
            rtn = base.Initialize();
            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);

            InitializeConverter();
            InitializeCamAlgor();

            return rtn;
        }

        public double Instance_GetRecheckXOffset(HWindow hWindow)
        {
            if(!this.IsUseCam.Value) return 0;

            if (hWindow != null && HUpCheckFilmWindow == null) this.HUpCheckFilmWindow = hWindow;
            bool rtn = UpCamTPProductPosOffset();
            if (rtn) return this.ProductOffsetX.Value;
            else return double.NaN;
        }

        private void InitializeConverter()
        {
            UpCamCheckProductPosConverter = new CoordConverterHalcon();
            UpCamCheckProductPosConverter.Initialize(UpCamCheckProductPosConverterName.Trim()); ;
        }
        private void InitializeCamAlgor()
        {
            UpCamCheckProductPosAlgorParam.AlgorParamPath = UpCamCheckProductPosAlgorParamPath;
            UpCamCheckProductPosAlgorParam.MHalcon = new MHalcon();
            UpCamCheckProductPosAlgorParam.SelfConverterHalcon = UpCamCheckProductPosConverter;
            UpCamCheckProductPosAlgorParam.Ini();
        }
        private bool LightControl(bool isUpLightOn)
        {
            bool rtn = true;
            if (isUpLightOn)
            {
                rtn = this.UpLightControlOutput.SetOutput(true);
                rtn &= this.DownLightControlOutput.SetOutput(false);
            }
            else
            {
                rtn = this.DownLightControlOutput.SetOutput(true);
                rtn &= this.UpLightControlOutput.SetOutput(false);
            }

            return rtn;

        }


        private bool LightOnOff(bool isOn)
        {
            bool rtn = true;

            if (this.UpLightControlOutput != null) rtn = this.UpLightControlOutput.SetOutput(isOn);
            if (this.DownLightControlOutput != null) rtn &= (bool)this.DownLightControlOutput.SetOutput(isOn);
            return rtn;
        }

        public bool UpCamTPProductPosOffset()
        {
            bool rtn = true;

            rtn = TryGetUpCamProductPose(out PointXYR productPos);

            if (rtn)
            {
                this.ProductOffsetX.Value = productPos.X - this.ProductBaseX.Value;
                this.ProductOffsetY.Value = productPos.Y - this.ProductBaseY.Value;
            }

            return rtn;
        }

        public bool GetUpCamProductBasePose()
        {
            bool rtn = true;
            PointXYR productPos = new PointXYR();

            rtn = TryGetUpCamProductPose(out productPos);
            if (rtn)
            {
                this.ProductBaseX.Value = productPos.X;
                this.ProductBaseY.Value = productPos.Y;
            }
            return rtn;
        }

        private bool TryGetUpCamProductPose(out PointXYR pointXYR)
        {
            bool rtn = true;
            double centerXProduct, centerYProduct, phiProduct;
            pointXYR = new PointXYR();
            this.LightControl(false);
            this.CheckCamProductPosCommmonParam.SetCommonParamToCamera(UpCheckFilmCamera);
            MImage upProductImage = this.GetImage(1, this.DisplayName + "复检上相机", this.UpCheckFilmCamera);

            UpCamCheckProductPosAlgorParam.CurrentTpPos = new PointF(0, 0);
            UpCamCheckProductPosAlgorParam.IsConverter.Value = true;
            UpCamCheckProductPosAlgorParam.IsFushionConverter.Value = false;
            UpCamCheckProductPosAlgorParam.LineForwardDirectionAngleList = new List<bool> { false, true };

            centerXProduct = 0;
            centerYProduct = 0;
            phiProduct = 0;
            Application.Current.Dispatcher.Invoke(() =>
            {
                UpCamCheckProductPosAlgorParam.GetFeaturePoint(HUpCheckFilmWindow, upProductImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerXProduct, out centerYProduct, out phiProduct);

            });

            if (centerXProduct == 0 && centerYProduct == 0 && phiProduct == 0)
            {
                rtn = false;
            }

            pointXYR = new PointXYR(centerXProduct, centerYProduct, phiProduct);
            
            return rtn;
        }

        public bool UpCamCheckIsHaveFilm()
        {
            if (!this.IsUseCam.Value) return true;

            bool rtn = true;
            this.LightControl(true);
            this.CheckCamIsHaveFilmCommmonParam.SetCommonParamToCamera(UpCheckFilmCamera);
            MImage upProductImage = this.GetImage(1, this.DisplayName + "复检膜有无上相机", this.UpCheckFilmCamera);

            //string path = "D:/11/项目资料/COF/COF打光效果/12.bmp";
            //HObject hObject = null;
            //HOperatorSet.GenEmptyObj(out hObject);
            //HOperatorSet.ReadImage(out hObject, path);
            List<int> grays = new List<int>();
            bool result = false;
            Application.Current.Dispatcher.Invoke(() =>
            {
                int waitTime = this.IsDrawROI.Value ? 0 : 10000;// 等待时间
                if (this.IsDrawROI.Value)
                {
                    Task.Run(() =>
                    {
                        result = MHalcon.GetRegionsGrayValue(upProductImage.Bitmap.Bitmap2HObjectBpp8(), HUpCheckFilmWindow, this.IsDrawROI.Value, RegionNum.Value, this.UpCamCheckIsHaveFilmAlgorParamPath, out grays);
                    }).Wait(waitTime);
                }
                else
                {
                    Task.Run(() =>
                    {
                        result = MHalcon.GetRegionsGrayValue(upProductImage.Bitmap.Bitmap2HObjectBpp8(), HUpCheckFilmWindow, this.IsDrawROI.Value, RegionNum.Value, this.UpCamCheckIsHaveFilmAlgorParamPath, out grays);
                    }).Wait(waitTime);
                }
            });

            if (result && grays.Count >= 2)
            {
                this.Region1Gray.Value = grays[0];
                this.Region2Gray.Value = grays[1];

                //灰度值255表示白色，灰度值0表示黑色
                this.Region1OK.Value = this.Region1Gray.Value >= this.GrayThreshold.Value;
                this.Region2OK.Value = this.Region2Gray.Value >= this.GrayThreshold.Value;
            }

            return rtn;
        }

        public override bool Dispose()
        {
            this.LightOnOff(false);
            return base.Dispose();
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

    }
}
