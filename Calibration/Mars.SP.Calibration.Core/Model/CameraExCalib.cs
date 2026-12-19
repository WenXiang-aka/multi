/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  CameraExData
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/2 9:50:36
 * 更新时间 :  2025/7/2 9:50:36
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
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using System.Xml.Serialization;

using Point = System.Drawing.Point;

namespace Mars.SP.Calibration.Core
{
    public class CameraExCalib : CameraExCalibNoAxis
    {
        [Browsable(true)]
        public override string Name { get; set; } = "CameraEx1";
        public override string Description { get; set; }

        public override string TypeDisplayName { get; set; } = "相机外参标定";

        public override string TypeDisplay2Name { get; set; } = "相机外参标定";

        [XmlIgnore]
        public MotionCardBase MotionCard;

        public AxisPosCollectionList AxisPosCollectionList { get; set; }
        public AxisPosCollection axisPosCollection
        {
            get
            {
                return new AxisPosCollection()
                {
                    PosName="1",
                    AxisList = new ObservableCollection<AxisPos>()
                    {
                        new AxisPos() { Axis = AxisX, AxisName = "X", Pos = XCenterPos },
                        new AxisPos() { Axis = AxisY, AxisName = "Y", Pos = YCenterPos },
                        new AxisPos() { Axis = AxisR, AxisName = "R", Pos = RCenterPos }
                    }
                };
            }
        }
        #region 硬件名称（按照名称索引硬件）
        [Browsable(true)]
        [DisplayName("轴卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType =typeof(CameraExCalib),SourceMethod = "GetMotionCardNames",
            WindowTitle ="选择运动控制卡")]
        public string MotionCardName { get; set; }

