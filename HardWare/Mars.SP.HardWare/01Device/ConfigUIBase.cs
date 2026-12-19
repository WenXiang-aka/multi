using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;

namespace Mars.SP.HardWare
{
    public class ConfigUIBase : DeviceUIBase
    {
        public Size ParentSize { get; set; } = new Size(1000, 800);
        public ConfigUIBase() : base()
        {
        }
        public virtual void LoadConfig() { }
        public virtual void SaveConfig() { }
    }
}
