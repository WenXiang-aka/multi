/************************************************************************
 * 项目名称 :  Mars.SP.Core
 * 项目描述 :     
 * 类 名 称 :  DataGridColumnAttribute
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/19 17:54:37
 * 更新时间 :  2025/6/19 17:54:37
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
    [AttributeUsage(AttributeTargets.Property)]
    public class DataGridColumnAttribute : Attribute
    {
        public string Header { get; }
        public bool IsReadOnly { get; }
        public Type Type { get; }

        public DataGridColumnAttribute(string header, bool isReadOnly = false)
        {
            Header = header;
            IsReadOnly = isReadOnly;
        }

        public DataGridColumnAttribute(string header, Type type, bool isReadOnly = false)
        {
            Header = header;
            IsReadOnly = isReadOnly;
            Type = type;
        }
    }
}