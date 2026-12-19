using Mars.SP.Calibration.Core;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using Mars.SP.Vision.Core.Calib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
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
using Timer = System.Timers.Timer;

namespace Mars.SP.Calibration
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow
    {
        private MotionCardBase _motionCardBase;

        private List<MotionCardBase> motionCardBaseList = new List<MotionCardBase>();
        private System.Timers.Timer _timer = new System.Timers.Timer();
        Stopwatch stopwatch = new Stopwatch();
        private ObservableCollection<CreateObjData> CreateObjDatas= new ObservableCollection<CreateObjData>();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            #region 手动创建相机标定 hrj0714
            bool isCreate = false;

            if (isCreate)
            {
                CameraCalibManager.Instance.Load();

                List<string> ioNamestringsortProduct = new List<string>() {
                        "补料吸头真空控制", "补料吸头破真空控制","补料吸头真空检测"};
                CameraExCalib sortProductDownCameraCalib = new CameraExCalib();
                sortProductDownCameraCalib.Name = "SortProductDownCameraCalib";
                sortProductDownCameraCalib.AxisXName = "补料X轴";
                sortProductDownCameraCalib.AxisYName = "补料Y轴";
                sortProductDownCameraCalib.AxisZName = "补料Z轴";
                sortProductDownCameraCalib.AxisRName = "补料U轴";
                sortProductDownCameraCalib.CameraName = "SortProductCamera";
                sortProductDownCameraCalib.MotionCardName = "MotionCard0";
                sortProductDownCameraCalib.DigitalOutputsNameList = ioNamestringsortProduct;
                sortProductDownCameraCalib.CameraExCalibType = ECameraExCalibType.SingleAxisCalibY;
                sortProductDownCameraCalib.Create();

                CameraCalibManager.Instance.AddCalib(sortProductDownCameraCalib);

                SuckerCalib sortProductSuckerCalib = new SuckerCalib();
                sortProductSuckerCalib.Name = "SortProductSuckerCalib";
                sortProductSuckerCalib.CameraExCalibName = "SortProductDownCameraCalib";
                sortProductSuckerCalib.TragetCalibNameList = new List<string>();
                sortProductSuckerCalib.FusionCalibNameList = new List<string>();
                sortProductSuckerCalib.Create();
                CameraCalibManager.Instance.AddCalib(sortProductSuckerCalib);

                if (false)
                {
                    List<string> ioNamestrings = new List<string>() {
                        "贴膜吸头真空控制0", "贴膜吸头真空控制1","贴膜吸头真空控制2",
                        "贴膜吸头真空控制供气0","贴膜吸头真空控制供气1","贴膜吸头真空控制供气2",
                        "产品相机控制同轴光源","产品相机控制环形光源" };
                    CameraExCalib filmDownCameraCalib = new CameraExCalib();
                    filmDownCameraCalib.Name = "FilmDownCameraCalib";
                    filmDownCameraCalib.AxisXName = "贴膜X轴";
                    filmDownCameraCalib.AxisYName = "贴膜Y轴";
                    filmDownCameraCalib.AxisZName = "贴膜Z轴";
                    filmDownCameraCalib.AxisRName = "贴膜U轴";
                    filmDownCameraCalib.CameraName = "FilmDownCamera";
                    filmDownCameraCalib.MotionCardName = "MotionCard0";
                    filmDownCameraCalib.DigitalOutputsNameList = ioNamestrings;


                    filmDownCameraCalib.Create();
                    CameraCalibManager.Instance.AddCalib(filmDownCameraCalib);

                    CameraExCalib filmUpCameraCalib = new CameraExCalib();
                    filmUpCameraCalib.Name = "FilmUpCameraCalib";
                    filmUpCameraCalib.AxisXName = "贴膜X轴";
                    filmUpCameraCalib.AxisYName = "贴膜Y轴";
                    filmUpCameraCalib.AxisZName = "贴膜Z轴";
                    filmUpCameraCalib.AxisRName = "贴膜U轴";
                    filmUpCameraCalib.CameraName = "FilmUpCamera";
                    filmUpCameraCalib.MotionCardName = "MotionCard0";
                    filmUpCameraCalib.DigitalOutputsNameList = ioNamestrings;
                    filmUpCameraCalib.Create();
                    CameraCalibManager.Instance.AddCalib(filmUpCameraCalib);


                    CameraExCalib productUpCameraCalib = new CameraExCalib();
                    productUpCameraCalib.Name = "ProductUpCameraCalib";
                    productUpCameraCalib.AxisXName = "贴膜X轴";
                    productUpCameraCalib.AxisYName = "贴膜Y轴";
                    productUpCameraCalib.AxisZName = "贴膜Z轴";
                    productUpCameraCalib.AxisRName = "贴膜U轴";
                    productUpCameraCalib.CameraName = "ProductUpCamera";
                    productUpCameraCalib.MotionCardName = "MotionCard0";
                    productUpCameraCalib.DigitalOutputsNameList = ioNamestrings;
                    productUpCameraCalib.Create();
                    CameraCalibManager.Instance.AddCalib(productUpCameraCalib);
                }



                bool isCreateFusionCalib = false;
                if (isCreateFusionCalib)
                {
                    CameraFusionCalib FilmDownCamera2FilmUpCameraCalib = new CameraFusionCalib();
                    FilmDownCamera2FilmUpCameraCalib.Name = "FilmDownCamera2FilmUpCameraCalib";
                    FilmDownCamera2FilmUpCameraCalib.CamCalibAName = "FilmDownCameraCalib";
                    FilmDownCamera2FilmUpCameraCalib.CamCalibBName = "FilmUpCameraCalib";
                    FilmDownCamera2FilmUpCameraCalib.Create();
                    CameraCalibManager.Instance.AddCalib(FilmDownCamera2FilmUpCameraCalib);

                    CameraFusionCalib FilmDownCamera2ProductUpCameraCalib = new CameraFusionCalib();
                    FilmDownCamera2ProductUpCameraCalib.Name = "FilmDownCamera2ProductUpCameraCalib";
                    FilmDownCamera2ProductUpCameraCalib.CamCalibAName = "FilmDownCameraCalib";
                    FilmDownCamera2ProductUpCameraCalib.CamCalibBName = "ProductUpCameraCalib";
                    FilmDownCamera2ProductUpCameraCalib.Create();
                    CameraCalibManager.Instance.AddCalib(FilmDownCamera2ProductUpCameraCalib);
                }


                bool isSuckerCalib = false;
                if (isSuckerCalib)
                {
                    SuckerCalib suckerCalib = new SuckerCalib();
                    suckerCalib.Name = "AttachSuckerCalib";
                    suckerCalib.CameraExCalibName = "FilmDownCameraCalib";
                    suckerCalib.TragetCalibNameList = new List<string>() { "FilmUpCameraCalib", "ProductUpCameraCalib" };
                    suckerCalib.FusionCalibNameList = new List<string>() { "FilmDownCamera2FilmUpCameraCalib", "FilmDownCamera2ProductUpCameraCalib" };
                    suckerCalib.Create();
                    CameraCalibManager.Instance.AddCalib(suckerCalib);

                }

                CameraCalibManager.Instance.Save();
            }

            #endregion

            CameraCalibManager.Instance.Load();

            ObservableCollection<IMachineCalib> CameraExCalibCollection = new ObservableCollection<IMachineCalib>();
            foreach (var item in CameraCalibManager.Instance.CalibList)
            {
                CameraExCalibCollection.Add(item);
                var cameraExCalib = item as CameraExCalib;
                if (cameraExCalib != null)
                {
                    CameraExCalibs.Add(item);
                }
               

                var cameraFusionCalib = item as CameraFusionCalib;
                if (cameraFusionCalib != null)
                {
                    CameraFusionCalibs.Add(item);
                }

                var suckerCalib = item as SuckerCalib;
                if (suckerCalib != null)
                {
                    SuckerCalibs.Add(item);
                }

            }

            CameraCalibCollectionView = CollectionViewSource.GetDefaultView(CameraExCalibCollection);
            CameraCalibCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("TypeDisplayName"));
            
            CreateObjDatas.Clear();

            List<IMachineCalib> cameraCaliblist= new List<IMachineCalib>();
            cameraCaliblist.Add(new CameraExCalibNormal());
            cameraCaliblist.Add(new CameraExCalibNotDirectlyGrabFeature());
            cameraCaliblist.Add(new CameraExCalibSingleAxis());
            cameraCaliblist.Add(new CameraExCalibNoAxis());
            cameraCaliblist.Add(new CameraFusionCalib());
            cameraCaliblist.Add(new SuckerCalib());
            cameraCaliblist.Add(new CalibVerify());
            foreach (var item in cameraCaliblist)
            {
                string AssemblyName = item.GetType().Assembly.FullName;
                CreateObjDatas.Add(new CreateObjData()
                {
                    DisplayName = item.TypeDisplay2Name,
                    AssemblyName = item.GetType().Assembly.GetName().Name,
                    TypeName = item.GetType().FullName
                });
            }

            this.Loaded += MainWindow_Loaded;
            this.Closing += MainWindow_Closing;
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            this._timer.Close();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var motionCardList = DevicesManager.Instance.Devices.FindAll(d => d is MotionCardBase);
            foreach (var item in motionCardList)
            {
                if (item is MotionCardBase motion)
                {
                    this.motionCardBaseList.Add(motion);
                }
            }

            //if ((_motionCardBase != null) && (_motionCardBase.DeviceState == EDeviceState.Initialized))
            {
                this._timer = new Timer();
                this._timer.Interval = 200;
                this._timer.Elapsed += Timer_Elapsed;
                this._timer.Start();
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {

                stopwatch.Restart();
                if (motionCardBaseList.Count > 0)
                {
                    foreach (var motionCard in motionCardBaseList)
                    {
                        for (int i = 0; i < motionCard.deviceParam.DigitInputs.Count; i++)
                        {
                            var item = motionCard.deviceParam.DigitInputs[i];
                            item.GetInput(out bool value);
                            item.Value = value;
                        }

                        foreach (var item in motionCard.deviceParam.Axes)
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

                        for (int i = 0; i < motionCard.deviceParam.AnalogInputs.Count; i++)
                        {
                            var item = motionCard.deviceParam.AnalogInputs[i];
                            item.GetInput(out double value);
                            item.Value = value;
                        }
                        stopwatch.Stop();

                    }

                }

                //Debug.WriteLine($"io，轴状态刷新耗时(ms){stopwatch.ElapsedMilliseconds}");
                //foreach (var item in )
                //{
                //    item.GetInput(out bool value);
                //    item.Value = value;
                //}
            }
            catch (Exception)
            {

            }

            //this._motionCardBase.deviceParam.DigitInputs.ForEach(d => d.GetInput(out bool b));
        }


        private IMachineCalib _currentCameraCalib;
        public IMachineCalib CurrentCameraCalib
        {
            get { return _currentCameraCalib; }
            set
            {
                UpdateProperty(ref this._currentCameraCalib, value);
                this._timer.Enabled = (value != null && (!(value is HardWareDemoMachineCalib)));  
            }
        }

        private ICollectionView _cameraCalibCollectionView = null;
        public ICollectionView CameraCalibCollectionView
        {
            get { return _cameraCalibCollectionView; }
            set
            {
                UpdateProperty(ref _cameraCalibCollectionView, value);
            }
        }

        public ObservableCollection<IMachineCalib> CameraExCalibs { get; set; } = new ObservableCollection<IMachineCalib>();
        public ObservableCollection<IMachineCalib> CameraFusionCalibs { get; set; } = new ObservableCollection<IMachineCalib>();
        public ObservableCollection<IMachineCalib> SuckerCalibs { get; set; } = new ObservableCollection<IMachineCalib>();
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            CameraCalibManager.Instance.Save();
        }

        private void CameraFusionCalib_DialogClosing(object sender, MaterialDesignThemes.Wpf.DialogClosingEventArgs eventArgs)
        {

        }

        private void CameraExCalib_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //this.CurrentCameraCalib.RefershData();
        }

        //private void CameraExCalib_TextBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    this.CameraFusionCalib_ListBox.SelectedIndex = -1;
        //    this.SuckerCalib_ListBox.SelectedIndex = -1;
        //}
        //private void CameraFusionCalib_TextBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    this.CameraExCalib_ListBox.SelectedIndex = -1;
        //    this.SuckerCalib_ListBox.SelectedIndex = -1;
        //}

        //private void SuckerCalib_TextBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        //{
        //    this.CameraExCalib_ListBox.SelectedIndex = -1;
        //    this.CameraFusionCalib_ListBox.SelectedIndex = -1;
        //    //this.SuckerCalib_ListBox.SelectedIndex = -1;
        //}

        private void SuckerCalibDialogHost_DialogClosing(object sender, MaterialDesignThemes.Wpf.DialogClosingEventArgs eventArgs)
        {

        }

        private void MWindow_Closed(object sender, EventArgs e)
        {
            DevicesManager.Instance.DeviceClose();
        }

        IMachineCalib _hardWareDemoMachineCalib = null;
        private void HardWareDemoBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CameraCalib_ListBox.SelectedIndex = -1;
          
            if (_hardWareDemoMachineCalib == null) _hardWareDemoMachineCalib = new HardWareDemoMachineCalib();
            CurrentCameraCalib = _hardWareDemoMachineCalib;
            this._timer.Stop();
        }

        private void CameraExCalibDialogHost_DialogClosing(object sender, MaterialDesignThemes.Wpf.DialogClosingEventArgs eventArgs)
        {

        }


        private void CalibNameText_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void AddCalibMenuItem_Click(object sender, RoutedEventArgs e)
        {

            CreateObjAndConfigWindow createObjAndConfigWindow= new CreateObjAndConfigWindow();
            createObjAndConfigWindow.DataSource = this.CreateObjDatas;
            createObjAndConfigWindow.IsBrowsableShow = true;
            bool? dialogResult = createObjAndConfigWindow.ShowDialog();
         
            if (dialogResult == true)
            {
                IMachineCalib newCalib = createObjAndConfigWindow.Objs?[0] as IMachineCalib;
                newCalib.Create();
                CameraCalibManager.Instance.AddCalib(newCalib);
            }

            RefreshCalibList();
        }

        private void ConfigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MWindow mWindow = new MWindow();
                        mWindow.Title = "参数配置";
            mWindow.Height = 500;
            mWindow.Width = 300;
            MyPropertyGrid myPropertyGrid = new MyPropertyGrid();
            myPropertyGrid.SelectedObject = this.CurrentCameraCalib;
            myPropertyGrid.IsBrowsableShow = true;
            mWindow.Content = myPropertyGrid;
            mWindow.ShowDialog();
        }

        private void DeleteCalibMenuItem_Click(object sender, RoutedEventArgs e)
        {
            CameraCalibManager.Instance.RemoveCalib(this.CurrentCameraCalib);
            RefreshCalibList();
        }

        private void RefreshCalibList()
        {
            ObservableCollection<IMachineCalib> CameraExCalibCollection = new ObservableCollection<IMachineCalib>();
            foreach (var item in CameraCalibManager.Instance.CalibList)
            {
                CameraExCalibCollection.Add(item);
            }

            CameraCalibCollectionView = CollectionViewSource.GetDefaultView(CameraExCalibCollection);
            CameraCalibCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("TypeDisplayName"));
        }
    }
}
