using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class AttachFilmSingleCamSingleSuckerModuleWithAAxis : AttachFilmSingleCamSingleSuckerModule
    {

        [Browsable(true)]
        [DisplayName("A轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
         WindowTitle = "选择轴")]
        public string AxisAName { get; set; }

        [XmlIgnore]
        protected IAxis _axisA;

        [Browsable(true)]
        [DisplayName("上光源控制")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
            WindowTitle = "选择IO")]
        public string UpLightControlOutputName { get; set; }
        [XmlIgnore]
        public DigitalOutputBase UpLightControlOutput { get; set; }

        [Browsable(true)]
        [DisplayName("下光源控制")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
           WindowTitle = "选择IO")]
        public string DownLightControlOutputName { get; set; }
        [XmlIgnore]
        public DigitalOutputBase DownLightControlOutput { get; set; }


        public AxisPosCollection AAxisPos { get; set; } = new AxisPosCollection() { PosName = "A轴位置", AxisNum = 1 };
        public AxisPosCollection AAxisTPFilmPos { get; set; } = new AxisPosCollection() { PosName = "A轴拍膜位置", AxisNum = 1 };
        public AxisPosCollection AAxisAttachFilmPos { get; set; } = new AxisPosCollection() { PosName = "A轴贴膜位置", AxisNum = 1 };
        public AxisPosCollection UpSafePosxyzr { get; set; } = new AxisPosCollection() { PosName = "上安全位置" };

        [ShowParameter(Category = CategoryTPProduct, Order = 106)]
        public ParamDataItenNum ProdutTPYMinPos { get; set; } = new ParamDataItenNum { Label = "产品拍照Y轴最小值", DecimalPlaces = 3 };
        protected MachineInitializationModuleForCof _machineInitializationModule => ModuleManager.Instance.MachineInitialization as MachineInitializationModuleForCof;
        protected AttachCOFStation _attachCOFStation => this.Parent as AttachCOFStation;

        [XmlIgnore]
        public bool IsPosSafe = false;

        [XmlIgnore]
        public bool IsRecheched = false;

        [XmlIgnore]
        public FPC CurrentFPC;

        public override bool Create()
        {
            bool result = true;
            base.Create();
            AAxisPos.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "A", Pos = 0 },
            };
            AAxisTPFilmPos.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "A", Pos = 0 },
            };
            AAxisAttachFilmPos.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "A", Pos = 0 },
            };

            UpSafePosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            return result;
        }

        public override bool IniHardware()
        {
            bool result = true;
            result = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (MotionCard != null)
            {
                this._axisA = (AxisBase)MotionCard.GetAxis(AxisAName);
                if (this._axisA != null)
                    this.HardWaresAndParams.DeviceComponents.Add(_axisA);

                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                this.UpLightControlOutput = deviceComponents.FirstOrDefault(c => c.Name == this.UpLightControlOutputName) as DigitalOutputBase;

                if (this.UpLightControlOutput != null) this.HardWaresAndParams.DeviceComponents.Add(this.UpLightControlOutput);

                this.DownLightControlOutput = deviceComponents.FirstOrDefault(c => c.Name == this.DownLightControlOutputName) as DigitalOutputBase;

                if (this.DownLightControlOutput != null) this.HardWaresAndParams.DeviceComponents.Add(this.DownLightControlOutput);
            }

            return result;
        }

        public override bool Initialize()
        {
            bool result = true;
            base.Initialize();
            this.AAxisPos.AxisList[0].Axis = this._axisA;
            this.AAxisTPFilmPos.AxisList[0].Axis = this._axisA;
            this.AAxisAttachFilmPos.AxisList[0].Axis = this._axisA;


            this.UpSafePosxyzr.AxisList[0].Axis = this.AxisX;
            this.UpSafePosxyzr.AxisList[1].Axis = this.AxisY;
            this.UpSafePosxyzr.AxisList[2].Axis = this.AxisZ;
            this.UpSafePosxyzr.AxisList[3].Axis = this.AxisR;

            this.HardWaresAndParams.AxisPosCollections.Add(AAxisPos);
            this.HardWaresAndParams.AxisPosCollections.Add(AAxisTPFilmPos);
            this.HardWaresAndParams.AxisPosCollections.Add(AAxisAttachFilmPos);
            this.HardWaresAndParams.AxisPosCollections.Add(UpSafePosxyzr);

            this.CamTPFilmPosxyzr.ProMoveCheckEvent += UpProMoveCheckEvent;
            this.CamTPProductPosxyzr.ProMoveCheckEvent += UpProMoveCheckEvent;
            this.AttachFilmPosxyr.ProMoveCheckEvent += UpProMoveCheckEvent;
            this.CheckAttachFilmPosxyzr.ProMoveCheckEvent += UpProMoveCheckEvent;
            this.UpSafePosxyzr.ProMoveCheckEvent += UpSafePosxyzr_ProMoveCheckEvent; ;
            this.IsPosSafe = false;
            return result;
        }

        public bool BaseInitialize()
        {
           return base.Initialize();
        }

        protected bool UpSafePosxyzr_ProMoveCheckEvent()
        {
            return CheckSafeUpPosAndAAxisTPFilmPos() || IsCheckIsInMiddleRegion();
        }

        protected bool UpProMoveCheckEvent()
        {
            return CheckSafeUpPosAndAAxisTPFilmPos();
        }

        protected bool IsCheckIsInMiddleRegion()
        {
            return this._machineInitializationModule.CheckIsInMiddleRegion(parantLogType);
        }
        protected bool InMiddleRegion() => this._machineInitializationModule.CheckIsInMiddleRegion(this._attachCOFStation.AttchLogType);
        protected LogType parantLogType => ((AttachCOFStation)this.Parent).AttchLogType;
        public override bool CameraTPFilm(bool isMove = true)
        {
            bool rtn = false;
            bool isSafety = true;
            if (isMove) isSafety = this.CheckSafeUpPosAndAAxisTPFilmPos();
            if (isSafety)
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(this.parantLogType);
            }

            if (rtn) rtn = base.CameraTPFilm(isMove);
            return rtn;
        }

   
        protected bool CheckAAxisPosCollectionInPos(AxisPosCollection axisPosCollection)
        {
            bool rtn = true;
            bool isInpos0_01mm = axisPosCollection.CheckAxisPosCollectionInPos();
            if (isInpos0_01mm)
            {
                return rtn;
            }
            else
            {
                if (axisPosCollection.CheckAxisPosCollectionInPos(1))
                    rtn = this.MoveTo(axisPosCollection);
                else
                    rtn = false;
            }

            return rtn;
        }
        public override bool AttachFilm()
        {
            bool rtn = false;
            if (this.CheckSafeUpPosAndAAxisTPFilmPos())
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(this.parantLogType);
            }

            if (rtn) rtn = base.AttachFilm();
            return rtn;

        }

        public bool BaseAttachFilm()
        {
            return base.AttachFilm();
        }

        protected bool CheckSafeUpPosAndAAxisTPFilmPos()
        {
            return this.CheckAAxisPosCollectionInPos(this.AAxisTPFilmPos) && _machineInitializationModule.CheckSafeUpPos(this._attachCOFStation.AttchLogType);
        }

        protected bool CheckSafeUpPos()
        {
            return _machineInitializationModule.CheckSafeUpPos(this._attachCOFStation.AttchLogType);
        }

        protected bool CheckSafeDownPos()
        {
            return _machineInitializationModule.CheckSafeDownPos(this._attachCOFStation.AttchLogType);
        }

        public override bool CameraTPProduct(bool isMove = true)
        {
            bool rtn = false;
            bool isSafety = true;
            if (isMove)
            {
                bool isInSafeDownPos = this.CheckSafeDownPos();
                if (isInSafeDownPos) isMove = false;
                if (isMove) isSafety = this.CheckSafeUpPosAndAAxisTPFilmPos() || isInSafeDownPos;
            }
         
            if (isSafety)
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(this.parantLogType);
            }

            if (rtn)
            {
                rtn = LightControl(false);
                bool isNeedMove = true;
                if (isMove) rtn = CameraTPProductIsNeedMove(out isNeedMove);
                else
                {
                    this.WaitYAxisMovePos();
                }

                rtn &= base.CameraTPProduct(isMove && isNeedMove);
            }

            return rtn;
        }

        public bool CameraTPProductIsNeedMove(out bool isNeedMove)
        {
            bool rtn = false;
            isNeedMove = false;
            bool isAxisYBusy = this.AxisY.IsBusy();
            double currentYAxisRule = 0;
            if (isAxisYBusy)
            {
                while (this.AxisY.IsBusy())
                {
                    if (this.StateType == Core.StateType.Stoped) break;

                    rtn = this.AxisY.GetEncRule(out currentYAxisRule);
                    isNeedMove = currentYAxisRule < this.ProdutTPYMinPos.Value;
                    if (!isNeedMove) break;
                    Thread.Sleep(100);
                }
            }

            rtn = this.AxisY.GetEncRule(out currentYAxisRule);
            isNeedMove = currentYAxisRule < this.ProdutTPYMinPos.Value;

            //if (isNeedMove && this.CheckSafeDownPos()) isNeedMove = false;
            return rtn;
        }

        public bool WaitYAxisMovePos()
        {
            bool rtn = true;
            double currentYAxisRule = 0;

            while (true)
            {
                if (this.StateType == Core.StateType.Stoped) break;

                rtn = this.AxisY.GetEncRule(out currentYAxisRule);
                if (currentYAxisRule > this.ProdutTPYMinPos.Value)
                    break;
                Thread.Sleep(100);
            }

            return rtn;
        }


        public bool MoveToProdutTPYMinPos()
        {
            //自动运行时，移动到大于ProdutTPYMinPos的位置，等待复检结束后
            return this.MoveTo(AxisY, this.ProdutTPYMinPos.Value + 5);
        }


        public override bool CamCheckAttach(bool isMove = true)
        {
            bool rtn = true;
            bool isSafety = true;

            if (isMove)
            {
                bool isInSafeDownPos = this.CheckSafeDownPos();
                if (isInSafeDownPos) isMove = false;
                if (isMove) isSafety = this.CheckSafeUpPosAndAAxisTPFilmPos() || isInSafeDownPos;
            }
           
            if (isSafety)
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(this.parantLogType);
            }

            if (rtn)
            {
                rtn = LightControl(true);
                bool isNeedMove = true;
                if (isMove) rtn = CameraTPProductIsNeedMove(out isNeedMove);
                else
                {
                    this.WaitYAxisMovePos();
                }

                if (rtn) rtn &= base.CamCheckAttach(isMove && isNeedMove);

                if (rtn && this.CurrentFPC != null)
                {
                    this.CurrentFPC.RecheckUpOffset = new Vision.Core.PointXYR(this.CheckAttachFilmOffset);
                }

                IsRecheched = true;
            }
            
            return rtn;
        }

        public bool BaseCamCheckAttach(bool isMove = true)
        {
            return base.CamCheckAttach(isMove);
        }


        public bool MoveToUpSafePos()
        {
            bool rtn = true;
            //if (this.IsCheckIsInMiddleRegion())
            {
                if (rtn) rtn = this._axisA.Move(this.AAxisTPFilmPos.GetPos(0), this._vel * this.ZVelRate.Value, this._acc * this.ZVelRate.Value, HardWare.EMoveMode.Abs);
                if (rtn) rtn &= this.MoveTo(UpSafePosxyzr);
                if (rtn) rtn &= this._axisA.CheckMotionDone();
            }
            
            return rtn;
        }


        private bool LightControl(bool isUpLightOn)
        {
            bool rtn = true;
            if (isUpLightOn)
            {
                rtn = this.UpLightControlOutput.SetOutput(true);
                rtn &= this.DownLightControlOutput.SetOutput(false);
            }
            else
            {
                rtn = this.DownLightControlOutput.SetOutput(true);
                rtn &= this.UpLightControlOutput.SetOutput(false);
            }

            return rtn;

        }

        private bool LightOnOff(bool isOn)
        {
            bool rtn = true;

            rtn = this.UpLightControlOutput.SetOutput(isOn);
            rtn &= this.DownLightControlOutput.SetOutput(isOn);
            return rtn;

        }
    }
}
