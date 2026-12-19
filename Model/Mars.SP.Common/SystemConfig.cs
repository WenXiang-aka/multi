/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  SystemConfig
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/14 18:41:29
 * 更新时间 :  2025/10/14 18:41:29
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    public class SystemConfig
    {
        private static readonly string Key = "1eb90e90-57ee-4b70-bb93-1848e02002aa";


        /// <summary>
        /// 软件运行目录
        /// </summary>
        private readonly string _basePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;


        /// <summary>
        /// 操作员密码
        /// </summary>
        public string OperatorPassword { get; set; } = DesSha256Encryption.EncryptWithSha256Key("123", Key);

        /// <summary>
        /// 工程师密码
        /// </summary>
        public string EngineerPassword { get; set; } = DesSha256Encryption.EncryptWithSha256Key("sscion", Key);

        /// <summary>
        /// 管理员密码
        /// </summary>
        public string AdminPassword { get; set; } = DesSha256Encryption.EncryptWithSha256Key("sscion123", Key);

        /// <summary>
        /// //是否写本地日志
        /// </summary>
        public bool WriteLogFile { get; set; }

        /// <summary>
        /// 数值显示位数
        /// </summary>
        public int DataPrecision { get; set; } = 4;

        private string _currentUser;
        public string CurrentUser
        {
            get { return this._currentUser; }
            set { this._currentUser = value; }
        }
    }

    public enum EnumUser
    {
        Operator,
        Engineer,
        Administrator,
    }
}