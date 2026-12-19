using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using Brush = System.Windows.Media.Brush;

namespace Mars.SP.HardwareView
{
    [ValueConversion(typeof(EDeviceState),typeof(Brush))]
    public class DeviceState2Brush : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Brush brush = null;
            if (Enum.TryParse(value.ToString(), out EDeviceState eDeviceState))
            {
                switch (eDeviceState)
                {
                    case EDeviceState.Normal:
                        brush = new SolidColorBrush(Colors.White);
                        break;
                    case EDeviceState.Error:
                        brush = new SolidColorBrush(Colors.Red);
                        break;
                    case EDeviceState.Pause:
                        brush = new SolidColorBrush(Colors.Yellow);
                        break;
                    case EDeviceState.Initialized:
                        brush = new SolidColorBrush(Colors.Green);
                        break;
                    default:
                        brush = new SolidColorBrush(Colors.Gray);
                        break;
                }
            }

            return brush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
