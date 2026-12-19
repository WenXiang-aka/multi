using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    public struct PointCloudHead
    {
        public int _height; //点云行数
        public int _width; //点云列数
        public double _resolutionX; //点云列间距
        public double _resolutionY; //点云行间距
        public double _resolutionZ; //点云行间距
    }

    public struct PlanenessData
    {
        public double Min;
        public double Max;
        public double Mean;
        public double PlanenessValue;

        public override string ToString()
        {
            return PlanenessValue.ToString();
        }
    }
}
