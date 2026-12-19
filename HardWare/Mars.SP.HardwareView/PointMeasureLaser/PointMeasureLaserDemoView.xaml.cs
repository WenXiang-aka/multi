using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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
    /// PointMeasureLaserDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class PointMeasureLaserDemoView
    {
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private CancellationToken _token;
        private bool _isContinuousSnap = true;
        public bool IsContinuousSnap
        {
            get => _isContinuousSnap;
            set => UpdateProperty(ref _isContinuousSnap, value);
        }

        private bool _isSoftwareTrigger = false;
        public bool IsSoftwareTrigger
        {
            get => _isSoftwareTrigger;
            set => UpdateProperty(ref _isSoftwareTrigger, value);
        }

        private bool _isHardwareTrigger = false;

        public bool IsHardwareTrigger
        {
            get => _isHardwareTrigger;
            set => UpdateProperty(ref _isHardwareTrigger, value);
        }

        private string _dataStr = string.Empty;
        public string DataStr
        {
            get => _dataStr;
            set => UpdateProperty(ref _dataStr, value);
        }

        int chanel => this.ChanelComBox.SelectedIndex;
        public PointMeasureLaserDemoView()
        {
            InitializeComponent();
        }

        private PointMeasureLaserBase _pointLaser;
        public PointMeasureLaserDemoView(PointMeasureLaserBase pointLaserBase) : this()
        {
            this._pointLaser = pointLaserBase;
            this.Loaded += PointMeasureLaserDemoView_Loaded; ;
            this.Unloaded += PointMeasureLaserDemoView_Unloaded;
            this.DataContext = this;
        }

        private void PointMeasureLaserDemoView_Loaded(object sender, RoutedEventArgs e)
        {
            this._pointLaser.Close();
        }

        private void PointMeasureLaserDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
            this._pointLaser.Close();
        }

        private void OpenBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._pointLaser.Initialize();
            }, "打开点激光", true);
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._pointLaser.Close();
            }, "关闭点激光", true);
        }

        private void StartSnapBtn_Click(object sender, RoutedEventArgs e)
        {
          
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this._isContinuousSnap)
                {
                    _cancellationTokenSource = new CancellationTokenSource();
                    _token = _cancellationTokenSource.Token;
                  
                    this._pointLaser.SetMeasureMode(chanel, ELaserSnapType.Continuous);

                    Task.Run(() =>
                    {
                        try
                        {
                            while (true)
                            {
                                double value = 0;
                                this._token.ThrowIfCancellationRequested();
                                this.Dispatcher.Invoke(new Action(() =>
                                {
                                    this._pointLaser.GetSingleData(chanel, out value);
                                }));

                                this.DataStr = value.ToString("0.000");

                                Thread.Sleep(100);
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            //return; // 任务被取消，退出循环
                        }

                    }, this._token);

                }
                else
                {
                    StopSnapThread();
                }

                if (this._isSoftwareTrigger|| this._isHardwareTrigger)
                {
                    this._pointLaser.SetMeasureMode(chanel, ELaserSnapType.Single);
                    this._pointLaser.GetSingleData(chanel, out double value);
                    this.DataStr = value.ToString();
                }
              
                this._pointLaser.StartMeasure();
            }, "点激光开始测量", true);
        }

        private void StopSnapBtn_Click(object sender, RoutedEventArgs e)
        {

            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._pointLaser.StopMeasure();
                this._pointLaser.Stop();
                if (this._token != null && !this._token.IsCancellationRequested)
                {
                    this._cancellationTokenSource.Cancel();
                }

                this._cancellationTokenSource.Dispose();
            }, "点激光停止测量", true);
        }

        private void StopSnapThread()
        {
            if (this._token != null && !this._token.IsCancellationRequested)
            {
                this._cancellationTokenSource.Cancel();
            }

            this._cancellationTokenSource.Dispose();
        }

        private void SnapOneDataBtn_Click(object sender, RoutedEventArgs e)
        {
            this._pointLaser.GetSingleData(chanel, out double value);
            this.DataStr = value.ToString("0.000");
        }

        private void ClearDataBtn_Click(object sender, RoutedEventArgs e)
        {
            this._pointLaser.ClearData(chanel);
            this._pointLaser.GetSingleData(chanel, out double value);
            this.DataStr = value.ToString("0.000");
        }
    }
}
