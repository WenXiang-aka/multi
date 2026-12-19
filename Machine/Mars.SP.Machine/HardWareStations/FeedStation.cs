/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  FeedStation
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:21:45
 * 更新时间 :  2025/8/12 19:21:45
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class FeedStation : HardwareStationBase
    {
        public FeedStation()
        {
            //this.DemoUIBase = new FeedStationDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new FeedStationDemoView(this);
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
        private FeedModule _feedModule = new FeedModule();
        [XmlIgnore]
        public FeedModule FeedModule
        {
            get => _feedModule;
            set => UpdateProperty(ref this._feedModule, value);
        }
        public string FeedModuleName { get; set; }

        private ConveyModule _conveyModule = new ConveyModule();
        [XmlIgnore]
        public ConveyModule ConveyModule
        {
            get => this._conveyModule;
            set => UpdateProperty(ref this._conveyModule, value);
        }
        public string ConveyModuleName { get; set; } = "FeedConvey";

        private CarryTrayModule _carryTrayModule = new CarryTrayModule();
        [XmlIgnore]
        public CarryTrayModule CarryTrayModule
        {
            get => this._carryTrayModule;
            set => UpdateProperty(ref this._carryTrayModule, value);
        }
        public string CarryTrayModuleName { get; set; } = "FeedCarryTray";
        private VisionCheckModule _visonCheckModule = new VisionCheckModule();
        [XmlIgnore]
        public VisionCheckModule VisionCheckModule
        {
            get => this._visonCheckModule;
            set => UpdateProperty(ref this._visonCheckModule, value);
        }
        public string VisionCheckModuleName { get; set; } = "BeforAttachVisionCheck";
        private TrayMoveModule _trayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule TrayMoveModule
        {
            get => this._trayModule;
            set => UpdateProperty(ref this._trayModule, value);
        }
        public string TrayMoveModuleName { get; set; }

        public ParamDataItemBool IsOpenForeVisionCheck { get; set; } = new ParamDataItemBool() { Label = "开启预检" };

        [XmlIgnore]
        private TrayModule _filmTrayModule;
        [XmlIgnore]
        public TrayModule _productTrayModule;
        private string productTrayModuleName = "ProductTray";
        private string filmTrayModuleName = "FilmTray";

        private TransferTrayModule _transferTrayModule = new TransferTrayModule();
        public TransferTrayModule TransferTrayModule
        {
            get => this._transferTrayModule;
            set => UpdateProperty(ref this._transferTrayModule, value);
        }
        private string TransferTrayModuleName = "FeedTransferTray";

        private MachineParamModule _machineParamModule => ModuleManager.Instance.MachineParam;

        public override bool Create()
        {
            FeedModuleCreate();
            ConveyModuleCreate();
            CarryTrayModuleCreate();
            VisionCheckModuleCreate();
            TransferTrayModuleCreate();
            foreach (var module in Modules)
            {
                module.Save();
            }
            base.Create();
            return true;
        }


        private void FeedModuleCreate()
        {
            FeedModule.Parent = this;
            FeedModule.Name = "FeedModule";
            this.FeedModuleName = "FeedModule";
            FeedModule.DisplayName = "供料模块";
            FeedModule.MotionCardName = "MotionCard0";
            FeedModule.AxisZName = "上料升降轴";
            this.FeedModule.CylinderModule.IsCheckRetract.Value = true;
            this.FeedModule.CylinderModule.IsCheckStretch.Value = true;
            this.FeedModule.CylinderModule.StretchOutputStates = new List<IONameAndState>()
            {
                 new IONameAndState() { Name = "上料分料气缸_缩回", State = false },
                 new IONameAndState() { Name = "上料分料气缸_伸出", State = true },
            };
            this.FeedModule.CylinderModule.StretchInputStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "上料分料气缸伸出到位1", State = true } ,
                new IONameAndState() { Name = "上料分料气缸伸出到位2", State = true } ,
            };
            this.FeedModule.CylinderModule.RetractOutputStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "上料分料气缸_伸出", State = false },
                new IONameAndState() { Name = "上料分料气缸_缩回", State = true },
            };
            this.FeedModule.CylinderModule.RetractInputStates = new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "上料分料气缸缩回到位1", State = true } ,
                    new IONameAndState() { Name = "上料分料气缸缩回到位2", State = true } ,
                };

            this.FeedModule.FeedEmptyInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "上料缺料传感器", State = true } };
            this.FeedModule.HaveTrayInputStates = new List<IONameAndState>() { new IONameAndState() { Name = "上料料盘检测传感器", State = true } };
            FeedModule.Create();
            this.ModulesName.Add(FeedModule.Name);
            this.Modules.Add(FeedModule);
        }

        private void ConveyModuleCreate()
        {
            ConveyModule.Parent = this;
            ConveyModule.Name = ConveyModuleName;
            ConveyModule.DisplayName = "传送模块";
            ConveyModule.MotionCardName = "MotionCard0";
            ConveyModule.AxisYName = "上料轨道轴";
            ConveyModule.SlowInputName = new IONameAndState() { Name = "上料入盘减速传感器", State = true };
            ConveyModule.StopInputName = new IONameAndState() { Name = "上料入盘到位传感器", State = true };
            ConveyModule.HaveTrayStates = new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "上料入盘减速传感器", State = true },
                    new IONameAndState() { Name = "上料入盘到位传感器", State = true },
                };
            ConveyModule.Create();
            this.ModulesName.Add(ConveyModule.Name);
            this.Modules.Add(ConveyModule);
        }

        private void CarryTrayModuleCreate()
        {
            this.CarryTrayModule.Parent = this;
            this.CarryTrayModule.Name = this.CarryTrayModuleName;
            this.CarryTrayModule.DisplayName = "搬运模块";
            this.CarryTrayModule.MotionCardName = "MotionCard0";
            this.CarryTrayModule.AxisXName = "移载X1轴";
            this.CarryTrayModule.AxisYName = "上料Y轴";
            this.CarryTrayModule.AxisZName = "上料Z轴";
            this.CarryTrayModule.CylinderModule.IsCheckRetract.Value = true;
            this.CarryTrayModule.CylinderModule.IsCheckStretch.Value = true;
            this.CarryTrayModule.CylinderModule.StretchOutputStates =
                new List<IONameAndState>() {
                    new IONameAndState() { Name = "上料抓手夹爪气缸_缩回", State = false },
                    new IONameAndState() { Name = "上料抓手夹爪气缸_伸出", State = true },};
            this.CarryTrayModule.CylinderModule.StretchInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "上料抓手夹爪气缸伸出到位", State = true } };
            this.CarryTrayModule.CylinderModule.RetractOutputStates =
                new List<IONameAndState>() {
                    new IONameAndState() { Name = "上料抓手夹爪气缸_伸出", State = false },
                    new IONameAndState() { Name = "上料抓手夹爪气缸_缩回", State = true }, };
            this.CarryTrayModule.CylinderModule.RetractInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "上料抓手夹爪气缸缩回到位", State = true } };
            this.CarryTrayModule.CarryHaveTrayStates =
                new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "上料抓手料盘检测传感器", State = true } ,
                    //new IONameAndState() { Name = "流转1料盘放好检测1", State = true } ,
                    //new IONameAndState() { Name = "流转1料盘放好检测2", State = true } ,
                    //new IONameAndState() { Name = "流转1料盘检测传感器", State = true } ,
                };
            this.CarryTrayModule.TrayPutOKStates = new List<IONameAndState>()
            {
                //new IONameAndState() { Name = "上料抓手料盘检测传感器", State = true } ,
            };
            this.CarryTrayModule.TakePosy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.CarryTrayModule.PutPosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.CarryTrayModule.Create();
            this.ModulesName.Add(CarryTrayModule.Name);
            this.Modules.Add(CarryTrayModule);
        }

        private void VisionCheckModuleCreate()
        {
            this.VisionCheckModule.Parent = this;
            this.VisionCheckModule.Name = this.VisionCheckModuleName;
            this.VisionCheckModule.DisplayName = "贴膜前视觉检测";
            this.VisionCheckModule.TrayMoveModule.MotionCardName = "MotionCard0";
            this.VisionCheckModule.TrayMoveModule.AxisXName = "移载X1轴";
            this.VisionCheckModule.TrayMoveModule.AxisYName = "上料Y轴";
            this.VisionCheckModule.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.VisionCheckModule.TrayMoveModule.CarryModule.TrayPutOKStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "流转1料盘放好检测1", State = false } ,
                new IONameAndState() { Name = "流转1料盘放好检测2", State = false } ,
            };
            this.VisionCheckModule.TrayMoveModule.CarryModule.HaveTrayStates = new List<IONameAndState>()
            {
                new IONameAndState() { Name = "流转1料盘检测传感器", State = true }
            };

            this.VisionCheckModule.BeforeCheckOutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴前检测相机光源", State = true }, };
            this.VisionCheckModule.AfterCheckOutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴前检测相机光源", State = false }, };
            this.VisionCheckModule.Create();
            this.ModulesName.Add(VisionCheckModule.Name);
            this.Modules.Add(VisionCheckModule);
        }


        private void TransferTrayModuleCreate()
        {
            this.TransferTrayModule.Parent = this;
            this.TransferTrayModule.Name = this.TransferTrayModuleName;
            this.TransferTrayModule.DisplayName = "上料站移栽";

            this.TransferTrayModule.MotionCardName = "MotionCard0";
            this.TransferTrayModule.AxisXName = "移载X1轴";
            this.TransferTrayModule.AxisZName = "移载升降1轴";
            this.TransferTrayModule.HaveTrayStates = new List<IONameAndState>() {
                new IONameAndState(){ Name= "流转1换料盘检测传感器",State=true }};
            this.TransferTrayModule.Create();
            this.ModulesName.Add(TransferTrayModule.Name);
            this.Modules.Add(TransferTrayModule);
        }

        // IP
        /// <summary>
        /// 消息回调
        /// </summary>
        /// <param name="obj"></param>
        private static void TcpClientHelper_OnDataReceived(string obj)
        {
            // 备注：后续接收数据并保存至Tray盘每个产品对应的状态(NG\OK)
        }

        int moveProductIndex = 0;
        //private bool isFeeding = false;
        //private bool isFeeded = false;

        //上料仓为空时，提示加料，人员拒绝点击否按钮标志
        private bool _isNoFeeded = false;
        public override void DoAction(bool isContinual = false)
        {
            if (this.StateType == Core.StateType.Running) return;
            base.DoActionOld();
            bool rtn = true;
            bool isFeedHaveTray = false;
            bool isConveyHaveTray = false;
            bool isCarrayHaveTray = false;
            bool isVisionCheckHaveTray = false;
            bool isVisionAndCarrayHaveTray = false;

            int count = 500;


            bool isFeeding = false;
            bool isFeeded = false;

            bool isWhileLog = false;

            //异步流程结果
            bool rtn1 = true;

            try
            {
                this.IsBusy = true;
                if (rtn) rtn &= this._transferTrayModule.MoveWaittCarrayPosX();
                if (rtn) this.IsBusy = false;

                if (rtn) rtn &= this._feedModule.IsHaveTray(out isFeedHaveTray);
                if (rtn) rtn &= this._conveyModule.IsHaveTray(out isConveyHaveTray);
                if (rtn) rtn &= this._carryTrayModule.IsHaveTray(out isCarrayHaveTray);
                if (rtn) rtn &= this._visonCheckModule.TrayMoveModule.CarryModule.HaveTray(out isVisionCheckHaveTray);
                if (rtn) isVisionAndCarrayHaveTray = isCarrayHaveTray || isVisionCheckHaveTray;

                List<Task> tasks = new List<Task>();
                //如果上料站为空，而且人员点击不添加产品，等待下站工作结束，停止运行
                //if (!isVisionAndCarrayHaveTray && !isFeedHaveTray && !isConveyHaveTray)
                //{
                //    if (this._isNoFeeded)
                //    {
                //        bool feedIsEmpty = false;
                //        this._isNoFeeded = true;
                //        if (rtn) rtn &= this._feedModule.IsEmpty(out feedIsEmpty);
                //        if (rtn && feedIsEmpty)
                //        {
                //            if (this.IsAutoRun.Value)
                //            {
                //                isWhileLog = true;
                //                while (this.NextSataion.IsGettingProduct)
                //                {
                //                    if (isWhileLog)
                //                    {
                //                        this.AddInfo($"{rtn},下站({this.NextSataion.DisplayName})忙等待,等待中...");
                //                        isWhileLog = false;
                //                    }

                //                    if (this.StateType == Core.StateType.Stoped) return;
                //                    Thread.Sleep(200);
                //                }

                //                this.Stop();
                //            }

                //            return;
                //        }
                //    }
                //}

                if (!isFeedHaveTray && !isConveyHaveTray)
                {
                    var task1 = Task.Run(() =>
                     {
                         isFeeded = false;
                         isFeeding = true;
                         if (rtn)
                         {
                             if (rtn && !isFeedHaveTray && !isConveyHaveTray) rtn &= this._feedModule.Action();
                             if (!rtn)
                             {
                                 isFeeded = true;
                                 isFeeding = false;
                                 this._isNoFeeded = true;
                                 return;
                             }

                             this.AddInfo($"{rtn},拆料完成！");
                             if (rtn) rtn &= this._conveyModule.ConveyMoveSlowStop();
                             this.AddInfo($"{rtn},传送带运行完成！");

                         }
                     });

                    tasks.Add(task1);
                }
                else
                {
                    if (!isFeeded)
                    {
                        Task.Run(() =>
                        {
                            if (rtn) rtn &= this._conveyModule.ConveyMoveSlowStop();
                            this.AddInfo($"{rtn},传送带运行完成！");
                        });
                    }
                }



                isWhileLog = true;
                while (rtn && !isVisionAndCarrayHaveTray && count >= 0)
                {

                    //if (this._feedModule.IsEmpty(out bool isFeedEmpty) && !isFeedEmpty)
                    {
                        if (isFeeding)
                        {
                            if (isFeeded)
                            {
                                isFeeded = false;
                                count--;
                            }
                        }
                        else
                        {
                            count--;
                        }

                        bool condition = isFeeding ?
                            ((isFeedHaveTray || this._feedModule.StateType == Core.StateType.Completed) && this._conveyModule.StateType == Core.StateType.Completed) :
                              this._conveyModule.StateType == Core.StateType.Completed;

                        if (condition)
                        {
                            if (isFeeding)
                            {
                                this._feedModule.StateType = Core.StateType.Normal;
                                this._conveyModule.StateType = Core.StateType.Normal;
                                isFeeding = false;
                                isFeeded = false;
                            }
                            else
                            {
                                this._conveyModule.StateType = Core.StateType.Normal;
                            }

                            break;
                        }
                    }

                    isWhileLog = false;

                    this.WaitOne();
                    if (this.StateType == Core.StateType.Stoped) return;
                    Thread.Sleep(200);
                }


                if (count <= 0)
                {
                    string str = "上料等待超时!";
                    throw new Exception(str);
                }

              
                if (rtn)
                {
                    if (!isCarrayHaveTray && !isVisionCheckHaveTray)
                    {
                        if (rtn) rtn &= this._carryTrayModule.GetTray();
                        this.AddInfo($"{rtn},取料完成！");
                        if (rtn) rtn &= this._carryTrayModule.IsHaveTray(out isCarrayHaveTray);

                        // 异步执行上料操作,异步上料结果不影响，正常流程。rtn1
                        
                        var task = Task.Run(() =>
                           {
                               if (rtn) rtn1 &= this._feedModule.IsHaveTray(out isFeedHaveTray);
                               if (rtn1) rtn1 &= this._conveyModule.IsHaveTray(out isConveyHaveTray);
                               isFeeding = true;
                               isFeeded = false;
                               if (rtn1)
                               {
                                   if (rtn1 && !isFeedHaveTray && !isConveyHaveTray) rtn1 &= this._feedModule.Action();
                                   if (!rtn1)
                                   {
                                       isFeeded = true;
                                       isFeeding = false;
                                       this._isNoFeeded = true;
                                   }

                                   this.AddInfo($"{rtn1},异步拆料完成！");
                                   if (rtn1) rtn1 &= this._conveyModule.ConveyMoveSlowStop();
                                   this.AddInfo($"{rtn1},异步拆料完成！");
                                   isFeeded = true;
                                   isFeeding = false;
                               }
                           });

                        tasks.Add(task);
                    }


                    //while (this.NextSataion.IsGettingProduct)
                    //{
                    //    if (isWhileLog)
                    //    {
                    //        this.AddInfo($"下一站{this.NextSataion.Name}正在上料...");
                    //        isWhileLog = false;
                    //    }

                    //    if (this.StateType == Core.StateType.Stoped) return;
                    //    Thread.Sleep(200);
                    //}

                    //等待下一站取料完成
                    isWhileLog = true;
                    while (this.NextSataion.TrayQueue.Count > 0)
                    {
                        if (isWhileLog)
                        {
                            this.AddInfo($"下一站{this.NextSataion.Name}未取料...");
                            isWhileLog = false;
                        }

                        if (this.StateType == Core.StateType.Stoped) return;
                        Thread.Sleep(200);
                    }

                    isWhileLog = true;
                    while (this.NextSataion.IsGettingProduct)
                    {
                        if (isWhileLog)
                        {
                            this.AddInfo($"下一站{this.NextSataion.Name}正在取料...");
                            isWhileLog = false;
                        }

                        if (this.StateType == Core.StateType.Stoped) return;
                        Thread.Sleep(200);
                    }

                    this.AddInfo($"下一站{this.NextSataion.Name}取料完成！");

                    if (isCarrayHaveTray && !isVisionCheckHaveTray)
                    {
                        if (rtn)
                        {
                            if (rtn) rtn &= this._carryTrayModule.PutTray();
                            this.AddInfo($"{rtn}, 放料完成！");
                            if (rtn) rtn &= this._visonCheckModule.TrayMoveModule.CarryModule.HaveTray(out isVisionCheckHaveTray);
                        }
                    }

                    bool isPutOK = false;
                    if (rtn && isVisionCheckHaveTray)
                    {
                        if (!this.ShowYesNoMessageBox("贴膜前检测站料盘未放好，请人工确认！",
                           () => this._visonCheckModule.TrayMoveModule.CarryModule.IsTrayPutOK(out isPutOK) && isPutOK))
                        {
                            rtn = false;
                            return;
                        }


                        //放好后开始视觉检测
                        this.AddInfo($"{rtn}, 视觉检测开始！");
                        var noCheckProductList = CurrentTray?.Products.ToList().FindAll(p => !p.IsFrontChecked);
                        if (noCheckProductList != null)
                        {

                        }
                        else
                        {
                            List<Product> products = this._visonCheckModule.TrayMoveModule.GetProducts(true);
                            this.TrayQueue.Enqueue(this._visonCheckModule.TrayMoveModule.Tray.Clone());
                            this.CurrentTray = this.TrayQueue.Dequeue();
                            this.CurrentTray.Products.ToList().ForEach(p => p.IsHaveProduct = true);
                            noCheckProductList = this.CurrentTray.Products.ToList();
                        }

                        this.IsBusy = true;

                        if (this.IsOpenForeVisionCheck.Value)
                        {
                            isWhileLog = true;
                            //while (!this.NextSataion.IsGetProductCompleted)
                            //{
                            //    if (isWhileLog)
                            //    {
                            //        this.AddInfo($"等待下一站{this.NextSataion.Name}上料完成！");
                            //        isWhileLog = false;
                            //    }

                            //    if (this.StateType == Core.StateType.Stoped) return;
                            //    Thread.Sleep(200);
                            //}

                            rtn &= this._visonCheckModule.BeforOutPutSet();
                            this.AddInfo($"{rtn}, 视觉检测数量{noCheckProductList.Count}");
                            for (int i = 0; i < noCheckProductList.Count; i++)
                            {
                                Product product = noCheckProductList[i];
                                if (rtn) rtn &= this._visonCheckModule.TrayMoveModule.MoveToByRowAndCol(product.ColIndex, product.RowIndex);
                                if (rtn)
                                {
                                    rtn &= this._visonCheckModule.VisionCheck(out bool isOK, out bool isOK1, out bool isOK2, product.RowIndex, product.ColIndex);
                                    this.AddInfo($"{rtn}, 视觉检结果：行：{product.RowIndex},列：{product.ColIndex},结果：{isOK}");
                                    product.IsFrontCheckOK = isOK;
                                    product.IsFrontCheckOK1 = isOK1;
                                    product.IsFrontCheckOK2 = isOK2;
                                    product.IsFrontChecked = true;

                                    this._machineParamModule.Yields.Value++;
                                    this._machineParamModule.PrevCheckYields.Value++;
                                    if (isOK)
                                    {
                                        this._machineParamModule.PrevCheckOKYields.Value++;
                                        this._machineParamModule.PrevCheckOKRata.Value = (this._machineParamModule.PrevCheckOKYields.Value / this._machineParamModule.PrevCheckYields.Value) * 100;
                                    }
                                    else
                                    {
                                        this._machineParamModule.NGYields.Value++;
                                        this._machineParamModule.PrevCheckNGYields.Value++;
                                    }
                                    moveProductIndex++;
                                }
                            }

                            if ((noCheckProductList.Count > 0) && (this.StateType == Core.StateType.Running))
                            {
                                float ngCount = noCheckProductList.Count(p => !p.IsFrontCheckOK);
                                float ngRate = (ngCount / (float)noCheckProductList.Count) * 100;
                                if (ngRate > this._visonCheckModule.NGAlarmThresholdPercentage.Value)
                                {
                                    this.ShowYesNoMessageBox($"预检NG比例超过设定值,目前NG比例：{ngRate}%，" +
                                        $"设定阈值：{this._visonCheckModule.NGAlarmThresholdPercentage.Value}%，目前NG数量：{ngCount}，" +
                                        $"请停机检查设备及检测算法参数是否异常，或联系工程师！");
                                }
                            }

                            //this._visonCheckModule.SaveAttachFilmOffsetData();
                            if (rtn) rtn &= this._visonCheckModule.AfterOutPutSet();
                        }
                        else
                        {
                            noCheckProductList.ForEach(p =>
                            {
                                p.IsFrontCheckOK = true;
                                p.IsFrontChecked = true;
                            });
                        }


                        var noCheckProductList1 = CurrentTray?.Products.ToList().FindAll(p => !p.IsFrontChecked);
                        if (rtn && (noCheckProductList1 == null || noCheckProductList1.Count == 0))
                        {
                            this.AddInfo($"{rtn}, 视觉检测完成！准备下料。");
                            bool isHavetray = false;


                            if (rtn) rtn &= this._transferTrayModule.IsHaveTray(out isHavetray);
                            if (rtn && isHavetray)
                            {
                                this._transferTrayModule.MoveWaittCarrayPosX();
                                bool isWhileLog1 = true;
                                bool isWhileLog2 = true;
                                bool isWhileLog3 = true;

                                while (true && rtn)
                                {
                                    if (this.StateType == Core.StateType.Stoped) return;
                                    Thread.Sleep(200);
                                    if (isWhileLog1)
                                    {
                                        this.AddInfo($"{rtn}, 移栽有料！");
                                        isWhileLog1 = false;
                                    }

                                    if (rtn) rtn &= this._transferTrayModule.IsHaveTray(out isHavetray);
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
                                                    this.AddInfo($"{rtn}, 下站({this.NextSataion.DisplayName})忙,等待中...");
                                                    isWhileLog3 = false;
                                                }

                                                if (this.StateType == Core.StateType.Stoped) return;
                                                Thread.Sleep(200);
                                            }
                                        }

                                        //hrj0821等待下一个工站取料完成
                                        break;
                                    }

                                }
                            }

                            if (rtn && !isHavetray)
                            {
                                this.AddInfo($"{rtn}, 移栽无料,准备下料！");
                                if (this.IsAutoRun.Value)
                                {
                                    isWhileLog = true;
                                    while (this.NextSataion.IsBusy)
                                    {
                                        if (isWhileLog)
                                        {
                                            this.AddInfo($"{rtn},下站({this.NextSataion.DisplayName})忙等待,等待中...");
                                            isWhileLog = false;
                                        }

                                        if (this.StateType == Core.StateType.Stoped) return;
                                        Thread.Sleep(200);
                                    }

                                    this.IsPuttingProduct = true;
                                    if (rtn) rtn &= this._transferTrayModule.PutTray();
                                    this.IsPutProductCompleted = true;

                                    this.AddInfo($"{rtn}, 移栽放料完成！");

                                    if (rtn)
                                    {
                                        this.NextSataion.TrayQueue.Enqueue(this.CurrentTray);
                                        this.CurrentTray = null;
                                    }

                                    this.IsBusy = false;
                                }
                            }

                            if (this._feedModule.IsManualStopFeed)
                            {
                                while (true)
                                {
                                    if (this.StateType == Core.StateType.Stoped)
                                    {
                                        this._feedModule.IsManualStopFeed = false;
                                        return;
                                    }

                                    Thread.Sleep(200);
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("治具上未检测到料盘，请检查检测料盘传感器！");
                    }
                }

                isWhileLog = true;

                Task.WaitAll(tasks.ToArray());
                //while (isFeeding)
                //{
                //    if (isWhileLog)
                //    {
                //        this.AddInfo($"{rtn},等待上料仓上料完成！");
                //        isWhileLog = false;
                //    }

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

                this._visonCheckModule.AfterOutPutSet();
            }
        }

        public bool VisionModelAndCarrayTrayHaveTray(out bool ishaveTray)
        {
            ishaveTray = false;
            bool rtn = true;
            bool isVisionCheckModuleHaveTray = false, isCarrayTrayHaveTray = false;
            if (rtn) rtn &= this.VisionCheckModule.TrayMoveModule.CarryModule.HaveTray(out isVisionCheckModuleHaveTray);
            if (rtn) rtn &= this.CarryTrayModule.IsHaveTray(out isCarrayTrayHaveTray);

            if (rtn)
                ishaveTray = isVisionCheckModuleHaveTray || isCarrayTrayHaveTray;
            return rtn;
        }

        public override bool IniHardware()
        {
            this.FeedModule = this.Modules.FirstOrDefault(m => m.Name == this.FeedModuleName) as FeedModule;
            this.ConveyModule = this.Modules.FirstOrDefault(m => m.Name == this.ConveyModuleName) as ConveyModule;
            this.CarryTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.CarryTrayModuleName) as CarryTrayModule;
            this.VisionCheckModule = this.Modules.FirstOrDefault(m => m.Name == this.VisionCheckModuleName) as VisionCheckModule;
            this.TransferTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.TransferTrayModuleName) as TransferTrayModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            this._productTrayModule = ModuleManager.Instance.GetModuleByName(productTrayModuleName) as TrayModule;
            this._filmTrayModule = ModuleManager.Instance.GetModuleByName(filmTrayModuleName) as TrayModule;
            this._visonCheckModule.TrayMoveModule.Tray = this._productTrayModule.Tray;

            _feedModule.Initialize();
            _conveyModule.Initialize();
            _carryTrayModule.Initialize();
            _visonCheckModule.Initialize();
            _transferTrayModule.Initialize();

            IDigitOutput a = DevicesManager.Instance.GetDeviceComponentbyName("贴前检测相机光源") as IDigitOutput;
            a.SetOutput(true);
            base.Initialize();
            return true;
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Feed);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Feed);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Feed, logType);
        }
    }
}