using QuiltsMobileApp.Interfaces;
using QuiltsMobileApp.Models;
using Rg.Plugins.Popup.Pages;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.ObjectModel;
using Xamarin.Forms;

namespace QuiltsMobileApp.Views.CustomViews
{
    public partial class EolPopupPage : PopupPage
    {
        public event Action<EolPopupPage,(int EolCount, int AutoShipSourceLocationId)> DoneClick;

        private IMessage _toast;
        public EolPopupPage(string message, ObservableCollection<ShipQuiltLocationPageModel> locations)
        {
            InitializeComponent();
            messageLabel.Text = message;
            locationsDropdown.ItemsSource = locations;
            _toast = DependencyService.Get<IMessage>();
        }
       

        private void YesButton_Clicked(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(eolLabel.Text) || locationsDropdown.SelectedItem == null)
            {
                _toast.LongAlert("Please fill all the values");
                return;
            }
            int.TryParse(eolLabel.Text, out int eolCount);
            if(locationsDropdown.SelectedItem is ShipQuiltLocationPageModel locationModel)
            {
                DoneClick.Invoke(this, (eolCount, locationModel.id));
            }
            PopupNavigation.Instance.PopAsync();
        }

        private void DropDown_Tapped(object sender, EventArgs e)
        {
            locationsDropdown.Focus();
        }
    }
}
