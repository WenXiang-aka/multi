using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.RobotArm
{
    public class DobotCRAAxis : AxisBase
    {
        public DobotCRAAxis(SixAxisRobotArmBase robotArmBase)
        {
            this._sixAxisRobotArmBase = robotArmBase;
            this.Parent = robotArmBase;
        }

        private SixAxisRobotArmBase _sixAxisRobotArmBase;
        public override DemoUIBase DemoControl => throw new NotImplementedException();

        public override bool Stop(bool isImmediatelyStop = false)
        {
            this._sixAxisRobotArmBase.StopMove();
            return base.Stop(isImmediatelyStop);
        }

        public override bool Reset()
        {
            this._sixAxisRobotArmBase.Reset();
            return base.Reset();
        }
        public override List<Tuple<EAxisStatus, bool>> GetAxisStatus()
        {
            RobotStatus robotStatus = this._sixAxisRobotArmBase.GetStatus();
            bool Alarm = false, Emg = false, SvOn = false, Moving = false, InPos = false, Pel = false, Org = true, Mel = false;
            switch (robotStatus)
            {
                case RobotStatus.Disconnected:
                case RobotStatus.Error:
                case RobotStatus.Disable:
                case RobotStatus.PowerOff:
                    Alarm = true;
                    Emg = false;
                    SvOn = false;
                    Moving = false;
                    InPos = false;
                    break;
                case RobotStatus.Connected:
                case RobotStatus.Initializing:
                    Alarm = false;
                    Emg = false;
                    SvOn = false;
                    Moving = false;
                    InPos = false;
                    break;
                case RobotStatus.Auto:
                case RobotStatus.Enble:
                case RobotStatus.Idle:
                    Alarm = false;
                    Emg = false;
                    SvOn = true;
                    Moving = false;
                    InPos = true;
                    break;
                case RobotStatus.Moving:
                case RobotStatus.Running:
                    Alarm = false;
                    Emg = false;
                    SvOn = true;
                    Moving = true;
                    InPos = false;
                    break;
               
                case RobotStatus.EmergencyStop:
                    Alarm = true;
                    Emg = true;
                    SvOn = false;
                    Moving = false;
                    InPos = false;
                    break;

                case RobotStatus.Dragging:
                case RobotStatus.Demo:
                case RobotStatus.Collision:
                    Alarm = false;
                    Emg = false;
                    SvOn = true;
                    Moving = true;
                    InPos = false;
                    break;
                case RobotStatus.Unknown:
                default:
                    Alarm = true;
                    Emg = true;
                    SvOn = false;
                    Moving = false;
                    InPos = false;
                    break;
            }

            return new List<Tuple<EAxisStatus, bool>>()
            {
                new Tuple<EAxisStatus, bool>(EAxisStatus.Alarm,Alarm),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Emg,Emg),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Mel,Mel),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Pel,Pel),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Org,Org),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Moving,Moving),
                new Tuple<EAxisStatus, bool>(EAxisStatus.InPos,InPos),
                new Tuple<EAxisStatus, bool>(EAxisStatus.SvOn,SvOn)
            };
        }

        public override bool GetCmdPos(out double pos)
        {
            bool rtn = false;
            var targetPos = this._sixAxisRobotArmBase.GetTargetPos();
            if (targetPos != null && targetPos.PosArray != null && targetPos.PosArray.Length > this.axisNo)
            {
                pos = targetPos.PosArray[this.axisNo];
                return rtn;
            }
            else
            {
                pos = this.errPos;
            }

            return true;
        }

        public override bool GetEncPos(out double pos)
        {
            bool rtn = false;
            var currentPos = this._sixAxisRobotArmBase.GetCurrentPose();
            if (currentPos != null && currentPos.PosArray != null && currentPos.PosArray.Length > this.axisNo)
            {
                pos = currentPos.PosArray[this.axisNo];
                return true;
            }
            else
            {
                pos = this.errPos;
            }

            return rtn;
        }

        public override bool CheckMotionDone(int precision, int overtime)
        {
            return this._sixAxisRobotArmBase.CheckMotionDone(overtime);
        }

        public override bool Home()
        {
            return true;
        }

        public override bool HomeCancel()
        {
            return true;
        }

        public override bool IsBusy()
        {
            RobotStatus robotStatus = this._sixAxisRobotArmBase.GetStatus();
            return robotStatus == RobotStatus.Moving || robotStatus == RobotStatus.Running;
        }

        public override bool IsInPos()
        {
            RobotStatus robotStatus = this._sixAxisRobotArmBase.GetStatus();
            return robotStatus == RobotStatus.Idle;
        }

        public override bool CalculateIsWithRange(double precision, double currentPos, double cmdPos)
        {
            double offset = MotionCardParam.ErrPosMax;
            if (this.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.RX ||
                this.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.RY ||
                this.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.RZ)
            {

                if (Math.Abs(currentPos - cmdPos) > 359.5)
                    offset = Math.Abs(currentPos) - Math.Abs(cmdPos);
                else offset = Math.Abs(currentPos - cmdPos);
            }
            else
            {
                offset = Math.Abs(currentPos - cmdPos);
            }

            return offset < precision;
        }

        private EDescartesAxis GetDescartesAxisByIndex(uint axisNo)
        {
            EDescartesAxis eDescartesAxis = EDescartesAxis.X;
            switch (axisNo)
            {
                case 0:
                    eDescartesAxis = EDescartesAxis.X;
                    break;
                case 1:
                    eDescartesAxis = EDescartesAxis.Y;
                    break;
                case 2:
                    eDescartesAxis = EDescartesAxis.Z;
                    break;
                case 3:
                    eDescartesAxis = EDescartesAxis.Rx;
                    break;
                case 4:
                    eDescartesAxis = EDescartesAxis.Ry;
                    break;
                case 5:
                    eDescartesAxis = EDescartesAxis.Rz;
                    break;
                default:
                    throw new ArgumentException("无效的轴");
            }

            return eDescartesAxis;
        }

        private MotionParameters GetMotionParameters(double vel, double acc)
        { 
            MotionParameters motionParameters = new MotionParameters();
            motionParameters.Velocity = vel;
            motionParameters.Acceleration = acc;
            motionParameters.Deceleration = acc;
            return motionParameters;
        }
        public override bool Jog(double vel, double acc)
        {
            EDescartesAxis axis = GetDescartesAxisByIndex(this.axisNo);
            EJogDirection eJogDirection = vel > 0 ? EJogDirection.Positive : EJogDirection.Negative;
            return this._sixAxisRobotArmBase.JogMove(axis, eJogDirection, this.GetMotionParameters(vel, acc));
        }

        public override bool Move(double pos, double vel, double acc, EMoveMode mode)
        {
            base.Move(pos, vel, acc, mode);
            return this._sixAxisRobotArmBase.Move(GetDescartesAxisByName(this.Name), pos, mode, this.GetMotionParam(vel, acc));
        }

        public override bool Move(double pos, double vel, double acc, EMoveMode mode, float band)
        {
            base.Move(pos, vel, acc, mode);
            return this._sixAxisRobotArmBase.Move(GetDescartesAxisByName(this.Name), pos, mode, this.GetMotionParam(vel, acc));
        }

        public override bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode)
        {
            return this._sixAxisRobotArmBase.MoveS(this.GetDescartesAxisByIndex(this.axisNo), pos.ToArray(), mode, this.GetMotionParameters(vel[0], acc[0]));
        }

        public override bool ResetStatus()
        {
            return this._sixAxisRobotArmBase.ClearError();
        }

     
        public override bool ServoOn(bool isOn)
        {
            return this._sixAxisRobotArmBase.Enable(isOn);
        }

        public override bool SetEncPos(double pos)
        {
            throw new NotImplementedException();
        }

        public override bool UpdateMovingSpeed(double vel, double acc, EMoveMode mode)
        {
            throw new NotImplementedException();
        }

        public override bool UpdateMovingTgtPos(double pos)
        {
            throw new NotImplementedException();
        }

        private EDescartesAxis GetDescartesAxisByName(string axisName)
        {
            if (Enum.TryParse(axisName, out EDescartesAxis axis))
                return axis;
            else
                throw new Exception("轴名称转换异常");
        }

        private MotionParameters GetMotionParam(double vel,double acc)
        {
            MotionParameters motionParam = new MotionParameters();
            motionParam.Velocity = vel;
            motionParam.Acceleration = acc;
            motionParam.Deceleration = acc;
            motionParam.Jerk = vel;
            motionParam.BlendRadius = 50;
            return motionParam;
        }

    }
}
