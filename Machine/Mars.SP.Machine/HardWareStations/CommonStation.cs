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
    public class CommonStation : HardwareStationBase
    {
        public CommonStation()
        {
            this.Name = "CommonStation";
            this.DisplayName = "通用功能站";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CommonStationDemoView(this);
                return _demoUIBase;
            }

            set => _demoUIBase = value;
        }

        public override LogType LogType { get; set; } = LogType.Common;
        public override bool IniHardware()
        {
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
