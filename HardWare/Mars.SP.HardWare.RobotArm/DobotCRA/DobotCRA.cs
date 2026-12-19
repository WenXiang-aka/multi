using CSharpTcpDemo.com.dobot.api;
using CSharthiscpDemo.com.dobot.api;
using Mars.SP.Common;
using Mars.SP.HardwareView;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.HardWare.RobotArm
{
    public class SixAxisRobotArmDobotCRA : SixAxisRobotArmBase
    {
        public SixAxisRobotArmDobotCRA()
        {
            this.Name = "SixAxisRobotArmDobotCRA";
            this.DisplayName = "六轴越疆机械手";
            this.DeviceParam = new DobotCRAParam(this);
        }

        public SixAxisRobotArmDobotCRA(DevicesManager motionCardManager) : this() { }

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new RobotArmConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new RobotArmDemoView(this);
                return this._demoUIBase;
            }
        }

        public DobotCRAParam DobotCRAParam => this.DeviceParam as DobotCRAParam;

        public override event Action<RobotStatus> StatusChanged;
        public override event Action<string> OnErrorOccurred;
        public override event Action<string> OnMotionCompleted;
        public override event Action OnCollisionDetected;

        private Feedback mFeedback = new Feedback();
        // private DobotMove mDobotMove = new DobotMove();
        private Dashboard mDashboard = new Dashboard();

        //定时获取数据并显示到UI
        private System.Timers.Timer mTimerReader = new System.Timers.Timer(300);

        private bool ProcessRtnMsg(string msg)
        {
            if (!string.IsNullOrEmpty(msg))
            {
                //Debug.WriteLine(msg);
                bool rtn = msg.StartsWith("0");
                if (!rtn)
                {
                    if (msg.StartsWith("5"))
                    {
                        this.mDashboard.Stop();
                    }
                    //

                    this.AddError($"返回值异常{msg}");
                }
                return rtn;
                this.ErrInfoList.Add(msg);
                this.ErrInfo = msg;
                string[] strings = msg.Split(new char[] { ',' });
                if (strings.Length > 0)
                {
                    return strings[0] == "0";
                }
            }

            return false;
        }

        public override bool Connect()
        {
            bool rtn = false;
            if (!IPAddress.TryParse(this.DobotCRAParam.IP, out IPAddress ip))
                throw new ArgumentException("IP格式错误");
            if (!int.TryParse(this.DobotCRAParam.Port, out int iPortDashboard))
                throw new ArgumentException("端口号格式错误");
            if (!int.TryParse(this.DobotCRAParam.FeedbackPort, out int iPortFeedback))
                throw new ArgumentException("反馈端口号格式错误");


            rtn = mDashboard.Connect(this.DobotCRAParam.IP, iPortDashboard);
            rtn &= mFeedback.Connect(this.DobotCRAParam.IP, iPortFeedback);
            if (rtn)
            {
                DobotRobotMode mode = (DobotRobotMode)this.mFeedback.feedbackData.RobotMode;
                rtn = this.ClearError();
                if (mode == DobotRobotMode.ROBOT_MODE_ENABLE) mDashboard.DisableRobot();

                rtn &= this.RequestControl();
                if (rtn)
                {
                    this.Stop();
                    rtn &= ProcessRtnMsg(this.mDashboard.PowerOn());
                    rtn &= this.Enable(true);
                    Thread.Sleep(500);
                    rtn &= ProcessRtnMsg(this.mDashboard.User(this.DobotCRAParam.UserCoordIndex));
                    this.mDashboard.UserCoordIndex = this.DobotCRAParam.UserCoordIndex;
                    this.mDashboard.ToolCoordIndex = this.DobotCRAParam.ToolCoordIndex;
                }
            }

            return rtn;
        }

        public override void Disconnect()
        {
            if (this.mFeedback != null)
            {
                this.mFeedback.Disconnect();
            }

            if (this.mDashboard != null)
            {
                DobotRobotMode mode = (DobotRobotMode)this.mFeedback.feedbackData.RobotMode;
                if (mode == DobotRobotMode.ROBOT_MODE_ENABLE) mDashboard.DisableRobot();
                this.mDashboard.Disconnect();
            }
        }


        public override bool Enable(bool enable)
        {
            string ret = enable ? mDashboard.EnableRobot() : mDashboard.DisableRobot();
            return ProcessRtnMsg(ret);
        }

        public override bool ClearError()
        {
            string ret = mDashboard.ClearError();
            return ProcessRtnMsg(ret);
        }

        public bool RequestControl()
        {
            string ret = mDashboard.RequestControl();
            return ProcessRtnMsg(ret);
        }

        public override void EmergencyStop()
        {
            mDashboard.EmergencyStop();
        }
        public override bool Stop()
        {
            this.BaseStop();
            return ProcessRtnMsg(mDashboard.Stop());
        }

        public override bool Pasue()
        {
            string ret = mDashboard.Pause();
            return ProcessRtnMsg(ret);
        }

        public override bool Continue()
        {
            string ret = mDashboard.Continue();
            return ProcessRtnMsg(ret);
        }

        public override bool StartDrag()
        {
            string ret = mDashboard.StartDrag();
            return ProcessRtnMsg(ret);
        }

        public override bool StopDrag()
        {
            string ret = mDashboard.StopDrag();
            return ProcessRtnMsg(ret);
        }

        public override bool MovS(RobotPose[] posArray, MotionParameters parameters)
        {
            List<DescartesPoint> descartesPoints = new List<DescartesPoint>();
            this.SetLinearVelAccBlend(parameters);
            foreach (var pose in posArray)
            {
                descartesPoints.Add(GetDescartes(pose));
            }
            string ret = mDashboard.MovS(descartesPoints.ToArray());
            return ProcessRtnMsg(ret);
        }

        public override bool MovS(RobotPose[] posArray, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }

        private double[] GetPose()
        {
            try
            {
                string input = string.IsNullOrWhiteSpace(CoordStr) ? mDashboard.GetPose() : mDashboard.GetPose(CoordStr);
                string[] msg = input.Split(',');
                if (!input.StartsWith("0"))
                {
                    return null;
                }

                string pattern = @"\{(.*?)\}";

                Match match = Regex.Match(input, pattern);

                if (!match.Success) return null;

                // 2. 获取大括号内的字符串: "5.0275,635.2726,974.9873,-0.0015,-0.0002,-0.0000"
                string content = match.Groups[1].Value;

                // 3. 按逗号分割并转换为 double 数组
                // SplitOptions.RemoveEmptyEntries 防止空字符串导致转换错误
                string[] numberStrings = content.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                var pos = numberStrings.Select(s => double.Parse(s.Trim())).ToArray();
                return pos;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public override RobotPose GetCurrentPose(CoordinateSystem coordinateSystem = CoordinateSystem.Base)
        {
            RobotPose robotPose = new RobotPose();
            //switch (coordinateSystem)
            //{
            //    case CoordinateSystem.World:
            //    case CoordinateSystem.Base:
            //    case CoordinateSystem.Tool:
            //    case CoordinateSystem.User:
            //double[] pos = mFeedback.feedbackData.ToolVectorActual;

            double[] pos = GetPose();
            if (pos == null) return robotPose;

            if (pos.Length >= 6)
            {
                robotPose.X = pos[0];
                robotPose.Y = pos[1];
                robotPose.Z = pos[2];
                robotPose.Rx = pos[3];
                robotPose.Ry = pos[4];
                robotPose.Rz = pos[5];
                if (this.DobotCRAParam != null)
                {
                    if (this.DobotCRAParam.RobotPose != null)
                    {
                        this.DobotCRAParam.RobotPose.X = pos[0];
                        this.DobotCRAParam.RobotPose.Y = pos[1];
                        this.DobotCRAParam.RobotPose.Z = pos[2];
                        this.DobotCRAParam.RobotPose.Rx = pos[3];
                        this.DobotCRAParam.RobotPose.Ry = pos[4];
                        this.DobotCRAParam.RobotPose.Rz = pos[5];
                    }
                   
                }
            }

            return robotPose;

            //break;
            //case CoordinateSystem.Joint:
            double[] js = mFeedback.feedbackData.QActual;
            if (js.Length >= 6)
            {
                robotPose.Joint1 = mFeedback.feedbackData.QActual[0];
                robotPose.Joint2 = mFeedback.feedbackData.QActual[1];
                robotPose.Joint3 = mFeedback.feedbackData.QActual[2];
                robotPose.Joint4 = mFeedback.feedbackData.QActual[3];
                robotPose.Joint5 = mFeedback.feedbackData.QActual[4];
                robotPose.Joint6 = mFeedback.feedbackData.QActual[5];

                if (this.DobotCRAParam != null)
                {
                    this.DobotCRAParam.RobotPose.Joint1 = js[0];
                    this.DobotCRAParam.RobotPose.Joint2 = js[1];
                    this.DobotCRAParam.RobotPose.Joint3 = js[2];
                    this.DobotCRAParam.RobotPose.Joint4 = js[3];
                    this.DobotCRAParam.RobotPose.Joint5 = js[4];
                    this.DobotCRAParam.RobotPose.Joint6 = js[5];
                }
            }

            //    break;
            //default:
            //    break;
            //}
            return robotPose;
        }
        public override RobotPose GetTargetPos(CoordinateSystem coordinateSystem = CoordinateSystem.Base)
        {
            RobotPose robotPose = new RobotPose();
            double[] pos = mFeedback.feedbackData.ToolVectorTarget;
            if (pos.Length >= 6)
            {
                robotPose.X = pos[0];
                robotPose.Y = pos[1];
                robotPose.Z = pos[2];
                robotPose.Rx = pos[3];
                robotPose.Ry = pos[4];
                robotPose.Rz = pos[5];
                //Debug.WriteLine($"TargetPos X:{robotPose.X:F3},Y:{robotPose.Y:F3},Z:{robotPose.Z:F3},Rx:{robotPose.Rx:F3},Ry:{robotPose.Ry:F3},Rz:{robotPose.Rz:F3}");
            }

            return robotPose;
        }

        public override double[] GetCurrenJointAngles()
        {
            double[] pos = mFeedback.feedbackData.QActual;
            if (pos.Length >= 6)
            {
                this.DobotCRAParam.RobotPose.Joint1 = pos[0];
                this.DobotCRAParam.RobotPose.Joint2 = pos[1];
                this.DobotCRAParam.RobotPose.Joint3 = pos[2];
                this.DobotCRAParam.RobotPose.Joint4 = pos[3];
                this.DobotCRAParam.RobotPose.Joint5 = pos[4];
                this.DobotCRAParam.RobotPose.Joint6 = pos[5];
            }

            return pos;
        }

        public override double[] GetTargetJointAngles()
        {
            return mFeedback.feedbackData.QTarget;
        }

        public override bool GetIsInPosState()
        {
            return (this.GetStatus() == RobotStatus.Idle);
        }


        public override string GetErrorInfo()
        {
            return this.ErrInfo;
        }

        public override RobotStatus GetStatus()
        {
            RobotStatus robotStatus = RobotStatus.Unknown;
            DobotRobotMode mode = (DobotRobotMode)this.mFeedback.feedbackData.RobotMode;
            switch (mode)
            {
                case DobotRobotMode.ROBOT_MODE_INIT:
                    robotStatus = RobotStatus.Initializing;
                    break;
                case DobotRobotMode.ROBOT_MODE_BRAKE_OPEN:
                    robotStatus = RobotStatus.Demo;
                    break;
                case DobotRobotMode.ROBOT_MODE_POWEROFF:
                    robotStatus = RobotStatus.PowerOff;
                    break;
                case DobotRobotMode.ROBOT_MODE_DISABLED:
                    robotStatus = RobotStatus.Disable;
                    break;
                case DobotRobotMode.ROBOT_MODE_ENABLE:
                    robotStatus = RobotStatus.Idle;
                    break;
                case DobotRobotMode.ROBOT_MODE_BACKDRIVE:
                    robotStatus = RobotStatus.Dragging;
                    break;
                case DobotRobotMode.ROBOT_MODE_RUNNING:
                    robotStatus = RobotStatus.Running;
                    break;
                case DobotRobotMode.ROBOT_MODE_SINGLE:
                    robotStatus = RobotStatus.Running;
                    break;
                case DobotRobotMode.ROBOT_MODE_ERROR:
                    robotStatus = RobotStatus.Error;
                    break;
                case DobotRobotMode.ROBOT_MODE_PAUSE:
                    robotStatus = RobotStatus.Paused;
                    break;
                case DobotRobotMode.ROBOT_MODE_COLLISION:
                    robotStatus = RobotStatus.Collision;
                    break;
                default:
                    robotStatus = RobotStatus.Unknown;
                    break;
            }

            this.DobotCRAParam.RobotStatus = robotStatus;
            return robotStatus;
        }
        public override bool MoveJoints(double[] joints, MotionParameters parameters)
        {
            bool rtn = false;
            rtn = this.SetJointVelAcc(parameters);
            rtn &= ProcessRtnMsg(this.mDashboard.JointMovJ(new JointPoint(joints)));
            return rtn;
        }

        private bool SetJointVelAccBlend(MotionParameters parameters)
        {
            bool rtn = false;
            rtn = ProcessRtnMsg(this.mDashboard.VelJ((int)parameters.Velocity));
            rtn &= ProcessRtnMsg(this.mDashboard.AccJ((int)parameters.Acceleration));
            rtn &= ProcessRtnMsg(this.mDashboard.AccJ((int)parameters.Deceleration));
           rtn &= ProcessRtnMsg(this.mDashboard.CP((int)parameters.BlendRadius));
            return rtn;
        }

        private bool SetLinearVelAccBlend(MotionParameters parameters)
        {
            bool rtn = false;
            rtn = ProcessRtnMsg(this.mDashboard.VelL((int)parameters.Velocity));
            rtn &= ProcessRtnMsg(this.mDashboard.AccL((int)parameters.Acceleration));
            rtn &= ProcessRtnMsg(this.mDashboard.AccL((int)parameters.Deceleration));
            rtn &= ProcessRtnMsg(this.mDashboard.CP((int)parameters.BlendRadius));
            return rtn;
        }

        private bool SetJointVelAcc(MotionParameters parameters)
        {
            bool rtn = false;
            rtn = ProcessRtnMsg(this.mDashboard.VelJ((int)parameters.Velocity));
            rtn &= ProcessRtnMsg(this.mDashboard.AccJ((int)parameters.Acceleration));
            rtn &= ProcessRtnMsg(this.mDashboard.AccJ((int)parameters.Deceleration));
            return rtn;
        }

        private bool SetLinearVelAcc(MotionParameters parameters)
        {
            bool rtn = false;
            int vel= (int)(parameters.Velocity > 100 ? 100 : parameters.Velocity);//机械手速度加速度为百分比，最大为100；
            rtn = ProcessRtnMsg(this.mDashboard.VelL(vel));
            Debug.WriteLine($"速度设置结果{rtn}{vel}");
            int acc = (int)(parameters.Acceleration > 100 ? 100 : parameters.Acceleration);
            rtn &= ProcessRtnMsg(this.mDashboard.AccL(acc));
            Debug.WriteLine($"加速度设置结果{rtn}{acc}");
            return true;
        }

        public override bool JogMove(EJointAxis jointAxis, EJogDirection direction, MotionParameters parameters)
        {
            bool rtn = false;
            //rtn = this.SetJointVelAcc(parameters);
            string str = jointAxis.ToString();
            str += direction == EJogDirection.Positive ? "+" : "-";
            rtn = ProcessRtnMsg(this.mDashboard.MoveJog(str));
            return rtn;
        }

        public override bool JogMove(EDescartesAxis descartesAxis, EJogDirection direction, MotionParameters parameters)
        {
            bool rtn = false;
            //rtn = this.SetLinearVelAcc(parameters);
            string str = descartesAxis.ToString();
            str += direction == EJogDirection.Positive ? "+" : "-";
            rtn = ProcessRtnMsg(this.mDashboard.MoveJog(str));
            return rtn; 
        }

        public override bool Move(EJointAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters)
        {
            double[] currentAngles = eMoveMode == EMoveMode.Abs ? this.GetCurrenJointAngles() : new double[6];
            this._motionMode = ERobotArmMoveMode.Joint;
            switch (axis)
            {
                case EJointAxis.J1:
                    currentAngles[0] = pos;
                    break;
                case EJointAxis.J2:
                    currentAngles[1] = pos;
                    break;
                case EJointAxis.J3:
                    currentAngles[2] = pos;
                    break;
                case EJointAxis.J4:
                    currentAngles[3] = pos;
                    break;
                case EJointAxis.J5:
                    currentAngles[4] = pos;
                    break;
                case EJointAxis.J6:
                    currentAngles[5] = pos;
                    break;
                default:
                    throw new ArgumentException("无效的轴");
            }

            if (eMoveMode == EMoveMode.Rel)
            {
                return this.MoveJRelative(currentAngles, parameters);
            }
            else
                return this.MoveJoints(currentAngles, parameters);
        }

        public override bool Move(EDescartesAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters)
        {
            var currentPose = eMoveMode == EMoveMode.Abs ? this.GetCurrentPose() : new RobotPose();
            this._motionMode = ERobotArmMoveMode.Pose;
            switch (axis)
            {
                case EDescartesAxis.X:
                    currentPose.X = pos;
                    break;
                case EDescartesAxis.Y:
                    currentPose.Y = pos;
                    break;
                case EDescartesAxis.Z:
                    currentPose.Z = pos;
                    break;
                case EDescartesAxis.Rx:
                    currentPose.Rx = pos;
                    break;
                case EDescartesAxis.Ry:
                    currentPose.Ry = pos;
                    break;
                case EDescartesAxis.Rz:
                    currentPose.Rz = pos;
                    break;
                default:
                    throw new ArgumentException("无效的轴");
            }

            if (eMoveMode == EMoveMode.Rel)
                return this.MoveLRelative(currentPose, parameters);
            else
            {
                return this.MoveLinear(currentPose, parameters);
            }
        }

        public override bool MoveS(EDescartesAxis axis, double[] pos, EMoveMode eMoveMode, MotionParameters parameters)
        {
            var currentPose = eMoveMode == EMoveMode.Abs ? this.GetCurrentPose() : new RobotPose();
            _motionMode = ERobotArmMoveMode.Pose;

            List<RobotPose> robotPoselist = new List<RobotPose>();
            for (int i = 0; i < pos.Length; i++)
            {
                switch (axis)
                {
                    case EDescartesAxis.X:
                        currentPose.X = pos[i];
                        break;
                    case EDescartesAxis.Y:
                        currentPose.Y = pos[i];
                        break;
                    case EDescartesAxis.Z:
                        currentPose.Z = pos[i];
                        break;
                    case EDescartesAxis.Rx:
                        currentPose.Rx = pos[i];
                        break;
                    case EDescartesAxis.Ry:
                        currentPose.Ry = pos[i];
                        break;
                    case EDescartesAxis.Rz:
                        currentPose.Rz = pos[i];
                        break;
                    default:
                        throw new ArgumentException("无效的轴");
                }

                robotPoselist.Add(currentPose.Clone());
            }

            if (eMoveMode == EMoveMode.Rel)
                throw new ArgumentException("连续运动不支持，相对运动！");
            else
                return this.MovS(robotPoselist.ToArray(), parameters);
        }


        public override bool JogMove(string axisName, EJogDirection direction, MotionParameters parameters)
        {
            bool rtn = false;
            string str = axisName;
            str += direction == EJogDirection.Positive ? "+" : "-";
            rtn &= ProcessRtnMsg(this.mDashboard.MoveJog(str));
            return rtn;
        }

        public override bool MoveJoints(double[] joints, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }

        public override bool MoveLinear(RobotPose pose, MotionParameters parameters)
        {
            bool rtn = false;
            this._motionMode = ERobotArmMoveMode.Pose;
            rtn = this.SetLinearVelAcc(parameters);
            //rtn &= ProcessRtnMsg(this.mDashboard.MovL(GetDescartes(pose)));
            rtn &= string.IsNullOrEmpty(coordStr) ? ProcessRtnMsg(this.mDashboard.MovL(GetDescartes(pose))) 
                : ProcessRtnMsg(this.mDashboard.MovL(GetDescartes(pose), coordStr));
            Debug.WriteLine($"直线运动结果{rtn}");
            return rtn;
        }

        public RobotPose GetRobotPose(DescartesPoint descartesPoint)
        {
            RobotPose ret = new RobotPose();
            ret.X = descartesPoint.x;
            ret.Y = descartesPoint.y;
            ret.Z = descartesPoint.z;
            ret.Rx = descartesPoint.rx;
            ret.Ry = descartesPoint.ry;
            ret.Rz = descartesPoint.rz;
            return ret;
        }

        public DescartesPoint GetDescartes(RobotPose descartesPoint)
        {
            DescartesPoint ret = new DescartesPoint();
            ret.x = descartesPoint.X;
            ret.y = descartesPoint.Y;
            ret.z = descartesPoint.Z;
            ret.rx = descartesPoint.Rx;
            ret.ry = descartesPoint.Ry;
            ret.rz = descartesPoint.Rz;
            return ret;
        }

        public override bool MoveLinear(RobotPose pose, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }

        public override bool MoveLRelative(RobotPose offset, MotionParameters parameters)
        {
            bool rtn = false;
            this._motionMode = ERobotArmMoveMode.Pose;
            rtn = this.SetLinearVelAcc(parameters);
            rtn &= ProcessRtnMsg(this.mDashboard.RelMovLTool(GetDescartes(offset)));
            return rtn;
        }



        public override bool MoveJRelative(double[] offset, MotionParameters parameters)
        {
            bool rtn = false;
            this._motionMode = ERobotArmMoveMode.Joint;
            rtn = this.SetJointVelAcc(parameters);
            rtn &= ProcessRtnMsg(this.mDashboard.RelMovJUser(new JointPoint(offset)));
            return rtn;
        }

        public override bool MoveLRelative(RobotPose offset, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }

        public override bool MoveJRelative(double[] offset, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }


        public override bool MoveCircular(RobotPose viaPose, RobotPose targetPose, MotionParameters parameters)
        {
            bool rtn = false;
            this._motionMode = ERobotArmMoveMode.Pose;
            rtn = this.SetLinearVelAccBlend(parameters);
            rtn &= ProcessRtnMsg(this.mDashboard.ArcL(GetDescartes(viaPose), GetDescartes(targetPose)));
            return rtn;
        }

        public override bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters parameters)
        {
            throw new NotImplementedException();
        }

        public override bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters[] parameters)
        {
            throw new NotImplementedException();
        }

        //public override bool LoadProgram(string programName)
        //{
        //    string ret = this.mDashboard.RunScript(programName);
        //    return ProcessRtnMsg(ret);
        //}
        public override bool StartProgram(string programName)
        {
            if (!string.IsNullOrEmpty(programName))
            {
                string ret = this.mDashboard.RunScript(programName);
                return ProcessRtnMsg(ret);
            }

            return false;
        }

        public override bool PauseProgram()
        {
            return this.Pause();
        }

        public override bool ContinueProgram()
        {
            return this.Continue();
        }

        public override bool StopProgram()
        {
            return ProcessRtnMsg(mDashboard.Stop());
        }

        public override bool SetDigitalOutput(int port, bool value)
        {
            string ret = this.mDashboard.DigitalOutputs(port, value);
            return ProcessRtnMsg(ret);
        }


        public override bool GetDigitalInput(int port, out bool value)
        {
            string ret = this.mDashboard.DigitalInput(port);
            return this.ParseDIResponse(ret, out value);
        }

        public override bool SetAnalogOutput(int port, double value)
        {
            string ret = this.mDashboard.AO(port, value);
            return ProcessRtnMsg(ret);
        }

        public override bool GetAnalogInput(int port, out double value)
        {
            string ret = this.mDashboard.AI(port);
            return this.ParseAIResponse(ret, out value);
        }

        public override bool GetAnalogOutput(int port, out double value)
        {
            string ret = this.mDashboard.GetAO(port);
            return this.ParseAIResponse(ret, out value);
        }

        public override bool GetDigitalOutput(int port, out bool value)
        {

            string ret = this.mDashboard.GetDO(port);
            return this.ParseDIResponse(ret, out value);
        }

        public override void StopMove(bool immediate = true)
        {
             ProcessRtnMsg(mDashboard.Stop());
        }

        public override bool SetToolCoordinate(int toolIndex, RobotPose toolPose)
        {
            string posString = $"{toolPose.X},{toolPose.Y},{toolPose.Z},{toolPose.Rx},{toolPose.Ry},{toolPose.Rz}";
            string ret = this.mDashboard.SetTool(toolIndex, posString);
            return this.ProcessRtnMsg(ret);
        }

        public override bool SetGlobalUserCoordinate(int userIndex)
        {
            string ret = this.mDashboard.User(userIndex);
            return this.ProcessRtnMsg(ret);
        }
        public override bool SetUserCoordinate(int userIndex, RobotPose userPose)
        {
            string posString = $"{userPose.X},{userPose.Y},{userPose.Z},{userPose.Rx},{userPose.Ry},{userPose.Rz}";
            string ret = this.mDashboard.SetUser(userIndex, posString);
            return this.ProcessRtnMsg(ret);
        }
        public override bool SetCollisionDetection(bool enable, double sensitivity = 50)
        {
            throw new NotImplementedException();
        }


        public override bool SetSpeedLimit(double maxVelocity)
        {
            throw new NotImplementedException();
        }

        public override bool SetGlobalToolCoordinate(int toolIndex)
        {
            string ret = this.mDashboard.Tool(toolIndex);
            return this.ProcessRtnMsg(ret);
        }

        public override bool SetWorkSpaceLimit(RobotPose minLimit, RobotPose maxLimit)
        {
            throw new NotImplementedException();
        }



        public bool ParseDIResponse(string response, out bool value)
        {
            value = false;
            // 按逗号分割字符串
            string[] parts = response.Split(',');

            // 第一部分：ErrorID
            string errorId = parts[0].Trim();
            if (errorId != "0")
            {
                return false;
            }

            // 第二部分：{value}，需要提取花括号内的数字
            string valuePart = parts[1].Trim();
            Match match = Regex.Match(valuePart, @"\{(\d+)\}");
            if (match.Success)
            {
                string diValue = match.Groups[1].Value;
                value = diValue == "1" ? true : false;

            }
            else
            {
                return false;
            }
            return true;
        }


        public bool ParseAIResponse(string response, out double value)
        {
            value = -99999;
            // 按逗号分割字符串
            string[] parts = response.Split(',');

            // 第一部分：ErrorID
            string errorId = parts[0].Trim();
            if (errorId != "0")
            {
                return false;
            }

            // 第二部分：{value}，需要提取花括号内的数字
            string valuePart = parts[1].Trim();
            Match match = Regex.Match(valuePart, @"\{(\d+)\}");
            if (match.Success)
            {
                string diValue = match.Groups[1].Value;
                value = double.TryParse(diValue, out double aiValue) ? aiValue : -99999;
            }
            else
            {
                return false;
            }
            return true;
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
        public override bool Move(List<AxisBase> axes, List<double> pos, double speed, double acc, EMoveMode mode, bool isWait = true)
        {
            if (axes == null || pos == null || axes.Count != pos.Count) return false;

            _motionMode = ERobotArmMoveMode.Pose;
            var currentPose = mode == EMoveMode.Abs ? this.GetCurrentPose() : new RobotPose();
            for (int i = 0; i < axes.Count; i++)
            {
                AxisBase axis = axes[i];
                EDescartesAxis eDescartesAxis = GetDescartesAxisByIndex(axis.AxisParam.AxisCongigForUser.AxisNo);
                switch (eDescartesAxis)
                {
                    case EDescartesAxis.X:
                        currentPose.X = pos[i];
                        break;
                    case EDescartesAxis.Y:
                        currentPose.Y = pos[i];
                        break;
                    case EDescartesAxis.Z:
                        currentPose.Z = pos[i];
                        break;
                    case EDescartesAxis.Rx:
                        currentPose.Rx = pos[i];
                        break;
                    case EDescartesAxis.Ry:
                        currentPose.Ry = pos[i];
                        break;
                    case EDescartesAxis.Rz:
                        currentPose.Rz = pos[i];
                        break;
                    default:
                        throw new ArgumentException("无效的轴");
                }
            }

            bool rtn = false;
            if (mode == EMoveMode.Rel)
                rtn = this.MoveLRelative(currentPose, this.GetMotionParameters(speed, acc));
            else
                rtn = this.MoveLinear(currentPose, this.GetMotionParameters(speed, acc));

            if (isWait)
                rtn &= this.CheckMotionDone();

            return rtn;
        }


        private MotionParameters GetMotionParameters(double vel, double acc)
        {
            MotionParameters motionParameters = new MotionParameters();
            motionParameters.Velocity = vel;
            motionParameters.Acceleration = acc;
            motionParameters.Deceleration = acc;
            return motionParameters;
        }
        public override bool CheckMotionDone(List<AxisBase> axes)
        {
            return this.CheckMotionDone();
        }

        public override bool IniCoord(short coordNo, short dimension, List<AxisBase> axes, double Maxspeed, double acc)
        {
            throw new NotImplementedException();
        }
        public override bool CheckCoordMoveDone(short coordNo)
        {
            throw new NotImplementedException();
        }

        public override bool Line(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio)
        {
            throw new NotImplementedException();
        }

        public override bool Circle(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio)
        {
            throw new NotImplementedException();
        }

        public override bool VirtualInitialize(List<string> lAxis, List<string> lDI, List<string> lDO, List<string> lAI, List<string> lAO)
        {
            bool rtn = true;
            int _servoNum = lAxis.Count;
            int _diNum = lDI.Count;
            int _doNum = lDO.Count;
            int _aiNum = lAI.Count;
            int _aoNum = lAO.Count;
            string moduleNmae = "机械手";
            try
            {
                MotionCardParam motionCardParam = this.DeviceParam as MotionCardParam;
                motionCardParam.ClearDeviceComponents();
                this.DeviceComponents.Clear();
                List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();

                for (int i = 0; i < _servoNum ; i++)
                {
                    IAxis axis = new DobotCRAAxis(this)
                    {
                        AxisParam = new AxisParam()
                        {
                            CardNo = 0,
                            CardID = this.ID,

                            //默认值
                            AxisCongigForUser = new AxisConfigForUser()
                            {
                                AxisName = lAxis[i],
                                AxisNo = (uint)i,
                                ModuleName = moduleNmae,
                                MaxSpeed = 500,
                                JogSpeed = 50,
                                SoftLimitML = -500,
                                SoftLimitPL = 500,
                                AxisBand = 5,
                                PerPulse = 1000,
                                SLinetime = 50,
                                StaTime = 20
                            },
                            //AxisCongigForGoHome = new AxisCongigForGoHome
                            //{
                            //    AxisName = lAxis[2 * i],
                            //    AxisNo = (uint)i,
                            //    ModuleName = lAxis[2 * i + 1],
                            //    HomeSpeed1 = 100,
                            //    HomeSpeed2 = 10,
                            //    HomeAcc = 1000,
                            //    HomeDec = 1000,
                            //    HomeDir = EHomeDir.Negative,
                            //    HomeMode = 8,
                            //    HomePos = 0,
                            //    HomePriority = 0,
                            //    HomeShift = 0,
                            //    IsHomeDone = false,
                            //}
                        }
                    };
                    motionCardParam.Axes.Add(axis);
                    deviceComponents.Add(axis);
                }
                this.DeviceComponents.Add(deviceComponents);

                List<IDeviceComponent> digitalInputs = new List<IDeviceComponent>();
                for (int i = 0; i < _diNum; i++)
                {
                     DobotCRA_DI digitInput = new DobotCRA_DI(this)
                    {
                        CardNo = 0,
                        Index = (uint)i,
                        ModuleName = moduleNmae,
                        Name = lDI[i]
                    };
                    motionCardParam.DigitInputs.Add(digitInput);
                    digitalInputs.Add(digitInput);
                }
                this.DeviceComponents.Add(digitalInputs);

                List<IDeviceComponent> digitalOutputs = new List<IDeviceComponent>();
                for (int i = 0; i < _doNum ; i++)
                {
                    DobotCRA_DO digitOutput = new DobotCRA_DO(this)
                    {
                        CardNo = 0,
                        Index = (uint)i,
                        ModuleName = moduleNmae,
                        Name = lDO[i],
                        DefultValue = false,
                    };
                    motionCardParam.DigitOutputs.Add(digitOutput);
                    digitalOutputs.Add(digitOutput);
                }
                this.DeviceComponents.Add(digitalOutputs);


                List<IDeviceComponent> analogInputs = new List<IDeviceComponent>();
                for (int i = 0; i < _aiNum; i++)
                {
                    DobotCRA_AI analogInput = new DobotCRA_AI(this)
                    {
                        CardNo = 0,
                        Index = (uint)i,
                        ModuleName = lAI[i],
                        Name = lAI[i],
                        ResutionB = 0,
                        ResutionK = 1
                    };
                    motionCardParam.AnalogInputs.Add(analogInput);
                    analogInputs.Add(analogInput);
                }
                this.DeviceComponents.Add(analogInputs);

                List<IDeviceComponent> analogOutputs = new List<IDeviceComponent>();
                for (int i = 0; i < _aoNum; i++)
                {
                    if (string.IsNullOrEmpty(lAO[i])) continue;
                    DobotCRA_AO analogOutput = new DobotCRA_AO(this)
                    {
                        CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                        Index = (uint)i,
                        ModuleName = lAO[i],
                        Name = lAO[i],
                        DefultValue = 100,
                        ResutionB = 0,
                        ResutionK = 1
                    };
                    motionCardParam.AnalogOutputs.Add(analogOutput);
                    analogOutputs.Add(analogOutput);
                }

                this.DeviceComponents.Add(analogOutputs);

                this.DeviceParam = motionCardParam;
            }
            catch (Exception ex)
            {
                this.ErrInfo = ex.Message;
                rtn = false;
            }

            return rtn;
        }

        public override bool SetPosCompareParam(PosCompareParam posCompareParam)
        {
            throw new NotImplementedException();
        }

        public override bool SetSingleAxisCompareData(short comPort, AxisBase axis, List<double> points, List<double> err)
        {
            throw new NotImplementedException();
        }

        public override bool SetPosCompareData(short comPort, List<AxisBase> axes, List<List<double>> points, List<double> err)
        {
            throw new NotImplementedException();
        }

        public override bool PosCompareStart(short comPort)
        {
            throw new NotImplementedException();
        }

        public override bool PosCompareStop(short comPort)
        {
            throw new NotImplementedException();
        }

        public override bool CheckPosCompareDone(short comPort, int number)
        {
            throw new NotImplementedException();
        }

        public override bool CompareManualOutput(PosCompareParam posCompareParam)
        {
            throw new NotImplementedException();
        }

        public override bool GetRealTrigPos(List<AxisBase> axes, List<List<double>> points)
        {
            throw new NotImplementedException();
        }

        public override bool Circle(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accss, List<double> blendRatios)
        {
            throw new NotImplementedException();
        }
    }
}
