using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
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

namespace Mars.SP.StickingHeatDissipationPatchMachine
{
    /// <summary>
    /// HistoricalDataView.xaml 的交互逻辑
    /// </summary>
    public partial class HistoricalDataView
    {
        public HistoricalDataView()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        //public FeedStation FeedStation => StickFilmMachineStationManager.Instance.MFeedStation;
        //public AttachStation AttachStation => StickFilmMachineStationManager.Instance.MAttachStation;
        //public ReCheckStation ReCheckStation => StickFilmMachineStationManager.Instance.MRecheckStation;
        //public StackStation StackStation => StickFilmMachineStationManager.Instance.MStackStation;
    }
}
