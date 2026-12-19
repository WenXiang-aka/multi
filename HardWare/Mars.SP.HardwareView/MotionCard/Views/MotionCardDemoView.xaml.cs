using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.HardwareView.MotionCard
{
    /// <summary>
    /// MotionCardDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class MotionCardDemoView 
    {

        public MotionCardDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += MotionCardDemoView_Loaded;
            this.Unloaded += MotionCardDemoView_Unloaded;
           
        }

        private void MotionCardDemoView_Unloaded(object sender, RoutedEventArgs e)
        {
          
        }

        private void MotionCardDemoView_Loaded(object sender, RoutedEventArgs e)
        {
         
        }

        private MotionCardBase _motionCardBase;

        public MotionCardBase MotionCardBase
        {
            get => this._motionCardBase;
            set => UpdateProperty(ref _motionCardBase, value);
        }

        public MotionCardDemoView(MotionCardBase motionCard) : this()
        {
            this.MotionCardBase = motionCard;
        }

    


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Random random = new Random();

            //foreach (var item in DigitalOutputBaseCollection)
            //{
            //    item.Value = random.NextDouble() > 0.5;
            //}

            //for (var i = 0; i < DigitalInputBaseCollection.Count; i++)
            //{
            //    DigitalInputBaseCollection[i].Value = random.NextDouble() > 0.5;
            //}
            //foreach (var item in DigitalInputBaseCollection)
            //{
            //    item.GetInput(out bool value);
            //    item.Value = value;
            //}
        }
    } 
}
