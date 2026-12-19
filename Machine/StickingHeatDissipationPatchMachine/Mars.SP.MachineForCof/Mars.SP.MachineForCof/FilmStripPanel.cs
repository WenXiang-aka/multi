using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Mars.SP.MachineForCof
{
    public class FilmStripPanel : Panel
    {
        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register("Orientation", typeof(Orientation),
                typeof(FilmStripPanel),
                new FrameworkPropertyMetadata(Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty SpacingProperty =
            DependencyProperty.Register("Spacing", typeof(double),
                typeof(FilmStripPanel),
                new FrameworkPropertyMetadata(10.0,
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty FilmColorProperty =
            DependencyProperty.Register("FilmColor", typeof(Color),
                typeof(FilmStripPanel),
                new FrameworkPropertyMetadata(Colors.Black,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PerforationCountProperty =
            DependencyProperty.Register("PerforationCount", typeof(int),
                typeof(FilmStripPanel),
                new FrameworkPropertyMetadata(8,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public double Spacing
        {
            get => (double)GetValue(SpacingProperty);
            set => SetValue(SpacingProperty, value);
        }

        public Color FilmColor
        {
            get => (Color)GetValue(FilmColorProperty);
            set => SetValue(FilmColorProperty, value);
        }

        public int PerforationCount
        {
            get => (int)GetValue(PerforationCountProperty);
            set => SetValue(PerforationCountProperty, value);
        }

        private List<Rectangle> _perforations = new List<Rectangle>();

        protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
        {
            base.OnVisualChildrenChanged(visualAdded, visualRemoved);
            InvalidateVisual();
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            double totalWidth = 0;
            double totalHeight = 0;
            double maxChildWidth = 0;
            double maxChildHeight = 0;

            // 测量子元素
            foreach (UIElement child in InternalChildren)
            {
                if (child != null)
                {
                    child.Measure(availableSize);

                    if (Orientation == Orientation.Horizontal)
                    {
                        totalWidth += child.DesiredSize.Width + Spacing;
                        maxChildHeight = Math.Max(maxChildHeight, child.DesiredSize.Height);
                    }
                    else
                    {
                        totalHeight += child.DesiredSize.Height + Spacing;
                        maxChildWidth = Math.Max(maxChildWidth, child.DesiredSize.Width);
                    }
                }
            }

            // 添加胶卷边距
            if (Orientation == Orientation.Horizontal)
            {
                totalWidth += 40; // 左右边距
                totalHeight = maxChildHeight + 40; // 上下齿孔空间
            }
            else
            {
                totalHeight += 40; // 上下边距
                totalWidth = maxChildWidth + 40; // 左右齿孔空间
            }

            return new Size(totalWidth, totalHeight);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double x = 0;
            double y = 0;
            int childCount = 0;

            // 计算起始位置
            if (Orientation == Orientation.Horizontal)
            {
                x = 20; // 左边距
                y = 20; // 顶部齿孔高度
            }
            else
            {
                x = 20; // 左边齿孔宽度
                y = 20; // 顶部边距
            }

            // 排列子元素
            foreach (UIElement child in InternalChildren)
            {
                if (child != null)
                {
                    if (Orientation == Orientation.Horizontal)
                    {
                        child.Arrange(new Rect(x, y, child.DesiredSize.Width, child.DesiredSize.Height));
                        x += child.DesiredSize.Width + Spacing;
                    }
                    else
                    {
                        child.Arrange(new Rect(x, y, child.DesiredSize.Width, child.DesiredSize.Height));
                        y += child.DesiredSize.Height + Spacing;
                    }
                    childCount++;
                }
            }

            return finalSize;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            var filmBrush = new SolidColorBrush(FilmColor);
            var perforationBrush = new SolidColorBrush(Colors.Black);

            if (Orientation == Orientation.Horizontal)
            {
                // 绘制水平胶卷背景
                dc.DrawRectangle(filmBrush, null,
                    new Rect(0, 0, ActualWidth, ActualHeight));

                // 绘制顶部齿孔
                DrawHorizontalPerforations(dc, perforationBrush, 0, ActualWidth, true);

                // 绘制底部齿孔
                DrawHorizontalPerforations(dc, perforationBrush, ActualHeight - 20, ActualWidth, false);
            }
            else
            {
                // 绘制垂直胶卷背景
                dc.DrawRectangle(filmBrush, null,
                    new Rect(0, 0, ActualWidth, ActualHeight));

                // 绘制左侧齿孔
                DrawVerticalPerforations(dc, perforationBrush, 0, ActualHeight, true);

                // 绘制右侧齿孔
                DrawVerticalPerforations(dc, perforationBrush, ActualWidth - 20, ActualHeight, false);
            }
        }

        private void DrawHorizontalPerforations(DrawingContext dc, Brush brush, double y, double width, bool isTop)
        {
            double perforationWidth = 6;
            double perforationHeight = 6;
            double spacing = (width - 20) / (PerforationCount - 1); // 等间距

            for (int i = 0; i < PerforationCount; i++)
            {
                double x = 10 + i * spacing;
                if (isTop)
                {
                    // 顶部齿孔
                    dc.DrawRectangle(brush, null,
                        new Rect(x, 7, perforationWidth, perforationHeight));
                }
                else
                {
                    // 底部齿孔
                    dc.DrawRectangle(brush, null,
                        new Rect(x, ActualHeight - 13, perforationWidth, perforationHeight));
                }
            }
        }

        private void DrawVerticalPerforations(DrawingContext dc, Brush brush, double x, double height, bool isLeft)
        {
            double perforationWidth = 6;
            double perforationHeight = 6;
            double spacing = (height - 20) / (PerforationCount - 1); // 等间距

            for (int i = 0; i < PerforationCount; i++)
            {
                double y = 10 + i * spacing;
                if (isLeft)
                {
                    // 左侧齿孔
                    dc.DrawRectangle(brush, null,
                        new Rect(7, y, perforationWidth, perforationHeight));
                }
                else
                {
                    // 右侧齿孔
                    dc.DrawRectangle(brush, null,
                        new Rect(ActualWidth - 13, y, perforationWidth, perforationHeight));
                }
            }
        }
    }
}
