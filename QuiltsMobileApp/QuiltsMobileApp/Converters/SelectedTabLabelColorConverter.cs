using System;
using System.Globalization;
using Xamarin.Forms;

namespace QuiltsMobileApp.Converters
{
    internal class SelectedTabLabelColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((parameter as string) == (value as string))
                return Color.FromHex("#ffffff");
            return Color.FromHex("#8FABC9");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
