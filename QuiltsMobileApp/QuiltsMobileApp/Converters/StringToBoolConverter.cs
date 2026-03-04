using System;
using System.Globalization;
using Xamarin.Forms;

namespace QuiltsMobileApp.Converters
{
    public class StringToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool IsVisible;

            if (!string.IsNullOrEmpty(value as string))
                IsVisible = true;
            else
                IsVisible = false;
            return IsVisible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
