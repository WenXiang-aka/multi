/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AuthorityManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/15 10:40:55
 * 更新时间 :  2025/10/15 10:40:55
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    public class AuthorityManager :NotifyPropertyChanged
    {
        private AuthorityManager() { }

        private static readonly Lazy<AuthorityManager> lazy = new Lazy<AuthorityManager>(() => new AuthorityManager());
        public static AuthorityManager Instance { get { return lazy.Value; } }

        private EnumUser _currentUser = EnumUser.Operator;
        public EnumUser CurrentUser
        { 
            get { return _currentUser; }
            set { UpdateProperty(ref _currentUser, value); }
        }

        private Dictionary<EnumUser, string> users = new Dictionary<EnumUser, string>();
        private static string Key = "1eb90e90-57ee-4b70-bb93-1848e02002aa";
        private SystemConfig _systemcfg => GlobalParamHelper.Instance.SystemConfig;
        public void GetCurrentUser(string user)
        {
            if (Enum.TryParse(user, false, out EnumUser enumUser))
            {
                this.CurrentUser = enumUser;
            }
            else
                this.CurrentUser = EnumUser.Operator;
        }

        public bool CheckAuthorityPass(EnumUser enumUser, string passWord)
        {
            this.IniUsers();
            string password = users[enumUser];
            return password == DesSha256Encryption.EncryptWithSha256Key(passWord, Key);
        }

        private void IniUsers()
        {
            if (!users.ContainsKey(EnumUser.Operator)) users.Add(EnumUser.Operator, this._systemcfg.OperatorPassword); //DesSha256Encryption.DecryptWithSha256Key(this._systemcfg.OperatorPassword, Key));
            if (!users.ContainsKey(EnumUser.Engineer)) users.Add(EnumUser.Engineer, this._systemcfg.EngineerPassword);// DesSha256Encryption.DecryptWithSha256Key(this._systemcfg.EngineerPassword, Key));
            if (!users.ContainsKey(EnumUser.Administrator)) users.Add(EnumUser.Administrator, this._systemcfg.AdminPassword);// DesSha256Encryption.DecryptWithSha256Key(this._systemcfg.AdminPassword, Key));
        }
    }


}