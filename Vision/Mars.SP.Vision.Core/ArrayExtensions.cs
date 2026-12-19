using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    // 方法6: 扩展方法
    public static class ArrayExtensions
    {
        // 扩展方法1: 返回新数组
        public static T[] Add<T>(this T[] sourceArray, T[] arrayToAdd)
        {
            T[] result = new T[sourceArray.Length + arrayToAdd.Length];
            Array.Copy(sourceArray, 0, result, 0, sourceArray.Length);
            Array.Copy(arrayToAdd, 0, result, sourceArray.Length, arrayToAdd.Length);
            return result;
        }

        // 扩展方法2: 返回IEnumerable<T>（延迟执行）
        public static IEnumerable<T> ConcatWith<T>(this T[] sourceArray, T[] arrayToAdd)
        {
            foreach (var item in sourceArray) yield return item;
            foreach (var item in arrayToAdd) yield return item;
        }
    }

}
