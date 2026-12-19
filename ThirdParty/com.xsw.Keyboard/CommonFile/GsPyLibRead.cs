using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace com.xsw.Keyboard
{
    /**
     * 说明：拼音输入法字库读取方法
     * 日期：2015-10-27
     * **/
    public class GsPyLibRead
    {
        string g_fileName = "";//文件名称
        Dictionary<string, string> g_contentDic = new Dictionary<string, string>();

        public GsPyLibRead(string _fileName)
        {
            g_fileName = _fileName;
            ThreadPool.QueueUserWorkItem(ReadPy, null);//用线程池加载词库的内容
        }

        public GsPyLibRead()
        {
            ThreadPool.QueueUserWorkItem(ReadPy1, null);//用线程池加载词库的内容
        }
        /// <summary>
        /// 把字库的所有内容读到内存中
        /// </summary>
        private void ReadPy(object _obj)
        {
            #region 
            string content = "";
            string key = "";
            string value = "";
            int firstEmpty = 0;
            try
            {
                StreamReader read = new StreamReader(g_fileName, Encoding.Default);
                string word = "";

                while (!read.EndOfStream)
                {
                    word = read.ReadLine();
                    content = word.Replace("-", "");
                    firstEmpty = content.IndexOf(" ");
                    if (firstEmpty > 0 && firstEmpty < content.Length)
                    {
                        key = content.Substring(0, firstEmpty);
                        value = content.Substring(firstEmpty + 1);
                        try
                        {
                            if (g_contentDic.ContainsKey(key))
                            {
                                g_contentDic[key] = g_contentDic[key] + " " + value;
                            }
                            else
                            {
                                g_contentDic.Add(key, value);
                            }
                        }
                        catch (Exception ex)
                        {
                            string mess = ex.Message;
                            Debug.WriteLine("输入法读取词库报错：" + mess + word + ":" + value);
                        }
                    }
                }
                read.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("输入法读取词库报错：" + ex.Message);
            } 
            #endregion
        }

        private void ReadPy1(object _obj)
        {
            g_contentDic = new Dictionary<string, string>();
            string content = "";
            string key = "";
            string value = "";
            int firstEmpty = 0;
            string pyLocal = global::com.xsw.Keyboard.Properties.Resources.py;
            string[] pyarray = pyLocal.Split('\n');
            foreach (string str in pyarray)
            {
                content = str.Replace("\r", "").Replace("-", "");
                firstEmpty = content.IndexOf(" ");
                if (firstEmpty > 0 && firstEmpty < content.Length)
                {
                    key = content.Substring(0, firstEmpty);
                    value = content.Substring(firstEmpty + 1);
                    try
                    {
                        if (g_contentDic.ContainsKey(key))
                        {
                            g_contentDic[key] = g_contentDic[key] + " " + value;
                        }
                        else
                        {
                            g_contentDic.Add(key, value);
                        }
                    }
                    catch (Exception ex)
                    {
                        string mess = string.Format("输入法读取词库报错:{0} {1}:{2}", ex.Message, str, value);
                        //Debug.WriteLine(mess);
                    }
                }
            }
            firstEmpty = 1;
        }
        
        /// <summary>
        /// 在字库中查找对应的汉字
        /// </summary>
        /// <param name="_key"></param>
        /// <returns></returns>
        public string readWords(string _py)
        {
            string result = null;
            try
            {
                result = g_contentDic[_py];
            }
            catch
            {
                //Debug.WriteLine("输入法读取词库报错：" + ex.Message + _py);
            }
            return result;
        }
    }
}
