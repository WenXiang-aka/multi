/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard
 * 项目描述 :     
 * 类 名 称 :  MotionCardHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/18 15:37:53
 * 更新时间 :  2025/6/18 15:37:53
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.MotionCard
{
    public class MotionCardHelper
    {
        public static bool ReadMotionCard(string filePathName, ref List<string> lAxis, ref List<string> lDI, ref List<string> lDO, ref List<string> lAI, ref List<string> lAO)
        {
            bool rtn = false;
            List<string[]> list = new List<string[]>();
           IOHelper.ReadCSV(filePathName, new char[] { ',' }, ref list);

            lDI.Clear();
            lDO.Clear();
            lAI.Clear();
            lAO.Clear();
            lAxis.Clear();

            foreach (var item in list)
            {
                if (item[0].ToUpper().Contains("DI"))
                {
                    lDI.Add(item[1]);
                    lDI.Add(item[2]);
                }
                if (item[3].ToUpper().Contains("DO"))
                {
                    lDO.Add(item[4]);
                    lDO.Add(item[5]);
                }
                if (item[6].ToUpper().Contains("AI"))
                {
                    lAI.Add(item[7]);
                    lAI.Add(item[8]);
                }
                if (item[9].ToUpper().Contains("AO"))
                {
                    lAO.Add(item[10]);
                    lAO.Add(item[11]);
                }
                if (item[12].ToUpper().Contains("AXIS"))
                {
                    lAxis.Add(item[13]);
                    lAxis.Add(item[14]);
                }
            }
            return rtn;
        }
    }
}