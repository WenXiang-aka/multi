using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class AttachFilmSupportModule : HardwareModuleWithIO
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ModuleBaseWithCommandDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
     
        [Browsable(true)]
        [DisplayName("气缸列表名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderListModulesNameList",
            WindowTitle = "选气缸列表模块")]
        public string CylinderModulesName { get; set; }

        [XmlIgnore]
        public CylinderListModule CylinderListModule { get; set; }

        [Browsable(true)]
        [DisplayName("真空吸模块名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetSuckerModuleNames",
            WindowTitle = "模块选择")]
        public string SuckerModuleName { get; set; }
        [XmlIgnore]
        public SuckerModule SuckerModule = new SuckerModule();
        public override bool Create()
        {
            return base.Create();
        }
        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            return rtn;
        }

        public override bool Initialize()
        {
            base.Initialize();
            this.HardwareModuleBaseList.Clear();
            this.CylinderListModule = ModuleManager.Instance.GetModuleByName(this.CylinderModulesName) as CylinderListModule;
            this.SuckerModule = ModuleManager.Instance.GetModuleByName(this.SuckerModuleName) as SuckerModule;
            this.HardwareModuleBaseList.Add(CylinderListModule);
            this.HardwareModuleBaseList.Add(SuckerModule);
            this.AddCommandAndParam(this._commands, _paramItems, "通用", CategoryCommon);
            StickFilmMachineStationManager.Instance.PreTapeMoveFunc -= Instance_PreTapeMoveFunc;
            StickFilmMachineStationManager.Instance.PreTapeMoveFunc += Instance_PreTapeMoveFunc;

            StickFilmMachineStationManager.Instance.FeedTapeEvent -= Instance_FeedTapeEvent;
            StickFilmMachineStationManager.Instance.FeedTapeEvent += Instance_FeedTapeEvent;

            return true;
        }

        private bool Instance_FeedTapeEvent()
        {
            return this.CylinderListModule.RetractAll();
        }

        public bool PreTapePositioningEvent()
        {
            return this.CylinderListModule.StretchCylinderGroupIndex(0);
        }

        private bool Instance_PreTapeMoveFunc()
        {
            return RetractHalfSupport();
        }

        public bool StrechSupport()
        {
            bool rtn = true;
            rtn = this.CylinderListModule.StretchAll();
            if (rtn) rtn &= this.SuckerModule.SuckAction();
            return rtn;
        }

        public bool StrechHalfSupport()
        {
            bool rtn = true;
            rtn = this.CylinderListModule.StretchCylinderGroupIndex(1);
            if (rtn) rtn &= this.SuckerModule.SuckAction();
            ;
            return rtn;
        }

        public bool RetractSupport()
        {
            bool rtn = true;
            if (this.CylinderListModule.IsRetractAll()) return true;
            if (rtn) rtn &= this.SuckerModule.BlowAction();
            if (rtn) rtn &= this.CylinderListModule.RetractAll();
            return rtn;
        }

        public bool RetractHalfSupport()
        {
            bool rtn = this.SuckerModule.BlowAction();
            if (rtn) rtn &= this.CylinderListModule.RetractCylinderGroupIndex(0);
            return rtn;
        }

        [Buttonable("支撑板伸出", Category = CategoryCommon)]
        public void StrechSupportForBtn()
        {
            this.StrechSupport();
        }

        [Buttonable("支撑板上下伸出", Category = CategoryCommon)]
        public void StrechHalfSupportForBtn()
        {
            this.StrechHalfSupport();
        }

        [Buttonable("支撑板缩回", Category = CategoryCommon)]
        public void RetractSupportForBtn()
        {
            this.RetractSupport();
        }


        [Buttonable("支撑板上下缩回", Category = CategoryCommon)]
        public void RetractHalfSupportForBtn()
        {
            this.RetractHalfSupport();
        }
    }
}
