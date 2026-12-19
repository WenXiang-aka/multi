using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public class AlgorithmGetProductPose : AlgorithmGetProductPoseParam
    {
        public override string TypeName => "模板+产品双角定位";

        public FindLineParameter FindLineParam { get; set; } = new FindLineParameter();

        [XmlIgnore]
        public ObservableCollection<ProductPoseResult> Results { get; set; } = new ObservableCollection<ProductPoseResult>();

        private class ModelMatch
        {
            public int ProductIndex { get; set; }
            public string PartName { get; set; }
            public double Row { get; set; }
            public double Column { get; set; }
            public double Angle { get; set; }
            public HTuple HomMat { get; set; }
            public HObject Contours { get; set; }
        }

        public override void SetHalconAlgorParam()
        {
            MHalcon.FindModelParam = FindModelParam;
            MHalcon.FindLineParam = FindLineParam;
            MHalcon.IsOnlyUseModel = IsOnlyModel.Value;
        }

        public override void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        {
            centerX = centerY = phi = 0;

            List<ProductPoseResult> resultList = GetProductPoseResults(window, image);

            Results.Clear();
            foreach (ProductPoseResult result in resultList) Results.Add(result);

            foreach (ProductPoseResult result in resultList)
            {
                if (!result.IsOK) continue;

                centerX = (result.TopX + result.BottomX) / 2.0;
                centerY = (result.TopY + result.BottomY) / 2.0;
                phi = result.Angle * Math.PI / 180.0;
                break;
            }
        }

        public List<ProductPoseResult> GetProductPoseResults(HTuple window, HObject image)
        {
            List<ProductPoseResult> results = new List<ProductPoseResult>();
            List<PointF> displayTops = new List<PointF>();
            List<PointF> displayBottoms = new List<PointF>();

            if (image == null || IsDrawInspectRect.Value || IsDrawLineRoi.Value) return results;

            SetHalconAlgorParam();

            HOperatorSet.SetDraw(window, "margin");
            HOperatorSet.SetLineWidth(window, 2);
            HOperatorSet.DispObj(image, window);

            List<ModelMatch> matches = FindModels(window, image);

            if (IsOnlyModel.Value)
            {
                HOperatorSet.DispObj(image, window);

                foreach (ModelMatch match in matches)
                {
                    HOperatorSet.SetColor(window, "yellow");
                    HOperatorSet.DispObj(match.Contours, window);
                    HOperatorSet.DispCross(window, match.Row, match.Column, 40, match.Angle);
                }

                int expectedCount = ProductNum.Value * 2;
                MHalcon.disp_message(window, $"局部模板找到:{matches.Count}/{expectedCount}", "window", 50, 50, matches.Count == expectedCount ? "green" : "red", "false");
                DisposeMatches(matches);
                return results;
            }

            for (int i = 0; i < ProductNum.Value; i++)
            {
                ProductPoseResult result = new ProductPoseResult() { ProductIndex = i + 1 };

                string productPath = Path.Combine(AlgorParamPath, "Product" + (i + 1));
                string topPath = Path.Combine(productPath, "Top");
                string bottomPath = Path.Combine(productPath, "Bottom");

                if (!File.Exists(Path.Combine(topPath, "HomMat")) || !File.Exists(Path.Combine(topPath, "Line1.tup")) || !File.Exists(Path.Combine(topPath, "Line2.tup")) || !File.Exists(Path.Combine(bottomPath, "HomMat")) || !File.Exists(Path.Combine(bottomPath, "Line1.tup")) || !File.Exists(Path.Combine(bottomPath, "Line2.tup")))
                {
                    results.Add(result);
                    continue;
                }

                ModelMatch topMatch = matches.Find(m => m.ProductIndex == i + 1 && m.PartName == "Top");
                ModelMatch bottomMatch = matches.Find(m => m.ProductIndex == i + 1 && m.PartName == "Bottom");

                PointF top = PointF.Empty;
                PointF bottom = PointF.Empty;

                bool topOK = topMatch != null && MHalcon.GetCornerByTwoLines(window, image, topPath, "Line1", "Line2", topMatch.HomMat, false, CornerAngleTolerance.Value, out top);
                bool bottomOK = bottomMatch != null && MHalcon.GetCornerByTwoLines(window, image, bottomPath, "Line1", "Line2", bottomMatch.HomMat, false, CornerAngleTolerance.Value, out bottom);

                if (topOK) displayTops.Add(top);
                if (bottomOK) displayBottoms.Add(bottom);

                if (topOK && bottomOK)
                {
                    top = ConvertPoint(top);
                    bottom = ConvertPoint(bottom);

                    result.TopX = top.X;
                    result.TopY = top.Y;
                    result.BottomX = bottom.X;
                    result.BottomY = bottom.Y;
                    result.Angle = MHalcon.GetProductAngle(top, bottom);
                    result.IsOK = true;
                }

                results.Add(result);
            }
            HOperatorSet.DispObj(image, window);

            for (int i = 0; i < displayTops.Count; i++)
            {
                HOperatorSet.SetColor(window, "green");
                HOperatorSet.DispCross(window, displayTops[i].Y, displayTops[i].X, 30, 0);
            }

            for (int i = 0; i < displayBottoms.Count; i++)
            {
                HOperatorSet.SetColor(window, "cyan");
                HOperatorSet.DispCross(window, displayBottoms[i].Y, displayBottoms[i].X, 30, 0);
            }

            foreach (ModelMatch match in matches)
            {
                HOperatorSet.SetColor(window, "yellow");
                HOperatorSet.DispObj(match.Contours, window);
                HOperatorSet.DispCross(window, match.Row, match.Column, 40, match.Angle);
            }

            DisposeMatches(matches);

            int okCount = results.FindAll(result => result.IsOK).Count;
            List<int> ngProducts = new List<int>();
            foreach (ProductPoseResult result in results) if (!result.IsOK) ngProducts.Add(result.ProductIndex);

            string ngText = ngProducts.Count > 0 ? "  NG:P" + string.Join(",P", ngProducts) : "";
            MHalcon.disp_message(window, $"定位成功:{okCount}/{ProductNum.Value}{ngText}", "window", 50, 50, okCount == ProductNum.Value ? "green" : "red", "false");

            return results;
        }

        private List<ModelMatch> FindModels(HTuple window, HObject image)
        {
            List<ModelMatch> matches = new List<ModelMatch>();

            double angleStart = FindModelParam.mAngleStart.Value * Math.PI / 180.0;
            double angleExtent = FindModelParam.mAngleExtent.Value * Math.PI / 180.0;

            for (int i = 0; i < ProductNum.Value; i++)
            {
                string productPath = Path.Combine(AlgorParamPath, "Product" + (i + 1));

                foreach (string partName in new[] { "Top", "Bottom" })
                {
                    string partPath = Path.Combine(productPath, partName);
                    string modelFile = Path.Combine(partPath, "SH.shm");
                    string searchFile = Path.Combine(partPath, "SearchRect.tup");

                    if (!File.Exists(modelFile) || !File.Exists(searchFile)) continue;

                    HTuple modelID = new HTuple(), rect = new HTuple(), rows = new HTuple(), columns = new HTuple(), angles = new HTuple(), homMat = new HTuple(), outErr = new HTuple();
                    HObject searchRoi = null, transformedContours = null;

                    try
                    {
                        HOperatorSet.ReadShapeModel(modelFile, out modelID);
                        HOperatorSet.ReadTuple(searchFile, out rect);

                        if (rect.Length < 4) continue;

                        HOperatorSet.GenRectangle1(out searchRoi, rect[0], rect[1], rect[2], rect[3]);

                        MHalcon.Find_Shape_Model(image, searchRoi, out transformedContours, window, modelID, 2000, angleStart, angleExtent, FindModelParam.mMinScore.Value, 1, FindModelParam.mMaxOverlap.Value, FindModelParam.mGreediness.Value, out rows, out columns, out angles, out homMat, out outErr);

                        if (outErr.Length > 0 && outErr.I == 0 && rows.Length > 0 && columns.Length > 0 && angles.Length > 0 && homMat.Length > 0)
                        {
                            matches.Add(new ModelMatch() { ProductIndex = i + 1, PartName = partName, Row = rows[0].D, Column = columns[0].D, Angle = angles[0].D, HomMat = homMat, Contours = transformedContours });
                            homMat = null;
                            transformedContours = null;
                        }
                    }
                    finally
                    {
                        transformedContours?.Dispose();
                        searchRoi?.Dispose();
                        if (modelID.Length > 0) HOperatorSet.ClearShapeModel(modelID);
                        modelID.Dispose();
                        rect.Dispose();
                        rows.Dispose();
                        columns.Dispose();
                        angles.Dispose();
                        homMat?.Dispose();
                        outErr.Dispose();
                    }
                }
            }

            return matches;
        }

        private void DisposeMatches(List<ModelMatch> matches)
        {
            foreach (ModelMatch match in matches)
            {
                match.HomMat?.Dispose();
                match.Contours?.Dispose();
            }
        }

        private PointF ConvertPoint(PointF point)
        {
            if (!IsConverter.Value) return point;

            InsPoint currentTpPos = new InsPoint(CurrentTpPos.X, CurrentTpPos.Y);
            InsPoint result = SelfConverterHalcon.ImgToRuler(currentTpPos, point);

            return new PointF((float)result.x, (float)result.y);
        }
    }
}