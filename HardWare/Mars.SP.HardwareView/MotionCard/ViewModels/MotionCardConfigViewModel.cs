/************************************************************************
 * 项目名称 :  Mars.SP.HardwareView.MotionCard.ViewModels
 * 项目描述 :     
 * 类 名 称 :  MotionCardConfigViewModel
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/19 9:17:02
 * 更新时间 :  2025/6/19 9:17:02
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using static MaterialDesignThemes.Wpf.Theme;

namespace Mars.SP.HardwareView.MotionCard
{
    public class MotionCardConfigViewModel : BindableBase
    {
        private DelegateCommand<RoutedEventArgs> _loadedCommand;
        public DelegateCommand<RoutedEventArgs> LoadedCommand =>
            _loadedCommand ?? (_loadedCommand = new DelegateCommand<RoutedEventArgs>(ExcuteLoadedCommand));

        private DelegateCommand<object> _svOnCommand;
        public DelegateCommand<object> SvOnCommand =>
            _svOnCommand ?? (_svOnCommand = new DelegateCommand<object>(ExcuteLoadedCommand));

        private void ExcuteLoadedCommand(object args)
        {
            dataGrid.Items.Refresh();
        }

        public DataTable students { get; set; }
        public MotionCardConfigViewModel()
        {
           

        }
        public MotionCardConfigViewModel(IEventAggregator ea, IRegionManager regionManager)
        {
            this._ea = ea;
            NewMethod();
        }


        private void NewMethod()
        {
            Values = new ObservableCollection<DataTest>();
            students = new DataTable();
            students.Columns.Add("Id", typeof(int));
            students.Columns.Add("Name", typeof(string));
            students.Columns.Add("Age", typeof(int));
            students.Columns.Add("Gender", typeof(string));
            students.Columns.Add("Addr", typeof(string));
            students.Columns.Add("type", typeof(string));
            students.Columns.Add("123", typeof(ETestType));

            var parentName = new string[5] { "张", "王", "李", "赵", "刘" };
            var province = new string[5] { "河南", "江苏", "河北", "湖北", "福建" };

            for (int i = 0; i < 20; i++)
            {
                var dr = students.NewRow();
                dr["Id"] = i;
                dr["Name"] = parentName[(i % 5)] + i.ToString().PadLeft(2, 'A');
                dr["Age"] = 20 + (i % 5);
                dr["Gender"] = i % 2 == 0 ? "男" : "女";
                dr["Addr"] = province[(i % 5)];
                dr["type"] = ETestType.test1.ToString();
                dr["123"] = ETestType.test1;
                students.Rows.Add(dr);
            }

            Values.Add(new DataTest() { Name = "test1", Students = students });
            Values.Add(new DataTest() { Name = "test2" });
            Values.Add(new DataTest() { Name = "test3" });
        }

        private IEventAggregator _ea;

        System.Windows.Controls.DataGrid dataGrid;
        private void ExcuteLoadedCommand(RoutedEventArgs e)
        {
            MotionCardConfigView aa = e.Source as MotionCardConfigView;
            // dataGrid = aa.AxisConfigForUserDataGrid;;
            //dataGrid.ItemsSource = students.DefaultView;
            dataGrid.Items.Refresh();
        }
        public  ObservableCollection<DataTest>  Values { get; set; }
        public DataTest DataTest { get; set; } 

    }



    public class DataTest: BindableBase
    {
        public DataTest() { }
        private string _name;
        public string Name
        {
            set { SetProperty(ref _name, value); }
            get { return _name; }
        }

        private DataTable students;

        public DataTable Students
        {
            get { return students; }
            set { SetProperty(ref students, value); }
        }


       
        public static void FindVisualChild<T>(DependencyObject parent,ref List<T> values) where T : DependencyObject
        {
            if (parent != null) 
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result)
                    values.Add(result);
                // 递归查找子节点
                 FindVisualChild<T>(child,ref values);
            }
        }
    }

      

    public class Student
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Addr { get; set; }
    }

    public enum ETestType
    {
        None,
        test1,
        test2,
    }
}