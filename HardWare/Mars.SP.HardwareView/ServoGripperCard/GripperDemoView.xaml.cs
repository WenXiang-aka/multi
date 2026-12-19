using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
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
    /// GripperDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class GripperDemoView
    {
        public GripperDemoView()
        {
            InitializeComponent();
        }

        // 定义依赖属性
        public static readonly DependencyProperty ServoGripperBaseProperty = DependencyProperty.Register("ServoGripperBase", typeof(ServoGripperBase), typeof(GripperDemoView), new PropertyMetadata(ValueChangedCallback));

        public ServoGripperBase ServoGripperBase
        {
            get => (ServoGripperBase)GetValue(ServoGripperBaseProperty);
            set => SetValue(ServoGripperBaseProperty, value);
        }

        public ServoGripperBase _servoGripperBase;

        private static void ValueChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GripperDemoView gripperDemoView = (GripperDemoView)d;
            gripperDemoView._servoGripperBase = e.NewValue as ServoGripperBase;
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

        private double _currenrPosValue = 10;
        public double CurrenrPosValue
        {
            get => _currenrPosValue;
            set => UpdateProperty(ref _currenrPosValue, value);
        }

        public PushParam PushParam { get; set; } = new PushParam();
        public PrecisePushParam PrecisePushParam { get; set; } = new PrecisePushParam();
        public PreciseTouchParam PreciseTouchParam { get; set; } = new PreciseTouchParam();

        private double accTime = 0.2;
        private double acc => this.Velocity / accTime;
        private void JogM_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Jog(-this.Velocity, acc);
            });
        }

        private void JogM_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Stop();
            });
        }

        private void JogP_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Jog(this.Velocity, acc);
            });
        }

        private void JogP_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Stop();
            });
        }

        private void RelativeMoveMBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Move(-RelativeMoveValue, this.Velocity, acc, EMoveMode.Rel);
                //this._servoGripperBase.CheckMotionDone();
            });
        }

        private void RelativeMovePBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Move(RelativeMoveValue, this.Velocity, acc, EMoveMode.Rel);
                //this._servoGripperBase.CheckMotionDone();
            });
        }

        private void AbsMoveBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Move(AbsMoveValue, this.Velocity, acc, EMoveMode.Abs);
                //this._servoGripperBase.CheckMotionDone();
            });
        }

        private void PushBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.Push(this.PushParam);
            });
        }

        private void PPushBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.PrecisePush(this.PrecisePushParam);
            });
        }

        private void TouchBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.PreciseTouch(this.PreciseTouchParam);
            });
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.ClearError();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._servoGripperBase.Stop();
            });
        }

        private void SvOnBtn_Click(object sender, RoutedEventArgs e)
        {
            bool? isCheck = ((ToggleButton)sender).IsChecked;
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._servoGripperBase.ServoOn(isCheck == true);
            });
        }


        private void GetCurrentPosBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._servoGripperBase.Reset();
                this._servoGripperBase.GetEncPos(out double ruler);
                this.ServoGripperBase.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
            });
        }
    }
}
