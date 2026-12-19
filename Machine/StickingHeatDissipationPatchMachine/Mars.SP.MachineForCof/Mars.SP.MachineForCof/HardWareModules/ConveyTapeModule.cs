using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class ConveyTapeModule : HardwareModuleWithAxis
    {
        protected const string CategoryGoForward = nameof(CategoryGoForward);
        protected const string CategoryGoBack = nameof(CategoryGoBack);
        private DemoUIBase _demoUIBase = null;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ModuleBaseWithCommandDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("入口滚轮气缸名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
        WindowTitle = "选择气缸模块")]
        public string InCylinderModuleName { get; set; }

        [Browsable(true)]
        [DisplayName("出口滚轮气缸名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
        WindowTitle = "选择气缸模块")]
        public string OutCylinderModuleName { get; set; }

        public CylinderModule InCylinderModule { get; set; }
        public CylinderModule OutCylinderModule { get; set; }

        [Browsable(true)]
        [DisplayName("入口滚轮高压输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
            WindowTitle = "选择输出")]
        public string InCylinderPressOutName { get; set; }

        [Browsable(true)]
        [DisplayName("出口滚轮高压输出")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
           WindowTitle = "选择输出")]
        public string OutCylinderPressOutName { get; set; }
        [XmlIgnore]
        public IDigitOutput InCylinderPressOutput { get; set; }
        [XmlIgnore]
        public IDigitOutput OutCylinderPressOutput { get; set; }
        [Browsable(true)]
        [DisplayName("入口滚轮轴")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string InConveyAxisName { get; set; }
        [Browsable(true)]
        [DisplayName("出口滚轮轴")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string OutConveyAxisName { get; set; }
        [Browsable(true)]
        [DisplayName("计数滚轮轴")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string ReEncodeAxisName { get; set; }
        [XmlIgnore]
        public IAxis InConveyAxis { get; set; }
        [XmlIgnore]
        public IAxis OutConveyAxis { get; set; }
        [XmlIgnore]
        public IAxis ReEncodeAxis { get; set; }

        [ShowParameter(Category = CategoryGoForward, Order = 3)]
        public ParamDataItenNum InConveyAxisGoForwardVel { get; set; } = new ParamDataItenNum() { Label = "入口滚轮前进速度(mm/s)", Value = 100, DecimalPlaces = 1, Min = 1 };
        [ShowParameter(Category = CategoryGoForward, Order = 4)]
        public ParamDataItenNum OutConveyAxisGoForwardVel { get; set; } = new ParamDataItenNum() { Label = "出口滚轮前进速度(mm/s)", Value = 100, DecimalPlaces = 1, Min = 1 };
        [ShowParameter(Category = CategoryGoForward, Order = 5)]
        public ParamDataItemBool IsInCylinderHeightPressGoForward { get; set; } = new ParamDataItemBool() { Label = "入口滚轮前进高压", Value = false };
        [ShowParameter(Category = CategoryGoForward, Order = 6)]
        public ParamDataItemBool IsOutCylinderHeightPressGoForward { get; set; } = new ParamDataItemBool() { Label = "出口滚轮前进高压", Value = true };
        [ShowParameter(Category = CategoryGoForward, Order = 7)]
        public ParamDataItemBool IsInCylinderGoUp { get; set; } = new ParamDataItemBool() { Label = "入口滚轮抬起", Value = true };

        [ShowParameter(Category = CategoryGoBack, Order = 7)]
        public ParamDataItenNum InConveyAxisGoBackVel { get; set; } = new ParamDataItenNum() { Label = "入口滚轮后退速度(mm/s)", Value = 100, DecimalPlaces = 1, Min = 1 };
        [ShowParameter(Category = CategoryGoBack, Order = 8)]
        public ParamDataItenNum OutConveyAxisGoBackVel { get; set; } = new ParamDataItenNum() { Label = "出口滚轮后退速度(mm/s)", Value = 100, DecimalPlaces = 1, Min = 1 };

        [ShowParameter(Category = CategoryGoBack, Order = 9)]
        public ParamDataItemBool IsInCylinderHeightPressGoBack { get; set; } = new ParamDataItemBool() { Label = "入口滚轮后退高压", Value = true };
        [ShowParameter(Category = CategoryGoBack, Order = 10)]
        public ParamDataItemBool IsOutCylinderHeightPressGoBack { get; set; } = new ParamDataItemBool() { Label = "出口滚轮后退高压", Value = false };
        [ShowParameter(Category = CategoryGoBack, Order = 11)]
        public ParamDataItemBool IsOutCylinderGoUp { get; set; } = new ParamDataItemBool() { Label = "出口滚轮抬起", Value = false };

        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItenNum EarlySlowDis { get; set; } = new ParamDataItenNum() { Label = "提前减速距离(mm)", Value = 5, DecimalPlaces = 1, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum EarlyForwordStopDis { get; set; } = new ParamDataItenNum() { Label = "向前提前停止距离(mm)", Value = 5, DecimalPlaces = 1, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum EarlyBackStopDis { get; set; } = new ParamDataItenNum() { Label = "向后提前停止距离(mm)", Value = 5, DecimalPlaces = 1, Min = 0 };

        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItenNum MoveDistance { get; set; } = new ParamDataItenNum() { Label = "移动距离(mm)", Value = 100, DecimalPlaces = 2, Min = 1 };
        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItenNum ThresholdStraighteningOffset{ get; set; } = new ParamDataItenNum() { Label = "拉直偏差阈值(mm)", Value = 1, DecimalPlaces = 2, Min = 1 };
        [ShowParameter(Category = CategoryCommon, Order = 6)]
        public ParamDataItemBool ProMoveClearZero { get; set; } = new ParamDataItemBool() { Label = "运动前清零" };
        [ShowParameter(Category = CategoryCommon, Order = 7)]
        public ParamDataItemBool AfterMoveSetAsOffset { get; set; } = new ParamDataItemBool() { Label = "运动后设置为偏差" };

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItemBool IsUseEncode { get; set; } = new ParamDataItemBool() { Label = "使用编码器", Value = true };

        [XmlIgnore]
        public float VelRate { get; set; } = 1.0f;
        public override bool Create()
        {
            return base.Create();
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

                this.InConveyAxis = deviceComponents.FirstOrDefault(d => d.Name == this.InConveyAxisName && d is IAxis axis) as IAxis;
                this.OutConveyAxis = deviceComponents.FirstOrDefault(d => d.Name == this.OutConveyAxisName && d is IAxis axis) as IAxis;
                this.ReEncodeAxis = deviceComponents.FirstOrDefault(d => d.Name == this.ReEncodeAxisName && d is IAxis axis) as IAxis;

                this.InCylinderPressOutput = deviceComponents.FirstOrDefault(d => d.Name == this.InCylinderPressOutName && d is IDigitOutput digitInput) as IDigitOutput;
                this.OutCylinderPressOutput = deviceComponents.FirstOrDefault(d => d.Name == this.OutCylinderPressOutName && d is IDigitOutput digitInput) as IDigitOutput;

                this.HardWaresAndParams.DeviceComponents.Add(this.InConveyAxis);
                this.HardWaresAndParams.DeviceComponents.Add(this.OutConveyAxis);
                this.HardWaresAndParams.DeviceComponents.Add(this.ReEncodeAxis);
                this.HardWaresAndParams.DeviceComponents.Add(this.InCylinderPressOutput);
                this.HardWaresAndParams.DeviceComponents.Add(this.OutCylinderPressOutput);

                rtn = this.InConveyAxis != null && this.OutConveyAxis != null && this.ReEncodeAxis != null
                    && this.InCylinderPressOutput != null && this.OutCylinderPressOutput != null;
                this.EncodeClearZero();
            }

            return rtn;
        }

        public override bool Initialize()
        {
            bool rtn = false;
            rtn = base.Initialize();
            this.HardwareModuleBaseList.Clear();
            this.InCylinderModule = ModuleManager.Instance.GetModuleByName(this.InCylinderModuleName) as CylinderModule;
            this.OutCylinderModule = ModuleManager.Instance.GetModuleByName(this.OutCylinderModuleName) as CylinderModule;
            this.HardwareModuleBaseList.Add(InCylinderModule);
            this.HardwareModuleBaseList.Add(OutCylinderModule);
            this.AddCommandAndParam(this._commands, _paramItems, "通用", CategoryCommon);
            this.AddCommandAndParam(this._commands, _paramItems, "前进参数", CategoryGoForward);
            this.AddCommandAndParam(this._commands, _paramItems, "后退参数", CategoryGoBack);
            return rtn;
        }

        public bool JogForward()
        {
            bool rtn = false;
            if (this.InConveyAxis != null && this.OutConveyAxis != null)
            {
                if (this.IsInCylinderGoUp.Value) rtn = this.InCylinderModule.Stretch();
                else rtn = this.InCylinderModule.Retract();
                if (rtn) rtn &= this.OutCylinderModule.Retract();
                if (rtn) rtn &= this.InCylinderPressOutput.SetOutput(IsInCylinderHeightPressGoForward.Value);
                if (rtn) rtn &= this.OutCylinderPressOutput.SetOutput(IsOutCylinderHeightPressGoBack.Value);
                if (rtn) rtn &= this.OutConveyAxis.Jog(OutConveyAxisGoForwardVel.Value * VelRate, Math.Abs(OutConveyAxisGoForwardVel.Value) * VelRate / this._accTime);
                if (!this.IsInCylinderGoUp.Value) if (rtn) rtn &= this.InConveyAxis.Jog(InConveyAxisGoForwardVel.Value * VelRate, Math.Abs(InConveyAxisGoForwardVel.Value * VelRate) / this._accTime);
            }

            return rtn;
        }

        double precision = 0.01;
        double slowVelRate = 10;
        public bool Move(double distance)
        {
            if (!this.IsUseEncode.Value)
            {
                Thread.Sleep(2000);
                return true;
            }

            this.Reset();
            bool rtn = false;
            if (distance == 0) return true;
            bool isForward = distance > 0;
            if (this.ProMoveClearZero.Value)
                this.EncodeClearZero();
            if (isForward)
            {
                rtn = this.MoveForward(distance);
            }
            else
            {
                rtn = this.MoveBack(distance);
            }

            return rtn;
        }

        public bool SlowMoveForward(double distance)
        {
            if (!this.IsUseEncode.Value)
            {
                Thread.Sleep(1000);
                return true;
            } 

            bool rtn = false;
            double precision = 0.02;
            if (Math.Abs(distance) <= precision) return true;
            this.Reset();
            this.ReEncodeAxis.SetEncRule(0);

            if (distance > 0)
            {
                if (this.InConveyAxis != null && this.OutConveyAxis != null)
                {
                    this.ReEncodeAxis.GetEncRule(out double currentRule);
                    double offset = distance - currentRule;
                    if (offset < 0)
                    {
                        rtn = false;
                        return rtn;
                    }

                    //this.ReEncodeAxis.SetEncRule(offset);
                    this.JogForward();

                    var task = Task.Run(() =>
                    {
                         precision = 0.1;
                        this.ReEncodeAxis.GetEncRule(out double current);


                        while (true)
                        {
                            if (this.StateType == Core.StateType.Stoped) break;
                            this.ReEncodeAxis.GetEncRule(out current);

                            double earlyStopStopOffsetTemp = offset - current - precision;
                            Debug.WriteLine($"当前停止距离{earlyStopStopOffsetTemp}");
                            if (earlyStopStopOffsetTemp < precision)
                            {
                                Debug.WriteLine($"当前停止最终偏差{earlyStopStopOffsetTemp}");
                                rtn = true;
                                this.Stop();

                                break;
                            }

                            Thread.Sleep(1);
                        }
                    });

                    task.Wait();

                }
            }
            else
            {

                if (this.InConveyAxis != null && this.OutConveyAxis != null)
                {
                    this.ReEncodeAxis.GetEncRule(out double currentRule);
                    double offset = distance + currentRule;
                    //this.ReEncodeAxis.SetEncRule(offset);
                    this.JogBack();

                    var task = Task.Run(() =>
                    {
                        this.ReEncodeAxis.GetEncRule(out double current);

                        while (true)
                        {
                            if (this.StateType == Core.StateType.Stoped) break;
                            this.ReEncodeAxis.GetEncRule(out current);


                            double earlyStopStopOffsetTemp = offset - current + precision;

                            Debug.WriteLine($"当前停止距离{earlyStopStopOffsetTemp}");
                            if (earlyStopStopOffsetTemp > 0)
                            {
                                Debug.WriteLine($"当前停止最终偏差{earlyStopStopOffsetTemp}");
                                rtn = true;
                                this.Stop();
                                break;
                            }

                            Thread.Sleep(1);
                        }
                    });

                    task.Wait();

                }

            }
            return rtn;
        }

        public bool MoveForward(double distance)
        {
            bool rtn = false;
            if (this.InConveyAxis != null && this.OutConveyAxis != null)
            {
                this.ReEncodeAxis.GetEncRule(out double currentRule);
                double offset = distance - currentRule;
                if (offset < 0)
                {
                    rtn = false;
                    return rtn;
                }

                //this.ReEncodeAxis.SetEncRule(offset);
                this.JogForward();

                var task = Task.Run(() =>
                {
                    double precision = 0.1;
                    bool isEarlySlow = false;
                    this.ReEncodeAxis.GetEncRule(out double current);

                    double earlySlowOffset = offset - EarlySlowDis.Value;
                    double earlyStopOffset = offset - EarlyForwordStopDis.Value;
                    double currentEarlySlowOffset = earlySlowOffset;
                    double earlyStopStopOffset = earlyStopOffset;
                    while (true)
                    {
                        if (this.StateType == Core.StateType.Stoped) break;
                        this.ReEncodeAxis.GetEncRule(out current);

                        double currentEarlySlowOffsetTemp = earlySlowOffset - current - precision;
                        Debug.WriteLine($"当前减速距离{currentEarlySlowOffsetTemp}");
                        if (!isEarlySlow && currentEarlySlowOffsetTemp < 0)
                        {
                            Debug.WriteLine($"当前减速最终偏差{currentEarlySlowOffsetTemp}");
                            double inSlowVel = VelRate * InConveyAxisGoForwardVel.Value / slowVelRate;
                            double outSlowVel = VelRate * OutConveyAxisGoForwardVel.Value / slowVelRate;
                            this.InConveyAxis.UpdateMovingSpeed(inSlowVel, inSlowVel / this._accTime, EMoveMode.Jog);
                            this.OutConveyAxis.UpdateMovingSpeed(outSlowVel, outSlowVel / this._accTime, EMoveMode.Jog);
                            isEarlySlow = true;
                        }

                        double earlyStopStopOffsetTemp = earlyStopOffset - current - precision;
                        Debug.WriteLine($"当前停止距离{earlyStopStopOffsetTemp}");
                        if (earlyStopStopOffsetTemp < precision)
                        {
                            Debug.WriteLine($"当前停止最终偏差{earlyStopStopOffsetTemp}");
                            rtn = true;
                            this.Stop();
                            if (this.AfterMoveSetAsOffset.Value)
                            {
                                Thread.Sleep(1000);
                                this.ReEncodeAxis.GetEncRule(out double current1);
                                this.ReEncodeAxis.SetEncRule(current1 - offset);
                            }
                              
                            break;
                        }

                        Thread.Sleep(1);
                    }
                });

                task.Wait();

            }

            return rtn;
        }

        public bool JogBack()
        {
            bool rtn = false;
            if (this.InConveyAxis != null && this.OutConveyAxis != null)
            {
                rtn = this.InCylinderModule.Retract();
                if (rtn)
                    if(this.IsOutCylinderGoUp.Value)rtn &= this.OutCylinderModule.Stretch();
                else rtn &= this.OutCylinderModule.Retract();
                if (rtn) rtn &= this.InCylinderPressOutput.SetOutput(IsInCylinderHeightPressGoBack.Value);
                if (rtn) rtn &= this.OutCylinderPressOutput.SetOutput(IsOutCylinderHeightPressGoBack.Value);
                if (!this.IsOutCylinderGoUp.Value) if (rtn) rtn &= this.OutConveyAxis.Jog(OutConveyAxisGoBackVel.Value * VelRate, Math.Abs(OutConveyAxisGoBackVel.Value * VelRate) / this._accTime);
                if (rtn) rtn &= this.InConveyAxis.Jog(InConveyAxisGoBackVel.Value * VelRate, Math.Abs(InConveyAxisGoBackVel.Value * VelRate) / this._accTime);
            }

            return rtn;
        }

        
        public bool MoveBack(double distance)
        {
            bool rtn = false;

            if (this.InConveyAxis != null && this.OutConveyAxis != null)
            {
                this.ReEncodeAxis.GetEncRule(out double currentRule);
                double offset = distance + currentRule;
                //this.ReEncodeAxis.SetEncRule(offset);
                this.JogBack();

                var task = Task.Run(() =>
                {
                    bool isEarlySlow = false;
                    this.ReEncodeAxis.GetEncRule(out double current);

                    double earlySlowOffset = offset + EarlySlowDis.Value;
                    double earlyStopOffset = offset + EarlyBackStopDis.Value;
                    double currentEarlySlowOffset = earlySlowOffset;
                    double earlyStopStopOffset = earlyStopOffset;
                    while (true)
                    {
                        if (this.StateType == Core.StateType.Stoped) break;
                        this.ReEncodeAxis.GetEncRule(out current);

                        double currentEarlySlowOffsetTemp = earlySlowOffset - current + precision;
                        Debug.WriteLine($"当前减速距离{currentEarlySlowOffsetTemp}");
                        if (!isEarlySlow && currentEarlySlowOffsetTemp > 0)
                        {
                            Debug.WriteLine($"当前减速最终偏差{currentEarlySlowOffsetTemp}");
                            double inSlowVel = VelRate * InConveyAxisGoBackVel.Value / slowVelRate;
                            double outSlowVel = VelRate * OutConveyAxisGoBackVel.Value / slowVelRate;
                            this.InConveyAxis.UpdateMovingSpeed(inSlowVel, inSlowVel / this._accTime, EMoveMode.Jog);
                            this.OutConveyAxis.UpdateMovingSpeed(outSlowVel, outSlowVel / this._accTime, EMoveMode.Jog);
                            isEarlySlow = true;
                        }

                        double earlyStopStopOffsetTemp = earlyStopOffset - current + precision;

                        Debug.WriteLine($"当前停止距离{earlyStopStopOffsetTemp}");
                        if (earlyStopStopOffsetTemp > 0)
                        {
                            Debug.WriteLine($"当前停止最终偏差{earlyStopStopOffsetTemp}");
                            rtn = true;
                            this.Stop();

                            if (this.AfterMoveSetAsOffset.Value)
                            {
                                Thread.Sleep(1000);
                                this.ReEncodeAxis.GetEncRule(out double current1);
                                this.ReEncodeAxis.SetEncRule(current1 - offset);
                            }

                            break;
                        }

                        Thread.Sleep(1);
                    }
                });

                task.Wait();

            }

            return rtn;
        }

        public bool EncodeClearZero()
        {
            return this.ReEncodeAxis.SetEncRule(0);
        }

        public bool SetEncodeRule(double pos )
        {
            return this.ReEncodeAxis.SetEncRule(pos);
        }

        public double Attachoffet;
        public double RecheckOffset;
        public bool CheckIsProductAtPosition(HWindow hWindow)
        {
            bool isAtPosition = true;
            Attachoffet = StickFilmMachineStationManager.Instance.Attach1XOffset(hWindow);
            RecheckOffset = StickFilmMachineStationManager.Instance.RecheckXOffset(hWindow);

            if (Attachoffet.Equals(double.NaN) || Attachoffet.Equals(double.NaN)) return true;

            if (ThresholdStraighteningOffset.Value < Math.Abs(Attachoffet) ||
                ThresholdStraighteningOffset.Value < Math.Abs(RecheckOffset) ||
                ThresholdStraighteningOffset.Value < Math.Abs(Attachoffet - RecheckOffset))
            {
                this.Parent.ShowErrMessageBox($"当前拉直偏差{Math.Abs(Attachoffet - RecheckOffset):F2}mm，在设定的阈值{ThresholdStraighteningOffset.Value}mm范围内");
                isAtPosition = false;
            }
            else
                isAtPosition = true;

            return isAtPosition;
        }


        [Buttonable("点动向前",Category =CategoryGoForward)]
        public void JogForwardForBtn()
        {
            this.Reset();
            this.VelRate = 1;
            this.JogForward();
        }

        [Buttonable("向前相对运动", Category = CategoryGoForward)]
        public void MoveForwardForBtn()
        {
            this.Reset();
            this.VelRate = 1;
            this.Move(this.MoveDistance.Value);
        }

        [Buttonable("点动向后", Category = CategoryGoBack)]
        public void JogBackForBtn()
        {
            this.Reset();
            this.VelRate = 1;
            this.JogBack();
        }

        [Buttonable("向后相对运动", Category = CategoryGoBack)]
        public void MoveBackForBtn()
        {
            this.Reset();
            this.VelRate = 1;
            this.Move(-this.MoveDistance.Value);
        }

      

        [Buttonable("停止", Category = CategoryGoBack)]
        public void StopJogForBtn()
        {
            this.Stop();
        }

        [Buttonable("编码器清零", Category = CategoryGoBack)]
        public void ClearEncodeForBtn()
        {
            this.Reset();
            this.ReEncodeAxis.SetEncRule(0);
        }

        [Buttonable("滚轮气缸下压", Category = CategoryCommon, Order = 11)]
        public void CylinderDownForBtn()
        {
            this.Reset();
            this.InCylinderModule.Retract();
            this.OutCylinderModule.Retract();
        }

        [Buttonable("滚轮气缸抬起", Category = CategoryCommon, Order = 12)]
        public void CylinderUpForBtn()
        {
            this.Reset();
            this.CylinderUp();
        }

        public bool CylinderUp()
        {
            bool rtn = false;
            rtn = this.InCylinderModule.Stretch();
            if (rtn) rtn &= this.OutCylinderModule.Stretch();
            return rtn;
        }


        public bool CylinderMoveUp()
        {
            bool rtn = false;
            if (this.InCylinderModule != null && this.OutCylinderModule != null)
            {
                rtn = this.InCylinderModule.Retract();
                if (rtn) rtn &= this.OutCylinderModule.Retract();
                if (rtn) rtn &= this.InCylinderPressOutput.SetOutput(false);
                if (rtn) rtn &= this.OutCylinderPressOutput.SetOutput(false);
            }
            return rtn;
        }
        public bool CylinderMoveDown()
        {
            bool rtn = false;
            if (this.InCylinderModule != null && this.OutCylinderModule != null)
            {
                rtn = this.InCylinderModule.Stretch();
                if (rtn) rtn &= this.OutCylinderModule.Stretch();
                if (rtn) rtn &= this.InCylinderPressOutput.SetOutput(true);
                if (rtn) rtn &= this.OutCylinderPressOutput.SetOutput(true);
            }
            return rtn;
        }
    }
}
