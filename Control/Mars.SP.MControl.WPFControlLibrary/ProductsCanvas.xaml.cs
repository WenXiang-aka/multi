using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace Mars.SP.MControl.WPFControlLibrary
{
    /// <summary>
    /// ProductsCanvas.xaml 的交互逻辑
    /// </summary>
    public partial class ProductsCanvas
    {
        private MatrixTransform _transform = new MatrixTransform();
        private float _zoomFactor = 1.1f; // 缩放因子
        private Point _lastMousePoint; // 用于记录鼠标位置
        private bool _isDragging = false; // 拖动标志
        public ProductsCanvas()
        {
            InitializeComponent();
            // 将变换应用到容器
            TransformCanvas.RenderTransform = _transform;
            // 监听鼠标事件
            TransformCanvas.MouseWheel += TransformCanvas_MouseWheel;
            TransformCanvas.PreviewMouseRightButtonDown += TransformCanvas_MouseRightButtonDown;
            TransformCanvas.PreviewMouseRightButtonUp += TransformCanvas_MouseRightButtonUp;
            TransformCanvas.MouseMove += TransformCanvas_MouseMove;
            TransformCanvas.MouseLeftButtonDown += TransformCanvas_MouseLeftButtonDown;
            TransformCanvas.SizeChanged += TransformCanvas_SizeChanged;
            this.Loaded += ProductsCanvas_Loaded;
        }

        private void ProductsCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            // 使用Dispatcher，确保在布局彻底完成后执行
            Dispatcher.BeginInvoke(new Action(() =>
            {
                canvasWidth = TransformCanvas.ActualWidth;
                canvasHeight = TransformCanvas.ActualHeight;
                // 现在可以使用正确的尺寸了
                Console.WriteLine($"Canvas尺寸: {canvasWidth} x {canvasHeight}");

            }), System.Windows.Threading.DispatcherPriority.Loaded);

        }

        private void TransformCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            canvasWidth = TransformCanvas.ActualWidth;
            canvasHeight = TransformCanvas.ActualHeight;
            this.ClearProducts();
            this.AddProductVisual(_visuals);
        }

        private void TransformCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // 双击复位
                _transform.Matrix = new Matrix(); // 重置为单位矩阵
            }
        }

        private Size Size = new Size(2, 2);
        double canvasWidth;
        double canvasHeight;

        // 缩放：通过鼠标滚轮
        private void TransformCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            // 计算缩放因子，滚轮向上放大，向下缩小
            float scale = e.Delta > 0 ? _zoomFactor : 1.0f / _zoomFactor;

            // 获取鼠标相对于变换容器的位置
            Point mousePos = e.GetPosition(this);

            // 获取当前变换矩阵
            Matrix matrix = _transform.Matrix;

            // 以鼠标位置为中心进行缩放
            matrix.ScaleAt(scale, scale, mousePos.X, mousePos.Y);
            _transform.Matrix = matrix;

            e.Handled = true;
        }

        // 平移：按住鼠标右键拖动
        private void TransformCanvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _lastMousePoint = e.GetPosition(this);
            _isDragging = true;
            TransformCanvas.Cursor = Cursors.Hand;
            // 捕获鼠标，确保即使鼠标移出控件范围也能持续接收事件
            TransformCanvas.CaptureMouse();
            e.Handled = true;
        }

        private void TransformCanvas_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            TransformCanvas.Cursor = Cursors.Arrow;
            // 释放鼠标捕获
            TransformCanvas.ReleaseMouseCapture();
        }

        private void TransformCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && e.RightButton == MouseButtonState.Pressed)
            {
                Point currentPoint = e.GetPosition(this);
                // 计算鼠标移动的偏移量
                Vector delta = currentPoint - _lastMousePoint;
                Debug.WriteLine($"{currentPoint.X},{currentPoint.Y}");

                Matrix matrix = _transform.Matrix;
                // 应用平移变换
                matrix.Translate(delta.X, delta.Y);
                _transform.Matrix = matrix;

                _lastMousePoint = currentPoint;
            }
        }

        private List<ProductVisual> _visuals;
        double minScale = 1;
        double offsetX = 0;
        double offsetY = 0;
        public void AddProductVisual(List<ProductVisual> visuals)
        {
            _transform.Matrix = new Matrix(); // 重置为单位矩阵
            if (visuals == null || visuals.Count == 0) return;
            _visuals = visuals;
            var rects= visuals.Select(v => v.Rect).ToList();
            double Width = rects.Max(r => r.X) - rects.Min(r => r.X) + rects[0].Width;
            double Height = rects.Max(r => r.Y) - rects.Min(r => r.Y) + rects[0].Height;
            Size = new Size(Width, Height);
            double scalex = canvasWidth / Width;
            double scaley = canvasHeight / Height;

            scalex = (canvasWidth - scalex - 50) / Width;
            scaley = (canvasHeight - scaley - 50) / Height;

            // 获取当前变换矩阵

             minScale = Math.Min(scalex, scaley);

             offsetX = (canvasWidth - minScale * Width) / 2.0;
             offsetY = (canvasHeight - minScale * Height) / 2.0;
            foreach (var item in visuals)
            {
                MyDrawingCanvas.AddProductVisual(item, offsetX, offsetY, minScale);
            }

            if (visuals.Count > 1)
            {
                for (int i = 0; i < visuals.Count - 1; i++)
                {
                    Point pointStart = new Point(visuals[i].Rect.X + visuals[i].Rect.Width / 2.0, visuals[i].Rect.Y + visuals[i].Rect.Height / 2.0);
                    Point pointEnd = new Point(visuals[i + 1].Rect.X + visuals[i + 1].Rect.Width / 2.0, visuals[i + 1].Rect.Y + visuals[i + 1].Rect.Height / 2.0);
                    MyDrawingCanvas.AddArrow(pointStart, pointEnd, new SolidColorBrush(Colors.Red), visuals[i].Rect.Width/10);
                }
            }
        }

        public void ClearProducts()
        {
            MyDrawingCanvas.ClearProducts();
        }

        public void UpdateProductVisual(ProductVisual p)
        {
            MyDrawingCanvas.AddProductVisual(p, offsetX, offsetY, minScale);
        }
    }
}
