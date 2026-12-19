using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
    /// MotionCardComponentsDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MotionCardComponentsDemoView 
    {
        public MotionCardComponentsDemoView()
        {
            InitializeComponent();
            this.Loaded += MotionCardComponentsDemoView_Loaded;
            this.Unloaded += MotionCardComponentsDemoView_Unloaded;
        }

        private MotionCardBase _motionCardBase;

        private System.Timers.Timer _timer = new System.Timers.Timer();

        bool IsLoad = false;
        private void MotionCardComponentsDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoad)
            {
                this.IniCollection();
                this.IsLoad = true;
            }
            if (IsAutoRefersh && this.MotionCardBase.DeviceState == EDeviceState.Initialized)
            {
                _timer = new Timer();
                _timer.Interval = 200;
                _timer.Elapsed += Timer_Elapsed;
                _timer.Start();
            }
           

        }
        private void MotionCardComponentsDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            if (IsAutoRefersh && this.MotionCardBase.DeviceState == EDeviceState.Initialized)
            {
                _timer.Stop();
                _timer.Dispose();
            }
        }

        // 定义依赖属性
        public static readonly DependencyProperty MotionCardBaseProperty = DependencyProperty.Register("MotionCardBase", typeof(MotionCardBase), typeof(MotionCardComponentsDemoView), new PropertyMetadata());

        public MotionCardBase MotionCardBase
        {
            get => (MotionCardBase)GetValue(MotionCardBaseProperty);
            set => SetValue(MotionCardBaseProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty IsAutoRefershProperty = DependencyProperty.Register("IsAutoRefersh", typeof(bool), typeof(MotionCardComponentsDemoView), new PropertyMetadata());

        public bool IsAutoRefersh
        {
            get => (bool)GetValue(IsAutoRefershProperty);
            set => SetValue(IsAutoRefershProperty, value);
        }
        private MotionCardParam _motionCardParam
        {
            get
            {
                if (this.MotionCardBase != null)
                    return this.MotionCardBase.DeviceParam as MotionCardParam;
                else return null;
            }
        }

       

        public ObservableCollection<IAxis> AxisCollection { get; set; } = new ObservableCollection<IAxis>();
        public ObservableCollection<IDigitInput> DigitalInputBaseCollection { get; set; } = new ObservableCollection<IDigitInput>();
        public ObservableCollection<IDigitOutput> DigitalOutputBaseCollection { get; set; } = new ObservableCollection<IDigitOutput>();
        public ObservableCollection<IAnalogInput> AnalogInputBaseCollection { get; set; } = new ObservableCollection<IAnalogInput>();
        public ObservableCollection<IAnalogOutput> AnalogOutputBaseCollection { get; set; } = new ObservableCollection<IAnalogOutput>();

        Stopwatch stopwatch = new Stopwatch();
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                this.Dispatcher.BeginInvoke(new Action(() => {
                    if (this.MotionCardBase.DeviceState == EDeviceState.Initialized)
                    {
                        stopwatch.Restart();
                        for (int i = 0; i < DigitalInputBaseCollection.Count; i++)
                        {
                            var item = DigitalInputBaseCollection[i];
                            item.GetInput(out bool value);
                            item.Value = value;
                        }

                        foreach (var item in AxisCollection)
                        {
                            AxisStatus axisStatus = new AxisStatus();
                            item.GetAxisStatus(out axisStatus);
                            item.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;
                            item.AxisParam.AxisStatus.InPos = axisStatus.InPos;
                            item.AxisParam.AxisStatus.SvOn = axisStatus.SvOn;
                            item.AxisParam.AxisStatus.Pel = axisStatus.Pel;
                            item.AxisParam.AxisStatus.Org = axisStatus.Org;
                            item.AxisParam.AxisStatus.Mel = axisStatus.Mel;
                            item.AxisParam.AxisStatus.Moving = axisStatus.Moving;
                            //item.AxisParam.AxisStatus = axisStatus;
                            item.GetEncRule(out double ruler);
                            item.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
                            //if(item.Name=="上料Y轴")
                            //        { Debug.WriteLine($"上料Y轴Pel:{item.AxisParam.AxisStatus.Pel}") ; };
                        }

                        for (int i = 0; i < AnalogInputBaseCollection.Count; i++)
                        {
                            var item = AnalogInputBaseCollection[i];
                            item.GetInput(out double value);
                            item.Value = value;
                        }
                        stopwatch.Stop();
                        //Debug.WriteLine($"io，轴状态刷新耗时(ms){stopwatch.ElapsedMilliseconds}");
                        //foreach (var item in )
                        //{
                        //    item.GetInput(out bool value);
                        //    item.Value = value;
                        //}
                    }

                }));
             
            }
            catch (Exception)
            {

            }

            //this._motionCardBase.deviceParam.DigitInputs.ForEach(d => d.GetInput(out bool b));
        }
        private void ClearCollection()
        {
            this.AxisCollection?.Clear();

            this.DigitalInputBaseCollection?.Clear();
            this.DigitalOutputBaseCollection.Clear();

            this.AnalogInputBaseCollection?.Clear();
            this.AnalogOutputBaseCollection?.Clear();
        }

        private async void IniCollection()
        {
            this.ClearCollection();
            if (this._motionCardParam == null) return;
            if (this._motionCardParam.Axes.Count > 0)
            {
                foreach (IAxis axis in this._motionCardParam.Axes)
                {

                    this.AxisCollection.Add(axis);
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background); // 让UI线程有机会刷新
                }
            }

            if (this._motionCardParam.DigitInputs.Count > 0 || this._motionCardParam.DigitOutputs.Count > 0)
            {
                foreach (var item in this._motionCardParam.DigitInputs)
                {
                    this.DigitalInputBaseCollection.Add(item);
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background); ; // 让UI线程有机会刷新
                }

                foreach (var item in this._motionCardParam.DigitOutputs)
                {
                    this.DigitalOutputBaseCollection.Add(item);
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background); ; // 让UI线程有机会刷新
                }
            }

            if (this._motionCardParam.AnalogInputs.Count > 0 || this._motionCardParam.AnalogOutputs.Count > 0)
            {
                foreach (var item in this._motionCardParam.AnalogInputs)
                {
                    this.AnalogInputBaseCollection.Add(item);
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background); ; // 让UI线程有机会刷新
                }

                foreach (var item in this._motionCardParam.AnalogOutputs)
                {
                    this.AnalogOutputBaseCollection.Add(item);
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background); ; // 让UI线程有机会刷新
                }
            }
        }
    }
}
