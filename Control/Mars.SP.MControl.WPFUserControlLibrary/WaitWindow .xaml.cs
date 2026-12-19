using HandyControl.Tools;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    /// <summary>
    /// WaitWindow.xaml 的交互逻辑
    /// </summary>
    public partial class WaitWindow: INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        /// <summary>
        /// 属性改变事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

    /// <summary>
    /// 构造函数
    /// </summary>


    /// <summary>
    /// 更新属性值
    /// </summary>
    /// <typeparam name="T">泛型</typeparam>
    /// <param name="propertyValue">私有属性</param>
    /// <param name="newValue">新的值</param>
    /// <param name="propertyName">公有属性名</param>
    protected void UpdateProperty<T>(ref T propertyValue, T newValue, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
    {
        if (!object.Equals(propertyValue, newValue))
        {
            propertyValue = newValue;
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    /// <summary>
    /// 更新属性值
    /// </summary>
    /// <param name="propertyName">属性名称</param>
    protected void UpdateProperty(string propertyName)
    {
        if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// 通知属性更新
    /// </summary>
    /// <param name="propertyName">属性名称</param>
    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
    {
        if (this.PropertyChanged != null)
        {
            this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

        #endregion

        public LogEntryCollection LogEntryCollection { get; set; } = new LogEntryCollection();

        private string _message= "加载中...";
        public  string Message
        { 
            get { return _message; }
            set { UpdateProperty(ref _message, value); }
        }
    
        public WaitWindow(string message = "加载中...")
        {
            InitializeComponent();
            // 动态更新提示文本
            //if (FindName("MessageText") is TextBlock textBlock)
            //    textBlock.Text = message;
            this.StartFullScreen();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.DataContext = this;
            //StartTask();
        }
        private void StartTask()
        {
            Task.Run(() => LongRunningOperationAsync());
        }

        private void LongRunningOperationAsync()
        {
            // 模拟耗时任务
            //while (true)
            {
                for (int i = 0; i <= 100; i++)
                {
                    try
                    {
                        this.Message = i.ToString();
                        this.LogEntryCollection.AddLog(Message,LogLevel.Info);
                        //await Dispatcher.InvokeAsync(() => {
                            
                        //}, System.Windows.Threading.DispatcherPriority.Background);
                        //this.Dispatcher.InvokeAsync(() =>
                        //{
                           
                        //    //progressBar.Value = i;
                        //},DispatcherPriority.Background);
                        Thread.Sleep(100);

                    }
                    catch (Exception ex)
                    {
                    }


                }
            }
        }

        // 静态方法支持异步关闭
        public static async Task ShowAsync(Func<Task> task, string title = null)
        {
            var waitDialog = new WaitWindow(title);
            waitDialog.Show(); // 非阻塞显示

            await Task.Run(() =>
            {
                task.Invoke();
            }).ContinueWith(_ =>
            {
               waitDialog.Close(); // 任务完成后关闭
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        // 静态方法支持异步关闭
        public  WaitWindow waitDialog;
        
        public void CloseWindow()
        {
            Application.Current.Dispatcher.Invoke(() => this.Close());
        }

        public void AddMessage(string message)
        {
            Message = message;
        }

    }

    public static class WaitWindowHelper
    {

        public static void WaitWindowShow(WaitWindow waitWindow, Action action, Action actionContinueWith, string title = null)
        {
            waitWindow.Show(); // 

            // waitDialog.Topmost = true;
            Task.Run(() =>
            {
                try
                {
                    action.Invoke();
                }
                catch (Exception ex)
                {
                    Application.Current.Dispatcher.Invoke(() => MessageBox.Show(ex.Message));
                }
                finally
                {
                    Application.Current.Dispatcher.Invoke(() => waitWindow?.Close());
                }

            }).ContinueWith(_ =>
            {
                actionContinueWith?.Invoke();
            })

            //Thread.Sleep(5000);
            ; // 任务完成后关闭
        }
    }

    public class ScrollingListBox : ListBox
    {
        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems == null) return;
            var newItemCount = e.NewItems.Count;

            if (newItemCount > 0)
                this.ScrollIntoView(e.NewItems[newItemCount - 1]);

            base.OnItemsChanged(e);
        }
    }

}
