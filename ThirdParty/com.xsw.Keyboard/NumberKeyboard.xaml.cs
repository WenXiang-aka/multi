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
    public partial class NumberKeyboard : UserControl
    {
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

        public NumberKeyboard()
        {
            InitializeComponent();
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
        //确认
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            KeyboardUser.Type(Key.Enter);
        }
        //空格
        private void btSpace_Click(object sender, RoutedEventArgs e)
        {
            KeyboardUser.Type(Key.Space);
        }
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
        //符号
        private void btSymbol_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.symbol, null);
            }
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.close, null);
            }
        }

        private void button1_TouchDown(object sender, TouchEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                KeyboardUser.Type(bt.Content.ToString());
            }
        }
    }
}
