using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// ServoGripperCardDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ServoGripperCardDemoView 
    {
        private System.Timers.Timer _timer = new System.Timers.Timer();
        public ServoGripperCardDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            //this.Loaded += MotionCardDemoView_Loaded;
            //this.Unloaded += MotionCardDemoView_Unloaded;
        }

        public ServoGripperCardDemoView(ServoGripperCardBase servoGripperCardBase):this()
        { 
            this.ServoGripperCardBase = servoGripperCardBase;
            if (servoGripperCardBase != null && servoGripperCardBase.DeviceComponents.Count > 0)
            {
                servoGripperCardBase.DeviceComponents[0].ForEach(d =>
                {
                    _servoGripperBases.Add(d as ServoGripperBase);
                    DeviceComponents.Add(d); 
                });
            }
        }
        private List<ServoGripperBase> _servoGripperBases = new List<ServoGripperBase>();

        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; }= new ObservableCollection<IDeviceComponent>();

        private ServoGripperCardBase _servoGripperCardBase;
        public ServoGripperCardBase ServoGripperCardBase
        {
            get=> _servoGripperCardBase;
            set=> UpdateProperty(ref _servoGripperCardBase, value);
        }

        private void MotionCardDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            //_timer.Stop();
            //_timer.Dispose();
        }

        private void MotionCardDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            //_timer = new System.Timers.Timer();
            //_timer.Interval = 200;
            //_timer.Elapsed += Timer_Elapsed;
            //_timer.Start();
            Task.Run(() =>
            {
                while (true)
                {
                    if (this._servoGripperCardBase.DeviceState == EDeviceState.Initialized)
                    {
                        stopwatch = new Stopwatch();
                        stopwatch.Restart();
                        //for (int i = 0; i < DigitalInputBaseCollection.Count; i++)
                        //{
                        //    var item = DigitalInputBaseCollection[i];
                        //    item.GetInput(out bool value);
                        //    item.Value = value;
                        //}

                        foreach (var item in _servoGripperBases)
                        {
                            if (item != null)
                            {
                                //AxisStatus axisStatus = new AxisStatus();
                                //item.GetAxisStatus(out axisStatus);
                                //item.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;

                                //item.AxisParam.AxisStatus = axisStatus;
                                item.GetEncRule(out double ruler);
                                item.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
                            }

                            //if(item.Name=="上料Y轴")
                            //        { Debug.WriteLine($"上料Y轴Pel:{item.AxisParam.AxisStatus.Pel}") ; };
                        }

                        //for (int i = 0; i < AnalogInputBaseCollection.Count; i++)
                        //{
                        //    var item = AnalogInputBaseCollection[i];
                        //    item.GetInput(out double value);
                        //    item.Value = value;
                        //}
                        stopwatch.Stop();
                        //Debug.WriteLine($"io，轴状态刷新耗时(ms){stopwatch.ElapsedMilliseconds}");
                        //foreach (var item in )
                        //{
                        //    item.GetInput(out bool value);
                        //    item.Value = value;
                        //}
                        Thread.Sleep(200);
                    }
                }
            });

        }

        Stopwatch stopwatch;
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            //this.Dispatcher.Invoke(new Action(() => {
            if (this._servoGripperCardBase.DeviceState == EDeviceState.Initialized)
            {
                stopwatch = new Stopwatch();
                stopwatch.Restart();
                //for (int i = 0; i < DigitalInputBaseCollection.Count; i++)
                //{
                //    var item = DigitalInputBaseCollection[i];
                //    item.GetInput(out bool value);
                //    item.Value = value;
                //}

                foreach (var item in _servoGripperBases)
                {
                    if (item != null)
                    {
                        //AxisStatus axisStatus = new AxisStatus();
                        //item.GetAxisStatus(out axisStatus);
                        //item.AxisParam.AxisStatus.Alarm = axisStatus.Alarm;

                        //item.AxisParam.AxisStatus = axisStatus;
                        item.GetEncRule(out double ruler);
                        item.AxisParam.AxisCongigForUser.CurentAbsPos = ruler;
                    }

                    //if(item.Name=="上料Y轴")
                    //        { Debug.WriteLine($"上料Y轴Pel:{item.AxisParam.AxisStatus.Pel}") ; };
                }

                //for (int i = 0; i < AnalogInputBaseCollection.Count; i++)
                //{
                //    var item = AnalogInputBaseCollection[i];
                //    item.GetInput(out double value);
                //    item.Value = value;
                //}
                stopwatch.Stop();
                //Debug.WriteLine($"io，轴状态刷新耗时(ms){stopwatch.ElapsedMilliseconds}");
                //foreach (var item in )
                //{
                //    item.GetInput(out bool value);
                //    item.Value = value;
                //}
            }

            // }));
            //this.RobotMoveOperateView.Refersh();
        }

        private void BtnConnectRobot_Click(object sender, RoutedEventArgs e)
        {
            this.ServoGripperCardBase.Initialize();
        }

        private void BtnDisConnectRobot_Click(object sender, RoutedEventArgs e)
        {
            this.ServoGripperCardBase.Close();
        }
    }
}
