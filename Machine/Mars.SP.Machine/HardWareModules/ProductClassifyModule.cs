/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  ProductClassifyModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/13 10:41:09
 * 更新时间 :  2025/8/13 10:41:09
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class ProductClassifyModule : HardwareModuleWithMulitAxisAndZ
    {
        public ProductClassifyModule()
        {
            //this.DemoUIBase = new ProductClassifyModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ProductClassifyModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public event Func<bool, int, bool> SuckEvent;
        public event Func<bool, int, bool> BlowEvent;

        public string AlgorParamPath
        {
            get
            {
                string path = Path.Combine(_moduleFilePath + "AlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string SortProductCameraAlgorParamPath
        {
            get
            {
                string path = Path.Combine(AlgorParamPath, "SortProduct");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string SortProductCameraAlgorParamModelPath
        {
            get
            {
                string path = Path.Combine(SortProductCameraAlgorParamPath, this.MHalcon.ModelFileName);
                return path;
            }
        }

        private HImage _currentImage;
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }
      

        public AlgorithmGetRectCenter SortProductCamAlgorParam { get; set; } = new AlgorithmGetRectCenter();

        public string SortProductCamConverterName = "SortProductDownCameraCalib";

        [XmlIgnore]
        public CoordConverterHalcon SortProductCamConverter;

        public AxisPosCollection GetNGProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "取NG产品位置", AxisNum = 3 };
        public AxisPosCollection PutNGProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "放NG产品位置", AxisNum = 3 };
        public AxisPosCollection GetOKProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "取OK产品位置", AxisNum = 3 };
        public AxisPosCollection PutOKProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "放OK产品位置", AxisNum = 3 };
        public AxisPosCollection TPProductPosyzr { get; set; } = new AxisPosCollection() { PosName = "拍产品位置", AxisNum = 3 };
        public AxisPosCollection ChangeOKTrayPosxy { get; set; } = new AxisPosCollection() { PosName = "OK产品换料位置", AxisNum = 3 };
        public AxisPosCollection ChangeNGTrayPosxy { get; set; } = new AxisPosCollection() { PosName = "NG产品换料位置", AxisNum = 3 };

        public ParamDataItenNum PutNGProductOffsetX { get; set; } = new ParamDataItenNum { Label = "放NG产品补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum PutNGProductOffsetY { get; set; } = new ParamDataItenNum { Label = "放NG产品补偿Y", DecimalPlaces = 3 };

        public ParamDataItenNum PutOKProductOffsetX { get; set; } = new ParamDataItenNum { Label = "放OK产品补偿X", DecimalPlaces = 3 };
        public ParamDataItenNum PutOKProductOffsetY { get; set; } = new ParamDataItenNum { Label = "放OK产品补偿Y", DecimalPlaces = 3 };

        public ParamDataItenNum PutOKProductZ { get; set; } = new ParamDataItenNum { Label = "放OK产品Z", DecimalPlaces = 3 };
        public ParamDataItenNum GetOKProductZ { get; set; } = new ParamDataItenNum { Label = "取OK产品Z", DecimalPlaces = 3 };
        public ParamDataItenNum PutNGProductZ { get; set; } = new ParamDataItenNum { Label = "放NG产品Z", DecimalPlaces = 3 };
        public ParamDataItenNum GetNGProductZ { get; set; } = new ParamDataItenNum { Label = "取NG产品Z", DecimalPlaces = 3 };

        public ParamDataItenNum SafeZ { get; set; } = new ParamDataItenNum { Label = "安全高度Z", DecimalPlaces = 3 };
        public ParamDataItemBool IsEnbleSaveImgSnap { get; set; } = new ParamDataItemBool { Label = "保存图片", Value = false };
        #region 硬件名称（按照名称索引硬件）

        [Persistence]
        public string AxisXName { get; set; } = "补料X轴";
        public string TransferCarrayAxisXName { get; set; } = "移载X2轴";
        [Persistence]
        public string AxisYName { get; set; } = "补料Y轴";
        [Persistence]
        public string AxisZName { get; set; } = "补料Z轴";
        [Persistence]
        public string AxisRName { get; set; } = "补料U轴";
        [Persistence]
        public string DownProductCameraName { get; set; } = "SortProductCamera";

        #endregion

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase TransferCarrayAxisX { get; set; }

        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
        [XmlIgnore]
        public AxisBase AxisR { get; set; }
        [XmlIgnore]
        public CameraBase DownProductCamera { get; set; }

        public CameraCommmonParam DownProductCameraParam { get; set; } = new CameraCommmonParam();
        [XmlIgnore]
        public ObservableCollection<CameraBase> CameraBaseList { get; set; } = new ObservableCollection<CameraBase>();

        private int _errExTimes = 3;

        [XmlIgnore]
        public bool IsDownProductCamAlgorExcuteSucceed = false;

        private PointXYR _putNGProductPointxyr = new PointXYR();
        private PointXYR _putOKProductPointxyr = new PointXYR();
        [XmlIgnore]
        public bool IsDemo = false;

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();
        [XmlIgnore]
        public HWindow HWindow;

        public ParamDataItemBool IsBlow { get; set; } = new ParamDataItemBool { Label = "是否破真空", Value = false };
        public ParamDataItenNum BlowTime { get; set; } = new ParamDataItenNum { Label = "破真空时间(ms)", Value = 50, DecimalPlaces = 0 };
        public ParamDataItemBool IsPasud { get; set; } = new ParamDataItemBool { Label = "是否暂停", Value = false };

        private void IniAxisPosCollectionList()
        {
            this.HardWaresAndParams.AxisPosCollections.Clear();
            this.HardWaresAndParams.AxisPosCollections.Add(GetNGProductPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(PutNGProductPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(GetOKProductPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(PutOKProductPosxyr);
        }

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);
            this.HardWaresAndParams.DevicesNameList.Add(DownProductCameraName);

            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TransferCarrayAxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisRName);

            IniAxisPosCollectionList();
            foreach (var item in this.HardWaresAndParams.AxisPosCollections)
            {
                item.AxisList = new ObservableCollection<AxisPos>() {
                    new AxisPos() { AxisName = "X", Pos = 0 },
                    new AxisPos() { AxisName = "Y", Pos = 0 },
                    new AxisPos() { AxisName = "R", Pos = 0 },
                    };
            }

            TPProductPosyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };


            ChangeOKTrayPosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            ChangeNGTrayPosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.HardWaresAndParams.AxisPosCollections.Add(TPProductPosyzr);

            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                IDevice cam0 = devices.FirstOrDefault(d => d.Name == DownProductCameraName);
                DownProductCamera = cam0 as CameraBase;

                CameraBaseList.Add(DownProductCamera);

                AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
                TransferCarrayAxisX = (AxisBase)MotionCard.GetAxis(TransferCarrayAxisXName);
                AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);
                AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);
                AxisR = (AxisBase)MotionCard.GetAxis(AxisRName);

                if (AxisX == null || AxisY == null || AxisZ == null || AxisR == null)
                    throw new Exception("One or more axes are not found in the motion card.");
                rtn = true;
            }
            else
            {
                rtn = false;
            }

            return rtn;
        }
        public override bool Initialize()
        {
            this.InitialParams();
            GetNGProductPosxyr.AxisList[0].Axis = this.TransferCarrayAxisX;
            GetNGProductPosxyr.AxisList[1].Axis = this.AxisY;
            GetNGProductPosxyr.AxisList[2].Axis = this.AxisR;

            PutNGProductPosxyr.AxisList[0].Axis = this.AxisX;
            PutNGProductPosxyr.AxisList[1].Axis = this.AxisY;
            PutNGProductPosxyr.AxisList[2].Axis = this.AxisR;

            GetOKProductPosxyr.AxisList[0].Axis = this.AxisX;
            GetOKProductPosxyr.AxisList[1].Axis = this.AxisY;
            GetOKProductPosxyr.AxisList[2].Axis = this.AxisR;

            PutOKProductPosxyr.AxisList[0].Axis = this.TransferCarrayAxisX;
            PutOKProductPosxyr.AxisList[1].Axis = this.AxisY;
            PutOKProductPosxyr.AxisList[2].Axis = this.AxisR;


            TPProductPosyzr.AxisList[0].Axis = this.AxisY;
            TPProductPosyzr.AxisList[1].Axis = this.AxisZ;
            TPProductPosyzr.AxisList[2].Axis = this.AxisR;

            

            this.IniAxisPosCollectionList();

            //ChangeOKTrayPosxy.AxisList = new ObservableCollection<AxisPos>() {
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //};

            //ChangeNGTrayPosxy.AxisList = new ObservableCollection<AxisPos>() {
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //};

            ChangeOKTrayPosxy.AxisList[0].Axis = this.AxisX;
            ChangeOKTrayPosxy.AxisList[1].Axis = this.AxisY;


            ChangeNGTrayPosxy.AxisList[0].Axis = this.AxisX;
            ChangeNGTrayPosxy.AxisList[1].Axis = this.AxisY;

            this.HardWaresAndParams.AxisPosCollections.Add(TPProductPosyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(ChangeOKTrayPosxy);
            this.HardWaresAndParams.AxisPosCollections.Add(ChangeNGTrayPosxy);

            this.HardWaresAndParams.DeviceComponents.Add(AxisX);
            this.HardWaresAndParams.DeviceComponents.Add(AxisY);
            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.HardWaresAndParams.DeviceComponents.Add(AxisR);
            this.HardWaresAndParams.DeviceComponents.Add(TransferCarrayAxisX);

            this.HardWaresAndParams.Params.Add(PutNGProductOffsetX);
            this.HardWaresAndParams.Params.Add(PutNGProductOffsetY);
            this.HardWaresAndParams.Params.Add(PutOKProductOffsetX);
            this.HardWaresAndParams.Params.Add(PutOKProductOffsetY);
            this.HardWaresAndParams.Params.Add(PutOKProductZ);
            this.HardWaresAndParams.Params.Add(GetOKProductZ);
            this.HardWaresAndParams.Params.Add(PutNGProductZ);
            this.HardWaresAndParams.Params.Add(GetNGProductZ);
            this.HardWaresAndParams.Params.Add(SafeZ);
            this.HardWaresAndParams.Params.Add(IsPasud);
            this.HardWaresAndParams.Params.Add(BlowTime);
            this.HardWaresAndParams.Params.Add(IsBlow);
            this.HardWaresAndParams.Params.Add(IsEnbleSaveImgSnap);

            base.Initialize();

            InitializeConverter();
            InitializeCamAlgor();

            //if (IsManual)
            {
                List<double> ngpos = this.PutNGProductPosxyr.GetPosXYZ();
                this._putNGProductPointxyr = new PointXYR(ngpos[0], ngpos[1], ngpos[2]);
                List<double> okpos = this.PutOKProductPosxyr.GetPosXYZ();
                this._putOKProductPointxyr = new PointXYR(okpos[0], okpos[1], okpos[2]);
            }
            return true;

        }

        private void InitializeConverter()
        {
            SortProductCamConverter = new CoordConverterHalcon();
            SortProductCamConverter.Initialize(SortProductCamConverterName);
        }

        private void InitializeCamAlgor()
        {
            SortProductCamAlgorParam.AlgorParamPath = SortProductCameraAlgorParamPath;
            SortProductCamAlgorParam.MHalcon = new MHalcon();
            SortProductCamAlgorParam.SelfConverterHalcon = SortProductCamConverter;
            SortProductCamAlgorParam.Initialize();
        }

        public bool GetAndPutNGProduct()
        {
            bool rtn = true;
            if (rtn) rtn &= this.GetNGProduct();
            if (rtn) rtn &= this.DownCamProductTPFilmAndCalculate(EProductType.NG);
            if (rtn) rtn &= this.PutNGProduct();
            return rtn;
        }

        public bool GetAndPutOKProduct()
        {
            bool rtn = true;
            if (rtn) rtn &= this.GetOKProduct();
            if (rtn) rtn &= this.DownCamProductTPFilmAndCalculate(EProductType.OK);
            if (rtn) rtn &= this.PutOKProduct();
            return rtn;
        }

        public bool GetNGProduct()
        {
            return GetOrPutProduct(GetNGProductPosxyr, GetNGProductZ.Value, Suck());
        }

        public bool PutNGProduct()
        {
            return GetOrPutProduct(PutNGProductPosxyr, PutNGProductZ.Value, Blow());
        }

        public bool GetOKProduct()
        {
            return GetOrPutProduct(GetOKProductPosxyr, GetOKProductZ.Value, Suck());
        }

        public bool PutOKProduct()
        {
            return GetOrPutProduct(PutOKProductPosxyr, PutOKProductZ.Value, Blow());
        }


        public bool IsSuckedOK = false;
        public bool IsSuckedNGContinue = false;
        private bool GetOrPutProduct(AxisPosCollection axisPosCollection, double zPos, Func<bool, int, bool> func)
        {
            IsSuckedOK = false;
            IsSuckedNGContinue = false;
            bool rtn = true;
            MoveTo(axisPosCollection);
            bool? isSuckOK = false;

            for (int i = 0; i < this._errExTimes; i++)
            {
                if (isSuckOK == true)
                {
                    IsSuckedOK = true;
                    return true;
                }

                if (!rtn) return rtn;
                if (rtn) rtn &= MoveTo(AxisZ, zPos);
                Thread.Sleep(InPosWaitTime);
                isSuckOK = func?.Invoke(this.IsBlow.Value, (int)this.BlowTime.Value);
                if (rtn) rtn &= MoveTo(AxisZ, this.TPProductPosyzr.AxisList[1].Pos);
                //MoveTo(this.TPProductPosyzr);
            }

            if (!rtn || (isSuckOK != true))
            {
                if (!this.Parent.ShowYesNoMessageBox("吸嘴吸料异常，请检查吸嘴及真空是否异常！,如果有产品请取出后，点击“是”将继续，点击“否”将退出运行。"))
                {
                    this.Parent.AddWarning("人员主动点击“否”退出，运行停止！");
                    throw new Exception("分选站吸嘴吸料异常！退出运行。");
                }
                else
                {
                    IsSuckedNGContinue = true;
                }
            }

            return rtn && (isSuckOK == true);
        }

        private Func<bool, int, bool> Blow()
        {
            if (this.IsPasud.Value) this.Parent.ShowWarnMessageBox($"{this.DisplayName}，放料手动暂停!");
            return this.BlowEvent;
        }

        private Func<bool, int, bool> Suck()
        {
            return this.SuckEvent;
        }

        public bool ClassifyCamTPAndCalculate()
        {
            return true;
        }
        PointXYR _classifyCamAlgorResult;
        PointXYR _productpointXYR;
        PointXYR _tpPos;
        public bool DownCamProductTPFilmAndCalculate(EProductType eProductType)
        {
            MoveTo(this.TPProductPosyzr);
            HTuple deg = new HTuple();
            PointF pointOffset = new PointF();
            int count = 0;
            int num = SortProductCamAlgorParam.IsManualAction ? 1 : this._errExTimes;
            for (int i = 0; i < num; i++)
            {
                DownProductCamSnapAndCalculate(out _productpointXYR);

                this.Parent.AddInfo($"拍产品计算结果：{IsDownProductCamAlgorExcuteSucceed}");
                if (IsDownProductCamAlgorExcuteSucceed)
                {
                    HOperatorSet.TupleRad(0, out HTuple rad);
                    if (Math.Abs(_productpointXYR.R) > Math.PI)
                        _productpointXYR.R = _productpointXYR.R - 2 * Math.PI;
                    double phi = rad - _productpointXYR.R;
                    pointOffset = MHalcon.GetRotatePointByOnePoint(new PointF((float)_tpPos.X, (float)_tpPos.Y),
                         new PointF((float)_productpointXYR.X, (float)_productpointXYR.Y), -phi);
                    HOperatorSet.TupleDeg(-phi, out deg);
                    rad.Dispose();
                    count = i;
                    break;
                }
                else
                {
                    count++;
                }
            }

            if (count >= this._errExTimes)
            {
                if (!this.Parent.ShowYesNoMessageBox("下定位相机相机拍照失败，相机是否异常！是否继续！"))
                {
                    return false;
                }
                else
                {
                    deg = -_productpointXYR.R;
                }
            }


            if (IsDemo)
            {
                if (eProductType == EProductType.OK)
                {
                    double okProductX = this._putOKProductPointxyr.X - pointOffset.X + PutOKProductOffsetX.Value;
                    double okProductY = this._putOKProductPointxyr.Y + pointOffset.Y + PutOKProductOffsetY.Value;
                    this.PutOKProductPosxyr.SetXYZ(okProductX, okProductY, deg);
                }
                else if (eProductType == EProductType.NG)
                {
                    double ngProductX = this._putNGProductPointxyr.X - pointOffset.X + PutNGProductOffsetX.Value;
                    double ngProductY = this._putNGProductPointxyr.Y + pointOffset.Y + PutNGProductOffsetY.Value;
                    this.PutNGProductPosxyr.SetXYZ(ngProductX, ngProductY, deg);
                }
            }
            else
            {
                if (eProductType == EProductType.OK)
                {
                    double okProductX = this.PutOKProductPosxyr.GetPos(0) - pointOffset.X + PutOKProductOffsetX.Value;
                    double okProductY = this.PutOKProductPosxyr.GetPos(1) + pointOffset.Y + PutOKProductOffsetY.Value;
                    this.PutOKProductPosxyr.SetXYZ(okProductX, okProductY, deg);
                }
                else if (eProductType == EProductType.NG)
                {
                    double ngProductX = this.PutNGProductPosxyr.GetPos(0) - pointOffset.X + PutNGProductOffsetX.Value;
                    double ngProductY = this.PutNGProductPosxyr.GetPos(1) + pointOffset.Y + PutNGProductOffsetY.Value;
                    this.PutNGProductPosxyr.SetXYZ(ngProductX, ngProductY, deg);
                }
            }

            deg.Dispose();
            return true;
        }

        private void DownProductCamSnapAndCalculate(out PointXYR productpointXYR)
        {
            productpointXYR = new PointXYR();
            Thread.Sleep(InPosWaitTime);
            MImage downProductImage = DownProductCamera.GetOneImage();
            if (downProductImage != null)
            {
                //拍照位置、飞拍时为锁存位置
                _tpPos = GetCurrentPosXYR();

                double centerX, centerY, phi;
                DownProductCamCalculate(downProductImage, _tpPos, out centerX, out centerY, out phi);
                this._classifyCamAlgorResult = new PointXYR(centerX, centerY, phi);
                productpointXYR = new PointXYR(centerX, centerY, phi);
            }
            else
            {
                this.Parent.AddWarning($"分选定位下相机取图失败！");
            }
        }


        private void DownProductCamCalculate(MImage upFilmImage, PointXYR tpPos, out double centerX, out double centerY, out double phi)
        {
            if (this.IsEnbleSaveImgSnap?.Value == true) SaveImgAsyn(upFilmImage, "classifyFilm" + DateTime.Now.ToString("MM_dd_HH_mm_ss"));
            SortProductCamAlgorParam.CurrentTpPos = new PointF((float)tpPos.X, (float)tpPos.Y);
            SortProductCamAlgorParam.IsConverter.Value = true;
            SortProductCamAlgorParam.IsFushionConverter.Value = false;
            SortProductCamAlgorParam.LineForwardDirectionAngleList = new List<bool> { true, false };
            SortProductCamAlgorParam.MHalcon.IsOnlyUseModel = true;
            centerX = 0;
            centerY = 0;
            phi = 0;
            double centerX1 = 0;
            double centerY1 = 0;
            double phi1 = 0;

            this.IsDownProductCamAlgorExcuteSucceed = true;

            Application.Current.Dispatcher.Invoke(() =>
            {
                SortProductCamAlgorParam.GetFeaturePoint(HWindow, upFilmImage.Bitmap.Bitmap2HObjectBpp8(),
                out centerX1, out centerY1, out phi1);
            });

            if (centerX1 == 0 && centerY1 == 0 && phi1 == 0)
            {
                this.IsDownProductCamAlgorExcuteSucceed = false;
                return;
            }
            else
            {
                centerX = centerX1;
                centerY = centerY1;
                phi = phi1;
            }
        }

        public bool MoveToSafeZ()
        {
            return this.MoveTo(AxisZ, this.SafeZ.Value);
        }

        public void MoveToGetOKZ()
        {
            this.MoveTo(AxisZ, this.GetOKProductZ.Value);
        }

        public void MoveToGetNGZ()
        {
            this.MoveTo(AxisZ, this.GetNGProductZ.Value);
        }

        public void MoveToPutOKZ()
        {
            this.MoveTo(AxisZ, this.PutOKProductZ.Value);
        }

        public void MoveToPutNGZ()
        {
            this.MoveTo(AxisZ, this.PutNGProductZ.Value);
        }

        public bool MoveToChangeOKTrayPos()
        {
            this.MoveToSafeZ();
            return this.MoveTo(this.ChangeOKTrayPosxy);
        }

        public bool MoveToChangeNGTrayPos()
        {
            this.MoveToSafeZ();
            return this.MoveTo(this.ChangeNGTrayPosxy);
        }

        public void GetCurrentImage()
        {
            try
            {
                if (this.DownProductCamera != null)
                    this.CurrentImage = new HImage(this.DownProductCamera.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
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

        public bool SetHardWareParam()
        {
            return this.DownProductCameraParam.SetCommonParamToCamera(DownProductCamera);
        }

        public bool SetAlgorParam()
        {
            bool rtn = true;
            this.SortProductCamAlgorParam.SetHalconAlgorParam();
            return rtn;
        }
    }


    public enum EProductType
    {
        NG,
        OK
    }

}

