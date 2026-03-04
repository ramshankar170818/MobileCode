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
    public class CreatePalletPageViewModel : ObservableObjects
    {
        #region Constructor
        public CreatePalletPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            SelectAndClear = "Select All";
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
            var model = new QuiltPalletRequestModel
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
        public ICommand SelectAllItemsCommand => new Command(() =>
        {
            if (QuiltListForCreate == null || QuiltListForCreate.Count == 0)
            {
                Toast.LongAlert("Please Add quilts/pallets first");
            }
            else
            {
                bool selectAll = SelectAndClear == "Select All";

                foreach (var quilt in QuiltListForCreate)
                {
                    quilt.IsCheckboxChecked = selectAll;
                }

                SelectAndClear = selectAll ? "Clear All" : "Select All";
            }
        });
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

            try
            {
                IsBusy = true;

                list.Clear();
                list.AddRange(QuiltListForCreate.Where(quilt => quilt.IsCheckboxChecked).Select(quilt => quilt.serialNumber));

                var firstCheckedQuilt = QuiltListForCreate.FirstOrDefault(quilt => quilt.IsCheckboxChecked);
                if (firstCheckedQuilt != null)
                {
                    palletstatusid = firstCheckedQuilt.statusId;
                    masterQuiltTypeId = Convert.ToInt32(firstCheckedQuilt.masterQuiltTypeId);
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
                    return;
                }

                if (response.StatusCode == 201)
                {
                    AppStaticData.IsPallet = true;
                    Toast.ShortAlert(response.Message);
                    Lst = response.Data;
                    var previousPage = Navigation.NavigationStack.LastOrDefault();

                    await Navigation.PushAsync(new PalletDetailsPage(Lst.id));
                    Navigation.RemovePage(previousPage);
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
        });

        public ICommand AddAnotherButtonCommand => new Command(() =>
        {
            IsAnotherPalletAdd = true;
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

        public ICommand ToggleSearchNotFoundPopupCommand => new Command(() =>
        {
            IsSearchNotFoundIsVisible = false;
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


        private bool _IsSearchNotFoundIsVisible;
        public bool IsSearchNotFoundIsVisible
        {
            get { return _IsSearchNotFoundIsVisible; }
            set { _IsSearchNotFoundIsVisible = value; OnPropertyChanged(); }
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
        public CreatepalletResponseModel Lst
        {
            get { return _lst; }
            set
            {
                _lst = value;
                OnPropertyChanged(nameof(Lst));
            }
        }

        private string _selectAndclr;
        public string SelectAndClear
        {
            get { return _selectAndclr; }
            set { _selectAndclr = value; OnPropertyChanged(nameof(SelectAndClear)); }
        }

        #endregion

    }
}
