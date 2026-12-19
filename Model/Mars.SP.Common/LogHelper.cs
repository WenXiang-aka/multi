
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mars.SP.Common
{
    /// <summary>
    /// 写日志类
    /// </summary>
    public class LogHelper
    {
        #region 字段
        public static string Path = @"D:\SScionLog\"; //ConfigurationManager.AppSettings["LogPath"];
        public static int fileSize = 20 * 1024 * 1024; //日志分隔文件大小20M
        private static ConcurrentQueue<Tuple<string, DateTime, LogType, bool>> queue = new ConcurrentQueue<Tuple<string, DateTime, LogType, bool>>();
        public static event Action<LogType, string> LogInfoEvent;
        #endregion

        #region 构造函数
        static LogHelper()
        {
            Task.Factory.StartNew(new Action(delegate ()
            {
                Tuple<string, DateTime, LogType, bool> tuple;
                string item;

                try
                {
                    while (true)
                    {
                        Dictionary<LogType, StringBuilder> logs = new Dictionary<LogType, StringBuilder>();
                        while (queue.TryDequeue(out tuple))
                        {
                            if (!logs.ContainsKey(tuple.Item3)) logs.Add(tuple.Item3, new StringBuilder());

                            if (!tuple.Item4) item = string.Format(@"{0} {1}", tuple.Item2.ToString("yyyy-MM-dd HH:mm:ss.fff"), tuple.Item1);
                            else item = tuple.Item1;
                            logs[tuple.Item3].AppendFormat("\r\n{0}", item);
                        }

                        if (logs.Count > 0)
                        {
                            Stopwatch stopwatch = Stopwatch.StartNew();
                            stopwatch.Start();

                            //如果写log效率不够是可以使用并行操作
                            //Parallel.ForEach(logs,(s)=>
                            //{
                            //    if (s.Value.Length > 0) WriteFile(s.Value.ToString(2, s.Value.Length - 2), CreateMWLogPath(s.Key));
                            //});


                            // Replace the problematic line with the following code block:
                            foreach (var s in logs)
                            {
                                // Length - 2 去除多添加的\r\n
                                if (s.Value.Length > 0) WriteFile(s.Value.ToString(2, s.Value.Length - 2), CreateMWLogPath(s.Key));
                            }

                            stopwatch.Stop();
                            int a = 0;
                            // Replace the problematic line with the following code block:
                            foreach (var s in logs)
                            {
                                a += s.Value.Length;
                            }
                            
                            logs.ToList().ForEach(s => { a += s.Value.Length; });
                            //Debug.WriteLine($"共：{a} 数据，耗时{stopwatch.ElapsedMilliseconds}");
                        }

                        Thread.Sleep(100);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }

            }));
        }
        #endregion

        #region 写文件
        /// <summary>
        /// 写文件
        /// </summary>
        public static void WriteFile(string log, string path,bool iscreate=false)
        {
            try
            {
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(path)))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                }

                if (!File.Exists(path)||iscreate)
                {
                    using (FileStream fs = new FileStream(path, FileMode.Create)) { fs.Close(); }
                }

                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine(log);
                        sw.Flush();
                    }
                    fs.Close();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// 写文件
        /// </summary>
        public static void WriteFile( List<string> logs, string path, bool iscreate = false)
        {
            try
            {
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(path)))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                }

                if (!File.Exists(path) || iscreate)
                {
                    using (FileStream fs = new FileStream(path, FileMode.Create)) { fs.Close(); }
                }

                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs,Encoding.UTF8))
                    {
                        for (int i = 0; i < logs.Count; i++)
                        {
                            sw.WriteLine(logs[i]);
                        }
                       
                        sw.Flush();
                    }
                    fs.Close();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }


        public static void WriteFileTime(string log, string path, ProcessStep step)
        {
            try
            {
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(path)))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                }

                if (!File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Create)) { fs.Close(); }
                }

                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine($"{DateTime.Now.ToString()}[{step.ToString()}]:{log}");
                        sw.Flush();
                    }
                    fs.Close();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public static void WriteFileTime(string log,ProcessStep step)
        {
            try
            {
                // var path=$@"{Path}{DateTime.Now.ToString("yyyyMMdd")}\Glass\#{LogManager.GlassSN}#{DateTime.Now.ToString("HH- mm- ss")}\";
                var path = "";//FilePathManager.GetBondingLogDir();
                if (!Directory.Exists(System.IO.Path.GetDirectoryName(path)))
                {
                    Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                }
                path += "Step.log";
                if (!File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Create)) { fs.Close(); }
                }

                using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
                {
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine($"{DateTime.Now.ToString("HH:mm:ss:fff")},{step.ToString()},{log}");
                        sw.Flush();
                    }
                    fs.Close();
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
        #endregion

        #region 生成日志文件路径
        /// <summary>
        /// 生成日志文件路径
        /// </summary>
        public static string CreateLogPath()
        {
            int index = 0;
            string logPath;
            bool bl = true;
            do
            {
                index++;
                logPath = System.IO.Path.Combine(Path, "Log" + DateTime.Now.ToString("yyyyMMdd") + (index == 1 ? "" : "_" + index.ToString()) + ".txt");
                if (File.Exists(logPath))
                {
                    FileInfo fileInfo = new FileInfo(logPath);
                    if (fileInfo.Length < fileSize)
                    {
                        bl = false;
                    }
                }
                else
                {
                    bl = false;
                }
            } while (bl);

            return logPath;
        }

        public static string CreateMWLogPath(LogType logType)
        {
            int index = 0;
            string logPath;
            bool bl = true;
            string fileName = $"{logType}.log";
            do
            {
                index++;
                logPath = System.IO.Path.Combine(Path, DateTime.Now.ToString("yyyyMMdd"),
                    LogManager.GetLogFileNameByType(logType), fileName);
                if (File.Exists(logPath))
                {
                    FileInfo fileInfo = new FileInfo(logPath);
                    if (fileInfo.Length < fileSize)
                    {
                        bl = false;
                    }
                    else
                    {
                        fileName = $"{logType}_{index}.log";
                    }
                }
                else
                {
                    bl = false;
                }
            } while (bl);

            return logPath;
        }
        #endregion

        #region 写错误日志
        /// <summary>
        /// 写错误日志
        /// </summary>
        public static void LogError(string log)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>("[Error] " + log, DateTime.Now, LogType.Error, true));
        }
        #endregion

        public static void LogWarning(string log)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>($"[{LogType.Warning}]" + log, DateTime.Now, LogType.Warning, true));
        }

        #region 写操作日志
        /// <summary>
        /// 写操作日志
        /// </summary>
        public static void LogInfo(string log)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>("[Info]  " + log, DateTime.Now, LogType.Info, false));
        }
        public static void Log(string log, LogType logType)
        {
            LogInfoEvent?.Invoke(logType, log);
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>($"[{logType}]" + log, DateTime.Now, logType, false));
        }
        public static void LogProcess(string log)
        {          
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>($"[{LogType.Process}]" + log, DateTime.Now, LogType.Process, false));
        }
        public static void LogNoTime(string log, LogType logType)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>(log, DateTime.Now, logType, true));
        }
        public static void LogFile(string log)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>("[Info]  " + log, DateTime.Now, LogType.Info, false));
        }

        public static void LogManualOperate(string log)
        {
            queue.Enqueue(new Tuple<string, DateTime, LogType, bool>($"[{LogType.ManualOperate}]  " + log, DateTime.Now, LogType.ManualOperate, false));
        }

        #endregion

        #region 写LogCSV

        #endregion
    }

    public class ProcessStep
    {
    }

    public static class LogManager
    {
        public static string GlassSN = "1";

        public static void LogWrite(this string message, LogType logType)
        {
            LogHelper.Log(message, logType);
        }

        public static void LogNoTimeWrite(this string message, LogType logType)
        {
            LogHelper.LogNoTime(message, logType);
        }

        /// <summary>
        /// 写Error日志
        /// </summary>
        /// <param name="message">待写入的信息</param>
        /// <param name="_isShow">是否弹窗</param>
        /// <param name="logType">模块类型</param>
        public static void LogMessageBoxWrite_Process(this string message, string processName,bool isShow, LogType logType= LogType.Process)
        {
            string s = (processName + ":" + message);//.LogErrorWrite(logType.ToString());
            if (isShow)
                MessageBox.Show(s);
        }

        public static string GetLogFileNameByType(LogType logType)
        {
            string rtn = string.Empty;
            switch (logType)
            {
                case LogType.Feed:
                case LogType.Attach:
                case LogType.Recheck:
                case LogType.Stack:
                case LogType.Attach1:
                case LogType.Attach2:
                    rtn = "Process";
                    break;
                case LogType.Error:
                case LogType.Alarm:
                case LogType.Exception:
                    rtn = "Alarm";
                    break;
                case LogType.Warning:
                    rtn = "Warning";
                    break;
                case LogType.MotionCard:
                case LogType.Camrera:
                case LogType.PointLaser:
                case LogType.Light:
                case LogType.Modbus:
                case LogType.SECS:
                    rtn = "Hardware";
                    break;

                case LogType.MotionTime:
                    rtn = "MotionTime";
                    break;
                case LogType.ManualOperate:
                    rtn = "ManualOperate";
                    break;
                    
                default:
                    rtn = "Info";
                    break;
            }

            return rtn;
        }


        public static void LogStep(this string message, ProcessStep step)
        {
            //if (IoC.Get<RuntimeValue>().MachineSatus!= EMachineSatus.Auto) return;
            LogHelper.WriteFileTime(message, step);
        }

      
    }

    

    public class LogMotionTime
    {
        private Stopwatch _sw;
        MotionBase _motionBase;
        ActionBase _actionBase;
        string _description;
        string _name = string.Empty;
        public LogMotionTime(string name, string description = "")
        {
            _sw = new Stopwatch();
            _description = description;
            _name = name;
        }
        public LogMotionTime(MotionBase motionBase, string description="")
        {
            _sw = new Stopwatch();
            _motionBase = motionBase;
            _description = description;
            _name = motionBase.Name;
        }
        public LogMotionTime(ActionBase actionBase, string description="")
        {
            _sw = new Stopwatch();
            _actionBase = actionBase;
            _description = description;
            _name = actionBase.Name;
        }
        public void StartWatch()
        {
            _sw.Restart();
        }
        public double StopWatch()
        {
            _sw.Stop();
            return _sw.ElapsedMilliseconds;
        }

       
        public void LogMTime(Action action)
        {
            StartWatch();
            action?.Invoke();
            $"{_name}{_description}耗时：{StopWatch()}ms".LogWrite(LogType.MotionTime);
        }
        public void LogMTime()
        {
            $"{_name}{_description}耗时：{StopWatch()}ms".LogWrite(LogType.MotionTime);
        }
        public static void LogProduceTime(string description)
        {
            description.LogWrite(LogType.MotionTime);
        }
    }

    public class LogInfo
    {
        public LogInfo() { }
        public string Description { get; set; }
        public string Msg {  get; set; }
    }

    public class ActionBase
    {
        public string Name;
    }
    public class MotionBase
    {
        public string Name;
    }

    public enum LogType
    {
        Process,
        Feed,
        Attach,
        Recheck,
        Stack,
        Communication,
        Operation,
        Error,
        Alarm,
        Warning,
        Exception,
        Info,

        MotionCard,
        Camrera,
        PointLaser,
        LineLaser,
        Light,
        Modbus,
        SECS,
        RobotArm,


        MotionTime,
        AlgorithmExMessage,

        ManualOperate,

        Attach1,
        Attach2,
        RollPressure,
        RecheckCof,
        TapeConvey,

        ServoGripperCard,
        Common,
        RobotInsert_Pullout,
        AMRGet_Put,
        Test,
    }


}