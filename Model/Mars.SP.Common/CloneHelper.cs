/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  CloneHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/20 18:47:14
 * 更新时间 :  2025/8/20 18:47:14
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Common
{
    public class CloneHelper
    {
        public static T DeepCopyXML<T>(T obj)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                serializer.Serialize(ms, obj);
                ms.Position = 0;
                return (T)serializer.Deserialize(ms);
            }
        }

        public static TOut MapProperties<TSource, TOut>(TSource source, Attribute arr) where TOut : new()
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