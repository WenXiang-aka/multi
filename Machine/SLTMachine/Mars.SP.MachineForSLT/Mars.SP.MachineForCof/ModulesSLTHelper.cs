using Mars.SP.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MachineForSLT
{
    public class ModulesSLTHelper
    {
        public static List<string> GetPositionTrayMoveModuleListNameList()
        {
            return ModuleManager.Instance.GetModuleNames<PositionTrayMoveModule>();
        }

    }
}
