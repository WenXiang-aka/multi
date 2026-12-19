using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public static class DataTypeDetermineHelper
    {
        public static bool CheckCollectionType(Type type)
        {
            // 1. 判断是否是数组
            if (type.IsArray)
            {
                Console.WriteLine("类型是数组");
                return true;
            }

            // 2. 判断是否实现了 IEnumerable 接口
            if (type.GetInterface("IEnumerable") != null)
            {
                Console.WriteLine("类型实现了 IEnumerable 接口");

                // 进一步判断具体类型
                if (type.IsGenericType)
                {
                    Type genericDefinition = type.GetGenericTypeDefinition();
                    if (genericDefinition == typeof(List<>))
                        Console.WriteLine("具体类型: List<T>");
                    else if (genericDefinition == typeof(HashSet<>))
                        Console.WriteLine("具体类型: HashSet<T>");
                }

                // 检查是否实现 ICollection 接口
                if (type.GetInterface("ICollection") != null)
                    Console.WriteLine("类型实现了 ICollection 接口");

                return true;
            }

            return false;
        }
        public static bool CheckCollectionType(object obj)
        {
            if (obj == null) return false;

            Type type = obj.GetType();

            return CheckCollectionType(type);
        }

        public static bool IsNonGenericList(Type type)
        {
            // 检查是否实现 IList 接口（非泛型）
            return typeof(System.Collections.IList).IsAssignableFrom(type);
        }

        public static bool IsGenericList(Type type)
        {
            // 检查是否为泛型类型并获取泛型类型定义
            if (type.IsGenericType)
            {
                // 获取泛型类型定义（如 List<>）
                Type genericType = type.GetGenericTypeDefinition();

                // 检查是否是 List<T>
                if (genericType == typeof(List<>))
                    return true;

                // 检查是否实现了 IList<T> 接口
                foreach (var interfaceType in type.GetInterfaces())
                {
                    if (interfaceType.IsGenericType &&
                        interfaceType.GetGenericTypeDefinition() == typeof(IList<>))
                        return true;
                }
            }
            return false;
        }

        public static bool IsNumericType(Type type)
        {
            if (type == null) return false;

            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Single:
                    return true;
                default:
                    return false;
            }
        }
    }
}
