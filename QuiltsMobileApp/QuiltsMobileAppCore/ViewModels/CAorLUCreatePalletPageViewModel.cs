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
    public class CAorLUCreatePalletPageViewModel : ObservableObjects
    {
        #region Constructor
        public CAorLUCreatePalletPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
        }
        #endregion

        #region Methods

        private readonly ObservableCollection<PalletQuiltDataResponseModel> qlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        public async Task AddQuiltPallet(string serialNumber)
        {
            if (!IsQuiltsAdd || string.IsNullOrEmpty(serialNumber))
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            string textTrimmed = string.Concat(serialNumber.Where(c => !char.IsWhiteSpace(c)));
            List<string> stringlist = textTrimmed.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
            QuiltPalletRequestModel model = new QuiltPalletRequestModel
            {
                serialNumbers = stringlist,
                individualQuiltsOnly = true,
                customerDetailsRequired = false,
                individualQuiltPallets = false
            };
            var response = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(ApiEndpoints.GetQuiltPalletDetailsBySerialNumber, model, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                IsBusy = false;
                return;
            }

            var listdata = response.Data;
            StackIsVisible = false;

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                for (int i = 0; i < listdata.Count; i++)
                {
                    bool containsItemP = qlist.Any(item => item.serialNumber.ToLower().Contains(listdata[i].serialNumber.ToLower()));
                    if (!containsItemP)
                    {
                        qlist.Add(listdata[i]);
                    }
                    else
                    {
                        Toast.ShortAlert(listdata[i].serialNumber + " already added!");
                    }
                }
                QuiltListForCreate = qlist;
                EnteredQuiltSrlNumber = string.Empty;
                IsQuiltsAdd = false;
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        #endregion

        #region Commands

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand AddButtonCommand => new Command(async (obj) =>
        {
            await AddQuiltPallet(EnteredQuiltSrlNumber);
        });

        readonly List<string> list = new List<string>();
        public ICommand CreatePalletPageCommand => new Command(async () =>
        {
            if (!IsCreatePallet)
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            if (StackIsVisible)
            {
                var response = await new ApiData().PostData<MockPalletResponsePageModel>($"/api/Pallets/MockPallet?quiltsQuantity={NumberofQuilts}", true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    IsBusy = false;
                    return;
                }

                if (response.StatusCode == 201)
                {
                    //Success
                    SerialStackIsVisible = false;
                    LblOrIsviible = false;
                    LblTotalQuiltsIsVisible = true;
                    LblPalletSerialNoIsVisible = true;
                    PrintQrCodeVisible = true;
                    ScanQrCodeVisible = false;
                    MockPallets = response.Data;
                    AppStaticData.IsMockPalletCreated = true;
                    AppStaticData.PalletSerialnumber = MockPallets.serialNumber;
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            if (SerialStackIsVisible)
            {
                list.Clear();
                var checkedQuilts = QuiltListForCreate.Where(quilt => quilt.IsCheckboxChecked);

                if (checkedQuilts.Any())
                {
                    var firstQuilt = checkedQuilts.First();
                    list.AddRange(checkedQuilts.Select(quilt => quilt.serialNumber));
                    palletstatusid = firstQuilt.statusId;
                    masterQuiltTypeId = Convert.ToInt32(firstQuilt.masterQuiltTypeId);
                }

                CreatePalletRequestModel model = new CreatePalletRequestModel()
                {
                    palletStatusId = palletstatusid,
                    masterQuiltTypeId = masterQuiltTypeId,
                    quiltSerialNumbers = list,
                    description = Description
                };
                var response = await new ApiData().PostData<CreatepalletResponseModel>(ApiEndpoints.Pallets, model, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    IsBusy = false;
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk)
                {
                    //Success
                    RespList = response.Data;
                    AppStaticData.IsPallet = true;
                    AppStaticData.PalletSerialnumber = RespList.serialNumber;
                    PrintQrCodeVisible = false;
                    await Navigation.PopAsync();
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            IsBusy = false;
        });

        public ICommand AddAnotherButtonCommand => new Command(() =>
        {
            IsAnotherPalletAdd = true;
        });
        public ICommand PrintQRCodeCommand => new Command(() =>
        {
        });

        public ICommand ScanQRCodeCommand => new Command(async () =>
        {
            try
            {
                var permissions = await new Camera().CheckAndRequestCameraPermission();
                if (permissions == PermissionStatus.Granted)
                {
                    var page = new ScanQRCodePage();
                    page.viewModel.Value += async (sender, stringparameter) =>
                    {
                        if (!string.IsNullOrEmpty(stringparameter))
                        {
                            EnteredQuiltSrlNumber = string.Empty;
                            IsQuiltsAdd = true;
                            await AddQuiltPallet(stringparameter);
                        }
                        else
                        {
                            IsQuiltsAdd = false;
                        }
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


        #endregion

        #region Properties
        public INavigation Navigation { get; set; }
        public int palletstatusid { get; set; }
        public int masterQuiltTypeId { get; set; }

        private bool _isCreatePalletButtonColorVisible;
        public bool IsCreatePallet
        {
            get
            {
                return _isCreatePalletButtonColorVisible;
            }
            set
            {
                _isCreatePalletButtonColorVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isquiltsAdd;
        public bool IsQuiltsAdd
        {
            get
            {
                return _isquiltsAdd;
            }
            set
            {
                _isquiltsAdd = value;
                OnPropertyChanged();
            }
        }

        private bool _isAnotherPalletAdd;
        public bool IsAnotherPalletAdd
        {
            get
            {
                return _isAnotherPalletAdd;
            }
            set
            {
                _isAnotherPalletAdd = value;
                OnPropertyChanged();
            }
        }


        private string _entrquiltSrlNumb;
        public string EnteredQuiltSrlNumber
        {
            get { return _entrquiltSrlNumb; }
            set
            {
                _entrquiltSrlNumb = value;
                OnPropertyChanged(nameof(EnteredQuiltSrlNumber));
            }
        }

        private string _description = String.Empty;
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        private string _checkBoxImages = "Deselected.png";
        public string CheckBoxImages
        {
            get
            {
                return _checkBoxImages;
            }
            set
            {
                _checkBoxImages = value;
                OnPropertyChanged();
            }

        }


        private string _numberofQuilts;
        public string NumberofQuilts
        {
            get
            {
                return _numberofQuilts;
            }
            set
            {
                _numberofQuilts = value;
                OnPropertyChanged();
            }
        }



        private ObservableCollection<PalletQuiltDataResponseModel> _quiltGetlist;
        public ObservableCollection<PalletQuiltDataResponseModel> QuiltListForCreate
        {
            get { return _quiltGetlist; }
            set
            {
                _quiltGetlist = value;
                OnPropertyChanged(nameof(QuiltListForCreate));
            }
        }

        private CreatepalletResponseModel _lst;
        public CreatepalletResponseModel RespList
        {
            get { return _lst; }
            set
            {
                _lst = value;
                OnPropertyChanged(nameof(RespList));
            }
        }

        private bool _stackIsVisible = true;
        public bool StackIsVisible
        {
            get { return _stackIsVisible; }
            set { _stackIsVisible = value; OnPropertyChanged(); }
        }

        private bool _lblOrIsviible = true;
        public bool LblOrIsviible
        {
            get { return _lblOrIsviible; }
            set { _lblOrIsviible = value; OnPropertyChanged(); }
        }

        private bool _SerialStackIsVisible = true;
        public bool SerialStackIsVisible
        {
            get { return _SerialStackIsVisible; }
            set { _SerialStackIsVisible = value; OnPropertyChanged(); }
        }
        private MockPalletResponsePageModel _mockPallets;
        public MockPalletResponsePageModel MockPallets
        {
            get { return _mockPallets; }
            set { _mockPallets = value; OnPropertyChanged(); }

        }
        private bool _lblPalletSerialNoIsVisible;
        public bool LblPalletSerialNoIsVisible
        {
            get { return _lblPalletSerialNoIsVisible; }
            set { _lblPalletSerialNoIsVisible = value; OnPropertyChanged(); }
        }
        private bool _lblTotalQuiltsIsVisible;
        public bool LblTotalQuiltsIsVisible
        {
            get { return _lblTotalQuiltsIsVisible; }
            set { _lblTotalQuiltsIsVisible = value; OnPropertyChanged(); }
        }
        private bool _PrintQrCodeVisible;
        public bool PrintQrCodeVisible
        {
            get { return _PrintQrCodeVisible; }
            set { _PrintQrCodeVisible = value; OnPropertyChanged(); }
        }
        private bool _ScanQrCodeVisible = true;
        public bool ScanQrCodeVisible
        {
            get { return _ScanQrCodeVisible; }
            set { _ScanQrCodeVisible = value; OnPropertyChanged(); }
        }


        #endregion

    }
}
