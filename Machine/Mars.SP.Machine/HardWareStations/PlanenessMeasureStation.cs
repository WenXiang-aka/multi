using Mars.SP.Common;
using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class PlanenessMeasureStation : HardwareStationBase
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new PlanenessMeasureStationDemoView(this); //TapeConveyStationDemoView(this);
                return _demoUIBase;
            }

            set => _demoUIBase = value;
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Process);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Process);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Process, logType);
        }

        public override bool IniHardware()
        {
            //this.CheckIsHaveFilmModule = Modules.FirstOrDefault(m => m.Name == CheckIsHaveFilmModuleName) as CheckIsHaveFilmModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            
            return base.Initialize();
        }
    }
}
