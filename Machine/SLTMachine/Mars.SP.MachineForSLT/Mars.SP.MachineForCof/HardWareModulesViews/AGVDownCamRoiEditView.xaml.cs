using HalconDotNet;
using Mars.SP.Vision.Halcon;
using Mars.SP.Vision.TwoDView;
using System;
using System.IO;
using System.Windows;

namespace Mars.SP.MachineForSLT
{
    public partial class AGVDownCamRoiEditView : Window
    {
        public HDrawObj Roi { get; private set; }

        public AGVDownCamRoiEditView(HImage image, HDrawObj roi, string title)
        {
            InitializeComponent();

            Roi = roi;
            Title = title;
            TipText.Text = title;
            AnglePanel.Visibility = roi is HRectangle2 ? Visibility.Visible : Visibility.Collapsed;
            DrawingView.IsOneObject = true;
            DrawingView.IsShowToolBar = false;

            DrawingView.Loaded += (s, e) =>
            {
                DrawingView.SetImg(image);

                if (roi is HRectangle1 r1) DrawingView.AddNewRectangle1(r1);

                if (roi is HRectangle2 r2)
                {
                    DrawingView.AddNewRectangle2(r2);
                    r2.GetObjParam();
                    AngleTextBox.Text = (r2.phi * 180.0 / Math.PI).ToString("F1");
                }
            };
        }

