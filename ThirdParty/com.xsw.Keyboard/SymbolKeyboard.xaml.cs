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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace com.xsw.Keyboard
{
    /// <summary>
    /// NumericKeyboard.xaml 的交互逻辑
    /// </summary>
    public partial class SymbolKeyboard : UserControl
    {
        #region 符号数组
        private string[] g_symbolArray = {".",
                                          "@",
                                          "~",
                                          "-",
                                          ",",
                                          ":",
                                          "*",
                                          "?",
                                          "!",
                                          "_",
                                          "#",
                                          "/",
                                          "=",
                                          "+",
                                          "$",
                                          "&",
                                          "^",
                                          ";",
                                          "%",
                                          "…",
                                          "(",
                                          ")",
                                          "\\",
                                          "..",
                                          "<",
                                          ">",
                                          "|",
                                          "￥",
                                          "[",
                                          "]",
                                          "\"",
                                          "{",
                                          "}",
                                          "-",
                                          "\'"
                                          };
        #endregion

        #region 字符按钮数组
        private RepeatButton[] g_btArray = { };
        #endregion

        /// <summary>
        /// 当前页码，从0开始
        /// </summary>
        int g_currentPage = 0;
        /// <summary>
        /// 总页数
        /// </summary>
        int g_allPage = 0;
        /// <summary>
        /// 更改输入使用的事件
        /// </summary>
        public event ChangeLanguageHandler ChangeLanguageEvent;
        #region 属性
        KeyboardTypeUser _ReturnType = KeyboardTypeUser.none;
        /// <summary>
        /// 返回的输入法类型
        /// </summary>
        public KeyboardTypeUser ReturnType
        {
            get { return _ReturnType; }
            set
            {
                _ReturnType = value;
            }
        }
        #endregion

        public SymbolKeyboard()
        {
            InitializeComponent();
            #region 初始化按钮数组
            g_btArray = new RepeatButton[]{
                button11,button12,   button13,   button14,
                button21,   button22,   button23,   button24,
                button31,   button32,   button33,   button34,
                button41,   button42,   button43,   button44,
                button51,   button52,   button53,   button54};
            #endregion
            g_allPage = (this.g_symbolArray.Length / this.g_btArray.Length) + 1;
        }

        //数字
        private void button_Click(object sender, RoutedEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                KeyboardUser.Type(bt.Content.ToString());
            }
        }

        #region 功能按钮
        //删除
        private void btBackSpace_Click(object sender, RoutedEventArgs e)
        {
            KeyboardUser.Press(Key.Back);
        }
        //返回
        private void btReturn_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(ReturnType, null);
            }
        }
        //关闭
        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.close, null);
            }
        }
        #endregion

        #region 上一页
        private void btUp_Click(object sender, RoutedEventArgs e)
        {
            if (g_currentPage > 0)
            {
                this.g_currentPage--;
                ShowSymbol();
                ChangeBackground(this.btDown, "pageDown2");
                if (this.g_currentPage == 0)
                {
                    ChangeBackground(this.btUp, "pageUp1");
                }
                else
                {
                    ChangeBackground(this.btUp, "pageUp2");
                }
            }
            else
            {
                ChangeBackground(this.btUp, "pageUp1");
            }
        }
        #endregion

        #region 下一页
        private void btDown_Click(object sender, RoutedEventArgs e)
        {
            if ((g_currentPage + 1) < g_allPage)
            {
                this.g_currentPage++;
                ShowSymbol();
                ChangeBackground(this.btUp, "pageUp2");
                if ((this.g_currentPage + 1) == g_allPage)
                {
                    ChangeBackground(this.btDown, "pageDown1");
                }
                else
                {
                    ChangeBackground(this.btDown, "pageDown2");
                }
            }
            else
            {
                ChangeBackground(this.btDown, "pageDown1");
            }
        }
        #endregion

        #region 显示符号
        /// <summary>
        /// 显示符号
        /// </summary>
        private void ShowSymbol()
        {
            int pageLength = this.g_btArray.Length;
            for (int i = 0; i < pageLength; i++)
            {
                string str = "";
                int index = g_currentPage * pageLength + i;
                if (index < this.g_symbolArray.Length)
                {
                    str = this.g_symbolArray[index];
                }
                this.g_btArray[i].Content = str;
            }
        }
        #endregion

        #region 修改按钮背景
        /// <summary>
        /// 修改按钮背景
        /// </summary>
        /// <param name="_bt"></param>
        /// <param name="_image"></param>
        private void ChangeBackground(RepeatButton _bt, string _image)
        {
            string imageUri = string.Format("pack://application:,,,/com.xsw.Keyboard;component/Resources/{0}.png", _image);
            ImageBrush ib = new ImageBrush();
            ib.ImageSource = new BitmapImage(new Uri(imageUri, UriKind.Absolute));
            ib.Stretch = Stretch.Uniform;
            ib.Viewbox = new Rect(0, -0.18, 1, 1.3);
            _bt.Background = ib;
        }
        #endregion
    }
}
