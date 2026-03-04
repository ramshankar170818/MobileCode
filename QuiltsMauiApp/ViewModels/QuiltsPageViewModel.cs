using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using QuiltsMobileApp.Views.CustomViews;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;
using Microsoft.Maui.ApplicationModel;

namespace QuiltsMobileApp.ViewModels
{
    public class QuiltsPageViewModel : ObservableObjects
    {
        #region Constructor
        public QuiltsPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
        }
        #endregion

        #region Command
        public ICommand QuiltLookUpCommand => new Command(async () =>
        {
            if (!IsQuiltLookUp)
                return;

            await QuiltLookUpList(QuiltSerialNumber);
        });

        private readonly ObservableCollection<QuiltsPageModel> Quilts = new ObservableCollection<QuiltsPageModel>();
        private async Task QuiltLookUpList(string SerialNumber)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            var response = await new ApiData().GetData<QuiltsPageModel>("/api/Quilts/GetQuiltLookUp?serialNumber=" + SerialNumber, true);
            if (response == null)
            {
                IsBusy = false;
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                var listdata = response.Data;
                bool containsItemP = Quilts.Any(item => item.quiltSerialNumber.ToLower().Contains(listdata.quiltSerialNumber.ToLower()));
                if (!containsItemP)
                {
                    listdata.PalletSrlNumb = listdata.palletSerialNumber ?? "--";
                    listdata.CurrentLocation = listdata.currentLocation ?? "--";
                    listdata.LastKnownLocation = listdata.lastKnownLocation ?? "--";
                    listdata.Origin = listdata.origin ?? "--";
                    listdata.Destination = listdata.destination ?? "--";

                    UpdateOrderNickNameFlag(UserSecrets.User_type,listdata.orderNickName);
                    Quilts.Add(listdata);
                    QuiltsCollection = Quilts;
                    QuiltSerialNumber = string.Empty;
                    IsQuiltLookUp = false;
                }
                else
                {
                    Toast.ShortAlert("Already in lookuplist");
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        public ICommand ScanQRCodeCommand => new Command(async () =>
        {
            try
            {
                PermissionStatus permissions = await new Camera().CheckAndRequestCameraPermission();
                if (permissions == PermissionStatus.Granted)
                {
                    var page = new ScanQRCodePage();
                    //page.viewModel.Value += async (sender, stringparameter) => await Scan(stringparameter);
                    page.viewModel.Value += async (sender, stringparameter) =>
                    {
                        await Scan(stringparameter);
                        page.viewModel.Value = default;
                    };
                    await Navigation.PushAsync(page);
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
        });

        public async Task Scan(string stringparameter)
        {
            if (!string.IsNullOrEmpty(stringparameter))
            {
                QuiltSerialNumber = string.Empty;
                IsQuiltLookUp = true;
                await QuiltLookUpList(stringparameter);
            }
            else
            {
                IsQuiltLookUp = false;
            }
            MyDelegate = null;
        }

        public ICommand ToggleCrossCommand => new Command((obj) =>
        {
            var type = obj as QuiltsPageModel;
            QuiltsCollection.Remove(type);
        });
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }
        private bool _isQuiltLookUp;
        public bool IsQuiltLookUp
        {
            get { return _isQuiltLookUp; }
            set
            {
                _isQuiltLookUp = value;
                OnPropertyChanged();
            }
        }

        private bool _isQuiltAdd;
        public bool IsQuiltAdd
        {
            get { return _isQuiltAdd; }
            set
            {
                _isQuiltAdd = value;
                OnPropertyChanged();
            }
        }

        private string _serialNumber;
        public string QuiltSerialNumber
        {
            get { return _serialNumber; }
            set
            {
                _serialNumber = value;
                OnPropertyChanged(nameof(QuiltSerialNumber));
            }
        }


        private ObservableCollection<QuiltsPageModel> _quiltsCollection;
        public ObservableCollection<QuiltsPageModel> QuiltsCollection
        {
            get { return _quiltsCollection; }
            set
            {
                _quiltsCollection = value;
                OnPropertyChanged();
            }
        }



        private bool _showOrderNickName;
        public bool ShowOrderNickName
        {
            get { return _showOrderNickName; }
            set
            {
                _showOrderNickName = value;
                OnPropertyChanged(nameof(ShowOrderNickName));
            }
        }
        #endregion

        #region Methods

        private void UpdateOrderNickNameFlag(string userType, string orderNickName)
        {
            if (string.IsNullOrEmpty(orderNickName))
            {
                ShowOrderNickName = false;
                return;
            }

            if (string.Equals(userType, "Customer Admin",StringComparison.OrdinalIgnoreCase) || 
                string.Equals(userType, "Customer manager", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(userType, "Customer User", StringComparison.OrdinalIgnoreCase))
            {
                ShowOrderNickName = true;
            }
            else
            {
                ShowOrderNickName = false;
            }
        }
        #endregion

    }

}
