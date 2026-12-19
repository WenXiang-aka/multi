/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  CalibHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/9 10:23:28
 * 更新时间 :  2025/7/9 10:23:28
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public static class CalibHelper
    {
        public static List<PointF> GenCalibPosList(double xcenterPos, double ycenterpos, double xInterval, double yInterval, bool isReverse = false)
        {
            List<PointF> posList = new List<PointF>();
            int m = 3, n = 3;
            // 计算标定点数量9
            for (int i = 0; i < m; i++)
            {
                // 计算每个标定点的坐标
                float x = (float)(xcenterPos + ((m - 1) / 2 - i) * xInterval);
                for (int j = 0; j < n; j++)
                {

                    float y = (float)(ycenterpos + ((n - 1) / 2 - j) * yInterval);
                    posList.Add(new PointF(x, y));
                }
            }

            if (isReverse) posList.Reverse();
            return posList;
        }

    }
}