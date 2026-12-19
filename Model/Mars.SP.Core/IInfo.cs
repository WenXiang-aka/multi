/************************************************************************
 * 项目名称 :  Mars.SP.Core
 * 项目描述 :     
 * 类 名 称 :  IInfo
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/18 20:09:30
 * 更新时间 :  2025/9/18 20:09:30
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Core
{
    public interface IInfo
    {
        string ID { get; set; }
        string Name { get; set; }
        string Description { get; set; }
        string DisplayName { get; set; }
      
    }

}