/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  SuckerCalib
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/11 18:34:45
 * 更新时间 :  2025/7/11 18:34:45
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
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.Calibration.Core
{
    public class SuckerCalib : NotifyPropertyChanged, IMachineCalib
    {
        public SuckerCalib()
        {
        }
        public virtual string TypeDisplayName { get; set; } = "吸嘴标定";

        public virtual string TypeDisplay2Name { get; set; } = "吸嘴标定";
        [XmlIgnore]
        public HWindow hWindow;
        public string Name { get; set; } = "SuckerCalib1";
        public string Description { get; set; }

        
        public string CalibFilePath
        {
            get
            {
                if (!Directory.Exists(CameraCalibManager.Instance.CalibSuckerPath))
                    Directory.CreateDirectory(CameraCalibManager.Instance.CalibSuckerPath);
                return Path.Combine(CameraCalibManager.Instance.CalibSuckerPath, this.Name/* + ".config"*/);
            }
        }

        public string AlgorParamGeometryCenterFilePath
        {
            get
            {
                string path = Path.Combine(CameraCalibManager.Instance.CalibSuckerPath, this.Name + "GeometryCenterParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string AlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(AlgorParamGeometryCenterFilePath, this._mHalcon.ModelFileName);
                return path;
            }
        }

        [Browsable(true)]
        [DisplayName("选择标定")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraFusionCalib), SourceMethod = "GetCamCalibeNames",
           WindowTitle = "选择标定")]
        public string CameraExCalibName { get; set; } = "Camera1";

        public static List<string> GetCamCalibeNames() => CameraCalibManager.Instance.GetMachineCalibNames<CameraExCalib>();
        private CameraExCalib _cameraExCalib = new CameraExCalib();
        [XmlIgnore]
        public CameraExCalib CameraExCalib
        {
            get { return _cameraExCalib; }
            set { UpdateProperty(ref _cameraExCalib, value); }
        }


        private HImage _currentImage;
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }
        [Browsable(true)]
        [DisplayName("目标标定名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraFusionCalib), SourceMethod = "GetCamCalibeNames",
          WindowTitle = "目标标定选择")]
        public List<string> TragetCalibNameList { get; set; } = new List<string>();

        [Browsable(true)]
        [DisplayName("融合标定选择")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(SuckerCalib), SourceMethod = "GetFushionCamCalibeNames",
            WindowTitle = "融合标定选择")]
        public List<string> FusionCalibNameList { get; set; } = new List<string>();
        public static List<string> GetFushionCamCalibeNames() => CameraCalibManager.Instance.GetMachineCalibNames<CameraFusionCalib>();

        [XmlIgnore]
        public List<CoordConverterHalcon> TragetCoordConverterList { get; set; } = new List<CoordConverterHalcon>();

        [XmlIgnore]
        public List<CoordConverterCamFusionHalcon> FusionCoordConverterList { get; set; } = new List<CoordConverterCamFusionHalcon>();

        private AxisPosCollection _calibPos;
        public AxisPosCollection CalibPos
        {
            get { return _calibPos; }
            set
            {
                UpdateProperty(ref _calibPos, value);
            }
        }

        private AlgorithmGetRectCenter _algorParam = new AlgorithmGetRectCenter();
        public AlgorithmGetRectCenter AlgorParam
        {
            get => this._algorParam;
            set => UpdateProperty(ref this._algorParam, value);
        }

        public double XCalibPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 4) ? this.CalibPos.AxisList[0].Pos : 0; // X轴中心位置
        public double YCalibPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 4) ? this.CalibPos.AxisList[1].Pos : 0; // Y轴中心位置
        public double ZCalibPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 4) ? this.CalibPos.AxisList[2].Pos : 0; // Z轴中心位置
        public double RCalibPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 4) ? this.CalibPos.AxisList[3].Pos : 0; // Z轴中心位置

        [XmlIgnore]
        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; } = new ObservableCollection<IDeviceComponent>();

        private ParamDataItenNum _rotationIntervalNum = new ParamDataItenNum() { Label = "旋转间距(°)", Value = 30 ,DecimalPlaces = 0 };
        public ParamDataItenNum RotationIntervalNum
        {
            get => _rotationIntervalNum;
            set=> UpdateProperty(ref _rotationIntervalNum, value);
        }

        private ParamDataItenNum _rotationTimeNum = new ParamDataItenNum() { Label = "旋转次数", Value = 12, DecimalPlaces = 0 };
        public ParamDataItenNum RotationTimeNum
        {
            get => _rotationTimeNum;
            set => UpdateProperty(ref _rotationTimeNum, value);
        }

        private double _rotationCenterX = 0;
        public double RotationCenterX
        {
            get => _rotationCenterX;
            set => UpdateProperty(ref _rotationCenterX, value);
        }

        private double _rotationCenterY = 0;
        public double RotationCenterY
        {
            get => _rotationCenterY;
            set => UpdateProperty(ref _rotationCenterY, value);
        }

        public List<PointXYR> RotationCalibImgPosList { get; set; } = new List<PointXYR>();
        public List<PointXYR> RotationCalibRulerPosList { get; set; } = new List<PointXYR>();

        public List<PointXYR> RotationTheoryRulerPosList { get; set; } = new List<PointXYR>();
        public List<PointXYR> RotationActualRulerPosList { get; set; } = new List<PointXYR>();

        private PointXYR _geometryCenter = new PointXYR(0, 0, 0);

        public PointXYR GeometryImgCenter
        {
            get => _geometryCenter;
            set => UpdateProperty(ref _geometryCenter, value);
        }

        public PointF GeometryRulerCenter { get; set; } = new PointF(0, 0); // 几何中心在标定尺上的位置
        public PointF RotationRulerCenter { get; set; } = new PointF(0, 0);

        public List<PointF> SuckerGeometryCornerPoints { get; set; } = new List<PointF>();
        public List<PointF> SuckerGeometryLinePoints { get; set; } = new List<PointF>();

        private MHalcon _mHalcon = new MHalcon();

        public event Action RefershDataEvent;
        public ObservableCollection<CenterPosConverter> CenterPosConverters { get; set; } = new ObservableCollection<CenterPosConverter>();

        private CenterPosConverter _centerPosConverter;
        public CenterPosConverter CurrentCenterPosConverter
        {
            get => _centerPosConverter;
            set => UpdateProperty(ref _centerPosConverter, value);
        }

        public void Create() 
        {
            this.CalibPos = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {

                    new AxisPos() { AxisName = "X轴", Axis = CameraExCalib.AxisX, Pos = 0 },
                    new AxisPos() { AxisName = "Y轴", Axis = CameraExCalib.AxisY, Pos = 0 },
                    new AxisPos() { AxisName = "Z轴", Axis = CameraExCalib.AxisZ, Pos = 0 },
                    new AxisPos() { AxisName = "R轴", Axis = CameraExCalib.AxisR, Pos = 0 }
                },
                PosName = "旋转中心标定坐标"
            };

        }

        public void Initialize()
        {
            this.CameraExCalib = (CameraExCalib)CameraCalibManager.Instance.GetCalibByName(this.CameraExCalibName);
            foreach (var item in this.TragetCalibNameList)
            {
                CoordConverterHalcon coordConverterHalcon = new CoordConverterHalcon();
                coordConverterHalcon.Initialize(item);
                TragetCoordConverterList.Add(coordConverterHalcon);
            }

            foreach (var item in this.FusionCalibNameList)
            {
                CoordConverterCamFusionHalcon coord= new CoordConverterCamFusionHalcon();
                coord.Initialize(item);
                 FusionCoordConverterList.Add(coord);
            }

            foreach (var item in CalibPos.AxisList)
            {
                if (item.AxisName.Contains("X")) item.Axis = this.CameraExCalib.AxisX;
                if (item.AxisName.Contains("Y")) item.Axis = this.CameraExCalib.AxisY;
                if (item.AxisName.Contains("Z")) item.Axis = this.CameraExCalib.AxisZ;
                if (item.AxisName.Contains("R")) item.Axis = this.CameraExCalib.AxisR;
            }

            foreach (var item in this.CameraExCalib.DeviceComponents)
            {
                this.DeviceComponents.Add(item);
            }

            this.AlgorParam.Initialize();
        }

        public void CalibRotationCenter()
        {
            if (CameraExCalib != null)
            {
                if (CalibPos.AxisList.Count == 4)
                {
                    this.CameraExCalib.IsStop = false;
                    this.RotationCalibImgPosList.Clear();
                    this.RotationCalibRulerPosList.Clear();
                    CameraExCalib.MoveTo(this.CalibPos);
                    CameraExCalib.AxisR.GetEncRule(out double rpos);
                    Thread.Sleep(200);
                    //CameraExCalib.MHalcon.PatStartAngle = -180;
                    //CameraExCalib.MHalcon.PatAngleExtent = 360;
                    for (int i = 0; i < this.RotationTimeNum.Value; i++)
                    {
                        if (this.CameraExCalib.IsStop) break;
                        double angle = rpos + i * this.RotationIntervalNum.Value;
                        CameraExCalib.MoveToTragetR(angle, out double outangle);
                        var image = CameraExCalib.Camera.GetOneImage();

                        double centerX = 0, centerY = 0, phi = 0;
                        Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            if (image != null)
                            {
                                CameraExCalib.GetFeaturePoint(hWindow, image, out centerX, out centerY, out phi);
                            }
                        }));
                        this.RotationCalibImgPosList.Add(new PointXYR() { X = centerX, Y = centerY, R = phi });
                        this.RotationCalibRulerPosList.Add(new PointXYR() { X = this.XCalibPos, Y = this.YCalibPos, R = outangle });
                    }
                }
            }

            this.CalculateCircleCenter(RotationCalibImgPosList);
        }

        public void VerifyRotationCenter()
        {
            if (CameraExCalib != null)
            {
                if (CalibPos.AxisList.Count == 4)
                {
                    this.CameraExCalib.IsStop = false;
                    this.RotationCalibImgPosList.Clear();
                    this.RotationCalibRulerPosList.Clear();
                   // CameraExCalib.MoveTo(this.CalibPos);
                    CameraExCalib.AxisR.GetEncRule(out double rpos);
                    CameraExCalib.GetCurretnXYRuler(out double xpos, out double ypos);
                    Thread.Sleep(200);
                    //CameraExCalib.MHalcon.PatStartAngle = -180;
                    //CameraExCalib.MHalcon.PatAngleExtent = 360;
                    for (int i = 0; i < this.RotationTimeNum.Value; i++)
                    {
                        if (this.CameraExCalib.IsStop) break;
                        double angle = rpos + i * this.RotationIntervalNum.Value;
                        CameraExCalib.MoveToTragetR(angle, out double outangle);
                        var image = CameraExCalib.Camera.GetOneImage();

                        double centerX = 0, centerY = 0, phi = 0;
                        Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            if (image != null)
                            {
                                CameraExCalib.GetFeaturePoint(hWindow, image, out centerX, out centerY, out phi);
                            }
                        }));
                      
                        InsPoint calibBasePos = new InsPoint(this.XCalibPos, this.YCalibPos);
                        CoordConverterHalcon converterSelf = new CoordConverterHalcon();
                        converterSelf.Initialize(this.CameraExCalib.Name);
                        InsPoint markCenter = converterSelf.ImgToRuler(calibBasePos, new PointF((float)centerX, (float)centerY));
                        double xoffset = 0, yoffset = 0;
                        PointF markCenterBasePoint = new PointF();
                        double markangle = 0;
                        if (i == 0)
                        {
                            xoffset = markCenter.x; yoffset = markCenter.y;
                            markCenterBasePoint= new PointF(markCenter.x, markCenter.y);
                        }
                        List<InsPoint> insPoints = new List<InsPoint>();
                        for (int j = 0; j < this.SuckerGeometryLinePoints.Count; j++)
                        {
                            var pointXY = converterSelf.ImgToRuler(calibBasePos,
                              SuckerGeometryLinePoints[j]);
                            insPoints.Add(new InsPoint(pointXY.x, pointXY.y));
                        }
                        double geometryImgCenterR = 0;
                        if (insPoints.Count == 8)
                        {
                            HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[1].Y, this.SuckerGeometryLinePoints[1].X,
                                this.SuckerGeometryLinePoints[0].Y, this.SuckerGeometryLinePoints[0].X, out HTuple angle1);
                            HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[4].Y, this.SuckerGeometryLinePoints[4].X,
                              this.SuckerGeometryLinePoints[5].Y, this.SuckerGeometryLinePoints[5].X, out HTuple angle2);
                            HOperatorSet.TupleRad(RCalibPos, out HTuple deg);
                            geometryImgCenterR = (angle2.D + angle1.D) / 2;
                            deg.Dispose();
                        }
                        this.RotationActualRulerPosList.Add(new PointXYR() { X = markCenter.x, Y = markCenter.y, R = geometryImgCenterR });
                        if (i == 0)
                        {
                            markangle = geometryImgCenterR;
                        }
                        CenterPosConverter centerPosConverter = new CenterPosConverter();
                        centerPosConverter.Initialize(this.Name + "_" + this.CameraExCalib.Name);
                        HOperatorSet.TupleRad(i * this.RotationIntervalNum.Value, out HTuple rad);
                        MHalcon mHalcon = new MHalcon();
                        PointF pointFTheory = mHalcon.GetRotatePointByOnePoint(new PointF((float)xpos, (float)ypos), markCenterBasePoint, rad + markangle);
                        //CurrentCenterPosConverter.GetGeometryCenterByRotationCenter(new PointXYR(), deg1);

                        HOperatorSet.TupleDeg(rad + markangle, out HTuple deg1);
                        this.RotationTheoryRulerPosList.Add(new PointXYR() { X = pointFTheory.X, Y = pointFTheory.Y, R = deg1 });
                    }
                }
            }

            this.CalculateCircleCenter(RotationCalibImgPosList);
        }

        public void CalculateCircleCenter(List<PointXYR> points)
        {
            List<PointF> centers = new List<PointF>();
            foreach (var item in points)
            {
                centers.Add(new PointF((float)item.X, (float)item.Y));
            }

            HObject hObject = new HObject();
            HObject hObject1 = new HObject();
            HObject hObject2 = new HObject();
            HOperatorSet.GenEmptyObj(out hObject);
            HOperatorSet.GenEmptyObj(out hObject1);
            HOperatorSet.GenEmptyObj(out hObject2);
            _mHalcon.FitCircle(centers, out double x, out double y, out double r, out HObject obj);
            
            hWindow.DispObj(obj);
            this.RotationCenterX = x;
            this.RotationCenterY = y;
        }

        public void CalibGeometryCenter()
        {
            CameraExCalib ameraExCalib = new CameraExCalib();

            var image = CameraExCalib.Camera.GetOneImage();

            //HObject image = new HObject();
            //string hv_ImageFilePath = "D:\\img1.bmp"; // 替换为实际的图像路径
            //HOperatorSet.ReadImage(out image, hv_ImageFilePath);
            double centerX = 0, centerY = 0, phi = 0;
            //this._mHalcon.IsSetLineThreshold = true;
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                //GetFeaturePoint(hWindow, image/*.Bitmap.Bitmap2HObjectBpp8()*/, out centerX, out centerY, out phi);
                GetFeaturePoint(hWindow, image.Bitmap.Bitmap2HObjectBpp8(), out centerX, out centerY, out phi);
            }));

            //this._mHalcon.IsSetLineThreshold = false;
            this.GeometryImgCenter.X = centerX;
            this.GeometryImgCenter.Y = centerY;
            this.GeometryImgCenter.R = phi;
        }
        

        public void CalculateCalibResult()
        {
            CenterPosConverters.Clear();
            //foreach (var item in this.TragetCalibNameList)
            //{
            //    CoordConverterHalcon coordConverter = new CoordConverterHalcon();
            //    coordConverter.Initialize(item);
            //    this.TragetCoordConverterList.Add(coordConverter);
            //}

            //foreach (var item in this.FusionCalibNameList)
            //{
            //    CoordConverterCamFusionHalcon coordConverter = new CoordConverterCamFusionHalcon();
            //    coordConverter.Initialize(item);
            //    this.FusionCoordConverterList.Add(coordConverter);
            //}

            InsPoint calibBasePos = new InsPoint(this.XCalibPos, this.YCalibPos);
            if (this.TragetCoordConverterList.Count > 0 &&
                this.TragetCoordConverterList.Count == this.FusionCoordConverterList.Count)
            {
                CoordConverterHalcon converterSelf = new CoordConverterHalcon();
                converterSelf.Initialize(this.CameraExCalib.Name);
                InsPoint rotationCenter = converterSelf.ImgToRuler(calibBasePos, new PointF((float)RotationCenterX, (float)RotationCenterY));
                InsPoint geometryCenter = converterSelf.ImgToRuler(calibBasePos, new PointF((float)GeometryImgCenter.X, (float)GeometryImgCenter.Y));
                this.GeometryRulerCenter = new PointF((float)geometryCenter.x, (float)geometryCenter.y);
                this.RotationRulerCenter = new PointF((float)rotationCenter.x, (float)rotationCenter.y);

                PointF calibBasePos2RotationCenterOffset= new PointF((float)(rotationCenter.x - geometryCenter.x), (float)(rotationCenter.y - geometryCenter.y));

                for (int i = 0; i < this.TragetCoordConverterList.Count; i++)
                {
                    var fusionConverter = this.FusionCoordConverterList[i];
                    var tragetConverter = this.TragetCoordConverterList[i];

                    InsPoint rotationCenterPoint = CoordConverterHelper.CoordConverterAImg2BImg2BRuler(fusionConverter, tragetConverter,
                           new PointF((float)RotationCenterX, (float)RotationCenterY));

                    CalibCenter calibCenter = new CalibCenter();
                    calibCenter.Name = this.Name + "_" + this.TragetCalibNameList[i];
                    double offsetx = rotationCenterPoint.x - this.XCalibPos;
                    double offsety = rotationCenterPoint.y - this.YCalibPos;
                    calibCenter.Camera2RotationCenterOffset = new PointF((float)offsetx, (float)offsety);
                    
                    InsPoint geometryCenterPoint = CoordConverterHelper.CoordConverterAImg2BImg2BRuler(fusionConverter, tragetConverter,
                         new PointF((float)GeometryImgCenter.X, (float)GeometryImgCenter.Y));
              
                    //double xoffset1 = geometryCenterPoint.x - rotationCenterPoint.x;
                    //double yoffset1 = geometryCenterPoint.y - rotationCenterPoint.y;
                    //double roffset1 = 0;// geometryCenterPoint.R - RCalibPos;//几何中心角度减去标定时基准角度

                    List<InsPoint> insPoints = new List<InsPoint>();
                    for (int j = 0; j < this.SuckerGeometryLinePoints.Count; j++)
                    {
                        var pointXY = CoordConverterHelper.CoordConverterAImg2BImg2BRuler(fusionConverter, tragetConverter,
                          SuckerGeometryLinePoints[j]);
                        insPoints.Add(new InsPoint(pointXY.x, pointXY.y));
                    }

                    double geometryImgCenterR = 0;
                    if (insPoints.Count == 8)
                    {
                        HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[1].Y, this.SuckerGeometryLinePoints[1].X,
                            this.SuckerGeometryLinePoints[0].Y, this.SuckerGeometryLinePoints[0].X, out HTuple angle1);
                        HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[4].Y, this.SuckerGeometryLinePoints[4].X,
                          this.SuckerGeometryLinePoints[5].Y, this.SuckerGeometryLinePoints[5].X, out HTuple angle2);
                        HOperatorSet.TupleRad(RCalibPos, out HTuple deg);
                        geometryImgCenterR = (angle2.D + angle1.D) / 2;
                        deg.Dispose();
                    }

                    double xoffset1 = geometryCenterPoint.x - rotationCenterPoint.x;
                    double yoffset1 = geometryCenterPoint.y - rotationCenterPoint.y;
                    double roffset1 = this.GeometryImgCenter.R - geometryImgCenterR;

                    calibCenter.GeometryCalibAngle = geometryImgCenterR;
                    calibCenter.Geometry2RotationCenterOffset = new PointXYR((float)xoffset1, (float)yoffset1, 0);
                    calibCenter.GeometryCalibBasePoint = new PointXYZR(this.XCalibPos, this.YCalibPos, this.ZCalibPos, this.RCalibPos);
                    calibCenter.RotationCenter = new PointF((float)rotationCenter.x, (float)rotationCenter.y);
                    calibCenter.GeometryCenter = new PointF((float)geometryCenter.x, (float)geometryCenter.y);
                    calibCenter.CalibBasePos2RotationCenterOffset = calibBasePos2RotationCenterOffset;
                    calibCenter.Save();

                    CenterPosConverter centerPosConverter = new CenterPosConverter();
                    centerPosConverter.Initialize(calibCenter.Name);
                    CenterPosConverters.Add(centerPosConverter);
                }

                if (TragetCalibNameList.Count == 0 && FusionCalibNameList.Count == 0)
                {
                    CoordConverterHalcon converter = new CoordConverterHalcon();
                    converter.Initialize(this.CameraExCalib.Name);
                    InsPoint rotationCenterPoint = converter.ImgToRuler(calibBasePos, new PointF((float)RotationCenterX, (float)RotationCenterY));
                    InsPoint geometryCenterPoint = converter.ImgToRuler(calibBasePos, new PointF((float)GeometryImgCenter.X, (float)GeometryImgCenter.Y));
                    CalibCenter calibCenter = new CalibCenter();
                    calibCenter.Name = this.Name + "_" + this.CameraExCalib.Name;
                    

                    List<InsPoint> insPoints = new List<InsPoint>();
                    for (int j = 0; j < this.SuckerGeometryLinePoints.Count; j++)
                    {
                        var pointXY = converter.ImgToRuler(calibBasePos,
                          SuckerGeometryLinePoints[j]);
                        insPoints.Add(new InsPoint(pointXY.x, pointXY.y));
                    }

                    double geometryImgCenterR = 0;
                    if (insPoints.Count == 8)
                    {
                        HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[1].Y, this.SuckerGeometryLinePoints[1].X,
                            this.SuckerGeometryLinePoints[0].Y, this.SuckerGeometryLinePoints[0].X, out HTuple angle1);
                        HOperatorSet.AngleLx(this.SuckerGeometryLinePoints[4].Y, this.SuckerGeometryLinePoints[4].X,
                          this.SuckerGeometryLinePoints[5].Y, this.SuckerGeometryLinePoints[5].X, out HTuple angle2);
                        HOperatorSet.TupleDeg(RCalibPos, out HTuple deg);
                        geometryImgCenterR = (angle2.D + angle1.D) / 2;
                        deg.Dispose();
                    }
                    double xoffset1 = geometryCenterPoint.x - rotationCenterPoint.x;
                    double yoffset1 = geometryCenterPoint.y - rotationCenterPoint.y;
                    double roffset1 = this.GeometryImgCenter.R - geometryImgCenterR;

                    calibCenter.GeometryCalibAngle = geometryImgCenterR;
                    calibCenter.Geometry2RotationCenterOffset = new PointXYR((float)xoffset1, (float)yoffset1, 0);
                    calibCenter.GeometryCalibBasePoint = new PointXYZR(this.XCalibPos, this.YCalibPos, this.ZCalibPos, this.RCalibPos);
                    calibCenter.RotationCenter = new PointF((float)rotationCenter.x, (float)rotationCenter.y);
                    calibCenter.GeometryCenter = new PointF((float)geometryCenter.x, (float)geometryCenter.y);
                    calibCenter.CalibBasePos2RotationCenterOffset = calibBasePos2RotationCenterOffset;
                    calibCenter.Save();

                    CenterPosConverter centerPosConverter = new CenterPosConverter();
                    centerPosConverter.Initialize(calibCenter.Name);
                    CenterPosConverters.Add(centerPosConverter);
                }
            }          
        }

        public void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        {
            centerX = 0;
            centerY = 0;
            phi = 0;
            List<PointF> pointFs = new List<PointF>();
            HTuple hv_LineList = new HTuple();
            string paramPath = AlgorParamGeometryCenterFilePath; // 参数路径
            double x = 0, y = 0, phi1 = 0;
            int waitTime = 5000; // 等待时间

            Task.Run(() =>
            {
                this._mHalcon.GetRectCenterByModelAndLine(window, image, paramPath, "",
               this.AlgorParam.IsDrawInspectRect.Value, this.AlgorParam.IsSetModel.Value, this.AlgorParam.IsDrawLineRoi.Value,
               true, (int)this.AlgorParam.LineNum.Value, this.AlgorParam.IsLineClose.Value, new List<int> { 0, 2 }, new List<bool> { false, true },
                out pointFs, out hv_LineList, out x, out y, out phi1);

            }).Wait(waitTime);

            centerX = x;
            centerY = y;
            phi = phi1;
            SuckerGeometryCornerPoints = pointFs;
            SuckerGeometryLinePoints.Clear();
            for (int i = 0; i < (hv_LineList.Length / 4); i++)
            {
                SuckerGeometryLinePoints.Add(new PointF((float)hv_LineList[i * 4 + 1].D, (float)hv_LineList[i * 4].D));
                SuckerGeometryLinePoints.Add(new PointF((float)hv_LineList[i * 4 + 3].D, (float)hv_LineList[i * 4 + 2].D));
            }


            //var result = this.CameraExParamCalibView.Dispatcher.Invoke(new Func<(double x, double y, double r)>(() =>
            //{
            //    Task<(double, double, double)> task1 = Task.Run<(double x, double y, double r)>(() =>
            //    {
            //        MHalcon.GetRectCenterByModelAndLine(window, image.Bitmap.Bitmap2HObjectBpp8(), paramPath, "",
            //        this.AlgorParam.IsDrawInspectRect.Value, this.AlgorParam.IsSetModel.Value, this.AlgorParam.IsDrawLineRoi.Value,
            //        true, (int)this.AlgorParam.LineNum.Value, this.AlgorParam.IsLineClose.Value, new List<int> { 0, 2 }, out x, out y, out phi1);
            //        return (x, y, phi1);
            //    });

            //    task1.Wait(5000);
            //    return (task1.Result.Item1, task1.Result.Item2, task1.Result.Item3);
            //}));
            //centerX = result.x;
            //centerY = result.y;
            //phi = result.r;
        }

        public bool Load(string path, out IMachineCalib calib)
        {
            bool rtn = true;
            SuckerCalib calib1 = SerializeHelper.Load<SuckerCalib>(this.GetType(), path) as SuckerCalib;
            calib = calib1;
            this.Name = calib1.Name;
            this.Description = calib1.Description;
            this.CameraExCalibName = calib1.CameraExCalibName;
            this.FusionCalibNameList = calib1.FusionCalibNameList;
            this.TragetCalibNameList = calib1.TragetCalibNameList;
            this.RotationCenterX = calib1.RotationCenterX;
            this.RotationCenterY = calib1.RotationCenterY;
            this.GeometryImgCenter = calib1.GeometryImgCenter;
            this.CalibPos= calib1.CalibPos;
            this.RotationIntervalNum = calib1.RotationIntervalNum;
            this.RotationTimeNum = calib1.RotationTimeNum;
            //this.Initialize();
            return rtn;
        }

        public void Save()
        {
            SerializeHelper.Save(this, CalibFilePath);
        }

        public void Start()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            CameraExCalib.Stop();
        }

        public void RefershData()
        {
            if (this.RefershDataEvent != null) this.RefershDataEvent.Invoke();
        }

        public void GetImgForModel()
        {
            this.CurrentImage = new HImage(this.CameraExCalib.Camera.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
        }
    }
}