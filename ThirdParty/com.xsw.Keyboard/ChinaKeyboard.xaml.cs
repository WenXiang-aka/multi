using com.xsw.Keyboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Input.Test;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace com.xsw.Keyboard
{
    /// <summary>
    /// 中文输入法键盘
    /// 陈玉
    /// 2019-2-18
    /// </summary>
    public partial class ChinaKeyboard : UserControl
    {
        #region 变量
        /// <summary>
        /// 中文字的长度
        /// </summary>
        int g_chinaCharLength = 42;
        #endregion

        #region 属性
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

        /// <summary>
        /// 更改输入使用的事件
        /// </summary>
        public event ChangeLanguageHandler ChangeLanguageEvent;
        //public static readonly DependencyProperty ValueProperty =
        //    DependencyProperty.Register("Value", typeof(int), typeof(NumberKeyboard), new UIPropertyMetadata(0));
        //public int Value
        //{
        //    get { return (int)GetValue(ValueProperty); }
        //    set { SetValue(ValueProperty, value); }
        //}

        //public static readonly DependencyProperty IsCheckedProperty =
        //    DependencyProperty.Register("IsChecked", typeof(bool), typeof(NumberKeyboard), new UIPropertyMetadata(false));
        //public bool IsChecked
        //{
        //    get { return (bool)GetValue(IsCheckedProperty); }
        //    set { SetValue(IsCheckedProperty, value); }
        //}

        #endregion

        #region 构造函数、Load
        public ChinaKeyboard()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            FindChina("");
        }
        #endregion

        #region 字母按钮事件button_Click
        //数字
        private void button_Click(object sender, RoutedEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                string content = bt.Content.ToString().ToLower();
                //KeyboardUser.Type(content);
                FindChina(this.tbZhiMu.Text + content);
            }
        }
        #endregion

        #region 逗号、句号、空格
        //逗号
        private void buttonDit_Click(object sender, RoutedEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                SendToUIThread(this._TextBoxInput, "，");//在“textBox”控件上输入中文
                //KeyboardUser.Type(",");
            }
        }
        //句号
        private void btFullStop_Click(object sender, RoutedEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                SendToUIThread(this._TextBoxInput, "。");//在“textBox”控件上输入中文
                //KeyboardUser.Type(".");
            }
        }
        //空格
        private void btSpace_Click(object sender, RoutedEventArgs e)
        {
            SendToUIThread(this._TextBoxInput, " ");//在“textBox”控件上输入中文
            //KeyboardUser.Type(Key.Space);
        }
        #endregion
        #region 关闭、数字、符号、切换英文输入
        //关闭
        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.close, null);
            }
        }
        //数字
        private void btNumber_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.number, null);
            }
        }
        //符号
        private void btSymbol_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.symbol, null);
            }
        }
        //切换英文输入
        private void btChina_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.english, null);
            }
        }
        #endregion

        #region 删除
        private void btBackSpace_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.tbZhiMu.Text))
            {
                string str = this.tbZhiMu.Text.Trim();
                FindChina(str.Substring(0, str.Length - 1));
            }
            else
            {
                KeyboardUser.Press(Key.Back);
                //SendToUI(this._TextBoxInput, "{BACKSPACE}");
            }
        }
        #endregion

        #region 确定
        private void btEnter_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(this.tbZhiMu.Text))
            {
                KeyboardUser.Type(this.tbZhiMu.Text.Trim());
                FindChina("");
            }
            else
            {
                KeyboardUser.Type(Key.Enter);
                //SendToUI(this._TextBoxInput, "{ENTER}");
            }
        }
        #endregion

        #region 测试按钮
        private void btFenCi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string str = "";
                str += "HorizontalOffset:" + this.popupZhiMu.HorizontalOffset;
                str += "\r\n";
                str += "VerticalOffset:" + this.popupZhiMu.VerticalOffset;
                str += "\r\n";
                str += "Placement:" + this.popupZhiMu.Placement.ToString();
                MessageBox.Show(str);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        private void tbRsult_MouseUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                TextBlock tb = sender as TextBlock;
                if (!string.IsNullOrWhiteSpace(tb.Text))
                {
                    SendToUIThread(this._TextBoxInput, tb.Text);//在“textBox”控件上输入中文
                    FindChina("");
                }
            }
            catch
            {
            }
        }

        #region 发送按键消息
        /// <summary>
        /// 发送字符串
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        private void SendToUIThread(UIElement element, string text)
        {
            if (element != null)
            {
                element.Dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        SendKeys.SendInput(element, text);
                        element.Focus();//把焦点定位到控件上，才能使用Key命令
                    }
                    catch
                    {
                    }
                }), DispatcherPriority.Input);
            }
        }
        /// <summary>
        /// 发送按键Key
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        private void SendToUI(UIElement element, string text)
        {
            if (element != null)
            {
                element.Dispatcher.BeginInvoke(new Action(() =>
                {
                    try
                    {
                        SendKeys.Send(element, text);
                    }
                    catch
                    {
                    }
                }), DispatcherPriority.Input);
            }
        }
        #endregion

        #region 查找中文-FindChina(string _py)
        /// <summary>
        /// 查找中文,
        /// </summary>
        /// <param name="_py">添加的字母</param>
        private void FindChina(string _py)
        {
            this.tbZhiMu.Text = _py;
            if (!string.IsNullOrWhiteSpace(this.tbZhiMu.Text))
            {
                this.tbZhiMu.Visibility = Visibility.Visible;
                this.popupZhiMu.IsOpen = true;

                #region 显示中文内容
                Common.getstr = this.tbZhiMu.Text;
                Common.outstr = Common.PY.readWords(Common.getstr);

                if (Common.outstr == null)
                {
                    Common.outstr = Common.getstr;
                }

                Common.maxcount = 17;

                if (Common.outstr != null)
                {
                    Common.contensItems = Common.outstr.Trim().Split(' ');
                    Common.CurrentIndex = -1;
                    Pagechange(2);
                }
                #endregion
            }
            else
            {
                this.tbZhiMu.Visibility = Visibility.Hidden;
                this.popupZhiMu.IsOpen = false;
                this.spResult.Children.Clear();
                ButtonState(1);
            }
        }
        #endregion

        #region 翻页显示内容
        /// <summary>
        /// 翻页显示内容
        /// </summary>
        /// <param name="_index">1-左翻页；2-右翻页</param>
        private void Pagechange(int _index)
        {
            double realWidth = 0;
            int pageCount = this.spResult.Children.Count;
            this.spResult.Children.Clear();
            if (_index == 1)
            {
                #region 左翻页
                Common.CurrentIndex = Common.CurrentIndex - pageCount;
                while (Common.CurrentIndex >= 0 && realWidth < this.svResult.Width && Common.CurrentIndex < Common.contensItems.Length)
                {
                    TextBlock tb = new TextBlock();
                    tb.Text = Common.contensItems[Common.CurrentIndex];
                    tb.MouseUp += tbRsult_MouseUp;
                    tb.Padding = new Thickness(18, 0, 18, 0);
                    tb.FontSize = 37;
                    tb.VerticalAlignment = VerticalAlignment.Center;
                    tb.Width = tb.Text.Length * this.g_chinaCharLength + 36;//计算控件宽度，加上padding
                    realWidth += tb.Width;
                    if (realWidth > this.svResult.Width)
                    {
                        break;
                    }
                    this.spResult.Children.Insert(0, tb);
                    Common.CurrentIndex--;//不用判断是否为0
                }
                Common.CurrentIndex = Common.CurrentIndex + this.spResult.Children.Count;//需要重新设置CurrentIndex，否则右翻页不准确
                #endregion
            }
            else if (_index == 2)
            {
                #region 右翻页
                Common.CurrentIndex++;
                while (Common.CurrentIndex < Common.contensItems.Length && realWidth < this.svResult.Width)
                {
                    TextBlock tb = new TextBlock();
                    tb.Text = Common.contensItems[Common.CurrentIndex];
                    tb.MouseUp += tbRsult_MouseUp;
                    tb.Padding = new Thickness(18, 0, 18, 0);
                    tb.FontSize = 37;
                    tb.VerticalAlignment = VerticalAlignment.Center;
                    tb.Width = tb.Text.Length * this.g_chinaCharLength + 36;//计算控件宽度，加上padding
                    realWidth += tb.Width;
                    if (realWidth > this.svResult.Width)
                    {
                        Common.CurrentIndex--;
                        break;
                    }
                    this.spResult.Children.Add(tb);
                    //判断是否已经是最后一个
                    if (Common.CurrentIndex < Common.contensItems.Length - 1)
                    {
                        Common.CurrentIndex++;
                    }
                    else
                    {
                        break;
                    }
                }
                #endregion
            }
            #region 按钮状态
            //判断是否向右，需要减1
            if (this.spResult.Children.Count < Common.CurrentIndex && Common.CurrentIndex < Common.contensItems.Length - 1)
            {
                ButtonState(3);
            }
            else if (this.spResult.Children.Count < Common.CurrentIndex)
            {
                ButtonState(4);
            }
            else if (Common.CurrentIndex < Common.contensItems.Length - 1)
            {
                ButtonState(2);
            }
            else
            {
                ButtonState(1);
            }
            #endregion
        }
        #endregion

        #region 词组选择翻页
        private void btLeft_Click(object sender, RoutedEventArgs e)
        {
            Pagechange(1);
        }
        private void btRight_Click(object sender, RoutedEventArgs e)
        {
            Pagechange(2);
        }
        #endregion

        #region 按钮状态
        /// <summary>
        /// 按钮状态:1-初始状态；2-右翻页；3-左右翻页；4-左翻页
        /// </summary>
        /// <param name="_state"></param>
        private void ButtonState(int _state)
        {
            switch (_state)
            {
                case 1:
                    {
                        this.btLeft.Visibility = Visibility.Hidden;
                        this.btRight.Visibility = Visibility.Hidden;
                        this.btClose.Visibility = Visibility.Visible;
                        break;
                    }
                case 2:
                    {
                        this.btLeft.Visibility = Visibility.Hidden;
                        this.btRight.Visibility = Visibility.Visible;
                        this.btClose.Visibility = Visibility.Hidden;
                        break;
                    }
                case 3:
                    {
                        this.btLeft.Visibility = Visibility.Visible;
                        Grid.SetColumn(this.btLeft, 1);
                        this.btRight.Visibility = Visibility.Visible;
                        this.btClose.Visibility = Visibility.Hidden;
                        break;
                    }
                case 4:
                    {
                        this.btLeft.Visibility = Visibility.Visible;
                        Grid.SetColumn(this.btLeft, 2);
                        this.btRight.Visibility = Visibility.Hidden;
                        this.btClose.Visibility = Visibility.Hidden;
                        break;
                    }
                default: { break; }
            }
        }
        #endregion

    }
}
