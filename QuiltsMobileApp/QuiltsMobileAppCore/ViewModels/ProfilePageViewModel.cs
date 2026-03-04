using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using QuiltsMobileApp.Views.CustomViews;
using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using Microsoft.Maui.Devices.Sensors;
using RGPopup.Maui.Services;


namespace QuiltsMobileApp.ViewModels
{
    public class ProfilePageViewModel : ObservableObjects
    {
        #region Constructor
        public ProfilePageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            UserType = UserSecrets.User_type;
            UserRole = UserType == "Customer User" || UserType == "Consignment User" || UserType == "Service Center User" ? UserType + " (for mobile use only)" : UserType;
            IsLocationVisible = UserType != "Master Admin" && UserType != "Warehouse Admin" && UserType != "Consignment Admin" && UserType != "Customer Admin";
            OnStart();
            InternetConnectivity();
        }

        #endregion

        #region methods
        private async void OnStart()
        {
            await GetProfileDetail();
        }

        private void InternetConnectivity()
        {
            Connectivity.ConnectivityChanged += Connectivity_ConnectivityChanged;
        }

        private async void Connectivity_ConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
        {
            if (Connectivity.NetworkAccess == NetworkAccess.Internet)
            {
                if (User == null)
                {
                    await GetProfileDetail();
                }
            }
            else
            {
                NoInternetConnected = true;
                int _countSeconds = 3;
                // TODO Xamarin.Forms.Device.StartTimer is no longer supported. Use Microsoft.Maui.Dispatching.DispatcherExtensions.StartTimer instead. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#device-changes
                Device.StartTimer(TimeSpan.FromSeconds(1), () =>
                {
                    _countSeconds--;
                    if (_countSeconds == 0)
                    {
                        NoInternetConnected = false;
                    }
                    return Convert.ToBoolean(_countSeconds);
                });
            }
        }

        public async Task GetProfileDetail()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            var response = await new ApiData().GetData<ProfilePageModel>("/api/User/profile", true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                IsBusy = false;
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                User = response.Data;
                Location = string.IsNullOrEmpty(User.location.name) ? "Location not set" : response.Data.location.name;
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        #endregion

        #region Commands

        public ICommand EditProfileThreeDotCommand => new Command(() =>
        {
            IsEditPopupbupVisible = !IsEditPopupbupVisible;
        });

        public ICommand GoToEditProfilePageCommand => new Command(async () =>
        {
            IsEditPopupbupVisible = false;
            if (User != null)
            {
                await Navigation.PushAsync(new EditProfilePage(User));
            }
        });

        public ICommand GoToChangePasswordPageCommand => new Command(async () =>
        {
            IsEditPopupbupVisible = false;
            await Navigation.PushAsync(new ChangepasswordPage());
        });

        public ICommand LogoutPopupCommand => new Command(async () =>
        {
            IsEditPopupbupVisible = false;

            var page = new LogoutPopupPage();
            page.LogoutAction += async (sender, boolparameter) =>
            {
                if (boolparameter)
                {
                    await new ApiData().PostData<string>(ApiEndpoints.TrackLogintime, null, true);

                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());

                }
            };
            await PopupNavigation.Instance.PushAsync(page);

        });

        public ICommand HelpCommand => new Command(async () =>
        {
            IsEditPopupbupVisible = false;
            await Navigation.PushAsync(new HelpPage());
        });

        public ICommand ToggleLogoutCancelPopupCommand => new Command(async () =>
        {
            await PopupNavigation.Instance.PopAsync();
        });

        public ICommand TogglePopupCommand => new Command(() =>
        {
            IsEditPopupbupVisible = false;
        });

        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        private ProfilePageModel _user;
        public ProfilePageModel User
        {
            get
            {
                return _user;
            }
            set
            {
                _user = value;
                OnPropertyChanged("User");
            }
        }


        private string _location;
        public string Location
        {
            get
            {
                return _location;
            }
            set
            {
                _location = value;
                OnPropertyChanged();
            }

        }

        private bool _isEditPopupVisible;
        public bool IsEditPopupbupVisible
        {
            get
            {
                return _isEditPopupVisible;
            }
            set
            {
                _isEditPopupVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isLogoutPopupIsVisible;
        public bool IsLogoutPopupIsVisible
        {
            get
            {
                return _isLogoutPopupIsVisible;
            }
            set
            {
                _isLogoutPopupIsVisible = value;
                OnPropertyChanged();
            }
        }

        private string _userType;
        public string UserType
        {
            get
            {
                return _userType;
            }
            set
            {
                _userType = value;
                OnPropertyChanged(nameof(UserType));
            }
        }

        private string _userRole;
        public string UserRole
        {
            get { return _userRole; }
            set { _userRole = value; OnPropertyChanged(); }
        }

        private bool _isLocVisible;
        public bool IsLocationVisible
        {
            get
            {
                return _isLocVisible;
            }
            set
            {
                _isLocVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _noInternet;
        public bool NoInternetConnected
        {
            get { return _noInternet; }
            set { _noInternet = value; OnPropertyChanged(nameof(NoInternetConnected)); }
        }

        #endregion

    }
}
