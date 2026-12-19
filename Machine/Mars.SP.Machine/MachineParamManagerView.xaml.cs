using Mars.SP.Common;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.Machine
{
    /// <summary>
    /// MachineParamManagerView.xaml 的交互逻辑
    /// </summary>
    public partial class MachineParamManagerView
    {
        public MachineParamManagerView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += MachineParamManagerView_Loaded;
            this.Unloaded += MachineParamManagerView_Unloaded;
        }

        private void MachineParamManagerView_Unloaded(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (MessageBoxHelper.ShowYesNo("是否保存当前参数?"))
                {
                    StationsParamManager.Instance.WriteParam();
                    StationsParamManager.Instance.OnRefershStationParamsItemByAuthor();
                }
           
            }, isShowMessage: true);
        }

        public ObservableCollection<TreeNode> AllParamNodes { get; set; } = new ObservableCollection<TreeNode>();
        public ObservableCollection<TreeNode> AuthorParamNodes { get; set; } = new ObservableCollection<TreeNode>();

        private EnumUser _enumUser = EnumUser.Operator;
        public EnumUser CurrentUser
        {
            get => _enumUser;
            set 
            {
                if (_enumUser != value)
                {
                    RefershCurrentAuthorTreeNodes(value);
                }

                UpdateProperty(ref _enumUser, value); 
            } 
        }

        private StationParam _currentStationParam;


        private void MachineParamManagerView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                StationsParamManager.Instance.AddUserStationParamsItemPairs();
                this.AllParamNodes.Clear();
                var list = StationsParamManager.Instance.StationParamsItemListTreeNodes();
                foreach (var item in list)
                {
                    this.AllParamNodes.Add(item);
                }

                RefershCurrentAuthorTreeNodes(this.CurrentUser);
            }
            catch (Exception ex)
            {

            }
           
        }

        private void RefershCurrentAuthorTreeNodes(EnumUser enumUser)
        {
            AuthorParamNodes.Clear();
            var list1 = StationsParamManager.Instance.GetCurrentAuthorStationParamsItemListTreeNodes(enumUser);

            foreach (var item in list1)
            {
                AuthorParamNodes.Add(item);
            }
        }

        private void AddCurrentAuthorTreeNodes(StationParam stationParam)
        {
            var stationNode = AuthorParamNodes.FirstOrDefault(s => s.Name == stationParam.StationName);
            if (stationNode == null)
            {
                stationNode = new TreeNode(stationParam.StationName);
                AuthorParamNodes.Add(stationNode);
            }

            var moduleNode = stationNode.Children.FirstOrDefault(m => m.Name == stationParam.ModuleName);
            if (moduleNode == null)
            {
                moduleNode = new TreeNode(stationParam.ModuleName) { Parent = stationNode };
                stationNode.Children.Add(moduleNode);
            }


            var paramNode = moduleNode.Children.FirstOrDefault(p => p.Name == stationParam.ParamName);
            if (paramNode == null)
            {
                paramNode = new TreeNode(stationParam.ParamName) { Value = stationParam , Parent = moduleNode };
                moduleNode.Children.Add(paramNode);
                ExpandPathToNode(this.AuthorParamNodesTreeView, paramNode);
            }
        }
        

        private void DelCurrentAuthorTreeNodes(StationParam stationParam)
        {
            var stationNode = AuthorParamNodes.FirstOrDefault(s => s.Name == stationParam.StationName);
            if (stationNode != null)
            {
                var moduleNode = stationNode.Children.FirstOrDefault(m => m.Name == stationParam.ModuleName);
                if (moduleNode != null)
                {
                    var paramNode = moduleNode.Children.FirstOrDefault(p => p.Name == stationParam.ParamName);
                    if (paramNode != null)
                    {
                        moduleNode.Children.Remove(paramNode);

                        if (moduleNode.Children.Count == 0)
                            stationNode.Children.Remove(moduleNode);

                        if (stationNode.Children.Count == 0)
                            AuthorParamNodes.Remove(stationNode);
                    }
                }
            }
        }


        private void MoveRightPart_Btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            StationParam stationParam = button.Tag as StationParam;
            if (stationParam != null)
            {
                StationsParamManager.Instance.AddCurrentAuthorStationParam(CurrentUser, stationParam);
            }

            AddCurrentAuthorTreeNodes(stationParam);
        }

        private void Del_Btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            StationParam stationParam = button.Tag as StationParam;
            if (stationParam != null)
            {
                StationsParamManager.Instance.DelCurrentAuthorStationParam(CurrentUser, stationParam);
            }

            DelCurrentAuthorTreeNodes(stationParam);
        }

        private void Save_Btn_Click(object sender, RoutedEventArgs e)
        {

        }

        public void ExpandPathToNode(TreeView treeView, object targetDataItem)
        {
            // 1. 获取目标数据项对应的路径（假设你的数据模型有Parent引用）
            List<object> pathItems = new List<object>();
            var current = targetDataItem as TreeNode; // 使用你的数据模型类型
            while (current != null)
            {
                pathItems.Insert(0, current);
                current = current.Parent;
            }

            // 2. 从 TreeView 根节点开始，逐级展开路径
            ItemsControl currentParentContainer = treeView;
            foreach (var pathItem in pathItems)
            {
                // 尝试获取当前数据项对应的 TreeViewItem 容器
                TreeViewItem currentContainer = currentParentContainer.ItemContainerGenerator.ContainerFromItem(pathItem) as TreeViewItem;

                if (currentContainer != null)
                {
                    // 展开当前节点
                    currentContainer.IsExpanded = true;

                    // 非常重要：确保子节点UI容器已生成，否则下一级会找不到容器
                    if (currentContainer.ItemContainerGenerator.Status != System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
                    {
                        currentContainer.UpdateLayout(); // 强制更新布局，生成容器
                    }
                    // 将当前容器设置为下一级节点的查找起点
                    currentParentContainer = currentContainer;
                }
                else
                {
                    // 如果某个层级的容器没找到，路径展开失败
                    break;
                }
            }

            // 3. 最后，将目标节点滚动到视野中
            TreeViewItem targetItem = currentParentContainer.ItemContainerGenerator.ContainerFromItem(targetDataItem) as TreeViewItem;
            targetItem?.BringIntoView();
        }
    }
}
