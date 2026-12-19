using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class CylinderListModule : HardwareModuleBase
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CylinderListModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        [Browsable(true)]
        [DisplayName("气缸模块名称集合")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderModulesNameList",
              WindowTitle = "选择气缸模块")]
        public List<string> CylinderModulesName { get; set; } = new List<string>();

        [XmlIgnore]
        public List<CylinderModule> CylinderModules { get; set; }= new List<CylinderModule>();


        public ObservableCollection<CylinderSequenceItem> CylinderSequenceItemList { get; set; } = new ObservableCollection<CylinderSequenceItem>();


        public CylinderSequenceItem CurrentCylinderSequenceItem {  get; set; }
        public override bool Create()
        {
            bool rtn = false;
            rtn = base.Create();
            foreach (var moduleName in CylinderModulesName)
            {
                var module = ModuleManager.Instance.GetModuleByName(moduleName) as CylinderModule;
                if (module != null)
                {
                    this.CylinderModules.Add(module);
                    this.CylinderSequenceItemList.Add(new CylinderSequenceItem()
                    {
                        CylinderModule = module,
                        CylinderModuleName = moduleName,
                    });
                }
            }

            return rtn;
        }

        public override bool IniHardware()
        {
            return true;
        }

        public override bool Initialize()
        {
            bool rtn = false;
            rtn = base.Initialize();
            this.CylinderModules.Clear();
            foreach (var moduleName in CylinderModulesName)
            {
                var module = ModuleManager.Instance.GetModuleByName(moduleName) as CylinderModule;
                if (module != null)
                {
                    this.CylinderModules.Add(module);
                }
            }

            foreach (var item in CylinderSequenceItemList)
            {
                var cylinder = CylinderModules.FirstOrDefault(a => a.Name == item.CylinderModuleName);
                if (cylinder != null) item.CylinderModule = cylinder;
            }

            return rtn;
        }

        public void RefershCylinderSequenceItemList()
        {
            this.CylinderModules.Clear();
            this.CylinderSequenceItemList.Clear();
            foreach (var moduleName in CylinderModulesName)
            {
                var module = ModuleManager.Instance.GetModuleByName(moduleName) as CylinderModule;
                if (module != null)
                {
                    this.CylinderModules.Add(module);
                    this.CylinderSequenceItemList.Add(new CylinderSequenceItem()
                    {
                        CylinderModule = module,
                        CylinderModuleName = moduleName,
                    });
                }
            }
        }

        public bool StretchAll()
        {
            bool rtn = true;
            if (IsStretchAll()) return true;
            var orderList = this.CylinderSequenceItemList.OrderBy(c => c.StretchSequenceNumber).GroupBy(c => c.StretchSequenceNumber).ToList();
            foreach (var collection in orderList)
            {
                if (rtn)
                {
                    List<Task<bool>> tasks = new List<Task<bool>>();
                    foreach (var item in collection)
                    {
                        var task = Task<bool>.Run(() => item.CylinderModule.Stretch());
                        tasks.Add(task);
                    }

                    Task.WaitAll(tasks.ToArray());
                    List<bool> bools = new List<bool>();
                    foreach (var item in tasks)
                    {
                        if (item.Result) bools.Add(true);
                    }

                    rtn &= (bools.Count == tasks.Count);
                    if (!rtn) break;
                }
            }

            return rtn;
        }

        public bool IsStretchAll()
        {
            bool rtn = false;
            List<bool> bools = new List<bool>();
            foreach (var item in this.CylinderSequenceItemList)
            {
                if (item.CylinderModule != null)
                {
                    rtn &= item.CylinderModule.IsStretch(out bool isStretch);
                    if (isStretch) bools.Add(true);
                }
            }

            return rtn = bools.Count == this.CylinderSequenceItemList.Count;
        }

        public bool StretchCylinderGroupIndex(int groupIndex)
        {
            bool rtn = false;
            var orderList = this.CylinderSequenceItemList.OrderBy(c => c.StretchSequenceNumber).GroupBy(c => c.StretchSequenceNumber).ToList();
            if (groupIndex >= 0 && groupIndex < orderList.Count)
            {
                var collection = orderList[groupIndex];
                List<Task<bool>> tasks = new List<Task<bool>>();
                foreach (var item in collection)
                {
                    var task = Task<bool>.Run(() => item.CylinderModule.Stretch());
                    tasks.Add(task);
                }

                Task.WaitAll(tasks.ToArray());
                List<bool> bools = new List<bool>();
                foreach (var item in tasks)
                {
                    if (item.Result) bools.Add(true);
                }

                rtn = (bools.Count == tasks.Count);
            }
            return rtn;
        }

        public bool RetractCylinderGroupIndex(int groupIndex)
        {
            bool rtn = false;
            var orderList = this.CylinderSequenceItemList.OrderBy(c => c.RetractSequenceNumber).GroupBy(c => c.RetractSequenceNumber).ToList();
            if (groupIndex >= 0 && groupIndex < orderList.Count)
            {
                var collection = orderList[groupIndex];
                List<Task<bool>> tasks = new List<Task<bool>>();
                foreach (var item in collection)
                {
                    var task = Task<bool>.Run(() => item.CylinderModule.Retract());
                    tasks.Add(task);
                }

                Task.WaitAll(tasks.ToArray());
                List<bool> bools = new List<bool>();
                foreach (var item in tasks)
                {
                    if (item.Result) bools.Add(true);
                }

                rtn = (bools.Count == tasks.Count);
            }
            return rtn;
        }

        public bool RetractAll()
        {
            bool rtn = true;
            if (IsRetractAll()) return true;
            var orderList = this.CylinderSequenceItemList.OrderBy(c => c.RetractSequenceNumber).GroupBy(c => c.RetractSequenceNumber).ToList();
            foreach (var collection in orderList)
            {
                List<Task<bool>> tasks = new List<Task<bool>>();
                foreach (var item in collection)
                {
                    var task = Task<bool>.Run(() => item.CylinderModule.Retract());
                    tasks.Add(task);
                }

                Task.WaitAll(tasks.ToArray());
                List<bool> bools = new List<bool>();
                foreach (var item in tasks)
                {
                    if (item.Result) bools.Add(true);
                }

                rtn &= (bools.Count == tasks.Count);
                if (!rtn) break;
            }

            return rtn;
        }

        public bool IsRetractAll()
        {
            bool rtn = false;
            List<bool> bools = new List<bool>();
            foreach (var item in this.CylinderSequenceItemList)
            {
                if (item.CylinderModule != null)
                {
                    rtn &= item.CylinderModule.IsRetract(out bool isRetract);
                    if (isRetract) bools.Add(true);
                }
            }
            return rtn = bools.Count == this.CylinderSequenceItemList.Count;
        }
    }

    public class CylinderSequenceItem : NotifyPropertyChanged
    {
        [XmlIgnore]
        public CylinderModule CylinderModule { get; set; }
        public string CylinderModuleName { get; set; }

        private int _stretchSequenceNumber;
        public int StretchSequenceNumber
        {
            get { return _stretchSequenceNumber; }
            set
            {
                UpdateProperty(ref _stretchSequenceNumber, value);
            }
        }

        private int _retractSequenceNumber;
        public int RetractSequenceNumber
        {
            get { return _retractSequenceNumber; }
            set
            {
                UpdateProperty(ref _retractSequenceNumber, value);
            }
        }
    }


}
