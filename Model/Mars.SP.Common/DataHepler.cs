/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  DataHepler
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/21 9:46:49
 * 更新时间 :  2025/6/21 9:46:49
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public class DataHepler
    {
        //bits[i] = (value & (1 << i)) != 0; // 小端序（索引0对应最低位）
        public static bool[] ShortToBoolArray(short value)
        {
            bool[] bits = new bool[16];
            for (int i = 0; i < 16; i++)
            {
                // 从高位（第15位）向低位（第0位）提取
                bits[15 - i] = (value & (1 << i)) != 0;
            }
            return bits;
        }

        public static short BoolArrayToShort(bool[] bits)
        {
            if (bits.Length != 16)
                throw new ArgumentException("数组长度必须为16");

            short result = 0;
            for (int i = 0; i < 16; i++)
            {
                if (bits[15 - i]) // 高位在前
                    result |= (short)(1 << i);
            }
            return result;
        }
    }
}