using Mars.SP.Common;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Windows.Controls.WpfPropertyGrid;
using System.Windows.Data;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.HardWare
{
    public interface ISixAxisRobotArm
    {
        // ==================== 连接与状态 ====================

        /// <summary>
        /// 连接机械手
        /// </summary>
        /// <param name="ip">IP地址或设备路径</param>
        /// <param name="port">端口号</param>
        /// <returns>连接是否成功</returns>
        bool Connect();

        /// <summary>
        /// 断开连接
        /// </summary>
        void Disconnect();

        /// <summary>
        /// 获取当前状态
        /// </summary>
        RobotStatus GetStatus();

        /// <summary>
        /// 清除错误
        /// </summary>
        bool ClearError();

        /// <summary>
        /// 获取错误信息
        /// </summary>
        string GetErrorInfo();

        // ==================== 基本控制 ====================

        /// <summary>
        /// 使能机器人
        /// </summary>
        bool Enable(bool enable);

        /// <summary>
        /// 停止机器人
        /// </summary>
        /// <returns></returns>
        bool Stop();

        /// <summary>
        /// 暂停机器人
        /// </summary>
        /// <returns></returns>
        bool Pasue();

        /// <summary>
        /// 继续机器人
        /// </summary>
        /// <returns></returns>
        bool Continue();                                                                                                            


        /// <summary>
        /// 急停
        /// </summary>
        void EmergencyStop();

        // ==================== 运动控制 ====================

        bool JogMove(EJointAxis jointAxis, EJogDirection direction, MotionParameters parameters);
        bool JogMove(string jointAxisName, EJogDirection direction, MotionParameters parameters);

        bool JogMove(EDescartesAxis jointAxis, EJogDirection direction, MotionParameters parameters);
        bool Move(EJointAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters);
        bool Move(EDescartesAxis axis, double pos, EMoveMode eMoveMode, MotionParameters parameters);

        /// <summary>
        /// 关节运动
        /// </summary>
        /// <param name="joints">关节角度数组</param>
        /// <param name="parameters">运动参数</param>
        bool MoveJoints(double[] joints, MotionParameters parameters);
        /// <summary>
        /// 关节运动
        /// </summary>
        /// <param name="joints">关节角度数组</param>
        /// <param name="parameters">运动参数</param>
        bool MoveJoints(double[] joints, MotionParameters[] parameters);

        /// <summary>
        /// 直线运动
        /// </summary>
        /// <param name="pose">目标位姿</param>
        /// <param name="parameters">运动参数</param>
        bool MoveLinear(RobotPose pose, MotionParameters parameters);
        /// <summary>
        /// 直线运动
        /// </summary>
        /// <param name="pose">目标位姿</param>
        /// <param name="parameters">运动参数</param>
        bool MoveLinear(RobotPose pose, MotionParameters[] parameters);

        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="offset">相对偏移量</param>
        /// <param name="parameters">运动参数</param>
        bool MoveLRelative(RobotPose offset, MotionParameters parameters);
        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="offset">相对偏移量</param>
        /// <param name="parameters">运动参数</param>
        bool MoveLRelative(RobotPose offset, MotionParameters[] parameters);

        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="offset">相对偏移量</param>
        /// <param name="parameters">运动参数</param>
        bool MoveJRelative(double[] offset, MotionParameters parameters);
        /// <summary>
        /// 相对运动
        /// </summary>
        /// <param name="offset">相对偏移量</param>
        /// <param name="parameters">运动参数</param>
        bool MoveJRelative(double[] offset, MotionParameters[] parameters);

        /// <summary>
        /// 圆弧运动
        /// </summary>
        /// <param name="viaPose">经过点</param>
        /// <param name="targetPose">目标点</param>
        /// <param name="parameters">运动参数</param>
        bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters parameters);
        /// <summary>
        /// 圆弧运动
        /// </summary>
        /// <param name="viaPose">经过点</param>
        /// <param name="targetPose">目标点</param>
        /// <param name="parameters">运动参数</param>
        bool MoveCircular(RobotPose[] viaPose, RobotPose targetPose, MotionParameters[] parameters);

        bool MoveS(EDescartesAxis axis, double[] pos, EMoveMode eMoveMode, MotionParameters parameters);

        /// <summary>
        /// 连续运动
        /// </summary>
        /// <param name="posArray">目标点</param>
        /// <param name="parameters">运动参数</param>
        bool MovS(RobotPose[] posArray, MotionParameters parameters);
        /// <summary>
        /// 连续运动
        /// </summary>
        /// <param name="posArray">目标点</param>
        /// <param name="parameters">运动参数</param>
        bool MovS(RobotPose[] posArray, MotionParameters[] parameters);
        

        /// <summary>
        /// 停止运动
        /// </summary>
        /// <param name="immediate">是否立即停止</param>
        void StopMove(bool immediate = true);
        bool StartDrag();
        bool StopDrag();


        // ==================== 位姿获取 ====================

        /// <summary>
        /// 获取当前位姿
        /// </summary>
        /// <param name="coordinateSystem">坐标系</param>
        RobotPose GetCurrentPose(CoordinateSystem coordinateSystem = CoordinateSystem.Base);

        RobotPose GetTargetPos(CoordinateSystem coordinateSystem = CoordinateSystem.Base);

        /// <summary>
        /// 获取关节角度
        /// </summary>
        double[] GetCurrenJointAngles();

        /// <summary>
        /// 获取关节角度
        /// </summary>
        double[] GetTargetJointAngles();

        /// <summary>
        /// 检查是否到达目标位置
        /// </summary>
        /// <param name="overtime">超时时间</param>
        /// <param name="tolerance">允许误差</param>
        /// <returns></returns>
        bool CheckMotionDone(int overtime,double tolerance = 0.1);

        // ==================== 坐标设置 ====================

        /// <summary>
        /// 设置工具坐标系
        /// </summary>
        /// <param name="toolIndex">工具编号</param>
        bool SetGlobalToolCoordinate(int toolIndex);

        /// <summary>
        /// 设置工具坐标系
        /// </summary>
        /// <param name="toolIndex">工具编号</param>
        /// <param name="toolPose">工具位姿</param>
        bool SetToolCoordinate(int toolIndex, RobotPose toolPose);


        /// <summary>
        /// 设置用户坐标系
        /// </summary>
        /// <param name="userIndex">用户坐标系编号</param>
        bool SetGlobalUserCoordinate(int userIndex);

        /// <summary>
        /// 设置用户坐标系
        /// </summary>
        /// <param name="userIndex">用户坐标系编号</param>
        /// <param name="userPose">用户坐标系位姿</param>
        bool SetUserCoordinate(int userIndex, RobotPose userPose);


        // ==================== IO控制 ====================

        /// <summary>
        /// 设置数字输出
        /// </summary>
        /// <param name="port">端口号</param>
        /// <param name="value">输出值</param>
        bool SetDigitalOutput(int port, bool value);

        /// <summary>
        /// 获取数字输入
        /// </summary>
        /// <param name="port">端口号</param>
        bool GetDigitalInput(int port,out bool value);

        /// <summary>
        /// 获取数字输出
        /// </summary>
        /// <param name="port">端口号</param>
        bool GetDigitalOutput(int port, out bool value);
        bool GetIsInPosState();

        /// <summary>
        /// 设置模拟输出
        /// </summary>
        /// <param name="port">端口号</param>
        /// <param name="value">输出值(0-1)</param>
        bool SetAnalogOutput(int port, double value);

        /// <summary>
        /// 获取模拟输入
        /// </summary>
        /// <param name="port">端口号</param>
        bool GetAnalogInput(int port, out double value);
        /// <summary>
        /// 获取模拟输入
        /// </summary>
        /// <param name="port">端口号</param>
        bool GetAnalogOutput(int port, out double value);

        // ==================== 程序控制 ====================

        /// <summary>
        /// 加载程序
        /// </summary>
        /// <param name="programName">程序名</param>
        //bool LoadProgram(string programName);

        /// <summary>
        /// 启动程序
        /// </summary>
        bool StartProgram(string programName);

        /// <summary>
        /// 停止程序
        /// </summary>
        bool StopProgram();

        /// <summary>
        /// 暂停程序
        /// </summary>
        bool PauseProgram();

        /// <summary>
        /// 继续程序
        /// </summary>
        /// <returns></returns>
        bool ContinueProgram();

        // ==================== 安全功能 ====================

        /// <summary>
        /// 设置碰撞检测
        /// </summary>
        /// <param name="enable">是否启用</param>
        /// <param name="sensitivity">灵敏度</param>
        bool SetCollisionDetection(bool enable, double sensitivity = 50.0);

        /// <summary>
        /// 设置工作空间限制
        /// </summary>
        /// <param name="minLimit">最小限制</param>
        /// <param name="maxLimit">最大限制</param>
        bool SetWorkSpaceLimit(RobotPose minLimit, RobotPose maxLimit);

        /// <summary>
        /// 设置安全速度限制
        /// </summary>
        /// <param name="maxVelocity">最大速度(%)</param>
        bool SetSpeedLimit(double maxVelocity);

        // ==================== 事件 ====================

        /// <summary>
        /// 状态变化事件
        /// </summary>
        event Action<RobotStatus> StatusChanged;

        /// <summary>
        /// 错误发生事件
        /// </summary>
        event Action<string> OnErrorOccurred;

        /// <summary>
        /// 运动完成事件
        /// </summary>
        event Action<string> OnMotionCompleted;

        /// <summary>
        /// 碰撞检测事件
        /// </summary>
        event Action OnCollisionDetected;
    }

    /// <summary>
    /// 运动模式
    /// </summary>
    public enum MotionMode
    {
        Linear = 2,          // 直线运动
        Circular = 3,        // 圆弧运动
        Relative = 4,        // 相对运动
        CP = 5,             // 连续轨迹运动
        Palletizing = 6      // 码垛运动
    }

    public enum ERobotArmMoveMode
    {
        [Description("位姿运动")]
        Pose = 0,           // 位姿运动
        [Description("关节运动")]
        Joint = 1,           // 关节运动
    }

    /// <summary>
    /// 坐标系类型
    /// </summary>
    public enum CoordinateSystem
    {
        World = 0,          // 世界坐标系
        Base = 1,           // 基座标系
        Tool = 2,           // 工具坐标系
        User = 3,           // 用户坐标系
        Joint = 4           // 关节坐标系
    }

    public enum EJointAxis
    {
        J1, J2, J3, J4, J5, J6,
    }

    public enum EDescartesAxis
    {
       X, Y, Z, Rx, Ry, Rz
    }


    public enum EJogDirection
    {
        Positive = 1,
        Negative = -1
    }



    /// <summary>
    /// 机器人位姿
    /// </summary>
    public class RobotPose : NotifyPropertyChanged
    {

        private double _x;
        // X位置 (mm)
        public double X
        {
            get => _x;
            set => UpdateProperty(ref _x, value);
        }

        private double _y;
        public double Y
        {
            get => _y;
            set => UpdateProperty(ref _y, value);
        }
        private double _z;
        public double Z
        {
            get => _z;
            set => UpdateProperty(ref _z, value);
        }
        private double _rx;
        public double Rx
        {
            get => _rx;
            set => UpdateProperty(ref _rx, value);
        }
        private double _ry;
        public double Ry
        {
            get => _ry;
            set => UpdateProperty(ref _ry, value);
        }
        private double _rz;
        public double Rz
        {
            get => _rz;
            set => UpdateProperty(ref _rz, value);
        }

        private double _joint1;
        public double Joint1
        {
            get => _joint1;
            set => UpdateProperty(ref _joint1, value);
        }

        private double _joint2;
        public double Joint2
        {
            get => _joint2;
            set => UpdateProperty(ref _joint2, value);
        }

        private double _joint3;
        public double Joint3
        {
            get => _joint3;
            set => UpdateProperty(ref _joint3, value);
        }
        private double _joint4;
        public double Joint4
        {
            get => _joint4;
            set => UpdateProperty(ref _joint4, value);
        }
        private double _joint5;
        public double Joint5
        {
            get => _joint5;
            set => UpdateProperty(ref _joint5, value);
        }
        private double _joint6;
        public double Joint6
        {
            get => _joint6;
            set => UpdateProperty(ref _joint6, value);
        }

        public override string ToString()
        {
            return $"X:{X:F2}, Y:{Y:F2}, Z:{Z:F2}, Rx:{Rx:F2}, Ry:{Ry:F2}, Rz:{Rz:F2}";
        }

        public (double x, double y, double z, double rx, double ry, double rz) GetRobotOffset(RobotPose robotPose)
        {
            return (this.X - robotPose.X, this.Y - robotPose.Y, this.Z - robotPose.Z, this.Rx - robotPose.Rx, this.Ry - robotPose.Ry, this.Rz - robotPose.Rz);
        }

        public static RobotPose operator -(RobotPose a, RobotPose b)
        {
            return new RobotPose
            {
                X = a.X - b.X,
                Y = a.Y - b.Y,
                Z = a.Z - b.Z,
                Rx = a.Rx - b.Rx,
                Ry = a.Ry - b.Ry,
                Rz = a.Rz - b.Rz
            };
        }

        public static RobotPose operator +(RobotPose a, RobotPose b)
        {
            return new RobotPose
            {
                X = a.X + b.X,
                Y = a.Y + b.Y,
                Z = a.Z + b.Z,
                Rx = a.Rx + b.Rx,
                Ry = a.Ry + b.Ry,
                Rz = a.Rz + b.Rz
            };
        }

        public double MaxOffset(RobotPose other)
        {
            double max = Math.Abs(this.X - other.X);
            max = Math.Max(max, Math.Abs(this.Y - other.Y));
            max = Math.Max(max, Math.Abs(this.Z - other.Z));
            if (Math.Abs(this.Rx - other.Rx) > 359.5)
                max = Math.Max(max, Math.Abs(this.Rx) - Math.Abs(other.Rx));
            else max = Math.Max(max, Math.Abs(this.Rx - other.Rx));

            if (Math.Abs(this.Ry - other.Ry) > 359.5)
                max = Math.Max(max, Math.Abs(this.Ry) - Math.Abs(other.Ry));
            else
                max = Math.Max(max, Math.Abs(this.Ry - other.Ry));

            if (Math.Abs(this.Rz - other.Rz) > 359.5)
                max = Math.Max(max, Math.Abs(this.Rz) - Math.Abs(other.Rz));
            else
                max = Math.Max(max, Math.Abs(this.Rz - other.Rz));
            return max;
        }

        public double[] PosArray => new double[] { this._x, this._y, this._z, this._rx, this._ry, this._rz };
        public double[] JointArray => new double[] { this._joint1, this._joint2, this._joint3, this._joint4, this._joint5, this._joint6 };

        public RobotPose Clone()
        {
            return new RobotPose()
            {
                Joint1 = Joint1,
                Joint2 = Joint2,
                Joint3 = Joint3,
                Joint4 = Joint4,
                Joint5 = Joint5,
                Joint6 = Joint6,
                X = X,
                Y = Y,
                Z = Z,
                Rx = Rx,
                Ry = Ry,
                Rz = Rz,
            };
        }
    }

    /// <summary>
    /// 运动参数
    /// </summary>
    public struct MotionParameters
    {
        public double Velocity;     // 速度 (mm/s 或 %)
        public double Acceleration; // 加速度 (mm/s² 或 %)
        public double Deceleration; // 减速度 (mm/s² 或 %)
        public double Jerk;         // 加加速度
        public double BlendRadius;  // 过渡半径
        public bool Fine;           // 精确到位

        public static MotionParameters Default => new MotionParameters
        {
            Velocity = 100,
            Acceleration = 50,
            Deceleration = 50,
            Jerk = 10,
            BlendRadius = 5,
            Fine = true
        };
    }

    /// <summary>
    /// 机器人状态
    /// </summary>
    public enum RobotStatus
    {
        Disconnected = 0,
        Connected = 1,
        Initializing = 2,
        Idle = 3,
        Moving = 4,
        Paused = 5,
        Running = 6,
        Error = 7,
        EmergencyStop = 8,
        Teach = 9,
        Auto = 10,

        Enble = 11,
        Disable = 12,
        PowerOff = 13,
        Dragging,
        Demo,
        Collision,
        Unknown
    }

    /// <summary>
    /// 工作空间限制
    /// </summary>
    public struct WorkspaceLimit
    {
        public RobotPose MinLimit;
        public RobotPose MaxLimit;
        public bool[] AxisLimitEnable;
    }

    public class SixAxisRobotArmParam : MotionCardParam
    {
        public SixAxisRobotArmParam() { }
        public SixAxisRobotArmParam(MotionCardBase motionCardBase) : base(motionCardBase)
        {
            _robotArmSixAxisBase = motionCardBase as SixAxisRobotArmBase;
            this._cardBase = motionCardBase as SixAxisRobotArmBase;
        }

        [XmlIgnore]
        public SixAxisRobotArmBase _robotArmSixAxisBase;

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("IP地址")]
        public string IP { get; set; } = string.Empty;
        [PropertyOrder(4)]
        [Category("通讯参数")]
        [DisplayName("端口号")]
        public string Port { get; set; } = string.Empty;

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("连接次数")]
        public uint ConnectTimes { get; set; }

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("是否重连")]
        public bool IsAutoReConnect { get; set; }

        [PropertyOrder(3)]
        [Category("通讯参数")]
        [DisplayName("是否为客户端")]
        public bool IsClient { get; set; } = true;

        [PropertyOrder(1)]
        [Category("运动参数")]
        [DisplayName("速度 (mm/s 或 %)")]
        public double Velocity { get; set; } = 20;    // 速度 (mm/s 或 %)
        [PropertyOrder(2)]
        [Category("运动参数")]
        [DisplayName("加速度 (mm/s² 或 %)")]
        public double Acceleration { get; set; } = 20; // 加速度 (mm/s² 或 %)

        [PropertyOrder(3)]
        [Category("运动参数")]
        [DisplayName("减速度 (mm/s² 或 %)")]
        public double Deceleration { get; set; } = 20;// 减速度 (mm/s² 或 %)

        [PropertyOrder(4)]
        [Category("运动参数")]
        [DisplayName("加加速")]
        public double Jerk { get; set; } = 20;         // 加加速度

        [PropertyOrder(5)]
        [Category("运动参数")]
        [DisplayName("过渡半径")]
        public double BlendRadius { get; set; } = 50;  // 过渡半径

        [PropertyOrder(5)]
        [Category("控制参数")]
        [DisplayName("用户坐标系序号")]
        public int UserCoordIndex { get; set; } = 0;
        [PropertyOrder(5)]
        [Category("控制参数")]
        [DisplayName("工具坐标系序号")]
        public int ToolCoordIndex { get; set; } = 0;



        private RobotStatus _robotStatus;
        [XmlIgnore]
        public RobotStatus RobotStatus
        {
            get => _robotStatus;
            set => UpdateProperty(ref _robotStatus, value);
        }

        private RobotPose _robotPose= new RobotPose();

        

        [XmlIgnore]
        public RobotPose RobotPose
        {
            get => _robotPose;
            set => UpdateProperty(ref _robotPose, value);
        }

        public int DINumb { get; set; }
        public int DONumb { get; set; }
        public int AINumb { get; set; }
        public int AONumb { get; set; }

        public override bool Write(XmlTextWriter writer)
        {
            if (writer == null) return false;

            SerializeHelper.Write(writer, this);

            return true;
           
        }

        public override bool Read(XmlNode node)
        {
            bool rtn = false;
            if (node == null) return rtn;

            // 1. 从 XmlNode 创建 XmlReader
            SerializeHelper.Read(node, this);
            this.SplitDeviceComponents();
            return rtn;
        }

        //public List<IDigitInput> DigitInputs { get; set; } = new List<IDigitInput>();
        //public List<IDigitOutput> DigitOutputs { get; set; } = new List<IDigitOutput>();
        //public List<IAnalogInput> AnalogInputs { get; set; } = new List<IAnalogInput>();
        //public List<IAnalogOutput> AnalogOutputs { get; set; } = new List<IAnalogOutput>();
    }
}
