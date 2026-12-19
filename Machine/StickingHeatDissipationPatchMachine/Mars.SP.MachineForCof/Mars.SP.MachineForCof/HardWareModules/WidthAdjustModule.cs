using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Timers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Timer = System.Timers.Timer;

namespace Mars.SP.MachineForCof
{
    public class WidthAdjustModule : HardwareModuleWithAxis
    {
        protected const string CategoryCalibration = nameof(CategoryCalibration);
        protected const string CategoryConfig = nameof(CategoryConfig);
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new WidthAdjustModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("调宽轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames")]
        public string WidthAxisName { get; set; } = "WidthAxis";
        [XmlIgnore]
        public AxisBase WidthAxis { get; set; }

        private bool _isCalibrating;
        [XmlIgnore]
        public bool IsCalibrating
        {
            get => _isCalibrating;
            set => UpdateProperty(ref _isCalibrating, value);
        }

        public AxisPosCollection WidthAxisPos { get; set; }

        [ShowParameter(Category = CategoryCalibration, Order = 0)]
        public ParamDataItenNum MeasuredWidth { get; set; } = new ParamDataItenNum { Label = "测量宽度(mm)", Value = 0.0, DecimalPlaces = 2 };

        [ShowParameter(Category = CategoryConfig, Order = 1)]
        public ParamDataItenNum BasePosition { get; set; } = new ParamDataItenNum { Label = "基准位置(mm)", Value = 0.0, DecimalPlaces = 2 };
        [ShowParameter(Category = CategoryConfig, Order = 2)]
        public ParamDataItenNum BaseWidth { get; set; } = new ParamDataItenNum { Label = "基准宽度(mm)", Value = 0.0, DecimalPlaces = 2};
        [ShowParameter(Category = CategoryConfig, Order = 3)]
        public ParamDataItenNum TargetWidth { get; set; } = new ParamDataItenNum { Label = "目标宽度(mm)", Value = 0.0, DecimalPlaces = 2 };

        [ShowParameter(Category = CategoryConfig, Order = 4)]
        public ParamDataItenNum MinWidth { get; set; } = new ParamDataItenNum { Label = "最小宽度(mm)", Value = 0.0, DecimalPlaces = 2 };
        [ShowParameter(Category = CategoryConfig, Order = 5)]
        public ParamDataItenNum MaxWidth { get; set; } = new ParamDataItenNum { Label = "最大宽度(mm)", Value = 200.0, DecimalPlaces = 2 };

        
        public WidthAdjustModule()
        {
            DisplayName = "调宽模块";
            Name = "WidthAdjustModule";
        }
        public override bool Create()
        {
            base.Create();
            if (WidthAxisPos == null)
            {
                WidthAxisPos = new AxisPosCollection
                {
                    PosName = "调宽轴",
                    AxisNum = 1,

                };
            }
            if (WidthAxisPos.AxisList == null)
            {
                WidthAxisPos.AxisList = new ObservableCollection<AxisPos>();
            }
            if (WidthAxisPos.AxisList.Count == 0)
            {
                WidthAxisPos.AxisList.Add(new AxisPos
                {
                    AxisName = "Y",
                    Pos = 0
                });
            }
            WidthAxisPos.Vel = (float)VelParam.Value;
            WidthAxisPos.Acc = (float)(VelParam.Value / AccTimeParam.Value);
            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();
            if (WidthAxisPos != null && !HardWaresAndParams.AxisPosCollections.Contains(WidthAxisPos))
            {
                HardWaresAndParams.AxisPosCollections.Add(WidthAxisPos);
            }
            //var paramItems = new[] { BasePosition, BaseWidth, TargetWidth, MinWidth, MaxWidth };
            var paramItems = new[] { MinWidth, MaxWidth };
            foreach (var item in paramItems)
            {
                if (!HardWaresAndParams.Params.Contains(item))
                    HardWaresAndParams.Params.Add(item);
            }
            if (WidthAxis != null && WidthAxisPos != null && WidthAxisPos.AxisList.Count > 0)
            {
                WidthAxisPos.AxisList[0].Axis = WidthAxis;

                WidthAxisPos.Vel = (float)VelParam.Value;
                WidthAxisPos.Acc = (float)(VelParam.Value / AccTimeParam.Value);
            }
            return true;
        }
        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            if (Parent is HardwareStationBase && this.MotionCard != null)
            {
                try
                {
                    WidthAxis = (AxisBase)MotionCard.GetAxis(WidthAxisName);
                    if (WidthAxis == null)
                        throw new ArgumentNullException(nameof(WidthAxis), $"轴 {WidthAxisName} 未找到");
                    AddDeviceComponent(WidthAxis);

                }
                catch (Exception ex)
                {
                    Parent?.AddError($"调宽模块硬件初始化失败: {ex.Message}");
                    rtn = false;

                }
            }
            return rtn;
        }

        /// <summary>
        /// 开始标定
        /// </summary>
        public void StartCalibration()
        {
            IsCalibrating = true;

            if (WidthAxis?.GetEncRule(out double currentPos) == true && WidthAxisPos?.AxisList.Count > 0)
            {
                WidthAxisPos.AxisList[0].Pos = currentPos;
                BasePosition.Value = currentPos;
            }
            OnPropertyChanged(nameof(IsCalibrating));

        }
        /// <summary>
        /// 完成标定
        /// </summary>
        public bool CompleteCalibration()
        {
            if (MeasuredWidth.Value <= 0)
            {
                MessageBoxHelper.ShowMessage("请确认测量宽度值");
                return false;
            }

            BaseWidth.Value = MeasuredWidth.Value;

            IsCalibrating = false;
            OnPropertyChanged(nameof(IsCalibrating));
            MessageBoxHelper.ShowMessage($"标定完成 - 基准位置: {BasePosition.Value:F2}, 基准宽度: {BaseWidth.Value:F2}mm");
            return true;
        }
        /// <summary>
        /// 移动至目标宽度
        /// </summary>
        /// <returns></returns>
        public bool MoveToTargetWidth()
        {
            if (WidthAxis == null || BaseWidth.Value <= 0)
            {
                MessageBoxHelper.ShowMessage("请先初始化调宽轴或先完成标定(宽度须大于0)");
                return false;
            }

            if (TargetWidth.Value < MinWidth.Value || TargetWidth.Value > MaxWidth.Value)
            {
                MessageBoxHelper.ShowMessage($"目标宽度 {TargetWidth.Value:F2}mm 超出允许范围 [{MinWidth.Value:F2} ~ {MaxWidth.Value:F2}mm]");
                return false;
            }
            this.WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;

            double moveDistance = TargetWidth.Value - BaseWidth.Value;
            double targetPos = BasePosition.Value + moveDistance;

            this.StateType = Core.StateType.Running;

            bool rtn = this.MoveTo(WidthAxis, targetPos, false);
            if (rtn)
            {
                this.StateType = Core.StateType.Completed;
            }
            else
            {
                MessageBoxHelper.ShowError("调宽移动失败");
                this.StateType = Core.StateType.Error;
            }

            return rtn;
        }


        private void AddDeviceComponent(IDeviceComponent component)
        {
            if (component != null && !HardWaresAndParams.DeviceComponents.Contains(component))
            {
                HardWaresAndParams.DeviceComponents.Add(component);
            }
        }

    }
}
