using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mars.SP.MControl
{
    public class MethodCommandInfo
    {
        public string DisplayName { get; set; }
        public string Category { get; set; }
        public int Order { get; set; }
        public string Icon { get; set; }
        public string ToolTip { get; set; }
        public ICommand Command { get; set; }
        public MethodInfo MethodInfo { get; set; }
    }
}
