using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class ModulesHelper
    {
        public static List<string> GetCylinderModulesNameList()
        {
            return ModuleManager.Instance.GetModuleNames<CylinderModule>();
        }

        public static List<string> GetCylinderListModulesNameList()
        {
            return ModuleManager.Instance.GetModuleNames<CylinderListModule>();
        }


        public static List<string> GetSuckerModuleNames() => ModuleManager.Instance.GetModuleNames<SuckerModule>();

        public static List<string> GetModulesNameList() => ModuleManager.Instance.GetModuleNames<IModule>();
    }
}
