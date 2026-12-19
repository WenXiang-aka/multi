using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardwareView
{
    public class PosData : NotifyPropertyChanged
    {
        public PosData()
        {
        }
        public string AxisName { get; set; }
        private double _pos;
        public double Pos
        {
            get { return _pos; }
            set
            {
                UpdateProperty(ref this._pos, value);
            }
        }
    }
}
