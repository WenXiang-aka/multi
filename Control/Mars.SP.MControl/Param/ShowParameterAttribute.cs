using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ShowParameterAttribute : Attribute
    {
        public ShowParameterAttribute() { }
        public string Category { get; set; } = "通用";
        public int Order { get; set; } = 0;
        public string ToolTip { get; set; }

    }
}
