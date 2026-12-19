using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace com.xsw.Keyboard
{
    /// <summary>
    /// 更改输入语言的委托
    /// </summary>
    /// <param name="_type"></param>
    public delegate void ChangeLanguageHandler(KeyboardTypeUser _type, UIElement _element);
    /// <summary>
    /// 键盘的弹出控件
    /// 陈玉
    /// 2019-2-16
    /// </summary>
    public class PopupUser : Popup
    {
        #region 变量
        /// <summary>
        /// 最顶层的输入法类型，用于字母键盘界面跳转
        /// </summary>
        private KeyboardTypeUser g_matherType = KeyboardTypeUser.china;
        ChinaKeyboard g_chinaKeyboard = new Keyboard.ChinaKeyboard();
        EnglishKeyboard g_englishKeyboard = new EnglishKeyboard();
        NumberKeyboard g_numberKeyboard = new NumberKeyboard();
        SymbolKeyboard g_symbolKeyboard = new SymbolKeyboard();
        NumberSimpleKeyboard g_numberSimpleKeyboard = new NumberSimpleKeyboard();

        #endregion
        #region 属性
        KeyboardTypeUser _KeyboardTypeUser = KeyboardTypeUser.china;
        /// <summary>
        /// 显示键盘类型
        /// </summary>
        public KeyboardTypeUser KeyboardType
        {
            get { return _KeyboardTypeUser; }
            set { _KeyboardTypeUser = value; }
        }
        UIElement _TextBoxInput = null;
        /// <summary>
        /// 文本框，中文输入法使用的文本框
        /// </summary>
        public UIElement TextBoxInput
        {
            get
            {
                return _TextBoxInput;
            }

            set
            {
                _TextBoxInput = value;
            }
        }
        #endregion

        #region 构造函数
        public PopupUser()
        {
            this.StaysOpen = true;
            this.PopupAnimation = PopupAnimation.Slide;
            this.AllowsTransparency = true;
            g_chinaKeyboard.ChangeLanguageEvent += ShowKeyboard;
            g_englishKeyboard.ChangeLanguageEvent += ShowKeyboard;
            g_numberKeyboard.ChangeLanguageEvent += ShowKeyboard;
            g_symbolKeyboard.ChangeLanguageEvent += ShowKeyboard;
            g_numberSimpleKeyboard.ChangeLanguageEvent += ShowKeyboard;
            ShowKeyboard();
            this.Closed += PopupUser_Closed;
        }

        private void PopupUser_Closed(object sender, EventArgs e)
        {
            // dynamicGrid?.Children.Clear();

            DependencyObject parent = dynamicGrid.Parent;
            if (parent != null)
            {
                parent.SetValue(ContentPresenter.ContentProperty, null);
            }
        }

        Grid dynamicGrid = new Grid();
        UserControl uc = null;
        Label label = new Label();
        #endregion

        #region 显示键盘
        /// <summary>
        /// 显示键盘
        /// </summary>
        public void ShowKeyboard(KeyboardTypeUser _type = KeyboardTypeUser.none, UIElement _element = null)
        {
            KeyboardTypeUser oldType = _KeyboardTypeUser;//前一个键盘类型，用于数字键盘返回使用
            if (_type == KeyboardTypeUser.none)
            {
                _type = _KeyboardTypeUser;
            }
            else
            {
                _KeyboardTypeUser = _type;
            }
            if (_element != null)
            {
                this._TextBoxInput = _element;
            }
            //UserControl uc = null;
            switch (_type)
            {
                #region 
                case KeyboardTypeUser.china:
                    {
                        g_chinaKeyboard.TextBoxInput = this._TextBoxInput;
                        uc = g_chinaKeyboard;
                        this.Width = g_chinaKeyboard.MinWidth;
                        this.Height = g_chinaKeyboard.MinHeight + 45;
                        g_matherType = KeyboardTypeUser.china;
                        break;
                    }
                case KeyboardTypeUser.english:
                    {
                        this.g_englishKeyboard.EnglishOnly = false;
                        uc = g_englishKeyboard;
                        this.Width = g_englishKeyboard.MinWidth;
                        this.Height = g_englishKeyboard.MinHeight + 45;
                        g_matherType = KeyboardTypeUser.english;
                        break;
                    }
                case KeyboardTypeUser.englishOnly:
                    {
                        this.g_englishKeyboard.EnglishOnly = true;
                        uc = this.g_englishKeyboard;
                        this.Width = g_englishKeyboard.MinWidth;
                        this.Height = g_englishKeyboard.MinHeight + 45;
                        g_matherType = KeyboardTypeUser.englishOnly;
                        break;
                    }
                case KeyboardTypeUser.number:
                    {
                        g_numberKeyboard.ReturnType = g_matherType;
                     
                        uc = g_numberKeyboard;
                        this.Width = g_numberKeyboard.MinWidth;
                        this.Height = g_numberKeyboard.MinHeight + 45;
                        break;
                    }
                case KeyboardTypeUser.simpleNumber:
                    {
                        g_numberKeyboard.ReturnType = g_matherType;
                        uc = g_numberSimpleKeyboard;
                        this.Width = g_numberSimpleKeyboard.MinWidth;
                        this.Height = g_numberSimpleKeyboard.MinHeight + 45;
                        break;
                    }
                case KeyboardTypeUser.symbol:
                    {
                        g_symbolKeyboard.ReturnType = oldType;
                        uc = g_symbolKeyboard;
                        this.Width = g_symbolKeyboard.MinWidth;
                        this.Height = g_symbolKeyboard.MinHeight + 45;
                        break;
                    }
                case KeyboardTypeUser.close:
                    {
                        this.IsOpen = false;
                        break;
                    }
                default:
                    {
                        //ChinaKeyboard nk = new Keyboard.ChinaKeyboard();
                        //nk.ChangeLanguageEvent += ShowKeyboard;
                        g_chinaKeyboard.TextBoxInput = this._TextBoxInput;
                        uc = g_chinaKeyboard;
                        g_matherType = KeyboardTypeUser.china;
                        break;
                    }
                    #endregion
            }
            if (uc != null)
            {
                Grid dynamicGrid = new Grid();
                dynamicGrid.Background = Brushes.LightGray; // 可选：设置背景色以便观察
                dynamicGrid.HorizontalAlignment = HorizontalAlignment.Center;
                dynamicGrid.VerticalAlignment = VerticalAlignment.Bottom;
                //dynamicGrid.ShowGridLines = true; // 可选：显示网格线，便于调试布局
                //                                  // 添加行定义，设置高度为自动或均分
                dynamicGrid.RowDefinitions.Add(new RowDefinition()
                {
                    Height = new GridLength(40) // 行高平均分配可用空间
                                                // 也可以使用 GridLength.Auto 根据内容自适应
                });

                dynamicGrid.RowDefinitions.Add(new RowDefinition()
                {
                    Height = new GridLength(1, GridUnitType.Star) // 行高平均分配可用空间
                                                                  // 也可以使用 GridLength.Auto 根据内容自适应
                });




                label.Content = $"键盘输入";

                label.Margin = new Thickness(5); // 设置边距
                label.TouchDown -= Label_TouchDown;
                label.TouchDown += Label_TouchDown;
                label.PreviewMouseLeftButtonDown += Label_PreviewMouseLeftButtonDown; 
                label.PreviewMouseLeftButtonDown += Label_PreviewMouseLeftButtonDown;
                // 关键：设置按钮所在的行 (0 代表第一行，1 代表第二行)
                Grid.SetRow(label, 0);
                ReleaseParantRelation(label);
                dynamicGrid.Children.Add(label);

                uc.Margin = new System.Windows.Thickness(0);
                uc.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                uc.VerticalAlignment = System.Windows.VerticalAlignment.Bottom;
                Grid.SetRow(uc, 1);
                ReleaseParantRelation(uc);
                dynamicGrid.Children.Add(uc);
                this.Child = dynamicGrid;

            }
        }

        private void Label_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MovePopup();
        }

        private void Label_TouchDown(object sender, TouchEventArgs e)
        {
            MovePopup();
        }

        private void ReleaseParantRelation(FrameworkElement uc)
        {
            // 将按钮添加到 Grid 的子控件集合中
            if (uc.Parent != null)
            {
                // 获取当前的父元素
                var parent = uc.Parent;

                // 根据父容器的具体类型进行移除操作
                if (parent is Panel panel)
                {
                    // 如果父容器是 Panel（如 Grid, StackPanel），从其 Children 中移除
                    panel.Children.Remove(uc);
                }
                else if (parent is ContentControl contentControl)
                {
                    // 如果父容器是 ContentControl（如 Button, Window），将其 Content 置空
                    if (contentControl.Content == uc)
                    {
                        contentControl.Content = null;
                    }
                } // 还可以检查其他类型的父容器，如 Decorator (Border) 等
            }
        }

        private static void MovePopup()
        {
            // 获取当前鼠标光标在屏幕上的位置
            POINT curPos;
            GetCursorPos(out curPos);

            // 获取当前鼠标位置下方的窗口句柄（通常就是你的 Popup）
            IntPtr hWndPopup = WindowFromPoint(curPos);

            // 释放当前的鼠标捕获，为系统接管拖动做准备
            ReleaseCapture();

            // 向 Popup 窗口发送消息，模拟在其标题栏上按下了鼠标左键
            // 系统收到此消息后，便会开始拖动这个窗口
            SendMessage(hWndPopup, WM_NCLBUTTONDOWN, (IntPtr)HT_CAPTION, IntPtr.Zero);
        }




        // 导入必要的 Windows API 函数
        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT Point);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        // 定义结构体，用于表示屏幕上的点（坐标）
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        // 定义 Windows 消息常量
        public const int WM_NCLBUTTONDOWN = 0x00A1;
        public const int HT_CAPTION = 0x0002; // 表示标题栏

      
        #endregion
    }
    /// <summary>
    /// 键盘类型
    /// </summary>
    public enum KeyboardTypeUser
    {
        //none
        none = 0,
        //中文
        china = 1,
        //英文
        english = 2,
        //英文,只能输入英文，不能切换中文
        englishOnly = 3,
        //数字
        number = 4,
        //符号
        symbol = 5,
        simpleNumber=6,
        //关闭
        close
    }
}
