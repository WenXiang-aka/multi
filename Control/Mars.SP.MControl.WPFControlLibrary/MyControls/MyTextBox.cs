using com.xsw.Keyboard;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class MyTextBox : TextBox
    {
        public MyTextBox()
        {
            this.PreviewTouchUp -= MyTextBox_PreviewTouchUp;
            this.PreviewTouchUp += MyTextBox_PreviewTouchUp;
            //this.PreviewMouseLeftButtonDown += MyTextBox_PreviewMouseLeftButtonDown;
        }

        private void MyTextBox_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Debug.WriteLine("1");
            TextBox textBox = sender as TextBox;
            LocalData.KeyBoard(Application.Current.MainWindow, KeyboardTypeUser.english, textBox);
        }

        private void MyTextBox_PreviewTouchUp(object sender, System.Windows.Input.TouchEventArgs e)
        {
            Debug.WriteLine("1");
            TextBox  textBox = sender as TextBox;

            //不添加触摸点击时，没有响应
            textBox.CaptureTouch(e.TouchDevice);

            LocalData.KeyBoard(Application.Current.MainWindow, KeyboardTypeUser.english, textBox);
        }
    }
}
