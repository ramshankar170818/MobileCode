using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Devices.Sensors;

namespace QuiltsMobileApp.ViewModels
{
    public class EditProfileViewModel : ObservableObjects
    {
        #region Contructor
        public EditProfileViewModel(INavigation navigation)
        {
            Navigation = navigation;
            AppStaticData.RunMethod = false;
            UserType = UserSecrets.User_type;
            CompanyId = (int)UserSecrets.Company_Id;
            GetUserType();
        }

        #endregion

        #region Methods

        private void GetUserType()
        {
            if (UserType == "Master Admin" || UserType == "Warehouse User" || UserType == "Consignment Admin")
            {
                IsLocationPickerVisible = false;
            }
            else
            {
                IsLocationPickerVisible = true;
                IsLocationChangeEnable = false;
            }
        }
        public async Task GetAllLocations(int companyid)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return;
            }

            var response = await new ApiData().GetDataNew<LocationListModel>($"/api/Locations/GetLocationsByCustomerGroupId/{companyid}", true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                var locationLists = response.Data;
                locationLists[locationLists.Count - 1].Seperator = false;
                LocationList = locationLists;
                LocationListHeight = LocationList.Count * 40;
                if (LocationList.Count > 10)
                {
                    LocationListHeight = 400;
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
        }

        internal void IsAllEntriesFilled()
        {
            if (!string.IsNullOrEmpty(UserFirstName) && !string.IsNullOrEmpty(UserPhoneNumber) && !string.IsNullOrEmpty(UserLastName) && IsPhoneValid)
            {
                IsProfileUpdate = true;
            }
            else
            {
                IsProfileUpdate = false;
            }
        }
        #endregion


        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });
        public ICommand ChangeLocationCommand => new Command(() =>
        {
            if (LocationList != null)
            {
                LocationListVisible = !LocationListVisible;
            }

        });
        public ICommand TogglePopupCommand => new Command(() =>
        {
            LocationListVisible = false;
        });
        public ICommand SelectLocationCommand => new Command(() =>
        {
            Location = SelectedLocation.name;
            LocationListVisible = false;
            IsProfileUpdate = true;
        });

        public ICommand SaveEditProfileCommand => new Command(async () =>
        {
            if (!IsProfileUpdate)
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                if (!string.IsNullOrEmpty(UserFirstName) && !string.IsNullOrEmpty(UserLastName)
                    && !string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(UserPhoneNumber) && IsPhoneValid)
                {
                    var userid = UserSecrets.User_Id;
                    int locationId = SelectedLocation == null ? (int)UserSecrets.Location_Id : SelectedLocation.id;
                    EditProfileRequestModel model = new EditProfileRequestModel
                    {
                        id = userid,
                        firstName = UserFirstName,
                        lastName = UserLastName,
                        phoneNumber = UserPhoneNumber,
                        locationId = locationId
                    };
                    var response = await new ApiData().PostData<EditProfileResponseModel>(ApiEndpoints.UpdateProfile, model, true);
                    if (response == null)
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }

                    if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                    {
                        AppStaticData.RunMethod = true;
                        UserSecrets.UserFull_Name = $"{UserFirstName} {UserLastName}";
                        await Navigation.PopAsync();
                        Toast.ShortAlert(response.Message);
                    }
                    else
                    {
                        Toast.LongAlert(response.Message);
                    }
                }
            }
            catch (Exception)
            {
                /*Ignore*/
            }
            finally
            {
                IsBusy = false;
            }
        });
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        private bool _isUpdate;
        public bool IsProfileUpdate
        {
            get
            {
                return _isUpdate;
            }
            set
            {
                _isUpdate = value;
                OnPropertyChanged();
            }
        }


        private bool _isLocationPickerVisible;
        public bool IsLocationPickerVisible
        {
            get
            {
                return _isLocationPickerVisible;
            }
            set
            {
                _isLocationPickerVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _locListvsbl;
        public bool LocationListVisible
        {
            get { return _locListvsbl; }
            set
            {
                _locListvsbl = value;
                OnPropertyChanged(nameof(LocationListVisible));
            }
        }

        private bool _isLocenbl;
        public bool IsLocationChangeEnable
        {
            get { return _isLocenbl; }
            set
            {
                _isLocenbl = value;
                OnPropertyChanged(nameof(IsLocationChangeEnable));
            }
        }


        private string _userfirstname;
        public string UserFirstName
        {
            get
            {
                return _userfirstname;
            }
            set
            {
                _userfirstname = value;
                OnPropertyChanged(nameof(UserFirstName));
            }
        }

        private string _userlastname;
        public string UserLastName
        {
            get
            {
                return _userlastname;
            }
            set
            {
                _userlastname = value;
                OnPropertyChanged(nameof(UserLastName));
            }
        }

        private string _email;
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                _email = value;
                OnPropertyChanged();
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

        private string _userphoneNumber;
        public string UserPhoneNumber
        {
            get
            {
                return _userphoneNumber;
            }
            set
            {
                _userphoneNumber = value;
                OnPropertyChanged(nameof(UserPhoneNumber));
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
                OnPropertyChanged();
            }
        }

        private int _companyId;
        public int CompanyId
        {
            get { return _companyId; }
            set
            {
                _companyId = value;
                OnPropertyChanged(nameof(CompanyId));
            }
        }

        private LocationListModel _selectedLocation;
        public LocationListModel SelectedLocation
        {
            get { return _selectedLocation; }
            set { _selectedLocation = value; OnPropertyChanged(); }
        }


        private ObservableCollection<LocationListModel> _locList;
        public ObservableCollection<LocationListModel> LocationList
        {
            get { return _locList; }
            set
            {
                _locList = value;
                OnPropertyChanged(nameof(LocationList));
            }
        }

        private bool _phoneValid;
        public bool IsPhoneValid
        {
            get { return _phoneValid; }
            set
            {
                _phoneValid = value;
                OnPropertyChanged();
            }
        }

        private int _loclistHeight;
        public int LocationListHeight
        {
            get { return _loclistHeight; }
            set
            {
                _loclistHeight = value;
                OnPropertyChanged(nameof(LocationListHeight));
            }
        }


        #endregion

    }
}
