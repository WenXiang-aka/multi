/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MachineParamManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/16 16:28:36
 * 更新时间 :  2025/10/16 16:28:36
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class StationsParamManager
    {
        private StationsParamManager() { }

        private static readonly Lazy<StationsParamManager> lazy = new Lazy<StationsParamManager>(() => new StationsParamManager());
        public static StationsParamManager Instance { get { return lazy.Value; } }

        public event Action RefershStationParamsItemByAuthorEvent;
        public void OnRefershStationParamsItemByAuthor() => this.RefershStationParamsItemByAuthorEvent?.Invoke();

        private string basePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
        public string StationsParamPath => $"{basePath}Config\\";
        private static string StationsParamName = "UserStationParams.cfg";
        private string _userStationParamsName => $"{StationsParamPath}{StationsParamName}";

        private StationParam _stationParam = new StationParam();
        public StationParam StationParam
        {
            get { return _stationParam; }
            set { _stationParam = value; }
        }

        [XmlIgnore]
        public List<StationParamsItem> StationParamsItems { get; set; } = new List<StationParamsItem>();

        //public List<StationParamsItemByUser> UserStationParamsItemPairs { get; set; } = new List<StationParamsItemByUser>();
        public SerializableDictionary<EnumUser, List<StationParamsItem>> UserStationParamsItemPairs { get; set; } = new SerializableDictionary<EnumUser, List<StationParamsItem>>();
        public void ReadParam()
        {
            if (File.Exists(_userStationParamsName))
            {
                var item = SerializeHelper.Load<StationsParamManager>(typeof(StationsParamManager), _userStationParamsName);
                UserStationParamsItemPairs = item.UserStationParamsItemPairs;
            }
            
        }

        public void WriteParam()
        {
            if (!Directory.Exists(StationsParamPath)) Directory.CreateDirectory(StationsParamPath);
            SerializeHelper.Save(this, _userStationParamsName);
        }


        public void GetStationsParam()
        {
            this.StationParamsItems.Clear();
            var stationList = StationManager.Instance.StationList;
            foreach (var item in stationList)
            {
                HardwareStationBase hardwareStationBase = item as HardwareStationBase;
                if (hardwareStationBase != null)
                {
                    StationParamsItem stationParamsItem = new StationParamsItem();
                    stationParamsItem.Name = hardwareStationBase.DisplayName;
                    stationParamsItem.StationParamList.Clear();


                    foreach (var param in hardwareStationBase.HardWaresAndParams.Params)
                    {
                        StationCommonParam commonParam = new StationCommonParam();
                        commonParam.StationName = hardwareStationBase.DisplayName;
                        commonParam.ModuleName = hardwareStationBase.DisplayName;
                        commonParam.Value = param;
                        commonParam.ParamName = param.Label;
                        stationParamsItem.StationParamList.Add(commonParam);
                    }

                    foreach (var module in hardwareStationBase.Modules)
                    {
                        HardwareModuleBase hardwareModuleBase = module as HardwareModuleBase;
                        if (hardwareModuleBase != null)
                        {
                            foreach (var pos in hardwareModuleBase.HardWaresAndParams.AxisPosCollections)
                            {
                                StationAxisPosParam posParam = new StationAxisPosParam();
                                posParam.StationName = hardwareStationBase.DisplayName;
                                posParam.ModuleName = hardwareModuleBase.DisplayName;
                                posParam.Value = pos;
                                posParam.ParamName = pos.PosName;
                                stationParamsItem.StationParamList.Add(posParam);
                            }

                            foreach (var param in hardwareModuleBase.HardWaresAndParams.Params)
                            {
                                StationCommonParam commonParam = new StationCommonParam();
                                commonParam.StationName = hardwareStationBase.DisplayName;
                                commonParam.ModuleName = hardwareModuleBase.DisplayName;
                                commonParam.Value = param;
                                commonParam.ParamName = param.Label;
                                stationParamsItem.StationParamList.Add(commonParam);
                            }
                        }
                    }

                    this.StationParamsItems.Add(stationParamsItem);
                }
            }
        }

        public void AddUserStationParamsItemPairs()
        {
            //if (this.UserStationParamsItemPairs.FirstOrDefault(p => p.EnumUser == EnumUser.Operator) == null)
            //    this.UserStationParamsItemPairs.Add(new StationParamsItemByUser() { EnumUser = EnumUser.Operator });
            //if (this.UserStationParamsItemPairs.FirstOrDefault(p => p.EnumUser == EnumUser.Engineer) == null)
            //    this.UserStationParamsItemPairs.Add(new StationParamsItemByUser() { EnumUser = EnumUser.Engineer });
            //if (this.UserStationParamsItemPairs.FirstOrDefault(p => p.EnumUser == EnumUser.Administrator) == null)
            //    this.UserStationParamsItemPairs.Add(new StationParamsItemByUser() { EnumUser = EnumUser.Administrator });

            if (!this.UserStationParamsItemPairs.ContainsKey(EnumUser.Operator))
                this.UserStationParamsItemPairs.Add(EnumUser.Operator, new List<StationParamsItem>());
            if (!this.UserStationParamsItemPairs.ContainsKey(EnumUser.Engineer))
                this.UserStationParamsItemPairs.Add(EnumUser.Engineer, new List<StationParamsItem>());
            if (!this.UserStationParamsItemPairs.ContainsKey(EnumUser.Administrator))
                this.UserStationParamsItemPairs.Add(EnumUser.Administrator, new List<StationParamsItem>());
        }

        public List<StationParamsItem> GetStationParamsByModuleName(StationParamsItem stationParamsItem)
        {
            List<StationParamsItem> stationParamsItems = new List<StationParamsItem>();
            var list = stationParamsItem.StationParamList.GroupBy(s => s.ModuleName);
            foreach (var item in list)
            {
                StationParamsItem stationParamsItem1 = new StationParamsItem();
                stationParamsItem1.Name = item.Key;
                foreach (var param in item)
                {
                    stationParamsItem1.StationParamList.Add(param);
                }

                stationParamsItems.Add(stationParamsItem1);
            }
            return stationParamsItems;
        }

        public TreeNode StationParamsTreeNodes(StationParamsItem stationParamsItem)
        {
            TreeNode stationNode = new TreeNode(stationParamsItem.Name);
            List<StationParamsItem> stationParamsItems = GetStationParamsByModuleName(stationParamsItem);

            foreach (var item in stationParamsItems)
            {
                TreeNode moduleNode = new TreeNode(item.Name);
                stationNode.Children.Add(moduleNode);
                moduleNode.Parent = stationNode;
                foreach (var param in item.StationParamList)
                {
                    TreeNode paramNode = new TreeNode(param.ParamName);
                    paramNode.Value = param;
                    paramNode.Name = param.ParamName;
                    paramNode.Parent = moduleNode;
                    moduleNode.Children.Add(paramNode);
                }
            }

            return stationNode;
        }

        public ObservableCollection<TreeNode> StationParamsItemListTreeNodes()
        {
            ObservableCollection<TreeNode> treeNodes = new ObservableCollection<TreeNode>();
            this.GetStationsParam();
            foreach (var item in StationParamsItems)
            {
                treeNodes.Add(this.StationParamsTreeNodes(item));
            }

            return treeNodes;
        }

        public List<StationParamsItem> GetStationParamsItemByAuthor(EnumUser enumUser)
        {
            //var item = this.UserStationParamsItemPairs.FirstOrDefault(p => p.EnumUser == enumUser);
            //if (item != null)
            //    return item.StationParamsItems;
            if (this.UserStationParamsItemPairs.ContainsKey(enumUser))
            {
                List<StationParamsItem> list = this.UserStationParamsItemPairs[enumUser];
                var stationList = StationManager.Instance.StationList;
                foreach (var item in list)
                {
                    var station = stationList.FirstOrDefault(s => s.DisplayName == item.Name);
                    if (station != null)
                    {
                        item.StationParamList.ForEach(p =>
                        {
                            HardwareModuleBase module = station.Modules.FirstOrDefault(m => m.DisplayName == p.ModuleName) as HardwareModuleBase;
                            if (module == null)
                            {
                                StationCommonParam commonParam = p as StationCommonParam;
                                if (commonParam != null)
                                {
                                    var param = ((HardwareStationBase)station).HardWaresAndParams.Params.FirstOrDefault(p1 => p1.Label == p.ParamName);
                                    commonParam.Value = param;
                                }


                                if (p is StationAxisPosParam)
                                {
                                    var param = ((HardwareStationBase)station).HardWaresAndParams.AxisPosCollections.FirstOrDefault(p1 => p1.PosName == p.ParamName);
                                    ((StationAxisPosParam)p).Value = param;
                                }
                            }

                            if (module != null)
                            {
                                StationCommonParam commonParam = p as StationCommonParam;
                                if (commonParam != null)
                                {
                                    var param = module.HardWaresAndParams.Params.FirstOrDefault(p1 => p1.Label == p.ParamName);
                                    commonParam.Value = param;
                                }


                                if (p is StationAxisPosParam)
                                {
                                    var param = module.HardWaresAndParams.AxisPosCollections.FirstOrDefault(p1 => p1.PosName == p.ParamName);
                                    ((StationAxisPosParam)p).Value = param;
                                }
                            }
                        });
                    
                    }
                }

                return list;
            }

            else return null;
        }

        public ObservableCollection<TreeNode> GetCurrentAuthorStationParamsItemListTreeNodes(EnumUser enumUser)
        {
            ObservableCollection<TreeNode> treeNodes = new ObservableCollection<TreeNode>();
            var list = GetStationParamsItemByAuthor(enumUser);
            if (list != null)
            {
                foreach (var item in list)
                {
                    treeNodes.Add(this.StationParamsTreeNodes(item));
                }
            }

            return treeNodes;
        }

        public void AddCurrentAuthorStationParam(List<StationParamsItem> stationParamsItems, StationParam stationParam)
        {
            if (stationParamsItems != null && stationParam != null)
            {
                var paramsItem = stationParamsItems.FirstOrDefault(s => s.Name == stationParam.StationName);
                if (paramsItem == null)
                {
                    paramsItem = new StationParamsItem() { Name = stationParam.StationName };
                    stationParamsItems.Add(paramsItem);
                }

                var param = paramsItem.StationParamList.FirstOrDefault(p =>
                (p.ModuleName == stationParam.ModuleName) && (p.ParamName == stationParam.ParamName));
                if (param == null)
                {
                    paramsItem.StationParamList.Add(stationParam);
                }
            }
        }


        public void AddCurrentAuthorStationParam(EnumUser enumUser, StationParam stationParam)
        {
            var list = GetStationParamsItemByAuthor(enumUser);
            AddCurrentAuthorStationParam(list, stationParam);
        }

        public void DelCurrentAuthorStationParam(EnumUser enumUser, StationParam stationParam)
        {
            var list = GetStationParamsItemByAuthor(enumUser);
            DelCurrentAuthorStationParam(stationParam, list);
        }

        private static void DelCurrentAuthorStationParam(StationParam stationParam, List<StationParamsItem> list)
        {
            if (list != null && stationParam != null)
            {
                var paramsItem = list.FirstOrDefault(s => s.Name == stationParam.StationName);
                if (paramsItem != null)
                {
                    var param = paramsItem.StationParamList.FirstOrDefault(p =>
                    (p.ModuleName == stationParam.ModuleName) && (p.ParamName == stationParam.ParamName));
                    if (param != null)
                    {
                        paramsItem.StationParamList.Remove(param);

                        if (paramsItem.StationParamList.Count == 0)
                        {
                            list.Remove(paramsItem);
                        }
                    }
                }
            }
        }
    }

    [XmlInclude(typeof(StationCommonParam))]
    [XmlInclude(typeof(StationAxisPosParam))]
    public class StationParam
    {
        public string StationName { get; set; }
        public string ModuleName { get; set; }
        public virtual string ParamName { get; set; }
    }

    public class StationParam<T> : StationParam where T : class
    {
        [XmlIgnore]
        public T Value { get; set; }

    }

   
    public class StationCommonParam : StationParam<ParamDataItem>
    {
        //public override string ParamName => Value?.Label;
    }

    public class StationAxisPosParam : StationParam<AxisPosCollection>
    {
        //public override string ParamName => Value.PosName;
    }

    public class StationParamsItem
    {
        public string Name { get; set; }
        public List<StationParam> StationParamList = new List<StationParam>();
    }

    public class StationParamsItemByUser
    {
        public List<StationParamsItem> StationParamsItems { get; set; }=new List<StationParamsItem>();
        public EnumUser EnumUser { get; set; }
    }

    public class StationComParamsAndPosParamsItem : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set {UpdateProperty(ref _name, value); }
        }
        public ObservableCollection<ParamDataItem> StationCommonParams { get; set; } = new ObservableCollection<ParamDataItem>();
        public ObservableCollection<AxisPosCollection> StationAxisPosParams { get; set; } = new ObservableCollection<AxisPosCollection>();
    }
}