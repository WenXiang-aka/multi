/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  MVector
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 15:04:32
 * 更新时间 :  2025/7/1 15:04:32
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using MathNet.Numerics;
using MathNet.Numerics.LinearAlgebra.Double;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    public struct InsVector
    {
        public double i;

        public double j;

        public double k;

        public InsVector(double _i = 0.0, double _j = 0.0, double _k = 1.0)
        {
            i = _i;
            j = _j;
            k = _k;
        }

        public InsVector(InsPoint p1, InsPoint p2)
        {
            i = p2.x - p1.x;
            j = p2.y - p1.y;
            k = p2.z - p1.z;
        }

        public double Length()
        {
            return Math.Sqrt(i * i + j * j + k * k);
        }

        public double SquareLength()
        {
            return i * i + j * j + k * k;
        }

        public bool Normalize()
        {
            double num = Length();
            if (num < Precision.Precision4)
            {
                return false;
            }

            i /= num;
            j /= num;
            k /= num;
            return true;
        }

        public bool IsZero()
        {
            return Math.Sqrt(i * i + j * j + k * k) < Precision.Precision4;
        }

        public bool IsNaN()
        {
            if (!double.IsNaN(i) && !double.IsNaN(j))
            {
                return double.IsNaN(k);
            }

            return true;
        }

        public EnumXYZ MainAxis()
        {
            double num = Math.Abs(i);
            double num2 = Math.Abs(j);
            double num3 = Math.Abs(k);
            if (num >= num2 && num >= num3)
            {
                return EnumXYZ.X;
            }

            if (num2 >= num && num2 >= num3)
            {
                return EnumXYZ.Y;
            }

            return EnumXYZ.Z;
        }

        public void MainAxisCorrect()
        {
            EnumXYZ enumXYZ = MainAxis();
            bool flag = false;
            switch (enumXYZ)
            {
                case EnumXYZ.X:
                    if (i < 0.0)
                    {
                        flag = true;
                    }

                    break;
                case EnumXYZ.Y:
                    if (j < 0.0)
                    {
                        flag = true;
                    }

                    break;
                default:
                    if (k < 0.0)
                    {
                        flag = true;
                    }

                    break;
            }

            if (flag)
            {
                i = 0.0 - i;
                j = 0.0 - j;
                k = 0.0 - k;
            }
        }

        public override string ToString()
        {
            return $"{i:F1},{j:F3},{k:F3}";
        }

        public static InsVector NaN()
        {
            return new InsVector(double.NaN, double.NaN, double.NaN);
        }

        public static InsVector AxisX()
        {
            return new InsVector(1.0, 0.0, 0.0);
        }

        public static InsVector AxisY()
        {
            return new InsVector(0.0, 1.0, 0.0);
        }

        public static InsVector AxisZ()
        {
            return new InsVector(0.0, 0.0, 1.0);
        }

        public static InsVector operator *(InsVector v, double scale)
        {
            return new InsVector(v.i * scale, v.j * scale, v.k * scale);
        }

        public static InsVector operator -(InsVector v)
        {
            return new InsVector(0.0 - v.i, 0.0 - v.j, 0.0 - v.k);
        }

        public static InsVector operator +(InsVector lhs, InsVector rhs)
        {
            return new InsVector(lhs.i + rhs.i, lhs.j + rhs.j, lhs.k + rhs.k);
        }

        public static InsVector operator -(InsVector lhs, InsVector rhs)
        {
            return new InsVector(lhs.i - rhs.i, lhs.j - rhs.j, lhs.k - rhs.k);
        }

        public static InsVector operator *(DenseMatrix M, InsVector v)
        {
            double num = v.i * M[0, 0] + v.j * M[0, 1] + v.k * M[0, 2];
            double num2 = v.i * M[1, 0] + v.j * M[1, 1] + v.k * M[1, 2];
            double num3 = v.i * M[2, 0] + v.j * M[2, 1] + v.k * M[2, 2];
            return new InsVector(num, num2, num3);
        }

        public static double operator *(InsVector lhs, InsVector rhs)
        {
            return lhs.i * rhs.i + lhs.j * rhs.j + lhs.k * rhs.k;
        }

        public static InsVector operator ^(InsVector lhs, InsVector rhs)
        {
            double num = lhs.j * rhs.k - lhs.k * rhs.j;
            double num2 = lhs.k * rhs.i - lhs.i * rhs.k;
            double num3 = lhs.i * rhs.j - lhs.j * rhs.i;
            return new InsVector(num, num2, num3);
        }

        public static double AngleRad(InsVector lhs, InsVector rhs)
        {
            lhs.Normalize();
            rhs.Normalize();
            return Math.Acos(Math.Max(-1.0, Math.Min(lhs * rhs, 1.0)));
        }

        public static double AngleDeg(InsVector lhs, InsVector rhs)
        {
            return AngleRad(lhs, rhs) / Math.PI * 180.0;
        }

        public static bool IsParallel(InsVector lhs, InsVector rhs)
        {
            lhs.Normalize();
            rhs.Normalize();
            return (lhs ^ rhs).Length() < Precision.Precision6;
        }

        public static bool IsPerpend(InsVector lhs, InsVector rhs)
        {
            lhs.Normalize();
            rhs.Normalize();
            return Math.Abs(lhs * rhs) < Precision.Precision6;
        }
    }

    public enum EnumXYZ
    {
        X,
        Y,
        Z
    }
}