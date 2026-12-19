using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Mars.SP.HardWare
{
    public abstract class ServoGripperBase :AxisBase,IServoGripper
    {
        private Stopwatch _checkMotionDoneStopwatch = new Stopwatch();
        private ERobotArmMoveMode _motionMode = ERobotArmMoveMode.Joint;
       
        public virtual bool CheckMotionDone(int overtime = 2000, double tolerance = 0.02)
        {
            bool rtn = false;
            bool isMotionDone = false;
            bool isSwStart = false;

            do
            {
                if (this.GetAxisStatus(out AxisStatus status) && status.Alarm) return false;

                Thread.Sleep(10);
                if (this.DeviceState == EDeviceState.Pause /*|| this.Parent.DeviceState == EDeviceState.Pause*/)
                {
                    this._isPaused = true;
                }

                if (this.DeviceState == EDeviceState.Stop/* || this.Parent.DeviceState == EDeviceState.Stop*/)
                {
                    return false;
                }

                if (!this.IsBusy())
                {
                    if (!isSwStart)
                    {
                        _checkMotionDoneStopwatch.Restart();
                        isSwStart = true;
                    } 

                    if (this.IsInPos())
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
                            //break;
                            //throw new Exception("运动超时！");夹爪运动运动超时不抛出异常
                            ((DeviceBase)this.Parent)?.AddError($"{this.Name}运动超时");
                            break;
                        }
                    }
                }

            } while (!isMotionDone);

            _checkMotionDoneStopwatch.Stop();
            return rtn;
        }

        public abstract bool ClearError();
        public abstract bool GetForceVaue(out float forceVaue);
        public abstract bool GetMoveStatus(out EGripperMoveStateType moveStateType);
        public abstract bool PrecisePush(PrecisePushParam precisePushParam);
        public abstract bool PreciseTouch(PreciseTouchParam preciseTouchParam);
        public abstract bool Push(PushParam pushParam);
    
    }
}