        [Browsable(true)]
        [DisplayName("X轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisXName { get; set; }

        [Browsable(true)]
        [DisplayName("Y轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetAxisNames",
           WindowTitle = "选择轴")]
        public string AxisYName { get; set; }

        [Browsable(true)]
        [DisplayName("Z轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public string AxisZName { get; set; }

        [Browsable(true)]
        [DisplayName("R轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public string AxisRName { get; set; }

       


        [Browsable(true)]
        [DisplayName("辅助轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CameraExCalib), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public List<string> OtherAxisNameList { get; set; } = new List<string>();


        public static List<string> GetAxisNames() => DevicesManager.Instance.GetDeviceComponentNames<IAxis>();
        public static List<string> GetMotionCardNames() => DevicesManager.Instance.GetDeviceNames<MotionCardBase>();
        public static List<string> GetCameraNames() => DevicesManager.Instance.GetDeviceNames<CameraBase>();
        public static List<string> GetDigitalOutputsNameList() => DevicesManager.Instance.GetDeviceComponentNames<IOBase>();
        #endregion

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
        [XmlIgnore]
        public AxisBase AxisR { get; set; }


        //[XmlIgnore]
        //public ObservableCollection<DigitalOutputBase> DigitalOutputs { get; set; } = new ObservableCollection<DigitalOutputBase>();

        //[XmlIgnore]
        //public ObservableCollection<AxisBase> OtherAxes { get; set; } = new ObservableCollection<AxisBase>();
      
        public double XCenterPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 3) ? this.CalibPos.AxisList[0].Pos : 0; // X轴中心位置
        public double YCenterPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 3) ? this.CalibPos.AxisList[1].Pos : 0; // Y轴中心位置
        //public double ZCenterPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 4) ? this.CalibPos.AxisList[2].Pos : 0; // Z轴中心位置
        public double RCenterPos => (this.CalibPos != null && this.CalibPos.AxisList.Count == 3) ? this.CalibPos.AxisList[2].Pos : 0; // Z轴中心位置
        public ParamDataItenNum XInterval { get; set; } = new ParamDataItenNum() { Label = "X步距", Value = 2 };// X轴间隔
        public ParamDataItenNum YInterval { get; set; } = new ParamDataItenNum() { Label = "Y步距", Value = 2 }; // Y轴间隔

        public ParamDataItenNum ZAxisSafePos { get; set; } = new ParamDataItenNum() { Label = "Z轴安全位置", Value = 2 }; // Y轴间隔
        public ParamDataItenNum ZAxisCalibPos { get; set; } = new ParamDataItenNum() { Label = "Z轴标定位置", Value = 2 }; 
        public double PosAccuracy { get; set; } = 0.005; // 位置精度
        public double Vel { get; set; } = 10;// 速度
        public int InPosWaitTime { get; set; } = 1000; // 位置等待时间ms
        public double ZSafePos { get; set; } = 0; // Z安全高度
        public double VelRate { get; set; } = 1; // 速度比率
        private double _acc => Vel * VelRate;
        public ECameraExCalibType CameraExCalibType { get; set; } = ECameraExCalibType.XYCalib; // 相机标定类型

        private bool _isFixedCam = false;

        /// <summary>
        /// 单轴标定时是否反转其他轴方向
        /// </summary>
        public bool IsFixedCam
        {
            get => _isFixedCam;
            set => UpdateProperty(ref _isFixedCam, value);
        }

        private bool _isInvertOtherAxisDir = false;

        /// <summary>
        /// 单轴标定时是否反转其他轴方向
        /// </summary>
        public bool IsInvertOtherAxisDir
        {
            get => _isInvertOtherAxisDir;
            set => UpdateProperty(ref _isInvertOtherAxisDir, value);
        }

        private bool _isUseRotationCenterCalib = false; // 是否使用旋转中心标定
        public bool IsUseRotationCenterCalib
        {
            get => _isUseRotationCenterCalib;
            set => UpdateProperty(ref _isUseRotationCenterCalib, value);
        }

        ////public bool IsMoveZ { get; set; } = false; // 是否移动Z轴
        public bool IsMoveR { get; set; } = false; // 是否移动Z轴

      
        private AxisPosCollection _calibPos;
        public AxisPosCollection CalibPos
        {
            get { return _calibPos; }
            set
            {
                UpdateProperty(ref _calibPos, value);
            }
        }

        public List<(PointF ruler, PointF pix)> RulerAndPixPoints { get; set; } = new List<(PointF ruler, PointF pix)>();


        public double _centerX;
        public double CenterX
        {
            get { return this._centerX; }
            set { UpdateProperty(ref _centerX, value); }
        }

        public double _centerY;
        public double CenterY
        {
            get { return this._centerY; }
            set { UpdateProperty(ref _centerY, value); }
        }

        public double _baseX;
        public double BaseX
        {
            get { return this._baseX; }
            set { UpdateProperty(ref _baseX, value); }
        }

        public double _baseY;
        public double BaseY
        {
            get { return this._baseY; }
            set { UpdateProperty(ref _baseY, value); }
        }

        public bool IsStop = false;

        public CameraExCalib()
        {
            this.AxisPosCollectionList = new AxisPosCollectionList()
            {
                PosListName = "旋转中心标定",
                AxisPosCollections = new System.Collections.ObjectModel.ObservableCollection<AxisPosCollection>() { axisPosCollection }
            };
        }

    

        protected CoordConverter _coordConverter;

        public override void Create()
        {
            CalibPos = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {
                    new AxisPos() { AxisName = "X轴", Axis = AxisX, Pos = this.XCenterPos },
                    new AxisPos() { AxisName = "Y轴", Axis = AxisY, Pos = this.YCenterPos },
                    new AxisPos() { AxisName = "R轴", Axis = AxisR, Pos = this.RCenterPos }
                },
                PosName = "中心坐标"
            };
        }
            
        

        public override void Initialize()
        {
            IDevice device = DevicesManager.Instance.GetDeviceByName(MotionCardName);
            MotionCard = device as MotionCardBase;
            if (MotionCard == null)
                throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

            IDevice cam = DevicesManager.Instance.GetDeviceByName(CameraName);
            Camera = cam as CameraBase;
            if (Camera == null)
                throw new ArgumentNullException(nameof(Camera), "Camera cannot be null.");

            AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
            AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);
            AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);
            AxisR = (AxisBase)MotionCard.GetAxis(AxisRName);
            //if (AxisX == null || AxisY == null || AxisZ == null || AxisR == null)
            //    throw new Exception("One or more axes are not found in the motion card.");

            AxisX?.ServoOn(true);
            AxisY?.ServoOn(true);
            AxisZ?.ServoOn(true);
            AxisR?.ServoOn(true);
          
            foreach (var item in CalibPos.AxisList)
            {
                if (item.AxisName.Contains("X")) item.Axis = this.AxisX;
                if (item.AxisName.Contains("Y")) item.Axis = this.AxisY;
                if (item.AxisName.Contains("Z")) item.Axis = this.AxisZ;
                if (item.AxisName.Contains("R")) item.Axis = this.AxisR;
            }

            foreach (var item in DigitalOutputsNameList)
            {
                DigitalOutputBase digitalOutputBase = DevicesManager.Instance.GetDeviceComponentbyName<DigitalOutputBase>(item) as DigitalOutputBase;
                this.DeviceComponents.Add(digitalOutputBase);
            }

            foreach (var item in OtherAxisNameList)
            {
                AxisBase axis = DevicesManager.Instance.GetDeviceComponentbyName<AxisBase>(item);
                this.DeviceComponents.Add(axis);
            }


            this.AlgorParam.AlgorParamPath=this.AlgorParamFilePath;
            this.AlgorParam.MHalcon = this.MHalcon;
            this.AlgorParam.Ini();



            foreach (var item in AxisPosCollectionList.AxisPosCollections)
            {
                foreach (var item1 in item.AxisList)
                {
                    if (item.AxisList.Count == 3)
                    {
                        item.AxisList[0].Axis = this.AxisX;
                        item.AxisList[1].Axis = this.AxisY;
                        item.AxisList[2].Axis = this.AxisR;
                    }
                }
            }
        }

        public virtual bool MoveToCenter()
        {
            if (MotionCard == null)
                return false;
            //if (IsMoveZ) MotionCard.Move(new List<AxisBase> { AxisZ },
            //     new List<double> { ZSafePos }, Vel, _acc, EMoveMode.Abs);

            List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
            List<double> pos = new List<double> { XCenterPos, YCenterPos };
            //if (IsMoveZ)
            //{
            //    axes.Add(AxisZ);
            //    pos.Add(ZCenterPos);
            //}

            if(IsMoveR)
            {
                axes.Add(AxisR);
                pos.Add(RCenterPos);
            }

            MotionCard.Move(axes, pos, Vel, _acc, EMoveMode.Abs);

            return true;
        }

        public void GetCurretnXYRuler( out double xout, out double yout)
        {
            xout = 0;
            yout = 0;
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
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
        public void MoveToTragetXY(double x, double y, out double xout, out double yout)
        {
            xout = 0;
            yout = 0;
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
                List<double> pos = new List<double> { x, y };
                MotionCard.Move(axes, pos, Vel, _acc, EMoveMode.Abs);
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

        public void MoveToTragetR(double r, out double rout)
        {
            rout = 0;
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisR };
                List<double> pos = new List<double> { r };
                MotionCard.Move(axes, pos, Vel, _acc, EMoveMode.Abs);
                System.Threading.Thread.Sleep(InPosWaitTime);
                if (MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisR }, out List<double> posOut))
                {
                    if (posOut.Count == 1)
                    {
                        rout = posOut[0];
                    }
                }
            }
        }
        public void GetCurretnRRuler(out double rout)
        {
            rout = 0;
            if (MotionCard != null)
            {
                if (MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisR }, out List<double> posOut))
                {
                    if (posOut.Count == 1)
                    {
                        rout = posOut[0];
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
                MotionCard.Move(axes, pos, Vel, _acc, EMoveMode.Abs);
            }
        }

        public void MoveToTragetXYZR(double x, double y, double z, double r)
        {
            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisZ, AxisR };
                List<double> pos = new List<double> { x, y, z, r };
                MotionCard.Move(axes, pos, Vel, _acc, EMoveMode.Abs);
            }
        }

