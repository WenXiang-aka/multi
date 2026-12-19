using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Mars.SP.Vision.TwoDView;
using HalconDotNet;
using Mars.SP.Vision.Halcon;
using Mars.SP.MControl.WPFUserControlLibrary;

namespace Mars.SP.Machine
{
    /// <summary>
    /// GetRectCenterByModelAndLineParamSetView.xaml 的交互逻辑
    /// </summary>
    public partial class GetRectCenterByModelAndLineParamSetView 
    {
        public GetRectCenterByModelAndLineParamSetView()
        {
            InitializeComponent();
            this.Loaded += GetRectCenterByModelAndLineParamSetView_Loaded;
        }

        private void GetRectCenterByModelAndLineParamSetView_Loaded(object sender, RoutedEventArgs e)
        {
            this.AlgorithmGetFeatureCenters= new ObservableCollection<AlgorithmGetFeatureCenter>();
            this.AlgorithmGetFeatureCenters.Add(new AlgorithmGetShapeModelCenter());
            this.AlgorithmGetFeatureCenters.Add(new AlgorithmGetRectCenter());
            this.AlgorithmGetFeatureCenters.Add(new AlgorithmGetCirclesCenter());
            this.ReferUI();
        }


        private AlgorithmGetFeatureCenter _currentAlgorithmTypeObj;
        public AlgorithmGetFeatureCenter CurrentAlgorithmTypeObj
        {
            get { return _currentAlgorithmTypeObj; }
            set { UpdateProperty(ref _currentAlgorithmTypeObj, value); }
        }

        private bool _isShowFindLineParam;
        public bool IsShowFindLineParam
        {
            get { return _isShowFindLineParam; }
            set { UpdateProperty(ref _isShowFindLineParam, value); }
        }

        private bool _isShowFindCircleParam;
        public bool IsShowFindCircleParam
        {
            get { return _isShowFindCircleParam; }
            set { UpdateProperty(ref _isShowFindCircleParam, value); }
        }

