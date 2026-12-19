using Secs4Net;
using Secs4Net.Sml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Forms;

namespace Mars.SP.HardwareView
{
    [ValueConversion(typeof(SecsMessage), typeof(string))]
    public class SecsMessage2SmlConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            SecsMessage msg = (SecsMessage)value;
            if (msg != null)
            {
                return msg.ToSml();
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
