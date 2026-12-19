using Mars.SP.HardWare.ModbusDevice;
using NModbus;
using Rmaxis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.ServoGripperCard
{
    public class Gripper_RM_GBM : ServoGripperBase
    {

        public Gripper_RM_GBM() { }

        public Gripper_RM_GBM(ServoGripperCardBase gripperCardBase)
        {
            _servoGripperCardBase = gripperCardBase;
        }

        private ServoGripperCardBase _servoGripperCardBase = null;

        private static readonly object _lock = new object();
        private AxisProxy axisProxy;
        private AxisProxy _axisProxy
        {
            get
            {
                //if (axisProxy != null)
                //{
                //    axisProxy.SlaveId = (byte)this.axisNo;
                //    return axisProxy;
                //}
                //else
                {
                    if (((GripperCard_RM_GBM)_servoGripperCardBase)?.AxisProxyList.Count > 1)
                    {
                        axisProxy = ((GripperCard_RM_GBM)_servoGripperCardBase)?.AxisProxyList[(int)this.axisNo - 1];
                    }
                    else
                        axisProxy = ((GripperCard_RM_GBM)_servoGripperCardBase)?.AxisProxyList[0];
                    if (axisProxy != null)
                    {
                        if (((GripperCard_RM_GBM)_servoGripperCardBase)?.AxisProxyList.Count > 1)
                        {
                            axisProxy.SlaveId = (byte)1;
                        }
                        else
                        {
                            axisProxy.SlaveId = (byte)this.axisNo;
                        }

                    }

                    return axisProxy;
                }
            }
        }

        public override DemoUIBase DemoControl => throw new NotImplementedException();
        public override bool ClearError()
        {
            return _axisProxy.ResetError();
        }

        public override List<Tuple<EAxisStatus, bool>> GetAxisStatus()
        {
            bool isReady = this._axisProxy.IsReady();
            return new List<Tuple<EAxisStatus, bool>>
            {
                new Tuple<EAxisStatus, bool>(EAxisStatus.Moving, this._axisProxy.IsMoving()),
                new Tuple<EAxisStatus, bool>(EAxisStatus.InPos, this._axisProxy.IsInPosition()),
                new Tuple<EAxisStatus, bool>(EAxisStatus.SvOn, isReady),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Normal, isReady),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Alarm, this._axisProxy.ErrorCode()!=0),
            };
        }

        public override bool GetCmdPos(out double pos)
        {
            pos = this._pos;
            return true;
        }

        public override bool GetEncPos(out double pos)
        {
            pos = this._axisProxy.Position();
            return true;
        }

        public override bool Home()
        {
            this._axisProxy.GoHome();
            return true;
        }

        public override bool CheckHomeDone(int overtime = 2000, double tolerance = 0.02)
        {
            bool rtn = false;
            bool isMotionDone = false;
            bool isSwStart = false;
            Stopwatch _checkMotionDoneStopwatch = new Stopwatch();

            do
            {
                Thread.Sleep(10);

                if (!IsBusy())
                {
                    if (!isSwStart)
                    {
                        _checkMotionDoneStopwatch.Restart();
                        isSwStart = true;
                    }

                    if (this._axisProxy.isgoHomeDown())
                    {
                        rtn = true;
                        isMotionDone = true;
                    }
                    else
                    {
                        if (overtime > 0 && _checkMotionDoneStopwatch.ElapsedMilliseconds > overtime)
                        {
                            rtn = false;
                            _checkMotionDoneStopwatch.Stop();
                            break;
                        }
                    }
                }

            } while (!isMotionDone);

            _checkMotionDoneStopwatch.Stop();
            return rtn;
        }

        public override bool HomeCancel()
        {
            return this.Stop();
        }

        public override bool IsBusy()
        {
            return this._axisProxy.IsMoving();
        }

        public override bool IsInPos()
        {
            //return this._axisProxy.IsInPosition();
            this.GetEncRule(out double ruler);
            this.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
            return this._axisProxy.IsReached();
        }

        public override bool Move(double pos, double vel, double acc, EMoveMode mode)
        {
            return Move(pos, vel, acc, mode, this._band);
        }

        private double _pos = 0;
        private float _band = 0.1f;
        public override bool Move(double pos, double vel, double acc, EMoveMode mode, float band)
        {
            if (this.GetAxisStatus(out AxisStatus status) && status.Alarm) return false;
            this._band = band;
            bool rtn = true;
            //bool rtn = base.Move(pos, vel, acc, mode);
            //if (rtn)
            {
                if (mode == EMoveMode.Abs)
                {
                    this._pos = pos;
                    this._axisProxy.MoveAbsolute((float)pos, (float)vel, (float)acc, (float)acc, band);
                }
                else
                {
                    var currentpos = this._axisProxy.Position();
                    Thread.Sleep(10);
                    this._pos = currentpos + pos;
                    this._axisProxy.MoveAbsolute((float)this._pos, (float)vel, (float)acc, (float)acc, band);
                }
            }

            //AxisStatus axisStatus = new AxisStatus();
            //this.GetAxisStatus(out axisStatus);
            //this.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;

            //item.AxisParam.AxisStatus = axisStatus;
            this.GetEncRule(out double ruler);
            this.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;

            return rtn;
        }

        public override bool CheckMotionDone()
        {
            return base.CheckMotionDone(2000, _band);
        }

        public override bool Jog(double vel, double acc)
        {
            bool rtn = false;
            this._axisProxy.ConfigMotion((float)vel, (float)acc);

            while (true)
            {
                if (this.DeviceState == EDeviceState.Stop) break;
                double dis = vel > 0 ? 0.01 : -0.01;
                this.Move(dis, (float)vel, (float)acc, EMoveMode.Rel);
                double time = CalculateMoveTime(acc, vel, dis, false);
                if (time < 1) time = 1;
                Thread.Sleep((int)time + 10);
            }

            return rtn;
        }


        public override bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode)
        {
            throw new NotImplementedException();
        }

        public override bool PrecisePush(PrecisePushParam precisePushParam)
        {
            this._axisProxy.PprecisePush((float)precisePushParam.distance.Value, (float)precisePushParam.force.Value, (float)precisePushParam.velocity_factor.Value,
                (float)precisePushParam.impact_factor.Value, (float)precisePushParam.band_n.Value, (float)precisePushParam.band_ms.Value);
            return true;
        }

        public override bool PreciseTouch(PreciseTouchParam preciseTouchParam)
        {
            this._axisProxy.PreciseTouch((float)preciseTouchParam.distance.Value, (float)preciseTouchParam.velocity.Value,
                (float)preciseTouchParam.acceleration.Value, (float)preciseTouchParam.force_threshold.Value, (float)preciseTouchParam.band_mm.Value);
            return true;
        }

        public override bool Push(PushParam pushParam)
        {
            this._axisProxy.Push((float)pushParam.distance.Value, (float)pushParam.velocity.Value, (float)pushParam.acceleration.Value,
               (float)pushParam.force_limit.Value, (float)pushParam.pos_band_mm.Value, (float)pushParam.time_band_ms.Value);
            return true;
        }

        public override bool ResetStatus()
        {
            return this.ClearError();
        }

        public override bool Reset()
        {
            this.ResetStatus();
            return base.Reset();
        }

        public override bool ServoOn(bool isOn)
        {
            this._axisProxy.SetServoOnOff(isOn);
            return true;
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

        public override bool GetForceVaue(out float forceVaue)
        {
            forceVaue = this._axisProxy.ForceSensor();
            return true;
        }

        public override bool GetMoveStatus(out EGripperMoveStateType moveStateType)
        {
            bool rtn = false;
            try
            {
                moveStateType = (EGripperMoveStateType)this._axisProxy.GetCommandStatus();
                rtn = true;
            }
            catch (Exception)
            {
                throw;
            }

            return rtn;
        }
    }
}
