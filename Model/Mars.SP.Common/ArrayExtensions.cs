using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public  static class ArrayExtensions
    {
        // 行优先转换
        public static T[,] To2DArray<T>(this T[] source, int rows, int cols)
        {
            ValidateDimensions(source, rows, cols);

            T[,] result = new T[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = source[i * cols + j];
                }
            }

            return result;
        }

        // 列优先转换
        public static T[,] To2DArrayColumnMajor<T>(this T[] source, int rows, int cols)
        {
            ValidateDimensions(source, rows, cols);

            T[,] result = new T[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = source[j * rows + i];
                }
            }

            return result;
        }

        // 自动计算行数（根据列数）
        public static T[,] To2DArray<T>(this T[] source, int cols)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (cols <= 0) throw new ArgumentException("列数必须大于0");
            if (source.Length % cols != 0)
                throw new ArgumentException($"数组长度({source.Length})必须能被列数({cols})整除");

            int rows = source.Length / cols;
            return source.To2DArray(rows, cols);
        }

        // 自动计算列数（根据行数）
        public static T[,] To2DArrayAutoCols<T>(this T[] source, int rows)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (rows <= 0) throw new ArgumentException("行数必须大于0");
            if (source.Length % rows != 0)
                throw new ArgumentException($"数组长度({source.Length})必须能被行数({rows})整除");

            int cols = source.Length / rows;
            return source.To2DArray(rows, cols);
        }

        private static void ValidateDimensions<T>(T[] source, int rows, int cols)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (rows <= 0 || cols <= 0) throw new ArgumentException("行数和列数必须大于0");
            if (source.Length != rows * cols)
                throw new ArgumentException($"数组长度({source.Length})不等于rows*cols({rows}*{cols})");
        }
    }
}
