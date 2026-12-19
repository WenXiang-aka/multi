using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.xsw.Keyboard
{
    /// <summary>
    /// 说明：线程操作类
    /// 日期：2017-8-18
    /// </summary>
    public static class ThreadHelp
    {
        #region WPF多线程调用控件的公共方法
        /// <summary>
        /// WPF多线程调用控件的公共方法
        /// </summary>
        /// <param name="_ctl">控件</param>
        /// <param name="_action">要执行的委托</param>
        /// <param name="_priority"></param>
        public static void InvokeIfNeeded(this System.Windows.Threading.DispatcherObject _ctl,
            Action _action)
        {
            if (System.Threading.Thread.CurrentThread != _ctl.Dispatcher.Thread)
            {
                _ctl.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal, _action);
            }
            else
            {
                _action();
            }
        }
        /// <summary>
        /// WPF多线程调用控件的公共方法
        /// </summary>
        /// <param name="_ctl">控件</param>
        /// <param name="_action">要执行的委托</param>
        /// <param name="_priority"></param>
        public static void InvokeIfNeeded(this System.Windows.Threading.DispatcherObject _ctl,
            Action _action,
            System.Windows.Threading.DispatcherPriority _priority)
        {
            if (System.Threading.Thread.CurrentThread != _ctl.Dispatcher.Thread)
            {
                _ctl.Dispatcher.Invoke(_priority, _action);
            }
            else
            {
                _action();
            }
        }
        /// <summary>
        /// WPF多线程调用控件的公共方法
        /// </summary>
        /// <typeparam name="T">传入的数据类型</typeparam>
        /// <param name="_ctl">控件</param>
        /// <param name="_action">要执行的委托</param>
        /// <param name="_priority"></param>
        /// <param name="_args">传入的数据</param>
        public static void InvokeIfNeeded<T>(this System.Windows.Threading.DispatcherObject _ctl,
            Action<T> _action,
            System.Windows.Threading.DispatcherPriority _priority,
            T _args)
        {
            if (System.Threading.Thread.CurrentThread != _ctl.Dispatcher.Thread)
            {
                _ctl.Dispatcher.Invoke(_priority, _action, _args);
            }
            else
            {
                _action(_args);
            }
        }
        #endregion

        #region int转时间，返回字符串
        /// <summary>
        /// int转时间，返回字符串格式为：HH:mm:ss
        /// </summary>
        /// <returns>时间格式为：HH:mm:ss</returns>
        public static string IntToTimeString(int _seconds)
        {
            StringBuilder strBuilder = new StringBuilder();
            if (_seconds > 0)
            {
                int h = _seconds / 3600;//小时
                int m = (_seconds - h * 3600) / 60;//分钟
                int s = (_seconds - h * 3600 - m * 60);//秒
                strBuilder.Append(h < 10 ? "0" + h.ToString() : h.ToString());
                strBuilder.Append(":");
                strBuilder.Append(IntToTimeOfMMSS(_seconds - h * 3600));
            }
            return strBuilder.ToString();
        }
        /// <summary>
        /// int转时间，返回字符串格式为：mm:ss
        /// </summary>
        /// <returns>时间格式为：mm:ss</returns>
        public static string IntToTimeOfMMSS(int _seconds)
        {
            StringBuilder strBuilder = new StringBuilder();
            if (_seconds > 0)
            {
                int h = _seconds / 3600;//小时
                int m = (_seconds - h * 3600) / 60;//分钟
                int s = (_seconds - h * 3600 - m * 60);//秒
                strBuilder.Append(m < 10 ? "0" + m.ToString() : m.ToString());
                strBuilder.Append(":");
                strBuilder.Append(s < 10 ? "0" + s.ToString() : s.ToString());
            }
            else
            {
                strBuilder.Append("00:00");
            }
            return strBuilder.ToString();
        }
        #endregion
    }
}
