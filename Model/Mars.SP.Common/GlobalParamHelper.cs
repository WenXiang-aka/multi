/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  GlobalParamHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/14 20:03:14
 * 更新时间 :  2025/10/14 20:03:14
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public class GlobalParamHelper
    {
        #region Instance

        private static object syncObj = new object();
        private static GlobalParamHelper _instance;
        public static GlobalParamHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (syncObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new GlobalParamHelper();
                        }
                    }
                }
                return _instance;
            }
        }

        private GlobalParamHelper() { }

        public event Action LoginEvent;

        public void OnLoginEvent() => LoginEvent?.Invoke();


        #endregion

        private string basePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
        public string SystemConfigPath => $"{basePath}Config\\";
        private static string SystemConfigName = "SystemConfig.cfg";

        private SystemConfig _systemConfig = new SystemConfig();
        public SystemConfig SystemConfig
        {
            get { return _systemConfig; }
            set { _systemConfig = value; }
        }

        private string _systemConfigFileName => $"{SystemConfigPath}{SystemConfigName}";
        public void SetCurrentMsg(string s)
        {
            //if (SystemConfig != null)
            //    SystemConfig.CurrentMsg = s;
        }

        public void ReadParam()
        {
            if (File.Exists(_systemConfigFileName))
                SystemConfig = SerializeHelper.Load<SystemConfig>(typeof(SystemConfig), _systemConfigFileName);
        }

        public void WriteParam()
        {
            if (!Directory.Exists(SystemConfigPath)) Directory.CreateDirectory(SystemConfigPath);
            SerializeHelper.Save(SystemConfig, _systemConfigFileName);
        }
    }
}