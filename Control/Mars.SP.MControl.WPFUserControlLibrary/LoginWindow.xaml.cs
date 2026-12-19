using Mars.SP.Common;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace Mars.SP.MControl.WPFUserControlLibrary
{
    /// <summary>
    /// LoginWindow.xaml 的交互逻辑
    /// </summary>
    public partial class LoginWindow 
    {

        private SystemConfig _systemcfg => GlobalParamHelper.Instance.SystemConfig;
        private EnumUser _userEnum;
        public EnumUser EnumUser
        {
            get => this._userEnum;
            set { UpdateProperty(ref this._userEnum, value); }
        }

        private string _password;
        public string Password
        {
            get => this._password;
            set { UpdateProperty(ref this._password, value); }
        }

        public LoginWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            this.LoginBtn.IsDefault = true;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this._systemcfg.CurrentUser = EnumUser.ToString();
                if (!AuthorityManager.Instance.CheckAuthorityPass(EnumUser, this.MyPosswordBox.Password))
                {
                    MessageBox.Show("密码错误！");
                    this.MyPosswordBox.Clear();
                    this.MyPosswordBox.Focus();
                    return;
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
    }
}
