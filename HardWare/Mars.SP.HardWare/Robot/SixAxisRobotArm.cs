using Mars.SP.Common;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Mars.SP.HardWare
{
    public abstract class SixAxisRobotArmBase : MotionCardBase, ISixAxisRobotArm
    {
        protected string coordStr;
        public string CoordStr { get => coordStr; set => coordStr = value; }

        public SixAxisRobotArmBase()
        {
            this.Parent = DevicesManager.Instance;
            this.SixAxisRobotArmParam = new SixAxisRobotArmParam(this);
        }

        public SixAxisRobotArmParam SixAxisRobotArmParam;
        public override EDeviceType DeviceType => EDeviceType.RobotArm;

        public override Bitmap Icon { get; }

        public abstract event Action<RobotStatus> StatusChanged;
        public abstract event Action<string> OnErrorOccurred;
        public abstract event Action<string> OnMotionCompleted;
        public abstract event Action OnCollisionDetected;

        public override bool Initialize()
        {
            try
            {
                bool rtn = this.Connect();
                if (rtn) this.DeviceState = EDeviceState.Initialized;
                return rtn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public override bool Close()
        {
            bool rtn = true;
            Disconnect();
            return rtn;
        }

        public override bool Reset()
        {
            this.ClearError();
            return BaseReset();
        }

        public abstract bool ClearError();
        public abstract bool Connect();
        public abstract void Disconnect();
        public abstract void EmergencyStop();
        public abstract bool Enable(bool enable);
        public abstract bool Pasue();
        public abstract bool Continue();
        public abstract bool StartDrag();
        public abstract bool StopDrag();
        public abstract bool GetAnalogInput(int port, out double value);
        public abstract bool GetAnalogOutput(int port, out double value);
        public abstract RobotPose GetCurrentPose(CoordinateSystem coordinateSystem = CoordinateSystem.Base);
        public abstract bool GetDigitalInput(int port, out bool value);
        public abstract bool GetDigitalOutput(int port, out bool value);
        public abstract string GetErrorInfo();
        public abstract RobotStatus GetStatus();
        public abstract bool GetIsInPosState();

        public abstract RobotPose GetTargetPos(CoordinateSystem coordinateSystem = CoordinateSystem.Base);
        public abstract double[] GetCurrenJointAngles();
        public abstract double[] GetTargetJointAngles();

        protected bool _isPaused = false;
        private Stopwatch _checkMotionDoneStopwatch = new Stopwatch();
        protected ERobotArmMoveMode _motionMode = ERobotArmMoveMode.Joint;
        public virtual bool CheckMotionDone(int overtime = 2000, double tolerance = 0.02)
        {
            bool rtn = false;
            bool isMotionDone = false;
            bool isSwStart = false;
            Thread.Sleep(100);
            do
            {
                Thread.Sleep(10);
                if (this.DeviceState == EDeviceState.Pause)
                {
                    this._isPaused = true;
                }

                if (this.DeviceState == EDeviceState.Stop || this.GetStatus() == RobotStatus.Error || this.SixAxisRobotArmParam.Axes.Any(a => ((AxisBase)a).DeviceState == EDeviceState.Stop))
                {
                    //Debug.WriteLine($"DeviceState:{this.DeviceState}");
                    return false;
                }

                if (this.GetIsInPosState())
                {
                    if (!isSwStart)
                    {
                        _checkMotionDoneStopwatch.Restart();
                        isSwStart = true;
                    }

                    if (this.CheckInPos(tolerance))
                    {
                        rtn = true;
                        Debug.WriteLine($"到位成功！");
                        isMotionDone = true;
                    }
                    else
                    {
                        if (overtime > 0 && _checkMotionDoneStopwatch.ElapsedMilliseconds > overtime)
                        {
                            rtn = false;
                            _checkMotionDoneStopwatch.Stop();
                            //break;
                            throw new Exception($"{this.DisplayName}运动超时！");
                        }
                    }
                }

            } while (!isMotionDone);

            _checkMotionDoneStopwatch.Stop();
            return rtn;
        }

        public virtual bool CheckInPos(double tolerance = 0.02)
        {
            double maxDis = 9999;
            if (this._motionMode == ERobotArmMoveMode.Pose)
            {
                var currentPos = this.GetCurrentPose();
               
               // Debug.WriteLine($"CurrentPose X:{currentPos.X:F3},Y:{currentPos.Y:F3},Z:{currentPos.Z:F3},Rx:{currentPos.Rx:F3},Ry:{currentPos.Ry:F3},Rz:{currentPos.Rz:F3}");
                maxDis = currentPos.MaxOffset(this.GetTargetPos());

            }
            else if (this._motionMode == ERobotArmMoveMode.Joint)
            {
                double[] currentAngles = this.GetCurrenJointAngles();
                double[] tragetAngles = this.GetTargetJointAngles();

                double maxAngleDis = 0;
                for (int i = 0; i < currentAngles.Length; i++)
                {
                    double angleDis = Math.Abs(currentAngles[i] - tragetAngles[i]);
                    if (angleDis > maxAngleDis)
                    {
                        maxAngleDis = angleDis;
                    }
                }

                maxDis = maxAngleDis;
            }

            return maxDis <= tolerance;
        }

        public abstract bool MoveCircular(RobotPose viaPose, RobotPose targetPose, MotionParameters parameters);
        public abstract bool MoveJoints(double[] joints, MotionParameters parameters);
        public abstract bool MoveLinear(RobotPose pose, MotionParameters parameters);
        public abstract bool MoveLRelative(RobotPose offset, MotionParameters parameters);
        public abstract bool Move(EJointAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters);
        public abstract bool Move(EDescartesAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters);
        public abstract bool SetAnalogOutput(int port, double value);
        public abstract bool SetCollisionDetection(bool enable, double sensitivity = 50);
        public abstract bool SetDigitalOutput(int port, bool value);
        public abstract bool SetSpeedLimit(double maxVelocity);
        public abstract bool SetToolCoordinate(int toolIndex, RobotPose toolPose);
        public abstract bool SetGlobalToolCoordinate(int toolIndex);
        public abstract bool SetGlobalUserCoordinate(int userIndex);
        public abstract bool SetUserCoordinate(int userIndex, RobotPose userPose);
        public abstract bool SetWorkSpaceLimit(RobotPose minLimit, RobotPose maxLimit);

        //public abstract bool LoadProgram(string programName);
        public abstract bool StartProgram(string programName);
        public abstract bool StopProgram();
        public abstract bool PauseProgram();
        public abstract bool ContinueProgram();

        public abstract bool JogMove(EJointAxis jointAxis, EJogDirection direction, MotionParameters parameters);
        public abstract bool JogMove(string jointAxisName, EJogDirection direction, MotionParameters parameters);

        public abstract bool JogMove(EDescartesAxis jointAxis, EJogDirection direction, MotionParameters parameters);
        public abstract bool MoveJoints(double[] joints, MotionParameters[] parameters);
        public abstract bool MoveLinear(RobotPose pose, MotionParameters[] parameters);
        public abstract bool MoveLRelative(RobotPose offset, MotionParameters[] parameters);
        public abstract bool MoveJRelative(double[] offset, MotionParameters parameters);
        public abstract bool MoveJRelative(double[] offset, MotionParameters[] parameters);
        public abstract bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters parameters);
        public abstract bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters[] parameters);
        public abstract void StopMove(bool immediate = true);
        public abstract bool MovS(RobotPose[] posArray, MotionParameters parameters);
        public abstract bool MovS(RobotPose[] posArray, MotionParameters[] parameters);
        public abstract bool MoveS(EDescartesAxis axis, double[] pos, EMoveMode eMoveMode, MotionParameters parameters);


        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }
        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.RobotArm);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.RobotArm);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.RobotArm, logType);
        }

    }
}
