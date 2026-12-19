using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace Mars.SP.MachineForCof
{
    public class TapeConveyStationView : DemoUIBaseS<TapeConveyStation>
    {
    }
    /// <summary>
    /// TapeConveyStationDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class TapeConveyStationDemoView 
    {
        public HSmartWindowControlWPF SmartWindowControl => this.HSmartWindowControl;
        HWindow hWindow => SmartWindowControl.HalconWindow;
        public TapeConveyStationDemoView()
        {
            InitializeComponent();
        }

        public TapeConveyStationDemoView(TapeConveyStation station) : this()
        {
            this.Station = station;
            this._station = station;
            this._station.ShowCamWindowEvent += Station_ShowCamWindowEvent;
        }

        private void Station_ShowCamWindowEvent()
        {
            this._station.HWindow = hWindow;
        }

        private void TapeMoveForwardBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.TapeJogForward();
            });

        }

        private void TapeMoveForwardBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                //this._station.StopTapeJog();
            });
        }

        private void TapeMoveBackBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.TapeJogBackward();
            });
        }

        private void TapeMoveBackBtn_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
               // this._station.StopTapeJog();
            });
        }

        private void Run_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.HWindow = hWindow;
                this._station.PreDoAction();
                this._station.DoAction();
            });
        }

        private void Stop_Btn_Click(object sender, RoutedEventArgs e)
        {
            this._station.Stop();
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MovePos_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();


                if (this._station.PositioningProduct(this.hWindow))
                {
                    this._station.ShowInfoMessageBox($"定位成功！定位偏差：{this._station.ProductOffset.Value}");
                }
                else
                    this._station.ShowErrMessageBox("定位失败！");
            });
        }

        private void TapeMoveFrowardDistanceBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.MoveTapeDistance(true);
            });
        }

        private void TapeMoveBackDistanceBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.MoveTapeDistance(false);
            });
        }

        private void MovePosTest_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.MovePosTest();
            });
        }

        private void FindFirstProduct_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.BaseAction();
                this._station.FindFirstProduct();
            });
        }

        private void TapeJogStopBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.StopTapeJog();
            });
        }

        private void GetProductOffset_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.GetProductOffset(hWindow);
            });
        }

        private void StrainingTest_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                this._station.ConveyTapeModule.CheckIsProductAtPosition(hWindow);
            });
        }

        private void FeedTape_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.AsynCatchAndShowMessage(() =>
            {
                StickFilmMachineStationManager.Instance.FeedTapeAction();
            });
        }
    }
}
