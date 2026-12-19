/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  MLog
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/18 20:06:00
 * 更新时间 :  2025/9/18 20:06:00
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public abstract class InfoBaseNotifyPropertyChanged : NotifyPropertyChanged, IInfo
    {
        protected string _id = Guid.NewGuid().ToString();
        public string ID
        {
            set { _id = value; }
            get { return _id; }
        }

        protected string _name;
        [DisplayName("名称(唯一)")]
        [Browsable(true)]
        public string Name
        {
            get { return this._name; }
            set { UpdateProperty(ref _name, value); }
        }

        protected string _description;
        public string Description
        {
            get { return this._description; }
            set { UpdateProperty(ref _description, value); }
        }

        protected string _displayName;
        [DisplayName("显示名称")]
        [Browsable(true)]
        public string DisplayName
        {
            get { return this._displayName; }
            set { UpdateProperty(ref _displayName, value); }
        }
    }
    public abstract class MLog : InfoBaseNotifyPropertyChanged
    {

        #region Log
        [XmlIgnore]
        public LogEntryCollection LogEntryCollection { get; set; } = new LogEntryCollection();

        public virtual LogType LogType { get; set; }

        public event Action<string, LogType> AddInfoEvent;
        public event Action<string, LogType> AddWarningEvent;
        public event Action<string, LogType> AddErrorEvent;
        public virtual void AddInfo(string info, LogType logType)
        {
            this.LogEntryCollection.AddInfo(info);
            LogHelper.Log(info, logType);
            AddInfoEvent?.Invoke(info, logType);
        }

        public virtual string AddWarning(string warning, LogType logType)
        {
            this.LogEntryCollection.AddWarning(warning);
            LogHelper.Log($"[{logType}]{warning}", logType);
            string mes = $"{this.Name},{warning}";
            LogHelper.Log(mes, LogType.Warning);
            AddWarningEvent?.Invoke(mes, logType);
            return mes;
        }

        public virtual string AddError(string error, LogType logType, LogType logTypeErr = LogType.Error)
        {
            this.LogEntryCollection.AddError(error);
            LogHelper.Log($"[{logType}]{error}", logType);
            string mes = $"{this.Name},{error}";
            LogHelper.Log(mes, LogType.Error);
            AddErrorEvent?.Invoke(mes, logType);
            return mes;
        }

        public virtual void AddInfo(string info)
        {
            AddInfo(info, LogType);
        }

        public virtual string AddWarning(string warning)
        {
            return AddWarning(warning, LogType);
        }

        public virtual string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType, logType);
        }
        #endregion

    }

}