        public static bool Edit(HImage image, string paramPath, AlgorithmGetProductPose algorithm, Window owner)
        {
            Directory.CreateDirectory(paramPath);
            HOperatorSet.GetImageSize(image, out HTuple width, out HTuple height);

            try
            {
                if (algorithm.IsDrawInspectRect.Value)
                {
                    int productIndex = algorithm.DrawProductIndex.Value;
                    bool isTop = algorithm.DrawCornerIndex.Value == 1;
                    string partName = isTop ? "Top" : "Bottom";
                    string productPath = Path.Combine(paramPath, "Product" + productIndex);
                    string partPath = Path.Combine(productPath, partName);
                    string file = Path.Combine(partPath, "SearchRect.tup");

                    Directory.CreateDirectory(partPath);

                    HRectangle1 roi;

                    if (File.Exists(file))
                    {
                        HOperatorSet.ReadTuple(file, out HTuple rect);
                        roi = new HRectangle1() { row1 = rect[0].D, column1 = rect[1].D, row2 = rect[2].D, column2 = rect[3].D };
                        rect.Dispose();
                    }
                    else
                        roi = new HRectangle1() { row1 = height.D * 0.08, column1 = width.D * 0.08, row2 = height.D * 0.92, column2 = width.D * 0.92 };

                    AGVDownCamRoiEditView view = new AGVDownCamRoiEditView(image, roi, $"产品{productIndex}{(isTop ? "上端" : "下端")}模板搜索区域");
                    if (owner != null) view.Owner = owner;
                    if (view.ShowDialog() != true) return false;

                    roi.GetObjParam();

                    HTuple save = new HTuple().TupleConcat(roi.row1).TupleConcat(roi.column1).TupleConcat(roi.row2).TupleConcat(roi.column2);
                    HOperatorSet.WriteTuple(save, file);
                    save.Dispose();

                    return true;
                }

                if (algorithm.IsDrawLineRoi.Value)
                {
                    int productIndex = algorithm.DrawProductIndex.Value;
                    bool isTop = algorithm.DrawCornerIndex.Value == 1;
                    string partName = isTop ? "Top" : "Bottom";
                    string productPath = Path.Combine(paramPath, "Product" + productIndex);
                    string partPath = Path.Combine(productPath, partName);
                    string searchFile = Path.Combine(partPath, "SearchRect.tup");

                    Directory.CreateDirectory(partPath);

                    if (!File.Exists(searchFile))
                    {
                        MessageBox.Show(owner, $"请先绘制产品{productIndex}{(isTop ? "上端" : "下端")}模板搜索区域", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                    HOperatorSet.ReadTuple(searchFile, out HTuple searchRect);

                    if (searchRect.Length < 4)
                    {
                        searchRect.Dispose();
                        return false;
                    }

                    double row1 = searchRect[0].D;
                    double col1 = searchRect[1].D;
                    double row2 = searchRect[2].D;
                    double col2 = searchRect[3].D;
                    searchRect.Dispose();

                    double regionWidth = col2 - col1;
                    double regionHeight = row2 - row1;
                    double centerCol = (col1 + col2) / 2.0;
                    double centerRow = (row1 + row2) / 2.0;
                    double roiLength = Math.Max(30, Math.Max(regionWidth, regionHeight) * 0.30);
                    double roiWidth = Math.Max(8, Math.Min(regionWidth, regionHeight) * 0.10);

                    for (int i = 1; i <= 2; i++)
                    {
                        string file = Path.Combine(partPath, "Line" + i + ".tup");
                        HRectangle2 roi;

                        if (File.Exists(file))
                        {
                            HOperatorSet.ReadTuple(file, out HTuple rect);
                            roi = new HRectangle2() { row = rect[0].D, column = rect[1].D, phi = rect[2].D, length1 = rect[3].D, length2 = rect[4].D };
                            rect.Dispose();
                        }
                        else
                            roi = new HRectangle2() { row = centerRow, column = centerCol, phi = i == 1 ? 0 : Math.PI / 2.0, length1 = roiLength, length2 = roiWidth };

                        AGVDownCamRoiEditView view = new AGVDownCamRoiEditView(image, roi, $"产品{productIndex}{(isTop ? "上端" : "下端")}第{i}条找线ROI");
                        if (owner != null) view.Owner = owner;
                        if (view.ShowDialog() != true) return false;

                        roi.GetObjParam();

                        HTuple save = new HTuple().TupleConcat(roi.row).TupleConcat(roi.column).TupleConcat(roi.phi).TupleConcat(roi.length1).TupleConcat(roi.length2);
                        HOperatorSet.WriteTuple(save, file);
                        save.Dispose();
                    }

                    if (!SaveProductModel(paramPath, partPath))
                    {
                        MessageBox.Show(owner, $"产品{productIndex}{(isTop ? "上端" : "下端")}模板保存失败，请先创建并保存当前局部模板", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                    if (!SaveProductBaseHomMat(image, partPath, algorithm))
                    {
                        MessageBox.Show(owner, $"产品{productIndex}{(isTop ? "上端" : "下端")}基准姿态保存失败", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }

                    return true;
                }

                return false;
            }
            finally
            {
                width.Dispose();
                height.Dispose();
            }
        }

        private static bool SaveProductModel(string paramPath, string partPath)
        {
            string sourceModel = Path.Combine(paramPath, "SH.shm");
            string targetModel = Path.Combine(partPath, "SH.shm");

            if (!File.Exists(sourceModel)) return false;

            Directory.CreateDirectory(partPath);
            File.Copy(sourceModel, targetModel, true);

            return true;
        }

        private static bool SaveProductBaseHomMat(HImage image, string partPath, AlgorithmGetProductPose algorithm)
        {
            string modelFile = Path.Combine(partPath, "SH.shm");
            string rectFile = Path.Combine(partPath, "SearchRect.tup");

            if (!File.Exists(modelFile) || !File.Exists(rectFile)) return false;

            HTuple modelID = new HTuple(), rect = new HTuple(), rows = new HTuple(), columns = new HTuple(), angles = new HTuple(), scores = new HTuple();
            HObject roi = null, reducedImage = null;

            try
            {
                HOperatorSet.ReadShapeModel(modelFile, out modelID);
                HOperatorSet.ReadTuple(rectFile, out rect);

                if (rect.Length < 4) return false;

                HOperatorSet.GenRectangle1(out roi, rect[0], rect[1], rect[2], rect[3]);
                HOperatorSet.ReduceDomain(image, roi, out reducedImage);

                double angleStart = algorithm.FindModelParam.mAngleStart.Value * Math.PI / 180.0;
                double angleExtent = algorithm.FindModelParam.mAngleExtent.Value * Math.PI / 180.0;

                HOperatorSet.FindShapeModel(reducedImage, modelID, angleStart, angleExtent, algorithm.FindModelParam.mMinScore.Value, 1, algorithm.FindModelParam.mMaxOverlap.Value, algorithm.FindModelParam.mSubpixelEnum.Value.ToString(), 0, algorithm.FindModelParam.mGreediness.Value, out rows, out columns, out angles, out scores);

                if (rows.Length <= 0 || columns.Length <= 0 || angles.Length <= 0) return false;

                HOperatorSet.VectorAngleToRigid(0, 0, 0, rows[0], columns[0], angles[0], out HTuple homMat);
                HOperatorSet.WriteTuple(homMat, Path.Combine(partPath, "HomMat"));
                homMat.Dispose();

                return true;
            }
            finally
            {
                roi?.Dispose();
                reducedImage?.Dispose();

                if (modelID.Length > 0) HOperatorSet.ClearShapeModel(modelID);

                modelID.Dispose();
                rect.Dispose();
                rows.Dispose();
                columns.Dispose();
                angles.Dispose();
                scores.Dispose();
            }
        }

        private void SetAngle(double angle)
        {
            if (!(Roi is HRectangle2 roi)) return;

            HOperatorSet.SetDrawingObjectParams(roi.DrawID, "phi", angle * Math.PI / 180.0);
            roi.GetObjParam();
            AngleTextBox.Text = angle.ToString("F1");
        }

        private void Angle0Btn_Click(object sender, RoutedEventArgs e) => SetAngle(0);

        private void Angle90Btn_Click(object sender, RoutedEventArgs e) => SetAngle(90);

        private void ApplyAngleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(AngleTextBox.Text, out double angle)) SetAngle(angle);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            Roi?.GetObjParam();
            DialogResult = true;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}