        public static readonly DependencyProperty IsShowCreateViewProperty = DependencyProperty.Register("IsShowCreateView",
             typeof(bool), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public bool IsShowCreateView
        {
            get => (bool)GetValue(IsShowCreateViewProperty);
            set => SetValue(IsShowCreateViewProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty AlgorithmGetFeatureCenterProperty = DependencyProperty.Register("AlgorithmGetFeatureCenter",
            typeof(AlgorithmGetFeatureCenter), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public AlgorithmGetFeatureCenter AlgorithmGetFeatureCenter
        {
            get => (AlgorithmGetFeatureCenter)GetValue(AlgorithmGetFeatureCenterProperty);
            set => SetValue(AlgorithmGetFeatureCenterProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty AlgorithmGetFeatureCentersProperty = DependencyProperty.Register("AlgorithmGetFeatureCenters",
            typeof(ObservableCollection<AlgorithmGetFeatureCenter>), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public ObservableCollection< AlgorithmGetFeatureCenter> AlgorithmGetFeatureCenters
        {
            get => (ObservableCollection<AlgorithmGetFeatureCenter>)GetValue(AlgorithmGetFeatureCentersProperty);
            set => SetValue(AlgorithmGetFeatureCentersProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty ParamDataItemCollectionProperty = DependencyProperty.Register("ParamDataItemCollection",
            typeof(ObservableCollection<ParamDataItem>), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public ObservableCollection<ParamDataItem> ParamDataItemCollection
        {
            get => (ObservableCollection<ParamDataItem>)GetValue(ParamDataItemCollectionProperty);
            set => SetValue(ParamDataItemCollectionProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty FindModelParameterCollectionProperty = DependencyProperty.Register("FindModelParameterCollection",
            typeof(ObservableCollection<ParamDataItem>), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public ObservableCollection<ParamDataItem> FindModelParameterCollection
        {
            get => (ObservableCollection<ParamDataItem>)GetValue(FindModelParameterCollectionProperty);
            set => SetValue(FindModelParameterCollectionProperty, value);
        }

        // 定义依赖属性
        public static readonly DependencyProperty FindLineParameterCollectionProperty = DependencyProperty.Register("FindLineParameterCollection",
            typeof(ObservableCollection<ParamDataItem>), typeof(GetRectCenterByModelAndLineParamSetView), new PropertyMetadata());

        public ObservableCollection<ParamDataItem> FindLineParameterCollection
        {
            get => (ObservableCollection<ParamDataItem>)GetValue(FindLineParameterCollectionProperty);
            set => SetValue(FindLineParameterCollectionProperty, value);
        }

        public static readonly DependencyProperty GroupBoxHeaderProperty = DependencyProperty.Register("GroupBoxHeader", typeof(string), typeof(GetRectCenterByModelAndLineParamSetView));
        public string GroupBoxHeader
        {
            get=> (string)GetValue(GroupBoxHeaderProperty);
            set=> SetValue(GroupBoxHeaderProperty, value);
        }

        public static readonly DependencyProperty SaveModelPathProperty = DependencyProperty.Register("SaveModelPath", typeof(string), typeof(GetRectCenterByModelAndLineParamSetView));
        public string SaveModelPath
        {
            get => (string)GetValue(SaveModelPathProperty);
            set => SetValue(SaveModelPathProperty, value);
        }

        public static readonly DependencyProperty MHImageProperty = DependencyProperty.Register("MHImage", typeof(HImage), typeof(GetRectCenterByModelAndLineParamSetView));
        public HImage MHImage
        {
            get => (HImage)GetValue(MHImageProperty);
            set => SetValue(MHImageProperty, value);
        }

        public static readonly RoutedEvent CreateModelEvent = EventManager.RegisterRoutedEvent(
       "CreateModelHandler",
       RoutingStrategy.Bubble,
       typeof(RoutedEventHandler),
       typeof(GetRectCenterByModelAndLineParamSetView));

        public event RoutedEventHandler CreateModelHandler
        {
            add => AddHandler(CreateModelEvent, value);
            remove => RemoveHandler(CreateModelEvent, value);
        }



        protected virtual void OnCustomClick()
        {
            RoutedEventArgs args = new RoutedEventArgs(CreateModelEvent);
            RaiseEvent(args);
        }

        private void CreateModelBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OnCustomClick();
                MWindow mWindow = new MWindow() { Width = 1200, Height = 800 };
                var halconModelView = new HalconModelView() { };
                halconModelView.Loaded += HalconModelView_Loaded;
                mWindow.Content = halconModelView;
                mWindow.Show();
            }
            catch (Exception ex)
            {
            }
        }


        private void HalconModelView_Loaded(object sender, RoutedEventArgs e)
        {
            HalconModelView halconModelView = sender as HalconModelView;
            halconModelView.CreateModelParameter.RegisterDataChangeEvent();
            halconModelView.SavePath = this.SaveModelPath;
            if (this.MHImage != null && this.MHImage.IsInitialized()) halconModelView.SetImage(this.MHImage);
        }

        private void SetAlgorParamBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.AlgorithmGetFeatureCenter?.SetHalconAlgorParam();
            }, isShowMessage: true);
        }

        private void CreateAlgorithData_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                Type type = this.CurrentAlgorithmTypeObj.GetType();
                this.AlgorithmGetFeatureCenter = (AlgorithmGetFeatureCenter)Activator.CreateInstance(type);
                this.AlgorithmGetFeatureCenter.Ini();
                this.ReferUI();

            }, isShowMessage: true);
        }

        private void ReferUI()
        {
            if (this.AlgorithmGetFeatureCenter is AlgorithmGetRectCenter)
            {
                this.IsShowFindLineParam = true;
                this.IsShowFindCircleParam = false;
            }
            else if (this.AlgorithmGetFeatureCenter is AlgorithmGetCirclesCenter)
            {
                this.IsShowFindLineParam = false;
                this.IsShowFindCircleParam = true;
            }
            else
            if (this.AlgorithmGetFeatureCenter is AlgorithmGetShapeModelCenter)
            {
                this.IsShowFindLineParam = false;
                this.IsShowFindCircleParam = false;
            }
        }
    }
}
