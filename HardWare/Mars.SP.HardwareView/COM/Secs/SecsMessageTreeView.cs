using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.HardwareView
{
    public class SecsMessageTreeView : TreeView
    {
        static SecsMessageTreeView()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SecsMessageTreeView), new FrameworkPropertyMetadata(typeof(SecsMessageTreeView)));
        }
    }
}
