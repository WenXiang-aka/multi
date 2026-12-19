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
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class TrayModule : HardwareModuleBase
    {
        public Tray Tray { get; set; } = new Tray();
        public TrayModule()
        {
            this.DemoUIBase = new ModuleBaseDemoView(this);
        }

        public override bool IniHardware()
        {
            return true;
        }

        public override bool Initialize()
        {
            this.HardWaresAndParams.Params.AddRange(Tray.Params);
            return true;
        }
        public override bool Create()
        {
            return base.Create();
        }
    }
}