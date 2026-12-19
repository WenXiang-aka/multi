/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  MessageBoxHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/11 11:06:24
 * 更新时间 :  2025/8/11 11:06:24
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class MessageBoxHelper
    {

        private static void DispatcherInvoke(Func<System.Windows.MessageBoxResult> func)
        {
            if (Application.Current.Dispatcher.CheckAccess())
            {
                func.Invoke();
            }
            else
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    func.Invoke();
                });
            }
        }
        public static void ShowMessage(string message, string title = "提示")
        {
            DispatcherInvoke(() => MessageBox.Show(message, title));
        }


        public static bool ShowYesNo(string message, string title = "提示")
        {
            MessageBoxResult result = MessageBoxResult.No;
            if (Application.Current.Dispatcher.CheckAccess())
            {
                 result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);
                return result == System.Windows.MessageBoxResult.Yes;
            }
            else
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                     result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);
                    return result == System.Windows.MessageBoxResult.Yes;
                });
            }

            return result == System.Windows.MessageBoxResult.Yes;
        }

        public static bool ShowYesNo(string message, Func<bool> func, string title = "提示")
        {
            MessageBoxResult result = MessageBoxResult.None;
            if (func?.Invoke() != true)
            {
                if (Application.Current.Dispatcher.CheckAccess())
                {
                    result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);

                }
                else
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);
                    });
                }

                if (result == System.Windows.MessageBoxResult.Yes)
                    return ShowYesNo(message, func, title);
                else
                    return false;
            }
            else
                return true;


            //return result == System.Windows.MessageBoxResult.Yes;
        }

        public static bool ShowYesNo(string message, Func<bool> func, ref bool funcResult, Action<string> action = null, string title = "提示")
        {
            MessageBoxResult result = MessageBoxResult.None;
            funcResult = (bool)func?.Invoke();
            if (funcResult != true)
            {
                action?.Invoke(message);
                if (Application.Current.Dispatcher.CheckAccess())
                {
                    result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);

                }
                else
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        result = System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.YesNo);
                    });
                }

                if (result == System.Windows.MessageBoxResult.Yes)
                    return ShowYesNo(message, func, ref funcResult, action, title);
                else
                    return false;
            }
            else
                return true;


            //return result == System.Windows.MessageBoxResult.Yes;
        }

        public static void ShowError(string message, string title = "错误")
        {
            DispatcherInvoke(() => MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error));
        }
    }
}