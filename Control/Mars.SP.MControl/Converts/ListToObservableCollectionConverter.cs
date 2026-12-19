using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Mars.SP.MControl
{
    public class ListToObservableCollectionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is IEnumerable<object> list)
            {
                return new ObservableCollection<object>(list);
            }

            if (value is System.Collections.IEnumerable enumerable)
            {
                var oc = new ObservableCollection<object>();
                foreach (var item in enumerable)
                {
                    oc.Add(item);
                }
                return oc;
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
