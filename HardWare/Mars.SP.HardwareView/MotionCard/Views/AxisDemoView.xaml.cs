using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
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

namespace Mars.SP.HardwareView.MotionCard
{
    /// <summary>
    /// AxisDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class AxisDemoView : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        /// <summary>
        /// 属性改变事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 构造函数
        /// </summary>


        /// <summary>
        /// 更新属性值
        /// </summary>
        /// <typeparam name="T">泛型</typeparam>
        /// <param name="propertyValue">私有属性</param>
        /// <param name="newValue">新的值</param>
        /// <param name="propertyName">公有属性名</param>
        protected void UpdateProperty<T>(ref T propertyValue, T newValue, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            if (!object.Equals(propertyValue, newValue))
            {
                propertyValue = newValue;
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }

        /// <summary>
        /// 更新属性值
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected void UpdateProperty(string propertyName)
        {
            if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 通知属性更新
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        #endregion
        private double _acc => this.Axis.AxisParam.AxisCongigForUser.Acc;
        private double _speed => this.Axis.AxisParam.AxisCongigForUser.JogSpeed;
        private System.Timers.Timer _timer= new System.Timers.Timer();
        public AxisDemoView()
        {
            InitializeComponent();
            //_timer.Interval = 200;
            //_timer.Elapsed += new System.Timers.ElapsedEventHandler(Timer_Elapsed);
            //_timer.Start();
        }

       
        // 定义依赖属性
        public static readonly DependencyProperty AxisProperty = DependencyProperty.Register("Axis", typeof(IAxis), typeof(AxisDemoView),new PropertyMetadata() );

        //private static void NodeControl_NodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    AxisDemoView me = d as AxisDemoView;
        //    me.AxisName = me.Axis.Name;
        //}
        // CLR 属性包装器
        public IAxis Axis
        {
            get => (IAxis)GetValue(AxisProperty);
            set => SetValue(AxisProperty, value);
        }

      
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Random random = new Random();

            this.Dispatcher.Invoke(new Action(() =>
            {
                this.Axis.AxisParam.AxisStatus.Alarm = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.Emg = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.InPos = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.Pel = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.Org = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.Mel = random.NextDouble() > 0.5;
                this.Axis.AxisParam.AxisStatus.Moving = random.NextDouble() > 0.5;
            }));
            Thread.Sleep(100);
        }


        private void SvOnBtn_Click(object sender, RoutedEventArgs e)
        {
            bool? isCheck = ((ToggleButton)sender).IsChecked;
            this.Axis.ServoOn(isCheck == true);
        }

        private void JogM_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.Axis.Jog(-this._speed, this._acc);
        }

        private void JogM_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.Axis.Stop();
        }

        private void JogP_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.Axis.Jog(this._speed, this._acc);
        }

        private void JogP_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.Axis.Stop();
        }

        private void HomeBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Axis.Reset();
            this.Axis.Home();
        }

        private void ResetBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Axis.ResetStatus();
        }

       
        private void RelativeMovePBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Axis.Move(this.Axis.AxisParam.AxisCongigForUser.RelativePos, this._speed, this._acc, EMoveMode.Rel);
        }

        private void RelativeMoveMBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Axis.Move(-this.Axis.AxisParam.AxisCongigForUser.RelativePos, this._speed, this._acc, EMoveMode.Rel);
        }

        private void AbsMoveBtn_Click(object sender, RoutedEventArgs e)
        {
            //MotionCardBase motionCard = DevicesManager.Instance.GetDeviceByName("MotionCard0") as MotionCardBase;
            //IAxis axis = motionCard.GetAxis(this.Axis.Name);
            double pos = this.Axis.AxisParam.AxisCongigForUser.AbsPos;

            //ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            //{
            //Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            //{
            this.Axis.Move(pos, this._speed, this._acc, EMoveMode.Abs);
                    //axis.CheckMotionDone();
                //}), null);
                
            //});
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Axis.Stop();
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as ToggleButton;
            bool ischecked = (bool)btn.IsChecked;
            //ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            //{
                if (ischecked)
                {
                    this.Axis.Pause();
                }
                else
                {
                    this.Axis.Resume();
                }
            //});
        }
    }
}
