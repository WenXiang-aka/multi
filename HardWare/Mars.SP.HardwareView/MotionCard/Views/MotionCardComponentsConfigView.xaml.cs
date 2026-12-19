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
    public partial class MotionCardComponentsConfigView 
    {
        public MotionCardComponentsConfigView()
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

        // 定义依赖属性
        public static readonly DependencyProperty MotionCardBaseProperty = DependencyProperty.Register("MotionCardBase", typeof(MotionCardBase), typeof(MotionCardComponentsConfigView), new PropertyMetadata());

        public MotionCardBase MotionCardBase
        {
            get => (MotionCardBase)GetValue(MotionCardBaseProperty);
            set => SetValue(MotionCardBaseProperty, value);
        }

        public ObservableCollection<AxisConfigForUser> AxisConfigForUserCollection { get; set; } = new ObservableCollection<AxisConfigForUser>();
        public ObservableCollection<AxisCongigForGoHome> AxisCongigForGoHomeCollection { get; set; } = new ObservableCollection<AxisCongigForGoHome>();
        public ObservableCollection<IDigitInput> DigitalInputBaseCollection { get; set; } = new ObservableCollection<IDigitInput>();
        public ObservableCollection<IDigitOutput> DigitalOutputBaseCollection { get; set; } = new ObservableCollection<IDigitOutput>();
        public ObservableCollection<IAnalogInput> AnalogInputBaseCollection { get; set; } = new ObservableCollection<IAnalogInput>();
        public ObservableCollection<IAnalogOutput> AnalogOutputBaseCollection { get; set; } = new ObservableCollection<IAnalogOutput>();

        public void IniUI()
        {
            IniCollection();
            IniDataGrid();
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

        private void ClearCollection()
        {
            this.AxisConfigForUserCollection?.Clear();
            this.AxisCongigForGoHomeCollection?.Clear();

            this.DigitalInputBaseCollection?.Clear();
            this.DigitalOutputBaseCollection.Clear();

            this.AnalogInputBaseCollection?.Clear();
            this.AnalogOutputBaseCollection?.Clear();
        }
        private void IniCollection()
        {
            this.ClearCollection();

            if (this._motionCardParam.Axes.Count > 0)
            {
                foreach (IAxis axis in this._motionCardParam.Axes)
                {
                    this.AxisConfigForUserCollection.Add(axis.AxisParam.AxisCongigForUser);
                    this.AxisCongigForGoHomeCollection.Add(axis.AxisParam.AxisCongigForGoHome);
                }
            }

            if (this._motionCardParam.DigitInputs.Count > 0 || this._motionCardParam.DigitOutputs.Count > 0)
            {
                foreach (var item in this._motionCardParam.DigitInputs)
                {
                    this.DigitalInputBaseCollection.Add(item);
                }

                foreach (var item in this._motionCardParam.DigitOutputs)
                {
                    this.DigitalOutputBaseCollection.Add(item);
                }
            }

            if (this._motionCardParam.AnalogInputs.Count > 0 || this._motionCardParam.AnalogOutputs.Count > 0)
            {
                foreach (var item in this._motionCardParam.AnalogInputs)
                {
                    this.AnalogInputBaseCollection.Add(item);
                }

                foreach (var item in this._motionCardParam.AnalogOutputs)
                {
                    this.AnalogOutputBaseCollection.Add(item);
                }
            }
        }

        private void ClearDataGrid()
        {
            this.AxisConfigForUserDataGrid.Columns.Clear();
            this.AxisCongigForGoHomeDataGrid.Columns.Clear();
            this.DigitalInputParaDataGrid.Columns.Clear();
            this.DigitalOutputParaDataGrid.Columns.Clear();
            this.AnalogInputParaDataGrid.Columns.Clear();
            this.AnalogOutputParaDataGrid.Columns.Clear();
        }

        private void RefershDataGrid()
        {
            this.AxisConfigForUserDataGrid.Items.Refresh();
            this.AxisCongigForGoHomeDataGrid.Items.Refresh();
            this.DigitalInputParaDataGrid.Items.Refresh();
            this.DigitalOutputParaDataGrid.Items.Refresh();
            this.AnalogInputParaDataGrid.Items.Refresh();
            this.AnalogOutputParaDataGrid.Items.Refresh();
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

            if (DigitalInputBaseCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(DigitalInputBaseCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.DigitalInputParaDataGrid.Columns.Add(item);
                }

                this.DigitalInputParaDataGrid.ItemsSource = DigitalInputBaseCollection;
            }

            if (DigitalOutputBaseCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(DigitalOutputBaseCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.DigitalOutputParaDataGrid.Columns.Add(item);
                }

                this.DigitalOutputParaDataGrid.ItemsSource = DigitalOutputBaseCollection;
            }

            if (AnalogInputBaseCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(AnalogInputBaseCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.AnalogInputParaDataGrid.Columns.Add(item);
                }

                this.AnalogInputParaDataGrid.ItemsSource = AnalogInputBaseCollection;
            }

            if (AnalogOutputBaseCollection?.Count > 0)
            {
                List<DataGridColumn> dataGridColumnList = DataGridHelper.GenDataGridColumn(AnalogOutputBaseCollection[0]);
                foreach (var item in dataGridColumnList)
                {
                    this.AnalogOutputParaDataGrid.Columns.Add(item);
                }

                this.AnalogOutputParaDataGrid.ItemsSource = AnalogOutputBaseCollection;
            }
        }
    }
}
