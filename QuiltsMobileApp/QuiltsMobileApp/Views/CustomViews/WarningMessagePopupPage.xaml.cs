using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;

namespace QuiltsMobileApp.Views.CustomViews
{
    public partial class WarningMessagePopupPage : PopupPage
    {
        public WarningMessagePopupPage(string icon, string message)
        {
            InitializeComponent();
            _icon.Source = icon ?? string.Empty;
            _message.Text = message ?? string.Empty;
        }

        private void OkButton_Clicked(object sender, EventArgs e)
        {
            PopupNavigation.Instance.PopAsync();
        }
    }
}