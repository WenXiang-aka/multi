using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public class TaskRestarter
    {
        private readonly Func<Task> _taskFactory;
        private Task _currentTask = Task.CompletedTask;

        public TaskRestarter(Func<Task> taskFactory)
        {
            _taskFactory = taskFactory;
        }

        // 重启任务：创建新任务
        public async Task Restart()
        {
            // 等待当前任务完成（如果有）
            if (!_currentTask.IsCompleted)
            {
                Console.WriteLine("等待当前任务完成...");
                await _currentTask;
            }

            // 创建新任务
            Console.WriteLine("创建新任务...");
            _currentTask = _taskFactory();
            await _currentTask;
        }

        // 强制重启（取消当前任务）
        public async Task ForceRestart(CancellationTokenSource cts = null)
        {
            Console.WriteLine("强制重启任务...");

            // 取消当前任务（如果支持取消）
            cts?.Cancel();

            // 创建新任务
            _currentTask = _taskFactory();
            await _currentTask;
        }

        public bool WaitTaskCompleted()
        {
            _currentTask.Wait();
            return this._currentTask.Status == TaskStatus.RanToCompletion;
        }
    }
}
