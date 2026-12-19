/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  TrayModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/21 15:39:35
 * 更新时间 :  2025/7/21 15:39:35
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class TrayModule : HardwareModuleBase
    {
        public Tray Tray { get; set; } = new Tray();

        public TrayModule()
        {
            //this.DemoUIBase = new ModuleBaseDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new TrayModuleDemoView(this);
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
            this.Tray.GetAllProducts();
            this.GetTrays();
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

        [XmlIgnore]
        public ObservableCollection<Tray> TrayCollection { get; set; } = new ObservableCollection<Tray>();

        public ObservableCollection<Tray> GetTrays()
        {
            TrayCollection.Clear();
            List<Tray> trays = new List<Tray>();
            TrayCollection.Add(this.Tray);
            this.Tray.Name= "第1层";
            Tray tray = this.Tray.Child;
            if (tray != null)
                tray.Parent = this.Tray;
            int index = 2;
            while (tray != null)
            {
                tray.Name = $"第{index}层";
                TrayCollection.Add(tray);
                if (tray.Child != null)
                    tray.Child.Parent = tray;
                tray = tray.Child;
                index++;
            }

            return TrayCollection;
        }
    }
}