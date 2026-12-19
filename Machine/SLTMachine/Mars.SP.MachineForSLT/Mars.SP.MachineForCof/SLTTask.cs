using Mars.SP.MachineForCof;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MachineForSLT
{
    public class SLTTask : NotifyPropertyChanged
    {
        public SLTTask() { }

        private string _taskName;
        public string TaskName
        {
            get => this._taskName;
            set=> UpdateProperty(ref this._taskName, value);
        }

        private int _index;
        public int Index
        {
            get => _index;
            set => UpdateProperty(ref this._index, value);
        }

        private ESLTTaskType _eSLTTaskType;
        public ESLTTaskType ESLTTaskType
        {
            get => _eSLTTaskType;
            set => UpdateProperty(ref this._eSLTTaskType, value);
        }

        public List<int> DrawerList { get; set; }
    }
}
