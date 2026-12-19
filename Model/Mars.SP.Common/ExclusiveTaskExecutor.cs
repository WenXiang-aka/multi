using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public class ExclusiveTaskExecutor
    {
        private readonly object _lockObj = new object();
        private bool _isRunning = false;
        private Task _currentTask = null;
        private CancellationTokenSource _currentCts = null;
        private Func<CancellationToken, Task> _currentTaskFactory = null;

        /// <summary>
        /// 任务执行器的当前状态
        /// </summary>
        public ExecutorState State
        {
            get
            {
                lock (_lockObj)
                {
                    if (_isRunning && _currentCts?.IsCancellationRequested == true)
                        return ExecutorState.Stopping;

                    return _isRunning ? ExecutorState.Running : ExecutorState.Idle;
                }
            }
        }

        /// <summary>
        /// 启动任务。如果已有任务正在运行，则返回正在运行的任务。
        /// </summary>
        /// <param name="taskFactory">要执行的任务工厂方法，接受CancellationToken参数</param>
        /// <returns>返回当前正在运行的任务</returns>
        public Task StartAsync(Func<CancellationToken, Task> taskFactory)
        {
            Task taskToReturn = null;

            lock (_lockObj)
            {
                if (_isRunning)
                {
                    // 如果任务已在运行，返回现有任务
                    Console.WriteLine("任务正在运行，返回现有任务。");
                    taskToReturn = _currentTask;
                }
                else
                {
                    // 创建新的取消令牌源
                    _currentCts = new CancellationTokenSource();
                    _currentTaskFactory = taskFactory;
                    _isRunning = true;

                    // 在锁外启动任务
                    _currentTask = RunTaskInternalAsync();
                    taskToReturn = _currentTask;
                }
            }

            return taskToReturn ?? Task.CompletedTask;
        }

        /// <summary>
        /// 停止当前正在运行的任务
        /// </summary>
        /// <param name="waitForCompletion">是否等待任务完全停止（如果任务支持取消）</param>
        /// <param name="timeout">等待超时时间</param>
        /// <returns>如果成功停止了任务返回true，如果任务本来就不在运行返回false</returns>
        public async Task<bool> StopAsync(bool waitForCompletion = true, TimeSpan? timeout = null)
        {
            CancellationTokenSource cts = null;
            Task task = null;

            lock (_lockObj)
            {
                if (!_isRunning)
                {
                    Console.WriteLine("没有任务在运行，无需停止。");
                    return false;
                }

                cts = _currentCts;
                task = _currentTask;
            }

            if (cts != null && !cts.IsCancellationRequested)
            {
                Console.WriteLine("正在请求停止任务...");
                cts.Cancel();

                if (waitForCompletion && task != null)
                {
                    try
                    {
                        // 等待任务完成（支持取消）
                        if (timeout.HasValue)
                        {
                            await Task.WhenAny(task, Task.Delay(timeout.Value));
                        }
                        else
                        {
                            await task;
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        // 任务被取消是预期行为
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"等待任务停止时发生异常: {ex.Message}");
                    }
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// 强制停止任务（不等待任务响应取消）
        /// </summary>
        public bool ForceStop()
        {
            lock (_lockObj)
            {
                if (!_isRunning)
                {
                    Console.WriteLine("没有任务在运行，无需强制停止。");
                    return false;
                }

                // 直接标记为非运行状态
                _isRunning = false;
                _currentCts?.Cancel();
                _currentCts?.Dispose();
                _currentCts = null;
                _currentTask = null;
                _currentTaskFactory = null;

                Console.WriteLine("任务已被强制停止。");
                return true;
            }
        }

        /// <summary>
        /// 同步停止当前正在运行的任务
        /// </summary>
        /// <param name="timeout">等待超时时间，null表示无限等待</param>
        /// <returns>如果成功停止了任务返回true，如果任务本来就不在运行返回false</returns>
        public bool TryStop(TimeSpan? timeout = null)
        {
            CancellationTokenSource cts = null;
            Task task = null;

            lock (_lockObj)
            {
                if (!_isRunning)
                {
                    Console.WriteLine("没有任务在运行，无需停止。");
                    return false;
                }

                cts = _currentCts;
                task = _currentTask;
            }

            if (cts != null && !cts.IsCancellationRequested)
            {
                Console.WriteLine("正在请求停止任务...");
                cts.Cancel();

                if (task != null)
                {
                    try
                    {
                        if (timeout.HasValue)
                        {
                            return task.Wait(timeout.Value);
                        }
                        else
                        {
                            task.Wait();
                            return true;
                        }
                    }
                    catch (AggregateException ex)
                    {
                        // 任务可能已被取消，这是预期的
                        var flattened = ex.Flatten();
                        if (flattened.InnerExceptions.All(e => e is OperationCanceledException))
                        {
                            Console.WriteLine("任务被取消。");
                            return true;
                        }

                        Console.WriteLine($"等待任务停止时发生异常: {flattened.Message}");
                        return false;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 重启任务（先停止，再启动）
        /// </summary>
        public async Task<bool> RestartAsync(Func<CancellationToken, Task> taskFactory)
        {
            bool wasStopped = await StopAsync(waitForCompletion: true);

            if (wasStopped)
            {
                await Task.Delay(100); // 短暂延迟确保状态清理完成
            }

            await StartAsync(taskFactory);
            return true;
        }

        /// <summary>
        /// 内部执行任务的方法
        /// </summary>
        private async Task RunTaskInternalAsync()
        {
            CancellationTokenSource cts = null;
            Func<CancellationToken, Task> taskFactory = null;

            lock (_lockObj)
            {
                cts = _currentCts;
                taskFactory = _currentTaskFactory;
            }

            if (cts == null || taskFactory == null)
            {
                lock (_lockObj)
                {
                    _isRunning = false;
                    _currentCts = null;
                    _currentTask = null;
                    _currentTaskFactory = null;
                }
                return;
            }

            try
            {
                await taskFactory(cts.Token);
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                Console.WriteLine("任务被取消。");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"任务执行时发生异常: {ex.Message}");
            }
            finally
            {
                lock (_lockObj)
                {
                    // 只有在当前任务和CTS匹配时才清理
                    if (_currentCts == cts)
                    {
                        _isRunning = false;
                        _currentCts?.Dispose();
                        _currentCts = null;
                        _currentTask = null;
                        _currentTaskFactory = null;
                    }
                }
            }
        }

        /// <summary>
        /// 等待当前任务完成（如果有任务在运行）
        /// </summary>
        public async Task WaitForCompletionAsync(TimeSpan? timeout = null)
        {
            Task task = null;

            lock (_lockObj)
            {
                task = _currentTask;
            }

            if (task != null)
            {
                try
                {
                    if (timeout.HasValue)
                    {
                        await Task.WhenAny(task, Task.Delay(timeout.Value));
                    }
                    else
                    {
                        await task;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"等待任务完成时发生异常: {ex.Message}");
                }
            }
        }
    }

    /// <summary>
    /// 任务执行器状态枚举
    /// </summary>
    public enum ExecutorState
    {
        Idle,       // 空闲
        Running,    // 运行中
        Stopping    // 正在停止
    }
}
