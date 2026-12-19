/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  CloneHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 19:27:40
 * 更新时间 :  2025/7/15 19:27:40
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class CloneHelper
    {
        public static TOut MapProperties<TSource, TOut>(TSource source, Attribute arr ) where TOut : new()
        {
            TOut target = new TOut();
            Type sourceType = typeof(TSource);
            Type targetType = typeof(TOut);

            foreach (PropertyInfo sourceProp in sourceType.GetProperties())
            {
                var prop = sourceProp.GetCustomAttribute(arr.GetType(), true);
                if (prop != null)
                {
                    PropertyInfo targetProp = targetType.GetProperty(sourceProp.Name);
                    if (targetProp != null && targetProp.PropertyType == sourceProp.PropertyType)
                    {
                        object value = sourceProp.GetValue(source);
                        targetProp.SetValue(target, value);
                    }
                }
            }
            return target;
        }

        public static void MapProperties<T>(T source, T target, Type type) 
        {
            Type sourceType = typeof(T);

            foreach (PropertyInfo sourceProp in sourceType.GetProperties())
            {
                var prop = sourceProp.GetCustomAttribute(type, true);
                if (prop != null)
                {
                    PropertyInfo targetProp = sourceType.GetProperty(sourceProp.Name);
                    if (targetProp != null && targetProp.PropertyType == sourceProp.PropertyType)
                    {
                        object value = sourceProp.GetValue(source);
                        targetProp.SetValue(target, value);
                    }
                }
            }
        }
    }
}