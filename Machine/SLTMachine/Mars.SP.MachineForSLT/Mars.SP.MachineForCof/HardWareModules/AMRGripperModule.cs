using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AMRGripperModule : HardwareModuleBase
    {
        public AMRGripperModule()
        {
            Name = "AMRGripperModule";
            DisplayName = "AMR气缸夹爪模块";
        }

        private DemoUIBase _demoUIBase;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null) _demoUIBase = new AMRGripperModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("AMR气缸列表")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetCylinderListModulesNameList", WindowTitle = "选择AMR气缸列表")]
        public string CylinderListModuleName { get; set; } = "AMRCylinderListModule";

        [Browsable(true)]
        [DisplayName("夹爪卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperCardNames", WindowTitle = "选择夹爪/缸卡")]
        public string ServoGripperCardName { get; set; } = "GripperCard_Gripper";

        [Browsable(true)]
        [DisplayName("夹爪列表")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperNames", WindowTitle = "选择夹爪/气缸")]
        public List<string> ServoGripperListName { get; set; } = new List<string>();

        private CylinderListModule _cylinderListModule;

        [XmlIgnore]
        public CylinderListModule CylinderListModule
        {
            get => _cylinderListModule;
            set => UpdateProperty(ref _cylinderListModule, value);
        }

        private GripperListModule _servoGripperListModule;

        public GripperListModule ServoGripperListModule
        {
            get => _servoGripperListModule;
            set => UpdateProperty(ref _servoGripperListModule, value);
        }

        public ObservableCollection<ParamDataItem> GripperListDistancList { get; set; } = new ObservableCollection<ParamDataItem>();

        [XmlIgnore]
        public Dictionary<int, (double x, double y)> GripperDistanceDic { get; set; } = new Dictionary<int, (double, double)>();

        [XmlIgnore]
        public ParamDataItemInt InsertOrPullOutIndex { get; set; } = new ParamDataItemInt { Label = "夹爪序号", Min = 1, Max = 2, Value = 1 };

        [Browsable(true)]
        [DisplayName("附加位置个数")]
        public int GripperExPosNumb { get; set; } = 2;

        [XmlIgnore]
        public int Index => InsertOrPullOutIndex.Value - 1;

        public override bool Create()
        {
            CreateGripperListModule();
            return base.Create();
        }

        private void CreateGripperListModule()
        {
            if (ServoGripperListName == null || ServoGripperListName.Count == 0 || string.IsNullOrWhiteSpace(ServoGripperCardName)) return;

            GripperListModule gripperListModule = new GripperListModule();
            gripperListModule.Name = "GripperListModule";
            gripperListModule.DisplayName = "夹爪列表模块";
            gripperListModule.GripperListName = ServoGripperListName;
            gripperListModule.ServoGripperCardName = ServoGripperCardName;
            gripperListModule.GripperExPosNumb = GripperExPosNumb;
            gripperListModule.Create();

            ServoGripperListModule = gripperListModule;
            Modules.Add(gripperListModule);

            GripperListDistancList.Clear();
            for (int i = 0; i < ServoGripperListName.Count; i++)
            {
                ParamDataItenNum paramx = new ParamDataItenNum { Label = $"夹爪{i + 1}X坐标" };
                ParamDataItenNum paramy = new ParamDataItenNum { Label = $"夹爪{i + 1}Y坐标" };
                GripperListDistancList.Add(paramx);
                GripperListDistancList.Add(paramy);
            }
        }

        public override bool IniHardware()
        {
            CylinderListModule = ModuleManager.Instance.GetModuleByName(CylinderListModuleName) as CylinderListModule;
            ServoGripperListModule.Parent = Parent;
            ServoGripperListModule.IniHardware();
            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();
            HardwareModuleBaseList.Clear();

            if (CylinderListModule != null) HardwareModuleBaseList.Add(CylinderListModule);

            if (ServoGripperListModule != null)
            {
                ServoGripperListModule.Initialize();
                HardwareModuleBaseList.Add(ServoGripperListModule);
            }

            AddCommandAndParam(_commands, _paramItems, "通用", CategoryCommon);

            RefreshGripperDisDic();

            return true;
        }

        private bool IsCylinderIndexValid(int index)
        {
            return CylinderListModule?.CylinderModules != null && index >= 0 && index < CylinderListModule.CylinderModules.Count;
        }

        private bool IsGripperIndexValid(int index)
        {
            return ServoGripperListModule?.GripperModules != null && index >= 0 && index < ServoGripperListModule.GripperModules.Count;
        }

        public GripperModule GetGripperModule(int index)
        {
            if (!IsGripperIndexValid(index)) return null;
            return ServoGripperListModule.GripperModules[index];
        }

        public (double x, double y)? GetGripperPos(int index)
        {
            if (!IsGripperIndexValid(index)) return null;
            if (!GripperDistanceDic.TryGetValue(index, out var pos)) return null;
            return pos;
        }

        public bool GetGripperOffset(int index, out double offsetX, out double offsetY)
        {
            offsetX = 0;
            offsetY = 0;

            //以0号夹爪为基准点
            var basePos = GetGripperPos(0);

            var currentPos = GetGripperPos(index);

            if (!basePos.HasValue || !currentPos.HasValue) return false;

            offsetX = currentPos.Value.x + basePos.Value.x;
            offsetY = currentPos.Value.y + basePos.Value.y;
            return true;
        }

        public bool MoveToGripperExPos(int index, int posIndex, bool isCheckMotionDone = true)
        {
            GripperModule gripperModule = GetGripperModule(index);
            return gripperModule != null && gripperModule.ExGripperPosMove(posIndex, isCheckMotionDone);
        }

        public bool MoveToGripperPreClampPos(int index, bool isCheckMotionDone = true)
        {
            return MoveToGripperExPos(index, 0, isCheckMotionDone);
        }

        public bool MoveToGripperPutProductPos(int index, bool isCheckMotionDone = true)
        {
            return MoveToGripperExPos(index, 1, isCheckMotionDone);
        }

        public bool MoveToGripperStretchPos(int index, bool isCheckMotionDone = true)
        {
            GripperModule gripperModule = GetGripperModule(index);
            return gripperModule != null && gripperModule.MoveToStretchPos(isCheckMotionDone);
        }

        public bool MoveToGripperRetractPos(int index, bool isCheckMotionDone = true)
        {
            GripperModule gripperModule = GetGripperModule(index);
            return gripperModule != null && gripperModule.MoveToRetractPos(isCheckMotionDone);
        }

        public bool StretchCylinder(int index, bool isWait = true) => IsCylinderIndexValid(index) && CylinderListModule.CylinderModules[index].Stretch(isWait);
        public bool RetractCylinder(int index, bool isWait = true) => IsCylinderIndexValid(index) && CylinderListModule.CylinderModules[index].Retract(isWait);
        public bool StretchAllCylinder() => CylinderListModule != null && CylinderListModule.StretchAll();
        public bool RetractAllCylinder() => CylinderListModule != null && CylinderListModule.RetractAll();
        public bool StretchGripper(int index, bool isCheckMotionDone = true) => IsGripperIndexValid(index) && ServoGripperListModule.StretchGripper(index, isCheckMotionDone);
        public bool RetractGripper(int index, bool isCheckMotionDone = true) => IsGripperIndexValid(index) && ServoGripperListModule.RetractGripper(index, isCheckMotionDone);
        public bool StretchAllGripper(bool isCheckMotionDone = true) => ServoGripperListModule != null && ServoGripperListModule.StretchAllGripper(isCheckMotionDone);
        public bool RetractAllGripper(bool isCheckMotionDone = true) => ServoGripperListModule != null && ServoGripperListModule.RestractAllGripper(isCheckMotionDone);

        public bool GetProduct(int index)
        {
            if (!StretchGripper(index)) return false;
            if (!StretchCylinder(index)) return false;
            if (!RetractGripper(index)) return false;
            return RetractCylinder(index);
        }

        public bool PutProduct(int index)
        {
            if (!StretchCylinder(index)) return false;
            if (!StretchGripper(index)) return false;
            return RetractCylinder(index);
        }

        public bool GetAllProduct()
        {
            if (!StretchAllGripper()) return false;
            if (!StretchAllCylinder()) return false;
            if (!RetractAllGripper()) return false;
            return RetractAllCylinder();
        }

        public bool PutAllProduct()
        {
            if (!StretchAllCylinder()) return false;
            if (!StretchAllGripper()) return false;
            return RetractAllCylinder();
        }


        public List<int> GripperList = new List<int>();
        public List<int> RefreshGripperProductIndexList()
        {
            GripperList.Clear();
            int numb = this.ServoGripperListModule.GripperModules.Count;
            List<int> ints = new List<int>();
            for (int i = 0; i < numb; i++)
            {
                if (this.ServoGripperListModule.GripperModules[i].Enble.Value)
                    ints.Add(i);
            }

            GripperList = ints;
            return ints;
        }

        public int CurrentGripperIndex = 0;
        public int GetGripperIndex()
        {
            int rtn = -1;
            if (GripperList.Count > 0)
            {
                rtn = GripperList[0];
                CurrentGripperIndex = GripperList[0];
                GripperList.RemoveAt(0);
            }

            return rtn;
        }

        public int CheckGripperIndex()
        {
            int rtn = -1;
            if (GripperList.Count > 0)
            {
                rtn = GripperList[0];
                CurrentGripperIndex = GripperList[0];
            }

            return rtn;
        }

        public void ClearGripperList()
        {
            GripperList.Clear();
        }

        public void RefreshGripperDisDic()
        {
            int count = 0;
            GripperDistanceDic.Clear();

            for (int i = 0; i + 1 < GripperListDistancList.Count; i += 2)
            {
                double x = ((ParamDataItenNum)GripperListDistancList[i]).Value;
                double y = ((ParamDataItenNum)GripperListDistancList[i + 1]).Value;
                GripperDistanceDic[count] = (x, y);
                count++;
            }
        }
    }
}