        public void MoveTo(AxisPosCollection axisPosCollection)
        {
            var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            MotionCard.Move(axes, poslist, Vel, VelRate * Vel, EMoveMode.Abs);
        }


        public bool MoveTo(AxisBase axisBase, double pos)
        {
            if (MotionCard == null || axisBase == null)
                return false;
            List<AxisBase> axes = new List<AxisBase> { axisBase };
            List<double> posList = new List<double> { pos };
            return MotionCard.Move(axes, posList, Vel, _acc, EMoveMode.Abs);
        }

        public bool AxisXYApproachPos(double x, double y, int time, out double xRuler, out double yRuler)
        {
            xRuler = 0;
            yRuler = 0;
            for (int i = 0; i < time; i++)
            {
                MotionCard.Move(new List<AxisBase> { AxisX, AxisY },
                 new List<double> { x, y }, Vel, _acc, EMoveMode.Abs);
                System.Threading.Thread.Sleep(InPosWaitTime);
                if (MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> pos))
                {
                    if (pos.Count == 2)
                    {
                        if (Math.Abs(x - pos[0]) < PosAccuracy && Math.Abs(y - pos[1]) < PosAccuracy)
                        {
                            xRuler = pos[0];
                            yRuler = pos[1];
                            return true;
                        }
                    }
                }

                if (IsStop) return false;
            }

