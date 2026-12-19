using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Mars.SP.MachineForCof
{
    public class Tape
    {
        public Tape() { }

        public ParamDataItemInt FPCCount { get; set; } = new ParamDataItemInt() { Label = "设备内Tape长度", Value = 1, Min = 1 };
        public ParamDataItenNum TapePitch { get; set; } = new ParamDataItenNum() { Label = "TapePitch(mm)", Value = 5, DecimalPlaces = 2, Min = 1 };
        public ParamDataItemInt Width { get; set; } = new ParamDataItemInt() { Label = "产品宽度（PF）", Value = 10, Min = 4, Max = 16 };
        public ParamDataItemInt Height { get; set; } = new ParamDataItemInt() { Label = "产品高度（mm）", Value = 10, Min = 10, Max = 160 };
        public ParamDataItemInt NG1Index { get; set; } = new ParamDataItemInt() { Label = "NG1序号", Value = 1, Min = 1 };
        public ParamDataItemInt NG2Index { get; set; } = new ParamDataItemInt() { Label = "NG2序号", Value = 1, Min = 1 };
        public ParamDataItemInt Attach1Index { get; set; } = new ParamDataItemInt() { Label = "贴膜站1序号", Value = 1, Min = 1 };
        public ParamDataItemInt Attach2Index { get; set; } = new ParamDataItemInt() { Label = "贴膜站2序号", Value = 1, Min = 1 };
        public ParamDataItemInt Roll1Index { get; set; } = new ParamDataItemInt() { Label = "滚压站1序号", Value = 1, Min = 1 };
        public ParamDataItemInt Roll2Index { get; set; } = new ParamDataItemInt() { Label = "滚压站2序号", Value = 1, Min = 1 };
        public ParamDataItemInt RecheckUp1Index { get; set; } = new ParamDataItemInt() { Label = "上复检1序号", Value = 1, Min = 1 };
        public ParamDataItemInt RecheckUp2Index { get; set; } = new ParamDataItemInt() { Label = "上复检2序号", Value = 1, Min = 1 };
        public ParamDataItemInt RecheckStrainIndex { get; set; } = new ParamDataItemInt() { Label = "上复检拉直序号", Value = 1, Min = 1 };
        //public Queue<FPC> FPCQueue { get; set; } = new Queue<FPC>();
        public List<FPC> FPCCollection { get; set; } = new List<FPC>();

        public void FPCCollectionClear()
        {
            FPCCollection.Clear();
            FPC.FPCIndex = 0;
        }

        public FPC GetNG1Index => FPCCollection.Count >= NG1Index.Value ? FPCCollection[NG1Index.Value - 1] : null;
        public FPC GetNG2Index => FPCCollection.Count >= NG2Index.Value ? FPCCollection[NG2Index.Value - 1] : null;
        public FPC GetFPCAttach1 => FPCCollection.Count >= Attach1Index.Value ? FPCCollection[Attach1Index.Value - 1] : null;
        public FPC GetFPCAttach2 => FPCCollection.Count >= Attach2Index.Value ? FPCCollection[Attach2Index.Value - 1] : null;
        public FPC GetFPCRoll1 => FPCCollection.Count >= Roll1Index.Value ? FPCCollection[Roll1Index.Value - 1] : null;
        public FPC GetFPCRoll2 => FPCCollection.Count >= Roll2Index.Value ? FPCCollection[Roll2Index.Value - 1] : null;
        public FPC GetFPCRecheckUp1 => FPCCollection.Count >= RecheckUp1Index.Value ? FPCCollection[RecheckUp1Index.Value - 1] : null;
        public FPC GetFPCRecheckUp2 => FPCCollection.Count >= RecheckUp2Index.Value ? FPCCollection[RecheckUp2Index.Value - 1] : null;
        public FPC GetFPCRecheckStrain => FPCCollection.Count >= RecheckStrainIndex.Value ? FPCCollection[RecheckStrainIndex.Value - 1] : null;
        public ParamDataItemColor ProCheckNGColor { get; set; } = new ParamDataItemColor() { Label = "预检NG颜色", Value = Colors.Gray };
        public ParamDataItemColor AttachNGColor { get; set; } = new ParamDataItemColor() { Label = "贴膜偏移NG颜色", Value = Colors.Gray };
        public ParamDataItemColor ReCheckIsHaveNGClor { get; set; } = new ParamDataItemColor() { Label = "复检有无NG颜色", Value = Colors.Gray };

        /// <summary>
        /// 在Tape上获取FPC
        /// </summary>
        /// <param name="index">从1开始</param>
        /// <returns></returns>
        public FPC GetFPCByIndex(int index)=> FPCCollection.Count >= index ? FPCCollection[index - 1] : null;

        public ObservableCollection<ParamDataItem> ParamDatas => new ObservableCollection<ParamDataItem>() {
            FPCCount, TapePitch,Width,Height,NG1Index,NG2Index,/*Attach1Index,Attach2Index,*/Roll1Index,Roll2Index,RecheckUp1Index,RecheckUp2Index,RecheckStrainIndex,ProCheckNGColor,AttachNGColor,ReCheckIsHaveNGClor};
        public void RemoveFPC()
        {
            while (FPCCollection.Count > this.FPCCount.Value)
                FPCCollection.RemoveAt(FPCCollection.Count - 1);
        }
    }

    public class FPC : NotifyPropertyChanged
    {
        public static int FPCIndex = 0;
        public FPC()
        {
            FPCIndex++;
            Index = FPCIndex;
        }
        public int Index { get; set; }
        public ParamDataItemInt Width { get; set; } = new ParamDataItemInt() { Label = "产品宽度（PF）", Value = 10, Min = 4, Max = 16 };
        public bool IsPreCheckOK { get; set; }
        public bool IsAttachedUp { get; set; }
        public bool IsAttachedDown { get; set; }
        public bool IsRecheckedUp { get; set; }
        public bool IsRecheckOKUp { get; set; }
        public PointXYR RecheckUpOffset { get; set; }
        public bool IsRecheckedDown { get; set; }
        public bool IsRecheckOKDown { get; set; }
        public PointXYR RecheckDownOffset { get; set; }
        public bool IsRolledUp { get; set; }
        public bool IsRolledDown { get; set; }
        public bool IsRecheckedHaveOKUp { get; set; }
        public bool IsRecheckedHaveOKDown { get; set; }
        public bool IsRecheckedHaveUpCompleted { get; set; }
        public bool IsRecheckedHaveDownCompleted { get; set; }

    }
}
