using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class SetOutPutGetInputWithErrCheckModule : SetOutPutGetInputModule
    {
        [Order(3)]
        [Browsable(true)]
        [DisplayName("异常输入集合")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalInputsNameAndStateList",
        SourceItemType = typeof(IONameAndState), DisplayProperties = new string[] { "Name", "State" }, WindowTitle = "选择输出")]
        public List<IONameAndState> ErrorInputStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        public List<(DigitalInputBase, bool)> ErrorInputs { get; private set; } = new List<(DigitalInputBase, bool)>();

        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItemBool IsCheckErrInput { get; set; } = new ParamDataItemBool() { Label = "检测异常输入信号" };
        public override bool Create()
        {
            return true;
        }

        public override bool IniHardware()
        {
            bool result = base.IniHardware();

            foreach (var item in ErrorInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.ErrorInputs.Add((input, item.State));
                }
                else
                {
                    return result;
                }
            }

            result = true;
            return result;
        }

        public override bool Initialize()
        {
            base.Initialize();
            bool result = base.Initialize();
            foreach (var item in ErrorInputs)
            {
                if (!this.HardWaresAndParams.DeviceComponents.Contains(item.Item1))
                    this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            this.AddCommandAndParam(this._commands, _paramItems, "通用", CategoryCommon);
            return result;
        }

        public bool CheckErrorInput()
        {
            if (!IsCheckErrInput.Value || ErrorInputs.Count == 0)
                return false;
            this.CheckInputStateAny(ErrorInputs, out bool isErr);
            return isErr;
        }
    }             
}
