using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using QuiltsMobileApp.Views.CustomViews;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using PermissionStatus = Plugin.Permissions.Abstractions.PermissionStatus;

namespace QuiltsMobileApp.ViewModels
{
    public class ShipQuiltQRCodePageViewModel : ObservableObjects
    {

        #region Constructor
        public ShipQuiltQRCodePageViewModel(INavigation navigation, Order type)
        {
            Navigation = navigation;
            ShippingDatils = type;
            if (ShippingDatils != null)
            {
                _ = CreateCollection(ShippingDatils.orderNumber);
            }
        }
        #endregion

        #region Methods
        private async Task CreateCollection(string orderNumber)
        {
            try
            {
                IsBusy = true;
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }
                var url = $"/api/Quilts/GetPalletandQuiltdetailsByOrderNumber?orderNumber={orderNumber}&showAll=false";
                var response = await new ApiData().GetDataNew<PalletQuiltDataResponseModel>(url, true);
                if (response == null)
                {
                    Toast.ShortAlert("things went wrong!");
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var listdata = response.Data;
                    for (int i = 0; i < listdata.Count; i++)
                    {
                        if (listdata[i].quilts == null)
                        {
                            listdata[i].PlusIconVisibleOrNot = false;
                        }
                        else
                        {
                            listdata[i].PlusIconVisibleOrNot = true;
                        }
                        QSlist.Add(listdata[i]);

                    }
                    GetShipQuiltsCollection = QSlist;
                    IsSelect = true;
                }
                else if (response.Data == null || response.Data.Count == 0)
                {
                    Toast.ShortAlert(response.Message);
                }
                else
                {
                    Toast.ShortAlert(response.Message);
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

        }

        #endregion

        #region Commands
        public ICommand GotoShipQuiltDetailPageCommand => new Command(async () =>
        {
            if (!IsShipQuilt)
                return;

            ShipQPlist.Clear();
            ShipQPlist.AddRange(GetShipQuiltsCollection.Where(quilt => quilt.IsCheckboxChecked).Select(quilt => quilt.serialNumber));

            await Navigation.PushAsync(new ShipQuiltDetailPage(ShipQPlist, ShippingDatils));
        });


        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });
        public ICommand TogglePopupCommand => new Command(() =>
        {
            ConfirmationPopupVisible = false;
        });
        public ICommand ScanQRCodeCommand => new Command(async () =>
        {
            try
            {
                var page = new ScanQRCodePage();

                var permissions = await new Camera().CheckAndRequestCameraPermission();
                if (permissions == PermissionStatus.Granted)
                {
                    page.viewModel.Value += async (sender, stringparameter) =>
                {
                    if (!string.IsNullOrEmpty(stringparameter))
                    {
                        bool containsItemP = QSlist.Any(item => item.serialNumber.ToLower().Contains(stringparameter.ToLower()));
                        if (containsItemP)
                        {
                            var res = QSlist.Where(x => x.serialNumber.ToLower().Contains(stringparameter.ToLower()));
                            if (res.Any() && res.First() != null)
                            {
                                res.First().IsCheckboxChecked = true;
                            }

                            QSlist = new ObservableCollection<PalletQuiltDataResponseModel>(QSlist.OrderByDescending(i => i.IsCheckboxChecked));
                            GetShipQuiltsCollection = QSlist;
                        }
                        else
                        {
                            await AddQuiltPallet(stringparameter);
                        }
                        page.viewModel.Value = default;
                    }
                };
                    await Navigation.PushAsync(page);
                }

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(e.Message, e.StackTrace, "OK");
                Toast.ShortAlert("Things went wrong!");
            }

        });

        public async Task AddQuiltPallet(string serialNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(serialNumber))
                    return;

                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                string textTrimmed = string.Concat(serialNumber.Where(c => !char.IsWhiteSpace(c)));
                List<string> stringlist = textTrimmed.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                QuiltPalletRequestModel model = new QuiltPalletRequestModel
                {
                    serialNumbers = stringlist,
                    individualQuiltsOnly = false,
                    customerDetailsRequired = false,
                    individualQuiltPallets = false
                };
                var QandPurl = "/api/Quilts/GetQuiltPalletDetailsBySerialNumber";
                var response = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(QandPurl, model, true);

                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var listdata = response.Data;
                    foreach (var item in listdata)
                    {
                        bool alreadyAdded = QSlist.Any(qsItem => qsItem.serialNumber.Equals(item.serialNumber, StringComparison.OrdinalIgnoreCase));

                        if (!alreadyAdded)
                        {
                            item.PlusIconVisibleOrNot = item.quilts != null;
                            QSlist.Add(item);
                            IsSelect = true;
                        }
                        else
                        {
                            Toast.ShortAlert($"{item.serialNumber} already added!");
                        }
                    }
                    GetShipQuiltsCollection = QSlist;
                }
                else
                {
                    Toast.LongAlert(response.Message);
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
        }

        public ICommand SelectAllCommand => new Command(() =>
        {
            if (!IsSelect)
                return;

            if (GetShipQuiltsCollection != null && GetShipQuiltsCollection.Count > 0)
            {
                bool newState = SelectAndClear == "Select All";

                foreach (var quilt in GetShipQuiltsCollection)
                {
                    quilt.IsCheckboxChecked = newState;
                }

                SelectAndClear = newState ? "Clear All" : "Select All";
            }
            else
            {
                SelectAndClear = "Select All";
                Toast.LongAlert("No quilts/pallets added");
            }

        });
        #endregion

        #region Properties

        private bool _confirmPopupvsbl;
        public bool ConfirmationPopupVisible
        {
            get { return _confirmPopupvsbl; }
            set
            {
                _confirmPopupvsbl = value;
                OnPropertyChanged();
            }
        }

        private bool _IsShipQuilt;
        public bool IsShipQuilt
        {
            get { return _IsShipQuilt; }
            set
            {
                _IsShipQuilt = value;
                OnPropertyChanged();
            }
        }


        private ShipQuiltsPageModel _ShipQuilts;
        public ShipQuiltsPageModel ShipQuilts
        {
            get { return _ShipQuilts; }
            set { _ShipQuilts = value; OnPropertyChanged(nameof(ShipQuilts)); }
        }

        private ObservableCollection<PalletQuiltDataResponseModel> _getShipQuiltsCollection;
        public ObservableCollection<PalletQuiltDataResponseModel> GetShipQuiltsCollection
        {
            get { return _getShipQuiltsCollection; }
            set { _getShipQuiltsCollection = value; OnPropertyChanged(); }
        }

        public INavigation Navigation { get; set; }

        private bool _isSelect;
        public bool IsSelect
        {
            get { return _isSelect; }
            set
            {
                _isSelect = value;
                OnPropertyChanged();
            }
        }

        private string _selectAndclear = "Select All";
        public string SelectAndClear
        {
            get { return _selectAndclear; }
            set { _selectAndclear = value; OnPropertyChanged(nameof(SelectAndClear)); }
        }

        private string _popUpmsg;
        public string PopUpMessage
        {
            get { return _popUpmsg; }
            set { _popUpmsg = value; OnPropertyChanged(); }
        }


        private Order ShippingDatils { get; set; }

        private readonly List<string> ShipQPlist = new List<string>();
        private ObservableCollection<PalletQuiltDataResponseModel> QSlist = new ObservableCollection<PalletQuiltDataResponseModel>();

        #endregion

    }
}
