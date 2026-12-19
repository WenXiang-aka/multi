using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public static class IOHelper
    {
        public static bool ReadCSV(string filePathName, char[] splitChars, ref List<string[]> list)
        {
            bool rtn = false;
            try
            {
                using (StreamReader streamReader = new StreamReader(filePathName, Encoding.UTF8))
                {
                    string text = string.Empty;
                    text = streamReader.ReadLine();
                    while (!string.IsNullOrEmpty(text))
                    {
                        text = streamReader.ReadLine();
                        bool flag = text != null && text.Length > 0;
                        if (flag)
                        {
                            list.Add(text.Split(splitChars));
                        }
                    }
                }

                rtn = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return rtn;
        }


        /// <summary>
        /// 递归复制文件夹及其所有内容
        /// </summary>
        /// <param name="sourceDirPath">源文件夹路径</param>
        /// <param name="destDirPath">目标文件夹路径</param>
        public static void CopyDirectory(string sourceDirPath, string destDirPath)
        {
            // 1. 检查源目录是否存在
            if (!Directory.Exists(sourceDirPath))
            {
                throw new DirectoryNotFoundException($"源文件夹不存在: {sourceDirPath}");
            }

            // 2. 创建目标目录（如果不存在）
            if (!Directory.Exists(destDirPath))
            {
                Directory.CreateDirectory(destDirPath);
            }

            // 3. 获取源目录信息
            DirectoryInfo sourceDir = new DirectoryInfo(sourceDirPath);

            // 4. 复制所有文件
            foreach (FileInfo file in sourceDir.GetFiles())
            {
                string destFilePath = Path.Combine(destDirPath, file.Name);
                file.CopyTo(destFilePath, true); // true 表示覆盖已存在的文件
            }

            // 5. 递归复制所有子目录
            foreach (DirectoryInfo subDir in sourceDir.GetDirectories())
            {
                string destSubDirPath = Path.Combine(destDirPath, subDir.Name);
                CopyDirectory(subDir.FullName, destSubDirPath); // 递归调用
            }
        }
        public static void Save2DArrayToCsvParallel<T>(T[,] array, string filePath, string delimiter = ",")
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            // 并行处理行，提高性能
            string[] lines = new string[rows];

            Parallel.For(0, rows, i =>
            {
                string[] rowValues = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    string value = array[i, j]?.ToString() ?? "";
                    rowValues[j] = EscapeCsvField(value, delimiter);
                }
                lines[i] = string.Join(delimiter, rowValues);
            });

            // 一次性写入文件
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        private static string EscapeCsvField(string value, string delimiter)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            if (value.Contains(delimiter) || value.Contains("\"") || value.Contains("\r") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        // 一维数组保存为CSV
        public static void SaveToCsv<T>(this T[] array, string filePath, bool append = false)
        {
            using (StreamWriter writer = new StreamWriter(filePath, append, Encoding.UTF8))
            {
                foreach (var item in array)
                {
                    writer.WriteLine(item);
                }
            }
        }

        // 二维数组保存为CSV
        public static void SaveToCsv<T>(this T[,] array, string filePath, bool append, string delimiter = ",", bool includeHeader = false)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            using (StreamWriter writer = new StreamWriter(filePath, append, Encoding.UTF8))
            {
                // 写入表头（可选）
                if (includeHeader)
                {
                    string[] headers = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        headers[j] = $"Column{j + 1}";
                    }
                    writer.WriteLine(string.Join(delimiter, headers));
                }

                // 写入数据
                for (int i = 0; i < rows; i++)
                {
                    string[] row = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        row[j] = EscapeCsvValue(array[i, j]);
                    }
                    writer.WriteLine(string.Join(delimiter, row));
                }
            }
        }

        public static void SaveToCsv(this float[,] array, string filePath, bool append, string delimiter = ",", bool includeHeader = false)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            using (StreamWriter writer = new StreamWriter(filePath, append, Encoding.UTF8))
            {
                // 写入表头（可选）
                if (includeHeader)
                {
                    string[] headers = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        headers[j] = $"Column{j + 1}";
                    }
                    writer.WriteLine(string.Join(delimiter, headers));
                }

                // 写入数据
                for (int i = 0; i < rows; i++)
                {
                    string[] row = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        row[j] = EscapeCsvValue(array[i, j]);
                    }
                    writer.WriteLine(string.Join(delimiter, row));
                }
            }
        }
        // 交错数组保存为CSV
        public static void SaveToCsv<T>(this T[][] jaggedArray, string filePath, string delimiter = ",")
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var row in jaggedArray)
                {
                    string[] escapedRow = row.Select(item => EscapeCsvValue(item)).ToArray();
                    writer.WriteLine(string.Join(delimiter, escapedRow));
                }
            }
        }

        private static string EscapeCsvValue<T>(T value)
        {
            if (value == null)
                return "";

            string str = value.ToString();

            // 处理特殊字符
            if (str.Contains(",") || str.Contains("\"") || str.Contains("\r") || str.Contains("\n"))
            {
                str = str.Replace("\"", "\"\"");
                return $"\"{str}\"";
            }

            return str;
        }

        private static string EscapeCsvValue(float value)
        {
            if (value == null)
                return "";

            string str = value.ToString("F4");

            // 处理特殊字符
            if (str.Contains(",") || str.Contains("\"") || str.Contains("\r") || str.Contains("\n"))
            {
                str = str.Replace("\"", "\"\"");
                return $"\"{str}\"";
            }

            return str;
        }
    }
}