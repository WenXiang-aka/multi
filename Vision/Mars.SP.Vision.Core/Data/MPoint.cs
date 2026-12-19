/************************************************************************
 * 项目名称 :  Mars.SP.Core
 * 项目描述 :     
 * 类 名 称 :  MPoint
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 15:00:44
 * 更新时间 :  2025/7/1 15:00:44
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Vision.Core;
using MathNet.Numerics.LinearAlgebra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Core
{
    public struct InsPoint
    {
        public float x;

        public float y;

        public float z;

        public InsPoint(float _x = 0f, float _y = 0f, float _z = 0f)
        {
            x = _x;
            y = _y;
            z = _z;
        }

        public InsPoint(double _x = 0.0, double _y = 0.0, double _z = 0.0)
        {
            x = (float)_x;
            y = (float)_y;
            z = (float)_z;
        }

        public bool IsNaN()
        {
            if (!float.IsNaN(x) && !float.IsNaN(y))
            {
                return float.IsNaN(z);
            }

            return true;
        }

        public override string ToString()
        {
            return $"{x:F1},{y:F3},{z:F3}";
        }

        public static InsPoint Zero()
        {
            return new InsPoint(0f, 0f, 0f);
        }

        public static InsPoint NaN()
        {
            return new InsPoint(float.NaN, float.NaN, float.NaN);
        }

        public static InsPoint Middle(InsPoint p1, InsPoint p2)
        {
            float num = (p1.x + p2.x) / 2f;
            float num2 = (p1.y + p2.y) / 2f;
            float num3 = (p1.z + p2.z) / 2f;
            return new InsPoint(num, num2, num3);
        }

        public static double Distance(InsPoint p1, InsPoint p2)
        {
            float num = p1.x - p2.x;
            float num2 = p1.y - p2.y;
            float num3 = p1.z - p2.z;
            return Math.Sqrt(num * num + num2 * num2 + num3 * num3);
        }

        public static InsPoint operator -(InsPoint p1)
        {
            return new InsPoint(0f - p1.x, 0f - p1.y, 0f - p1.z);
        }

        public static InsPoint operator +(InsPoint p, InsVector v)
        {
            return new InsPoint((double)p.x + v.i, (double)p.y + v.j, (double)p.z + v.k);
        }

        public static InsPoint operator +(InsVector v, InsPoint p)
        {
            return new InsPoint((double)p.x + v.i, (double)p.y + v.j, (double)p.z + v.k);
        }

        public static InsPoint operator -(InsPoint p, InsVector v)
        {
            return new InsPoint((double)p.x - v.i, (double)p.y - v.j, (double)p.z - v.k);
        }

        public static InsPoint operator *(Matrix<double> M, InsPoint p)
        {
            double num = (double)p.x * M[0, 0] + (double)p.y * M[0, 1] + (double)p.z * M[0, 2] + M[0, 3];
            double num2 = (double)p.x * M[1, 0] + (double)p.y * M[1, 1] + (double)p.z * M[1, 2] + M[1, 3];
            double num3 = (double)p.x * M[2, 0] + (double)p.y * M[2, 1] + (double)p.z * M[2, 2] + M[2, 3];
            return new InsPoint(num, num2, num3);
        }
    }
}