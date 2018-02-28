using EW.Duenna.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Shapes;

namespace Duenna.WPF.Converters
{
    public class StatusToStyleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is FlightStatus))
                throw new ArgumentException("Value is not a flightstatus");

            var item = (FlightStatus)value;

            switch (item)
            {
                case FlightStatus.VALID:
                    return Application.Current.FindResource("ValidStatus") as Style;
                case FlightStatus.CAUTION:
                    return Application.Current.FindResource("CautionStatus") as Style;
                case FlightStatus.INVALID:
                case FlightStatus.ABORTED:
                case FlightStatus.CRASHED:
                default:
                    return Application.Current.FindResource("InvalidStatus") as Style;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