            return false;

        }
        List<PointF> rotationCalibImgPosList = new List<PointF>();
        public void CalibRotationCenter(int rotationTimes, int rotationInterval,out PointF centerPoint,out PointF firstPointOffset)
        {
            centerPoint = new PointF();
            firstPointOffset = new PointF();
            rotationCalibImgPosList = new List<PointF>();

            rotationInterval = 12;
            //if (CalibPos.AxisList.Count == 4)
            {
                this.IsStop = false;

                MoveTo(this.CalibPos);
                AxisR.GetEncRule(out double rpos);
                Thread.Sleep(200);
                //MHalcon.PatStartAngle = -180;
                //MHalcon.PatAngleExtent = 360;
                for (int i = 0; i < rotationTimes; i++)
                {
                    if (this.IsStop) break;
                    double angle = rpos + i * rotationInterval;
                    MoveToTragetR(angle, out double outangle);
                    var image = Camera.GetOneImage();

                    double centerX = 0, centerY = 0, phi = 0;
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        if (image != null)
                        {
                            this.GetFeaturePoint(HWindow, image, out centerX, out centerY, out phi);
                        }

                    }));
                    rotationCalibImgPosList.Add(new PointF((float)centerX, (float)centerY));
                }
            }

            
            if (MHalcon.FitCircle(rotationCalibImgPosList, out double centerX1, out double centerY1, out double radius1, out HObject ho_ContCircle))
            {
                centerPoint= new PointF((float)centerX1, (float)centerY1);
                if (rotationCalibImgPosList.Count > 3)
                {
                    firstPointOffset = new PointF((float)(centerX1 - rotationCalibImgPosList[0].X), (float)(centerY1 - rotationCalibImgPosList[0].Y));
                    this.Radius = radius1;
                    this.CenterX = centerX1;
                    this.CenterY = centerY1;
                }
            }
        }


        public virtual List<PointF> GenCalibPosList()
        {
            return CalibHelper.GenCalibPosList(XCenterPos, YCenterPos, XInterval.Value, YInterval.Value);
        }

        public virtual List<(PointF ruler, PointF pix)> GetRatationCenterFixData(List<(PointF ruler, PointF pix)> calibData)
        {
            PointF centerPoint = new PointF();
            PointF firstPointOffset = new PointF();
            this.CalibRotationCenter(12, 30, out centerPoint, out firstPointOffset);
            List<(PointF ruler, PointF pix)> calibDataList = new List<(PointF ruler, PointF pix)>();
            foreach (var item in calibData)
            {
                PointF pointFImg = new PointF(item.pix.X + firstPointOffset.X, item.pix.Y + firstPointOffset.Y);
                calibDataList.Add((item.ruler, pointFImg));
            }
            return calibDataList;
        }



        // 4. 采集标定数据
       private  List<(PointF ruler, PointF pix)> _nPointcalibData;

        // 5. 使用旋转中心修正标定数据
        private List<(PointF ruler, PointF pix)> _rotateFixedCalibDataList = new List<(PointF ruler, PointF pix)>();

        //最终标定数据
        private (List<PointF> rulerList, List<PointF> pixList) _calibTerminalData;
        public override void Calibration()
        {
            this.IsStop = false;
      
            List<PointF> calibPosList = new List<PointF>();
           
            //if (this.CameraExCalibType == ECameraExCalibType.XYCalib)
            //{    // 1. 初始化

            //    // 2. 移动到中心位置
            //    MoveToCenter();

               
            //}
            // 4. 采集N点标定数据
            this.GetNPointData();

            // 5. 使用旋转中心修正标定数据
            this.GetCalibRotationCenterData();

            RulerAndPixPoints = _rotateFixedCalibDataList;

            // 6. 计算结果
            CalibCaculate();
        }

        protected (List<PointF> rulerList, List<PointF> pixList) ConveterPoints(List<(PointF ruler, PointF pix)> values)
        {
            List<PointF> rulerList = new List<PointF>();
            List<PointF> pixList = new List<PointF>();

            foreach (var item in values)
            {
                rulerList.Add(item.ruler);
                pixList.Add(new PointF(item.pix.X, item.pix.Y));
            }

            return (rulerList, pixList);
        }

        public virtual (List<PointF> rulerList, List<PointF> pixList) CalibData(List<(PointF ruler, PointF pix)> values)
        {
            return ConveterPoints(values);
        }

        public virtual void CalibrationCalculate(List<PointF> rulerList, List<PointF> pixList)
        {
            this._calibBase.ImgWidth = (uint)((CameraParam)this.Camera.DeviceParam).ImgWidth;
            this._calibBase.ImgHeight = (uint)((CameraParam)this.Camera.DeviceParam).ImgHeigh; ;
            this._calibBase.VectorToHomMat2d(rulerList, pixList, true);
            this._calibBase.IsFixedCam = this.IsFixedCam;  
            this.Sx = this._calibBase.Sx;
            this.Sy = this._calibBase.Sy;
            this.Phi = this._calibBase.Phi;
            this.Tx = this._calibBase.Tx;
            this.Ty = this._calibBase.Ty;
            this.BaseX = this._calibBase.CalibBasePoint.X;
            this.BaseY = this._calibBase.CalibBasePoint.Y;
        }
        public void GetNPointData()
        {
            MoveTo(this.CalibPos);
            var calibPosList = CalibHelper.GenCalibPosList(XCenterPos, YCenterPos, XInterval.Value, YInterval.Value);
            _nPointcalibData = GetNPointCalibData(calibPosList);
            _rotateFixedCalibDataList = _nPointcalibData;
        }

        public void GetCalibRotationCenterData()
        {
            if (_nPointcalibData.Count == 0)
            {
                MessageBoxHelper.ShowMessage("没有9点标定数据，请先进行9点标定！");
                return;
            } 
                
            // 5. 使用旋转中心修正标定数据
            if (this.IsUseRotationCenterCalib)
            {
                _rotateFixedCalibDataList = GetRatationCenterFixData(_nPointcalibData);
            }
            else
            {
                _rotateFixedCalibDataList = _nPointcalibData;
            }
        }

        public void CalibCaculate()
        { 
            //最终标定数据
            _calibTerminalData = CalibData(_rotateFixedCalibDataList);

            // 6. 计算结果
            CalibrationCalculate(_calibTerminalData.rulerList, _calibTerminalData.pixList);
        }  


        public override void SaveCalibResult()
        {
            this._calibBase.CalibBasePoint.Z = this.ZAxisCalibPos.Value;
            this._calibBase.CalibBasePoint.R = this.RCenterPos;
            this._calibBase.Name = this.Name;
            this._calibBase.Save();
        }

        public override bool Load(string path, out IMachineCalib calib)
        {
            bool rtn = true;
            CameraExCalib calib1 = SerializeHelper.Load<IMachineCalib>(this.GetType(), path) as CameraExCalib;
            calib = calib1;
            //this.Initialize();
            return rtn;
        }

        public void VisionTest(HTuple window)
        {
            MImage image = this.Camera.GetOneImage();

            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                //MHalcon.IsSetLineThreshold = true;
                //MHalcon.LineThreshold = 50;
                //MHalcon.IsOnlyUseModel = true;
                if (image != null)
                    // 5. 处理图像，获取特征点
                    GetFeaturePoint(window, image, out double x, out double y, out double phi);
            }));

        }

        //public MImage GetOneImage()
        //{
        //    this.Camera.CameraStopGrab();
        //    this.Camera.SetTriggerMode(true);
        //    this.Camera.SetTrigerSoure(ECameraTriggerSource.Software);
        //    this.Camera.CameraStartGrab(false);

        //    this.Camera.ExTriggerSoftware();

        //    int count = 10;
        //    MImage image = null;
        //    this.Camera.ExTriggerSoftware();
        //    // 4. 获取相机图像
        //    while (true)
        //    {
        //        if (count == 0) break;
        //        Thread.Sleep(50);
        //        this.Camera.Snapshot(out image);
        //        count--;
        //        if (image != null)
        //        {
        //            break;
        //        }
        //    }

        //    return image;
        //}

        public virtual List<(PointF ruler, PointF pix)> GetNPointCalibData( List<PointF> pointFs)
        {
            var rtn = new List<(PointF ruler, PointF pix)>();
            PointF pointF = new PointF(0, 0);
            if (MotionCard == null || Camera == null)
                return rtn;
            this.Camera.CameraStopGrab();
            this.Camera.SetTriggerMode(true);
            this.Camera.SetTrigerSoure(ECameraTriggerSource.Software);
            this.Camera.CameraStartGrab(false);
            
            int count = 10;

            //MHalcon.PatStartAngle = -30;
            //MHalcon.PatAngleExtent = 60;

            foreach (var point in pointFs)
            {
                if (IsStop) return rtn;
                MImage image = null;
                // 2. 对每个标定点进行处理
                double x1 = point.X;
                double y1 = point.Y;
                // 3. 移动到标定点位置
                if(this.CameraExCalibType== ECameraExCalibType.XYCalib)
                {
                    MotionCard.Move(new List<AxisBase> { AxisX, AxisY },
                        new List<double> { x1, y1 }, Vel, _acc, EMoveMode.Abs);
                }else if(this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibX)
                {
                    MotionCard.Move(new List<AxisBase> { AxisX },
                        new List<double> { x1 }, Vel, _acc, EMoveMode.Abs);
                }
                else if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibY)
                {
                    MotionCard.Move(new List<AxisBase> { AxisY },
                        new List<double> { y1 }, Vel, _acc, EMoveMode.Abs);
                }

                Thread.Sleep(InPosWaitTime);
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> pos);

                if (pos.Count == 2)
                {
                    pointF.X = (float)pos[0];
                    pointF.Y = (float)pos[1];

                    this.Camera.ExTriggerSoftware();
                    // 4. 获取相机图像
                    while (true)
                    {
                        if (count == 0) break;
                        Thread.Sleep(50);
                        this.Camera.Snapshot(out image);
                        count--;
                        if (image != null)
                        {
                            break;
                        }
                    }

                    if (image != null)
                    { // 5. 处理图像，获取特征点
                        Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            GetFeaturePoint(HWindow, image, out double x, out double y, out double phi);
                            rtn.Add((pointF, new PointF((float)x, (float)y)));

                        }));
                    }
                }
            }

            this.Camera.CameraStopGrab();

            return rtn;
        }

        public void GetFeaturePoint(HTuple window, MImage image, out double centerX, out double centerY, out double phi)
        {
            centerX = 0;
            centerY = 0;
            phi = 0;
            string paramPath = AlgorParamFilePath; // 参数路径
            double x = 0, y = 0, phi1 = 0;
            int waitTime = 2000; // 等待时间


            AlgorParam.GetFeaturePoint(window, image.Bitmap.Bitmap2HObjectBpp8(), out x, out y, out phi1);

            centerX = x;
            centerY = y;
            phi = phi1;
        }

        //public void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        //{
        //    centerX = 0;
        //    centerY = 0;
        //    phi = 0;
        //    string paramPath = AlgorParamFilePath; // 参数路径
        //    double x = 0, y = 0, phi1 = 0;
        //    int waitTime = 2000; // 等待时间

        //    Task.Run(() =>
        //    {
        //        // MHalcon.IsSetLineThreshold = true;
        //        //MHalcon.LineThreshold = 50;
        //        AlgorParam.MHalcon.IsOnlyUseModel = true;
        //        AlgorParam.MHalcon.GetRectCenterByModelAndLine(window, image, paramPath, "",
        //       this.AlgorParam.IsDrawInspectRect.Value, this.AlgorParam.IsSetModel.Value, this.AlgorParam.IsDrawLineRoi.Value,
        //       true, (int)this.AlgorParam.LineNum.Value, this.AlgorParam.IsLineClose.Value, new List<int> { 0, 2 }, new List<bool> { false, true },
        //        out List<PointF> pointFs, out HTuple hv_LineList, out x, out y, out phi1);

        //    }).Wait(waitTime);

        //    centerX = x;
        //    centerY = y;
        //    phi = phi1;

        //    //var result = this.CameraExParamCalibView.Dispatcher.Invoke(new Func<(double x, double y, double r)>(() =>
        //    //{
        //    //    Task<(double, double, double)> task1 = Task.Run<(double x, double y, double r)>(() =>
        //    //    {
        //    //        MHalcon.GetRectCenterByModelAndLine(window, image.Bitmap.Bitmap2HObjectBpp8(), paramPath, "",
        //    //        this.AlgorParam.IsDrawInspectRect.Value, this.AlgorParam.IsSetModel.Value, this.AlgorParam.IsDrawLineRoi.Value,
        //    //        true, (int)this.AlgorParam.LineNum.Value, this.AlgorParam.IsLineClose.Value, new List<int> { 0, 2 }, out x, out y, out phi1);
        //    //        return (x, y, phi1);
        //    //    });

        //    //    task1.Wait(5000);
        //    //    return (task1.Result.Item1, task1.Result.Item2, task1.Result.Item3);
        //    //}));
        //    //centerX = result.x;
        //    //centerY = result.y;
        //    //phi = result.r;
        //}




        public override void Start()
        {
        }

        public override void Stop()
        {
            this.IsStop = true;
            this.MotionCard.Stop();
            this.Camera.CameraStopGrab();
        }

        public void Reset()
        {
            this.IsStop = false;
            this.MotionCard.Reset();
        }

     
        public void MoveToCalibZPos()
        {
            this.MoveTo(this.AxisZ, this.ZAxisCalibPos.Value);
        }

        public void MoveToSafeZPos()
        {
            this.MoveTo(this.AxisZ, this.ZAxisSafePos.Value);
        }
    }


    public enum ECameraExCalibType
    {
        SingleAxisCalibX, // 单轴标定
        SingleAxisCalibY,
        XYCalib, // XY平面标定
        XYCalibNotDirectlyGrabFeature, // XY平面标定
    }
    public class SettingsModel
    {
        [Category("数值设置")]
        [DisplayName("温度阈值")]
        public double Temperature { get; set; } = 25.5;

        [Category("数值设置")]
        [DisplayName("自定义")]
        [Editor(typeof(ProgressPropertyEditor), typeof(ProgressPropertyEditor))] 
        public int MaxConnections { get; set; } = 10;

        [Category("开关设置")]
        [DisplayName("启用功能")]
        public bool IsEnabled { 
            get;
            set; } = true;

        private string name = "TRddd";
        [Category("名称")]
        [DisplayName("名称")]
        public string Name {
            get { return name; }
            set { name = value; } }

        [Category("枚举设置")]
        [DisplayName("质量等级")]
        public QualityLevel Quality {
            get; 
            set; } = QualityLevel.High;
    }

    public enum QualityLevel { Low, Medium, High }

    public class ApplicationSettings
    {
        [Browsable(true)]
        [Category("基本设置")]
        [DisplayName("部门选择")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(DepartmentService),
                           SourceMethod = "GetAllDepartments",
                           DisplayMember = "DepartmentName",
                           ValueMember = "DepartmentId",
                           WindowTitle = "选择部门")]
        public int SelectedDepartmentId { get; set; }

        [Browsable(true)]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [Category("界面设置")]
        [DisplayName("主题颜色")]
        [SelectorDataSource("Red,Green,Blue,Black,White,Orange,Purple",
                            WindowTitle  = "选择颜色")]
        public string ThemeColor { get; set; } = "Blue";

        [Browsable(true)]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [Category("系统设置")]
        [DisplayName("语言设置")]
        [SelectorDataSource(ApiEndpoint = "https://api.example.com/languages",
                           DisplayMember = "LanguageName",
                           ValueMember = "LanguageCode")]
        public string LanguageCode { get; set; } = "zh-CN";

        [Category("权限设置")]
        [DisplayName("用户角色")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource("管理员,编辑者,查看者,审核员,投稿者", ButtonText = "选择角色")]
        public List<string> UserRoles { 
            get; 
            set; } = new List<string> { "查看者" };
    }

    public class DepartmentService
    {
        public static List<Department> GetAllDepartments()
        {
            return new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "技术部" },
            new Department { DepartmentId = 2, DepartmentName = "市场部" },
            new Department { DepartmentId = 3, DepartmentName = "人力资源部" }
        };
        }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
    }
}