using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.WpfPropertyGrid;

namespace Mars.SP.HardWare.RobotArm
{
    public class DobotCRAParam : SixAxisRobotArmParam
    {
        public DobotCRAParam() { }
        public DobotCRAParam(SixAxisRobotArmBase robotArmSixAxisBase) : base(robotArmSixAxisBase)
        {
        }

        [PropertyOrder(4)]
        [Category("通讯参数")]
        [DisplayName("反馈端口")]
        public string FeedbackPort { get; set; } = string.Empty;
    }

    public enum DobotRobotMode
    {
        ROBOT_MODE_INIT = 1,// 初始化状态
        ROBOT_MODE_BRAKE_OPEN = 2,// 有任意关节的抱闸松开
        ROBOT_MODE_POWEROFF = 3,// 机械臂下电状态
        ROBOT_MODE_DISABLED = 4,//未使能（无抱闸松开）
        ROBOT_MODE_ENABLE = 5,//使能且空闲
        ROBOT_MODE_BACKDRIVE = 6,// 拖拽模式（关节拖拽或力控拖拽）
        ROBOT_MODE_RUNNING = 7,// 运行状态(工程，TCP队列运动等)
        ROBOT_MODE_SINGLE = 8,//MOVE 单次运动状态（点动、RunTo等）
        ROBOT_MODE_ERROR = 9,//有未清除的报警。此状态优先级最高。//无论机械臂处于什么状态，有报警时都返回9
        ROBOT_MODE_PAUSE = 10,// 暂停状态
        ROBOT_MODE_COLLISION = 11,// 碰撞检测触发状态
    }
}
