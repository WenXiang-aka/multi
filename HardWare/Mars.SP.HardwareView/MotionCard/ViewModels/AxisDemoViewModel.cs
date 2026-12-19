/************************************************************************
 * 项目名称 :  Mars.SP.HardwareView.MotionCard.ViewModels
 * 项目描述 :     
 * 类 名 称 :  AxisDemoViewModel
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/18 16:07:30
 * 更新时间 :  2025/6/18 16:07:30
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.HardwareView.MotionCard
{
    public class AxisDemoViewModel : BindableBase
    {
        private IEventAggregator _ea;
        public AxisDemoViewModel(IEventAggregator ea, IRegionManager regionManager)
        {
            this._ea = ea;
        }

        private DelegateCommand<object> _svOnCommand;
        public DelegateCommand<object> SvOnCommand =>
            _svOnCommand ?? (_svOnCommand = new DelegateCommand<object>(ExcuteLoadedCommand));

        private void ExcuteLoadedCommand(object args)
        {
        }
    }
}