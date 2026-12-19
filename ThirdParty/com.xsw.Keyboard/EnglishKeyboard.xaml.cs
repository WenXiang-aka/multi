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
using System.Windows.Threading;

namespace com.xsw.Keyboard
{
    /// <summary>
    /// 英文输入法键盘
    /// 陈玉
    /// 2019-2-18
    /// </summary>
    public partial class EnglishKeyboard : UserControl
    {
        //public delegate void RecvDataEventHandler(object sender, int nDig);
        //public event RecvDataEventHandler RecvData;
        /// <summary>
        /// 是否大写
        /// </summary>
        private bool g_isUpper = false;
        /// <summary>
        /// 更改输入使用的事件
        /// </summary>
        public event ChangeLanguageHandler ChangeLanguageEvent;
        public EnglishKeyboard()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ChangeLanguage();
        }

        #region 属性
        private bool _EnglishOnly = false;
        /// <summary>
        /// 只能输入英文
        /// </summary>
        public bool EnglishOnly
        {
            get
            {
                return _EnglishOnly;
            }

            set
            {
                _EnglishOnly = value;
                ChangeLanguage();
            }
        }

        #endregion

        #region 是否可以切换中文
        /// <summary>
        /// 是否可以切换中文
        /// </summary>
        private void ChangeLanguage()
        {
            this.btChina.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    string imageUri = "pack://application:,,,/com.xsw.Keyboard;component/Resources/forbidChange.png";
                    if (_EnglishOnly)
                    {
                        this.btChina.IsEnabled = false;
                        imageUri = "pack://application:,,,/com.xsw.Keyboard;component/Resources/forbidChange.png";
                    }
                    else
                    {
                        this.btChina.IsEnabled = true;
                        imageUri = "pack://application:,,,/com.xsw.Keyboard;component/Resources/english.png";
                    }
                    ImageBrush ib = new ImageBrush();
                    ib.ImageSource = new BitmapImage(new Uri(imageUri, UriKind.Absolute));
                    ib.Stretch = Stretch.Uniform;
                    ib.Viewbox = new Rect(0, -0.09, 1, 1.16);
                    this.btChina.Background = ib;
                }
                catch
                {
                }
            }), DispatcherPriority.Input);
        }
        #endregion
        //数字
        private void button_Click(object sender, RoutedEventArgs e)
        {
            RepeatButton bt = sender as RepeatButton;
            if (bt != null)
            {
                KeyboardUser.Type(bt.Content.ToString());
            }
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

        #region 大写
        private void btCapsLock_Click(object sender, RoutedEventArgs e)
        {
            string imageUri = "capsLock1.png";
            if (!g_isUpper)
            {
                g_isUpper = true;
                imageUri = "capsLock2.png";
            }
            else
            {
                g_isUpper = false;
                imageUri = "capsLock1.png";
            }

            #region 修改按钮背景
            imageUri = string.Format("pack://application:,,,/com.xsw.Keyboard;component/Resources/{0}", imageUri);
            ImageBrush ib = new ImageBrush();
            ib.ImageSource = new BitmapImage(new Uri(imageUri, UriKind.Absolute));
            ib.Stretch = Stretch.Uniform;
            ib.Viewbox = new Rect(0, -0.3, 1, 1.6);
            this.btCapsLock.Background = ib;
            #endregion

            #region 改变大小写
            Grid[] gridArray = { this.grid1, this.grid2, this.grid3 };
            RepeatButton tb = null;
            foreach (Grid gd in gridArray)
            {
                foreach (UIElement ue in gd.Children)
                {
                    if (ue is RepeatButton)
                    {
                        try
                        {
                            tb = ue as RepeatButton;
                            if (tb != null && tb.Content != null&&!string.IsNullOrWhiteSpace(tb.Content.ToString()))
                            {
                                if (g_isUpper)
                                {
                                    tb.Content = tb.Content.ToString().ToUpper();
                                }
                                else
                                {
                                    tb.Content = tb.Content.ToString().ToLower();
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            #endregion
        }
        #endregion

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
        //调整中文
        private void btChina_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.china, null);
            }
        }
        //确定
        private void btEnter_Click(object sender, RoutedEventArgs e)
        {
            KeyboardUser.Type(Key.Enter);
        }
        //关闭
        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            if (ChangeLanguageEvent != null)
            {
                ChangeLanguageEvent(KeyboardTypeUser.close, null);
            }
        }

    }
}
