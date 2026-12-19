using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Microsoft.Win32;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView.MotionCard
{
    /// <summary>
    /// MotionCardConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class MotionCardConfigView
    {
        private MotionCardBase _motionCardBase;
        private MotionCardParam _motionCardParam;

        private string _cardName;
        public string CardName
        {
            get => this._motionCardBase.Name;
            set
            {
                UpdateProperty(ref this._cardName, value);
                this._motionCardBase.Name = value;
            }
        }

        private uint _cardNo = 0;
        public uint CardNo
        {
            get => this._motionCardParam.CardNo;
            set 
            {
                UpdateProperty(ref this._cardNo, value); 
                this._motionCardParam.CardNo = value;
            }
        }

        private string _cardConfigPath;
        public string CardConfigPath
        {
            get => this._cardConfigPath;
            set { UpdateProperty(ref this._cardConfigPath, value); }
        }

        private bool _isVisualLoad = false;
        public bool IsVisualLoad
        {
            get => this._isVisualLoad;
            set { UpdateProperty(ref this._isVisualLoad, value); }
        }

        public MotionCardBase MotionCardBase
        {
            get => this._motionCardBase;
            set => this._motionCardBase = value;
        }
        public MotionCardConfigView()
        {
            InitializeComponent();
            this.DataContext = this;
            //this.Loaded += MotionCardConfigView_Loaded;
        }

        //private void MotionCardConfigView_Loaded(object sender, RoutedEventArgs e)
        //{
        //    if (!this.IsLoad)
        //    {
        //        this.ComponentConfigView.IniUI();
        //        this.IsLoad = true;
        //    }
        //}

        public MotionCardConfigView(MotionCardBase motionCard) : this()
        {
            this._motionCardBase = motionCard;
            if (this._motionCardBase != null) this._motionCardParam = this._motionCardBase.DeviceParam as MotionCardParam;
        }

        private void BtnSelectConfigPath_Click(object sender, RoutedEventArgs e)
        {
            this.CardConfigPath = FileHelper.ShowWindowAndFileName();
        }

        private void BtnIniCard_Click(object sender, RoutedEventArgs e)
        {
            if (this.IsVisualLoad)
            {
                CardVisaulLoad();
            }
            else
            {
                this._motionCardBase.Initialize();
            }
        }

        private void CardVisaulLoad()
        {
            List<string> axes = new List<string>();
            List<string> dis = new List<string>();
            List<string> dos = new List<string>();
            List<string> ais = new List<string>();
            List<string> aos = new List<string>();
            List<string[]> strings = new List<string[]>();
           
            if (string.IsNullOrEmpty(this.CardConfigPath))
            {
                MessageBox.Show("请选择对应文件！");
                return;
            }

            this.ReadMotionCard(this.CardConfigPath, ref axes, ref dis, ref dos, ref ais, ref aos);
            this._motionCardParam.CardNo = 0; ;
            this._motionCardBase.VirtualInitialize(axes, dis, dos, ais, aos);
            this.ComponentConfigView.IniUI();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            DevicesManager.Instance.Save();
            this.ComponentConfigView.IniUI();
        }

        public  bool ReadMotionCard(string filePathName, ref List<string> lAxis, ref List<string> lDI, ref List<string> lDO, ref List<string> lAI, ref List<string> lAO)
        {
            bool rtn = false;
            List<string[]> list = new List<string[]>();
            if (IOHelper.ReadCSV(filePathName, new char[] { ',' }, ref list))
            {
                lDI.Clear();
                lDO.Clear();
                lAI.Clear();
                lAO.Clear();
                lAxis.Clear();

                foreach (var item in list)
                {
                    if (item[0].ToUpper().Contains("DI"))
                    {
                        lDI.Add(item[1]);
                        lDI.Add(item[2]);
                    }
                    if (item[3].ToUpper().Contains("DO"))
                    {
                        lDO.Add(item[4]);
                        lDO.Add(item[5]);
                    }
                    if (item[6].ToUpper().Contains("AI"))
                    {
                        lAI.Add(item[7]);
                        lAI.Add(item[8]);
                    }
                    if (item[9].ToUpper().Contains("AO"))
                    {
                        lAO.Add(item[10]);
                        lAO.Add(item[11]);
                    }
                    if (item[12].ToUpper().Contains("AXIS"))
                    {
                        lAxis.Add(item[13]);
                        lAxis.Add(item[14]);
                    }
                }
            }

            return rtn;
        }

    }
}
