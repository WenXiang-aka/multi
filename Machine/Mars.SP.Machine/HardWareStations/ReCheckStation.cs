/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  ReCheckStation
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:25:21
 * 更新时间 :  2025/8/12 19:25:21
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using MaterialDesignThemes.Wpf.Converters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class ReCheckStation : HardwareStationBase
    {
        public ReCheckStation()
        {
            //this.DemoUIBase = new ReCheckStationDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ReCheckStationDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public HWindow HWindow;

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


        public string VisionCheckModuleName { get; set; } = "RecheckVisionCheck";
        private VisionCheckModule _visonCheckModule = new VisionCheckModule();
        [XmlIgnore]
        public VisionCheckModule VisionCheckModule
        {
            get => this._visonCheckModule;
            set => UpdateProperty(ref this._visonCheckModule, value);
        }
       
    

        public string ProductClassifyModuleName = "ProductClassifyModule";
        private ProductClassifyModule _productClassifyModule= new ProductClassifyModule();

        [XmlIgnore]
        public ProductClassifyModule ProductClassifyModule
        { 
            get => this._productClassifyModule;
            set=> UpdateProperty(ref this._productClassifyModule, value);
        }

        public string NGTrayMoveModuleName = "NGTrayMoveModule";
        private TrayMoveModule _ngtrayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule NGTrayMoveModule
        {
            get => this._ngtrayModule;
            set=> UpdateProperty(ref this._ngtrayModule, value);
        }

        public string OKTrayMoveModuleName = "OKTrayMoveModule";
        private TrayMoveModule _oktrayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule OKTrayMoveModule
        {
            get => this._oktrayModule;
            set => UpdateProperty(ref this._oktrayModule, value);
        }

        public string RecheckTrayMoveModuleName = "RecheckTrayMoveModule";
        private TrayMoveModule _rechecktrayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule RecheckTrayMoveModule
        {
            get => this._rechecktrayModule;
            set => UpdateProperty(ref this._rechecktrayModule, value);
        }

        private MachineInitializationModule _machineInitializationModule => ModuleManager.Instance.MachineInitialization;
        private TcpClientHelper _tcpClientHelper => _machineInitializationModule.TcpClientHelper;


        private TransferTrayModule _transferTrayModule = new TransferTrayModule();
        [XmlIgnore]
        public TransferTrayModule TransferTrayModule
        {
            get => this._transferTrayModule;
            set => UpdateProperty(ref this._transferTrayModule, value);
        }
        private string TransferTrayModuleName = "RecheckTransferTray";

        private SuckerModule _suckerModule = new SuckerModule();
        [XmlIgnore]
        public SuckerModule SuckerModule
        {
            get => _suckerModule;
            set => UpdateProperty(ref this._suckerModule, value);
        }
        public string SuckerModuleName = "RecheckSucker";

        private ProductSupplyControlModule _productSupplyControlModule = new ProductSupplyControlModule();
        [XmlIgnore]
        public ProductSupplyControlModule  ProductSupplyControlModule
        {
            get => _productSupplyControlModule;
            set => UpdateProperty(ref this._productSupplyControlModule, value);
        }
        public string ProductSupplyControlModuleName = "ProductSupplyControlModule";


        private CarryTrayModule _carryTrayModule = new CarryTrayModule();
        public string CarryTrayModuleName { get; set; } = "StackCarryTray";

        [XmlIgnore]
        public TrayModule _filmTrayModule;
        [XmlIgnore]
        public TrayModule _productTrayModule;
        private string productTrayModuleName = "ProductTray";
        [XmlIgnore]
        public TrayModule OKProductTrayModule;
        private string OKProductTrayName = "OKProductTray";
        [XmlIgnore]
        public TrayModule NGProductTrayModule;
        private string NGProductTrayName = "NGProductTray";


        public ParamDataItenNum RecheckFeederIndexColX { get; set; } = new ParamDataItenNum() { Label = "复检供料器列索引", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum RecheckFeederIndexRowY { get; set; } = new ParamDataItenNum() { Label = "复检供料器行索引", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum OKFeederIndexColX { get; set; } = new ParamDataItenNum() { Label = "OK供料器列索引", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum OKFeederIndexRowY { get; set; } = new ParamDataItenNum() { Label = "OK供料器行索引", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum NGFeederIndexColX { get; set; } = new ParamDataItenNum() { Label = "NG供料器列索引", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum NGFeederIndexRowY { get; set; } = new ParamDataItenNum() { Label = "NG供料器行索引", DecimalPlaces = 0, Min = 1 };

        public ParamDataItemBool IsOpenRecheck { get; set; } = new ParamDataItemBool() { Label = "开启复检" };
        public ParamDataItemBool IsOpenOKClassify { get; set; } = new ParamDataItemBool() { Label = "开启OK补料", Value = true };
        public ParamDataItemBool IsOpenClassify { get; set; } = new ParamDataItemBool() { Label = "开启分选" };
        public ParamDataItemBool IsOKNoOpenRecheck { get; set; } = new ParamDataItemBool() { Label = "未开分选检测结果", Value = true };
        public ParamDataItemBool IsEnbleBtnBox { get; set; } = new ParamDataItemBool() { Label = "开启补料按钮盒" };

        private MachineParamModule _machineParamModule => ModuleManager.Instance.MachineParam;
        public override bool Create()
        {
            VisionCheckModuleCreate();
            ProductClassifyModuleCreate();
            TrayMoveModuleCreate();
            TransferTrayModuleCreate();
            SuckerModuleCreate();
            ProductSupplyControlModuleCreate();

            foreach (var module in Modules)
            {
                module.Save();
            }
            base.Create();
            return true;
        }

        public void ProductClassifyModuleCreate()
        {
            this.ProductClassifyModule.Parent = this;
            this.ProductClassifyModule.MotionCardName = "MotionCard0";
            this.ProductClassifyModule.Name = this.ProductClassifyModuleName;
            this.ProductClassifyModule.DisplayName = "分选模块";
            this.ProductClassifyModule.AxisXName = "补料X轴";
            this.ProductClassifyModule.AxisYName = "补料Y轴";
            this.ProductClassifyModule.AxisZName = "补料Z轴";
            this.ProductClassifyModule.AxisRName = "补料U轴";

            this.ProductClassifyModule.Create();
            this.ModulesName.Add(ProductClassifyModule.Name);
            this.Modules.Add(ProductClassifyModule);
        }

        private void VisionCheckModuleCreate()
        {
            this.VisionCheckModule.Parent = this;
            this.VisionCheckModule.Name =this.VisionCheckModuleName;
            this.VisionCheckModule.DisplayName = "视觉检测模块";
            this.VisionCheckModule.TrayMoveModule.MotionCardName = "MotionCard0";
            this.VisionCheckModule.TrayMoveModule.AxisXName = "移载X3轴";
            this.VisionCheckModule.TrayMoveModule.AxisYName = "补料Y轴";
            this.VisionCheckModule.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.VisionCheckModule.TrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            {
                new IONameAndState(){Name="流转3料盘检测传感器", State = true}
            };
            this.VisionCheckModule.TrayMoveModule.CarryModule.TrayPutOKStates = new List<IONameAndState>()
            {
                new IONameAndState(){Name="流转3料盘放好检测1", State = false},
                new IONameAndState(){Name="流转3料盘放好检测2", State = false},
            };
            this.VisionCheckModule.BeforeCheckOutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴后检测相机光源", State = true }, };
            this.VisionCheckModule.AfterCheckOutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴后检测相机光源", State = false }, };
           
            this.VisionCheckModule.Create();
            this.ModulesName.Add(VisionCheckModule.Name);
            this.Modules.Add(VisionCheckModule);
        }

        private void SuckerModuleCreate()
        {
            SuckerModule.Parent = this;
            SuckerModule.Name = this.SuckerModuleName;
            SuckerModule.DisplayName = "真空模块";
            SuckerModule.SuckOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="补料吸头真空控制",State= true},
            };

            SuckerModule.StopSuckOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="补料吸头真空控制",State= false},
            };

            SuckerModule.SuckInputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="补料吸头真空检测",State= true},
            };

            SuckerModule.BlowOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="补料吸头破真空控制",State= true},
            };

            SuckerModule.BlowInputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="补料吸头真空检测",State= false},
            };


            SuckerModule.Create();
            this.ModulesName.Add(SuckerModule.Name);
            this.Modules.Add(SuckerModule);
        }

        private void TransferTrayModuleCreate()
        {
            this.TransferTrayModule.Parent = this;
            this.TransferTrayModule.Name = this.TransferTrayModuleName;
            this.TransferTrayModule.DisplayName = "复检站移栽";

            this.TransferTrayModule.MotionCardName = "MotionCard0";
            this.TransferTrayModule.AxisXName = "移载X3轴";
            this.TransferTrayModule.AxisZName = "移载升降2轴";
            this.TransferTrayModule.HaveTrayStates = new List<IONameAndState>() {
                new IONameAndState(){ Name= "流转2换料盘检测传感器",State=true }};
            this.TransferTrayModule.Create();
            this.ModulesName.Add(TransferTrayModule.Name);
            this.Modules.Add(TransferTrayModule);
        }

        private void TrayMoveModuleCreate()
        {
            this.OKTrayMoveModule.Parent = this;
            this.OKTrayMoveModule.Name =this.OKTrayMoveModuleName;
            this.OKTrayMoveModule.DisplayName = "OK产品供料器";
            this.OKTrayMoveModule.MotionCardName = "MotionCard0";
            this.OKTrayMoveModule.AxisXName = "补料X轴";
            this.OKTrayMoveModule.AxisYName = "补料Y轴";
            this.OKTrayMoveModule.TrayPointType = TrayPointType.XY;
            this.OKTrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            {
                new IONameAndState(){Name="补料料盘检测",State=true }
            };
            this.OKTrayMoveModule.Create();
            this.ModulesName.Add(OKTrayMoveModule.Name);
            this.Modules.Add(OKTrayMoveModule);

            this.NGTrayMoveModule.Parent = this;
            this.NGTrayMoveModule.Name = this.NGTrayMoveModuleName;
            this.NGTrayMoveModule.DisplayName = "NG产品供料器";
            this.NGTrayMoveModule.MotionCardName = "MotionCard0";
            this.NGTrayMoveModule.AxisXName = "补料X轴";
            this.NGTrayMoveModule.AxisYName = "补料Y轴";
            this.NGTrayMoveModule.TrayPointType = TrayPointType.XY;
            this.NGTrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            {
                new IONameAndState(){Name="补料不良料盘检测",State=true }
            };
            this.NGTrayMoveModule.Create();
            this.ModulesName.Add(NGTrayMoveModule.Name);
            this.Modules.Add(NGTrayMoveModule);

            this.RecheckTrayMoveModule.Parent = this;
            this.RecheckTrayMoveModule.Name = this.RecheckTrayMoveModuleName;
            this.RecheckTrayMoveModule.DisplayName = "复检产品供料器";
            this.RecheckTrayMoveModule.MotionCardName = "MotionCard0";
            this.RecheckTrayMoveModule.AxisXName = "移载X3轴";
            this.RecheckTrayMoveModule.AxisYName = "补料Y轴";
            this.RecheckTrayMoveModule.TrayPointType = TrayPointType.XY;
            this.RecheckTrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            { 
                new IONameAndState(){Name="流转3料盘检测传感器",State=true}
            };
            this.RecheckTrayMoveModule.CarryModule.TrayPutOKStates = new List<IONameAndState>()
            {
                new IONameAndState(){Name="流转3料盘放好检测1",State=false},
                new IONameAndState(){Name="流转3料盘放好检测2",State=false},
            };
            this.RecheckTrayMoveModule.Create();
            this.ModulesName.Add(RecheckTrayMoveModule.Name);
            this.Modules.Add(RecheckTrayMoveModule);
        }

        private void ProductSupplyControlModuleCreate()
        {
            this.ProductSupplyControlModule.Parent = this;
            this.ProductSupplyControlModule.Name = this.ProductSupplyControlModuleName;
            this.ProductSupplyControlModule.DisplayName = "补料按钮模块";
            this.ProductSupplyControlModule.OKProductSupplyAskInputStates = new IONameAndState() { Name= "补料换盘请求按钮" };
            this.ProductSupplyControlModule.OKProductSupplyAffirmInputStates = new IONameAndState() { Name = "补料换盘确认按钮" };
            this.ProductSupplyControlModule.NGProductSupplyAskInputStates = new IONameAndState() { Name = "不良换盘请求按钮" };
            this.ProductSupplyControlModule.NGProductSupplyAffirmInputStates = new IONameAndState() { Name = "不良换盘确认按钮" };

            this.ProductSupplyControlModule.OKProductSupplyAskOutputStates = new IONameAndState() { Name = "补料换盘请求指示灯" };
            this.ProductSupplyControlModule.OKProductSupplyAffirmOutputStates = new IONameAndState() { Name = "补料换盘确认指示灯" };
            this.ProductSupplyControlModule.NGProductSupplyAskOutputStates = new IONameAndState() { Name = "不良换盘请求指示灯" };
            this.ProductSupplyControlModule.NGProductSupplyAffirmOutputStates = new IONameAndState() { Name = "不良换盘确认指示灯" };

            this.ProductSupplyControlModule.Create();
            this.ModulesName.Add(ProductSupplyControlModule.Name);
            this.Modules.Add(ProductSupplyControlModule);
        }

        // IP
        /// <summary>
        /// 消息回调
        /// </summary>
        /// <param name="obj"></param>
        string logName = LogHelper.Path + $"复检相机拍照结果{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
        List<string> logs = new List<string>();
        public void TcpClientHelper_OnDataReceived(string obj)
        {
            var strlist = obj.Split(',');
            if (strlist.Count() > 2)
            {
                logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");
                LogHelper.WriteFile(logs, logName);
            }
            // 备注：后续接收数据并保存至Tray盘每个产品对应的状态(NG\OK)
        }


        public override bool IniHardware()
        {
            this.VisionCheckModule = this.Modules.FirstOrDefault(m => m.Name == this.VisionCheckModuleName) as VisionCheckModule;
            this.ProductClassifyModule = this.Modules.FirstOrDefault(m => m.Name == this.ProductClassifyModuleName) as ProductClassifyModule;
            this.OKTrayMoveModule = this.Modules.FirstOrDefault(m => m.Name == this.OKTrayMoveModuleName) as TrayMoveModule;
            this.NGTrayMoveModule = this.Modules.FirstOrDefault(m => m.Name == this.NGTrayMoveModuleName) as TrayMoveModule;
            this.RecheckTrayMoveModule = this.Modules.FirstOrDefault(m => m.Name == this.RecheckTrayMoveModuleName) as TrayMoveModule;
            this.TransferTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.TransferTrayModuleName) as TransferTrayModule;
            this.SuckerModule = this.Modules.FirstOrDefault(m => m.Name == this.SuckerModuleName) as SuckerModule;
            this.ProductSupplyControlModule = this.Modules.FirstOrDefault(m => m.Name == this.ProductSupplyControlModuleName) as ProductSupplyControlModule;
            this._carryTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.CarryTrayModuleName) as CarryTrayModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            this.VisionCheckModule.Initialize();
            this.ProductClassifyModule.Initialize();
            this.OKTrayMoveModule.Initialize();
            this.NGTrayMoveModule.Initialize();
            this.RecheckTrayMoveModule.Initialize();
            this.TransferTrayModule.Initialize();
            this.SuckerModule.Initialize();
            this.ProductSupplyControlModule.Initialize();

            this._productTrayModule = ModuleManager.Instance.GetModuleByName(productTrayModuleName) as TrayModule;
            this.OKProductTrayModule = ModuleManager.Instance.GetModuleByName(OKProductTrayName) as TrayModule;
            this.NGProductTrayModule = ModuleManager.Instance.GetModuleByName(NGProductTrayName) as TrayModule;

            this.VisionCheckModule.TrayMoveModule.Tray = this._productTrayModule.Tray;
            this.RecheckTrayMoveModule.Tray = this._productTrayModule.Tray;
            this.OKTrayMoveModule.Tray = this.OKProductTrayModule.Tray;
            this.NGTrayMoveModule.Tray = this.NGProductTrayModule.Tray;

            this.ProductClassifyModule.HWindow = this.HWindow;
            IDigitOutput a = DevicesManager.Instance.GetDeviceComponentbyName("贴后检测相机光源") as IDigitOutput;
            a.SetOutput(true);

           
            this.HardWaresAndParams.Params.Add(RecheckFeederIndexRowY);
            this.HardWaresAndParams.Params.Add(RecheckFeederIndexColX);
            
            this.HardWaresAndParams.Params.Add(OKFeederIndexRowY);
            this.HardWaresAndParams.Params.Add(OKFeederIndexColX);
            
            this.HardWaresAndParams.Params.Add(NGFeederIndexRowY);
            this.HardWaresAndParams.Params.Add(NGFeederIndexColX);

            this.ProductClassifyModule.BlowEvent += ProductClassifyModule_BlowEvent;
            this.ProductClassifyModule.SuckEvent += ProductClassifyModule_SuckEvent;

            base.Initialize();
            return true;
        }

        private bool ProductClassifyModule_SuckEvent(bool isBlow, int blowTime)
        {
            bool rtn = true;
            rtn &= this.SuckerModule.Blow(true, false);
            rtn &= this.SuckerModule.Suck();
            return rtn;
        }

        private bool ProductClassifyModule_BlowEvent(bool isBlow ,int blowTime)
        {
            bool rtn = true;
            rtn &= this.SuckerModule.StopSuck();
            if (isBlow)
            {
                rtn &= this.SuckerModule.Blow(true, true);
                Thread.Sleep(blowTime > 0 ? blowTime : 100);
                rtn &= this.SuckerModule.Blow(true, false);
            }

            return rtn;
        }

        public override bool PreDoAction()
        {
            bool rtn = true;
            rtn &= this._productClassifyModule.SetHardWareParam();

            rtn &= this._productClassifyModule.SetAlgorParam();
            return rtn;
        }


        private bool _isProductRechecked = false;

        List<Product> noRecheckProductList = null;
        List<Product> ngProductList = null;
       // List<Product> okProductList = null;
        List<Product> ngTrayEmptyProductList = null;
        List<Product> okTrayProductList = null;
        private bool isOKTrayFeeding = false;
        private bool isNGTrayFeeding = false;
        public override void DoAction(bool isContinual = false)
        {
            if (this.StateType == Core.StateType.Running) return;
            base.DoActionOld();
            bool rtn = true;

            bool isHaveTransferTray = false;
            bool isHaveRecheckTray = false;
            bool isHaveOKTray = false;
            bool isHaveNGTray = false;

            bool isWhileLog = false;

            try
            {
                this.IsBusy = true;

                List<Task> tasks = new List<Task>();
                if (rtn && this.IsAutoRun.Value)
                {
                    this.AddInfo($"{rtn}移载X轴开始移动到等待位置！");
                    if (rtn) rtn &= this._productClassifyModule.MoveToSafeZ();
                    if (rtn) rtn &= this._transferTrayModule.MoveWaittCarrayPosX();
                    if (rtn) rtn &= this.ProductClassifyModule.MoveTo(this.ProductClassifyModule.AxisY, this.ProductClassifyModule.TPProductPosyzr.GetPos(0));
                }

                if (rtn) this.IsBusy = false;

                if (rtn) rtn &= this.TransferTrayModule.IsHaveTray(out isHaveTransferTray);
                if (rtn) rtn &= this.RecheckTrayMoveModule.CarryModule.HaveTray(out isHaveRecheckTray);
                if (rtn) rtn &= this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray);
                if (rtn) rtn &= this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray);
                this._productSupplyControlModule.StartCheckInputState();
                Task.Run(() => this._productSupplyControlModule.StartOutputTwinkle());
                string okNoTrayMsg = "OK补料仓无料盘，请放置料盘";
                string okNoTrayMsgYesNo = "OK补料仓无料盘，请放置料盘后，点击“是”将继续运行!,点击“否”将退出运行！";
                string ngNoTrayMsg = "NG补料仓无料盘，请放置料盘";
                string ngNoTrayMsgYseNo = $"NG补料仓无料盘，请放置料盘后，点击“是”将继续运行!,点击“否”将退出运行！";

                Func<bool> funcOK = () =>
                {
                    bool rtn1 = this._productClassifyModule.MoveToChangeOKTrayPos();
                    bool isWriteLog = true;
                    while (this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray, isWriteLog) && isHaveOKTray)
                    {
                        isWhileLog = false;
                        Thread.Sleep(200);
                        if (this.StateType == Core.StateType.Stoped) return false;
                    }

                    return rtn1;
                };

                Func<bool> funcNG = () =>
                {
                    bool rtn1 = this._productClassifyModule.MoveToChangeNGTrayPos();
                    while (this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray) && isHaveNGTray)
                    {
                        Thread.Sleep(200);
                        if (this.StateType == Core.StateType.Stoped) break;
                    }

                    return rtn1;
                };

                Func<bool> funcOKCheck = () =>
                {
                    bool rtn1 = this._productClassifyModule.MoveToChangeOKTrayPos();
                    return rtn1;
                };

                Func<bool> funcNGCheck = () =>
                {
                    bool rtn1 = this._productClassifyModule.MoveToChangeNGTrayPos();
                    return rtn1;
                };



                if (this.IsOpenClassify.Value)
                {
                    if (this.IsOpenOKClassify.Value)
                    {
                        if (!isHaveOKTray)
                        {
                            var task = Task.Run((Action)(() =>
                            {
                                this.isOKTrayFeeding = true;
                                this.ShowWarnMessageBox(okNoTrayMsg);
                                if (CheckOKTrayHaveTray(okNoTrayMsgYesNo, funcOKCheck))
                                {
                                    this.okTrayProductList = this.OKTrayMoveModule.Tray.GetAllProducts();
                                    this.okTrayProductList.ForEach(product => { product.IsHaveProduct = true; });
                                    this.AddInfo($"OK补料盘完成！");
                                }
                                else
                                {
                                    this.AddWarning($"{rtn} OK补料仓未补料！");
                                }

                                this.isOKTrayFeeding = false;
                            }));

                            tasks.Add(task);
                        }
                        else
                        {
                            if (this.okTrayProductList == null)
                            {
                                this.okTrayProductList = this.OKTrayMoveModule.Tray.GetAllProducts();
                                this.okTrayProductList.ForEach(product => { product.IsHaveProduct = true; });
                            }
                        }
                    }



                    if (!isHaveNGTray)
                    {
                        var task = Task.Run((Action)(() =>
                        {
                            this.isNGTrayFeeding = true;

                            ShowWarnMessageBox(ngNoTrayMsg);
                            if (CheckNGTrayHaveTray(ngNoTrayMsgYseNo, funcNGCheck))
                            {
                                if (this.ngTrayEmptyProductList == null)
                                {
                                    this.ngTrayEmptyProductList = this.NGTrayMoveModule.Tray.GetAllProducts();
                                    this.ngTrayEmptyProductList.ForEach(product => { product.IsHaveProduct = false; });
                                    this.AddInfo($"NG补料盘更换完成！");
                                }
                                else
                                {
                                    this.AddWarning($"{rtn} NG补料仓未补料！");
                                }
                            }

                            this.isNGTrayFeeding = false;
                        }));
                        tasks.Add(task);
                    }
                    else
                    {
                        if (this.ngTrayEmptyProductList == null)
                        {
                            this.ngTrayEmptyProductList = this.NGTrayMoveModule.Tray.GetAllProducts();
                            this.ngTrayEmptyProductList.ForEach(product => { product.IsHaveProduct = false; });
                        }
                    }
                }



                var noRecheckProductList = CurrentTray?.Products.ToList().FindAll(p => p.IsAttached && !p.IsRechecked && p.IsHaveProduct && !p.IsException);


                if (noRecheckProductList != null && noRecheckProductList.Count > 0)
                {
                    if (!isHaveRecheckTray)
                    {
                        if (!this.ShowYesNoMessageBox($"{rtn}{this.DisplayName},系统检测未检测完产品已被取走,是否放回产品继续？", () =>
                         this.RecheckTrayMoveModule.CarryModule.HaveTray(out isHaveRecheckTray) && isHaveRecheckTray))
                        {
                            this.CurrentTray = null;
                            this.AddWarning("人员主动点击“否”退出，运行停止！");
                            rtn = false;
                            return;
                        }
                    }
                }
                else
                {
                    if ((!isHaveRecheckTray) && rtn)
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
                                    this.CurrentTray = this.TrayQueue.Dequeue();
                                    if (this.CurrentTray != null)
                                    {
                                        this.ProductClassifyModule.SaveImgFolderName = this.CurrentTray.CreateTimeStr;
                                        break;
                                    }
                                }

                                if (this.StateType == Core.StateType.Stoped) return;
                                Thread.Sleep(200);
                            }
                        }
                    }

                    noRecheckProductList = CurrentTray?.Products.ToList().FindAll(p => p.IsAttached && !p.IsRechecked && p.IsHaveProduct && !p.IsException);

                }

                if (this.CurrentTray == null || this.CurrentTray.Products?.Count == 0)
                {
                    if (rtn) this.ShowErrMessageBox("复检站当前Tray为空！");
                    rtn = false;
                    return;
                }

                this.AddInfo($"{rtn} 贴膜且未复检产品数量为{noRecheckProductList.Count}！");

                if (rtn && !isHaveRecheckTray)
                {
                    this.AddInfo($"{rtn} 复检工站没有Tray盘，开始取Tray...");
                    //if (this.IsAutoRun.Value)
                    //{
                    //    while (this.PrevSataion.IsPuttingProduct)
                    //    {
                    //        Thread.Sleep(200);
                    //        if (this.StateType == Core.StateType.Stoped) return;
                    //    }
                    //}

                    this.IsBusy = true;

                    this.IsGettingProduct = true;
                    if (rtn) rtn &= this.TransferTrayModule.GetTray();
                    this.IsGettingProduct = false;

                    if (rtn) rtn &= this._rechecktrayModule.CarryModule.HaveTray(out isHaveRecheckTray);
                    bool isPutOK = false;
                    if (rtn && isHaveRecheckTray)
                    {
                        if (!this.ShowYesNoMessageBox("复检站料盘未放好，请放好料盘后，点击“是”将继续运行!,点击“否”将退出运行！",
                           () => this._rechecktrayModule.CarryModule.IsTrayPutOK(out isPutOK) && isPutOK))
                        {
                            this.AddWarning("人员主动点击“否”退出，运行停止！");
                            rtn = false;
                            return;
                        }
                    }
                    else
                    {
                        if (this.StateType == Core.StateType.Running)
                            throw new Exception($"{this.Name}获取Tray失败");
                    }
                }

                //if (!isHaveRecheckTray&&this.TransferTrayModule.IsHaveTray(out bool isHaveCheckTray))
                //{
                //    this.TransferTrayModule.GetTray();
                //    _isProductRechecked = false;
                //}

                this.IsBusy = true;

                this.AddInfo($"{rtn} 复检是否开启{this.IsOpenRecheck.Value}");
              
                if (rtn && this.IsOpenRecheck.Value)
                {
                    this._visonCheckModule.RecheckFilmOffsetResultStrList.Clear();
                    if (rtn) rtn &= this._visonCheckModule.BeforOutPutSet();
                    this.AddInfo($"{rtn} 复检开始...");
                    for (int i = 0; i < noRecheckProductList.Count; i++)
                    {
                        Product product = noRecheckProductList[i];
                        if (rtn) rtn &= this._visonCheckModule.TrayMoveModule.MoveToByRowAndCol(product.ColIndex, product.RowIndex);
                        if (rtn)
                        {
                            rtn &= this._visonCheckModule.VisionCheck(out bool isOK, out bool isOK1, out bool isOK2, product.RowIndex, product.ColIndex);
                            product.IsBehindCheckOK = isOK;
                            product.IsBehindCheckOK = isOK1;
                            product.IsBehindCheckOK = isOK2;
                            product.IsRechecked = true;

                            this._machineParamModule.ReCheckYields.Value++;
                            if (isOK)
                            {
                                this._machineParamModule.ReCheckOKYields.Value++;
                                this._machineParamModule.OKYields.Value++;
                                this._machineParamModule.ReCheckOKRata.Value = (this._machineParamModule.ReCheckOKYields.Value / this._machineParamModule.ReCheckYields.Value) * 100;
                                this._machineParamModule.OKRata.Value = (this._machineParamModule.OKYields.Value / this._machineParamModule.Yields.Value) * 100;
                            }
                            else
                            {
                                this._machineParamModule.NGYields.Value++;
                                this._machineParamModule.ReCheckNGYields.Value++;
                            }
                        }

                        if (this.StateType == Core.StateType.Stoped) return;
                    }

                    this._visonCheckModule.SaveAttachFilmOffsetData();
                    this.AddInfo($"{rtn} 复检结束！");
                    if (rtn) rtn &= this._visonCheckModule.AfterOutPutSet();
                    if ((noRecheckProductList.Count > 0) && (this.StateType == Core.StateType.Running))
                    {
                        float ngCount = noRecheckProductList.Count(p => !p.IsBehindCheckOK);
                        float ngRate = (ngCount / (float)noRecheckProductList.Count) * 100;
                        if (ngRate > this._visonCheckModule.NGAlarmThresholdPercentage.Value)
                        {
                            this.ShowYesNoMessageBox($"复检NG比例超过设定值,目前NG比例：{ngRate}%，" +
                                $"设定阈值：{this._visonCheckModule.NGAlarmThresholdPercentage.Value}%，目前NG数量：{ngCount}，" +
                                $"请停机检查设备及检测算法参数是否异常，或联系工程师！");
                        }
                    }
                }

                if (rtn && !this.IsOpenRecheck.Value)
                {
                    noRecheckProductList.ForEach(p =>
                    {
                        p.IsBehindCheckOK = IsOKNoOpenRecheck.Value;
                        p.IsRechecked = true;
                        p.IsChangedOK = false;
                    });
                }

                this.AddInfo($"{rtn}分选是否开启：{IsOpenClassify.Value}");
                ngProductList = CurrentTray?.Products.ToList().FindAll(p => (p.IsCheckNG && p.IsHaveProduct && !p.IsTakeOut && !p.IsChangedOK) || (p.IsException && p.IsHaveProduct && !p.IsTakeOut && !p.IsChangedOK));
                this.AddInfo($"{rtn}NG未分选产品数量：{ngProductList?.Count}");
                if (rtn && this.IsOpenClassify.Value)
                {
                    if (ngProductList?.Count > 0)
                    {
                        #region 由复检料盘将NG产品转移到NG料盘

                        isWhileLog = true;
                        while (this.isNGTrayFeeding)
                        {
                            if (isWhileLog)
                            {
                                this.AddInfo("NG料盘上料中,等待中...");
                                isWhileLog = false;
                            }

                            Thread.Sleep(200);
                            if (this.StateType == Core.StateType.Stoped) return;
                        }
                        if (this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray) && !isHaveNGTray)
                        {
                            this.ShowWarnMessageBox(ngNoTrayMsg);
                            if (CheckNGTrayHaveTray(ngNoTrayMsgYseNo, funcNGCheck))
                            {
                                if (ngTrayEmptyProductList == null)
                                {
                                    ngTrayEmptyProductList = this.NGTrayMoveModule.Tray.GetAllProducts();
                                    ngTrayEmptyProductList.ForEach(product => { product.IsHaveProduct = false; });
                                    this.AddInfo($"NG补料盘更换完成！");
                                }
                            }
                            else
                            {
                                this.AddWarning("人员主动点击“否”退出，运行停止！");
                                rtn = false;
                                return;
                            }
                        }

                        string ngFillTray = "NG料盘已放满！请更换料盘！";
                        string ngFillTrayYesNo = "NG料盘已放满！请更换料盘后，点击“是”将继续运行!,点击“否”将退出运行！";
                        ngTrayEmptyProductList = this.NGTrayMoveModule.Tray.GetProduct(false);

                        int ngIndex = 0;
                        this.AddInfo($"NG分选开始，NG数量为：{ngProductList.Count}，NG料盘空余{ngTrayEmptyProductList?.Count}");
                        for (int i = 0; i < ngProductList.Count;)
                        {
                            if (!rtn) return;
                            var product = ngProductList[i];
                            if (this.StateType == Core.StateType.Stoped) return;
                            if (ngIndex < ngTrayEmptyProductList?.Count)
                            {
                                if (rtn)
                                {
                                    this.GetNGProduct(product.ColIndex, product.RowIndex);
                                    if (!this.ProductClassifyModule.IsSuckedOK && this.ProductClassifyModule.IsSuckedNGContinue)
                                    {
                                        product.IsTakeOut = true;
                                        i++;
                                        continue;
                                    }
                                    else
                                    {
                                        if (!this.ProductClassifyModule.IsSuckedOK)
                                        {
                                            rtn = false;
                                            return;
                                        }
                                    }

                                    product.IsTakeOut = true;
                                }
                                

                                if (rtn) rtn &= this.TPNGProduct();
                                Product ngEmptyProdut = ngTrayEmptyProductList[ngIndex];
                                if (rtn) rtn &= this.PutNGProduct(ngEmptyProdut.ColIndex, ngEmptyProdut.RowIndex);
                                if (rtn)
                                {
                                    ngEmptyProdut.IsHaveProduct = true;
                                    ngIndex++;
                                    i++;
                                }
                                
                                this.AddInfo($"NG分选剩余数量:{(ngProductList.Count - i)}");
                            }
                            else
                            {
                                this.ShowWarnMessageBox(ngFillTray);
                             
                                //确认换料完成按钮
                                if (ChangeNGTrayHaveTray(ngFillTrayYesNo, funcNG))
                                {
                                    ngTrayEmptyProductList = this.NGTrayMoveModule.Tray.GetAllProducts();
                                    ngTrayEmptyProductList.ForEach(p => { p.IsHaveProduct = false; });
                                    ngIndex = 0;
                                    this.AddInfo($"NG补料盘更换完成！");
                                }
                                else
                                {
                                    this.AddWarning("人员主动点击“否”退出，运行停止！");
                                    rtn = false;
                                    return;
                                }
                            }
                        }


                        #endregion

                        #region 由OK料盘取料补充NG料

                        this.AddInfo($"OK补料是否开启：{IsOpenOKClassify.Value}");
                        if (IsOpenOKClassify.Value)
                        {
                            this.AddInfo($"OK补料开始...");
                            isWhileLog = true;
                            while (this.isOKTrayFeeding)
                            {
                                if (isWhileLog)
                                {
                                    this.AddInfo("OK料盘上料中,等待中...");
                                    isWhileLog = false;
                                }

                                if (this.StateType == Core.StateType.Stoped) return;
                                Thread.Sleep(200);
                            }

                            if (this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray) && !isHaveOKTray)
                            {
                                this.ShowWarnMessageBox(okNoTrayMsg);

                                if (CheckOKTrayHaveTray(okNoTrayMsgYesNo, funcOKCheck))
                                {
                                    if (okTrayProductList == null)
                                    {
                                        okTrayProductList = this.OKTrayMoveModule.Tray.GetAllProducts();
                                        okTrayProductList.ForEach(product => { product.IsHaveProduct = true; });
                                        this.AddInfo($"OK补料盘完成！");
                                    }
                                }
                                else
                                {
                                    this.AddWarning("人员主动点击“否”退出，运行停止！");
                                    rtn = false;
                                    return;
                                }
                            }

                            string okEmptyTrayMsg = "OK料盘已空！请放更换盘!";
                            string okEmptyTrayMsgYesNo = "OK料盘已空！请放更换盘后，点击“是”将继续运行!,点击“否”将退出运行！";

                            okTrayProductList = this.OKTrayMoveModule.Tray.GetProduct(true);

                            var ngTakedProductList = CurrentTray?.Products.ToList().FindAll(p =>
                            (p.IsCheckNG && p.IsTakeOut && !p.IsChangedOK) || (p.IsTakeOut && p.IsException) || !p.IsHaveProduct); //this.ngProductList.FindAll(p => !p.IsHaveProduct);

                            int okIndex = 0;
                            if (ngTakedProductList != null && ngTakedProductList.Count > 0)
                            {
                                this.AddInfo($"OK补料开始，补料数量为：{ngTakedProductList.Count}");
                                for (int i = 0; i < ngTakedProductList.Count;)
                                {
                                    if (!rtn) return;
                                    var product = ngTakedProductList[i];
                                    if (this.StateType == Core.StateType.Stoped) return;
                                    if (okIndex < okTrayProductList?.Count)
                                    {
                                        Product okEmptyProdut = okTrayProductList[okIndex];

                                        if (rtn)
                                        {
                                            this.GetOKProduct(okEmptyProdut.ColIndex, okEmptyProdut.RowIndex);
                                            if (!this.ProductClassifyModule.IsSuckedOK && this.ProductClassifyModule.IsSuckedNGContinue)
                                            {
                                                okEmptyProdut.IsHaveProduct = false;
                                                okIndex++;
                                                continue;
                                            }
                                            else
                                            {
                                                if (!this.ProductClassifyModule.IsSuckedOK)
                                                {
                                                    rtn = false;
                                                    return;
                                                }
                                            }

                                            okEmptyProdut.IsHaveProduct = false;
                                        }

                                        if (rtn) rtn &= this.TPOKProduct();

                                        if (rtn) rtn &= this.PutOKProduct(product.ColIndex, product.RowIndex);
                                        if (rtn)
                                        {
                                            product.IsTakeOut = false;
                                            product.IsChangedOK = true;
                                            okIndex++;
                                            i++;
                                        } 

                                        this.AddInfo($"OK补料剩余数量:{(ngTakedProductList.Count - i)}");
                                    }
                                    else
                                    {
                                        this.ShowWarnMessageBox(okEmptyTrayMsg);

                                        if (ChangeOKTrayHaveTray(okEmptyTrayMsgYesNo, funcOK))
                                        {
                                            okTrayProductList = this.OKTrayMoveModule.Tray.GetAllProducts();
                                            okTrayProductList.ForEach(p => { p.IsHaveProduct = true; });
                                            okIndex = 0;
                                            this.AddInfo($"OK补料盘完成！");
                                        }
                                        else
                                        {
                                            this.AddWarning("人员主动点击“否”退出，运行停止！");
                                            rtn = false;
                                            return;
                                        }
                                    }
                                }
                            }
                        }

                        #endregion

                    }
                }

                if (rtn && (!this.IsOpenClassify.Value || !this.IsOpenOKClassify.Value))
                {
                    ngProductList?.ForEach(p => p.IsChangedOK = true);
                }

                if (rtn) rtn &= this.ProductClassifyModule.MoveTo(this.ProductClassifyModule.TPProductPosyzr);
                //if (rtn) rtn &= this.ProductClassifyModule.MoveToSafeZ();



                var prodcutlist = ngProductList?.FindAll(p => !p.IsChangedOK);
                if (rtn && this.IsAutoRun.Value)
                {
                    if (prodcutlist == null || prodcutlist?.Count == 0)
                    {
                        this.NextSataion.TrayQueue.Enqueue(this.CurrentTray);
                        this.CurrentTray = null;
                        rtn &= this._transferTrayModule.MoveWaittCarrayPosX();
                        this.IsBusy = false;
                    }
                    else
                    {
                        //if (this.StateType == Core.StateType.Running)
                            throw new Exception($"{rtn}{this.DisplayName},有{prodcutlist.Count}个产品未更换!");
                    }

                    isWhileLog = true;
                    while (this.NextSataion.TrayQueue.Count > 0)
                    {
                        if (isWhileLog)
                        {
                            this.AddInfo($"下一站有料this.NextSataion.TrayQueue.Count{this.NextSataion.TrayQueue.Count},等待中...");
                            isWhileLog = false;
                        }
                        if (this.StateType == Core.StateType.Stoped) return;
                        Thread.Sleep(200);
                    }
                }

                isWhileLog = true;

                Task.WaitAll(tasks.ToArray());
                //while (rtn && (isNGTrayFeeding || isOKTrayFeeding))
                //{
                //    if (isWhileLog) if (isNGTrayFeeding) this.AddInfo($"NG料盘上料中...");
                //    if (isWhileLog) if (isOKTrayFeeding) this.AddInfo($"OK料盘上料中...");
                //    if (this.StateType == Core.StateType.Stoped) return;
                //    Thread.Sleep(200);
                //}

                if (rtn && isContinual) this.DoAction(isContinual);
               
            }
            catch (Exception ex)
            {
                this.StateType = Core.StateType.Error;
                this.IsBusy = true;

                this.AddError($"{ex.Message}", LogType.Exception);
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

                this._productSupplyControlModule.StopCheckInputState();
                this._productSupplyControlModule.StopOutputTwinkle();
                this._visonCheckModule.AfterOutPutSet();
                //this.ProductClassifyModule.MoveToSafeZ();
            }
        }

        private bool CheckNGTrayHaveTray(string ngMsg, Func<bool> func)
        {
            bool isHaveNGTray = false;
            return this.ShowYesNoMessageBox(ngMsg, () =>
            {
                if (this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray))
                {
                    if (isHaveNGTray)
                    {
                        return true;
                    }
                    else
                    {
                        this.ngTrayEmptyProductList = null;
                        if (this.IsEnbleBtnBox.Value) this._productSupplyControlModule.NGSupply(func);
                        return (this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray) && isHaveNGTray);
                    }

                }
                else return false;

            });
        }

        private bool ChangeNGTrayHaveTray(string ngMsg, Func<bool> func)
        {
            bool isHaveNGTray = false;
            return this.ShowYesNoMessageBox(ngMsg, () =>
            {
                this.ngTrayEmptyProductList = null;
                if (this.IsEnbleBtnBox.Value) this._productSupplyControlModule.NGSupply(func);
                return (this.NGTrayMoveModule.CarryModule.HaveTray(out isHaveNGTray) && isHaveNGTray);
            });
        }

        private bool CheckOKTrayHaveTray(string okMsg, Func<bool> func)
        {
            bool isHaveOKTray = false;
            return this.ShowYesNoMessageBox(okMsg, () =>
            {
                if (this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray))
                {
                    if (isHaveOKTray)
                    {
                        return true;
                    }
                    else
                    {
                        this.okTrayProductList = null;
                        if (this.IsEnbleBtnBox.Value) this._productSupplyControlModule.OKSupply(func);
                        return (this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray) && isHaveOKTray);
                    }
                }
                else return false;

            });
        }

        private bool ChangeOKTrayHaveTray(string okMsg, Func<bool> func)
        {
            bool isHaveOKTray = false;
            return this.ShowYesNoMessageBox(okMsg, () =>
            {   
                this.okTrayProductList = null;
                if (this.IsEnbleBtnBox.Value) this._productSupplyControlModule.OKSupply(func);
                return (this.OKTrayMoveModule.CarryModule.HaveTray(out isHaveOKTray) && isHaveOKTray);

            });
        }

        //private void OKProcuctSupplyControl()
        //{
        //    this._productSupplyControlModule.OKProductSupplyAskOutputTwinkle(true);
        //    while (!this._productSupplyControlModule.IsOKProductSupplyAsk)
        //    {
        //        this._productSupplyControlModule.OKProductSupplyAskOutputTwinkle(false);
        //    }

        //    this._productSupplyControlModule.OKProductSupplyAffirmOutputTwinkle(true);
        //    while (!this._productSupplyControlModule.IsOKProductSupplyAffirm)
        //    {
        //        this._productSupplyControlModule.OKProductSupplyAffirmOutputTwinkle(false);
        //    }
        //}

        //private void NGProductSupplyControl()
        //{
        //    this._productSupplyControlModule.NGProductSupplyAskOutputTwinkle(true);
        //    while (!this._productSupplyControlModule.IsNGProductSupplyAsk)
        //    {
        //        this._productSupplyControlModule.NGProductSupplyAskOutputTwinkle(false);
        //    }

        //    this._productSupplyControlModule.NGProductSupplyAffirmOutputTwinkle(true);
        //    while (!this._productSupplyControlModule.IsNGProductSupplyAffirm)
        //    {
        //        this._productSupplyControlModule.NGProductSupplyAffirmOutputTwinkle(false);
        //    }
        //}

        public bool GetNGProduct()
        {
            return GetNGProduct((int)this.RecheckFeederIndexColX.Value, (int)this.RecheckFeederIndexRowY.Value);
        }

        public bool GetNGProduct(int colNumb, int rowNumb)
        {
            bool rtn = true;
            List<double> xy = this.RecheckTrayMoveModule.GetPos(colNumb, rowNumb);
            if (xy.Count == 2)
            {
                //this.RecheckTrayMoveModule.MoveToByRowAndCol((int)this.RecheckFeederIndexColX.Value, (int)this.RecheckFeederIndexRowY.Value);
                this.ProductClassifyModule.GetNGProductPosxyr.SetXY(xy[0], xy[1]);
                rtn &= this.ProductClassifyModule.GetNGProduct();
            }

            return rtn;
        }

        public bool TPNGProduct()
        {
            return this.ProductClassifyModule.DownCamProductTPFilmAndCalculate(EProductType.NG);
        }

        public bool PutNGProduct()
        {
           return PutNGProduct((int)this.NGFeederIndexColX.Value, (int)this.NGFeederIndexRowY.Value);
        }

        public bool PutNGProduct(int colNumb, int rowNumb)
        {
            bool rtn = true;
            List<double> xy = this.NGTrayMoveModule.GetPos(colNumb, rowNumb);
            if (xy.Count == 2)
            {
                //this.NGTrayMoveModule.MoveToByRowAndCol((int)this.NGFeederIndexColX.Value, (int)this.NGFeederIndexRowY.Value);
                this.ProductClassifyModule.PutNGProductPosxyr.SetXY(xy[0], xy[1]);
                if (rtn) rtn &= this.ProductClassifyModule.PutNGProduct();
            }

            return rtn;
        }

        public bool GetOKProduct()
        {
            return GetOKProduct((int)this.OKFeederIndexColX.Value, (int)this.OKFeederIndexRowY.Value);
        }

        public bool GetOKProduct(int colNumb, int rowNumb)
        {
            bool rtn = true;
            List<double> xy = this.OKTrayMoveModule.GetPos(colNumb, rowNumb);
            if (xy.Count == 2)
            {
                //this.NGTrayMoveModule.MoveToByRowAndCol((int)this.NGFeederIndexColX.Value, (int)this.NGFeederIndexRowY.Value);
                this.ProductClassifyModule.GetOKProductPosxyr.SetXY(xy[0], xy[1]);
                if (rtn) rtn &= this.ProductClassifyModule.GetOKProduct();
            }

            return rtn;
        }

        public bool TPOKProduct()
        {
            return this.ProductClassifyModule.DownCamProductTPFilmAndCalculate(EProductType.OK);
        }

        public bool PutOKProduct()
        {
           return PutOKProduct((int)this.RecheckFeederIndexColX.Value, (int)this.RecheckFeederIndexRowY.Value);
        }

        public bool PutOKProduct(int colNumb, int rowNumb)
        {
            bool rtn = true;
            List<double> xy = this.RecheckTrayMoveModule.GetPos(colNumb, rowNumb);
            this.AddInfo($"Tray盘索引{colNumb}，{rowNumb},获取位置OK");
            if (xy.Count == 2)
            {
                //this.RecheckTrayMoveModule.MoveToByRowAndCol((int)this.RecheckFeederIndexColX.Value, (int)this.RecheckFeederIndexRowY.Value);
                this.ProductClassifyModule.PutOKProductPosxyr.SetXY(xy[0], xy[1]);
                if (rtn) rtn &= this.ProductClassifyModule.PutOKProduct();
            }

            return rtn;
        }


        public bool GetAndPutNGProduct()
        {
            bool rtn = true;
            if (rtn) rtn &= this.GetNGProduct();
            if (rtn) rtn &= this.TPNGProduct();
            if (rtn) rtn &= this.PutNGProduct();
            return rtn;
        }

        public bool GetAndPutOKProduct()
        {
            bool rtn = true;
            if (rtn) rtn &= this.GetOKProduct();
            if (rtn) rtn &= this.TPOKProduct();
            if (rtn) rtn &= this.PutOKProduct();
            return rtn;
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Recheck);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Recheck);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Recheck, logType);
        }
    }
}