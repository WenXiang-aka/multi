/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Halcon
 * 项目描述 :     
 * 类 名 称 :  AlgorithmGetRectCenterParam
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/1 13:54:39
 * 更新时间 :  2025/8/1 13:54:39
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public class AlgorithmGetRectCenterParam : AlgorithmGetFeatureCenterByModel
    {
        public AlgorithmGetRectCenterParam()
        {
        }

        public override void Ini()
        {
            this.Params.Clear();
            this.Params.Add(IsDrawInspectRect);
            this.Params.Add(IsSetModel);
            this.Params.Add(IsDrawLineRoi);
            this.Params.Add(IsLineClose);
            this.Params.Add(LineNum);
            this.Params.Add(IsOnlyModel);
            this.Params.Add(IsConverter);
            this.Params.Add(IsFushionConverter);
        }
   

        private ParamDataItemBool _isLineClose = new ParamDataItemBool() { Label = "线段闭合" };
        public ParamDataItemBool IsLineClose
        {
            get { return _isLineClose; }
            set
            {
                UpdateProperty(ref _isLineClose, value);
            }
        }

        private ParamDataItenNum lineNum = new ParamDataItenNum() { Label = "线段数量", Min = 1, Max = 10, DecimalPlaces = 0 };
        public ParamDataItenNum LineNum
        {
            get { return lineNum; }
            set
            {
                UpdateProperty(ref lineNum, value);
            }
        }

        

    }
}