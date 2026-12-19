/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  LogEntry
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/4 10:37:00
 * 更新时间 :  2025/9/4 10:37:00
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class LogEntryCollection
    {
        public string Name { get; set; }
        public ObservableCollection<LogEntry> Entries { get; set; } = new ObservableCollection<LogEntry>();

        public int MaxEntries { get; set; } = 1000; // 最大日志条数

        // 添加日志方法
        public void AddLog(string message, LogLevel level)
        {
            if (this.Entries.Count >= MaxEntries)
            {
                while ((this.Entries.Count - MaxEntries) == 0)
                {
                    Application.Current.Dispatcher.Invoke(() => this.Entries.RemoveAt(0)); // 超过最大条数时，移除最早的日志
                }
            }
                
            Brush color =  Brushes.Black;
            switch (level)
            {
                case LogLevel.Warning:
                    color = WarningColor;
                    break;
                case LogLevel.Error:
                    color = ErrorColor;
                    break;
                default:
                    color = InfoColor;
                    break;
            }

           Application.Current?.Dispatcher.Invoke(()=> Entries.Add(new LogEntry { Message = $"{DateTime.Now.ToString("HH:mm:ss:f")}: {message}", Color = color }));
        }

        public void ClearLog()
        {
            Application.Current.Dispatcher.Invoke(() => Entries.Clear());
        }

        public void AddInfo(string message)
        {
            AddLog(message, LogLevel.Info);
        }

        public void AddWarning(string message)
        {
            AddLog(message, LogLevel.Warning);
        }

     
        public void AddError(string message)
        {
            AddLog(message, LogLevel.Error);
        }
       

        public static readonly Brush InfoColor = Brushes.Black;
        public static readonly Brush WarningColor = Brushes.Orange;
        public static readonly Brush ErrorColor = Brushes.Red;

    }

    public class LogEntry
    {
        public string Message { get; set; }
        public Brush Color { get; set; } // 根据级别设置颜色
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error,
    }
}