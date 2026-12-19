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
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class SuckFilmSingleCamSingleSuckerModuleWithAAxis: SuckFilmSingleCamSingleSuckerModule
    {
        [Browsable(true)]
        [DisplayName("A轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
         WindowTitle = "选择轴")]
        public string AxisAName { get; set; }

        [XmlIgnore]
        private IAxis _axisA;

        public AxisPosCollection AAxisPos { get; set; } = new AxisPosCollection() { PosName = "A轴位置", AxisNum = 1 };
        public AxisPosCollection SafePosxyzr { get; set; } = new AxisPosCollection() { PosName = "安全位置" };


        [ShowParameter(Category = CategorySuck, Order = 106)]
        public ParamDataItenNum FilmTPYMaxPos { get; set; } = new ParamDataItenNum { Label = "膜拍照Y轴最大值", DecimalPlaces = 3 };
        protected MachineInitializationModuleForCof _machineInitializationModule => ModuleManager.Instance.MachineInitialization as MachineInitializationModuleForCof;

        [XmlIgnore]
        public bool IsPosSafe = false;
        public override bool Create()
        {
            bool result = true;
            base.Create();
            AAxisPos.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "A", Pos = 0 },
            };

            SafePosxyzr.AxisList = new ObservableCollection<AxisPos>() {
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
            if (MotionCard != null)
            {
                this._axisA = (AxisBase)MotionCard.GetAxis(AxisAName);
                if (this._axisA != null)
                    this.HardWaresAndParams.DeviceComponents.Add(_axisA);
            }

            return result;
        }

        public override bool Initialize()
        {
            bool result = true;
            base.Initialize();
            this.AAxisPos.AxisList[0].Axis = this._axisA;


            this.SafePosxyzr.AxisList[0].Axis = this.AxisX;
            this.SafePosxyzr.AxisList[1].Axis = this.AxisY;
            this.SafePosxyzr.AxisList[2].Axis = this.AxisZ;
            this.SafePosxyzr.AxisList[3].Axis = this.AxisR;

            this.HardWaresAndParams.AxisPosCollections.Add(AAxisPos);
            this.HardWaresAndParams.AxisPosCollections.Add(SafePosxyzr);

            this.IsPosSafe = false;
            return result;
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
                if (this.AAxisPos.CheckAxisPosCollectionInPos(1))
                    rtn = this.MoveTo(this.AAxisPos);
                else
                    rtn = false;
            }

            return rtn;
        }

        private bool CheckSafeUpPos()
        {
            return this._machineInitializationModule.CheckSafeUpPos(parantLogType);
        }

        private LogType parantLogType => ((AttachCOFStation)this.Parent).AttchLogType;
        public override bool SuckFilm()
        {
            bool rtn = false;
            if (this.CheckAAxisPosCollectionInPos(this.AAxisPos) && this.CheckSafeUpPos())
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(parantLogType);
            }

            if (rtn) rtn = base.SuckFilm();

            return rtn;
        }

        public CancellationTokenSource CameraTPFilmCancelTokenSource;

        public override bool CameraTPFilm(bool isMove = true)
        {
            bool rtn = false;
            bool isSafety = true;
            if (isMove) isSafety = this.CheckSafeUpPos();
            if (isSafety)
            {
                rtn = true;
            }
            else
            {
                 rtn = this._machineInitializationModule.SafePosHandle(parantLogType);
            }

            if (rtn)
            {
                bool isNeedMove = true;
                if (isMove) rtn = this.CameraTPFilmIsNeedMove(out isNeedMove);
                else
                {
                    rtn = WaitYAxisMovePos();
                }

                if (isMove && isNeedMove) rtn &= this.CheckSafeUpPos();
                if (rtn) rtn = base.CameraTPFilm(isMove && isNeedMove);
            }
            return rtn;
        }

        public bool CameraTPFilmIsNeedMove(out bool isNeedMove)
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
                    isNeedMove = currentYAxisRule > this.FilmTPYMaxPos.Value;
                    if (!isNeedMove) break;
                    Thread.Sleep(100);
                }
            }

            rtn = this.AxisY.GetEncRule(out currentYAxisRule);
            isNeedMove = currentYAxisRule > this.FilmTPYMaxPos.Value;

            return rtn;
        }

        public bool WaitYAxisMovePos()
        {
            bool rtn = false;
            double currentYAxisRule = 0;
            int count = 0;

            while (true)
            {
                if (this.StateType == Core.StateType.Stoped)
                {
                    rtn = false;
                    break;
                } 
                if (CameraTPFilmCancelTokenSource != null)
                    if (CameraTPFilmCancelTokenSource.IsCancellationRequested)
                    {
                        rtn = false;
                        break;
                    }
                rtn = this.AxisY.GetEncRule(out currentYAxisRule);
                if (currentYAxisRule < this.FilmTPYMaxPos.Value)
                {
                    rtn = true;
                    break;
                }
                   
                Thread.Sleep(100);

                if (count > 10 * 20)
                {
                    //if (this.Parent.ShowYesNoMessageBox("是否移动到拍膜位置！"))
                    //{
                    //    rtn &= this.MoveTo(CamTPFilmPosxyzr);
                    //}
                    //else 
                    throw new Exception("拍膜等待超时");
                }
                count++;
            }

            return rtn;
        }
    }
}
