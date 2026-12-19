using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class RecheckCofStation : HardwareStationBase
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RecheckCofStationDemoView(this); //TapeConveyStationDemoView(this);
                return _demoUIBase;
            }

            set => _demoUIBase = value;
        }
        [Browsable(true)]
        public string CheckIsHaveFilmModuleName { get; set; } = "CheckIsHaveFilmModule";
        [XmlIgnore]
        public CheckIsHaveFilmModule CheckIsHaveFilmModule { get; set; }

        private Tape Tape => StickFilmMachineStationManager.Instance.Tape;

        public override bool IniHardware()
        {
            this.CheckIsHaveFilmModule = Modules.FirstOrDefault(m => m.Name == CheckIsHaveFilmModuleName) as CheckIsHaveFilmModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            StickFilmMachineStationManager.Instance.GetRecheckXOffset -= Instance_GetRecheckXOffset;
            StickFilmMachineStationManager.Instance.GetRecheckXOffset += Instance_GetRecheckXOffset; 
            return base.Initialize();
        }

        private double Instance_GetRecheckXOffset(HWindow hWindow)
        {
            double rtn = double.NaN;
            if (this.IsAutoRun.Value)
            {
                var fpc = this.Tape.GetFPCRecheckStrain;
                if (fpc == null) return rtn;
            }

            return this.CheckIsHaveFilmModule.Instance_GetRecheckXOffset(hWindow);
        }


        public override bool PreDoAction()
        {
            return base.PreDoAction();
        }

        public override bool GetIsImmediatelyBusy()
        {
            if (this.IsBusy) return true;

            FPC fpc1 = null;
            FPC fpc2 = null;
            fpc1 = this.Tape.GetFPCRecheckUp1;
            fpc2 = this.Tape.GetFPCRecheckUp2;
            if (fpc1 != null && !fpc1.IsRecheckedHaveUpCompleted && fpc1.IsRolledUp)
            {
                this.IsBusy = true;
                return true;
            }
  

            if (fpc2 != null && !fpc2.IsRecheckedHaveUpCompleted && fpc2.IsRolledUp)
            {
                this.IsBusy = true;
                return true;
            }

            return false;
        }

        public override bool Action(bool isContinual = false)
        {
            bool rtn = true;//= WaitPreStationCompleted();
            this.IsBusy = false;
            FPC fpc1 = null;
            FPC fpc2 = null;
            if (this.IsAutoRun.Value)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return rtn = false;

                    fpc1 = this.Tape.GetFPCRecheckUp1;
                    fpc2 = this.Tape.GetFPCRecheckUp2;
                    if (fpc1 != null && !fpc1.IsRecheckedHaveUpCompleted && fpc1.IsRolledUp) break;
                    if (fpc2 != null && !fpc2.IsRecheckedHaveUpCompleted && fpc2.IsRolledUp) break;
                    Thread.Sleep(200);
                }
            }


            this.IsBusy = true;
            rtn = this.CheckIsHaveFilmModule.UpCamCheckIsHaveFilm();

            if (rtn)
            {
                if (fpc1 != null)
                {
                    fpc1.IsRecheckedHaveOKUp = this.CheckIsHaveFilmModule.Region1OK.Value;
                    fpc1.IsRecheckedHaveUpCompleted = true;
                }
                if (fpc2 != null)
                {
                    fpc2.IsRecheckedHaveOKUp = this.CheckIsHaveFilmModule.Region2OK.Value;
                    fpc2.IsRecheckedHaveUpCompleted = true;
                }
            }

            if (rtn) this.IsBusy = false;
            return rtn;
        }


        public void SaveFPCData(FPC fpc)
        {

            string fileName = LogHelper.Path + $"Tape数据汇总{DateTime.Now.ToString("MM_dd")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");

            if (!File.Exists(fileName))
            {
                logs.Add("开始时间,行数,列数,总数,预检数量,预检OK,预检NG,预检OK1,预检OK2,贴膜数量,复检数量,复检OK,复检NG,复检OK1,复检OK2,异常数量,预检良率%,复检良率%,总良率%");
            }

            //if (FPC?.Products?.Count > 0)
            //{
            //    int prevCount = tray.Products.FindAll(p => p.IsFrontChecked).Count;
            //    int prevOKCount = tray.Products.FindAll(p => p.IsFrontCheckOK).Count;
            //    int prevOK1Count = tray.Products.FindAll(p => p.IsFrontCheckOK1).Count;
            //    int prevOK2Count = tray.Products.FindAll(p => p.IsFrontCheckOK2).Count;

            //    int reCount = tray.Products.FindAll(p => p.IsRechecked).Count;
            //    int reOKCount = tray.Products.FindAll(p => p.IsBehindCheckOK).Count;
            //    int reOK1Count = tray.Products.FindAll(p => p.IsBehindCheckOK1).Count;
            //    int reOK2Count = tray.Products.FindAll(p => p.IsBehindCheckOK2).Count;

            //    int attachedCount = tray.Products.FindAll(p => p.IsAttached).Count;

            //    int ExceptionCount = tray.Products.FindAll(p => p.IsException).Count;

            //    double prevCheckOKRate = prevCount == 0 ? 0 : ((float)prevOKCount) / ((float)prevCount);

            //    double reCheckOKRate = prevCount == 0 ? 0 : ((float)reOKCount) / ((float)reCount);

            //    int AllOKCount = tray.Products.FindAll(p => p.IsBehindCheckOK && !p.IsException).Count;
            //    double AllOKRate = tray.Products.Count == 0 ? 0 : (float)AllOKCount / (float)tray.Products.Count;

            //    logs.Add($"{tray.CreateTime.ToString()},{tray.YNumb.Value},{tray.XNumb.Value},{tray.Products.Count}," +
            //        $"{prevCount},{prevOKCount},{prevCount - prevOKCount},{prevOK1Count},{prevOK1Count}," +
            //        $"{attachedCount}," +
            //        $"{reCount},{reOKCount},{reCount - reOKCount},{reOK1Count},{reOK2Count},{ExceptionCount}," +
            //        $"{prevCheckOKRate},{reCheckOKRate},{AllOKRate}");

            //    LogHelper.WriteFile(logs, fileName);
        }


        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.RecheckCof);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.RecheckCof);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.RecheckCof, logType);
        }
    }
}
