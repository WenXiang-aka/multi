using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Mars.SP.Machine
{
    public class PointFXYConverter : IValueConverter
    {
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is PointF pf ? $"{pf.X:F3}, {pf.Y:F3}" : "";
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
        {
            var s = (v as string)?.Split(',');
            if (s?.Length == 2 && float.TryParse(s[0], out var x) && float.TryParse(s[1], out var y))
                return new PointF(x, y);
            return DependencyProperty.UnsetValue;
        }
    }
}
