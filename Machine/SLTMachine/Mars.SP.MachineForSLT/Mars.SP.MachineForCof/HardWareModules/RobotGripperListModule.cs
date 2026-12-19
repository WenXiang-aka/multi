using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class RobotGripperListModule : HardwareModuleBase
    {
        public RobotGripperListModule()
        {
            this.Name = "RobotGripperListModule";
            this.DisplayName = "机械手电缸夹爪模块";
        }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RobotGripperListModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [Browsable(true)]
        [DisplayName("电缸卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperCardNames",
        WindowTitle = "选择夹爪/电缸卡")]
        public string ServoCylinderCardName { get; set; } = "ServoGripperCardBase0";

        [Browsable(true)]
        [DisplayName("电缸名称列表")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperNames", WindowTitle = "选择夹爪/电缸")]
        public List<string> ServoCylinderListName { get; set; } = new List<string>();

        [Browsable(true)]
        [DisplayName("夹爪卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperCardNames",
            WindowTitle = "选择夹爪/电缸卡")]
        public string ServoGripperCardName { get; set; } = "ServoGripperCardBase0";

        [Browsable(true)]
        [DisplayName("夹爪列表")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperNames", WindowTitle = "选择夹爪/电缸")]

        public List<string> ServoGripperListName { get; set; } = new List<string>();

        private GripperListModule _servoCylinderListModule;
        public GripperListModule ServoCylinderListModule
        {
            get => this._servoCylinderListModule;
            set => UpdateProperty(ref _servoCylinderListModule, value);
        }

        private GripperListModule _servoGripperListModule;
        public GripperListModule ServoGripperListModule   
        {
            get => this._servoGripperListModule;
            set => UpdateProperty(ref _servoGripperListModule, value);
        }

        public List<ParamDataItenNum> GripperListDistancList { get; set; } = new List<ParamDataItenNum>();
        [XmlIgnore]
        public ParamDataItemInt InsertOrPullOutIndex { get; set; } = new ParamDataItemInt() { Label = "序号", Max = 3, Min = 1 };

        public int Index => InsertOrPullOutIndex.Value - 1;

        [XmlIgnore]
        public ObservableCollection<GripperListModule> GripperListModules { get; set; } = new ObservableCollection<GripperListModule>();

        public override bool Create()
        {
            this.GripperListModules.Clear();
            this.Modules.Clear();
            if (this.ServoCylinderListName != null && this.ServoCylinderListName.Count > 0 && (!string.IsNullOrEmpty(ServoCylinderCardName)))
            {
                GripperListModule servoCylindeListModule = new GripperListModule();
                servoCylindeListModule.Name = "ServoCylinderListModule";
                servoCylindeListModule.DisplayName = "电缸列表模块";
                servoCylindeListModule.GripperListName = ServoCylinderListName;
                servoCylindeListModule.ServoGripperCardName = ServoCylinderCardName;
                servoCylindeListModule.Create();
                this.ServoCylinderListModule = servoCylindeListModule;
                this.GripperListModules.Add(servoCylindeListModule);
                this.Modules.Add(servoCylindeListModule);
            }

            if (this.ServoGripperListName != null && this.ServoGripperListName.Count > 0 && (!string.IsNullOrEmpty(ServoGripperCardName)))
            {
                GripperListModule gripperListModule = new GripperListModule();
                gripperListModule.Name = "GripperListModule";
                gripperListModule.DisplayName = "夹爪列表模块";
                gripperListModule.GripperListName = ServoGripperListName;
                gripperListModule.ServoGripperCardName = ServoGripperCardName;
                gripperListModule.Create();
                this.ServoGripperListModule = gripperListModule;
                this.GripperListModules.Add(gripperListModule);
                this.Modules.Add(gripperListModule);

                for (int i = 0; i < this.ServoGripperListName.Count - 1; i++)
                {
                    string startIndex = "1";

                    ParamDataItenNum param = new ParamDataItenNum() { Label = $"{startIndex}-{i + 2}距离" };
                    this.HardWaresAndParams.Params.Add(param);
                    this.GripperListDistancList.Add(param);
                }
            }

            return base.Create();
        }

        //public int GetIndexGripper()
        //{
        //    var grippers = this.ServoGripperListModule.GripperModules.ToList().FindAll(m => m.IsRetractedPos());
        //    if (grippers != null && grippers.Count > 0)
        //        return this.ServoGripperListModule.GripperModules.ToList().IndexOf(grippers[0]);
        //    else return -1;
        //}



        public override bool IniHardware()
        {
            this.GripperListModules.Add(ServoCylinderListModule);
            this.GripperListModules.Add(ServoGripperListModule);

            foreach (var item in this.GripperListModules)
            {
                item.Parent = this.Parent;
                item.IniHardware();
            }

            return true;
        }
        public override bool Initialize()
        {
            this.HardWaresAndParams.Params.Clear();
            foreach (var item in GripperListDistancList)
            {
                this.HardWaresAndParams.Params.Add(item);
            }

            foreach (var item in this.GripperListModules)
            {
                item.Initialize();
            }

            return base.Initialize();
        }

        public List<int> GripperList = new List<int>();
        public List<int> RefreshGripperProductIndexList()
        {
            GripperList.Clear();
            int numb = Math.Min(this._servoCylinderListModule.GripperModules.Count, this._servoCylinderListModule.GripperModules.Count);
            List<int> ints = new List<int>();
            for (int i = 0; i < numb; i++)
            {
                if (this._servoCylinderListModule.GripperModules[i].Enble.Value && this._servoCylinderListModule.GripperModules[i].Enble)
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
        public int GetGripperIndex(int gripperIndex)
        {
            int rtn = -1;
            if (GripperList.Count > 0)
            {
                for (int i = 0; i < GripperList.Count; i++)
                {
                    if (GripperList[i] == gripperIndex)
                    {
                        rtn = GripperList[i];
                        CurrentGripperIndex = GripperList[i];
                        GripperList.RemoveAt(i);
                        return rtn;
                    }
                }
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


        private bool GetIndexOk(int index) =>
             index >= 0 && index < this.ServoCylinderListModule.GripperModules.Count && index < this.ServoGripperListModule.GripperModules.Count;

        public void Insert()
        {
            Insert(this.Index);
        }
        public bool Insert(int index, bool isAddRelMove = false)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.ServoCylinderListModule.StretchGripper(index);
                if (isAddRelMove) if (rtn) rtn &= this.ServoCylinderListModule.GripperRelMove(index, -0.5);

                if (rtn) rtn &= this.ServoGripperListModule.StretchGripper(index);
                if (rtn) rtn &= this.ServoCylinderListModule.RetractGripper(index);
            }

            return rtn;
        }

        public bool ServoCylinderGoHome()
        {
            bool rtn = true;
            for (int i = 0; i < ServoGripperListModule.GripperListName.Count; i++)
            {
                rtn &= this.ServoCylinderListModule.GoHome(i);
            }
            return rtn;
        }

        public bool ServoGripperRetract()
        {
            bool rtn = this.ServoGripperListModule.RestractAllGripper();
            return rtn;
        }

        public bool ServoGripperGoHome()
        {
            bool rtn = true;
            for (int i = 0; i < ServoGripperListModule.GripperListName.Count; i++)
            {
                rtn &= this.ServoGripperListModule.GoHome(i);
            }
            return rtn;
        }

        public void PullOut()
        {
            PullOut(this.Index);
        }

        public bool PullOut(int index)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.ServoGripperListModule.StretchGripper(index);
                if (rtn) rtn &= this.ServoCylinderListModule.StretchGripper(index);
                if (rtn) rtn &= this.ServoGripperListModule.RetractGripper(index);
                if (rtn) rtn &= this.ServoCylinderListModule.RetractGripper(index);
            }
            return rtn;

        }

        public bool InsertAll()
        {
            bool rtn = this.ServoCylinderListModule.StretchAllGripper();
            if (rtn) rtn &= this.ServoGripperListModule.StretchAllGripper();
            if (rtn) rtn &= this.ServoCylinderListModule.RestractAllGripper();
            return rtn;
        }

        public bool PullOutAll()
        {
            bool rtn = this.ServoGripperListModule.StretchAllGripper();
            if (rtn) rtn &= this.ServoCylinderListModule.StretchAllGripper();
            if (rtn) rtn &= this.ServoGripperListModule.RestractAllGripper();
            if (rtn) rtn &= this.ServoCylinderListModule.RestractAllGripper();
            return rtn;
        }
    }
}
