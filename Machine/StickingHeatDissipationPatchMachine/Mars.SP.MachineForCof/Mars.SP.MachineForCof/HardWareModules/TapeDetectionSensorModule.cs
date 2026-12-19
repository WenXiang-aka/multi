using HandyControl.Tools.Converter;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class TapeDetectionSensorModule : HardwareModuleWithIO
    {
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
        [DisplayName("料头检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
           WindowTitle = "选择输入")]
        public string IsHaveProductInputName { get; set; }

        [Browsable(true)]
        [DisplayName("NG1检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
          WindowTitle = "选择输入")]
        public string NG1InputName { get; set; }

        [Browsable(true)]
        [DisplayName("NG2检测")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameList",
            WindowTitle = "选择输入")]
        public string NG2InputName { get; set; }

        [XmlIgnore]
        public IDigitInput IsHaveProductInput;
        [XmlIgnore]
        public IDigitInput NG1Input;
        [XmlIgnore]
        public IDigitInput NG2Input;

        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItemInt InspectIntervalTime { get; set; } = new ParamDataItemInt() { Label = "检测间隔时间（ms）", Value = 5, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItemInt ProductInputCount { get; set; } = new ParamDataItemInt() { Label = "产品计数", IsReadOnly = true, Min = 0 };
        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItemString NG1List { get; set; } = new ParamDataItemString { Label = "NG1列表", IsReadOnly = true };
        [ShowParameter(Category = CategoryCommon, Order = 6)]
        public ParamDataItemString NG2List { get; set; } = new ParamDataItemString { Label = "NG2列表", IsReadOnly = true };

        public List<bool> NG1ListBool = new List<bool>();

        public List<bool> NG2ListBool = new List<bool>();

        private ExclusiveTaskExecutor _exclusiveTaskExecutor = new ExclusiveTaskExecutor();

        public override bool IniHardware()
        {
            bool rtn = false;
            rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

                this.IsHaveProductInput = deviceComponents.FirstOrDefault(d => d.Name == this.IsHaveProductInputName && d is IDigitInput digitInput) as IDigitInput;
                this.NG1Input = deviceComponents.FirstOrDefault(d => d.Name == this.NG1InputName && d is IDigitInput digitInput) as IDigitInput;
                this.NG2Input = deviceComponents.FirstOrDefault(d => d.Name == this.NG2InputName && d is IDigitInput digitInput) as IDigitInput;

                this.HardWaresAndParams.DeviceComponents.Add(this.IsHaveProductInput);
                this.HardWaresAndParams.DeviceComponents.Add(this.NG1Input);
                this.HardWaresAndParams.DeviceComponents.Add(this.NG2Input);
            }

            return rtn;
        }
        public override bool Initialize()
        {
            bool rtn = false;
            rtn = base.Initialize();
            this.AddCommandAndParam(this._commands, _paramItems, "通用", CategoryCommon);
            return rtn;
        }

        private bool _isStopInspectFirstProduct = true;
        private bool _isInspectFirstProductCompleted = false;
        public bool InspectFirstProduct()
        {
            bool rtn = false;

            this._isStopInspectFirstProduct = false;
            this._isInspectFirstProductCompleted = false;
            while (true)
            {
                Thread.Sleep(InspectIntervalTime.Value);
                this.IsHaveProductInput.GetInput(out bool isHave);
                if (isHave)
                {
                    rtn = true;
                    break;
                }

                if (this.StateType == Core.StateType.Stoped || _isStopInspectFirstProduct)
                {
                    rtn = false;
                    break;
                }
            }

            _isInspectFirstProductCompleted = true;
           return rtn;
        }

        public bool StopInspectFirstProduct()
        {
            bool rtn = false;
            _isStopInspectFirstProduct = true;
            while (!_isInspectFirstProductCompleted)
            {
                Thread.Sleep(5);
            }

            return rtn;
        }

        public override void Stop()
        {
            base.Stop();
            //this.StopInspectFirstProduct();
        }

        public bool StartInspect()
        {
            this.ProductInputCount.Value = 0;
            this.NG1List.Value = string.Empty;
            this.NG2List.Value = string.Empty;
            this.NG1ListBool.Clear();
            this.NG2ListBool.Clear();
            bool rtn = false;
            _exclusiveTaskExecutor.StartAsync(async ct =>
            {
                await Task.Run(() =>
                {
                    bool isHaveProduct = false;
                    bool ng1 = false;
                    bool ng2 = false;
                    while (true)
                    {
                        ct.ThrowIfCancellationRequested();
                        Thread.Sleep(InspectIntervalTime.Value);
                        this.IsHaveProductInput.GetInput(out bool isHave);
                        if (isHave && !isHaveProduct)
                            this.ProductInputCount.Value++;
                        this.NG1Input.GetInput(out bool isNG1);
                        if (isNG1 && !ng1)
                        {
                            this.NG1ListBool.Add(isNG1);
                            NG1List.Value= string.Join(",", this.NG1ListBool.Select(b => b.ToString()).ToArray());
                        }
                          
                        this.NG2Input.GetInput(out bool isNG2);
                        if (isNG2 && !ng2)
                        {
                            this.NG2ListBool.Add(isNG2);
                            NG2List.Value = string.Join(",", this.NG2ListBool.Select(b => b.ToString()).ToArray());
                        }
                            
                        isHaveProduct = isHave;
                        ng1 = isNG1;
                        ng2 = isNG2;
                    }
                });
            });
            return rtn;
        }

        public bool StopInspect()
        {
            bool rtn = false;
            rtn = this._exclusiveTaskExecutor.TryStop();
            return rtn;
        }

        public bool DetecteProduect(out List<bool> bools)
        {
            bool rtn = true;
            bools = new List<bool>();
            this.ProductInputCount.Value = 0;
            bool isHave = false, isNG1 = false, isNG2 = false;
            rtn &= this.IsHaveProductInput.GetInput(out isHave);
            if (rtn) rtn &= this.NG1Input.GetInput(out isNG1);
            if (rtn) rtn &= this.NG2Input.GetInput(out isNG2);
            if (rtn)
            {
                bools.Add(isHave);
                this.ProductInputCount.Value = isHave ? 1 : 0;
                bools.Add(isNG1);
                NG1List.Value = isNG1.ToString();
                bools.Add(isNG2);
                NG2List.Value = isNG2.ToString();
            }
          
            return rtn;
        }

    }
}
