using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.Calibration.Core
{
    public class CameraExCalibNotDirectlyGrabFeature : CameraExCalib
    {
        public override string TypeDisplay2Name { get; set; } = "不能拍到特征相机标定";
        public CameraExCalibNotDirectlyGrabFeature() : base()
        {
            this.AxisPosCollectionList = new AxisPosCollectionList()
            {
                PosListName = "旋转中心标定",
                AxisPosCollections = new System.Collections.ObjectModel.ObservableCollection<AxisPosCollection>() { axisPosCollection }
            };
        }
        public override (List<PointF> rulerList, List<PointF> pixList) CalibData(List<(PointF ruler, PointF pix)> values)
        {
            return base.CalibData(values);
        }

        public override List<(PointF ruler, PointF pix)> GetRatationCenterFixData(List<(PointF ruler, PointF pix)> calibDatas)
        {
            var data = ConveterPoints(calibDatas);
            CalibCamExHalcon calibCam = new CalibCamExHalcon();
            calibCam.VectorToHomMat2d(data.rulerList, data.pixList, false);
            var coordConverter = new CoordConverterHalcon();
            coordConverter.SetHomMat2D(calibCam.HomArr);

            List<PointF> calibRulerpointList = new List<PointF>();
            List<InsPoint> imgRulerPoints = new List<InsPoint>();
            CalibCamBase calib = new CalibCamBase();
            foreach (var item in AxisPosCollectionList.AxisPosCollections)
            {
                this.MoveTo(item);
                Thread.Sleep(200);
                this.GetCurretnXYRuler(out double x, out double y);
                calibRulerpointList.Add(new PointF((float)x, (float)y));
                var image = Camera.GetOneImage();

                double centerX = 0, centerY = 0, phi = 0;
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    if (image != null)
                    {
                        this.GetFeaturePoint(HWindow, image, out centerX, out centerY, out phi);
                    }
                }));

                PointF pointF = calib.GetPoint0AtCenterImage(new PointF((float)centerX,(float)centerY));
                var ruler = coordConverter.InvTransformPoint(pointF);
                imgRulerPoints.Add(ruler);
            }

            PointF firstPointRulerOffset = new PointF();

            if (calibRulerpointList.Count > 3)
            {
                List<PointF> pointFsOffset = new List<PointF>();
                PointF basePoint = calibRulerpointList[0];
                calibRulerpointList.ForEach(p => pointFsOffset.Add(new PointF(basePoint.X - p.X, basePoint.Y - p.Y)));

                List<PointF> realImgRulerPoints = new List<PointF>();

                if (imgRulerPoints.Count == pointFsOffset.Count)
                {
                    for (int i = 0; i < imgRulerPoints.Count; i++)
                    {
                        PointF offset = pointFsOffset[i];
                        realImgRulerPoints.Add(new PointF(offset.X + imgRulerPoints[i].x, offset.Y + imgRulerPoints[i].y));
                    }
                }

                PointF centerPoint = new PointF();
                if (MHalcon.FitCircle(realImgRulerPoints, out double centerX1, out double centerY1, out double radius1, out HObject ho_ContCircle))
                {
                    centerPoint = new PointF((float)centerX1, (float)centerY1);
                    firstPointRulerOffset = new PointF((float)(calibRulerpointList[0].X - centerX1), (float)(calibRulerpointList[0].Y - centerY1));
                    this.Radius = radius1;
                    this.CenterX = centerX1;
                    this.CenterY = centerY1;
                }
            }


           
            List<(PointF ruler, PointF pix)> calibDataList = new List<(PointF ruler, PointF pix)>();
            foreach (var item in calibDatas)
            {
                PointF pointFruler = new PointF(item.ruler.X + firstPointRulerOffset.X, item.ruler.Y + firstPointRulerOffset.Y);
                calibDataList.Add((pointFruler, item.pix));
            }

            return calibDataList;

            //return base.GetRatationCenterFixData(calibData);
        }
    }
}
