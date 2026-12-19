using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class GripperListModule : HardwareModuleBase
    {
        public GripperListModule()
        {
            this.Name = "GripperListModule";
            this.DisplayName = "夹爪/电缸列表模块";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new GripperListModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        [Browsable(true)]
        [DisplayName("夹爪/电缸卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperCardNames",
          WindowTitle = "选择夹爪/电缸卡")]
        public string ServoGripperCardName { get; set; } = "ServoGripperCardBase0";

        [Browsable(true)]
        [DisplayName("夹爪/电缸名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetGripperNames", WindowTitle = "选择夹爪/电缸")]
        public List<string> GripperListName { get; set; } = new List<string>();

        [XmlIgnore]
        public List<ServoGripperBase> ServoGrippers { get; set; }

        [XmlIgnore]
        public ServoGripperCardBase ServoGripperCardCard { get; set; }

        public ObservableCollection<GripperModule> GripperModules { get; set; } = new ObservableCollection<GripperModule>();

        [Browsable(true)]
        [DisplayName("夹爪附加位置数量")]
        public int GripperExPosNumb { get; set; } = 0;
        public GripperModule CurrentGripperModule { get; set; }
        public override bool Create()
        {
            if (this.GripperListName != null && this.GripperListName.Count > 0 && (!string.IsNullOrEmpty(ServoGripperCardName)))
            {
                this.GripperModules.Clear();
                this.Modules.Clear();
                foreach (var item in this.GripperListName)
                {
                    GripperModule gripperModule = new GripperModule();
                    gripperModule.Name = item + "module";
                    gripperModule.DisplayName = item + "模块";
                    gripperModule.GripperName = item;
                    gripperModule.ServoGripperCardName = ServoGripperCardName;
                    gripperModule.ExPosNumb = GripperExPosNumb;
                    gripperModule.Create();
                    this.GripperModules.Add(gripperModule);
                    this.Modules.Add(gripperModule);
                }
            }

            return base.Create();
        }
        public override bool IniHardware()
        {
            foreach (var item in this.GripperModules)
            {
                item.Parent = this.Parent;
                item.IniHardware();
                Modules.Add(item);
            }


            return true;
        }
        public override bool Initialize()
        {
            foreach (var item in this.GripperModules)
            {
                item.Initialize();
            }

            return base.Initialize();
        }

        public bool GoHome(int index)
        {
            bool rtn = this.GripperModules[index].GoHome();
            return rtn;
        }

        private bool GetIndexOk(int index)
        {
            bool rtn = index >= 0 && index < this.GripperModules.Count;
            this.AddInfo(rtn, $"判断夹爪索引是否超限，Index={index + 1},夹爪数量为{this.GripperModules.Count}");
            return rtn;
        }

        public bool StretchGripper(bool isCheckMotionDone = true)
        {
            if (this.CurrentGripperModule != null)
            {
               return this.CurrentGripperModule.MoveToStretchPos(isCheckMotionDone);
            }     

            return false;
        }

        public bool RetractPosGripper( bool isCheckMotionDone = true)
        {
            if (this.CurrentGripperModule != null)
            {
                return this.CurrentGripperModule.MoveToRetractPos(isCheckMotionDone);
            }

            return false;
        }
        public bool StretchGripper(int index, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].MoveToStretchPos(isCheckMotionDone);
            }

            return rtn;
        }
        public bool GripperMove(int index, MoveParam moveParam, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].MoveToPos(moveParam);
            }

            return rtn;
        }

        public bool GripperRelMove(int index, double dis, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].MoveToRelPos(dis, isCheckMotionDone);
            }

            return rtn;
        }

        public bool StretchGripper(int index, MoveParam moveParam, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].MoveToStretchPos(isCheckMotionDone);
            }

            return rtn;
        }

        public bool RetractGripper(int index, bool isCheckMotionDone = true)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].MoveToRetractPos(isCheckMotionDone);
            }

            return rtn;
        }

        public bool CheckGripperMotionDone(int index)
        {
            bool rtn = false;
            if (this.GetIndexOk(index))
            {
                rtn = this.GripperModules[index].CheckMotionDone();
            }

            return rtn;
        }

        public bool StretchAllGripper(bool isCheckMotionDone = true)
        {
            this.AddInfo("夹爪列表全部伸出开始...");
            bool rtn = true;
            foreach (var item in GripperModules)
            {
                rtn &= item.MoveToStretchPos(false);
            }

            if (isCheckMotionDone)
            {
                if(rtn) rtn &= this.CheckAllGripperMotionDone();
            }
            this.AddInfo(rtn,"夹爪列表全部伸出结束！");
            return rtn;
        }

        public bool RestractAllGripper(bool isCheckMotionDone = true)
        {
            this.AddInfo("夹爪列表全部缩回开始...");
            bool rtn = true;
            foreach (var item in GripperModules)
            {
                rtn &= item.MoveToRetractPos(false);
            }

            if (isCheckMotionDone)
            {
                if (rtn) rtn &= this.CheckAllGripperMotionDone();
            }

            this.AddInfo(rtn, "夹爪列表全部缩回结束！");
            return rtn;
        }

        public bool CheckAllGripperMotionDone()
        {
            bool rtn = true;
            this.AddInfo("夹爪列表全部检查到位开始...");
            foreach (var item in GripperModules)
            {
                rtn &= item.CheckMotionDone();
            }

            this.AddInfo(rtn, "夹爪列表全部检查到位结束！");
            return rtn;
        }
    }
}
