using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mars.SP.HardWare
{
    public interface IDeviceComponent : IDeviceParam
    {
        string ID { get; set; }

        [DataGridColumn("名称")]
        string Name { get; set; }

        [DataGridColumn("模块号")]
        string ModuleName { get; set; }
        Type DviceComponentType { get; }
        EDeviceComponent EDeviceComponent { get; }
        DemoUIBase DemoControl { get; }
        IDevice Parent { get; set; }
    }

    public enum EDeviceComponent
    {
        Axis = 0,
        DI = 1,
        DO = 2,
        AI = 3,
        AO = 4,
        LightChannel = 5,
        Camera = 6,
    }
}
