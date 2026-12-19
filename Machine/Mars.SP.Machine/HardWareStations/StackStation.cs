/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  StackStation
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/19 16:04:33
 * 更新时间 :  2025/8/19 16:04:33
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shell;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class StackStation : HardwareStationBase
    {
        public StackStation()
        {
            //this.DemoUIBase = new StackStationDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new StackStationDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        private IModule _module;
        [XmlIgnore]
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
        }


        private CarryTrayModule _carryTrayModule = new CarryTrayModule();
        [XmlIgnore]
        public CarryTrayModule CarryTrayModule
        {
            get => this._carryTrayModule;
            set => UpdateProperty(ref this._carryTrayModule, value);
        }
        public string CarryTrayModuleName { get; set; } = "StackCarryTray";

        private ConveyModule _conveyModule = new ConveyModule();
        [XmlIgnore]
        public ConveyModule ConveyModule
        {
            get => this._conveyModule;
            set => UpdateProperty(ref this._conveyModule, value);
        }
        public string ConveyModuleName { get; set; } = "StackConveyModule";

        private StackerModule _stackerModule = new StackerModule();
        [XmlIgnore]
        public StackerModule StackerModule
        {
            get => this._stackerModule;
            set => this.UpdateProperty(ref this._stackerModule, value);
        }
        public string StackerModuleName { get; set; } = "StackerModule";

        public string RecheckTrayMoveModuleName = "RecheckTrayMoveModule";
        private TrayMoveModule _rechecktrayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule RecheckTrayMoveModule
        {
            get => this._rechecktrayModule;
            set => UpdateProperty(ref this._rechecktrayModule, value);
        }

        public override bool Create()
        {
            CarryTrayModuleCreate();
            ConveyModuleCreate();
            StackerModuleCreate();
            return base.Create();
        }

        private void ConveyModuleCreate()
        {
            ConveyModule.Parent = this;
            ConveyModule.Name = ConveyModuleName;
            ConveyModule.DisplayName = "传送模块";
            ConveyModule.MotionCardName = "MotionCard0";
            ConveyModule.AxisYName = "下料轨道轴";
            ConveyModule.SlowInputName = new IONameAndState() { Name = "下料到位传感器", State = true };
            ConveyModule.StopInputName = new IONameAndState() { Name = "下料到位传感器", State = true };
            ConveyModule.HaveTrayStates = new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "下料减速传感器", State = true },
                    new IONameAndState() { Name = "下料到位传感器", State = true },
                    new IONameAndState() { Name = "下料放料盘完成检测传感器", State = true },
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
            this.CarryTrayModule.AxisXName = "移载X3轴";
            this.CarryTrayModule.AxisYName = "下料Y轴";
            this.CarryTrayModule.AxisZName = "下料Z轴";
            this.CarryTrayModule.CylinderModule.IsCheckRetract.Value = true;
            this.CarryTrayModule.CylinderModule.IsCheckStretch.Value = true;
            this.CarryTrayModule.CylinderModule.StretchOutputStates =
                new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "下料抓手夹爪气缸_缩回", State = false },
                    new IONameAndState() { Name = "下料抓手夹爪气缸_伸出", State = true },
                };
            this.CarryTrayModule.CylinderModule.StretchInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "下料抓手夹爪气缸伸出到位", State = true } };
            this.CarryTrayModule.CylinderModule.RetractOutputStates =
                new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "下料抓手夹爪气缸_伸出", State = false },
                    new IONameAndState() { Name = "下料抓手夹爪气缸_缩回", State = true },
                };
            this.CarryTrayModule.CylinderModule.RetractInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "下料抓手夹爪气缸缩回到位", State = true } };
            this.CarryTrayModule.CarryHaveTrayStates =
                new List<IONameAndState>()
                {
                    new IONameAndState() { Name = "下料抓手料盘检测传感器", State = true } ,
                };
            this.CarryTrayModule.TrayPutOKStates =
                new List<IONameAndState>() {
                       new IONameAndState() { Name = "下料放料盘完成检测传感器", State = true } ,
                };
            this.CarryTrayModule.TakePosy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.CarryTrayModule.PutPosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            this.CarryTrayModule.Create();
            this.ModulesName.Add(CarryTrayModule.Name);
            this.Modules.Add(CarryTrayModule);
        }

        private void StackerModuleCreate()
        {
            StackerModule.Parent = this;
            StackerModule.Name = StackerModuleName;
            StackerModule.DisplayName = "堆料模块";
            StackerModule.MotionCardName = "MotionCard0";
            StackerModule.AxisZName = "下料升降轴";
            StackerModule.StackerFillInputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "下料收集上限传感器", State = true }, };
            StackerModule.StackerHaveTrayInputStates =
                 new List<IONameAndState>() { new IONameAndState() { Name = "下料到位传感器", State = true }, };
            StackerModule.Create();
            this.ModulesName.Add(StackerModule.Name);
            this.Modules.Add(StackerModule);
        }

        public override bool IniHardware()
        {
            this.CarryTrayModule = this.Modules.FirstOrDefault(m => m.Name == this.CarryTrayModuleName) as CarryTrayModule;
            this.ConveyModule = this.Modules.FirstOrDefault(m => m.Name == this.ConveyModuleName) as ConveyModule;
            this.StackerModule = this.Modules.FirstOrDefault(m => m.Name == this.StackerModuleName) as StackerModule;
            this.RecheckTrayMoveModule = this.Modules.FirstOrDefault(m => m.Name == this.RecheckTrayMoveModuleName) as TrayMoveModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            this._carryTrayModule.Initialize();
            this._conveyModule.Initialize();
            this._stackerModule.Initialize();

            base.Initialize();
            return true;
        }
        public override void DoAction(bool isContinual = false)
        {
            bool rtn = true;
            bool isWhileLog = false;

            try
            {
                if (this.StateType == Core.StateType.Running) return;
                //if (this.StateType != Core.StateType.Normal)
                {
                    base.DoActionOld();
                    bool isMoveTrayHaveTray = false;
                    bool isCarryHaveTray = false;
                    bool isConveyHaveTray = false;
                    bool isStackerHaveTray = false;
                    //if (rtn) rtn &= this._rechecktrayModule.CarryModule.HaveTray(out isMoveTrayHaveTray);
                    if (rtn) rtn &= this._carryTrayModule.IsHaveTray(out isCarryHaveTray);
                    if (rtn) rtn &= this._conveyModule.IsHaveTray(out isConveyHaveTray);
                    if (rtn) rtn &= this._stackerModule.IsHaveTray(out isStackerHaveTray);


                    if (!isCarryHaveTray && !isConveyHaveTray && !isStackerHaveTray)
                    {

                        if (this.IsAutoRun.Value)
                        {
                            isWhileLog = true;
                            while (this.TrayQueue.Count == 0)
                            {
                                if (isWhileLog)
                                {
                                    this.AddInfo("等待上一站给料...");
                                    isWhileLog = false;
                                }

                                if (this.StateType == Core.StateType.Stoped) return;
                                Thread.Sleep(200);
                            }
                        }

                        if (rtn) rtn &= this._rechecktrayModule.CarryModule.HaveTray(out isMoveTrayHaveTray);
                        if (rtn && !isMoveTrayHaveTray)
                        {
                            this.ShowErrMessageBox($"{rtn}{this.DisplayName},载具上没有Tary盘，请确认!");
                            rtn = false;
                            return;
                        }

                        if (rtn) rtn &= this._carryTrayModule.MoveTo(this._carryTrayModule.TakePosy);
                        if (rtn) this.PrevSataion.IsBusy = false;
                        if (rtn) rtn &= this._carryTrayModule.GetTray();
                        if (rtn && (this.TrayQueue.Count > 0))
                        {
                            this.CurrentTray = this.TrayQueue.Dequeue();
                            SaveAttachFilmAllData(this.CurrentTray);
                            SaveAttachFilmData(this.CurrentTray);
                        }
                          
                    }

                    if (rtn) rtn &= this._carryTrayModule.IsHaveTray(out isCarryHaveTray);
                    if (!isConveyHaveTray && isCarryHaveTray)
                    {
                        if (rtn) rtn = this._carryTrayModule.PutTray();
                    }

                    if (rtn) rtn &= this._conveyModule.IsHaveTray(out isConveyHaveTray);
                    if (isConveyHaveTray || isStackerHaveTray)
                    {
                        if (rtn) rtn = this._conveyModule.ConveyMoveSlowStop();
                    }


                    if (this.ShowYesNoMessageBox("下料盒已满,请下料！",
                        () => this._stackerModule.IsFilled(out bool stackerIsFill) && !stackerIsFill))
                    {
                        if (rtn) rtn &= this._stackerModule.IsHaveTray(out isStackerHaveTray);
                        if (rtn && isStackerHaveTray)
                            this._stackerModule.StackTray();
                    }
                    else
                    {
                        rtn = false;
                        return;
                    }

                    this.IsBusy = false;
                    if (rtn && isContinual) this.DoAction(isContinual);
                   
                }
            }
            catch (Exception ex)
            {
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
            }
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Stack);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Stack);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Stack, logType);
        }

        public void SaveAttachFilmAllData(Tray tray)
        {

            string fileName = LogHelper.Path + $"检测及贴膜数据汇总{DateTime.Now.ToString("MM_dd")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");

            if (!File.Exists(fileName))
            {
                logs.Add("开始时间,行数,列数,总数,预检数量,预检OK,预检NG,预检OK1,预检OK2,贴膜数量,复检数量,复检OK,复检NG,复检OK1,复检OK2,异常数量,预检良率%,复检良率%,总良率%");
            }

            if (tray?.Products?.Count > 0)
            {
                var prodcuts = tray.Products.ToList();
                int prevCount = prodcuts.FindAll(p => p.IsFrontChecked).Count;
                int prevOKCount = prodcuts.FindAll(p => p.IsFrontCheckOK).Count;
                int prevOK1Count = prodcuts.FindAll(p => p.IsFrontCheckOK1).Count;
                int prevOK2Count = prodcuts.FindAll(p => p.IsFrontCheckOK2).Count;

                int reCount = prodcuts.FindAll(p => p.IsRechecked).Count;
                int reOKCount = prodcuts.FindAll(p => p.IsBehindCheckOK).Count;
                int reOK1Count = prodcuts.FindAll(p => p.IsBehindCheckOK1).Count;
                int reOK2Count = prodcuts.FindAll(p => p.IsBehindCheckOK2).Count;

                int attachedCount = prodcuts.FindAll(p => p.IsAttached).Count;

                int ExceptionCount = prodcuts.FindAll(p => p.IsException).Count;

                double prevCheckOKRate = prevCount == 0 ? 0 : ((float)prevOKCount) / ((float)prevCount);

                double reCheckOKRate = prevCount == 0 ? 0 : ((float)reOKCount) / ((float)reCount);

                int AllOKCount = prodcuts.FindAll(p => p.IsBehindCheckOK && !p.IsException).Count;
                double AllOKRate = tray.Products.Count == 0 ? 0 : (float)AllOKCount / (float)tray.Products.Count;

                logs.Add($"{tray.CreateTime.ToString()},{tray.YNumb.Value},{tray.XNumb.Value},{tray.Products.Count}," +
                    $"{prevCount},{prevOKCount},{prevCount - prevOKCount},{prevOK1Count},{prevOK1Count}," +
                    $"{attachedCount}," +
                    $"{reCount},{reOKCount},{reCount - reOKCount},{reOK1Count},{reOK2Count},{ExceptionCount}," +
                    $"{prevCheckOKRate},{reCheckOKRate},{AllOKRate}");

                LogHelper.WriteFile(logs, fileName);
            }
        }

        public void SaveAttachFilmData(Tray tray)
        {

            string fileName = LogHelper.Path + $"检测及贴膜具体参数{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");

            if (!File.Exists(fileName))
            {
                logs.Add("行,列,是否有料,是否异常,预检完成,预检OK,预检OK1,预检OK2,贴膜完成,复检完成,复检OK,复检OK1,复检OK2,是否取出,是否更换OK");
            }

            if (tray?.Products?.Count > 0)
            {
                foreach (var item in tray?.Products)
                {
                    logs.Add($"{item.RowIndex},{item.ColIndex},{item.IsHaveProduct},{item.IsException}," +
                   $"{item.IsFrontChecked},{item.IsBehindCheckOK},{item.IsFrontCheckOK1},{item.IsFrontCheckOK2}," +
                   $"{item.IsAttached}," +
                   $"{item.IsRechecked},{item.IsBehindCheckOK},{item.IsBehindCheckOK1},{item.IsBehindCheckOK2}," +
                   $"{item.IsTakeOut},{item.IsChangedOK}") ;
                }


                LogHelper.WriteFile(logs, fileName);
            }
        }
    }
}