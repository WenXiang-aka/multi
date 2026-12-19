using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class GripperModule : HardwareModuleBase
    {
        public GripperModule() 
        {
            this.Name = "GripperModule";
            this.DisplayName = "夹爪/电缸模块";
        }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new GripperModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        private static readonly object _lockObj = new object();

        [Browsable(true)]
        [DisplayName("夹爪/电缸卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperCardNames",
            WindowTitle = "选择夹爪/电缸卡")]
        public string ServoGripperCardName { get; set; } = "ServoGripperCardBase0";

        [XmlIgnore]
        public ServoGripperCardBase ServoGripperCardCard { get; set; }

        [Browsable(true)]
        [DisplayName("夹爪/电缸名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperNames", WindowTitle = "选择夹爪/电缸")]
  
        public string GripperName { get; set; }

        [XmlIgnore]
        public ServoGripperBase ServoGripper { get; set; }

        public ParamDataItemBool Enble { get; set; } = new ParamDataItemBool() { Label = "启用", Value = true };

        [Browsable(true)]
        [DisplayName("附加位置个数")]
        public int ExPosNumb { get; set; } = 0;
        public MoveParam StretchPosMoveParam { get; set; }= new MoveParam();
        public PushParam StretchPosPushParam { get; set; } = new PushParam();

        public ParamDataItemEnum<EGripperMoveType> StretchMoveType { get; set; }= new ParamDataItemEnum<EGripperMoveType>() { Label="夹爪运动方式"};

       
        public MoveParam RetractPosMoveParam { get; set; } = new MoveParam();
        public PushParam RetractPosPushParam { get; set; } = new PushParam();
        public ParamDataItemEnum<EGripperMoveType> RetractMoveType { get; set; } = new ParamDataItemEnum<EGripperMoveType>() { Label = "缩回运动方式" };
       
        private bool _isStretchMoveAbs;
        [XmlIgnore]
        public bool IsStretchMoveAbs
        {
            get => _isStretchMoveAbs;
            set => UpdateProperty(ref _isStretchMoveAbs, value);
        }
        private bool _isStretchMoveePush;
        [XmlIgnore]
        public bool IsStretchMovePush
        {
            get => _isStretchMoveePush;
            set => UpdateProperty(ref _isStretchMoveePush, value);
        }
        private bool _isRetractMoveAbs;
        [XmlIgnore]
        public bool IsRetractMoveAbs
        {
            get => _isRetractMoveAbs;
            set => UpdateProperty(ref _isRetractMoveAbs, value);
        }

        private bool _isRetractMovePush;
        [XmlIgnore]
        public bool IsRetractMovePush
        {
            get => _isRetractMovePush;
            set => UpdateProperty(ref _isRetractMovePush, value);
        }

        public ObservableCollection<GripperPosParam> ExGripperPosParamCollection { get; set; } = new ObservableCollection<GripperPosParam>();

        public override bool Initialize()
        {
            StretchMoveType_ValueChanged(this.StretchMoveType.Value);
            RetractMoveType_ValueChanged(this.RetractMoveType.Value);
            this.StretchMoveType.ValueChanged += StretchMoveType_ValueChanged;
            this.RetractMoveType.ValueChanged += RetractMoveType_ValueChanged;
            foreach (var item in ExGripperPosParamCollection)
            {
                item.Initialize();
            }

            this.HardWaresAndParams.Params.Add(Enble);
            return base.Initialize();
        }



        private void StretchMoveType_ValueChanged(EGripperMoveType obj)
        {
            this.IsStretchMoveAbs = this.StretchMoveType.Value == EGripperMoveType.Abs;
            this.IsStretchMovePush = this.StretchMoveType.Value == EGripperMoveType.Push;
        }
        private void RetractMoveType_ValueChanged(EGripperMoveType obj)
        {
            this.IsRetractMoveAbs = this.RetractMoveType.Value == EGripperMoveType.Abs;
            this.IsRetractMovePush = this.RetractMoveType.Value == EGripperMoveType.Push;
        }

        public override bool Create()
        {
            if (this.ExPosNumb > 0)
            {
                for (int i = 0; i < this.ExPosNumb; i++)
                {
                    this.ExGripperPosParamCollection.Add(new GripperPosParam() { PosName = $"附加位置{i + 1}" });
                }
            }
               
            return base.Create();
        }

        public override bool IniHardware()
        {
            this.HardWaresAndParams.DeviceComponents.Clear();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == ServoGripperCardName);
                ServoGripperCardCard = device as ServoGripperCardBase;
                if (ServoGripperCardCard == null)
                    throw new ArgumentNullException(nameof(ServoGripperCardCard), "ServoGripperCardCard cannot be null.");

                var deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents;

                IDeviceComponent component = deviceComponents.FirstOrDefault(d => d.Name == GripperName);
                
                if (component != null)
                {
                    this.ServoGripper = component as ServoGripperBase;
                    this.HardWaresAndParams.DeviceComponents.Add(component);

                    foreach (var item in this.ExGripperPosParamCollection)
                    {
                        item.ServoGripper = this.ServoGripper;   
                    }
                }

            }

            return true;
        }

        private Stopwatch _sw = new Stopwatch();
        public bool GoHome()
        {
            lock (_lockObj)
            {
                this.AddInfo($"夹爪/电缸回零开始....");
                bool rtn = this.ServoGripper.Home();
                if (rtn) rtn &= this.ServoGripper.CheckHomeDone();
                return rtn;
                //System.Threading.Thread.Sleep(100);
                //_sw.Restart();

                //bool state = false;
                //while (_sw.ElapsedMilliseconds < 2000)
                //{
                //    if (this.ServoGripper.IsGoHomeDown())
                //        state = true;
                //}
                //_sw.Stop();
                //return rtn && state;
            }
        }

        private bool GripperMoveAbs(MoveParam moveParam)
        {
            lock (_lockObj)
            {
                this.AddInfo($"夹爪/电缸绝对运动开始....");
                bool rtn = this.ServoGripper.Move(moveParam.pos.Value, moveParam.velocity.Value, moveParam.acceleration.Value,
                    moveParam.MoveMode.Value, (float)moveParam.pos_band_mm.Value);
     
                return rtn;
            }
        }


        public bool Push(PushParam pushParam)
        {
            lock (_lockObj)
            {
                this.AddInfo($"夹爪/电缸推压运动开始....");
                return this.ServoGripper.Push(pushParam);
            }
        }
        public bool MoveToStretchPos(bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.IsStretchedPos(out bool isStretch) && isStretch)
            {
                this.AddInfo($"夹爪/电缸已伸出到位！");
                rtn = true;
                return rtn;
            }

            if (this.StretchMoveType.Value == EGripperMoveType.Abs)
                rtn = GripperMoveAbs(StretchPosMoveParam);
            else if (this.StretchMoveType.Value == EGripperMoveType.Push)
            {
                rtn = this.Push(this.StretchPosPushParam);
            }

            if (rtn && isCheckMotionDone) rtn = this.CheckMotionDone();
            return rtn;
        }
        public bool MoveToPos(MoveParam moveParam, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            rtn = GripperMoveAbs(moveParam);
            if (rtn && isCheckMotionDone) rtn = this.CheckMotionDone();
            return rtn;
        }

        public bool MoveToRelPos(double dis, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            this.AddInfo($"夹爪/电缸相对运动开始！");
            MoveParam moveParam = CloneHelper.DeepCopyXML(StretchPosMoveParam);
            this.ServoGripper.GetEncRule(out double currentPos);
            moveParam.pos.Value = currentPos + dis;
            rtn = MoveToPos(moveParam, isCheckMotionDone);
            return rtn;
        }

        public bool MoveToRetractPos(bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.IsRetractedPos(out bool isRestractPos) && isRestractPos)
            {
                this.AddInfo($"夹爪/电缸已缩回到位！");
                rtn = true;
                return rtn;
            }

            if (this.RetractMoveType.Value == EGripperMoveType.Abs)
                rtn = GripperMoveAbs(RetractPosMoveParam);
            else if (this.RetractMoveType.Value == EGripperMoveType.Push)
            {
                rtn = this.Push(this.RetractPosPushParam);
            }

            if (rtn && isCheckMotionDone) rtn = this.CheckMotionDone();

            return rtn;
        }

        public bool CheckMotionDone()
        {
            lock (_lockObj)
            {
                bool rtn= this.ServoGripper.CheckMotionDone();
                this.AddInfo(rtn, $"夹爪/电缸到位完成");
                return rtn;
            }
        }

        public GripperPosParam GetExGripperPosParam(int posIndex)
        {
            GripperPosParam gripperPosParam = null;
            if (posIndex >= 0 && posIndex < this.ExGripperPosParamCollection.Count)
            {
                gripperPosParam = this.ExGripperPosParamCollection[posIndex];
            }

            this.AddInfo(gripperPosParam != null, $"获取额外夹爪位置参数，Index：{posIndex + 1}，额外位置数量：{this.ExGripperPosParamCollection.Count}");
            return gripperPosParam;
        }

        public bool ExGripperPosMove(int posIndex, bool isCheckMotionDone = true)
        {
            lock (_lockObj)
            {
                bool rtn = false;
                GripperPosParam gripperPosParam = this.GetExGripperPosParam(posIndex);
                if (gripperPosParam != null)
                {
                    this.AddInfo($"夹爪额外位置[{gripperPosParam?.PosName}]运动开始，Index：{posIndex}");
                    rtn = gripperPosParam.MoveToPos(isCheckMotionDone);
                }

                return rtn;
            }
        }

        public bool IsStretchedPos(out bool isStretched)
        {
            bool rtn = false;
            lock (_lockObj)
            {
                isStretched = false;
                if (this.StretchMoveType.Value == EGripperMoveType.Abs)
                {
                    rtn = this.ServoGripper.GetEncRule(out double rule);
                    bool isInPos = false;
                    if (rtn) rtn = this.ServoGripper.IsInPos(this.StretchPosMoveParam.pos, this.StretchPosMoveParam.pos_band_mm, out isInPos);
                    if (rtn) isStretched = isInPos;
                }
                else
                {
                    if (this.RetractMoveType.Value == EGripperMoveType.Abs && this.StretchMoveType.Value == EGripperMoveType.Push)
                    {
                        bool isInPos = false;
                        rtn = this.ServoGripper.GetEncRule(out double rule);
                        if (rtn) rtn = this.ServoGripper.IsInPos(this.StretchPosPushParam.distance + rule,
                            this.StretchPosPushParam.pos_band_mm, out  isInPos);
                        if (rtn) isStretched = isInPos;
                    }
                }
            }

            this.AddInfo(rtn, $"夹爪/电缸伸出状态：{isStretched},模式{this.StretchMoveType.Value}");
            return rtn;
        }

        public bool IsRetractedPos(out bool isRetracted)
        {
            bool rtn = false;
            isRetracted = false;
            lock (_lockObj)
            {
                if (this.RetractMoveType.Value == EGripperMoveType.Abs)
                {
                    bool isInPos = false;
                    rtn = this.ServoGripper.GetEncRule(out double rule);
                    if (rtn) rtn = this.ServoGripper.IsInPos(this.RetractPosMoveParam.pos, this.RetractPosMoveParam.pos_band_mm, out isInPos);
                    if (rtn) isRetracted = isInPos;
                }
                else
                {
                    if (this.StretchMoveType.Value == EGripperMoveType.Abs && this.RetractMoveType.Value == EGripperMoveType.Push)
                    {
                        bool isInPos = false;
                        rtn = this.ServoGripper.GetEncRule(out double rule);
                        if (rtn) rtn = this.ServoGripper.IsInPos(this.RetractPosPushParam.distance + rule,
                            this.RetractPosPushParam.pos_band_mm, out isInPos);
                        if (rtn) isRetracted = isInPos;
                    }
                }

            }

            this.AddInfo(rtn, $"夹爪/电缸缩回状态：{isRetracted},模式{this.StretchMoveType.Value}");
            return rtn;
        }

        public bool GetServoGripperMoveStateState(out EGripperMoveStateType moveStateType)
        {
            return this.ServoGripper.GetMoveStatus(out moveStateType);
        }

        public bool ResetServoGripper()
        {
            lock (_lockObj)
            {
             
                bool rtn= this.ServoGripper.ClearError();
                this.AddInfo(rtn, $"夹爪/电缸复位完成");
                return rtn;
            }
        }

        public bool IsServoGripperAlarm(out AxisStatus axisStatus)
        {
            lock (_lockObj)
            {
                bool rtn = this.ServoGripper.GetAxisStatus(out axisStatus);

                this.AddInfo(rtn, $"夹爪/电缸报警状态{axisStatus}");
                return rtn;
            }
        }


    }

    public class GripperPosParam : NotifyPropertyChanged
    {
        private string _posName;
        public string PosName
        {
            get { return _posName; }
            set { UpdateProperty(ref  _posName, value); }
        }

        [XmlIgnore]
        public ServoGripperBase ServoGripper { get; set; }
        public bool Initialize()
        {
            MoveType_ValueChanged(this.MoveType.Value);
            this.MoveType.ValueChanged += MoveType_ValueChanged;
            this.MoveToCommand = new MethodCommand(() => { this.MoveToPos(); });
            this.GetCurrentPosCommand = new MethodCommand(() => { this.GetCurrentPos(); });
            return true;
        }

    

        public MoveParam PosMoveParam { get; set; } = new MoveParam();
        public PushParam PosPushParam { get; set; } = new PushParam();

        public ParamDataItemEnum<EGripperMoveType> MoveType { get; set; } = new ParamDataItemEnum<EGripperMoveType>() { Label = "运动方式", Value = EGripperMoveType.Abs };
        private bool _isMoveAbs;
        [XmlIgnore]
        public bool IsMoveAbs
        {
            get => _isMoveAbs;
            set => UpdateProperty(ref _isMoveAbs, value);
        }

        private bool _isMovePush;
        [XmlIgnore]
        public bool IsMovePush
        {
            get => _isMovePush;
            set => UpdateProperty(ref _isMovePush, value);
        }

        [XmlIgnore]
        public MethodCommand MoveToCommand { get; set; }

        [XmlIgnore]
        public MethodCommand GetCurrentPosCommand { get; set; }

        private void MoveType_ValueChanged(EGripperMoveType obj)
        {
            this.IsMoveAbs = this.MoveType.Value == EGripperMoveType.Abs;
            this.IsMovePush = this.MoveType.Value == EGripperMoveType.Push;
        }

        public bool MoveToRelPos(double dis, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            MoveParam moveParam = CloneHelper.DeepCopyXML(PosMoveParam);
            this.ServoGripper.GetEncRule(out double currentPos);
            moveParam.pos.Value += dis;
            rtn = MoveToPos(moveParam, isCheckMotionDone);
            return rtn;
        }

        public bool MoveToPos(MoveParam moveParam, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            rtn = GripperMoveAbs(moveParam);
            if (isCheckMotionDone) this.CheckMotionDone();
            return rtn;
        }

        public bool MoveToPos(bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.IsInPos(out bool isInPos) && isInPos)
            {
                rtn = true;
                return rtn;
            }

            if (this.MoveType.Value == EGripperMoveType.Abs)
                rtn = GripperMoveAbs(PosMoveParam);
            else if (this.MoveType.Value == EGripperMoveType.Push)
            {
                this.ServoGripper.Push(this.PosPushParam);
            }

            if (isCheckMotionDone && rtn) rtn = this.CheckMotionDone();

            return rtn;
        }

        private void GetCurrentPos()
        {
            if (ServoGripper.GetEncRule(out double rule))
            {
                if (this.MoveType.Value == EGripperMoveType.Abs)
                    this.PosMoveParam.pos.Value = rule;
            }
        }

        private bool IsInPos(out bool isInPos)
        {
            bool rtn = false;
            isInPos = false;
            if (this.MoveType.Value == EGripperMoveType.Abs)
            {
                rtn = this.ServoGripper.GetEncRule(out double rule);
                if (rtn) rtn = this.ServoGripper.IsInPos(this.PosMoveParam.pos, this.PosMoveParam.pos_band_mm, out isInPos);
            }

            return rtn;
        }

        private bool GripperMoveAbs(MoveParam moveParam)
        {
            return this.ServoGripper.Move(moveParam.pos.Value, moveParam.velocity.Value, moveParam.acceleration.Value,
                    moveParam.MoveMode.Value, (float)moveParam.pos_band_mm.Value);
        }

        private bool CheckMotionDone()
        {
            return this.ServoGripper.CheckMotionDone();
        }

        public bool GetServoGripperMoveStateState(out EGripperMoveStateType moveStateType)
        {
            return this.ServoGripper.GetMoveStatus(out moveStateType);
        }

        public bool ResetServoGripper()
        {
            return this.ServoGripper.ClearError();
        }

        public bool IsServoGripperAlarm()
        {
            this.ServoGripper.GetAxisStatus(out var status);
            return status.Alarm == true;
        }
    }
}
