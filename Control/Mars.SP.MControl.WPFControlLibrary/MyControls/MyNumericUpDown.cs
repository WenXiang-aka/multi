
using com.xsw.Keyboard;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using Window = System.Windows.Window;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class MyNumericUpDown : NumericUpDown
    {
        public MyNumericUpDown() 
        {
            this.PreviewTouchUp -= MyNumericUpDown_PreviewTouchUp;
            this.PreviewTouchUp += MyNumericUpDown_PreviewTouchUp;
        }

        private void MyNumericUpDown_PreviewTouchUp(object sender, System.Windows.Input.TouchEventArgs e)
        { 
            Debug.WriteLine("1");
            MyNumericUpDown numericUpDown = sender as MyNumericUpDown;

            //不添加触摸点击时，没有响应
            numericUpDown.CaptureTouch(e.TouchDevice);

            LocalData.KeyBoard(Application.Current.MainWindow, KeyboardTypeUser.simpleNumber, numericUpDown);
        }
    }

    public class LocalData
    {
        #region 输入法键盘
        static PopupUser g_popup = new PopupUser();
        /// <summary>
        /// 显示输入法键盘
        /// </summary>
        /// <param name="_win"></param>
        /// <param name="_type"></param>
        /// <param name="_element">输入中文的控件</param>
        /// <returns></returns>
        public static PopupUser KeyBoard(Window _win, KeyboardTypeUser _type = KeyboardTypeUser.none, UIElement _element = null)
        {
            if (_type == KeyboardTypeUser.none)
            {
                _type = KeyboardTypeUser.china;
            }


            g_popup.AllowsTransparency = true;
            g_popup.ShowKeyboard(_type, _element);
            g_popup.PopupAnimation = PopupAnimation.Slide;
            g_popup.Placement = PlacementMode.Relative;
            if (!g_popup.IsOpen)
            {
                if (_win.ActualWidth > 0)
                {
                    g_popup.HorizontalOffset = (_win.ActualWidth - g_popup.Width) / 2;
                }

                if (_win.ActualHeight > 400)
                {
                    g_popup.VerticalOffset = (_win.ActualHeight - g_popup.MinHeight);
                }
                else
                {
                    g_popup.VerticalOffset = 390;
                }
            }


            g_popup.PlacementTarget = _win;   //表示Popup控件的放置的位置依赖的对象
            g_popup.IsOpen = true;

            return g_popup;
        }
        #endregion
    }
}
