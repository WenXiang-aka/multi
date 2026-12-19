using HalconDotNet;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public abstract class AlgorithmGetFeatureCenter : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set { UpdateProperty(ref _name, value); }
        }

        public abstract string TypeName { get; }

        [XmlIgnore]
        public virtual ObservableCollection<ParamDataItem> Params { get; set; } = new ObservableCollection<ParamDataItem>();
        public AlgorithmGetFeatureCenter()
        {
        }
        public abstract void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi);
        public abstract void SetHalconAlgorParam();

        public virtual void Ini()
        {
            this.Params.Clear();
        }

        [XmlIgnore]
        public virtual bool IsManualAction => false;
        
        public ObservableCollection<AlgorithmGetFeatureCenter> AlgorithmGetFeatureCenters { get; set; } = new ObservableCollection<AlgorithmGetFeatureCenter>();

        private AlgorithmGetFeatureCenter _currentAlgorithmTypeObj;
        public AlgorithmGetFeatureCenter CurrentAlgorithmTypeObj
        {
            get { return _currentAlgorithmTypeObj; }
            set { UpdateProperty(ref _currentAlgorithmTypeObj, value); }
        }
    }
}
