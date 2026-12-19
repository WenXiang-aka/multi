/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  CameraFusionCalib
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/9 9:00:54
 * 更新时间 :  2025/7/9 9:00:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Calibration.Core;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Core.Calib;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace Mars.SP.Calibration.Core
{
    public class CameraFusionCalib : NotifyPropertyChanged, IMachineCalib
    {
        [XmlIgnore]
        public HWindow HWindow;

        public event Action RefershDataEvent;


        private SuckerModule _suckerModule = new SuckerModule();
        public SuckerModule SuckerModule
        {
            get { return _suckerModule; }
            set { UpdateProperty(ref _suckerModule, value); }
        }
        public virtual string TypeDisplayName { get; set; } = "相机融合标定";
        public virtual string TypeDisplay2Name { get; set; } = "相机融合标定";


        [Browsable(true)]
        [DisplayName("名称")]
        public string Name { get; set; } = "CameraAToB";

        [Browsable(true)]
        [DisplayName("描述")]
        public string Description { get; set; }

        private CameraExCalib _cameraExCalibA;
        [XmlIgnore]
        public CameraExCalib CameraExCalibA
        {
            get { return _cameraExCalibA; }
            set { UpdateProperty(ref _cameraExCalibA, value); }
        }

        private CameraExCalib _cameraExCalibB;
        [XmlIgnore]
        public CameraExCalib CameraExCalibB
        {
            get { return _cameraExCalibB; }
            set { UpdateProperty(ref _cameraExCalibB, value); }
        }

        [Browsable(true)]
        [DisplayName("源标定")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraFusionCalib), SourceMethod = "GetCamCalibeNames",
            WindowTitle = "选择标定")]
        public string CamCalibAName { get; set; } = "Camera0";

        [Browsable(true)]
        [DisplayName("目标标定")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraFusionCalib), SourceMethod = "GetCamCalibeNames",
            WindowTitle = "选择标定")]
        public string CamCalibBName {  get; set; } = "Camera1";

     
        public static List<string> GetCamCalibeNames() => CameraCalibManager.Instance.GetMachineCalibNames<CameraExCalib>();
   
        public ECamRelationType CamRelationType { get; set; } = ECamRelationType.Mirror;

        private AxisPosCollection _camCalibACenterPoint;
        public AxisPosCollection CamCalibACenterPoint
        {
            get { return _camCalibACenterPoint; }
            set
            {
                UpdateProperty(ref _camCalibACenterPoint, value);
            }
        }

        private AxisPosCollection _camCalibBCenterPoint;
        public AxisPosCollection CamCalibBCenterPoint
        {
            get { return _camCalibBCenterPoint; }
            set
            {
                UpdateProperty(ref _camCalibBCenterPoint, value);
            }
        }

        public double XAttachPos => (this.AttachPoint != null && this.AttachPoint.AxisList.Count == 4) ? this.AttachPoint.AxisList[0].Pos : 0; // X轴中心位置
        public double YAttachPos => (this.AttachPoint != null && this.AttachPoint.AxisList.Count == 4) ? this.AttachPoint.AxisList[1].Pos : 0; // Y轴中心位置
        public double ZAttachPos => (this.AttachPoint != null && this.AttachPoint.AxisList.Count == 4) ? this.AttachPoint.AxisList[2].Pos : 0; // Z轴中心位置
        public double RAttachPos => (this.AttachPoint != null && this.AttachPoint.AxisList.Count == 4) ? this.AttachPoint.AxisList[3].Pos : 0; // Z轴中心位置

        private AxisPosCollection _attachPoint;
        public AxisPosCollection AttachPoint
        {
            get { return _attachPoint; }
            set
            {
                UpdateProperty(ref _attachPoint, value);
            }
        }

        private ParamDataItenNum _zSafePos = new ParamDataItenNum() { Label = "Z安全位置", Value = 0 };
        public ParamDataItenNum ZSafePos
        {
            get { return this._zSafePos; }
            set { UpdateProperty(ref this._zSafePos, value); }
        }
        
        public string CalibFilePath
        {
            get
            {
                if (!Directory.Exists(CameraCalibManager.Instance.CalibCameraFusionPath))
                    Directory.CreateDirectory(CameraCalibManager.Instance.CalibCameraFusionPath);
                return Path.Combine(CameraCalibManager.Instance.CalibCameraFusionPath, this.Name/* + ".config"*/);
            }
        }

        private CalibCamBase _calibBase = new CalibCamFusionHalcon();
        private CoordConverter _coordConverter;
        private CoordConverter _coordConverterA;
        private CoordConverter _coordConverterB;

        [XmlIgnore]
        public ObservableCollection<CameraExCalib> CameraExCalibs { get; set; } = new ObservableCollection<CameraExCalib>();

        [XmlIgnore]
        public ObservableCollection<DigitalOutputBase> DigitalOutputs { get; set; } = new ObservableCollection<DigitalOutputBase>();
        [XmlIgnore]
        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; } = new ObservableCollection<IDeviceComponent>();

        private CameraExCalib _currentCameraExCalib;
        [XmlIgnore]
        public CameraExCalib CurrentCameraExCalib
        {
            get { return _currentCameraExCalib; }
            set { UpdateProperty(ref _currentCameraExCalib, value); }
        }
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

        public List<PointF> ImgPointFsA { get; set; } = new List<PointF>();
        public List<PointF> ImgPointFsB { get; set; } = new List<PointF>();
        public List<PointF> RulerPointFsA { get; set; } = new List<PointF>();
        public List<PointF> RulerPointFsB { get; set; } = new List<PointF>();

        public void Create()
        {

            this.CamCalibACenterPoint = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {
                    new AxisPos() { AxisName = "X轴",  Pos = 0 },
                    new AxisPos() { AxisName = "Y轴",  Pos = 0 },
                    new AxisPos() { AxisName = "Z轴",  Pos = 0 },
                    new AxisPos() { AxisName = "R轴",  Pos = 0 }
                },
                PosName = "源相机中心点坐标"
            };

            this.CamCalibBCenterPoint = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {

                    new AxisPos() { AxisName = "X轴", Pos = 0 },
                    new AxisPos() { AxisName = "Y轴", Pos = 0 },
                    new AxisPos() { AxisName = "Z轴", Pos = 0 },
                    new AxisPos() { AxisName = "R轴", Pos = 0 }
                },
                PosName = "目标相机中心点坐标"
            };

            this.AttachPoint = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {

                    new AxisPos() { AxisName = "X轴", Pos = 0 },
                    new AxisPos() { AxisName = "Y轴", Pos = 0 },
                    new AxisPos() { AxisName = "Z轴", Pos = 0 },
                    new AxisPos() { AxisName = "R轴", Pos = 0 }
                },
                PosName = "贴附坐标"
            };
        }

        public void Initialize()
        {

            CameraExCalibA = (CameraExCalib)CameraCalibManager.Instance.GetCalibByName(CamCalibAName);
            CameraExCalibB = (CameraExCalib)CameraCalibManager.Instance.GetCalibByName(CamCalibBName);
            _coordConverterA = new CoordConverterHalcon();
            _coordConverterB = new CoordConverterHalcon();

            _coordConverterA.Initialize(CamCalibAName);
            _coordConverterB.Initialize(CamCalibBName);

            CameraExCalibs.Add(CameraExCalibA);
            CameraExCalibs.Add(CameraExCalibB);

            foreach (var item in CamCalibACenterPoint.AxisList)
            {
                if (item.AxisName.Contains("X")) item.Axis = this.CameraExCalibA.AxisX;
                if (item.AxisName.Contains("Y")) item.Axis = this.CameraExCalibA.AxisY;
                if (item.AxisName.Contains("Z")) item.Axis = this.CameraExCalibA.AxisZ;
                if (item.AxisName.Contains("R")) item.Axis = this.CameraExCalibA.AxisR;
            }

            foreach (var item in CamCalibBCenterPoint.AxisList)
            {
                if (item.AxisName.Contains("X")) item.Axis = this.CameraExCalibB.AxisX;
                if (item.AxisName.Contains("Y")) item.Axis = this.CameraExCalibB.AxisY;
                if (item.AxisName.Contains("Z")) item.Axis = this.CameraExCalibB.AxisZ;
                if (item.AxisName.Contains("R")) item.Axis = this.CameraExCalibB.AxisR;
            }

            foreach (var item in AttachPoint.AxisList)
            {
                if (item.AxisName.Contains("X")) item.Axis = this.CameraExCalibA.AxisX;
                if (item.AxisName.Contains("Y")) item.Axis = this.CameraExCalibA.AxisY;
                if (item.AxisName.Contains("Z")) item.Axis = this.CameraExCalibA.AxisZ;
                if (item.AxisName.Contains("R")) item.Axis = this.CameraExCalibA.AxisR;
            }


            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            foreach (var item in this.CameraExCalibA.DeviceComponents)
            {
                var digital = deviceComponents.FirstOrDefault(d => d.Name == item.Name);
                if (digital == null)
                    deviceComponents.Add(item);
            }
            foreach (var item in this.CameraExCalibB.DeviceComponents)
            {
                var digital = deviceComponents.FirstOrDefault(d => d.Name == item.Name);
                if (digital == null)
                    deviceComponents.Add(item);
            }

            // Replace the following line:
            // this.DigitalOutputs.AddRange(digitalOutputBases);

            // With the following code:
            foreach (var item in deviceComponents)
            {
                if (!this.DeviceComponents.Contains(item)) this.DeviceComponents.Add(item);
            }
        }

        public bool Load(string path, out IMachineCalib calib)
        {
            bool rtn = true;
            CameraFusionCalib calib1 = SerializeHelper.Load<CameraFusionCalib>(this.GetType(), path) as CameraFusionCalib;
            calib = calib1;
            this.Name = calib.Name;
            this.Description = calib1.Description;
            this.CamCalibAName = calib1.CamCalibAName;
            this.CamCalibBName = calib1.CamCalibBName;
            this.CamCalibACenterPoint = calib1.CamCalibACenterPoint;
            this.CamCalibBCenterPoint = calib1.CamCalibBCenterPoint;
            this.AttachPoint = calib1.AttachPoint;
            this.ZSafePos = calib1.ZSafePos;
            Initialize();
            return rtn;
        }

        public void Save()
        {
            SerializeHelper.Save(this, CalibFilePath);
        }

        public void Start()
        {
            if (this.CamCalibACenterPoint != null && this.CamCalibBCenterPoint.AxisList.Count >= 2 &&
                this.CamCalibBCenterPoint != null && this.CamCalibBCenterPoint.AxisList.Count >= 2)
            {
                this.CameraExCalibA.IsStop = false;
                this.CameraExCalibB.IsStop = false;
                double xInterval = Math.Min(CameraExCalibA.XInterval.Value, CameraExCalibB.XInterval.Value);
                double yInterval = Math.Min(CameraExCalibA.YInterval.Value, CameraExCalibB.YInterval.Value);
                bool isReverse = this.CamRelationType == ECamRelationType.Mirror;
                var pointsImgA = GetCalibCameraPixData(CameraExCalibA, CamCalibACenterPoint, this._coordConverterA,
                    xInterval, yInterval, true, out double xcenterA, out double ycenterA, out List<PointF> pointFRulersA);

                this.AttachAction();

                var pointsImgB = GetCalibCameraPixData(CameraExCalibB, CamCalibBCenterPoint, this._coordConverterB,
                    xInterval, yInterval, false, out double xcenterB, out double ycenterB, out List<PointF> pointFRulersB);

                double xBasePos = xcenterA + xcenterB - XAttachPos;
                double yBasePos = ycenterA + ycenterB - YAttachPos;
                ImgPointFsA = pointsImgA;
                ImgPointFsB = pointsImgB;
                RulerPointFsA = pointFRulersA;
                RulerPointFsB = pointFRulersB;
                this._calibBase.CalibBasePoint = new PointXYZR(xBasePos, yBasePos, 0, RAttachPos);
                this._calibBase.Name = this.Name;
                this._calibBase.ImgWidth = (uint)((CameraParam)this.CameraExCalibA.Camera.DeviceParam).ImgWidth;
                this._calibBase.ImgHeight = (uint)((CameraParam)this.CameraExCalibA.Camera.DeviceParam).ImgHeigh; ;
                this._calibBase.VectorToHomMat2d(pointsImgA, pointsImgB);
                this.Sx = this._calibBase.Sx;
                this.Sy = this._calibBase.Sy;
                this.Phi = this._calibBase.Phi;
                this.Tx = this._calibBase.Tx;
                this.Ty = this._calibBase.Ty;

            }
        }


        public void BlowAction()
        {
            SuckerModule?.StopSuck();
            SuckerModule?.Blow(false, true);
            Thread.Sleep(300);
        }
        public void StopBlowAction()
        {
            SuckerModule?.Blow(false, false);
        }

        public void SuckAction()
        {
            SuckerModule?.Blow(false, false);
            SuckerModule?.Suck();
        }

        public void StopSuckAction()
        {
            SuckerModule?.StopSuck();
        }

        public void GetCameraACalibCameraPixData()
        {
            double xInterval = Math.Min(CameraExCalibA.XInterval.Value, CameraExCalibB.XInterval.Value);
            double yInterval = Math.Min(CameraExCalibA.YInterval.Value, CameraExCalibB.YInterval.Value);
            bool isReverse = this.CamRelationType == ECamRelationType.Mirror;
            var pointsImgA = GetCalibCameraPixData(CameraExCalibA, CamCalibACenterPoint, this._coordConverterA,
                xInterval, yInterval, true, out double xcenterA, out double ycenterA, out List<PointF> pointFRulers);
        }

        public void GetCameraBCalibCameraPixData()
        {
            double xInterval = Math.Min(CameraExCalibA.XInterval.Value, CameraExCalibB.XInterval.Value);
            double yInterval = Math.Min(CameraExCalibA.YInterval.Value, CameraExCalibB.YInterval.Value);
            var pointsImgB = GetCalibCameraPixData(CameraExCalibB, CamCalibBCenterPoint, this._coordConverterB,
                  xInterval, yInterval, false, out double xcenterB, out double ycenterB , out List<PointF> pointFRulers);
        }
        private List<PointF> GetCalibCameraPixData(CameraExCalib cameraExCalib, AxisPosCollection axisPosCollection, CoordConverter coordConverter,
            double xInterval, double yInterval, bool isReverse, out double xruler, out double yruler,out List<PointF> pointFRulers)
        {
            ApprochFeatruePoint(cameraExCalib, axisPosCollection, coordConverter, out xruler, out yruler);
            List<PointF> pointFs = CalibHelper.GenCalibPosList(xruler, yruler, xInterval, yInterval, isReverse);
            var pointaA = cameraExCalib.GetNPointCalibData(pointFs);
            pointFRulers = pointaA.Select(a => a.ruler).ToList();
            return pointaA.Select(a => a.pix).ToList();
        }

        public void ApprochFeatruePointA()
        {
            ApprochFeatruePoint(CameraExCalibA, CamCalibACenterPoint, this._coordConverterA, out double rulerx, out double rulery);
        }

        public void ApprochFeatruePointB()
        {
            ApprochFeatruePoint(CameraExCalibB, CamCalibBCenterPoint, this._coordConverterB, out double rulerx, out double rulery);
        }

        private void ApprochFeatruePoint(CameraExCalib cameraExCalib, AxisPosCollection axisPosCollection, CoordConverter coordConverter, out double xruler, out double yruler)
        {
            double xa = axisPosCollection.AxisList[0].Pos;
            double ya = axisPosCollection.AxisList[1].Pos;
            xruler = 0;
            yruler = 0;
            cameraExCalib.MoveToTragetXY(xa, ya, out double x, out double y);
            Thread.Sleep(200);

            
            for (int i = 0; i < 5; i++)
            {
                MImage image = cameraExCalib.Camera.GetOneImage();
                InsPoint pointA = new InsPoint();
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    if (image != null)
                    {
                        cameraExCalib.GetFeaturePoint(HWindow, image, out double centerX, out double centerY, out double phi);
                        cameraExCalib.GetCurretnXYRuler(out double xout, out double yout);
                        pointA = coordConverter.ImgToRuler(new InsPoint(xout, yout), new PointF((float)centerX, (float)centerY));
                    }
                   
                }));
               
                cameraExCalib.AxisXYApproachPos(pointA.x, pointA.y, 5, out xruler, out yruler);
                Debug.WriteLine($"逼近后的X:{xruler}，Y：{yruler}");
                Thread.Sleep(200);
            }
            
        }

        public void Stop()
        {
            this.CameraExCalibA.Stop();
            this.CameraExCalibB.Stop();
           
        }

        public void Reset()
        {
            this.CameraExCalibA.Reset();
            this.CameraExCalibB.Reset();
        }
        public void SuckFilm()
        {
            var motionCard = this.CameraExCalibA.MotionCard;
            if (motionCard != null)
            {
                var axisX = this.CameraExCalibA.AxisX;
                var axisY = this.CameraExCalibA.AxisY;
                var axisZ = this.CameraExCalibA.AxisZ;
                var axisR = this.CameraExCalibA.AxisR;

                motionCard.Move(new List<AxisBase> { axisX, axisY },
                    new List<double> { this.XAttachPos, this.YAttachPos }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

                motionCard.Move(new List<AxisBase> { axisZ },
                    new List<double> { this.ZAttachPos }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

                SuckAction();

                Thread.Sleep(200);
                motionCard.Move(new List<AxisBase> { axisZ },
                    new List<double> { this.ZSafePos.Value }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

            }

        }

        public void AttachAction()
        {
            var motionCard = this.CameraExCalibA.MotionCard;
            if (motionCard != null)
            {
                var axisX = this.CameraExCalibA.AxisX;
                var axisY = this.CameraExCalibA.AxisY;
                var axisZ = this.CameraExCalibA.AxisZ;
                var axisR = this.CameraExCalibA.AxisR;

                motionCard.Move(new List<AxisBase> { axisX, axisY },
                    new List<double> { this.XAttachPos, this.YAttachPos }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

                motionCard.Move(new List<AxisBase> { axisZ },
                    new List<double> { this.ZAttachPos }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

                BlowAction();

                Thread.Sleep(200);
                motionCard.Move(new List<AxisBase> { axisZ },
                    new List<double> { this.ZSafePos.Value }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

            }
        }

        public void MoveZToSafePos()
        {
            var motionCard = this.CameraExCalibA.MotionCard;
            if (motionCard != null)
            {
                var axisX = this.CameraExCalibA.AxisX;
                var axisY = this.CameraExCalibA.AxisY;
                var axisZ = this.CameraExCalibA.AxisZ;
                var axisR = this.CameraExCalibA.AxisR;

                motionCard.Move(new List<AxisBase> { axisZ },
                    new List<double> { this.ZSafePos.Value }, this.CameraExCalibA.Vel,
                    this.CameraExCalibA.Vel * this.CameraExCalibA.Vel, EMoveMode.Abs);

            }
        }

        public void SaveCalibResult()
        {
            this._calibBase.Save();
        }

        public void RefershData()
        {
            if (this.RefershDataEvent != null) this.RefershDataEvent.Invoke();
        }
    }

    public enum ECamRelationType
    {
        Same = 0,
        Mirror = 1
    }
}
