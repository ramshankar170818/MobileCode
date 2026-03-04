using System;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Controls
{
    public class CustomPicker : Picker
    {
        public CustomPicker()
        {
        }
        public static readonly BindableProperty ImageProperty =
            BindableProperty.Create(nameof(Image), typeof(string), typeof(CustomPicker), string.Empty);

        public string Image
        {
            get { return (string)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }
        public static readonly BindableProperty BorderColorProperty =
            BindableProperty.Create(nameof(BorderColor),
                typeof(Color), typeof(CustomEntry), Colors.Gray);



        [Obsolete]
        public static readonly BindableProperty BorderWidthProperty =
            BindableProperty.Create(nameof(BorderWidth), typeof(int),
                typeof(CustomEntry), GetOnPlatform<int>(1,2,2));

        [Obsolete]
        public static readonly BindableProperty CornerRadiusProperty =
            BindableProperty.Create(nameof(CornerRadius),
                typeof(double), typeof(CustomEntry), GetOnPlatform<double>(6,7,7));



        // Gets or sets BorderColor value  
        public Color BorderColor
        {
            get => (Color)GetValue(BorderColorProperty);
            set => SetValue(BorderColorProperty, value);
        }

        // Gets or sets BorderWidth value  
        [Obsolete]
        public int BorderWidth
        {
            get => (int)GetValue(BorderWidthProperty);
            set => SetValue(BorderWidthProperty, value);
        }

        // Gets or sets CornerRadius value  
        [Obsolete]
        public double CornerRadius
        {
            get => (double)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public static T GetOnPlatform<T>(T android, T ios, T windows) where T : struct
        {
            switch (Device.RuntimePlatform)
            {
                case Device.Android:
                    return android;
                case Device.iOS:
                    return ios;
                case Device.UWP:
                    return windows;
                default:
                    throw new NotSupportedException($"Platform {Device.RuntimePlatform} is not supported.");
            }
        }

    }
}
