/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  MUserControl
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/25 14:54:10
 * 更新时间 :  2025/6/25 14:54:10
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class MUserControl : UserControl, INotifyPropertyChanged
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

        public MUserControl()
        {
            GlobalParamHelper.Instance.LoginEvent -= SystemConfig_LoginEvent;
            GlobalParamHelper.Instance.LoginEvent += SystemConfig_LoginEvent;
        }

        private void SystemConfig_LoginEvent()
        {
            UpdateProperty(nameof(OperatorUser));
            UpdateProperty(nameof(EngineerUser));
            UpdateProperty(nameof(AdministratorUser));
        }


        private EnumUser _operatorUser = EnumUser.Operator;
        public EnumUser OperatorUser
        {
            get { return _operatorUser; }
            set { UpdateProperty(ref _operatorUser, value); }
        }


        private EnumUser _engineerUser = EnumUser.Engineer;
        public EnumUser EngineerUser
        {
            get { return _engineerUser; }
            set { UpdateProperty(ref _engineerUser, value); }
        }

        private EnumUser _administratorUser = EnumUser.Administrator;
        public EnumUser AdministratorUser
        {
            get { return _administratorUser; }
            set { UpdateProperty(ref _administratorUser, value); }
        }
    }
}