using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class RollingStation : HardwareStationBase
    {
        protected const string SelectRollingMode = nameof(SelectRollingMode);
        public RollingStation()
        {
            DisplayName = "滚压站";
            Name = "RollingStation";
        }

        public string UpperRollingModuleName = "UpperRollingModule";
        public string LowerRollingModuleName = "LowerRollingModule";
        [XmlIgnore]
        public RollingModule UpperRollingModule { get; set; }
        [XmlIgnore]
        public RollingModule LowerRollingModule { get; set; }

        //private RollingModule _upperModule;
        //private RollingModule _lowerModule;

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RollingStationDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        //[XmlIgnore]
        //public IEnumerable<RollingModule> RollingModules => Modules.OfType<RollingModule>();
        //public RollingModule GetRollingModule(string name) => RollingModules.FirstOrDefault(m => m.Name == name);

        [ShowParameter(Category = SelectRollingMode, Order = 1)]
        public ParamDataItemBool IsUpperRollingEnabled { get; set; } = new ParamDataItemBool { Label = "启用上滚压", Value = true };

        [ShowParameter(Category = SelectRollingMode, Order = 2)]
        public ParamDataItemBool IsLowerRollingEnabled { get; set; } = new ParamDataItemBool { Label = "启用下滚压", Value = true };

        private Tape Tape => StickFilmMachineStationManager.Instance.Tape;
        public override bool Create()
        {
            base.Create();

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();

            if (!HardWaresAndParams.Params.Contains(IsUpperRollingEnabled))
                HardWaresAndParams.Params.Add(IsUpperRollingEnabled);
            if (!HardWaresAndParams.Params.Contains(IsLowerRollingEnabled))
                HardWaresAndParams.Params.Add(IsLowerRollingEnabled);
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            //_upperModule = GetRollingModule("UpperRollingModule");
            //_lowerModule = GetRollingModule("LowerRollingModule");

            StickFilmMachineStationManager.Instance.PreTapeMoveFunc -= Instance_PreTapeMoveFunc;
            StickFilmMachineStationManager.Instance.PreTapeMoveFunc += Instance_PreTapeMoveFunc;

            StickFilmMachineStationManager.Instance.FeedTapeEvent -= Instance_FeedTapeEvent;
            StickFilmMachineStationManager.Instance.FeedTapeEvent += Instance_FeedTapeEvent; ;
            return true;
        }

        private bool Instance_FeedTapeEvent()
        {
            bool rtn = true;
            rtn = AllVacuumBlowAndAllRollerRestract();
            if (rtn) rtn &= this.UpperRollingModule.GoToInstallTapePos();
            if (rtn) rtn &= this.LowerRollingModule.GoToInstallTapePos();

            return rtn;
        }

        private bool Instance_PreTapeMoveFunc()
        {
            return AllVacuumBlowAndAllRollerRestract();
        }

        private bool AllVacuumBlowAndAllRollerRestract()
        {
            bool rtn = true;
            if (rtn) rtn &= UpperRollingModule.VacuumBlowAll(true, true);
            if (rtn) rtn &= UpperRollingModule.RollerRetractAll(true, true);

            if (rtn) rtn &= LowerRollingModule.VacuumBlowAll(true, true);
            if (rtn) rtn &= LowerRollingModule.RollerRetractAll(true, true);
            return rtn;
        }

        public override bool IniHardware()
        {
            this.UpperRollingModule = Modules.FirstOrDefault(m => m.Name == UpperRollingModuleName) as RollingModule;
            this.LowerRollingModule = Modules.FirstOrDefault(m => m.Name == LowerRollingModuleName) as RollingModule;
            return base.IniHardware();
        }
        public override bool PreDoAction()
        {
            bool result = true;
            if (IsUpperRollingEnabled.Value && UpperRollingModule != null)
            {
                result &= UpperRollingModule.SupportCylinder1 != null &&
                          UpperRollingModule.SupportCylinder2 != null &&
                          UpperRollingModule.RollerCylinder1 != null &&
                          UpperRollingModule.RollerCylinder2 != null;
                if (!result) throw new Exception($"{UpperRollingModule.DisplayName}硬件未就绪");
            }

            if (IsLowerRollingEnabled.Value && LowerRollingModule != null)
            {
                result &= LowerRollingModule.SupportCylinder1 != null &&
                          LowerRollingModule.SupportCylinder2 != null &&
                          LowerRollingModule.RollerCylinder1 != null &&
                          LowerRollingModule.RollerCylinder2 != null;
                if (!result) throw new Exception($"{LowerRollingModule.DisplayName}硬件未就绪");
            }
            return result;
        }

        public override bool GetIsImmediatelyBusy()
        {
            if (this.IsBusy) return true;

            FPC fpc1 = null;
            FPC fpc2 = null;
            fpc1 = this.Tape.GetFPCRoll1;
            fpc2 = this.Tape.GetFPCRoll2;
            if (fpc1 != null && fpc1.IsAttachedUp && !fpc1.IsRolledUp && IsUpperRollingEnabled.Value)
            {
                this.IsBusy = true;
                return true;
            }
          
            if (fpc1 != null && fpc1.IsAttachedDown && !fpc1.IsRolledDown && IsLowerRollingEnabled.Value)
            {
                this.IsBusy = true;
                return true;
            }
          
            if (fpc2 != null && fpc2.IsAttachedUp && !fpc2.IsRolledUp && IsUpperRollingEnabled.Value)
            {
                this.IsBusy = true;
                return true;
            }

            if (fpc2 != null && fpc2.IsAttachedDown && !fpc2.IsRolledDown && IsLowerRollingEnabled.Value)
            {
                this.IsBusy = true;
                return true;
            }

            return false;
        }

        public override bool Action(bool isContinual = false)
        {
            this.IsBusy = false;
            bool rtn = true;
            //try
            //{
            FPC fpc1 = null;
            FPC fpc2 = null;
            if (this.IsAutoRun.Value)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return rtn = false;

                    fpc1 = this.Tape.GetFPCRoll1;
                    fpc2 = this.Tape.GetFPCRoll2;
                    if (fpc1 != null && fpc1.IsAttachedUp && !fpc1.IsRolledUp && IsUpperRollingEnabled.Value) break;
                    if (fpc1 != null && fpc1.IsAttachedDown && !fpc1.IsRolledDown && IsLowerRollingEnabled.Value) break;

                    if (fpc2 != null && fpc2.IsAttachedUp && !fpc2.IsRolledUp && IsUpperRollingEnabled.Value) break;
                    if (fpc2 != null && fpc2.IsAttachedDown && !fpc2.IsRolledDown && IsLowerRollingEnabled.Value) break;

                    Thread.Sleep(200);
                }
            }

            this.IsBusy = true;

            bool fpc1IsRollingUp = false;
            bool fpc1IsRollingDown = false;

            bool fpc2IsRollingUp = false;
            bool fpc2IsRollingDown = false;
            if (fpc1 != null)
            {
                fpc1IsRollingUp = this.UpperRollingModule.IsLeftEnabled.Value && fpc1.IsAttachedUp && IsUpperRollingEnabled.Value;
                fpc1IsRollingDown = this.LowerRollingModule.IsLeftEnabled.Value && fpc1.IsAttachedDown && IsLowerRollingEnabled.Value;
            }
            else
            {
                fpc1IsRollingUp = this.UpperRollingModule.IsLeftEnabled.Value && IsUpperRollingEnabled.Value;
                fpc1IsRollingDown = this.LowerRollingModule.IsLeftEnabled.Value && IsLowerRollingEnabled.Value;
            }

            if (fpc2 != null)
            {
                fpc2IsRollingUp = this.UpperRollingModule.IsRightEnabled.Value && fpc2.IsAttachedUp && IsUpperRollingEnabled.Value;
                fpc2IsRollingDown = this.LowerRollingModule.IsRightEnabled.Value && fpc2.IsAttachedDown && IsLowerRollingEnabled.Value;
            }
            else
            {
                fpc2IsRollingUp = this.UpperRollingModule.IsRightEnabled.Value && IsUpperRollingEnabled.Value;
                fpc2IsRollingDown = this.LowerRollingModule.IsRightEnabled.Value && IsLowerRollingEnabled.Value;
            }


            bool isLowerRollingExecuted = false;
            if (IsUpperRollingEnabled.Value && UpperRollingModule != null)
            {
                rtn = UpperRollingModule.RetractSupport(true, true);
                if (rtn) rtn &= LowerRollingModule.AllCylindersRetract();
                if (rtn) rtn &= UpperRollingModule.RollerRetractAll(true, true);

                if (rtn)
                {
                    var supportMove = Task.Run(() => LowerRollingModule.GoToSupportPos());
                    var rollerMove = Task.Run(() => UpperRollingModule.GoToReadyPos());
                    rtn = supportMove.Result && rollerMove.Result;
                }

                if (rtn) rtn &= LowerRollingModule.SupportStretchAll(fpc1IsRollingUp, fpc2IsRollingUp);
                if (rtn) rtn &= LowerRollingModule.VacuumSuckAll(fpc1IsRollingUp, fpc2IsRollingUp);
                if (rtn) rtn &= UpperRollingModule.RollerStretchAll(fpc1IsRollingUp, fpc2IsRollingUp);

                if (rtn) rtn &= UpperRollingModule.ExecuteRollingCore(fpc1IsRollingUp, fpc2IsRollingUp);
            }
            if (rtn && IsLowerRollingEnabled.Value)
            {
                if (rtn) rtn &= LowerRollingModule.RetractSupport(true, true);
                if (rtn) rtn &= UpperRollingModule.AllCylindersRetract();
                if (rtn) rtn &= LowerRollingModule.RollerRetractAll(true, true);

                if (rtn)
                {
                    var supportMove = Task.Run(() => UpperRollingModule.GoToSupportPos());
                    var rollerMove = Task.Run(() => LowerRollingModule.GoToReadyPos());
                    rtn = supportMove.Result && rollerMove.Result;
                }

                if (rtn) rtn &= UpperRollingModule.SupportStretchAll(fpc1IsRollingDown, fpc2IsRollingDown);
                if (rtn) rtn &= UpperRollingModule.VacuumSuckAll(fpc1IsRollingDown, fpc2IsRollingDown);
                if (rtn) rtn &= LowerRollingModule.RollerStretchAll(fpc1IsRollingDown, fpc2IsRollingDown);

                if (rtn) rtn &= LowerRollingModule.ExecuteRollingCore(fpc1IsRollingDown, fpc2IsRollingDown);
                isLowerRollingExecuted = true;
            }

            RollingModule lastSupport = null;
            if (IsUpperRollingEnabled.Value && IsLowerRollingEnabled.Value)
            {
                lastSupport = UpperRollingModule;
            }
            else if (IsUpperRollingEnabled.Value)
            {
                lastSupport = LowerRollingModule;
            }
            else if (IsLowerRollingEnabled.Value)
            {
                lastSupport = UpperRollingModule;
            }

            if (lastSupport != null)
            {
                rtn &= lastSupport.RetractSupport(true, true);
            }

            bool mark1 = false;
            bool mark2 = false;
            if (rtn && isLowerRollingExecuted)
            {
                rtn &= LowerRollingModule.GoToMarkCheckPos();
                mark1 = LowerRollingModule.MarkSensor1?.GetInput(out bool v1) == true && v1;
                mark2 = LowerRollingModule.MarkSensor2?.GetInput(out bool v2) == true && v2;
            }

            if (rtn)
            {
                if (fpc1 != null)
                {
                    fpc1.IsRecheckedHaveOKDown = mark1;
                    fpc1.IsRecheckedHaveDownCompleted = true;
                    fpc1.IsRolledUp = true;
                    fpc1.IsRolledDown = true;
                }


                if (fpc2 != null)
                {
                    fpc2.IsRecheckedHaveOKDown = mark2;
                    fpc2.IsRecheckedHaveDownCompleted = true;
                    fpc2.IsRolledUp = true;
                    fpc2.IsRolledDown = true;
                }
            }


            this.StateType = rtn ? StateType.Idle : StateType.Error;

            if (rtn) this.IsBusy = false;

            return rtn;

            //}
            //catch (Exception ex)
            //{
            //    this.StateType = StateType.Error;
            //    AddError(ex.Message);
            //    try { LowerRollingModule?.RetractSupport(); } catch { }
            //    try { UpperRollingModule?.RetractSupport(); } catch { }
            //    Stop();
            //}
        }

        public void TestUpperRolling()
        {
            if (UpperRollingModule == null || LowerRollingModule == null) return;
            bool rtn = true;
            LowerRollingModule.Reset();
            UpperRollingModule.Reset();
            try
            {
                bool doLeft = UpperRollingModule.IsLeftEnabled.Value;
                bool doRight = UpperRollingModule.IsRightEnabled.Value;
                rtn = LowerRollingModule.ExecuteAsSupport(doLeft, doRight);
                if (rtn) rtn &= UpperRollingModule.ExecuteAsRoller(doLeft, doRight);
                LowerRollingModule.RetractSupport(true, true);
            }
            catch (Exception ex)
            {
                AddError(ex.Message);
                try { LowerRollingModule?.RetractSupport(true, true); } catch { }
                try { UpperRollingModule?.RetractSupport(true, true); } catch { }
            }
        }

        public void TestLowerRolling()
        {
            if (UpperRollingModule == null || LowerRollingModule == null) return;
            bool rtn = true;
            LowerRollingModule.Reset();
            UpperRollingModule.Reset();
            try
            {
                bool doLeft = LowerRollingModule.IsLeftEnabled.Value;
                bool doRight = LowerRollingModule.IsRightEnabled.Value;
                rtn = UpperRollingModule.ExecuteAsSupport(doLeft, doRight);
                if (rtn) rtn &= LowerRollingModule.ExecuteAsRoller(doLeft, doRight);
                UpperRollingModule.RetractSupport(true, true);
                if (rtn)
                {
                    LowerRollingModule.GoToMarkCheckPos();
                }
            }
            catch (Exception ex)
            {
                AddError(ex.Message);
                try { LowerRollingModule?.RetractSupport(true, true); } catch { }
                try { UpperRollingModule?.RetractSupport(true, true); } catch { }
            }
        }

        public override void Stop()
        {
            UpperRollingModule?.StopPressureMonitoring();
            UpperRollingModule?.StopPressureReading();
            LowerRollingModule?.StopPressureMonitoring();
            LowerRollingModule?.StopPressureReading();
            base.Stop();
        }
        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Process);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Process);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Process, logType);
        }
    }
}
