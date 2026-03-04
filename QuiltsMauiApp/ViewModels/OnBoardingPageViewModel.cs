using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class OnBoardingPageViewModel : ObservableObjects
    {
        #region Constructor
        public OnBoardingPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
        }
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        private string _email;
        public string emailId
        {
            get { return _email; }
            set
            {
                _email = value;
                ImageVisibleEmail = "blue_user.png";
                OnPropertyChanged(nameof(emailId));
            }
        }

        private string _password;
        public string password
        {
            get { return _password; }
            set
            {
                _password = value;
                ImageVisiblePassword = "blue_lock.png";
                OnPropertyChanged(nameof(password));
            }
        }

        private string _imageVisibleemail = "grayUser";
        public string ImageVisibleEmail
        {
            get { return _imageVisibleemail; }
            set { _imageVisibleemail = value; OnPropertyChanged(); }
        }

        private string _imageVisiblepassword = "grayLock";
        public string ImageVisiblePassword
        {
            get { return _imageVisiblepassword; }
            set { _imageVisiblepassword = value; OnPropertyChanged(); }
        }

        private string _imageVisible = "eye.png";
        public string ImageVisible
        {
            get { return _imageVisible; }
            set { _imageVisible = value; OnPropertyChanged(); }
        }

        private bool _isLoggedIn;
        public bool IsLoggedIn
        {
            get { return _isLoggedIn; }
            set
            {
                _isLoggedIn = value;
                OnPropertyChanged();
            }
        }

        private bool _isemailValid;
        public bool IsEmailValid
        {
            get { return _isemailValid; }
            set { _isemailValid = value; OnPropertyChanged(nameof(IsEmailValid)); }
        }

        private bool _ispassValid;
        public bool IsPasswordValid
        {
            get { return _ispassValid; }
            set { _ispassValid = value; OnPropertyChanged(nameof(IsPasswordValid)); }
        }

        private bool _emailfrbrdrclr;
        public bool EmailFrameBorderColor
        {
            get { return _emailfrbrdrclr; }
            set { _emailfrbrdrclr = value; OnPropertyChanged(); }
        }

        private bool _passfrmbrdrclr;

        public bool PasswordFrameBorderColor
        {
            get { return _passfrmbrdrclr; }
            set { _passfrmbrdrclr = value; OnPropertyChanged(); }
        }

        internal void IsAllEntriesFilled()
        {
            if (!string.IsNullOrEmpty(emailId) && !string.IsNullOrEmpty(password))
            {
                if (IsEmailValid && IsPasswordValid)
                {
                    IsLoggedIn = true;
                }
                else
                {
                    IsLoggedIn = false;
                }
            }
            else
            {
                IsLoggedIn = false;
            }
        }

        private bool _isPasswordVisible = true;
        public bool IsPasswordVisible
        {
            get { return _isPasswordVisible; }
            set { _isPasswordVisible = value; OnPropertyChanged(); }
        }

        private string _lblEmailError;
        public string LblEmailError
        {
            get
            {
                return _lblEmailError;
            }
            set
            {
                _lblEmailError = value;
                OnPropertyChanged();
            }
        }

        private string _lblPasswordError;
        public string LblPasswordError { get { return _lblPasswordError; } set { _lblPasswordError = value; OnPropertyChanged(); } }


        #endregion

        #region Commands
        public ICommand PasswordShowHideCommand => new Command(() =>
        {
            if (IsPasswordVisible)
            {
                IsPasswordVisible = false;
                ImageVisible = "hide.png";
            }
            else
            {
                IsPasswordVisible = true;
                ImageVisible = "eye.png";
            }
        });
        public ICommand ForgotPasswordCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new ForgotPasswordPage(), false);
        });
        public ICommand LoginCommand => new Command(async () =>
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }

                if (IsEmailValid && IsPasswordValid && !string.IsNullOrEmpty(emailId) && !string.IsNullOrEmpty(password))
                {

                    IsBusy = true;
                    var loginDetails = new LoginPageModel()
                    {
                        emailId = emailId.Trim(),
                        password = password,
                        loginSourceId = 2
                    };

                    var response = await new ApiData().PostData<UserResponseModel>(ApiEndpoints.Login, loginDetails, false);

                    if (response == null)
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }

                    if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                    {
                        UserSecrets.User_Id = response.Data.userId;
                        if (response.Data.locationId != null)
                        {
                            UserSecrets.Location_Id = (int)response.Data.locationId;
                        }
                        await UserSecrets.SetAccessToken(response.Data.token);
                        UserSecrets.User_type = response.Data.roles[0];
                        UserSecrets.User_Email = response.Data.email;
                        UserSecrets.UserFull_Name = response.Data.userFullName;
                        UserSecrets.Is_Freight_Forwarder = response.Data.isFreightForwarder;
                        UserSecrets.Customer_Group_Id = response.Data.custGroupId;
                        if (response.Data.companyId != null && response.Data.companyId != 0)
                        {
                            UserSecrets.Company_Id = (int)response.Data.companyId;
                        }
                        if (!string.IsNullOrEmpty(UserSecrets.User_type))
                        {
                            // TODO Xamarin.Forms.Device.RuntimePlatform is no longer supported. Use Microsoft.Maui.Devices.DeviceInfo.Platform instead. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#device-changes
                            if (Device.RuntimePlatform == Device.Android)
                            {
                                Application.Current.MainPage = new NavigationPage(new TabbedPage1());
                            }
                            else
                            {
                                await Application.Current.MainPage.Navigation.PushAsync(new TabbedPage1());
                            }
                        }
                    }
                    else
                    {
                        Toast.LongAlert(response.Message);
                    }
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally
            {
                IsBusy = false;
            }
        });
        #endregion

    }

}
