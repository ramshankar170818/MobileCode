using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel.Communication;

namespace QuiltsMobileApp.Views
{
    public partial class EditProfilePage : ContentPage
    {
        private readonly EditProfileViewModel _viewModel;
        public EditProfilePage(ProfilePageModel user)
        {
            InitializeComponent();
            BindingContext = _viewModel = new EditProfileViewModel(Navigation);
            userDetails = user;
            _viewModel.UserFirstName = user.firstName;
            _viewModel.UserLastName = user.lastName;
            _viewModel.Email = user.email;
            _viewModel.Location = string.IsNullOrEmpty(user.location.name) ? "Location not set" : user.location.name;
            _viewModel.UserPhoneNumber = user.phoneNumber;
        }

        private ProfilePageModel userDetails { get; set; }
        private void FirstName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(_firstName.Text) || userDetails.firstName == _firstName.Text)
            {
                _viewModel.IsProfileUpdate = false;
            }
            else
            {
                _viewModel.IsAllEntriesFilled();
            }
        }

        private void LastName_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(_lastName.Text) || userDetails.lastName == _lastName.Text)
            {
                _viewModel.IsProfileUpdate = false;
            }
            else
            {
                _viewModel.IsAllEntriesFilled();
            }

        }

        private void PhoneNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(_phoneNumber.Text) || userDetails.phoneNumber == _phoneNumber.Text)
            {
                _viewModel.IsProfileUpdate = false;
            }
            else
            {
                _viewModel.IsAllEntriesFilled();
            }
        }
    }
}
