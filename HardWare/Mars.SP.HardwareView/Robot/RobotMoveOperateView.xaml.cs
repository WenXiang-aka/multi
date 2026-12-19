using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// RobotMoveOperateView.xaml 的交互逻辑
    /// </summary>
    public partial class RobotMoveOperateView
    {
        public RobotMoveOperateView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty RobotArmBaseProperty = DependencyProperty.Register("RobotArmBase", typeof(SixAxisRobotArmBase), typeof(RobotMoveOperateView), new PropertyMetadata());

        public SixAxisRobotArmBase RobotArmBase
        {
            get => (SixAxisRobotArmBase)GetValue(RobotArmBaseProperty);
            set => SetValue(RobotArmBaseProperty, value);
        }

        public ObservableCollection<string> AxisNameList { get; set; } = new ObservableCollection<string>();

        private ERobotArmMoveMode _moveMode;
        public ERobotArmMoveMode CurrentMoveMode
        {
            get => _moveMode;
            set => UpdateProperty(ref _moveMode, value);
        }

        private string _axis1Name;
        public string Axis1Name
        {
            get => _axis1Name;
            set => UpdateProperty(ref _axis1Name, value);
        }

        private string _axis2Name;
        public string Axis2Name
        {
            get => _axis2Name;
            set => UpdateProperty(ref _axis2Name, value);
        }

        private string _axis3Name;
        public string Axis3Name
        {
            get => _axis3Name;
            set => UpdateProperty(ref _axis3Name, value);
        }

        private string _axis4Name;
        public string Axis4Name
        {
            get => _axis4Name;
            set => UpdateProperty(ref _axis4Name, value);
        }
        private string _axis5Name;
        public string Axis5Name
        {
            get => _axis5Name;
            set => UpdateProperty(ref _axis5Name, value);
        }

        private string _axis6Name;
        public string Axis6Name
        {
            get => _axis6Name;
            set => UpdateProperty(ref _axis6Name, value);
        }

        private string _currentAxisName;
        public string CurrentAxisName
        {
            get => _currentAxisName;
            set => UpdateProperty(ref _currentAxisName, value);
        }

        private double _velocity = 10;
        public double Velocity
        {
            get => _velocity;
            set => UpdateProperty(ref _velocity, value);
        }

        private double _relativeMoveValue = 1;
        public double RelativeMoveValue
        {
            get => _relativeMoveValue;
            set => UpdateProperty(ref _relativeMoveValue, value);
        }

        private double _absMoveValue = 10;
        public double AbsMoveValue
        {
            get => _absMoveValue;
            set => UpdateProperty(ref _absMoveValue, value);
        }

        private double pos1;
        public double Pos1
        {
            get => pos1;
            set => UpdateProperty(ref pos1, value);
        }

        private double pos2;
        public double Pos2
        {
            get => pos2;
            set => UpdateProperty(ref pos2, value);
        }

        private double pos3;
        public double Pos3
        {
            get => pos3;
            set => UpdateProperty(ref pos3, value);
        }

        private double pos4;
        public double Pos4
        {
            get => pos4;
            set => UpdateProperty(ref pos4, value);
        }

        private double pos5;
        public double Pos5
        {
            get => pos5;
            set => UpdateProperty(ref pos5, value);
        }

        private double pos6;
        public double Pos6
        {
            get => pos6;
            set => UpdateProperty(ref pos6, value);
        }

        private void MoveModeSelectCombox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox != null)
            {
                if (comboBox.SelectedIndex == 0)
                {
                    this.Axis1Name = "X";
                    this.Axis2Name = "Y";
                    this.Axis3Name = "Z";
                    this.Axis4Name = "Rx";
                    this.Axis5Name = "Ry";
                    this.Axis6Name = "Rz";
                }
                else
                {
                    this.Axis1Name = "J1";
                    this.Axis2Name = "J2";
                    this.Axis3Name = "J3";
                    this.Axis4Name = "J4";
                    this.Axis5Name = "J5";
                    this.Axis6Name = "J6";
                }

                this.AxisNameList.Clear();
                this.AxisNameList.Add(this.Axis1Name);
                this.AxisNameList.Add(this.Axis2Name);
                this.AxisNameList.Add(this.Axis3Name);
                this.AxisNameList.Add(this.Axis4Name);
                this.AxisNameList.Add(this.Axis5Name);
                this.AxisNameList.Add(this.Axis6Name);
            }
        }

        public void Refersh()
        {
            this.Dispatcher.Invoke(() =>
            {
                if (RobotArmBase != null)
                    if (this.RobotArmBase.DeviceState == EDeviceState.Initialized)
                    {
                        var pos = this.RobotArmBase.GetCurrentPose();
                        this.SetCurrentPosValue(pos);
                        this.RobotArmBase.GetStatus();
                        this.RobotArmBase.deviceParam.Axes.ForEach(a =>
                        {
                            AxisStatus axisStatus = new AxisStatus();
                            a.GetAxisStatus(out axisStatus);
                            a.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;
                            a.AxisParam.AxisStatus.InPos = axisStatus.InPos;
                            a.AxisParam.AxisStatus.SvOn = axisStatus.SvOn;
                            a.AxisParam.AxisStatus.Pel = axisStatus.Pel;
                            a.AxisParam.AxisStatus.Org = axisStatus.Org;
                            a.AxisParam.AxisStatus.Mel = axisStatus.Mel;
                            a.AxisParam.AxisStatus.Moving = axisStatus.Moving;
                            //item.AxisParam.AxisStatus = axisStatus;
                            a.GetEncRule(out double ruler);
                            a.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
                        });
                    }
            });
        }

        public MotionParameters GetMotionParam(double vel)
        {
            MotionParameters motionParam = new MotionParameters();
            motionParam.Velocity = vel;
            motionParam.Acceleration = vel ;
            motionParam.Deceleration = vel;
            motionParam.Jerk = vel;
            motionParam.BlendRadius = 50;
            return motionParam;
        }
        private void JogM_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.RobotArmBase.JogMove(this.CurrentAxisName, EJogDirection.Negative, this.GetMotionParam(this.Velocity));
        }


        private void JogM_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.RobotArmBase.StopMove();
        }

        private void JogP_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.RobotArmBase.JogMove(this.CurrentAxisName, EJogDirection.Positive, this.GetMotionParam(this.Velocity));
        }

        private void JogP_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.RobotArmBase.StopMove();
        }

        private void RelativeMoveMBtn_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentMoveMode == ERobotArmMoveMode.Pose)
            {
                this.RobotArmBase.Move(this.GetDescartesAxisByName(this.CurrentAxisName), -this.RelativeMoveValue, EMoveMode.Rel, this.GetMotionParam(this.Velocity));
            }
            else
            {
                this.RobotArmBase.Move(this.GetJointAxisByName(this.CurrentAxisName), -this.RelativeMoveValue, EMoveMode.Rel, this.GetMotionParam(this.Velocity));
            }
        }

        private void RelativeMovePBtn_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentMoveMode == ERobotArmMoveMode.Pose)
            {
                this.RobotArmBase.Move(this.GetDescartesAxisByName(this.CurrentAxisName), this.RelativeMoveValue, EMoveMode.Rel, this.GetMotionParam(this.Velocity));
            }
            else
            {
                this.RobotArmBase.Move(this.GetJointAxisByName(this.CurrentAxisName), this.RelativeMoveValue, EMoveMode.Rel, this.GetMotionParam(this.Velocity));
            }

        }

        private void AbsMoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (this.CurrentMoveMode == ERobotArmMoveMode.Pose)
            {
                this.RobotArmBase.Move(this.GetDescartesAxisByName(this.CurrentAxisName), this.AbsMoveValue, EMoveMode.Abs, this.GetMotionParam(this.Velocity));
            }
            else
            {
                this.RobotArmBase.Move(this.GetJointAxisByName(this.CurrentAxisName), this.AbsMoveValue, EMoveMode.Abs, this.GetMotionParam(this.Velocity));
            }
        }

        private EDescartesAxis GetDescartesAxisByName(string axisName)
        {
            if (axisName == this.Axis1Name) return EDescartesAxis.X;
            else if (axisName == this.Axis2Name) return EDescartesAxis.Y;
            else if (axisName == this.Axis3Name) return EDescartesAxis.Z;
            else if (axisName == this.Axis4Name) return EDescartesAxis.Rx;
            else if (axisName == this.Axis5Name) return EDescartesAxis.Ry;
            else return EDescartesAxis.Rz;

        }

        private EJointAxis GetJointAxisByName(string axisName)
        {
            if (axisName == this.Axis1Name) return EJointAxis.J1;
            else if (axisName == this.Axis2Name) return EJointAxis.J2;
            else if (axisName == this.Axis3Name) return EJointAxis.J3;
            else if (axisName == this.Axis4Name) return EJointAxis.J4;
            else if (axisName == this.Axis5Name) return EJointAxis.J5;
            else return EJointAxis.J6;
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
            {
                if (toggleButton.IsChecked != null)
                {
                    if ((bool)toggleButton.IsChecked)
                    {
                        this.RobotArmBase.Pasue();
                    }
                    else
                    {
                        this.RobotArmBase.Reset();
                    }
                }  
            } 
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e)
        {
            this.RobotArmBase.Pasue();
        }

        private void SvOnBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton != null)
                this.RobotArmBase.Enable((bool)toggleButton.IsChecked);
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this.RobotArmBase.Stop();
        }

        private void SetCurrentPosValue(RobotPose robotPose)
        {
            if (this.CurrentMoveMode == ERobotArmMoveMode.Pose)
            {
                this.Pos1 = robotPose.X;
                this.Pos2 = robotPose.Y;
                this.Pos3 = robotPose.Z;
                this.Pos4 = robotPose.Rx;
                this.Pos5 = robotPose.Ry;
                this.Pos6 = robotPose.Rz;
            }
            else
            {
                this.Pos1 = robotPose.Joint1;
                this.Pos2 = robotPose.Joint2;
                this.Pos3 = robotPose.Joint3;
                this.Pos4 = robotPose.Joint4;
                this.Pos5 = robotPose.Joint5;
                this.Pos6 = robotPose.Joint6;
            }
        }
    }
}
