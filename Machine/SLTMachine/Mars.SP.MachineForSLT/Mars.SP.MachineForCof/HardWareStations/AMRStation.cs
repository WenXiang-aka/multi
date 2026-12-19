using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AMRStation : HardwareStationBase
    {
        public AMRStation()
        {
            this.Name = "AMRStation";
            this.DisplayName = "AMR取放料站";
        }

        private DemoUIBase _demoUIBase = null;


        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new AMRStationDemoView(this);
                else if (_demoUIBase is AMRStationDemoView view)
                    view.BindStation(this);

                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public override LogType LogType { get; set; } = LogType.AMRGet_Put;

        public string PositionTrayMoveModuleName = "PositionTrayMoveModule";
        [XmlIgnore]
        public PositionTrayMoveModule PositionTrayMoveModule;

        public string AGVFeedGetPutProductModuleName = "AGVFeedGetPutProductModule";
        [XmlIgnore]
        public AGVFeedGetPutProductModule AGVFeedGetPutProductModule;
        public string AGVOutFeedGetPutProductModuleName = "AGVOutFeedGetPutProductModule";
        [XmlIgnore]
        public AGVOutFeedGetPutProductModule AGVOutFeedGetPutProductModule;

        private IModule _module = null;

        [XmlIgnore]
        public IModule Module
        {
            get => _module;
            set => UpdateProperty(ref _module, value);
        }
        [XmlIgnore]
        public int RunTimes = 0;

        public override bool Create()
        {
            bool rtn = base.Create();

            SelectFirstModule();

            return rtn;
        }

        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }


            SelectFirstModule();

            return base.Initialize();
        }

        public override bool IniHardware()
        {
            this.PositionTrayMoveModule = Modules.FirstOrDefault(m => m.Name == this.PositionTrayMoveModuleName) as PositionTrayMoveModule;
            this.AGVFeedGetPutProductModule = Modules.FirstOrDefault(m => m.Name == this.AGVFeedGetPutProductModuleName) as AGVFeedGetPutProductModule;
            this.AGVOutFeedGetPutProductModule = Modules.FirstOrDefault(m => m.Name == this.AGVOutFeedGetPutProductModuleName) as AGVOutFeedGetPutProductModule;
            return base.IniHardware();
        }

        public ESLTTaskType CurrentTaskType { get; set; }

        private bool _isFLoadLUnLoadOneTime = false;

        public bool MoveToAGVAxisSafePos()
        {
            bool rtn = false;
            if (this.StateType != Core.StateType.Running)
            {
                this.AGVFeedGetPutProductModule.GantryGripperModule.Reset();
                this.AGVFeedGetPutProductModule.GetPutProductPosModule.Reset();
                rtn = this.AGVFeedGetPutProductModule.GantryGripperModule.RetractAllCylinder();
                if (rtn) rtn = this.AGVFeedGetPutProductModule.GetPutProductPosModule.MoveToSafePosxyz();
            }
            else
                this.ShowErrMessageBox("运行中，请停止运行后移动！");
          
            return rtn;
        }
        public override bool PreDoAction()
        {

            bool rtn = this.AGVFeedGetPutProductModule.GetPutProductPosModule.SafePosxyzr.CheckAxisPosCollectionInPos(1);
            if (!rtn)
            {
                this.ShowErrMessageBox("当前三轴不在安全位置，请手动移动到安全位置后重新启动");
                return rtn;
            }

            rtn=  this.AGVFeedGetPutProductModule.GantryGripperModule.CylinderListModule.IsRetractAll();
            if (!rtn)
            {
                this.ShowErrMessageBox("三轴气缸未在缩回位置!请手动缩回后重新启动");
                return false;
            }

            //if (rtn) rtn = this.AGVFeedGetPutProductModule.GetPutProductPosModule.MoveToSafePosxyz();

            this.CurrentTaskType = StickFilmMachineStationManager.Instance.CurrentTask.ESLTTaskType;
            if (this.CurrentTaskType == ESLTTaskType.Load)
            {
                if (rtn) rtn = this.AGVFeedGetPutProductModule.TransferRetract();
                rtn = this.AGVFeedGetPutProductModule.CheckTrayState();

            }
            else if (this.CurrentTaskType == ESLTTaskType.UnLoad)
            {
                if (rtn) rtn = this.AGVOutFeedGetPutProductModule.TransferStretch();
                this.AGVOutFeedGetPutProductModule.RefreshTrasferTrayProduct(false);
                rtn = this.AGVOutFeedGetPutProductModule.CheckTrayAndGripperState();
            }
            else if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad || this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
            {
                if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad && MessageBoxHelper.ShowYesNo("是否无限循环?"))
                {
                    this._isLoadTrayEmpty = false;
                    _isFLoadLUnLoadOneTime = false;
                }

                if (rtn) rtn = this.AGVOutFeedGetPutProductModule.TransferStretch();
                if (rtn) rtn = this.AGVFeedGetPutProductModule.TransferRetract();
                if (MessageBoxHelper.ShowYesNo("三轴上下料站，是否为初始状态?"))
                {
                    this.AGVFeedGetPutProductModule.GantryGripperModule.RefreshGripperProductIndexList();
                    this.AGVFeedGetPutProductModule.RefreshLoadTrayProduct(true);
                    this.AGVFeedGetPutProductModule.RefreshTrasferTrayProduct(false);
                    this.AGVOutFeedGetPutProductModule.GantryGripperModule.RefreshGripperProductIndexList();
                    this.AGVOutFeedGetPutProductModule.RefreshTrasferTrayProduct(false);
                    this.AGVOutFeedGetPutProductModule.RefreshUnLoadTrayProduct(false);
                }
                else
                {
                    rtn = this.AGVFeedGetPutProductModule.CheckTrayState();
                    rtn = this.AGVOutFeedGetPutProductModule.CheckTrayAndGripperState();
                }
            }

            if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad && MessageBoxHelper.ShowYesNo("先上后下？"))
            {
                this._isLoadTrayEmpty = false;
            }
            else
            {
                this._isLoadTrayEmpty = true;
                this.AGVOutFeedGetPutProductModule.RefreshUnLoadTrayProduct(false);
            }

            this.AGVFeedGetPutProductModule._isPostionTray = false;
            this.AGVOutFeedGetPutProductModule._isPostionTray = false;
            return rtn;
        }

        public override bool Action(bool isContinual)
        {
            bool rtn = true;
            if (this.CurrentTaskType == ESLTTaskType.Load)
            {
                if (rtn) rtn &= LoadProduct();
            }
            else if (this.CurrentTaskType == ESLTTaskType.UnLoad)
            {
                if (rtn) rtn &= UnLoadProduct();
            }
            else if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad)
            {

                if (this._isLoadTrayEmpty)
                {
                    if (rtn) rtn &= UnLoadProduct(_isFLoadLUnLoadOneTime);
                    if (!this._isFLoadLUnLoadOneTime && this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
                    {
                        this.AGVFeedGetPutProductModule.RefreshLoadTrayProduct(true);
                    }
                       
                    if (this._isFLoadLUnLoadOneTime && this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
                    {
                        this.StateType = Core.StateType.Stoped;
                        return rtn;
                    }

                    if (this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
                    {
                        RunTimes++;
                        LogHelper.Log($"运行次数{RunTimes}", LogType.Test);
                    }
                }
                else
                {
                    if (rtn) rtn &= LoadProduct(_isFLoadLUnLoadOneTime);
                    if (!this._isFLoadLUnLoadOneTime && this.AGVFeedGetPutProductModule.CheckLoadTrayNotHaveProduct())
                    {
                        this.AGVOutFeedGetPutProductModule.RefreshUnLoadTrayProduct(false);
                    }
                       
                }
            }
            else if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
            {
                rtn = FirstInsertLastPullOut();
            }

            return rtn;
        }



        private bool _isLoadTrayEmpty = false;

        private bool LoadProduct(bool isOneTime = true)
        {
            bool rtn = false;
            if (this.IsAutoRun)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    if (this.AGVFeedGetPutProductModule.CheckLoadTrasferTrayNotHaveAnyProduct() &&
                          this.AGVFeedGetPutProductModule.TransferCylinderModule.IsRetract(out bool isRestract) && isRestract)
                    {
                        break;
                    }

                    Thread.Sleep(200);
                }
            }
            else
            {
                this.AGVFeedGetPutProductModule._isPostionTray = false;
            }

            rtn = this.AGVFeedGetPutProductModule.TransferCylinderModule.Retract();
            if (rtn) rtn = this.AGVFeedGetPutProductModule.ClampCylinderModule.Retract();
            if (this.AGVFeedGetPutProductModule.FeedIOModule.CheckBeltIsHaveTray(out bool isBeltHaveTray) && isBeltHaveTray)
            {
                if (rtn && !this.AGVFeedGetPutProductModule._isPostionTray) rtn = this.AGVFeedGetPutProductModule.FeedIOModule.BeltLoadTray();

                //this.ShowInfoMessageBox("请手动将料摆好！");
            }
            else
                rtn = false;

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return false;

                int gripperListCount = this.AGVFeedGetPutProductModule.GantryGripperModule.GripperList.Count;
                if (gripperListCount > 0)
                {

                    //取料
                    for (int i = 0; i < gripperListCount; i++)
                    {
                        int gripperIndex = this.AGVFeedGetPutProductModule.GantryGripperModule.GripperList[i];
                        rtn = this.AGVFeedGetPutProductModule.PositionSourceTray();
                        if (rtn) this.AGVFeedGetPutProductModule._isPostionTray = true;
                        Product loadProduct = null;
                        if (gripperIndex >= 0)
                        {
                            loadProduct = this.AGVFeedGetPutProductModule.GetLoadTrayIsHaveProductByGripperIndex(gripperIndex);
                            if (loadProduct == null)
                            {
                                if (this.AGVFeedGetPutProductModule.CheckLoadTrayNotHaveProduct())
                                {
                                    this.ShowInfoMessageBox("Tray盘产品取料完成,请继续放Tray盘");//hrj 0804
                                    this.StateType = Core.StateType.Stoped;
                                    return false;
                                }
                            }

                            if (loadProduct != null)
                            {
                                int productIndex = loadProduct.Index - 1;
                                if (rtn) rtn &= this.AGVFeedGetPutProductModule.GetProduct(gripperIndex, productIndex);
                            }

                            if (rtn) loadProduct.IsHaveProduct = false;
                        }
                    }
                }

                //放料
                if (rtn)
                {
                    this.AGVFeedGetPutProductModule.GantryGripperModule.RefreshGripperProductIndexList();

                    foreach (var gripperIndex in this.AGVFeedGetPutProductModule.GantryGripperModule.GripperList)
                    {
                        if (this.AGVFeedGetPutProductModule.CheckTrasferLoadTrayAllHaveProduct())
                        {
                            if (this.IsAutoRun)
                            {
                                if (rtn) rtn = this.AGVFeedGetPutProductModule.TransferCylinderModule.Stretch();
                                this.IsPutProductCompleted = true;
                                return rtn;
                            }
                            else
                            {
                                this.AGVFeedGetPutProductModule.ClampCylinderModule.Stretch();

                                if (this.ShowYesNoMessageBox("中转Tray盘已放满！，手动拿走后继续！"))
                                {
                                    this.AGVFeedGetPutProductModule.TransferCylinderModule.Retract();
                                    this.AGVFeedGetPutProductModule.ClampCylinderModule.Stretch();
                                    this.AGVFeedGetPutProductModule.RefreshTrasferTrayProduct(false);
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }

                        Product loadTransferProduct = null;
                        if (gripperIndex >= 0)
                        {
                            loadTransferProduct = this.AGVFeedGetPutProductModule.GetTrasferLoadTrayIsNotHaveProductByGripperIndex(gripperIndex);

                            if (loadTransferProduct != null)
                            {
                                int productIndex = loadTransferProduct.Index - 1;
                                if (rtn) rtn &= this.AGVFeedGetPutProductModule.PutProduct(gripperIndex, productIndex);
                                if (rtn) loadTransferProduct.IsHaveProduct = true;
                            }
                            else
                            {
                                throw new Exception("找不到对应产品！请确认上料中转Tray盘,");
                            }
                        }
                    }

                    if (this.AGVFeedGetPutProductModule.CheckTrasferLoadTrayAllHaveProduct())
                    {
                        if (this.IsAutoRun)
                        {
                            this.AGVFeedGetPutProductModule.GetPutProductPosModule.MoveToSafePosxyz();
                            this.AGVFeedGetPutProductModule.TransferCylinderModule.Stretch();
                            if (rtn && this.AGVFeedGetPutProductModule.CheckLoadTrayNotHaveProduct())
                            {
                                this.AGVFeedGetPutProductModule._isPostionTray = false;
                                _isLoadTrayEmpty = true;
                                if (!this.IsAutoRun.Value) this.ShowInfoMessageBox("Tray盘产品取料完成!");//hrj 0804
                                if (isOneTime && this.CurrentTaskType == ESLTTaskType.Load)
                                    this.StateType = Core.StateType.Stoped;
                                return rtn;
                            }
                            else return rtn;
                        }
                        else
                        {
                            this.AGVFeedGetPutProductModule.TransferCylinderModule.Stretch();
                            this.ShowYesNoMessageBox("中转Tray盘已放满！，手动拿走后继续！");
                        }
                    }
                }

                if (rtn && this.AGVFeedGetPutProductModule.CheckLoadTrayNotHaveProduct())
                {
                    this.AGVFeedGetPutProductModule._isPostionTray = false;
                    _isLoadTrayEmpty = true;
                    if (!this.IsAutoRun.Value) this.ShowInfoMessageBox("Tray盘产品取料完成!");//hrj 0804
                    if (isOneTime && this.CurrentTaskType == ESLTTaskType.Load)
                        this.StateType = Core.StateType.Stoped;
                    return rtn;
                }
            }

            return rtn;
        }


        private bool UnLoadProduct(bool isOneTime = true)
        {
            bool rtn = false;

            if (this.IsAutoRun)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    if (this.AGVOutFeedGetPutProductModule.CheckTrasferTrayFullProduct() &&
                          this.AGVOutFeedGetPutProductModule.TransferCylinderModule.IsRetract(out bool isRestract) && isRestract)
                    {
                        break;
                    }

                    Thread.Sleep(200);
                }
            }
            else
            {
                this.AGVOutFeedGetPutProductModule._isPostionTray = false;
            }

          
            rtn = this.AGVOutFeedGetPutProductModule.TransferCylinderModule.Retract();

            if (this.CurrentTaskType != ESLTTaskType.FLoadLUnLoad)
            {
                if (this.AGVOutFeedGetPutProductModule.OutFeedIOModule.CheckBeltIsHaveTray(out bool isBeltHaveTray) && isBeltHaveTray)
                {
                    if (rtn && !this.AGVOutFeedGetPutProductModule._isPostionTray)
                    {
                        rtn = this.AGVOutFeedGetPutProductModule.OutFeedIOModule.BeltUnLoadTray();
                    }
                }
                else
                    rtn = false;
            }

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return false;
                if (this.AGVOutFeedGetPutProductModule.GantryGripperModule.GripperList.Count > 0)
                {
                    if (this.AGVOutFeedGetPutProductModule.GetTrasferTrayHaveProductNumb() < this.AGVOutFeedGetPutProductModule.GantryGripperModule.GripperList.Count)
                    {
                        if (this.IsAutoRun)
                        {
                            throw new Exception("中转Tray盘产品取料完成,夹爪还有空闲！");
                            this.StateType = Core.StateType.Stoped;
                            return false;
                        }
                        else
                        {
                            if (rtn) rtn = this.AGVOutFeedGetPutProductModule.ClampCylinderModule.Retract();
                            if (rtn && this.ShowYesNoMessageBox("中转Tray盘产品取料完成,请继续放产品!"))
                            {
                                this.AGVOutFeedGetPutProductModule.RefreshTrasferTrayProduct(true);
                                if (rtn) rtn = this.AGVOutFeedGetPutProductModule.ClampCylinderModule.Stretch();
                            }
                            else
                                return false;
                        }
                    }

                    rtn = this.AGVOutFeedGetPutProductModule.PositionTargetTray();

                    //取料
                    foreach (var gripperIndex in this.AGVOutFeedGetPutProductModule.GantryGripperModule.GripperList)
                    {

                        Product unloadTransferProduct = null;
                        if (gripperIndex >= 0)
                        {
                            unloadTransferProduct = this.AGVOutFeedGetPutProductModule.GetTrasferUnLoadTrayIsHaveProductByGripperIndex(gripperIndex);
                            if (unloadTransferProduct != null)
                            {
                                int productIndex = unloadTransferProduct.Index - 1;
                                if (rtn) rtn &= this.AGVOutFeedGetPutProductModule.GetProduct(gripperIndex, productIndex);
                                if (rtn) unloadTransferProduct.IsHaveProduct = false;
                            }
                        }
                    }
                }

                //放料
                if (rtn)
                {
                    this.AGVOutFeedGetPutProductModule.GantryGripperModule.RefreshGripperProductIndexList();
                    foreach (var gripperIndex in this.AGVOutFeedGetPutProductModule.GantryGripperModule.GripperList)
                    {
                        Product unloadProduct = null;
                        if (gripperIndex >= 0)
                        {
                            rtn = this.AGVOutFeedGetPutProductModule.PositionTargetTray();
                            if (rtn) this.AGVOutFeedGetPutProductModule._isPostionTray = true;
                            unloadProduct = this.AGVOutFeedGetPutProductModule.GetUnLoadTrayIsNotHaveProductByGripperIndex(gripperIndex);

                            if (unloadProduct != null)
                            {
                                int productIndex = unloadProduct.Index - 1;
                                if (rtn) rtn &= this.AGVOutFeedGetPutProductModule.PutProduct(gripperIndex, productIndex);
                                if (rtn) unloadProduct.IsHaveProduct = true;
                            }
                            else
                            {
                                if (this.CurrentTaskType != ESLTTaskType.FLoadLUnLoad)
                                {
                                    this.AGVOutFeedGetPutProductModule.OutFeedIOModule.BeltFlowOutTray();
                                }

                                if (this.IsAutoRun)
                                {
                                    throw new Exception("夹爪上还有产品，下料盘已满！");
                                    this.StateType = Core.StateType.Stoped;
                                    return false;
                                }
                                else
                                {
                                    if (this.ShowYesNoMessageBox("下料Tray盘已放满！手动拿走后继续！"))
                                    {
                                        this.AGVOutFeedGetPutProductModule.RefreshUnLoadTrayProduct(false);
                                    }
                                    else
                                    {
                                        this.StateType = Core.StateType.Stoped;
                                        return false;
                                    }
                                }
                            }
                        }
                    }

                    if (this.AGVOutFeedGetPutProductModule.CheckTrasferTrayNotHaveProduct())
                    {
                        if (rtn) rtn = this.AGVOutFeedGetPutProductModule.GetPutProductPosModule.MoveToSafePosxyz();
                        if (rtn) rtn = this.AGVOutFeedGetPutProductModule.TransferStretch();

                        if (this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
                        {
                            if (this.CurrentTaskType != ESLTTaskType.FLoadLUnLoad)
                            {
                                this.AGVOutFeedGetPutProductModule.OutFeedIOModule.BeltFlowOutTray();
                            }

                            if (isOneTime)
                            {
                                this.ShowYesNoMessageBox("下料已完成！");
                                if (this.CurrentTaskType == ESLTTaskType.UnLoad) 
                                    this.StateType = Core.StateType.Stoped;
                            }

                            _isLoadTrayEmpty = false;
                            return rtn;
                        }
                        else
                            return rtn;
                    }

                    if (this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
                    {
                        if (this.CurrentTaskType != ESLTTaskType.FLoadLUnLoad)
                        {
                            this.AGVOutFeedGetPutProductModule.OutFeedIOModule.BeltFlowOutTray();
                        }

                        if (isOneTime)
                        {
                            this.ShowYesNoMessageBox("下料已完成！");
                            if (this.CurrentTaskType == ESLTTaskType.UnLoad) 
                                this.StateType = Core.StateType.Stoped;
                        }

                        _isLoadTrayEmpty = false;
                        return rtn;
                    }
                }
            }

            return rtn;
        }

        public bool FirstInsertLastPullOut()
        {
            bool rtn = false;
            rtn = LoadProduct();

            if (rtn)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;
                    if (this.AGVFeedGetPutProductModule.CheckLoadTrasferTrayNotHaveAnyProduct() &&
                          this.AGVFeedGetPutProductModule.TransferCylinderModule.IsRetract(out bool isRestract) && isRestract)
                    {
                        break;
                    }

                    Thread.Sleep(200);
                }
            }

            if (rtn) rtn &= UnLoadProduct();


            if (this.AGVOutFeedGetPutProductModule.IsUnLoadTrayIsFullProduct())
            {
                RunTimes++;
                LogHelper.Log($"运行次数{RunTimes}", LogType.Test);
                this.AGVFeedGetPutProductModule.FeedIOModule.InFeedSidePushCylinderModule.Retract();
                this.StateType = Core.StateType.Stoped;
                return rtn;
            }

            return rtn;
        }

        private void SelectFirstModule()
        {
            if (Module != null)
                return;

            if (Modules == null || Modules.Count == 0)
                return;

            Module = Modules.FirstOrDefault();
        }


        public override void Stop()
        {
            this.AGVOutFeedGetPutProductModule._isPostionTray = false;
            this.AGVFeedGetPutProductModule._isPostionTray = false;
            this.AGVOutFeedGetPutProductModule.OutFeedIOModule.SidePushRetract() ;
            this.AGVFeedGetPutProductModule.FeedIOModule.SidePushRetract();
            base.Stop();
        }
    }

    public class AMRStationDemoView : DemoUIBaseS<AMRStation>
    {
        private ModulesView _modulesView = null;

        public AMRStationDemoView()
        {
            BuildView();
            Loaded += AMRStationDemoView_Loaded;
        }

        public AMRStationDemoView(AMRStation station) : this()
        {
            BindStation(station);
        }

        private void AMRStationDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            if (Station != null)
                BindStation(Station);
        }

        private void BuildView()
        {
            Grid root = new Grid();

            TabControl tabControl = new TabControl()
            {
                SelectedIndex = 0,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch
            };

            TabItem moduleTab = new TabItem()
            {
                Header = "模块"
            };

            _modulesView = new ModulesView()
            {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };

            moduleTab.Content = _modulesView;

            TabItem amrTab = new TabItem()
            {
                Header = "AMR取放料站"
            };

            Grid emptyGrid = new Grid();
            amrTab.Content = emptyGrid;

            tabControl.Items.Add(moduleTab);
            tabControl.Items.Add(amrTab);

            root.Children.Add(tabControl);

            this.Content = root;
        }

        public void BindStation(AMRStation station)
        {
            if (_modulesView == null || station == null)
                return;

            this.Station = station;
            this._station = station;
            this.DataContext = station;

            if (station.Module == null &&
                station.Modules != null &&
                station.Modules.Count > 0)
            {
                station.Module = station.Modules.FirstOrDefault();
            }

            _modulesView.SetBinding(
                ModulesView.StationProperty,
                new Binding()
                {
                    Source = station
                });

            _modulesView.SetBinding(
                ModulesView.ModulesProperty,
                new Binding("Modules")
                {
                    Source = station
                });

            _modulesView.SetBinding(
                ModulesView.ModuleProperty,
                new Binding("Module")
                {
                    Source = station,
                    Mode = BindingMode.TwoWay
                });
        }
    }
}