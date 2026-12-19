using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Microsoft.Win32;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// RobotArm.xaml 的交互逻辑
    /// </summary>
    public partial class RobotArmDemoView
    {
        private System.Timers.Timer _timer = new System.Timers.Timer();
        public RobotArmDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += MotionCardDemoView_Loaded;
            this.Unloaded += MotionCardDemoView_Unloaded;
        }

        public RobotArmDemoView(SixAxisRobotArmBase robotArmBase) : this()
        {
            PosCollection.Initialize();
            PassPosCollection.Initialize();
            TargetPosCollection.Initialize();

            this.RobotArmBase = robotArmBase;
            this.MotionCardBase = robotArmBase;
            PosCollection.SixAxisRobotArmBase = robotArmBase;
            PassPosCollection.SixAxisRobotArmBase = robotArmBase;
            TargetPosCollection.SixAxisRobotArmBase = robotArmBase;
        }

        //public static readonly DependencyProperty RobotArmBaseProperty = DependencyProperty.Register("RobotArmBase", typeof(SixAxisRobotArmBase), typeof(RobotArmDemoView), new PropertyMetadata());
        //public SixAxisRobotArmBase RobotArmBase
        //{
        //    get => (SixAxisRobotArmBase)GetValue(RobotArmBaseProperty);
        //    set => SetValue(RobotArmBaseProperty, value);
        //}

        private SixAxisRobotArmBase _sixAxisRobotArmBase;
        public SixAxisRobotArmBase RobotArmBase
        {
            get => this._sixAxisRobotArmBase;
            set => UpdateProperty(ref _sixAxisRobotArmBase, value);
        }

        private MotionCardBase _motionCardBase;
        public MotionCardBase MotionCardBase
        {
            get => this._motionCardBase;
            set => UpdateProperty(ref _motionCardBase, value);
        }

        public SixAxisRobotArmPosCollection PosCollection { get; set; } = new SixAxisRobotArmPosCollection() { PosName="测试"};
        public SixAxisRobotArmPosCollection PassPosCollection { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "途径点" };
        public SixAxisRobotArmPosCollection TargetPosCollection { get; set; } = new SixAxisRobotArmPosCollection() { PosName = "目标点" };

        private string _programPath;
        public string ProgramPath
        {
            get => this._programPath;
            set => UpdateProperty(ref _programPath, value);
        }

        private void MotionCardDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
        }

        private void MotionCardDemoView_Loaded(object sender, RoutedEventArgs e)
        {

            _timer = new Timer();
            _timer.Interval = 200;
            _timer.Elapsed += Timer_Elapsed;
            _timer.Start();

        }
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this.RobotMoveOperateView.Refersh();
        }

      
        private void BtnConnectRobot_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowResultMessage(() => 
            {
               return this.RobotArmBase.Initialize();
                
            },"连接");
            
        }

        private void BtnDisConnectRobot_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                 this.RobotArmBase.Close();

            }, "断开");
        }

        private void StartDrag_Btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                ErrorProcessHelper.CatchAndShowResultMessage(() =>
                {
                    return this.RobotArmBase.StartDrag();

                }, button.Content.ToString());
            }
        }

        private void StopDrag_Btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                ErrorProcessHelper.CatchAndShowResultMessage(() =>
                {
                    return this.RobotArmBase.StopDrag();

                }, button.Content.ToString());
            }
        }

        private void MoveCirlePath_Btn_Click(object sender, RoutedEventArgs e)
        {
            var motionParam = RobotMoveOperateView.GetMotionParam(20);
            RobotPose robotPose1 = new RobotPose()
            {
                X = this.PassPosCollection.AxisList[0].Pos,
                Y = this.PassPosCollection.AxisList[1].Pos,
                Z = this.PassPosCollection.AxisList[2].Pos,
                Rx = this.PassPosCollection.AxisList[3].Pos,
                Ry = this.PassPosCollection.AxisList[4].Pos,
                Rz = this.PassPosCollection.AxisList[5].Pos,
            };
            RobotPose robotPose2 = new RobotPose()
            {
                X = this.TargetPosCollection.AxisList[0].Pos,
                Y = this.TargetPosCollection.AxisList[1].Pos,
                Z = this.TargetPosCollection.AxisList[2].Pos,
                Rx = this.TargetPosCollection.AxisList[3].Pos,
                Ry = this.TargetPosCollection.AxisList[4].Pos,
                Rz = this.TargetPosCollection.AxisList[5].Pos,
            };
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.RobotArmBase.MoveCircular(robotPose1, robotPose2, motionParam);
            });
        }

        private void MoveS_Btn_Click(object sender, RoutedEventArgs e)
        {
            var motionParam = RobotMoveOperateView.GetMotionParam(20);
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                RobotPose robotPose1 = new RobotPose()
                {
                    X = this.PassPosCollection.AxisList[0].Pos,
                    Y = this.PassPosCollection.AxisList[1].Pos,
                    Z = this.PassPosCollection.AxisList[2].Pos,
                    Rx = this.PassPosCollection.AxisList[3].Pos,
                    Ry = this.PassPosCollection.AxisList[4].Pos,
                    Rz = this.PassPosCollection.AxisList[5].Pos,
                };
                RobotPose robotPose2 = new RobotPose()
                {
                    X = this.TargetPosCollection.AxisList[0].Pos,
                    Y = this.TargetPosCollection.AxisList[1].Pos,
                    Z = this.TargetPosCollection.AxisList[2].Pos,
                    Rx = this.TargetPosCollection.AxisList[3].Pos,
                    Ry = this.TargetPosCollection.AxisList[4].Pos,
                    Rz = this.TargetPosCollection.AxisList[5].Pos,
                };

                RobotPose robotPose3 = new RobotPose()
                {
                    X = this.TargetPosCollection.AxisList[0].Pos+10,
                    Y = this.TargetPosCollection.AxisList[1].Pos,
                    Z = this.TargetPosCollection.AxisList[2].Pos,
                    Rx = this.TargetPosCollection.AxisList[3].Pos,
                    Ry = this.TargetPosCollection.AxisList[4].Pos,
                    Rz = this.TargetPosCollection.AxisList[5].Pos,
                };
                RobotPose robotPose4 = new RobotPose()
                {
                    X = this.TargetPosCollection.AxisList[0].Pos+20,
                    Y = this.TargetPosCollection.AxisList[1].Pos,
                    Z = this.TargetPosCollection.AxisList[2].Pos,
                    Rx = this.TargetPosCollection.AxisList[3].Pos,
                    Ry = this.TargetPosCollection.AxisList[4].Pos,
                    Rz = this.TargetPosCollection.AxisList[5].Pos,
                };


                this.RobotArmBase.MovS(new RobotPose[] { robotPose1, robotPose2 , robotPose3, robotPose4 }, motionParam);
            });
        }

        private void GetPath_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if ((bool)ofd.ShowDialog())
            {
                this.ProgramPath = ofd.FileName;
            }
        }

        private void StartProgram_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this.RobotArmBase.StartProgram(this.ProgramPath);
            });
        }
    }
}
