using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.MachineForCof
{
    public class TapeConveyStation : HardwareStationBase
    {
        public event Action ShowCamWindowEvent;
        public void ShowCamWindow() => ShowCamWindowEvent?.Invoke();

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public HWindow HWindow = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new TapeConveyStationDemoView(this);
                this.ShowCamWindow();
                return _demoUIBase;
            }

            set => _demoUIBase = value;
        }

        [Browsable(true)]
        public string ConveyTapeModuleName { get; set; } = "ConveyTapeModule";

        [XmlIgnore]
        public ConveyTapeModule ConveyTapeModule { get; set; }
        [Browsable(true)]

        public string TapeDetectionSensorModuleName { get; set; } = "TapeDetectionSensorModule";

        public TapeDetectionSensorModule TapeDetectionSensorModule { get; set; }
        [Browsable(true)]

        public string TapeLoadUnLoadDetectionModuleName { get; set; } = "TapeLoadUnLoadDetectionModule";

        [XmlIgnore]
        public TapeLoadUnLoadDetectionModule TapeLoadUnLoadDetectionModule { get; set; }

        [Browsable(true)]
        public string WidthAdjust1ModuleName { get; set; } = "InWidthAdjustModule";

        [XmlIgnore]
        public WidthAdjustModule WidthAdjust1Module { get; set; }
        [Browsable(true)]

        public string WidthAdjust2ModuleName { get; set; } = "OutWidthAdjustModule";

        [XmlIgnore]
        public WidthAdjustModule WidthAdjust2Module { get; set; }

        [Browsable(true)]
        [DisplayName("下压气缸列表名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderListModulesNameList",
              WindowTitle = "选气缸列表模块")]
        public string CylinderModuleListName { get; set; }

        [XmlIgnore]
        public CylinderListModule CylinderListModule { get; set; }

        private int _tapeMoveProductCount => (int)StickFilmMachineStationManager.Instance.TapeMoveProductCount;
        private double _moveActualDisParam => _tapeMoveProductCount * this.MoveDistanceParam.Value;
        private Tape Tape => StickFilmMachineStationManager.Instance.Tape;
        public TapeConveyStation()
        {
            this.Name = "TapeConveyStation";
        }

        public ParamDataItenNum MoveDistanceParam { get; set; } = new ParamDataItenNum() { Label = "移动距离", Value = 33.42, Min = 0 };
        public ParamDataItemInt MoveDisTimes { get; set; } = new ParamDataItemInt() { Label = "移动距离倍率", Min = 1, Value = 1 };
        public ParamDataItemInt MoveDisTestTimes { get; set; } = new ParamDataItemInt() { Label = "定长移动测试次数", Min = 1 };
        public ParamDataItemBool IsAfterMoveAdjust { get; set; } = new ParamDataItemBool() { Label = "移动后调整" };
        public ParamDataItemInt FirstProduct2PositionDis{ get; set; } = new ParamDataItemInt() { Label = "首件和定位产品偏移", Min = 1 };
        public ParamDataItenNum FirstProductOffset { get; set; } = new ParamDataItenNum() { Label = "首件偏移" };
        [XmlIgnore]
        public ParamDataItemBool IsFindFirstProduct { get; set; } = new ParamDataItemBool() { Label = "是否找首件", Value = true };
        public ParamDataItenNum FindFirstProductVelRate { get; set; } = new ParamDataItenNum() { Label = "首件移动速率", Min = 0.01, Value = 0.2 };
        public ParamDataItemBool IsCheckBuffer { get; set; } = new ParamDataItemBool() { Label = "缓存检查" };
        public ParamDataItemBool IsCheckNGProduct { get; set; } = new ParamDataItemBool() { Label = "检测NG" };
        public ParamDataItenNum ProductOffset { get; set; } = new ParamDataItenNum() { Label = "产品定位偏移", IsReadOnly = true };
        


        public override bool IniHardware()
        {
            this.ConveyTapeModule = Modules.FirstOrDefault(m => m.Name == ConveyTapeModuleName) as ConveyTapeModule;
            this.TapeDetectionSensorModule = Modules.FirstOrDefault(m => m.Name == TapeDetectionSensorModuleName) as TapeDetectionSensorModule;
            this.TapeLoadUnLoadDetectionModule = Modules.FirstOrDefault(m => m.Name == TapeLoadUnLoadDetectionModuleName) as TapeLoadUnLoadDetectionModule;
            this.CylinderListModule = Modules.FirstOrDefault(m => m.Name == CylinderModuleListName) as CylinderListModule;
            this.WidthAdjust1Module = Modules.FirstOrDefault(m => m.Name == WidthAdjust1ModuleName) as WidthAdjustModule;
            this.WidthAdjust2Module = Modules.FirstOrDefault(m => m.Name == WidthAdjust2ModuleName) as WidthAdjustModule;

            return base.IniHardware();
        }

        public override bool Action(bool isContinual = false)
        {
            bool rtn = true;

            while (true)
            {
                List<bool> bools = new List<bool>();
                foreach (var item in NextSataionList)
                {
                    StationBase stationBase = item as StationBase;
                    if (stationBase.GetIsImmediatelyBusy())
                    {
                        bools.Add(true);
                    }

                    if (!stationBase.IsStateNormal) bools.Add(true);
                }
                if (bools.Count == 0) break;
                if (this.StateType == Core.StateType.Stoped) break;
                Thread.Sleep(200);
            }
        

            //if (this.IsAutoRun.Value)
            //{
            //    rtn = this.WaitStationCompleted(() => { return this.GetNextStationListAnyIsBusy(); }, $"下站列表工作中，等待下站列表结束...");
            //}

            if (IsFindFirstProduct.Value || this.Tape.FPCCollection.Count == 0)
            {
                if (this.ShowYesNoMessageBox("是否找首件？"))
                {
                    this.Tape.FPCCollectionClear();
                    rtn = FindFirstProduct();
                    this.IsFindFirstProduct.Value = !rtn;

                    int num = this.FirstProduct2PositionDis.Value / this._tapeMoveProductCount;
                    int remainder = this.FirstProduct2PositionDis.Value % this._tapeMoveProductCount;
                    for (int i = 0; i < num; i++)
                    {
                        if (rtn) rtn &= this.MoveDistance(this.MoveDistanceParam.Value * this._tapeMoveProductCount);
                        this.DetecteProductAndRefershTape(this._tapeMoveProductCount);
                    }

                    if (remainder == 1)
                    {
                        if (rtn) rtn &= this.MoveDistance(this.MoveDistanceParam.Value);
                        this.DetecteProductAndRefershTape(1);
                    }
                }
                else
                    IsFindFirstProduct.Value = false;

                if (rtn) rtn &= this.PositioningProduct(HWindow);
            }
            else
            {
                if (_moveActualDisParam != 0) if (rtn) rtn &= this.MoveDistance(_moveActualDisParam);
            }

            if (rtn) rtn &= this.ConveyTapeModule.CheckIsProductAtPosition(HWindow);
            if (rtn)
            {
                DetecteProductAndRefershTape(this._tapeMoveProductCount);
            }
         
            return rtn;
        }

        private void DetecteProductAndRefershTape(int tapeMoveProductCount)
        {
            List<bool> ngList = new List<bool> { true, false, false };
            if (this.IsCheckNGProduct.Value)
            {
                bool isOK1 = this.TapeDetectionSensorModule.DetecteProduect(out ngList);
            }
           
            if (ngList.Count == 3)
            {
                for (int i = 0; i < tapeMoveProductCount; i++)
                {
                    FPC fPC1 = new FPC() { IsPreCheckOK = !ngList[i + 1] };
                    this.Tape.FPCCollection.Insert(0, fPC1);
                }
            }

            this.Tape.RemoveFPC();
        }

        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            this.HardWaresAndParams.Params.Add(MoveDistanceParam);
            this.HardWaresAndParams.Params.Add(MoveDisTimes);
            this.HardWaresAndParams.Params.Add(MoveDisTestTimes);
            this.HardWaresAndParams.Params.Add(IsAfterMoveAdjust);

            this.HardWaresAndParams.Params.Add(IsFindFirstProduct);
            this.HardWaresAndParams.Params.Add(FirstProduct2PositionDis);
            this.HardWaresAndParams.Params.Add(FirstProductOffset);
            this.HardWaresAndParams.Params.Add(FindFirstProductVelRate);

            this.HardWaresAndParams.Params.Add(IsCheckBuffer);
            this.HardWaresAndParams.Params.Add(IsCheckNGProduct);

            this.HardWaresAndParams.Params.Add(ProductOffset);
            

            StickFilmMachineStationManager.Instance.FeedTapeEvent -= Instance_FeedTapeEvent;
            StickFilmMachineStationManager.Instance.FeedTapeEvent += Instance_FeedTapeEvent;
            return base.Initialize();
        }

        private bool Instance_FeedTapeEvent()
        {
            bool rtn = false;
            rtn = this.CylinderListModule.RetractAll();
            if (rtn) rtn = ConveyTapeModule.CylinderUp();

            return rtn;
        }

        public override bool PreDoAction()
        {
            //this.WidthAdjust1Module.MoveToTargetWidth();
            //this.WidthAdjust2Module.MoveToTargetWidth();
            return base.PreDoAction();
        }


        public bool FindFirstProduct()
        {
            bool rtn = false;
            try
            {
                rtn = this.PrepareToMove();
                this.ConveyTapeModule.VelRate = (float)FindFirstProductVelRate.Value;
                if (rtn) rtn &= this.ConveyTapeModule.JogForward();
                if (rtn) rtn &= this.TapeDetectionSensorModule.InspectFirstProduct();


                this.ConveyTapeModule.Stop();
                this.TapeDetectionSensorModule.Stop();

                Thread.Sleep(1000);
                this.ConveyTapeModule.SlowMoveForward(this.FirstProductOffset.Value); 
                this.ConveyTapeModule.SlowMoveForward(this.FirstProductOffset.Value); 
                this.ConveyTapeModule.VelRate = 1f;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.ConveyTapeModule.VelRate = 1f;
                this.ConveyTapeModule.Stop();
                this.TapeDetectionSensorModule.Stop();
            }

            return rtn;
        }

        public bool MoveDistance(double distance)
        {
            bool rtn = false;
            if (distance == 0) return true;
            rtn = this.PrepareToMove();
            bool isCanMove = false;
            if (rtn)
            {
                if (this.IsCheckBuffer.Value)
                {
                    if (distance > 0)
                        rtn &= this.TapeLoadUnLoadDetectionModule.IsCanMoveForward(out isCanMove);
                    else
                        rtn &= this.TapeLoadUnLoadDetectionModule.IsCanMoveBackward(out isCanMove);
                }
            }

            if (rtn) rtn &= this.ConveyTapeModule.Move(distance);

            if (rtn)
            {
                if (this.IsAfterMoveAdjust.Value)
                {
                    this.GetProductOffsetAndAdjustMoveOffset(this.HWindow);
                }
                else
                {
                    this.GetProductOffset(this.HWindow);
                }
            }

            if (rtn) rtn &= this.CylinderListModule.StretchAll();
            return rtn;
        }


        public bool MoveTapeDistance(bool isForward)
        {
            bool rtn = false;
            double moveDis = MoveDistanceParam.Value * this.MoveDisTimes.Value;
            if (isForward) rtn = this.MoveDistance(moveDis);
            else rtn = this.MoveDistance(-moveDis);
            return rtn;
        }

        private List<double> doubles = new List<double>();
        public bool MovePosTest()
        {
            doubles.Clear();
            bool rtn = false;
            for (int i = 0; i < this.MoveDisTestTimes.Value; i++)
            {

                MoveTapeDistance(true);

                doubles.Add(StickFilmMachineStationManager.Instance.Attach1XOffset(HWindow));
                if (this.StateType == Core.StateType.Stoped) break;
                Thread.Sleep(1000);
            }

            this.AddInfo("Tape移动测试数据");
            foreach (var item in doubles)
            {
                this.AddInfo(item.ToString("F3"));
            }

            return rtn;
        }
        public double GetProductOffset(HWindow hWindow)
        {
            StickFilmMachineStationManager.Instance.PreTapePositioning();
            return this.ProductOffset.Value = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);
        }

        public void GetProductOffsetAndAdjustMoveOffset(HWindow hWindow)
        {
            double value = GetProductOffset(hWindow);
            AdjustMoveOffset(hWindow, value);
        }

        private void AdjustMoveOffset(HWindow hWindow, double value)
        {
            while (!value.Equals(double.NaN) && Math.Abs(value) > 0.2)
            {
                this.AddWarning($"拉料带误差超过0.2,{value:F3}");
                this.ConveyTapeModule.VelRate = 0.1f;
                this.ConveyTapeModule.SlowMoveForward(value);
                this.ConveyTapeModule.VelRate = 1f;
                value = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);
                if (this.StateType == Core.StateType.Stoped) break;

            }

            if (!value.Equals(double.NaN))
            {
                this.ProductOffset.Value = value;
                this.ConveyTapeModule.SetEncodeRule(-this.ProductOffset.Value);
            }

        }

        public bool PrepareToMove()
        {
            bool rtn = false;
            this.ConveyTapeModule.VelRate = 1;
            rtn = StickFilmMachineStationManager.Instance.IsPreTapeMoveOk;
            if (rtn) rtn &= this.CylinderListModule.RetractAll();
            return rtn;
        }

        public bool TapeJogForward()
        {
            bool rtn = false;
            rtn = this.PrepareToMove();
            bool isCanMove = true;
            if (this.IsCheckBuffer.Value)
                if (rtn) rtn &= this.TapeLoadUnLoadDetectionModule.IsCanMoveForward(out isCanMove);
            if (rtn && isCanMove) rtn &= this.ConveyTapeModule.JogForward();
            return rtn;
        }

        public bool TapeJogBackward()
        {
            bool rtn = false;
            rtn = this.PrepareToMove();
            bool isCanMove = true;
            if (this.IsCheckBuffer.Value)
                if (rtn) rtn &= this.TapeLoadUnLoadDetectionModule.IsCanMoveBackward(out isCanMove);
            if (rtn && isCanMove) rtn &= this.ConveyTapeModule.JogBack();
            return rtn;
        }

        public bool StopTapeJog()
        {
            this.ConveyTapeModule?.Stop();
            return true;
        }
        public bool PositioningProduct(HWindow hWindow)
        {

            this.HWindow = hWindow;
            bool rtn = true;
            rtn = this.PrepareToMove();
            if (rtn) rtn = StickFilmMachineStationManager.Instance.PreTapePositioning();
            double precision = 0.1;
            if (rtn)
            {
                this.ConveyTapeModule.VelRate = 0.1f;

                double attach1Xoffset = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);
                while (attach1Xoffset == double.NaN || Math.Abs(attach1Xoffset) > precision)
                {
                    if (this.StateType == Core.StateType.Stoped) { break; }
                    if (attach1Xoffset == double.NaN)
                    {
                        this.ConveyTapeModule.JogForward();
                        while (true)
                        {
                            if (this.StateType == Core.StateType.Stoped) { break; }
                            Thread.Sleep(500);
                            attach1Xoffset = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);
                            if (attach1Xoffset != double.NaN)
                            {
                                this.ConveyTapeModule.Stop();
                                Thread.Sleep(500);
                                break;
                            }
                            Thread.Sleep(100);
                        }

                    }

                    //数值太小，无法移动，后续做倍乘处理
                    if (Math.Abs(attach1Xoffset) < 0.2)
                    {
                        attach1Xoffset = 2 * attach1Xoffset;
                    }
             

                    rtn = this.ConveyTapeModule.SlowMoveForward(attach1Xoffset);
                    Thread.Sleep(500);
                    if (rtn) attach1Xoffset = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);

                }

                if (attach1Xoffset != double.NaN && Math.Abs(attach1Xoffset) <= precision)
                {
                    this.ConveyTapeModule.SetEncodeRule(attach1Xoffset);
                    this.ProductOffset.Value = attach1Xoffset;
                    rtn = true;
                }
                   
                else
                    rtn = false;
            }

            return rtn;
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.TapeConvey);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.TapeConvey);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.TapeConvey, logType);
        }
    }
}
