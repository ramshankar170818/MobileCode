using RGPopup.Maui.Pages;
using RGPopup.Maui.Services;

namespace QuiltsMobileApp.Views.CustomViews
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AccessWarningPopupPage : PopupPage
    {
        public AccessWarningPopupPage()
        {
            InitializeComponent();
        }

        private void EnableButton_Clicked(object sender, System.EventArgs e)
        {
            try
            {
                PopupNavigation.Instance.PopAsync();
                //CrossPermissions.Current.OpenAppSettings();
                AppInfo.Current.ShowSettingsUI();
            }
            catch (Exception)
            {
                /*Ignore*/
            }
        }

        private void LaterButton_Clicked(object sender, System.EventArgs e)
        {
            PopupNavigation.Instance.PopAsync();
        }
    }
}