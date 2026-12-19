using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Mars.SP.Calibration.Core
{
    public class CameraExCalibNoAxis : NotifyPropertyChanged, IMachineCalib
    {
        [XmlIgnore]
        public HWindow HWindow;
        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();

        protected CalibCamBase _calibBase = new CalibCamExHalcon();
        [XmlIgnore]
        public CalibCamBase CalibBase
        {
            get => this._calibBase;
            set => UpdateProperty(ref this._calibBase, value);
        }

        public virtual string CalibFilePath
        {
            get
            {
                if (!Directory.Exists(CameraCalibManager.Instance.CalibCameraExPath))
                    Directory.CreateDirectory(CameraCalibManager.Instance.CalibCameraExPath);
                return Path.Combine(CameraCalibManager.Instance.CalibCameraExPath, this.Name/* + ".config"*/);
            }
        }

        public string AlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(AlgorParamFilePath, this.MHalcon.ModelFileName);
                return path;
            }
        }


        [Browsable(true)]
        public virtual string Name { get; set; } = "CameraEx0";
        public virtual string Description { get; set; }

        public virtual string TypeDisplayName { get; set; } = "相机外参标定";

        public virtual string TypeDisplay2Name { get; set; } = "相机标定（无轴系）";


        public event Action RefershDataEvent;

        [XmlIgnore]
        public CameraBase Camera { get; set; }

        [Browsable(true)]
        [DisplayName("相机名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetCameraNames",
         WindowTitle = "选择相机")]
        public string CameraName { get; set; }

        [Browsable(true)]
        [DisplayName("辅助IO名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetDigitalOutputsNameList",WindowTitle = "选择IO")]
        public List<string> DigitalOutputsNameList { get; set; } = new List<string>();

        [XmlIgnore]
        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; } = new ObservableCollection<IDeviceComponent>();

        private HImage _currentImage;
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }

        public string AlgorParamFilePath
        {
            get
            {
                string path = Path.Combine(CameraCalibManager.Instance.CalibCameraExPath, this.Name + "Param");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        private AlgorithmGetShapeModelCenter _algorParam = new AlgorithmGetShapeModelCenter();
        public AlgorithmGetShapeModelCenter AlgorParam
        {
            get => this._algorParam;
            set
            {
                UpdateProperty(ref this._algorParam, value);
                this.AlgorParam.AlgorParamPath = this.AlgorParamFilePath;
                this.AlgorParam.MHalcon = this.MHalcon;
                this.AlgorParam.Ini();
            }
        }

        public ParamDataItenNum CircleDiameter { get; set; } = new ParamDataItenNum() { Label = "圆直径（mm）", Value = 2 };
        public ParamDataItemBool IsUseInputScale { get; set; } = new ParamDataItemBool() { Label = "是否输入像素数" };
        public ParamDataItenNum MMPerPix { get; set; } = new ParamDataItenNum() { Label = "每毫米像素数", Value = 2 };

        private double _sx;
        public double Sx
        {
            get { return _sx; }
            set { UpdateProperty(ref _sx, value); }
        }
        private double _sy;
        public double Sy
        {
            get { return _sy; }
            set { UpdateProperty(ref _sy, value); }
        }

        private double _phi;
        public double Phi
        {
            get { return _phi; }
            set { UpdateProperty(ref _phi, value); }
        }


        private double _tx;
        public double Tx
        {
            get { return _tx; }
            set { UpdateProperty(ref _tx, value); }
        }

        private double _ty;
        public double Ty
        {
            get { return _ty; }
            set { UpdateProperty(ref _ty, value); }
        }

        private double _radius;
        public double Radius
        {
            get { return this._radius; }
            set { UpdateProperty(ref _radius, value); }
        }

     

        public virtual void Create()
        {
            AlgorithmGetCirclesCenter algorithmGetCirclesCenter = new AlgorithmGetCirclesCenter();
            algorithmGetCirclesCenter.CircleNum.Value = 1;
            algorithmGetCirclesCenter.CircleNum.IsReadOnly = true;
            this.AlgorParam = algorithmGetCirclesCenter;
        }

        public virtual void Initialize()
        {
            IDevice cam = DevicesManager.Instance.GetDeviceByName(CameraName);
            Camera = cam as CameraBase;
            if (Camera == null)
                throw new ArgumentNullException(nameof(Camera), "Camera cannot be null.");

            foreach (var item in DigitalOutputsNameList)
            {
                DigitalOutputBase digitalOutputBase = DevicesManager.Instance.GetDeviceComponentbyName<DigitalOutputBase>(item) as DigitalOutputBase;
                this.DeviceComponents.Add(digitalOutputBase);
            }

            this.AlgorParam.AlgorParamPath = this.AlgorParamFilePath;
            this.AlgorParam.MHalcon = this.MHalcon;
            this.AlgorParam.Ini();

        }

        public virtual void Calibration()
        {
            double mmPerPix = 0;
            double diameterPix = 0;
            if (this.IsUseInputScale.Value)
            {
                mmPerPix = this.MMPerPix.Value;
            }
            else
            {
                var image = Camera.GetOneImage();

                double x = 0, y = 0, phi = 0;
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    //HOperatorSet.ReadImage(out HObject image, "D:\\img1.bmp");
                    if (image != null)
                    {
                        AlgorParam.GetFeaturePoint(HWindow, image.Bitmap.Bitmap2HObjectBpp8(), out x, out y, out phi);
                    }
                }));

                AlgorithmGetCirclesCenter algorithmGetCirclesCenter = AlgorParam as AlgorithmGetCirclesCenter;
                if (x != 0 && y != 0 && algorithmGetCirclesCenter != null && algorithmGetCirclesCenter.Diameters.Count == 1)
                {
                    diameterPix = algorithmGetCirclesCenter.Diameters[0];
                    mmPerPix = diameterPix / CircleDiameter.Value;
                    this.MMPerPix.Value = mmPerPix;
                }
                else
                {
                    throw new Exception("标定失败，未找到特征圆");
                }
            }

            this._calibBase.ImgWidth = (uint)((CameraParam)this.Camera.DeviceParam).ImgWidth;
            this._calibBase.ImgHeight = (uint)((CameraParam)this.Camera.DeviceParam).ImgHeigh;
            if (CircleDiameter.Value == 0 || mmPerPix == 0) throw new Exception("输入参数为0！");
            HOperatorSet.HomMat2dIdentity(out HTuple homMat2DIdentity);
    

            HOperatorSet.HomMat2dScale(homMat2DIdentity, mmPerPix, mmPerPix, 0, 0, out homMat2DIdentity);
            ((CalibCamExHalcon)this._calibBase).hv_HomMat2D = homMat2DIdentity;
            this._calibBase.HomArr = homMat2DIdentity.ToDArr();
            HOperatorSet.HomMat2dInvert(homMat2DIdentity, out HTuple hv_HomMat2DInvert);
            HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out HTuple hv_Sx, out HTuple hv_Sy, out HTuple hv_Phi,
               out HTuple hv_Theta, out HTuple hv_Tx, out HTuple hv_Ty);
            this._calibBase.IsFixedCam = true;
            this._calibBase.CalibBasePoint = new PointXYZR();
            this.Sx = this._calibBase.Sx = hv_Sx.D;
            this.Sy = this._calibBase.Sy = hv_Sy.D;
            this.Phi = 0;
            this.Tx = 0;
            this.Ty = 0;
        }


        public virtual void SaveCalibResult()
        {
            this._calibBase.Name = this.Name;
            this._calibBase.Save();
        }

        public virtual bool Load(string path, out IMachineCalib calib)
        {
            bool rtn = true;
            IMachineCalib calib1 = SerializeHelper.Load<IMachineCalib>(this.GetType(), path);
            calib = calib1;
            //this.Initialize();
            return rtn;
        }
        public void RefershData()
        {
            if (this.RefershDataEvent != null) this.RefershDataEvent.Invoke();
        }


        public void Save()
        {
            SerializeHelper.Save(this, CalibFilePath);
        }
        public virtual void Start()
        {
            this.Calibration();
        }

        public virtual void Stop()
        {
        }


        public void GetImgForModel()
        {
            try
            {
                this.CurrentImage = new HImage(this.Camera.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
            }
            catch (Exception)
            {
            }

        }

    }
}
