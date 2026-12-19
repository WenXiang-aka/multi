using Mars.SP.Common;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Calibration.Core
{
    public class CalibVerify : NotifyPropertyChanged, IMachineCalib
    {
        public string Name { get; set; } = "CalibVerify";
        public string TypeDisplayName { get; set; } = "标定验证";
        public string TypeDisplay2Name { get; set; } = "标定验证";
        public string Description{ get; set; }
        [Browsable(true)]
        [DisplayName("站点名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(CalibVerify), SourceMethod = "GetStationNames",
         WindowTitle = "站选择")]
        public string StationName { get; set; }

        public static List<string> GetStationNames() => StationManager.Instance.GetStationNames();
        public string CalibFilePath
        {
            get
            {
                if (!Directory.Exists(CameraCalibManager.Instance.CalibVerifyPath))
                    Directory.CreateDirectory(CameraCalibManager.Instance.CalibVerifyPath);
                return Path.Combine(CameraCalibManager.Instance.CalibVerifyPath, this.Name/* + ".config"*/);
            }
        }

        public event Action RefershDataEvent;

        private IStation _station;

        [XmlIgnore]
        public IStation Station
        {
            get => _station;
            set => UpdateProperty(ref _station, value);
        }
        public void Initialize()
        {
            //StationManager.Instance.ImportStationByName(this.StationName);
            this.Station = StationManager.Instance.GetStationByName(this.StationName);
            
        }

        public bool Load(string path, out IMachineCalib calib)
        {
            bool rtn = true;
            CalibVerify calib1 = SerializeHelper.Load<CalibVerify>(this.GetType(), path) as CalibVerify;
            calib = calib1;
            return rtn;
        }

        public void Save()
        {
            SerializeHelper.Save(this, CalibFilePath);
        }

        public void RefershData()
        {
            //throw new NotImplementedException();
        }


        public void Start()
        {
           // throw new NotImplementedException();
        }

        public void Stop()
        {
            //throw new NotImplementedException();
        }

        public void Create()
        {
            //throw new NotImplementedException();
        }
    }
}
