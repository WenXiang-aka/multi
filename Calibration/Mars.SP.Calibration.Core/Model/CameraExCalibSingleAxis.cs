using HalconDotNet;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public class CameraExCalibSingleAxis : CameraExCalib
    {
        public override string TypeDisplay2Name { get; set; } = "单轴相机标定";
        public override void Create()
        {
            if (CameraExCalibType == ECameraExCalibType.SingleAxisCalibX)
            {
                CalibPos = new AxisPosCollection()
                {
                    AxisList = new ObservableCollection<AxisPos>()
                    {
                    new AxisPos() { AxisName = "X轴", Axis = AxisX, Pos = this.XCenterPos },
                    new AxisPos() { AxisName = "R轴", Axis = AxisR, Pos = this.RCenterPos }
                    },
                    PosName = "中心坐标"
                };
            }
            else if (CameraExCalibType == ECameraExCalibType.SingleAxisCalibY)
            {
                CalibPos = new AxisPosCollection()
                {
                    AxisList = new ObservableCollection<AxisPos>()
                    {
                    new AxisPos() { AxisName = "Y轴", Axis = AxisY, Pos = this.YCenterPos },
                    new AxisPos() { AxisName = "R轴", Axis = AxisR, Pos = this.RCenterPos }
                    },
                    PosName = "中心坐标"
                };
            }
        }

        public override bool MoveToCenter()
        {
            bool rtn = false;
            if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibX)
            {
                rtn = MoveTo(this.AxisX, this.XCenterPos);
            }
            else if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibY)
            {
                rtn = MoveTo(this.AxisY, this.YCenterPos);
            }

            return rtn;
        }

        public override List<PointF> GenCalibPosList()
        {
            List<PointF> calibPosList = new List<PointF>();
            if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibX)
            {
                calibPosList = new List<PointF>()
                {
                    new PointF((float)(XCenterPos - XInterval.Value), 0),
                    new PointF((float)(XCenterPos), 0),
                    new PointF((float)(XCenterPos + XInterval.Value), 0)
                };
            }
            else if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibY)
            {
                calibPosList = new List<PointF>()
                {
                    new PointF(0, (float)(YCenterPos - YInterval.Value)),
                    new PointF(0, (float)(YCenterPos)),
                    new PointF(0, (float)(YCenterPos + YInterval.Value))
                };
            }

            return calibPosList;
        }

        public override (List<PointF> rulerList, List<PointF> pixList) CalibData(List<(PointF ruler, PointF pix)> values)
        {
            List<PointF> rulerList = new List<PointF>();
            List<PointF> pixList = new List<PointF>();
            if (this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibX || this.CameraExCalibType == ECameraExCalibType.SingleAxisCalibY)
            {
                foreach (var item in values)
                {
                    rulerList.Add(new PointF(item.ruler.X, item.ruler.Y));
                    pixList.Add(new PointF(item.pix.X, item.pix.Y));
                }

                if (values.Count == 3)
                {
                    var centerRulerPoint = values[1].ruler;
                    var centerPixPoint = values[1].pix;
                    double phi = this.IsInvertOtherAxisDir ? -90 : 90; // 单轴标定时，是否反转其他轴方向
                    HOperatorSet.TupleRad(phi, out HTuple rad);
                    for (int i = 0; i < values.Count; i++)
                    {
                        var rotateRulerPoint = MHalcon.GetRotatePointByOnePoint(centerRulerPoint, values[i].ruler, -rad);
                        var rotatePixPoint = MHalcon.GetRotatePointByOnePoint(centerPixPoint, values[i].pix, rad);

                        rulerList.Add(new PointF(rotateRulerPoint.X + centerRulerPoint.X, rotateRulerPoint.Y + centerRulerPoint.Y));
                        pixList.Add(new PointF(rotatePixPoint.X + centerPixPoint.X, rotatePixPoint.Y + centerPixPoint.Y));
                    }
                    rad.Dispose();
                }
            }

            return (rulerList, pixList);
        }
    }
}

