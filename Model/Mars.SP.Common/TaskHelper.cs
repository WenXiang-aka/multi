using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Mars.SP.Common
{
    public static class TaskHelper
    {
        public static bool MultiFuncExcute(out List<Task<bool>> tasks, bool isWait = false, int overTime = 10 * 1000, params Func<bool>[] funcs)
        {
            bool rtn = true;
            tasks = new List<Task<bool>>();
            foreach (var func in funcs)
            {
                if (func != null)
                {
                    Task<bool> task = Task<bool>.Run(() => { return func.Invoke(); });
                    tasks.Add(task);
                }
            }

            if (isWait)
            {
                Task.WaitAll(tasks.ToArray(), overTime);

                foreach (var task in tasks)
                {
                    rtn &= (task.Result && task.Status == TaskStatus.RanToCompletion && !task.IsFaulted && task.Exception != null);
                }

                return rtn;
            }


            return rtn;
        }

        public static bool WaitTasksCompletion(int overTime, List<Task<bool>> tasks)
        {
            bool rtn = true;
            Task.WaitAll(tasks.ToArray(), overTime);

            foreach (var task in tasks)
            {
                rtn &= (task.Result && task.Status == TaskStatus.RanToCompletion && !task.IsFaulted && task.Exception == null);
            }

            return rtn;
        }
    }
}
