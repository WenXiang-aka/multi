using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace com.xsw.Keyboard
{
    public class DraggablePopup : Popup
    {
        private bool _isDragging = false;
        private Point _dragStartPoint;
        private double _originalHorizontalOffset;
        private double _originalVerticalOffset;

        public DraggablePopup()
        {
            this.Opened += DraggablePopup_Opened;
        }

        private void DraggablePopup_Opened(object sender, EventArgs e)
        {
            if (this.Child != null)
            {
                this.TouchDown -= Child_TouchDown; ;
                this.TouchUp -= Child_TouchUp; ;
                this.TouchMove -= Child_TouchMove;

                this.TouchDown += Child_TouchDown; ;
                this.TouchUp += Child_TouchUp; ;
                this.TouchMove += Child_TouchMove;
            }

            //if (this.Child != null)
            //{
            //    this.Child.MouseLeftButtonDown -= Child_MouseLeftButtonDown;
            //    this.Child.MouseLeftButtonUp -= Child_MouseLeftButtonUp;
            //    this.Child.MouseMove -= Child_MouseMove;

            //    this.Child.MouseLeftButtonDown += Child_MouseLeftButtonDown;
            //    this.Child.MouseLeftButtonUp += Child_MouseLeftButtonUp;
            //    this.Child.MouseMove += Child_MouseMove;
            //}
        }

        private void Child_TouchMove(object sender, TouchEventArgs e)
        {
            if (!_isDragging) return;
            var touchPoint = e.GetTouchPoint(this.PlacementTarget);
            var currentPos = new Point(touchPoint.Position.X, touchPoint.Position.Y);
            var delta = currentPos - _dragStartPoint;

            this.HorizontalOffset = _originalHorizontalOffset + delta.X;
            this.VerticalOffset = _originalVerticalOffset + delta.Y;
        }

        private void Child_TouchUp(object sender, TouchEventArgs e)
        {

            _isDragging = false;
            this.Child.ReleaseMouseCapture();
            e.Handled = true;
        }

        private void Child_TouchDown(object sender, TouchEventArgs e)
        {
            var groupBox = FindVisualChild<GroupBox>(this.Parent);
            if (groupBox == null) return;
            var touchPoint = e.GetTouchPoint(this.PlacementTarget);
            _dragStartPoint = new Point(touchPoint.Position.X, touchPoint.Position.Y);

            // 进行点击测试，找到被点击的视觉对象
            IInputElement hitElement = groupBox.InputHitTest(_dragStartPoint) as IInputElement;
            if (IsElementInHeader(hitElement as DependencyObject, groupBox))
            {
                _isDragging = true;
                _originalHorizontalOffset = this.HorizontalOffset;
                _originalVerticalOffset = this.VerticalOffset;
            }

            this.Child.CaptureMouse();
        }

        private bool IsInDragArea(TouchPoint touchPoint)
        {
            // 检查触摸点是否在可拖动区域（如标题栏）
            var dragElement = FindVisualChild<GroupBox>(this) as UIElement;
            return dragElement?.InputHitTest(touchPoint.Position) != null;
        }
        private bool IsElementInHeader(DependencyObject element, GroupBox groupBox)
        {
            if (element == null) return false;

            // 遍历视觉树，检查元素是否在Header内
            DependencyObject current = element;
            while (current != null && current != groupBox)
            {
                // 如果当前元素是Header的容器（根据实际模板结构判断）
                if (current is ContentPresenter && ((ContentPresenter)current).Content == groupBox.Header)
                    return true;

                current = VisualTreeHelper.GetParent(current);
            }
            return false;
        }


        public static T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                    return result;
                else
                {
                    var descendant = FindVisualChild<T>(child);
                    if (descendant != null)
                        return descendant;
                }
            }
            return null;
        }

        private void Child_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _dragStartPoint = e.GetPosition(this.PlacementTarget);
            _originalHorizontalOffset = this.HorizontalOffset;
            _originalVerticalOffset = this.VerticalOffset;

            this.Child.CaptureMouse();
            this.Cursor = Cursors.SizeAll;
        }

        private void Child_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;

            var currentPos = e.GetPosition(this.PlacementTarget);
            var delta = currentPos - _dragStartPoint;
            Debug.WriteLine($"X:{delta.X}Y:{delta.Y}");
            this.HorizontalOffset = _originalHorizontalOffset + delta.X;
            this.VerticalOffset = _originalVerticalOffset + delta.Y;
        }

        private void Child_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            this.Child.ReleaseMouseCapture();
            this.Cursor = Cursors.Arrow;
        }
    }
}
