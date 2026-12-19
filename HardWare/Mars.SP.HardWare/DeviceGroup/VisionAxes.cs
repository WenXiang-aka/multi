/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  VisionAxes
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/7 10:24:12
 * 更新时间 :  2025/7/7 10:24:12
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.HardWare
{
    public class VisionAxes
    {
        public VisionAxes() { }
        public IAxis AxisX { get; set; }

        public IAxis AxisY{ get; set; }

        public IAxis AxisZ { get; set; }

        public IAxis AxisR { get; set; }

        public CameraBase Camera { get; set; }
    }
}