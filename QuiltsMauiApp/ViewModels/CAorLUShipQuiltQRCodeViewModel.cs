using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using QuiltsMobileApp.Views.CustomViews;
using System;
using System.Collections.Generic;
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
    public class CAorLUShipQuiltQRCodeViewModel : ObservableObjects
    {

        #region Constructor
        public CAorLUShipQuiltQRCodeViewModel(INavigation navigation)
        {
            Navigation = navigation;
            SelectAndClear = "Select All";
            CreatePalletVisible = UserSecrets.User_type != "Consignment User";
        }

        #endregion

        #region Methods
        public async Task AddQuiltPallet(string serialNumber)
        {
            try
            {
                if (!IsQuiltAdd || string.IsNullOrEmpty(serialNumber))
                    return;

                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                string textTrimmed = new string(serialNumber.Where(c => !Char.IsWhiteSpace(c)).ToArray());
                // string textTrimmed = string.Concat(serialNumber.Where(c => !Char.IsWhiteSpace(c)));
                List<string> stringlist = textTrimmed.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();

                var model = new QuiltPalletRequestModel
                {
                    serialNumbers = stringlist,
                    individualQuiltsOnly = false,
                    customerDetailsRequired = false,
                    individualQuiltPallets = false
                };

                if (AppStaticData.IsMockPalletCreated)
                {
                    var mockResponse = await new ApiData().PostDataNew<MockPalletDataResponseModel>(ApiEndpoints.GetQuiltPalletDetailsBySerialNumber, model, true);
                    if (mockResponse == null)
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }

                    if (mockResponse.StatusCode == Constants.HttpStatusCodeOk && mockResponse.Data != null)
                    {
                        var listdata = mockResponse.Data;
                        for (int i = 0; i < listdata.Count; i++)
                        {

                            bool containsItemP = MockPlist.Any(item => item.serialNumber.ToLower().Contains(listdata[i].serialNumber.ToLower()));
                            if (!containsItemP)
                            {
                                MockPlist.Add(listdata[i]);
                                EnteredQuiltOrPalletSrlNumber = string.Empty;
                                IsQuiltAdd = false;
                            }
                            else
                            {
                                Toast.ShortAlert(listdata[i].serialNumber + " already added!");
                            }
                        }
                        MockPalletforUpdate = MockPlist;
                        AppStaticData.IsMockPalletCreated = false;
                        IsSelect = true;
                    }
                    else
                    {
                        Toast.LongAlert(mockResponse.Message);
                    }

                    return;
                }

                var response = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(ApiEndpoints.GetQuiltPalletDetailsBySerialNumber, model, true);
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
                        bool containsItemP = QPlist.Any(qpItem => qpItem.serialNumber.Equals(item.serialNumber, StringComparison.OrdinalIgnoreCase));

                        if (!containsItemP)
                        {
                            item.PlusIconVisibleOrNot = item.quilts != null;
                            QPlist.Add(item);
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                        }
                        else
                        {
                            Toast.ShortAlert(item.serialNumber + " already added!");
                        }
                    }

                    QuiltPalletforUpdate = QPlist;
                    IsSelect = true;
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception ee) 
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally
            {
                IsBusy = false;
            }
        }

        #endregion

        #region Commands
        public ICommand AddButtonCommand => new Command(async () =>
        {
            await AddQuiltPallet(EnteredQuiltOrPalletSrlNumber);
        });
        public ICommand GotoShipQuiltDetailPageCommand => new Command(async () =>
        {
            if (IsShipQuilt)
            {
                ShipQPlist.Clear();
                if (QuiltPalletforUpdate != null)
                {
                    for (int i = 0; i < QuiltPalletforUpdate.Count; i++)
                    {
                        if (QuiltPalletforUpdate[i].IsCheckboxChecked)
                        {
                            ShipQPlist.Add(QuiltPalletforUpdate[i].serialNumber);
                        }
                    }
                    await Navigation.PushAsync(new ShipQuiltDetailPage(ShipQPlist));
                }
                else
                {
                    Toast.LongAlert("Please add quilts/pallets first");
                }

            }

        });
        public ICommand GotoCreateQRCodePageCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new CAorLUCreatePalletPage());
        });
        public ICommand ToggleScanQRCodePopupCommand => new Command(() =>
        {
            IsScanQRCodePopupIsVisible = false;
        });
        public ICommand ScanQRCodeCommand => new Command(async () =>
        {
            try
            {
                PermissionStatus permissions = await new Camera().CheckAndRequestCameraPermission();
                if (permissions == PermissionStatus.Granted)
                {
                    var page = new ScanQRCodePage();

                    page.viewModel.Value += async (sender, stringparameter) =>
                    {
                        if (!string.IsNullOrEmpty(stringparameter))
                        {
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                            IsQuiltAdd = true;
                            await AddQuiltPallet(stringparameter);
                        }
                        else
                        {
                            IsQuiltAdd = false;
                        }
                        page.viewModel.Value = default;
                    };

                    await Navigation.PushAsync(page);
                }

            }
            catch (Exception)
            {
                /*Ignore*/
            }
        });



        public ICommand SelectAllCommand => new Command(() =>
        {
            if (IsSelect)
            {
                try
                {
                    if (SelectAndClear == "Select All")
                    {
                        if (QuiltPalletforUpdate != null || MockPalletforUpdate != null)
                        {
                            if (QuiltPalletforUpdate != null && QuiltPalletforUpdate.Count != 0)
                            {
                                for (int i = 0; i < QuiltPalletforUpdate.Count; i++)
                                {
                                    QuiltPalletforUpdate[i].IsCheckboxChecked = true;
                                }

                            }
                            if (MockPalletforUpdate != null && MockPalletforUpdate.Count != 0)
                            {
                                for (int i = 0; i < MockPalletforUpdate.Count; i++)
                                {
                                    MockPalletforUpdate[i].IsCheckboxChecked = true;
                                }
                            }
                            SelectAndClear = "Clear All";
                        }
                        else
                        {
                            Toast.LongAlert("Please Add quilts/pallets first");
                        }
                    }
                    else
                    {
                        if (QuiltPalletforUpdate != null && QuiltPalletforUpdate.Count != 0)
                        {
                            for (int i = 0; i < QuiltPalletforUpdate.Count; i++)
                            {
                                QuiltPalletforUpdate[i].IsCheckboxChecked = false;
                            }
                            for (int i = 0; i < MockPalletforUpdate.Count; i++)
                            {
                                MockPalletforUpdate[i].IsCheckboxChecked = false;
                            }
                            IsSelect = false;
                            SelectAndClear = "Select All";
                        }
                        else
                        {
                            IsSelect = false;
                            SelectAndClear = "Select All";
                        }
                    }

                }
                catch (Exception)
                {
                    /*Ignore*/
                }
            }
        });
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        private bool _IsScanQRCodePopupIsVisible;
        public bool IsScanQRCodePopupIsVisible
        {
            get
            {
                return _IsScanQRCodePopupIsVisible;

            }
            set
            {
                _IsScanQRCodePopupIsVisible = value;
                OnPropertyChanged();
            }
        }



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
        private string _entrquiltpalletSrlNumb;
        public string EnteredQuiltOrPalletSrlNumber
        {
            get { return _entrquiltpalletSrlNumb; }
            set
            {
                _entrquiltpalletSrlNumb = value;
                OnPropertyChanged(nameof(EnteredQuiltOrPalletSrlNumber));
            }
        }

        private ObservableCollection<PalletQuiltDataResponseModel> _quiltpalltlist;

        public ObservableCollection<PalletQuiltDataResponseModel> QuiltPalletforUpdate
        {
            get { return _quiltpalltlist; }
            set
            {
                _quiltpalltlist = value;
                OnPropertyChanged(nameof(QuiltPalletforUpdate));
            }
        }

        private ObservableCollection<MockPalletDataResponseModel> _mockpalltlist;
        public ObservableCollection<MockPalletDataResponseModel> MockPalletforUpdate
        {
            get { return _mockpalltlist; }
            set
            {
                _mockpalltlist = value;
                OnPropertyChanged(nameof(MockPalletforUpdate));
            }
        }
        private readonly List<string> ShipQPlist = new List<string>();
        private readonly ObservableCollection<PalletQuiltDataResponseModel> QPlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        private readonly ObservableCollection<MockPalletDataResponseModel> MockPlist = new ObservableCollection<MockPalletDataResponseModel>();

        private string _selectAndclear = "Select All";
        public string SelectAndClear
        {
            get { return _selectAndclear; }
            set { _selectAndclear = value; OnPropertyChanged(nameof(SelectAndClear)); }
        }

        private bool _createPalletVsbl;
        public bool CreatePalletVisible
        {
            get { return _createPalletVsbl; }
            set { _createPalletVsbl = value; OnPropertyChanged(); }
        }

        #endregion
    }

}
