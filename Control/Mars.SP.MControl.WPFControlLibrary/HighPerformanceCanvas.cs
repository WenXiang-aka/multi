/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  HighPerformanceCanvas
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/11/7 13:07:39
 * 更新时间 :  2025/11/7 13:07:39
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Windows.Documents;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class HighPerformanceCanvas : FrameworkElement
    {
        private List<Visual> _visuals = new List<Visual>();
        private VisualCollection _children; // 用于管理可视化对象

        public HighPerformanceCanvas()
        {
            _children = new VisualCollection(this);
        }

        // 必须重写此属性，返回Visual子对象的数量
        protected override int VisualChildrenCount => _children.Count;

        // 必须重写此方法，返回指定索引的Visual子对象
        protected override Visual GetVisualChild(int index)
        {
            if (index < 0 || index >= _children.Count)
                throw new ArgumentOutOfRangeException();
            return _children[index];
        }

        // 在 HighPerformanceCanvas 类中添加
        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            //bool isSelected = e.ChangedButton == MouseButton.Left;

            //Point mousePos = e.GetPosition(this);
            //HitTestResult result = VisualTreeHelper.HitTest(this, mousePos);

            //if (result != null && result.VisualHit is DrawingVisual hitVisual)
            //{
            //    // 找到被点击的Visual，处理选中逻辑
            //    OnProductSelected(hitVisual, isSelected);
            //}
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            //Point mousePos = e.GetPosition(this);
            //HitTestResult result = VisualTreeHelper.HitTest(this, mousePos);


            //if (result != null && result.VisualHit is ProductVisual hitVisual)
            //{
            //    using (DrawingContext dc = hitVisual.RenderOpen())
            //    {
            //        dc.DrawText(
            //            new FormattedText(
            //                $"Row: {hitVisual.Row}, Col: {hitVisual.Column}, ID: {hitVisual.ProductId}",
            //                System.Globalization.CultureInfo.CurrentCulture,
            //                FlowDirection.LeftToRight,
            //                new Typeface("Segoe UI"),
            //                12,
            //                Brushes.Black,
            //                VisualTreeHelper.GetDpi(this).PixelsPerDip),
            //            new Point(hitVisual.Rect.X, hitVisual.Rect.Y));
            //    }
            //}
        }

        // 选中事件
        public event Action<DrawingVisual> ProductSelected;

        // 在HighPerformanceCanvas类中添加高亮支持
        private DrawingVisual _selectedVisual; // 当前选中的Visual
        protected virtual void OnProductSelected(DrawingVisual visual, bool isHighlighted)
        {
            ProductSelected?.Invoke(visual);
            // 你可以在这里触发高亮显示，例如重绘该Visual的边框
            //RedrawVisual(visual, isHighlighted);
            _selectedVisual = visual;

            ProductSelected?.Invoke(visual);
        }

        //private void RedrawVisual(DrawingVisual visual, bool isHighlighted)
        //{
        //    // 获取该Visual的原始数据（需要你事先存储）
        //    var productData = GetVisualData(visual);
        //    if (productData == null) return;

        //    using (DrawingContext dc = visual.RenderOpen())
        //    {
        //        // 根据是否高亮选择不同的画笔
        //        var fillBrush = new SolidColorBrush(fillColor);
        //        Pen borderPen = isHighlighted ?
        //            new Pen(Brushes.Red, 1 * scale) : // 高亮：红色粗边框
        //            new Pen(Brushes.Black, 1 * scale); // 普通：黑色细边框

        //        fillBrush.Freeze();
        //        //// 冻结画笔以提升性能
        //        borderPen.Freeze();

        //        // 重新绘制矩形
        //        dc.DrawRectangle(fillBrush, borderPen, productData);

        //        //// 可选：添加选中特效，如发光效果
        //        //if (isHighlighted)
        //        //{
        //        //    dc.DrawRectangle(null, new Pen(Brushes.Yellow, 1 * scale) , productData);
        //        //}
        //    }
        //}


        // 存储和获取Visual数据的辅助方法
        // private Dictionary<DrawingVisual, Rect> _visualDataMap = new Dictionary<DrawingVisual, Rect>();
        private Dictionary<Tuple<int, int, int, int>, ProductVisual> _productVisualDic = new Dictionary<Tuple<int, int, int, int>, ProductVisual>();

        private double scale = 1.0;
        private Color fillColor = Colors.Red;
        // 修改后的 AddRectangleProduct 方法
        public void AddProductVisual(ProductVisual productVisual, double offsetX, double offsetY, double Scale)
        {
            scale = Scale;
            fillColor = productVisual.ProductColor;
            DrawingVisual visual = productVisual;
            BuildProductVisualRect(productVisual, offsetX, offsetY, Scale);

            // _visualDataMap.Add(visual, rect);
            var key = Tuple.Create(productVisual.Level, productVisual.Index, productVisual.Row, productVisual.Column);
            if (_productVisualDic.ContainsKey(key))
            {
                _productVisualDic[key] = productVisual;
            }
            else
            {
                _productVisualDic.Add(key, productVisual);
                _children.Add(visual);
            }

            //// 使用附加属性存储数据
            //VisualHelper.SetProductData(visual, data);
        }

        public void AddArrow(Point startPoint, Point endPoint, Brush strokeBrush, double strokeThickness)
        {
            ArrowDrawingVisual arrowDrawingVisual = new ArrowDrawingVisual();
            arrowDrawingVisual.DrawSimpleArrow(startPoint, endPoint, strokeBrush, strokeThickness);
            _children.Add(arrowDrawingVisual);
        }

        public void BuildProductVisualRect(ProductVisual productVisual, double offsetX, double offsetY, double Scale)
        {
            Rect rect;
            this.Dispatcher.Invoke(() =>
            {
                using (DrawingContext dc = productVisual.RenderOpen())
                {
                    var brush = new SolidColorBrush(fillColor);

                    double width = productVisual.Rect.Width * Scale;
                    double height = productVisual.Rect.Height * Scale;
                    var pen = new Pen(Brushes.Black, width / 10);
                    brush.Freeze();
                    pen.Freeze();

                    double x = productVisual.Rect.X * Scale + offsetX;
                    double y = productVisual.Rect.Y * Scale + offsetY;
                    rect = new Rect(x, y, width, height);
                    productVisual.Rect = rect;
                    dc.DrawRectangle(brush, pen, rect);
                    dc.DrawText(
                          new FormattedText(
                              $"({productVisual.Row},{productVisual.Column})",
                              System.Globalization.CultureInfo.CurrentCulture,
                              FlowDirection.LeftToRight,
                              new Typeface("Segoe UI"),
                              width/5,
                              Brushes.Red,
                              VisualTreeHelper.GetDpi(this).PixelsPerDip),
                          new Point(x, y));
                }
            });


            //return rect;
        }

 
        public void ClearProducts()
        {
            // _visualDataMap.Clear();
            _productVisualDic.Clear();
            _children.Clear();
        }
    }

    public class ProductVisual : DrawingVisual
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int Level { get; set; }
        public int Index { get; set; }
        public int ProductId { get; set; }
        public Color ProductColor { get; set; }
        public bool IsSelected { get; set; }
        public Rect Rect { get; set; }
    }

    public class ArrowDrawingVisual : DrawingVisual
    {
        public void DrawSimpleArrow(Point startPoint, Point endPoint, Brush strokeBrush, double strokeThickness)
        {
            using (DrawingContext dc = this.RenderOpen())
            {
                // 创建画笔并冻结以提高性能
                Pen arrowPen = new Pen(strokeBrush, strokeThickness);
                arrowPen.Freeze();

                // 1. 绘制箭杆（直线）
                dc.DrawLine(arrowPen, startPoint, endPoint);

                // 2. 计算箭头方向向量和角度
                Vector direction = endPoint - startPoint;
                double angle = Math.Atan2(direction.Y, direction.X) * 180 / Math.PI;

                // 3. 在终点绘制三角形箭头
                double arrowHeadSize = strokeThickness * 4;
                Point arrowTip = endPoint;

                // 计算箭头两个底角点
                Point arrowBase1 = new Point(
                    endPoint.X - arrowHeadSize,
                    endPoint.Y - arrowHeadSize / 2);
                Point arrowBase2 = new Point(
                    endPoint.X - arrowHeadSize,
                    endPoint.Y + arrowHeadSize / 2);

                // 应用旋转变换使箭头指向正确方向
                dc.PushTransform(new RotateTransform(angle, endPoint.X, endPoint.Y));

                // 绘制三角形箭头
                StreamGeometry arrowHead = new StreamGeometry();
                using (StreamGeometryContext geometryContext = arrowHead.Open())
                {
                    geometryContext.BeginFigure(arrowTip, true, true);
                    geometryContext.LineTo(arrowBase1, true, false);
                    geometryContext.LineTo(arrowBase2, true, false);
                }
                arrowHead.Freeze();

                dc.DrawGeometry(strokeBrush, null, arrowHead);
                dc.Pop(); // 弹出变换
            }
        }

        public void DrawFilledArrow(Point startPoint, Point endPoint, Brush strokeBrush, Brush fillBrush, double strokeThickness)
        {
            using (DrawingContext dc = this.RenderOpen())
            {
                Pen arrowPen = new Pen(strokeBrush, strokeThickness);
                arrowPen.Freeze();

                // 绘制箭杆
                dc.DrawLine(arrowPen, startPoint, endPoint);

                // 计算箭头参数
                Vector direction = endPoint - startPoint;
                direction.Normalize();

                double arrowHeadSize = 15;
                Point arrowTip = endPoint;

                // 计算箭头侧边点
                Point side1 = new Point(
                    endPoint.X - direction.X * arrowHeadSize + direction.Y * arrowHeadSize / 2,
                    endPoint.Y - direction.Y * arrowHeadSize - direction.X * arrowHeadSize / 2);

                Point side2 = new Point(
                    endPoint.X - direction.X * arrowHeadSize - direction.Y * arrowHeadSize / 2,
                    endPoint.Y - direction.Y * arrowHeadSize + direction.X * arrowHeadSize / 2);

                // 绘制填充的箭头头部
                StreamGeometry arrowHead = new StreamGeometry();
                using (StreamGeometryContext geometryContext = arrowHead.Open())
                {
                    geometryContext.BeginFigure(arrowTip, true, true);
                    geometryContext.LineTo(side1, true, false);
                    geometryContext.LineTo(side2, true, false);
                }
                arrowHead.Freeze();

                // 先填充后描边，确保视觉效果
                dc.DrawGeometry(fillBrush, arrowPen, arrowHead);
            }
        }

        public void DrawDoubleArrow(Point startPoint, Point endPoint, Brush brush, double thickness)
        {
            using (DrawingContext dc = this.RenderOpen())
            {
                Pen pen = new Pen(brush, thickness);
                pen.Freeze();

                // 绘制主线
                dc.DrawLine(pen, startPoint, endPoint);

                // 在起点和终点都绘制箭头
                DrawArrowHead(dc, startPoint, endPoint, brush); // 终点箭头
                DrawArrowHead(dc, endPoint, startPoint, brush); // 起点箭头
            }
        }

        private void DrawArrowHead(DrawingContext dc, Point arrowBase, Point arrowTip, Brush brush)
        {
            Vector direction = arrowTip - arrowBase;
            direction.Normalize();

            double arrowHeadSize = 12;
            Point side1 = new Point(
                arrowTip.X - direction.X * arrowHeadSize + direction.Y * arrowHeadSize / 3,
                arrowTip.Y - direction.Y * arrowHeadSize - direction.X * arrowHeadSize / 3);

            Point side2 = new Point(
                arrowTip.X - direction.X * arrowHeadSize - direction.Y * arrowHeadSize / 3,
                arrowTip.Y - direction.Y * arrowHeadSize + direction.X * arrowHeadSize / 3);

            StreamGeometry arrowHead = new StreamGeometry();
            using (StreamGeometryContext geometryContext = arrowHead.Open())
            {
                geometryContext.BeginFigure(arrowTip, true, true);
                geometryContext.LineTo(side1, true, false);
                geometryContext.LineTo(side2, true, false);
            }
            arrowHead.Freeze();

            dc.DrawGeometry(brush, null, arrowHead);
        }
    }

    public static class VisualHelper
    {
        // 定义附加属性来存储产品数据
        public static readonly DependencyProperty ProductDataProperty =
            DependencyProperty.RegisterAttached("ProductData", typeof(object), typeof(VisualHelper),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static object GetProductData(DependencyObject obj)
        {
            return obj.GetValue(ProductDataProperty);
        }

        public static void SetProductData(DependencyObject obj, object value)
        {
            obj.SetValue(ProductDataProperty, value);
        }
    }
}