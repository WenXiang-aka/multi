using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace Mars.SP.MachineForCof
{
    public class AttachFilmSingleCamSingleSuckerModuleWithAAxisDown : AttachFilmSingleCamSingleSuckerModuleWithAAxis
    {
        public AxisPosCollection DownSafePosxyzr { get; set; } = new AxisPosCollection() { PosName = "下安全位置" };
        public override bool Create()
        {
            bool result = true;
            base.Create();
            DownSafePosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "R", Pos = 0 },
            };

            return result;
        }

        public override bool Initialize()
        {
            bool result = true;
            base.BaseInitialize();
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
            this.AttachFilmPosxyr.ProMoveCheckEvent += DownProMoveCheckEvent;
            this.CheckAttachFilmPosxyzr.ProMoveCheckEvent += DownProMoveCheckEvent;
            this.UpSafePosxyzr.ProMoveCheckEvent += UpSafePosxyzr_ProMoveCheckEvent; ;

            this.DownSafePosxyzr.AxisList[0].Axis = this.AxisX;
            this.DownSafePosxyzr.AxisList[1].Axis = this.AxisY;
            this.DownSafePosxyzr.AxisList[2].Axis = this.AxisZ;
            this.DownSafePosxyzr.AxisList[3].Axis = this.AxisR;

            this.AttachFilmPosxyr.IsZInverse = true;
            this.CheckAttachFilmPosxyzr.IsZInverse = true;
            this.DownSafePosxyzr.IsZInverse = true;

            this.HardWaresAndParams.AxisPosCollections.Add(DownSafePosxyzr);
            this.DownSafePosxyzr.ProMoveCheckEvent += DownProMoveCheckEvent;
            return result;
        }

        private bool DownProMoveCheckEvent()
        {
            return CheckSafeDownPosAndAAxisAttachFilmPos() || this._machineInitializationModule.CheckIsInMiddleRegion(this._attachCOFStation.AttchLogType);
        }

        protected bool CheckSafeDownPosAndAAxisAttachFilmPos()
        {
            return this.CheckAAxisPosCollectionInPos(this.AAxisAttachFilmPos) && this.CheckSafeDownPos();
        }

        protected bool CheckSafeUpPosAndAAxisTPFilmPosAndInMiddleRegion()
        {
            return this.CheckSafeUpPosAndAAxisTPFilmPos() || InMiddleRegion();
        }

        private bool CheckSafeUpPosAndInMiddleRegion()
        {
            return this.CheckSafeUpPos() || this.InMiddleRegion();
        }

        private bool CheckSafeDownPosAndInMiddleRegion()
        {
            return this.CheckSafeDownPos() || this.InMiddleRegion();
        }

        public override PointF CalculateFilmRotationCenterPointPoint(double offsetR)
        {
            offsetR = -offsetR;//背面角度取反
            var pointRotate = MHalcon.GetRotatePointByOnePointAbs(new PointF((float)FilmTPPiontxyr.X, (float)FilmTPPiontxyr.Y),
                new PointF((float)FilmCurrentPiontxyr.X, (float)FilmCurrentPiontxyr.Y), offsetR);
            float offsetX = (float)FilmTPPiontxyr.X - pointRotate.X;

            return new PointF((float)FilmTPPiontxyr.X + offsetX, pointRotate.Y);
        }

        public override bool AttachFilm()
        {
            bool rtn = false;
            if (this.CheckSafeUpPosAndAAxisTPFilmPosAndInMiddleRegion())
            {
                rtn = true;
            }
            else
            {
                rtn = this._machineInitializationModule.SafePosHandle(this.parantLogType);
            }

            if (rtn)
            {
                rtn = MoveToUpSafePos();
                if (rtn) rtn &= MoveToDownSafePos();
                if (this.CheckSafeDownPosAndAAxisAttachFilmPos())
                    if (rtn) rtn &= BaseAttachFilm();

                if (rtn) rtn &= MoveToDownSafePos();
                if (!this.Parent.IsAutoRun.Value) if (rtn) rtn &= MoveToUpSafePos();
            }

            return rtn;
        }

        public bool AttachFilmInDownPos()
        {
            bool rtn = false;

            if (this.CheckSafeDownPosAndAAxisAttachFilmPos())
            {
                rtn = BaseAttachFilm();

                if (rtn) rtn &= MoveToDownSafePos();
                if (!this.Parent.IsAutoRun.Value) if (rtn) rtn &= MoveToUpSafePos();
            }
            else
            {
                this.AttachFilm();
            }

            return rtn;
        }

        public bool MoveUpToDown()
        {
            bool rtn = false;
            if (this.CheckSafeUpPosAndInMiddleRegion())
            {
                rtn = MoveToUpSafePos();
                if (rtn) rtn &= MoveToDownSafePos();
            }

            return rtn;
        }

        public bool MoveDonwToUp()
        {
            bool rtn = false;
            if (this.CheckSafeDownPosAndInMiddleRegion())
            {
                rtn = MoveToDownSafePos();
                if (rtn) rtn &= MoveToUpSafePos();
            }

            return rtn;
        }

        public bool MoveToDownSafePos()
        {
            bool rtn = true;
            //if (this.IsCheckIsInMiddleRegion())
            {
                rtn = this._axisA.Move(this.AAxisAttachFilmPos.GetPos(0), this._vel * this.ZVelRate.Value, this._acc * this.ZVelRate.Value, HardWare.EMoveMode.Abs);
                if (rtn) rtn &= this.MoveTo(DownSafePosxyzr);
                if (rtn) rtn &= this._axisA.CheckMotionDone();
            }
          
            return rtn;
        }


        public override bool CamCheckAttach(bool isMove = true)
        {
            if (!this.IsReCheck.Value) return true;
            bool rtn = false;
            bool isSafety = true;
            bool isInSafeUpPos = this.CheckSafeUpPos();

            if (isMove)
            {
                if (isInSafeUpPos) isMove = false;
                if (isMove) isSafety = this.CheckSafeDownPosAndAAxisAttachFilmPos() || isInSafeUpPos;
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
                rtn = base.BaseCamCheckAttach(isMove);
                if (rtn && this.CurrentFPC != null)
                {
                    this.CurrentFPC.RecheckDownOffset = new Vision.Core.PointXYR(this.CheckAttachFilmOffset);
                }

                if (!isInSafeUpPos)
                {
                    if (rtn) rtn &= MoveToDownSafePos();
                    if (rtn) rtn &= MoveToUpSafePos();
                }
            }

            return rtn;
        }
    }
}
