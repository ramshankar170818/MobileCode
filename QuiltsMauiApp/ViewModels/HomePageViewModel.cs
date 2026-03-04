using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Views;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.ViewModels
{
    public class HomePageViewModel : ObservableObjects
    {
        public HomePageViewModel(INavigation navigation)
        {
            UserType = UserSecrets.User_type;
            UserFullName = UserSecrets.UserFull_Name;
            Navigation = navigation;
            if (UserType == "Master Admin" || UserType == "Warehouse User")
            {
                MasterAdminHomeIsVisible = true;
                CompanyAdminHomeIsVisible = false;
                QuiltMaintaintainceVisible = false;
            }
            else if (UserType == "Global Company Admin" || UserType == "Customer Admin" || UserType == "Service Center Manager" || UserType == "Service Center User")
            {
                CompanyAdminHomeIsVisible = true;
                QuiltMaintaintainceVisible = true;
            }
            else
            {
                CompanyAdminHomeIsVisible = true;
                QuiltMaintaintainceVisible = false;
            }
        }

        public ICommand GotoAssignQuiltsPageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new AssignQuiltsPage());

        });
        public ICommand GotoShipQuiltsPageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new ShipQuiltsPage());
        });
        public ICommand GotoReceiveQuiltsPageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new ReceiveQuiltQRCodePage());

        });
        public ICommand GotoQuiltsMaintenancePageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new QuiltsMaintenancePage());

        });
        public ICommand GotoCompanyAdminShipQuiltsPageCommand => new Command(async () =>
        {
            if (UserType == "Service Center Manager" || UserType == "Service Center User")
            {
                await Navigation.PushAsync(new ShipQuiltsPage());
            }
            else
            {
                await Navigation.PushAsync(new CAorLUShipQuiltQRCodePage());
            }
        });
        public ICommand GotoCompanyAdminReceiveQuiltsPageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new ReceiveQuiltQRCodePage());

        });

        private bool _masterAdminHomeIsVisible;
        public bool MasterAdminHomeIsVisible
        {
            get
            {
                return _masterAdminHomeIsVisible;
            }
            set
            {
                _masterAdminHomeIsVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _companyAdminHomeIsVisible;
        public bool CompanyAdminHomeIsVisible
        {
            get
            {
                return _companyAdminHomeIsVisible;
            }
            set
            {
                _companyAdminHomeIsVisible = value;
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
                OnPropertyChanged();
            }
        }

        private string _userFullName;

        public string UserFullName
        {
            get
            {
                return _userFullName;
            }
            set
            {
                _userFullName = value;
                OnPropertyChanged();
            }
        }

        private bool _quiltMaintaince;
        public bool QuiltMaintaintainceVisible
        {
            get { return _quiltMaintaince; }
            set { _quiltMaintaince = value; OnPropertyChanged(); }
        }


        public INavigation Navigation { get; set; }
    }
}
