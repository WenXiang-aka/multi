using Mars.SP.HardWare;
using Mars.SP.HardwareView.IOCardView;
using Mars.SP.MControl.WPFControlLibrary;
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

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// MotionCardComponentsConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class AxesConfigView
    {
        public AxesConfigView()
        {
            InitializeComponent();
            this.Loaded += MotionCardComponentsConfigView_Loaded;
        }

        bool IsLoad = false;
        private void MotionCardComponentsConfigView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!this.IsLoad)
                {
                    IniUI();
                    this.IsLoad = true;
                }

            }
            catch (Exception)
            {
            } 
        }

        //// 定义依赖属性
        //public static readonly DependencyProperty MotionCardBaseProperty = DependencyProperty.Register("MotionCardBase", typeof(MotionCardBase), typeof(MotionCardComponentsConfigView), new PropertyMetadata());

        //public MotionCardBase MotionCardBase
        //{
        //    get => (MotionCardBase)GetValue(MotionCardBaseProperty);
        //    set => SetValue(MotionCardBaseProperty, value);
        //}

        public static readonly DependencyProperty AxisConfigForUserCollectionProperty = DependencyProperty.Register("AxisConfigForUserCollection", typeof(ObservableCollection<AxisConfigForUser>), typeof(AxesConfigView), new PropertyMetadata());

        public ObservableCollection<AxisConfigForUser> AxisConfigForUserCollection
        {
            get => (ObservableCollection<AxisConfigForUser>)GetValue(AxisConfigForUserCollectionProperty);
            set => SetValue(AxisConfigForUserCollectionProperty, value);
        }

        public static readonly DependencyProperty AxisCongigForGoHomeCollectionProperty = DependencyProperty.Register("AxisCongigForGoHomeCollection", typeof(ObservableCollection<AxisCongigForGoHome>), typeof(AxesConfigView), new PropertyMetadata());

        public ObservableCollection<AxisCongigForGoHome> AxisCongigForGoHomeCollection
        {
            get => (ObservableCollection<AxisCongigForGoHome>)GetValue(AxisCongigForGoHomeCollectionProperty);
            set => SetValue(AxisCongigForGoHomeCollectionProperty, value);
        }

        //public ObservableCollection<AxisConfigForUser> AxisConfigForUserCollection { get; set; } = new ObservableCollection<AxisConfigForUser>();
        //public ObservableCollection<AxisCongigForGoHome> AxisCongigForGoHomeCollection { get; set; } = new ObservableCollection<AxisCongigForGoHome>();
   

        public void IniUI()
        {
            //IniCollection();
            IniDataGrid();
        }


        //private MotionCardParam _motionCardParam
        //{
        //    get
        //    {
        //        if (this.MotionCardBase != null)
        //            return this.MotionCardBase.DeviceParam as MotionCardParam;
        //        else return null;
        //    }
        //}

        private void ClearCollection()
        {
            this.AxisConfigForUserCollection?.Clear();
            this.AxisCongigForGoHomeCollection?.Clear();

          
        }
        //private void IniCollection()
        //{
        //    this.ClearCollection();

        //    if (this._motionCardParam.Axes.Count > 0)
        //    {
        //        foreach (IAxis axis in this._motionCardParam.Axes)
        //        {
        //            this.AxisConfigForUserCollection.Add(axis.AxisParam.AxisCongigForUser);
        //            this.AxisCongigForGoHomeCollection.Add(axis.AxisParam.AxisCongigForGoHome);
        //        }
        //    }
        //}

        private void ClearDataGrid()
        {
            this.AxisConfigForUserDataGrid.Columns.Clear();
            this.AxisCongigForGoHomeDataGrid.Columns.Clear();

        }

        private void RefershDataGrid()
        {
            this.AxisConfigForUserDataGrid.Items.Refresh();
            this.AxisCongigForGoHomeDataGrid.Items.Refresh();
        }

        private void IniDataGrid()
        {
            this.ClearDataGrid();
            if (AxisConfigForUserCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(AxisConfigForUserCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.AxisConfigForUserDataGrid.Columns.Add(item);
                }
                this.AxisConfigForUserDataGrid.ItemsSource = AxisConfigForUserCollection;
            }

            if (AxisCongigForGoHomeCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(AxisCongigForGoHomeCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.AxisCongigForGoHomeDataGrid.Columns.Add(item);
                }

                this.AxisCongigForGoHomeDataGrid.ItemsSource = AxisCongigForGoHomeCollection;
            }
        }
    }
}
