using Mars.SP.Calibration.Core;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public class HardWareDemoMachineCalib : NotifyPropertyChanged, IMachineCalib
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public string CalibFilePath => string.Empty;

        public string TypeDisplayName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string TypeDisplay2Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public event Action RefershDataEvent;

        public void Create()
        {
            throw new NotImplementedException();
        }

        public void Initialize()
        {
        }

        public bool Load(string path, out IMachineCalib calib)
        {
            throw new NotImplementedException();
        }

        public void RefershData()
        {
           
        }

        public void Save()
        {
            throw new NotImplementedException();
        }

        public void Start()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            throw new NotImplementedException();
        }
    }
}
