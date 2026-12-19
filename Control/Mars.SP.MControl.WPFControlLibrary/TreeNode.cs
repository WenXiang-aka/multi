/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  TreeNode
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/17 13:42:27
 * 更新时间 :  2025/10/17 13:42:27
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;


namespace Mars.SP.MControl.WPFControlLibrary
{
    public class TreeNode : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get => _name;
            set => UpdateProperty(ref _name, value);
        }

        public object Value { get; set; }

        // 关键：子节点集合，使用 ObservableCollection 以便集合变更时UI自动更新
        public ObservableCollection<TreeNode> Children { get; set; } = new ObservableCollection<TreeNode>();

        // 关键属性：用于存储父节点引用，便于向上遍历路径
        public TreeNode Parent { get; set; }
        public TreeNode(string name)
        {
            Name = name;
        }


        private bool _isExpanded = true;
        public bool IsExpanded
        {
            get => _isExpanded;
            set => UpdateProperty(ref _isExpanded, value);
        }


        // 辅助方法：获取从根节点到当前节点的路径
        public List<TreeNode> GetPath()
        {
            List<TreeNode> path = new List<TreeNode>();
            TreeNode current = this;
            while (current != null)
            {
                path.Insert(0, current); // 插入到开头，确保根节点在第一位
                current = current.Parent;
            }
            return path;
        }

        //2. 展开路径的核心方法
        //此方法接收一个目标节点，计算其路径，并展开路径上的所有节点。
        public void ExpandPathToNode(TreeNode targetNode)
        {
            if (targetNode == null) return;

            // 1. 获取从根节点到目标节点的路径
            List<TreeNode> nodePath = targetNode.GetPath();

            // 2. 展开路径上的每一个节点
            foreach (TreeNode node in nodePath)
            {
                node.IsExpanded = true;
            }

            //if (targetTreeViewItem != null)
            //{
            //    // 确保节点在可视区域内
            //    targetTreeViewItem.BringIntoView();

            //    // 可选：为了更好地控制滚动位置，可以指定一个区域
            //    // 这个 Rect 参数的含义是：相对于 targetTreeViewItem 的左上角 (0,0)，在其上方 200 像素，下方 400 像素的区域内保持可见
            //    targetTreeViewItem.BringIntoView(new Rect(0, -200, 100, 400));
            //}
        }
    }
}
