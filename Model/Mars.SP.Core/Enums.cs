/************************************************************************
 * 项目名称 :  Mars.SP.Core
 * 项目描述 :     
 * 类 名 称 :  Enums
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/17 8:50:41
 * 更新时间 :  2025/7/17 8:50:41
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
    public enum StateType
    {
        Normal,
        Idle,
        Running,
        Completed,
        Success,

        Paused,
        Stoped,

        Timeout,
        Fail,
        Warning,
        Error,
        Initialized,
    }

    public enum RunType
    {
        Auto,
        Step,
        HalfAuto,
    }
}