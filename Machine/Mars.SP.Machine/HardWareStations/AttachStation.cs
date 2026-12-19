/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AttachStation
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/18 15:51:34
 * 更新时间 :  2025/7/18 15:51:34
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Microsoft.Xaml.Behaviors.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;
using System.Windows.Threading;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class AttachStation : HardwareStationBase
    {
        public AttachStation()
        {
            //this.DemoUIBase = new AttachStationDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new AttachStationDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        private MUserControl mUserControl;
        [XmlIgnore]
        public MUserControl MUserControl
        {
            get { return mUserControl; }
            set { UpdateProperty(ref mUserControl, value); }
        }

        private IModule _module;
        [XmlIgnore]
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
        }

        [XmlIgnore]
        public HWindow HWindow;
        private AttachModule _attachModule = new AttachModule();
        [XmlIgnore]
        public AttachModule AttachModule
        {
            get => _attachModule;
            set => UpdateProperty(ref this._attachModule, value);
        }
        public string AttachModuleName { get; set; }

        private SuckerMultiBlowChanelModule _suckerMultiBlowChanelModule = new SuckerMultiBlowChanelModule();
        [XmlIgnore]
        public SuckerMultiBlowChanelModule SuckerMultiBlowChanelModule
        {
            get => this._suckerMultiBlowChanelModule;
            set => UpdateProperty(ref this._suckerMultiBlowChanelModule, value);
        }
        public string SuckerMultiBlowChanelModuleName { get; set; }

        private FeederModule _feederModule = new FeederModule();
        [XmlIgnore]
        public FeederModule FeederModule
        {
            get => this._feederModule;
            set => UpdateProperty(ref this._feederModule, value);
        }

        public string FeederModuleName { get; set; }
        private TrayMoveModule _trayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule TrayMoveModule
        {
            get => this._trayModule;
            set => UpdateProperty(ref this._trayModule, value);
        }

        public string PointMeasureLaserModuleName { get; set; }
        private PointMeasureLaserModule _pointMeasureLaserModule = new PointMeasureLaserModule();
        [XmlIgnore]
        public PointMeasureLaserModule PointMeasureLaserModule
        {
            get => this._pointMeasureLaserModule;
            set => UpdateProperty(ref this._pointMeasureLaserModule, value);
        }

        private TransferTrayModule _takeTrayTransferTrayModule = new TransferTrayModule();
        public TransferTrayModule TakeTrayTransferTrayModule
        {
            get => this._takeTrayTransferTrayModule;
            set => UpdateProperty(ref this._takeTrayTransferTrayModule, value);
        }
        private string TakeTrayTransferTrayModuleName = "AttachStationTakeTrayTransferTrayModule";

        private TransferTrayModule _putTrayTransferTrayModule = new TransferTrayModule();
        public TransferTrayModule PutTrayTransferTrayModule
        {
            get => this._putTrayTransferTrayModule;
            set => UpdateProperty(ref this._putTrayTransferTrayModule, value);
        }
        private string PutTrayTransferTrayModuleName = "AttachStationPutTrayTransferTrayModule";

        private MachineParamModule _machineParamModule => ModuleManager.Instance.MachineParam;

        public ParamDataItenNum FilmFeederIndexX { get; set; } = new ParamDataItenNum() { Label = "膜供料器X索引", DecimalPlaces = 0, Min = 1 };
        private int _filmFeederIndexX => (int)FilmFeederIndexX.Value - 1;
        public ParamDataItenNum FilmFeederIndexY { get; set; } = new ParamDataItenNum() { Label = "膜供料器Y索引", DecimalPlaces = 0, Min = 1 };
        private int _filmFeederIndexY => (int)FilmFeederIndexY.Value - 1;
        public ParamDataItenNum ProductFeederIndexX { get; set; } = new ParamDataItenNum() { Label = "产品供料器X索引", DecimalPlaces = 0, Min = 1 };

        private int _productFeederIndexX => (int)ProductFeederIndexX.Value - 1;
        public ParamDataItenNum ProductFeederIndexY { get; set; } = new ParamDataItenNum() { Label = "产品供料器Y索引", DecimalPlaces = 0, Min = 1 };
        private int _productFeederIndexY => (int)ProductFeederIndexY.Value - 1;
        public string TrayMoveModuleName { get; set; }

        [XmlIgnore]
        public TrayModule _filmTrayModule;
        [XmlIgnore]
        public TrayModule _productTrayModule;
        private string productTrayModuleName = "ProductTray";
        private string filmTrayModuleName = "FilmTray";

        public ParamDataItemBool IsOpenAttachFilm { get; set; } = new ParamDataItemBool() { Label = "开启贴膜" };

        [XmlIgnore]
        public TimeSpan AttachAllTime { get; set; }= new TimeSpan();
        public override bool Create()
        {
            AttachModuleCreate();
            SuckerModuleCreate();
            FeederModuleCreate();
            TrayModuleCreate();
            PointMeasureLaserModuleCreate();
            TransferTrayModuleCreate();
            foreach (var module in Modules)
            {
                module.Save();
            }

            base.Create();
            return true;
        }


        private void AttachModuleCreate()
        {
            AttachModule.Parent = this;
            AttachModule.Name = "AttachModule";
            this.AttachModuleName = "AttachModule";
            AttachModule.DisplayName = "贴附模块";
            AttachModule.UpFilmCamConverterName = "FilmUpCameraCalib";
            AttachModule.DownFilmCamConverterName = "FilmDownCameraCalib";
            AttachModule.UpProductCamConverterName = "ProductUpCameraCalib";
            AttachModule.DownFilm2UpFilmConverterName = "FilmDownCamera2FilmUpCameraCalib";
            AttachModule.DownFilm2UpProductConverterName = "FilmDownCamera2ProductUpCameraCalib";
            AttachModule.SuckerCenterPosUpFilmConverterName = "AttachSuckerCalib_FilmUpCameraCalib";
            AttachModule.SuckerCenterPosUpProductConverterName = "AttachSuckerCalib_ProductUpCameraCalib";
            AttachModule.MotionCardName = "MotionCard0";
            AttachModule.AxisXName = "贴膜X轴";
            AttachModule.AxisYName = "贴膜Y轴";
            AttachModule.AxisZName = "贴膜Z轴";
            AttachModule.AxisRName = "贴膜U轴";
            AttachModule.UpFilmCameraName = "FilmUpCamera";
            AttachModule.DownFilmCameraName = "FilmDownCamera";
            AttachModule.UpProductCameraName = "ProductUpCamera";
            AttachModule.Create();
            this.ModulesName.Add(AttachModule.Name);
            this.Modules.Add(AttachModule);
        }

        private void SuckerModuleCreate()
        {
            SuckerMultiBlowChanelModule.Parent = this;
            SuckerMultiBlowChanelModule.Name = "FilmSucker";
            this.SuckerMultiBlowChanelModuleName = "FilmSucker";
            SuckerMultiBlowChanelModule.DisplayName = "真空模块";
            SuckerMultiBlowChanelModule.SuckOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空控制0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制2",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= true}
            };

            SuckerMultiBlowChanelModule.StopSuckOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空控制0",State= false},
                new IONameAndState(){  Name="贴膜吸头真空控制1",State= false},
                new IONameAndState(){  Name="贴膜吸头真空控制2",State= false},
                new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= false},
                new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= false},
                new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= false}
            };
            SuckerMultiBlowChanelModule.StopSuckOutputStatesList = new List<List<IONameAndState>>()
            {
                new List<IONameAndState>()
                {
                      new IONameAndState(){  Name="贴膜吸头真空控制0",State= false},
                      new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= false},
                },
                new List<IONameAndState>()
                {
                      new IONameAndState(){  Name="贴膜吸头真空控制1",State= false},
                      new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= false},
                },
                new List<IONameAndState>()
                {
                    new IONameAndState(){  Name="贴膜吸头真空控制2",State= false},
                    new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= false},
                },
            };

            SuckerMultiBlowChanelModule.SuckInputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空检测0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空检测1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空检测2",State= true}
            };

            SuckerMultiBlowChanelModule.BlowOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头破真空控制0",State= true},
                new IONameAndState(){  Name="贴膜吸头破真空控制1",State= true},
                new IONameAndState(){  Name="贴膜吸头破真空控制2",State= true},
            };

            SuckerMultiBlowChanelModule.BlowInputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空检测0",State= false},
                new IONameAndState(){  Name="贴膜吸头真空检测1",State= false},
                new IONameAndState(){  Name="贴膜吸头真空检测2",State= false}
            };

            SuckerMultiBlowChanelModule.AnalogIONameAndStates = new List<AnalogIONameAndState>()
            {
                new AnalogIONameAndState{Name="贴膜吸头流量设定0",State=5},
                new AnalogIONameAndState{Name="贴膜吸头流量设定1",State=5},
                new AnalogIONameAndState{Name="贴膜吸头流量设定2",State=5},
            };
            SuckerMultiBlowChanelModule.ChanelNum.Value = 3;
            SuckerMultiBlowChanelModule.Create();
            this.ModulesName.Add(SuckerMultiBlowChanelModule.Name);
            this.Modules.Add(SuckerMultiBlowChanelModule);
        }

        private void FeederModuleCreate()
        {
            this.FeederModule.Parent = this;
            this.FeederModule.Name = "AttachFilmFeeder";
            this.FeederModuleName = "AttachFilmFeeder";
            this.FeederModule.DisplayName = "供料器模块";
            this.FeederModule.TrayMoveModule.Name = "FilmFeederTray";
            this.FeederModule.TrayMoveModule.MotionCardName = "MotionCard0";
            this.FeederModule.TrayMoveModule.AxisXName = "贴膜X轴";
            this.FeederModule.TrayMoveModule.AxisYName = "贴膜Y轴";
            this.FeederModule.TrayMoveModule.TrayPointType = TrayPointType.XY;

            this.FeederModule.SetOutPutGetInputModule.OutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴膜通知供料器供料", State = true } };
            this.FeederModule.SetOutPutGetInputModule.InputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴膜供料器出料完成", State = true } };
            this.FeederModule.Create();
            this.ModulesName.Add(FeederModule.Name);
            this.Modules.Add(FeederModule);
        }

        private void PointMeasureLaserModuleCreate()
        {
            this.PointMeasureLaserModule.Parent = this;
            this.PointMeasureLaserModule.Name = "PointMeasureLaserModule";
            this.PointMeasureLaserModuleName = "PointMeasureLaserModule";
            this.PointMeasureLaserModule.DisplayName = "点测量激光模块";
            this.PointMeasureLaserModule.LaserName = "PointMeasureLaser";
            this.PointMeasureLaserModule.TrayMoveModule.Name = "AttachProductLaserFeeder";
            this.PointMeasureLaserModule.TrayMoveModule.DisplayName = "产品供料模块Laser";
            this.PointMeasureLaserModule.TrayMoveModule.MotionCardName = "MotionCard0";
            this.PointMeasureLaserModule.TrayMoveModule.AxisXName = "移载X2轴";
            this.PointMeasureLaserModule.TrayMoveModule.AxisYName = "贴膜Y轴";
            this.PointMeasureLaserModule.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.PointMeasureLaserModule.Create();
            this.ModulesName.Add(PointMeasureLaserModule.Name);
            this.Modules.Add(PointMeasureLaserModule);
        }

        private void TrayModuleCreate()
        {
            this.TrayMoveModule.Parent = this;
            this.TrayMoveModule.Name = "AttachProductFeeder";
            this.TrayMoveModuleName = "AttachProductFeeder";
            this.TrayMoveModule.DisplayName = "产品供料模块";
            this.TrayMoveModule.MotionCardName = "MotionCard0";
            this.TrayMoveModule.AxisXName = "移载X2轴";
            this.TrayMoveModule.AxisYName = "贴膜Y轴";
            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.CarryModule.TrayPutOKStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "流转2料盘放好检测1", State = false } ,
                new IONameAndState() { Name = "流转2料盘放好检测2", State = false } ,
            };
            this.TrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "流转2料盘检测传感器", State = true }
            };
            this.TrayMoveModule.Create();
            this.ModulesName.Add(TrayMoveModule.Name);
            this.Modules.Add(TrayMoveModule);
        }

        private void TransferTrayModuleCreate()
        {
            this.TakeTrayTransferTrayModule.Parent = this;
            this.TakeTrayTransferTrayModule.Name = this.TakeTrayTransferTrayModuleName;
            this.TakeTrayTransferTrayModule.DisplayName = "接料移栽";

            this.TakeTrayTransferTrayModule.MotionCardName = "MotionCard0";
            this.TakeTrayTransferTrayModule.AxisXName = "移载X2轴";
            this.TakeTrayTransferTrayModule.AxisZName = "移载升降1轴";
            this.TakeTrayTransferTrayModule.HaveTrayStates = new List<IONameAndState>() {
                new IONameAndState(){ Name= "流转1换料盘检测传感器",State=true }};
            this.TakeTrayTransferTrayModule.Create();
            this.ModulesName.Add(TakeTrayTransferTrayModule.Name);
            this.Modules.Add(TakeTrayTransferTrayModule);


            this.PutTrayTransferTrayModule.Parent = this;
            this.PutTrayTransferTrayModule.Name = this.PutTrayTransferTrayModuleName;
            this.PutTrayTransferTrayModule.DisplayName = "放料移栽";

            this.PutTrayTransferTrayModule.MotionCardName = "MotionCard0";
            this.PutTrayTransferTrayModule.AxisXName = "移载X2轴";
            this.PutTrayTransferTrayModule.AxisZName = "移载升降2轴";
            this.PutTrayTransferTrayModule.HaveTrayStates = new List<IONameAndState>() {
                new IONameAndState(){ Name= "流转2换料盘检测传感器",State=true }};
            this.PutTrayTransferTrayModule.Create();
            this.ModulesName.Add(PutTrayTransferTrayModule.Name);
            this.Modules.Add(PutTrayTransferTrayModule);
        }


        public override bool PreDoAction()
        {
            bool rtn = true;
            rtn &= this._attachModule.SetHardWareParam();
            rtn &= this._pointMeasureLaserModule.SetHardWareParam();
            rtn &= this._suckerMultiBlowChanelModule.SetHardWareParam();

            rtn &= this._attachModule.SetAlgorParam();

            return rtn;
        }

        //int productIndex = 0;
        int _filmIndex = 0;
        bool _isFlySnap = false;
        bool _isFirstTimeRun = true;
        double _flyVel = 1350;
        double _halfFlyVel = 700;
        private Stopwatch _stopWatch = new Stopwatch();

        public void DoActionBase()
        {
            base.DoActionOld();
        }
        public override void DoAction(bool isContinual = false)
        {
            if (this.StateType == Core.StateType.Running) return;
            base.DoActionOld();
            this._trayModule.ErrorInfo = string.Empty;
            this._attachModule.ErrorInfo = string.Empty;
            this._feederModule.ErrorInfo = string.Empty;

            bool rtn = true;
            //filmIndex = 0;
            //productIndex = 0;
            this.AttachModule.ClearAttachProsessData();
            List<Product> filmproduct = this._feederModule.TrayMoveModule.GetProducts(true);

            RefershPointMeasureLaserTrayPoints();
            //List<PointF> laserMeaserPos = this._pointMeasureLaserModule.TrayMoveModule.GetProductPointFs();

            bool isSuckedFilm = false;
            bool isFeeded = false;
            bool isMoveToByCol = false;

            bool isWhileLog = false;
            int filmIndex1 = 0;
            try
            {
                this.AttachModule.GetLaserMeasureEvent -= AttachModule_LaserMeasureEvent;
                this.AttachModule.GetLaserMeasureEvent += AttachModule_LaserMeasureEvent;

                this.IsBusy = true;
                this.IsGetProductCompleted = false;
                if (rtn && this.IsAutoRun.Value)
                {
                    if (rtn) rtn &= this._attachModule.MoveToSafeZ();
                    if (rtn) rtn &= this._takeTrayTransferTrayModule.MoveWaittCarrayPosX();
                } 

                if (rtn) this.IsBusy = false;
                bool attachCarryIsHaveTray = false;
                bool isTakeTransferTrayHaveTray = false;
                if (rtn) rtn &= this.TrayMoveModule.CarryModule.HaveTray(out attachCarryIsHaveTray);
                if (rtn) rtn &= this.TakeTrayTransferTrayModule.IsHaveTray(out isTakeTransferTrayHaveTray);

                var noAttachProductList = CurrentTray?.Products.ToList().FindAll(p => !p.IsAttached && p.IsFrontCheckOK && p.IsHaveProduct && !p.IsException);

                if (noAttachProductList != null && noAttachProductList.Count > 0)
                {
                    if (!attachCarryIsHaveTray)
                    {
                        if (!this.ShowYesNoMessageBox("系统检测未贴完产品已被取走,是否放回产品继续？", () =>
                         this.TrayMoveModule.CarryModule.HaveTray(out attachCarryIsHaveTray) && attachCarryIsHaveTray))
                        {
                            this.CurrentTray = null;
                            rtn = false;
                            return;
                        }
                    }
                }
                else
                {
                    if ((!attachCarryIsHaveTray) && rtn)
                    {
                        if (this.IsAutoRun.Value)
                        {
                            isWhileLog = true;
                            while (true)
                            {
                                if (isWhileLog)
                                {
                                    this.AddInfo("等待上一站给料...");
                                    isWhileLog = false;
                                }

                                if (this.TrayQueue.Count > 0)
                                {
                                    this.IsGettingProduct = true;
                                    this.CurrentTray = this.TrayQueue.Dequeue();
                                    if (this.CurrentTray != null)
                                    {
                                        //this.TrayMoveModule.Tray = this.CurrentTray;
                                        this.AttachModule.SaveImgFolderName = this.CurrentTray.CreateTimeStr;
                                        this.TrayMoveModule.RefershTrayMovePostion(this.CurrentTray);
                                        break;
                                    }
                                }

                                if (this.StateType == Core.StateType.Stoped) return;

                                Thread.Sleep(200);
                            }
                        }
                    }

                    if (this.StateType == Core.StateType.Stoped) return;

                    noAttachProductList = this.CurrentTray?.Products?.ToList().FindAll(p => !p.IsAttached && p.IsFrontCheckOK && !p.IsException);
                    if (noAttachProductList != null)
                    {
                        this.AddInfo($"待贴料（预检OK且未贴膜产品）个数:{noAttachProductList.Count}");
                    }
                }

                if (this.CurrentTray == null || this.CurrentTray.Products?.Count == 0)
                {
                    this.ShowErrMessageBox("当前Tray为空！");
                    rtn = false;
                    return;
                }



                if (rtn && !attachCarryIsHaveTray)
                {
                    //isWhileLog = true;
                    //while (!isTakeTransferTrayHaveTray)
                    //{
                    //    if (isWhileLog)
                    //    {
                    //        this.AddInfo("等待上一站给料...");
                    //        isWhileLog = false;
                    //    }

                    //    Thread.Sleep(200);
                    //    if (rtn) rtn &= this.TakeTrayTransferTrayModule.IsHaveTray(out isTakeTransferTrayHaveTray);
                    //    if (this.StateType == Core.StateType.Stoped) return;
                    //}

                    if (!isTakeTransferTrayHaveTray)
                    {
                        if (!this.ShowYesNoMessageBox("系统检测移载料盘被拿走,是否放回产品继续？", () =>
                        this.TakeTrayTransferTrayModule.IsHaveTray(out isTakeTransferTrayHaveTray) && isTakeTransferTrayHaveTray))
                        {
                            rtn = false;
                            return;
                        }
                    }


                    if (this.IsAutoRun.Value)
                    {
                        isWhileLog = true;
                        while (this.PrevSataion.IsBusy)
                        {
                            if (isWhileLog)
                            {
                                this.AddInfo($"上一站（{this.PrevSataion.DisplayName}）工作中，等待上一站结束...");
                                isWhileLog = false;
                            }

                            Thread.Sleep(200);
                            if (this.StateType == Core.StateType.Stoped) return;
                        }
                    }

                    this.IsBusy = true;
                    _stopWatch.Restart();


                    if (rtn) rtn &= this.TakeTrayTransferTrayModule.GetTray();

                    //取完tray到第一个贴装移栽X2位置
                    if (noAttachProductList.Count > 0)
                    {
                        if (rtn) rtn &= this._trayModule.MoveToByColPos(noAttachProductList[0].MovePostion.X);
                    }

                    GetProccessTime("上料耗时：");

                    this.IsGettingProduct = false;
                    if (rtn) rtn &= this.TrayMoveModule.CarryModule.HaveTray(out attachCarryIsHaveTray);
                    if (rtn) this.IsGetProductCompleted = true;
                    bool isPutOK = false;
                    if (rtn && attachCarryIsHaveTray)
                    {
                        if (!this.ShowYesNoMessageBox("贴膜站料盘未放好，请人工确认！",
                           () => this.TrayMoveModule.CarryModule.IsTrayPutOK(out isPutOK) && isPutOK))
                        {
                            rtn = false;
                            return;
                        }
                    }
                    else
                    {
                        throw new Exception($"{this.Name}获取Tray失败");
                    }


                }

                this.IsBusy = true;

                GetProccessTime("判断料盘放好耗时：");

                #region  贴膜

                if (rtn && this.IsOpenAttachFilm.Value)
                {
                    //开始贴膜
                    this.AddInfo($"贴膜开始...");
                    for (int i = 0; i < noAttachProductList.Count; i++)
                    {
                        if (this.StateType == Core.StateType.Stoped) return;
                        rtn = true;
                        Product product = noAttachProductList[i];
                        this._attachModule.CurrentProduct = product;
                        this.AddInfo($"贴第{i + 1}个产品，行：{product.RowIndex}，列：{product.ColIndex}");
                        PointF productpoint = noAttachProductList[i].MovePostion;

                        if (this._suckerMultiBlowChanelModule.IsSucked(out bool isSucked) && isSucked)
                        {
                            this._suckerMultiBlowChanelModule.Suck();
                            isSuckedFilm = true;
                        }

                        int tpFilmCount = 0;

                        if (!isSuckedFilm)
                        {
                            tpFilmCount = 0;

                            for (; _filmIndex < filmproduct.Count;)
                            {
                                rtn = true;
                                this._attachModule.IsManualJump = false;
                                //4次未拍到膜认为膜料用完
                                if (tpFilmCount >= 4)
                                {
                                    if (this.ShowYesNoMessageBox("请检膜供料器是否有料！如用完请更换后手动出料后继续。",
                                         () => (this._feederModule.IsHaveProduct(out bool isHaveFilm) && isHaveFilm),
                                         (string s) => { this.MoveToDownCamTPPos(); })) 
                                    {
                                        _filmIndex = 0;
                                    }
                                    else
                                    {
                                        this.AddWarning("人员主动点击“否”退出，运行停止！");
                                        rtn = false;
                                        return;
                                    }

                                }

                                //if (filmIndex == 0 && isFeeded)
                                //{
                                //    isFeeded = false;
                                //    if (!this._feederModule.CheckFeeded())
                                //    {
                                //        this.ShowErrMessageBox(this._feederModule.ErrorInfo);
                                //        return;
                                //    }

                                //    this.AddInfo($"出膜成功！");
                                //}

                                int count = 3;
                                while (_filmIndex == 0 && isFeeded)
                                {
                                    isFeeded = false;
                                    if (this._feederModule.CheckFeeded())
                                    {
                                        this.AddInfo($"出膜成功！");
                                        break;
                                    }

                                    if (count <= 0) { break; }
                                    if (this.StateType == Core.StateType.Stoped) return;

                                    count--;
                                }


                                if (count <= 0)
                                {
                                    this.ShowErrMessageBox(this._feederModule.ErrorInfo);
                                    rtn = false;
                                    return;
                                }


                                PointF point = filmproduct[_filmIndex].MovePostion;
                                filmIndex1 = _filmIndex;
                                this.AddInfo($"设置膜{_filmIndex + 1}位置！");
                                this._attachModule.UpTPFilmPosxyz.SetXY(point.X, point.Y);

                                if (this.StateType == Core.StateType.Stoped) return;
                                //if (rtn) rtn &= this._attachModule.FilmTpAndSuck();
                                string suckFilmFailMsg = "吸嘴吸膜失败！1、请人工确认供料器出料平台上，膜料是否异常！" +
                                                "取走膜料后，点击“是”将继续，点击“否”将退出运行。2、检查吸嘴及真空是否异常！处理完成后，点击“是”将继续，点击“否”将退出运行";
                                this._attachModule.IsFilmSuckSucceed = false;
                                this._attachModule.IsUpFilmCamAlgorExcuteSucceed = false;


                                if (this._isFirstTimeRun)
                                {
                                    if (this._attachModule.IsEnbleFlySnap.Value)
                                    {
                                        this._isFirstTimeRun = false;
                                        this._isFlySnap = true;
                                        this._flyVel = this._attachModule.VelParam.Value;
                                        this._halfFlyVel = this._attachModule.VelParam.Value / 3.0;
                                        SetDisenbleFlySnap();
                                    }
                                    else
                                        this._isFlySnap = false;
                                }


                                if (this._attachModule.IsEnbleFlySnap.Value)
                                {
                                    rtn = this._attachModule.PrepareFlySnap();
                                    this.AddInfo($"{rtn}飞拍拍膜前检查结果");
                                    /*if (rtn)*/
                                    rtn &= this._attachModule.FilmTpAndSuckByFlySnap();
                                    this.AddInfo($"{rtn}飞拍拍膜结果：{this._attachModule.IsUpFilmCamAlgorExcuteSucceed}，吸膜结果：{this._attachModule.IsFilmSuckSucceed}");
                                 
                                    if (this._attachModule.IsUpFilmCamAlgorExcuteSucceed && this._attachModule.IsFilmSuckSucceed)
                                    {
                                    }
                                    else
                                    {
                                        SetDisenbleFlySnap();
                                    }

                                    if (rtn && this._attachModule.IsUpFilmCamAlgorExcuteSucceed)
                                    {
                                        if (!this._attachModule.IsFilmSuckSucceed)
                                        {
                                            if (this.StateType == Core.StateType.Stoped) return;
                                            this.MoveToDownCamTPPos();
                                            if (!this.ShowYesNoMessageBox(suckFilmFailMsg))
                                            {
                                                this.AddWarning("人员主动点击“否”退出，运行停止！");
                                                rtn = false;
                                                return;
                                            }
                                        }
                                    }

                                }
                                else
                                {

                                    /*if (rtn) */
                                    rtn &= this._attachModule.UpCameraTPFilmAndCalculate();

                                    this.AddInfo($"{rtn}拍膜结果：{this._attachModule.IsUpFilmCamAlgorExcuteSucceed}，吸膜结果：{this._attachModule.IsFilmSuckSucceed}");
                                    if (rtn && this._attachModule.IsUpFilmCamAlgorExcuteSucceed)
                                    {

                                        if (rtn) rtn &= this._attachModule.SuckFilmAction();
                                        this.AddInfo($"{rtn}吸膜结果：{rtn}");
                                        if (!rtn)
                                        {
                                            if (this.StateType == Core.StateType.Stoped) return;
                                            this.MoveToDownCamTPPos();
                                            if (!this.ShowYesNoMessageBox(suckFilmFailMsg))
                                            {
                                                this.AddWarning("人员主动点击“否”退出，运行停止！");
                                                rtn = false;
                                                return;
                                            }
                                        }
                                    }
                                }

                                if (this.StateType == Core.StateType.Stoped) return;

                                //if (!this._attachModule.IsUpFilmCamAlgorExcuteSucceed)
                                //    this.AddWarning("上视觉拍膜失败！");

                                //if (!rtn)
                                //{
                                //    this._attachModule.ErrorInfo = "膜吸取失败！";
                                //    this.AddError(this._feederModule.ErrorInfo);
                                //    // this.StateType = Core.StateType.Error;
                                //    // MessageBoxHelper.ShowMessage("拍膜/吸膜执行失败!");
                                //    // return;
                                //}

                                if (_filmIndex == filmproduct.Count - 1)
                                {
                                    _filmIndex = 0;
                                    isFeeded = true;
                                    Task.Run(() =>
                                    {
                                        this._feederModule.Feed();
                                    });
                                }
                                else
                                    _filmIndex++;


                                if (this._isFlySnap && this._attachModule.IsUpFilmCamAlgorExcuteSucceed && this._attachModule.IsFilmSuckSucceed)
                                {
                                    SetEnbleFlySnap();
                                }
                                else
                                {
                                    SetDisenbleFlySnap();
                                }

                                if (rtn && AttachModule.IsUpFilmCamAlgorExcuteSucceed && this._attachModule.IsFilmSuckSucceed)
                                {
                                    this.AddInfo("上相机拍膜结果OK");
                                    isSuckedFilm = true;
                                    tpFilmCount = 0;
                                    break;
                                }
                                else
                                {
                                    this.AddInfo("上相机拍膜结果NG,拍下一个！");

                                    tpFilmCount++;
                                    if (this._feederModule.IsHaveFilm(out bool ishaveFilm))
                                    {
                                        if (ishaveFilm)
                                        {
                                            if (tpFilmCount > 2)
                                            {
                                                this.MoveToDownCamTPPos();
                                                if (!this.ShowYesNoMessageBox("请人工确认供料器料膜是否异常！取走膜料后，点击“是”将继续，点击“否”将退出运行。"))
                                                {
                                                    this.AddWarning("人员主动点击“否”退出，运行停止！");
                                                    rtn = false;
                                                    return;
                                                }
                                                else
                                                {
                                                    _filmIndex = 0;
                                                }
                                            }
                                        }

                                    }

                                    //continue;
                                }
                            }
                        }

                        this.AddInfo($"设置上相机拍膜位置Y{productpoint.Y}");
                        this.AttachModule.UpTPProductPosxyz.SetY(productpoint.Y);

                        if (!this.SetPointLaserMeasurePoint(product.RowIndex, product.ColIndex))
                        {
                            rtn = false;
                            return;
                        }


                        //if (productIndex == 0)
                        //{

                        //    if (rtn) rtn &= this._trayModule.MoveToByColPos(productpoint.X);
                        //    Debug.WriteLine($"{rtn}MoveToByColPos: {productpoint.X} {productpoint.Y} {productIndex}");
                        //}
                        //else
                        {
                            if (isMoveToByCol)
                            {
                                isMoveToByCol = false;
                                if (!this._trayModule.ChechColMoveSuccess())
                                {
                                    rtn = false;
                                    this.ShowErrMessageBox(this._trayModule.ErrorInfo);
                                    return;
                                }
                            }
                            else
                            {
                                rtn &= this._trayModule.AxisX.GetEncRule(out double rule);
                                Debug.WriteLine($"{rtn}AxisX.GetEncRule");
                                if (Math.Abs(productpoint.X - rule) > 0.1)
                                {
                                    rtn &= this._trayModule.MoveToByColPos(productpoint.X);
                                    this.AddInfo($"{rtn}列方向超差，移动X轴!");
                                    Debug.WriteLine($"{rtn}MoveToByColPos: {productpoint.X} {productpoint.Y} ");
                                }
                            }
                        }

                        this._attachModule.IsManualJump = false;
                        if (this.AttachModule.IsEnbleFlySnap.Value)
                        {
                            this.AddInfo($"开启飞拍！");

                            rtn = this._attachModule.PrepareFlySnap();
                            rtn &= this.AttachModule.FilmTpAndAttachToProduct(filmIndex1);

                            if (!AttachModule.IsLaserMeaserExcuteSucceed && !AttachModule.IsUpProductCamAlgorExcuteSucceed)
                            {
                                LaserMeasureErrorHandle(product);
                            }
                            else if (!AttachModule.IsDownFilmCamAlgorExcuteSucceed)
                            {
                                //if (!DownFilmCamHandleError(ref isSuckedFilm, product))
                                //    return;
                                this.AddWarning($"下相机拍膜异常！跳过产品，行：{product.RowIndex}，列：{product.ColIndex}");
                                isSuckedFilm = false;
                                product.IsException = true;
                                this._machineParamModule.NGYields.Value++;
                                this._machineParamModule.ExceptYields.Value++;
                            }
                            else if (!AttachModule.IsUpProductCamAlgorExcuteSucceed)
                            {
                                this.AddWarning($"上相机拍产品异常！跳过产品，行：{product.RowIndex}，列：{product.ColIndex}");
                                product.IsException = true;
                                this._machineParamModule.NGYields.Value++;
                                this._machineParamModule.ExceptYields.Value++;
                                //if (!UpProductCamErrorHandle(product))
                                //    return;
                            }


                            //this._attachModule.ErrorInfo = "贴附执行失败！";
                            //this.StateType = Core.StateType.Error;
                            //this.ShowErrMessageBox(this._attachModule.ErrorInfo);
                            //return;

                            if (this.StateType == Core.StateType.Stoped) return;
                            this.AddInfo($"下相机拍膜结果：{AttachModule.IsDownFilmCamAlgorExcuteSucceed}，" +
                                $"上相机拍产品结果{AttachModule.IsUpProductCamAlgorExcuteSucceed}");
                            if (AttachModule.IsAttachedSucceed && rtn)
                            {
                                product.IsAttached = true;
                                isSuckedFilm = false;
                                this._machineParamModule.AttachYields.Value++;
                            }


                            if (this._isFlySnap && this._attachModule.IsDownFilmCamAlgorExcuteSucceed && this._attachModule.IsUpProductCamAlgorExcuteSucceed
                               /*&& this._attachModule.IsLaserMeaserExcuteSucceed*/ && AttachModule.IsAttachedSucceed)
                            {
                                //this._attachModule.IsEnbleFlySnap.Value = true;
                            }
                            else
                            {
                                SetDisenbleFlySnap();
                            }
                        }

                        if (!this._attachModule.IsEnbleFlySnap.Value || (this._isFlySnap && !this._attachModule.IsEnbleFlySnap.Value))
                        {
                            if (this.StateType == Core.StateType.Stoped) return;
                            this.AttachModule.DownCameraTPAndCalculate();

                            if (this.StateType == Core.StateType.Stoped) return;
                            this.AddInfo($"下相机拍膜结果：{AttachModule.IsDownFilmCamAlgorExcuteSucceed}");
                            if (AttachModule.IsDownFilmCamAlgorExcuteSucceed)
                            {
                            }
                            else
                            {
                                this.MoveToDownCamTPPos();
                                if (!DownFilmCamHandleError(ref isSuckedFilm, product))
                                {
                                    rtn = false;
                                    return;
                                }
                            }

                            if (isSuckedFilm)
                            {
                                bool isLaserMeasureOK = false;
                                if (this.AttachModule.IsEnbleMeasureHeight.Value)
                                {
                                    isLaserMeasureOK = this.AttachModule.MoveAndMesureProductHeight();
                                }

                                if (isLaserMeasureOK)
                                {
                                    if (this.StateType == Core.StateType.Stoped) return;
                                    this.AttachModule.UpCameraTPProduterAndCalculate();

                                    this.AddInfo($"上相机拍产品结果：{AttachModule.IsUpProductCamAlgorExcuteSucceed}");
                                    if (AttachModule.IsUpProductCamAlgorExcuteSucceed)
                                    {
                                        this.AttachModule.AttachFilm();
                                        product.IsAttached = true;
                                        product.IsException = false;
                                        product.IsHaveProduct = true;
                                        isSuckedFilm = false;
                                        this._machineParamModule.AttachYields.Value++;
                                        if (this._isFlySnap)
                                        {
                                            SetEnbleFlySnap();
                                        }
                                    }
                                    else
                                    {
                                        this.MoveToDownCamTPPos();
                                        if (!UpProductCamErrorHandle(product))
                                        {
                                            rtn = false;
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    this.MoveToDownCamTPPos();
                                    LaserMeasureErrorHandle(product);
                                }
                            }

                            if (this._attachModule.IsManualJump && this._isFlySnap && isSuckedFilm)
                            {
                                SetEnbleFlySnap();
                            }
                        }

                        if ((i + 1) < noAttachProductList.Count)
                        {
                            if (product.ColIndex != noAttachProductList[i + 1].ColIndex)
                            {

                                Task task = new Task((obj) =>
                                {
                                    try
                                    {
                                        isMoveToByCol = true;

                                        if ((int)(obj) < noAttachProductList.Count)
                                        {
                                            this.AddInfo($"异步移动Y轴...");
                                            this._trayModule.MoveToByColPos(noAttachProductList[(int)obj].MovePostion.X);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        this.AddError(ex.Message);
                                    }
                                }, i + 1);
                                task.Start();
                            }
                        }
                    }
                }


                this.AttachAllTime = GetProccessTime("贴膜耗时：");
                double attachCount = (double)(this.CurrentTray?.Products?.ToList().FindAll(p => p.IsAttached).Count);
                this._machineParamModule.AttachFilmAverageTime.Value = this.AttachAllTime.TotalSeconds / attachCount;

                if (this._attachModule.IsEnbleFlySnap.Value)
                {
                    this._attachModule.EndFlySnap();
                    //每盘产品第一个进行定拍
                    this._isFirstTimeRun = true;
                }

                if (rtn) rtn &= MoveToDownCamTPPos();
                if (this.IsAutoRun.Value) if (rtn) rtn &= this._putTrayTransferTrayModule.MoveTo(this._putTrayTransferTrayModule.WaittCarrayPosX);

                GetProccessTime("移动到下料等待位置耗时：");
                #endregion

                if (rtn && !this.IsOpenAttachFilm.Value)
                {
                    foreach (var item in noAttachProductList)
                    {
                        if (item.IsFrontCheckOK) item.IsAttached = true;
                    }
                }

                var noAttachProductList1 = noAttachProductList.FindAll(p => !p.IsAttached && !p.IsException);
                if (rtn && (noAttachProductList1 == null || noAttachProductList1.Count == 0))
                {
                    this.AddInfo($"贴膜完成，准备下料！");
                    bool isHavetray = false;
                    bool isWhileLog1 = true;
                    bool isWhileLog2 = true;
                    bool isWhileLog3 = true;

                    if (rtn) rtn &= this._putTrayTransferTrayModule.IsHaveTray(out isHavetray);
                    if (rtn && isHavetray)
                    {
                        while (true && rtn)
                        {
                            Thread.Sleep(200);
                            if (isWhileLog1)
                            {
                                this.AddInfo($"{rtn}, 移栽有料！");
                                isWhileLog1 = false;
                            }

                            Thread.Sleep(200);
                            if (rtn) rtn &= this._putTrayTransferTrayModule.IsHaveTray(out isHavetray);
                            if (rtn && !isHavetray)
                            {
                                if (isWhileLog2)
                                {
                                    this.AddInfo($"{rtn}, 移栽无料！");
                                    isWhileLog2 = false;
                                }

                                if (this.IsAutoRun.Value)
                                {

                                    while (this.NextSataion.IsBusy)
                                    {
                                        if (isWhileLog3)
                                        {
                                            this.AddInfo($"{rtn} 下站({this.NextSataion.DisplayName})忙等待！");
                                            isWhileLog3 = false;
                                        }

                                        Thread.Sleep(200);
                                        if (this.StateType == Core.StateType.Stoped) return;
                                    }
                                }

                                if (this.StateType == Core.StateType.Stoped) return;
                                //hrj0821等待下一个工站取料完成
                                break;
                            }
                        }
                    }


                    if (rtn && !isHavetray)
                    {
                        if (this.IsAutoRun.Value)
                        {
                            this.AddInfo($"{rtn}, 移栽无料,准备下料！");
                            isWhileLog = true;
                            while (this.NextSataion.IsBusy)
                            {
                                if (isWhileLog)
                                {
                                    this.AddInfo($"{rtn},下站({this.NextSataion.DisplayName})忙等待,等待中...");
                                    isWhileLog = false;
                                }

                                Thread.Sleep(200);
                                if (this.StateType == Core.StateType.Stoped) return;
                            }

                            if (rtn) rtn &= this._putTrayTransferTrayModule.MoveWaittCarrayPosX();
                            this.IsBusy = false;
                            this.IsPuttingProduct = true;
                            if (rtn) rtn &= this._putTrayTransferTrayModule.PutTray();
                            GetProccessTime("放料完成耗时：");
                            this._stopWatch.Stop();

                            this.IsPutProductCompleted = true;
                            this.IsPuttingProduct = false;

                            if (rtn)
                            {
                                this.NextSataion.TrayQueue.Enqueue(this.CurrentTray);
                                this.CurrentTray = null;
                            }
                        }
                    }
                }
                else
                {
                    string str = $"{rtn}{this.DisplayName}还有{noAttachProductList1.Count}未贴膜!";
                    throw new Exception(str);
                }

                if (rtn && isContinual) this.DoAction(isContinual);


            }
            catch (Exception ex)
            {
                this.StateType = Core.StateType.Error;
                this.IsBusy = true;

                this.AddError($"{ex.Message}", LogType.Exception);
                //MessageBoxHelper.ShowMessage(ex.Message + this._trayModule.ErrorInfo + this._attachModule.ErrorInfo + _feederModule.ErrorInfo);
                throw ex;
            }
            finally
            {
                if (rtn && this.IsStateNormal)
                {
                    this.IsBusy = false;
                    this.StateType = Core.StateType.Completed;
                }
                else
                {
                    this.IsBusy = true;
                }

                if (!rtn) this.Stop();

                this.AddInfo($"执行结束:状态{this.StateType.ToString()}");
                this._attachModule.SaveAttachProsessData();

                this.AttachModule.GetLaserMeasureEvent -= AttachModule_LaserMeasureEvent;

                this._stopWatch.Stop();
            }

        }

        private bool MoveToDownCamTPPos()
        {
            this.AttachModule.MoveToSafeZ();
            return this.AttachModule.MoveTo(this.AttachModule.DownTPFilmPosxyzr);
        }

        private void SetEnbleFlySnap()
        {
            this._attachModule.IsEnbleFlySnap.Value = true;
            this._attachModule.VelParam.Value = this._flyVel;
            this._attachModule.PrepareFlySnap();
        }

        private void SetDisenbleFlySnap()
        {
            this._attachModule.IsEnbleFlySnap.Value = false;
            this._attachModule.VelParam.Value = this._halfFlyVel;
            this._attachModule.EndFlySnap();
        }

        private TimeSpan GetProccessTime(string message)
        {
            _stopWatch.Stop();
            string str = $"{message}{this._stopWatch.Elapsed}";
            Debug.Write(str);
            TimeSpan timeSpan = this._stopWatch.Elapsed;
            this.AddInfo(str, LogType.MotionTime);
            _stopWatch.Restart();
          
            return timeSpan;
        }

        private void LaserMeasureErrorHandle(Product product)
        {
            if (this.StateType == Core.StateType.Stoped) return;
            product.IsHaveProduct = false;
            product.IsException = true;
            this._machineParamModule.NGYields.Value++;
            this._machineParamModule.ExceptYields.Value++;
            this.AddWarning($"激光测距失败,跳过产品，行：{product.RowIndex}，列：{product.ColIndex}");
        }


        private bool DownFilmCamHandleError(ref bool isSuckedFilm, Product product)
        {
            bool rtn = false;
            if (this.StateType == Core.StateType.Stoped) return false;
            if (this.ShowYesNoMessageBox("下相机膜定位失败，请检查吸嘴是否异常，请将吸头上的膜取走，处理完成后，" +
                "点击“是”将再次吸膜，点击“否”将停止运行！"))
            {
                this._attachModule.IsManualJump = true;
                isSuckedFilm = false;
                product.IsException = true;
                this._machineParamModule.NGYields.Value++;
                this._machineParamModule.ExceptYields.Value++;
                this.AddWarning($"下相机拍膜异常！跳过产品，行：{product.RowIndex}，列：{product.ColIndex}");
                rtn = true;
            
            }
            else
            {
                this.AddWarning("人员主动点击“否”退出，运行停止！");
                rtn = false;
            }

            return rtn;
        }

        private bool UpProductCamErrorHandle(Product product)
        {
            bool rtn = false;
            if (this.StateType == Core.StateType.Stoped) return false;
            if (this.ShowYesNoMessageBox($"上相机拍产品异常！点击“是”则跳过该产品，点击“否”则退出运行！"))
            {
                this._attachModule.IsManualJump = true;
                this.AddWarning($"上相机拍产品异常！跳过产品，行：{product.RowIndex}，列：{product.ColIndex}");
                product.IsException = true;
                this._machineParamModule.NGYields.Value++;
                this._machineParamModule.ExceptYields.Value++;
                rtn = true;
            }
            else
            {
                this.AddWarning("人员主动点击“否”退出，运行停止！");
                rtn = false;
            }

            return rtn;
        }

        private bool SetPointLaserMeasurePoint(int rowIndex, int colIndex)
        {
            bool rtn = false;
            if (this._pointMeasureLaserModule.TrayMoveModule.ProductsMovePointF.GetLength(0) >= rowIndex &&
               this._pointMeasureLaserModule.TrayMoveModule.ProductsMovePointF.GetLength(1) >= colIndex)
            {
                var productLLaser = this._pointMeasureLaserModule.TrayMoveModule.ProductsMovePointF[rowIndex, colIndex];
                if (productLLaser != null)
                {
                    this.AddInfo($"获取激光点位，行：{rowIndex}，列：{colIndex},Y位置:{productLLaser.Y}");
                     this._attachModule.LaserMeasurePosxy.SetY(productLLaser.Y);
                    rtn = true;
                }
                else
                {
                    this.ShowErrMessageBox("获取激光测高位置失败!");
                    rtn = false;
                }
            }
            else
            {
                this.ShowErrMessageBox("激光测高位置索引超限!");
                rtn = false;
            }

            return rtn;
        }

        private void RefershPointMeasureLaserTrayPoints()
        {
            //bool isChangeRowAndCol = this._pointMeasureLaserModule.TrayMoveModule.Tray.IsApartRowAndCol.Value ?
            //    ((this._pointMeasureLaserModule.TrayMoveModule.Tray.StartCol.Value != this._productTrayModule.Tray.StartCol.Value) ||
            //    (this._pointMeasureLaserModule.TrayMoveModule.Tray.EndCol.Value != this._productTrayModule.Tray.EndCol.Value) ||
            //    (this._pointMeasureLaserModule.TrayMoveModule.Tray.StartRow.Value != this._productTrayModule.Tray.StartRow.Value) ||
            //    (this._pointMeasureLaserModule.TrayMoveModule.Tray.EndRow.Value != this._productTrayModule.Tray.EndRow.Value)) : 
            //    (this._pointMeasureLaserModule.TrayMoveModule.Tray.XNumb != this._productTrayModule.Tray.XNumb || this._pointMeasureLaserModule.TrayMoveModule.Tray.YNumb != this._productTrayModule.Tray.YNumb);
            //if (isChangeRowAndCol)
            {
                this._pointMeasureLaserModule.TrayMoveModule.Tray = this._productTrayModule.Tray.Clone();
            }

            List<Product> laserMeaserProduct = this._pointMeasureLaserModule.TrayMoveModule.GetProducts(true);
        }

        public override bool IniHardware()
        {
            this.AttachModule = this.Modules.FirstOrDefault(m => m.Name == this.AttachModuleName) as AttachModule;
            this.FeederModule = this.Modules.FirstOrDefault(m => m.Name == this.FeederModuleName) as FeederModule;
            this.TrayMoveModule = this.Modules.FirstOrDefault(m => m.Name == this.TrayMoveModuleName) as TrayMoveModule;
            this.SuckerMultiBlowChanelModule = this.Modules.FirstOrDefault(m => m.Name == this.SuckerMultiBlowChanelModuleName) as SuckerMultiBlowChanelModule;
            this.PointMeasureLaserModule = this.Modules.FirstOrDefault(m => m.Name == this.PointMeasureLaserModuleName) as PointMeasureLaserModule;
            this.TakeTrayTransferTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.TakeTrayTransferTrayModuleName) as TransferTrayModule;
            this.PutTrayTransferTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.PutTrayTransferTrayModuleName) as TransferTrayModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            this._productTrayModule = ModuleManager.Instance.GetModuleByName(productTrayModuleName) as TrayModule;
            this._filmTrayModule = ModuleManager.Instance.GetModuleByName(filmTrayModuleName) as TrayModule;
            this._feederModule.TrayMoveModule.Tray = this._filmTrayModule.Tray;
            this._trayModule.Tray = this._productTrayModule.Tray;
            this._pointMeasureLaserModule.TrayMoveModule.Tray = this._productTrayModule.Tray.Clone();

            _attachModule.Initialize();
            _suckerMultiBlowChanelModule.Initialize();
            _feederModule.Initialize();
            _trayModule.Initialize();
            _pointMeasureLaserModule.Initialize();
            _takeTrayTransferTrayModule.Initialize();
            _putTrayTransferTrayModule.Initialize();

            this.HardWaresAndParams.Params.Add(FilmFeederIndexX);
            this.HardWaresAndParams.Params.Add(FilmFeederIndexY);
            this.HardWaresAndParams.Params.Add(ProductFeederIndexX);
            this.HardWaresAndParams.Params.Add(ProductFeederIndexY);

            this.AttachModule.SuckEvent += AttachModule_SuckEvent;
            this.AttachModule.BlowEvent += AttachModule_BlowEvent;
            this.AttachModule.BeforBlowEvent += AttachModule_BeforBlowEvent;
            this.AttachModule.AfterCloseBlowEvent += AttachModule_AfterCloseBlowEvent;
            //this.AttachModule.GetLaserMeasureEvent += AttachModule_LaserMeasureEvent;
            this.AttachModule.ClearLaserDataEvent += AttachModule_ClearLaserDataEvent;

            //foreach (var item in HardWaresAndParams.DeviceComponents)
            //{
            //    if (item is IAxis axis)
            //    {
            //        axis.ServoOn(true);
            //    }
            //}

            //Thread.Sleep(200);
            //this.AttachModule.MoveToSafeZ();
            //Thread.Sleep(200);
            //this.AttachModule.AxisY.Home();
            //Thread.Sleep(100);
            //this.AttachModule.AxisR.Home();
            //Thread.Sleep(100);
            //this.TrayMoveModule.AxisX.Home();
            //this.AttachModule.MoveTo(this.AttachModule.AxisY, -200);
            this._suckerMultiBlowChanelModule.SetBlowFlowAnalogValue();
            IDigitOutput a = DevicesManager.Instance.GetDeviceComponentbyName("产品相机控制环形光源") as IDigitOutput;
            a.SetOutput(true);

            //this.AttachModule.HWindow = this.HWindow;
            base.Initialize();
            return true;
        }

        private bool AttachModule_AfterCloseBlowEvent()
        {
            return this.SuckerMultiBlowChanelModule.BlowChannel(new List<int>() { 0, 1, 2 }, false);
        }

        private bool AttachModule_BeforBlowEvent()
        {
            return this.SuckerMultiBlowChanelModule.BlowChannel(new List<int>() { 1 }, true);
        }

        private bool AttachModule_BlowEvent()
        {
            if (this.AttachModule.IsBeforeBlow.Value)
            {
                return this.SuckerMultiBlowChanelModule.BlowChannel(new List<int>() { 0, 2 }, true);
            }
            else
            {
                //this.SuckerMultiBlowChanelModule.StopSuck();
                return this.SuckerMultiBlowChanelModule.Blow(true, true);
            }
        }


        private void AttachModule_ClearLaserDataEvent()
        {
            this._pointMeasureLaserModule.ClearExTriggerMeasureData();
        }

        private double AttachModule_LaserMeasureEvent()
        {
            double value = 0;
            if (this._attachModule.IsEnbleFlySnap.Value)
            {
                this._pointMeasureLaserModule.GetExTriggerMeasureData(out value);
            }
            else
            {
                this._pointMeasureLaserModule.GetContinuousTriggerMeasureData(out value);
            }

            return value;
        }


        private bool AttachModule_SuckEvent()
        {
            this.SuckerMultiBlowChanelModule.Blow(false, false);
            return this.SuckerMultiBlowChanelModule.Suck();
        }

        public void SuckFilm()
        {
            List<double> xy = this.FeederModule.GetPos((int)FilmFeederIndexX.Value, (int)FilmFeederIndexY.Value);
            if (xy.Count == 2)
            {
                this.AttachModule.UpTPFilmPosxyz.SetXY(xy[0], xy[1]);

                this.AttachModule.FilmTpAndSuck();
            }

        }

        public void Attach()
        {
            this.AttachModule.GetLaserMeasureEvent -= AttachModule_LaserMeasureEvent;
            this.AttachModule.GetLaserMeasureEvent += AttachModule_LaserMeasureEvent;
            List<double> xy = this.TrayMoveModule.GetPos((int)ProductFeederIndexX.Value, (int)ProductFeederIndexY.Value);
            if (xy.Count == 2)
            {
                this.RefershPointMeasureLaserTrayPoints();
                this.SetPointLaserMeasurePoint((int)ProductFeederIndexY.Value, (int)ProductFeederIndexX.Value);
                this._trayModule.MoveToByCol((int)ProductFeederIndexX.Value);
                this.AttachModule.UpTPProductPosxyz.SetY(xy[1]);
                this.AttachModule.FilmTpAndAttachToProduct();
            }
            this.AttachModule.GetLaserMeasureEvent -= AttachModule_LaserMeasureEvent;
        }

        public void MoveWaittCarrayPosX()
        {
            var state = this._trayModule.StateType;
            this._trayModule.StateType = Core.StateType.Normal;
            this._trayModule.GetProducts();
            this._trayModule.MoveToByCol(1);
            this._trayModule.StateType = state;
        }

        public override void Stop()
        {
            base.Stop();
            this._isFirstTimeRun = true;
            this._filmIndex = 0;
            if (this._isFlySnap)
            {
                this._attachModule.IsEnbleFlySnap.Value = true;
                this._attachModule.VelParam.Value = this._flyVel;
                this._attachModule.EndFlySnap();
            }
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Attach);
        }

        public override string AddWarning(string warning)
        {
           return AddWarning(warning, LogType.Attach);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Attach, logType);
        }
    }

}