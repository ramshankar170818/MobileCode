using QuiltsMobileApp.ViewModels;
using RGPopup.Maui.Pages;
using RGPopup.Maui.Services;
using System;

namespace QuiltsMobileApp.Views.CustomViews
{
    public partial class AssignPalletUpdateWarningPopupPage : PopupPage
    {
        public AssignPalletUpdateWarningPopupPage()
        {
            InitializeComponent();
            BindingContext = new AssignQuiltQRCodePageViewModel();
        }

        public EventHandler<bool> ActionUpdate { get; set; }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            var scanresult = true;
            ActionUpdate?.Invoke(this, scanresult);
            await PopupNavigation.Instance.PopAsync();
        }
    }
}
