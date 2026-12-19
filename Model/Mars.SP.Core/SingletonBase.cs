/************************************************************************
 * 项目名称 :  Mars.SP.Core
 * 项目描述 :     
 * 类 名 称 :  SingletonBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/15 10:44:02
 * 更新时间 :  2025/10/15 10:44:02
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
    public class SingletonBase
    {
        private SingletonBase() { }

        private static readonly Lazy<SingletonBase> lazy = new Lazy<SingletonBase>(() => new SingletonBase());
        public static SingletonBase Instance { get { return lazy.Value; } }
    }
}