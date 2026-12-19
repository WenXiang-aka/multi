using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.Vision.TwoDView
{
    /// <summary>
    /// DrawingSimpleMeasureGeometry.xaml 的交互逻辑
    /// </summary>
    public partial class DrawingSimpleMeasureGeometry
    {
        private enum DrawingMode { None, Point, Line, Circle, Move }
        private DrawingMode currentMode = DrawingMode.None;

        // 状态变量
        private double startRow, startCol;
        private bool isFirstClick = false;
        private HObject currentImage = new HObject();
        public HObject CurrentImage
        {
            get { return currentImage; }
            set
            {
                currentImage = value;
                hSmartWindowControlWPF1.HalconWindow.DispObj(currentImage);
            }
        }

        // 存储绘制的图形对象，用于管理
        private List<HObject> drawingObjects = new List<HObject>();

        public CoordConverterHalcon CamConverter;
        public InsPoint CurrentPos = new InsPoint();

        public DrawingSimpleMeasureGeometry()
        {
            InitializeComponent();
            // 初始化Halcon窗口
            hSmartWindowControlWPF1.HInitWindow += HSmartWindowControlWPF1_HInitWindow;
            hSmartWindowControlWPF1.MouseRightButtonDown += HSmartWindowControlWPF1_MouseRightButtonDown;
        }

        private void HSmartWindowControlWPF1_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            ClearTemporaryGraphics();
        }

        // 工具选择事件处理
        private void Point_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            currentMode = DrawingMode.Point;
            isFirstClick = false;
            ClearTemporaryGraphics();
        }

        private void Line_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            currentMode = DrawingMode.Line;
            isFirstClick = false;
            ClearTemporaryGraphics();
        }

        private void Circle_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            currentMode = DrawingMode.Circle;
            isFirstClick = false;
            ClearTemporaryGraphics();
        }

        private void Move_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            currentMode = DrawingMode.Move;
            isFirstClick = false;
            ClearTemporaryGraphics();
        }
        // Halcon窗口初始化
        private void HSmartWindowControlWPF1_HInitWindow(object sender, EventArgs e)
        {
            // 设置显示属性
            hSmartWindowControlWPF1.HalconWindow.SetColor("green");
            hSmartWindowControlWPF1.HalconWindow.SetLineWidth(2);
            hSmartWindowControlWPF1.HalconWindow.SetDraw("margin");
        }

        // 鼠标左键点击事件 - 核心绘图逻辑
        private void hSmartWindowControlWPF1_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (currentMode == DrawingMode.None) return;

            try
            {
                // 获取鼠标在图像坐标中的位置（亚像素精度）
                double row, col;
                hSmartWindowControlWPF1.HalconWindow.GetMpositionSubPix(out row, out col, out int button);

                switch (currentMode)
                {
                    case DrawingMode.Point:
                        DrawPoint(row, col);
                        break;
                    case DrawingMode.Line:
                        HandleLineDrawing(row, col);
                        break;
                    case DrawingMode.Circle:
                        HandleCircleDrawing(row, col);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"操作失败: {ex.Message}");
            }
        }

        // 清理临时图形
        private void ClearTemporaryGraphics()
        {
            foreach (var obj in drawingObjects)
            {
                obj.Dispose();
            }
            drawingObjects.Clear();

            // 重绘图像清除临时图形
            if (currentImage.IsInitialized())
            {
                hSmartWindowControlWPF1.HalconWindow.ClearWindow();
                hSmartWindowControlWPF1.HalconWindow.DispObj(currentImage);
            }
        }

        private void hSmartWindowControlWPF1_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {

        }


        private void hSmartWindowControlWPF1_HInitWindow(object sender, EventArgs e)
        {

        }

        // 绘制点（十字交叉线）
        private void DrawPoint(double row, double col)
        {
            try
            {
                // 生成十字交叉线
                HOperatorSet.GenCrossContourXld(out HObject cross, row, col, 30, 0.785398);
                drawingObjects.Add(cross);

                // 显示十字线
                hSmartWindowControlWPF1.HalconWindow.SetColor("red");
                hSmartWindowControlWPF1.HalconWindow.DispObj(cross);


                ConvertPoint(row, col, out double convRow, out double convCol);
                // 显示坐标信息
                string coordText = $"点坐标: ({convRow:F3}, {convCol:F3})";
                hSmartWindowControlWPF1.HalconWindow.SetColor("red");
                hSmartWindowControlWPF1.HalconWindow.DispText(coordText, "image",
                    row + 20, col - 20, "black", "box", "true");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绘制点失败: {ex.Message}");
            }
        }

        // 线绘制处理
        private void HandleLineDrawing(double row, double col)
        {
            if (!isFirstClick)
            {
                // 第一次点击 - 记录起点
                startRow = row;
                startCol = col;
                isFirstClick = true;

                // 在起点显示标记
                HOperatorSet.GenCrossContourXld(out HObject startCross, row, col, 8, 0.785398);
                drawingObjects.Add(startCross);
                hSmartWindowControlWPF1.HalconWindow.SetColor("blue");
                hSmartWindowControlWPF1.HalconWindow.DispObj(startCross);
            }
            else
            {
                // 第二次点击 - 绘制线并计算长度
                HOperatorSet.GenCrossContourXld(out HObject endCross, row, col, 8, 0.785398);
                drawingObjects.Add(endCross);
                hSmartWindowControlWPF1.HalconWindow.SetColor("blue");
                hSmartWindowControlWPF1.HalconWindow.DispObj(endCross);
                DrawAndMeasureLine(row, col);
                isFirstClick = false;
            }
        }

        // 绘制线并测量长度
        private void DrawAndMeasureLine(double endRow, double endCol)
        {
            try
            {
                // 生成线段
                HOperatorSet.GenContourPolygonXld(out HObject line,
                    new HTuple(startRow, endRow), new HTuple(startCol, endCol));
                drawingObjects.Add(line);

                // 显示线段
                hSmartWindowControlWPF1.HalconWindow.SetColor("red");
                hSmartWindowControlWPF1.HalconWindow.SetLineWidth(3);
                hSmartWindowControlWPF1.HalconWindow.DispObj(line);



                // 计算长度（欧氏距离）
                HOperatorSet.DistancePp(startRow, startCol, endRow, endCol, out HTuple distance);

                ConvertPoint(startRow, startCol, out double convStartRow, out double convStartCol);
                ConvertPoint(endRow, endCol, out double convEndRow, out double convEndCol);
                HOperatorSet.DistancePp(convStartRow, convStartCol, convEndRow, convEndCol, out HTuple convDistance);

                // 显示长度信息
                double midRow = (startRow + endRow) / 2;
                double midCol = (startCol + endCol) / 2;
                string lengthText = $"长度: {convDistance.D:F3}";

                hSmartWindowControlWPF1.HalconWindow.SetColor("green");
                hSmartWindowControlWPF1.HalconWindow.DispText(lengthText, "image",
                    midRow + 15, midCol - 15, "black", "box", "true");

                // 在端点显示坐标
                string startText = $"({convStartRow:F3}, {convStartCol:F3})";
                string endText = $"({convEndRow:F3}, {convEndCol:F3})";

                hSmartWindowControlWPF1.HalconWindow.DispText(startText, "image",
                    startRow - 20, startCol + 10, "blue", "box", "true");
                hSmartWindowControlWPF1.HalconWindow.DispText(endText, "image",
                    endRow - 20, endCol + 10, "blue", "box", "true");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绘制线失败: {ex.Message}");
            }
        }

        // 圆绘制处理
        private void HandleCircleDrawing(double row, double col)
        {
            if (!isFirstClick)
            {
                // 第一次点击 - 记录圆心
                startRow = row;
                startCol = col;
                isFirstClick = true;

                // 在圆心显示标记
                HOperatorSet.GenCrossContourXld(out HObject centerCross, row, col, 10, 0.785398);
                drawingObjects.Add(centerCross);
                hSmartWindowControlWPF1.HalconWindow.SetColor("blue");
                hSmartWindowControlWPF1.HalconWindow.DispObj(centerCross);
            }
            else
            {
                // 第二次点击 - 绘制圆并计算半径
                DrawAndMeasureCircle(row, col);
                isFirstClick = false;
            }
        }

        // 绘制圆并测量半径
        private void DrawAndMeasureCircle(double edgeRow, double edgeCol)
        {
            try
            {
                ConvertPoint(startRow, startCol, out double convStartRow, out double convStartCol);
                ConvertPoint(edgeRow, edgeCol, out double convEdgeRow, out double convEdgeCol);
                HOperatorSet.DistancePp(convStartRow, convStartCol, convEdgeRow, convEdgeCol, out HTuple convRadius);

                // 显示圆信息
                string circleText = $"圆心: ({convStartRow:F3}, {convStartCol:F3})\n半径: {convRadius.D:F3}";


                // 计算半径
                HOperatorSet.DistancePp(startRow, startCol,edgeRow, edgeCol, out HTuple radius);

                
                // 生成圆
                HOperatorSet.GenCircle(out HObject circle, startRow, startCol, radius);
                drawingObjects.Add(circle);

                // 显示圆
                hSmartWindowControlWPF1.HalconWindow.SetColor("magenta");
                hSmartWindowControlWPF1.HalconWindow.SetLineWidth(2);
                hSmartWindowControlWPF1.HalconWindow.DispObj(circle);

    

                hSmartWindowControlWPF1.HalconWindow.SetColor("green");
                hSmartWindowControlWPF1.HalconWindow.DispText(circleText, "image",
                    startRow - radius.D - 30, startCol, "black", "box", "true");

                // 绘制半径线
                HOperatorSet.GenContourPolygonXld(out HObject radiusLine,
                    new HTuple(startRow, edgeRow), new HTuple(startCol, edgeCol));
                drawingObjects.Add(radiusLine);

                hSmartWindowControlWPF1.HalconWindow.SetColor("yellow");
                hSmartWindowControlWPF1.HalconWindow.SetLineWidth(1);
                hSmartWindowControlWPF1.HalconWindow.DispObj(radiusLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绘制圆失败: {ex.Message}");
            }
        }

        // 加载图像方法（可在外部调用）
        public void LoadImage(string imagePath)
        {
            try
            {
                // 清除之前的图形
                ClearTemporaryGraphics();

                // 加载新图像
                HOperatorSet.ReadImage(out currentImage, imagePath);
                hSmartWindowControlWPF1.HalconWindow.ClearWindow();
                hSmartWindowControlWPF1.HalconWindow.DispObj(currentImage);

                // 自适应窗口大小
                hSmartWindowControlWPF1.SetFullImagePart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载图像失败: {ex.Message}");
            }
        }

        // 从字节数组加载图像（适用于相机采集）
        public void LoadImageFromBuffer(byte[] imageData, int width, int height)
        {
            try
            {
                ClearTemporaryGraphics();

                // 从字节数组创建图像
                IntPtr ptr = System.Runtime.InteropServices.Marshal.UnsafeAddrOfPinnedArrayElement(imageData, 0);
                HOperatorSet.GenImage1(out currentImage, "byte", width, height, ptr);

                hSmartWindowControlWPF1.HalconWindow.ClearWindow();
                hSmartWindowControlWPF1.HalconWindow.DispObj(currentImage);
                hSmartWindowControlWPF1.SetFullImagePart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"从缓冲区加载图像失败: {ex.Message}");
            }
        }

        public virtual bool ConvertPoint(double row, double col, out double x, out double y)
        {
            if (CamConverter == null)
            {
                y = col;
                x = row;
                return true;
            }

            var point = CamConverter?.ImgToRuler(CurrentPos, new PointF((float)col, (float)row));
            if (point == null)
            {
                x = 0;
                y = 0;
                return false;
            }
            else
            {
                InsPoint insPoint = (InsPoint)point;
                x = insPoint.x;
                y = insPoint.y;
                return true;
            }
        }
    }
}
