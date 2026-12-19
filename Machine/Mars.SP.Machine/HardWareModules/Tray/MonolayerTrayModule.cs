using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class MonolayerTrayModule : HardwareModuleBase
    {
        public Tray Tray { get; set; } = new Tray();

        public MonolayerTrayModule()
        {
            this.Name = "MonolayerTrayModule";
            this.DisplayName = "单层Tray";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MonolayerTrayDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public override bool IniHardware()
        {
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.HardWaresAndParams.Params.AddRange(Tray.Params);
            Tray.Ini();
            //this.Tray.GetAllProducts();
            //this.GetTrays();
            return true;
        }
        public override bool Create()
        {
            return base.Create();
        }

        public override void Save()
        {
            base.Save();
            this.Tray.Ini();
        }
    }
}
