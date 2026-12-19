using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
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

namespace Mars.SP.HardwareView.MotionCard
{
    /// <summary>
    /// MultiAxisModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MultiAxisModuleDemoView
    {
        private System.Timers.Timer _timer = new System.Timers.Timer();
        public MultiAxisModuleDemoView()
        {
            InitializeComponent();
            this.Loaded += MultiAxisModuleDemoView_Loaded;
            this.Unloaded += MultiAxisModuleDemoView_Unloaded;       
        }

        private void MultiAxisModuleDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            //_timer = new Timer();
            //_timer.Interval = 200;
            //_timer.Elapsed += new ElapsedEventHandler(Timer_Elapsed);
            //_timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (this.AxisX != null)
                {
                    this.AxisX.GetEncRule(out double xpos);
                    this.XposNumud.Value = xpos;
                }

                if (this.AxisY != null)
                {
                    this.AxisY.GetEncRule(out double ypos);
                    this.YposNumud.Value = ypos;
                }

                if (this.AxisZ != null)
                {
                    this.AxisZ.GetEncRule(out double zpos);
                    this.ZposNumud.Value = zpos;
                }

                if (this.AxisR != null)
                {
                    this.AxisR.GetEncRule(out double rpos);
                    this.RposNumud.Value = rpos;
                }

            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void MultiAxisModuleDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
        }

        // 定义依赖属性
        public static readonly DependencyProperty AxisXProperty = DependencyProperty.Register("AxisX", typeof(IAxis), typeof(MultiAxisModuleDemoView), new PropertyMetadata());

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IAxis AxisX
        {
            get => (IAxis)GetValue(AxisXProperty);
            set => SetValue(AxisXProperty, value);
        }

        public static readonly DependencyProperty AxisYProperty = DependencyProperty.Register("AxisY", typeof(IAxis), typeof(MultiAxisModuleDemoView), new PropertyMetadata());

        public IAxis AxisY
        {
            get => (IAxis)GetValue(AxisYProperty);
            set => SetValue(AxisYProperty, value);
        }

        public static readonly DependencyProperty AxisZProperty = DependencyProperty.Register("AxisZ", typeof(IAxis), typeof(MultiAxisModuleDemoView), new PropertyMetadata());

        public IAxis AxisZ
        {
            get => (IAxis)GetValue(AxisZProperty);
            set => SetValue(AxisZProperty, value);
        }

        public static readonly DependencyProperty AxisRProperty = DependencyProperty.Register("AxisR", typeof(IAxis), typeof(MultiAxisModuleDemoView), new PropertyMetadata());

        public IAxis AxisR
        {
            get => (IAxis)GetValue(AxisRProperty);
            set => SetValue(AxisRProperty, value);
        }

        private void MoveBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                Button btn = sender as Button;
                if (btn != null)
                {
                    string plus = "+";
                    //string minus = "-";
                    int accRate = 10;
                    string tips = btn.ToolTip.ToString();
                    IAxis axis = null;
                    GetAxis(tips, out axis, out bool isZAxis);
                    bool isPlus = tips.Contains(plus);
                    if (axis != null)
                    {
                        if (this.MoveModeSelectedList.SelectedIndex < 0 || this.MoveModeSelectedList.SelectedIndex > 2)
                        {
                            MessageBox.Show("请选择移动方式！");
                            return;
                        }

                        if (this.MoveModeSelectedList.SelectedIndex == (int)MoveMode.Jog)
                        {
                            double jogSpeed = this.MoveSpeedNumud.Value;
                            if (isZAxis && jogSpeed > 1) jogSpeed = 1; // Z轴速度限制为1  
                            double vel = isPlus ? jogSpeed : -jogSpeed;
                            axis.Jog(vel, vel * accRate);
                        }
                        else if (this.MoveModeSelectedList.SelectedIndex == (int)MoveMode.Rel)
                        {
                            double moveStep = this.MoveStepNumud.Value;
                            if (isZAxis && moveStep > 1) moveStep = 1; // Z轴移动步长限制为1
                            double step = isPlus ? moveStep : -moveStep;
                            double vel = this.MoveStepNumud.Value;
                            axis.Move(step, vel, vel * accRate, EMoveMode.Rel);
                        }
                        else if (this.MoveModeSelectedList.SelectedIndex == (int)MoveMode.Abs)
                        {
                            double pos = this.MovePosud.Value;
                            double vel = this.MovePosud.Value;
                            axis.Move(pos, vel, vel * accRate, EMoveMode.Abs);
                        }
                    }
                }
            }, "Move", true);
        }

        private void GetAxis(string toolTips, out IAxis axis, out bool isZAxis)
        {

            isZAxis = false;
            axis = null;
            if (toolTips.Contains("X"))
            {
                axis = this.AxisX;
            }
            else if (toolTips.Contains("Y"))
            {
                axis = this.AxisY;
            }
            else if (toolTips.Contains("Z"))
            {
                axis = this.AxisZ;
                isZAxis = true;
            }
            else if (toolTips.Contains("R"))
            {
                axis = this.AxisR;
            }
        }
        private void MoveStop_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.AxisX?.Stop();
                this.AxisY?.Stop();
                this.AxisZ?.Stop();
                this.AxisR?.Stop();
            }, "MoveStop", true);
           
        }

        private enum MoveMode
        {
            Jog = 0,
            Rel = 1,
            Abs = 2
        }

        private void MoveBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {

                string tips = btn.ToolTip.ToString();
                IAxis axis = null;
                GetAxis(tips, out axis, out bool isZAxis);
                if (this.MoveModeSelectedList.SelectedIndex == (int)MoveMode.Jog)
                {
                    if (axis != null) axis.Stop();
                }
            }
        }
    }
}
