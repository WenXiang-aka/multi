using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mars.SP.MControl
{
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    public class ButtonableAttribute : Attribute
    {
        public string DisplayName { get; set; }
        public string Category { get; set; } = "通用";
        public int Order { get; set; } = 0;
        public string Icon { get; set; }
        public string ToolTip { get; set; }

        public ButtonableAttribute(string displayName = null)
        {
            DisplayName = displayName;
        }
    }

}
