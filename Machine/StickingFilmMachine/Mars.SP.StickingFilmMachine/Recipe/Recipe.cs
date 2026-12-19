/************************************************************************
 * 项目名称 :  Mars.SP.StickingFilmMachine
 * 项目描述 :     
 * 类 名 称 :  Recipe
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/11 14:17:54
 * 更新时间 :  2025/10/11 14:17:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.StickingFilmMachine
{
    public class Recipe : NotifyPropertyChanged
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
    }
}