/************************************************************************
 * 项目名称 :  Mars.SP.MControl
 * 项目描述 :     
 * 类 名 称 :  ErrorProcessHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/25 10:45:28
 * 更新时间 :  2025/6/25 10:45:28
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Mars.SP.MControl
{
    public class ErrorProcessHelper
    {
        public static void CatchAndShowMessage(Action action)
        {
            try
            {
                action?.Invoke();
            }
            catch (Exception ex)
            {
                string msg = $"{ex?.Message}{ex.InnerException?.Message}";
                Debug.WriteLine(msg);
                LogHelper.LogError(msg);
            }
        }

        public static void CatchAndShowMessage(Action action, string message = "", bool isShowMessage = false)
		{
			try
			{
				action?.Invoke();
			}
			catch (Exception ex)
			{
				string msg = $"{message}{ex?.Message}{ex.InnerException?.Message}";
				Debug.WriteLine(msg);
				if (isShowMessage) Application.Current.Dispatcher.Invoke(()=> MessageBox.Show(msg));
                LogHelper.LogError(msg);
			}
		}

        public static void CatchAndShowMessage(Action action, Action actionEx, Action actionfinally, string message = "", bool isShowMessage = false)
        {
            try
            {
                action?.Invoke();
            }
            catch (Exception ex)
            {
                string msg = $"{message}{ex?.Message}{ex.InnerException?.Message}";
                Debug.WriteLine(msg);
                if (isShowMessage) Application.Current.Dispatcher.Invoke(() => MessageBox.Show(msg));
                LogHelper.LogError(msg);
                actionEx?.Invoke();
            }
            finally
            {
                actionfinally?.Invoke();
            }
        }

        public static void CatchAndShowResultMessage(Func<bool> func, string message = "", bool isShowMessage = false)
        {
            try
            {
               bool rtn = func?.Invoke() ?? false;
                string isOKMsg = rtn ? "成功" : "失败";
                //if (rtn)
                {
                    if (isShowMessage) Application.Current.Dispatcher.Invoke(() => MessageBox.Show($"{message}执行{isOKMsg}!"));
                }
            }
            catch (Exception ex)
            {
                string msg = $"{message}{ex?.Message}{ex.InnerException?.Message}";
                Debug.WriteLine(msg);
                if (isShowMessage) Application.Current.Dispatcher.Invoke(() => MessageBox.Show(msg));
            }
        }

        public static void AsynCatchAndShowMessage(Action action, string message = "")
		{
            Task.Run(() =>
            {
                CatchAndShowMessage(action, message,true);
                //try
                //{
                //    action?.Invoke();
                //}
                //catch (Exception ex)
                //{
                //    string msg = $"{message}{ex.Message}";
                //    Debug.WriteLine(msg);
                //    Application.Current.Dispatcher.Invoke(() => MessageBox.Show(msg));
                //}
            });
        }

        public static void AsynCatchAndShowResultMessage(Func<bool> func, string message = "", bool isShowMessage = false)
        {
            Task.Run(() =>
            {
                CatchAndShowResultMessage(func, message, isShowMessage);

            });
        }

        public static void AsynCatchAndShowMessage(Action action, Action actionEx, Action actionfinally, string message = "")
        {
            Task.Run(() =>
            {
                CatchAndShowMessage(action, actionEx, actionfinally, message, true);
            });
        }

        public static void ShowMessageBox(string msg)
        {
             Application.Current.Dispatcher.Invoke(() => MessageBox.Show(msg));
        }
    }
}