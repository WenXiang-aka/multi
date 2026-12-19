/************************************************************************
 * 项目名称 :  Mars.SP.MControl
 * 项目描述 :     
 * 类 名 称 :  FileHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/20 20:11:02
 * 更新时间 :  2025/6/20 20:11:02
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl
{
    public class FileHelper
    {
        public static string ShowWindowAndFileName()
        {
            string rtn = string.Empty;
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "文本文件|*.txt|所有文件|*.*";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            openFileDialog.Title = "打开文本文件";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == true)
            {
                rtn = openFileDialog.FileName;
            }

            return rtn;
        }
    }

}