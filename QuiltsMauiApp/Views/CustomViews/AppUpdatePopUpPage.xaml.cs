using Plugin.LatestVersion;
using RGPopup.Maui.Pages;

namespace QuiltsMobileApp.Views.CustomViews
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AppUpdatePopUpPage : PopupPage
    {
        public AppUpdatePopUpPage()
        {
            InitializeComponent();
            // TODO Xamarin.Forms.Device.RuntimePlatform is no longer supported. Use Microsoft.Maui.Devices.DeviceInfo.Platform instead. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#device-changes
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                _storeName.Text = "Google Play Store";
            }
            else
            {
                _storeName.Text = "App Store";
            }
        }

        private async void Update_Clicked(object sender, System.EventArgs e)
        {
            await CrossLatestVersion.Current.OpenAppInStore();
        }
    }
}