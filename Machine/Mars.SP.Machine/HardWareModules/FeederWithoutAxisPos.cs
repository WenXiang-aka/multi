using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class FeederWithoutAxisPos : SetOutPutGetInputWithErrCheckModule
    {
        private int _errExTimes = 3;
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum FeederOverTime { get; set; } = new ParamDataItenNum() { Label = "出料后延时（s）", Value = 1, DecimalPlaces = 2 };
        public bool Feed()
        {
            bool rtn = false;
            for (int i = 0; i < this._errExTimes; i++)
            {
                this.StateType = Core.StateType.Normal;
                this.WaitOne();
                if (this.StateType == Core.StateType.Stoped) return false;
                this.Parent.AddInfo($"{this.DisplayName}出膜开始...");
                this.IsCheckInput.Value = true;
                rtn = this.SetOutputs(true);
                this.IsCheckInput.Value = false;
                rtn &= this.SetOutputs(false);
                //Thread.Sleep((int)this.FeederOverTime.Value * 1000);
                if (rtn)
                {
                    this.Parent.AddInfo($"{rtn}{this.DisplayName}出膜完成...");
                    this.StateType = Core.StateType.Success;
                    return rtn;
                }
                else
                {
                    this.Parent.AddInfo($"{rtn}{this.DisplayName}出膜失败!");
                    this.StateType = Core.StateType.Fail;
                }
            }
           
            return rtn;
        }

        public bool FeedDoAction()
        {
            return this.Parent.ShowYesNoMessageBox("供料器出料失败！", () => this.Feed());
        }
        public bool IsHaveFilm(out bool isHave)
        {
            bool rtn = false;
            rtn = this.CheckInputStateAny(Inputs, out isHave);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHave}");
            return rtn;
        }

        public bool CheckFeeded()
        {
            Thread.Sleep((int)this.FeederOverTime.Value * 1000);
            bool isOverTime = IsOverTime(() => this.StateType == Core.StateType.Success, 2);
            this.ErrorInfo += "等待供料器反馈信号超时！";
            return !isOverTime;
        }

        public bool IsHaveProduct(out bool isHaveProduct)
        {
            return this.CheckInputStateAll(this.Inputs, out isHaveProduct);
        }

        [Buttonable("手动出料",Category = CategoryCommon)]
        public void FeedForBtn()
        {
            this.Feed();
        }
    }
}
