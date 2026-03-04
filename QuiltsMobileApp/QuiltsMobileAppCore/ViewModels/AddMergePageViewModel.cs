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
    public class AddMergePageViewModel : ObservableObjects
    {

        #region Constructor
        public AddMergePageViewModel(INavigation navigation, PalletDetailListModel palletlist)
        {
            if (palletlist != null)
            {
                PalletList = palletlist;
                PalletId = palletlist.id;
            }
            Navigation = navigation;
            SelectAndClear = "Select All";
        }
        #endregion

        #region Methods

        private readonly ObservableCollection<PalletQuiltDataResponseModel> qlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        public async Task AddQuiltPallet(string serialNumber)
        {
            if (!IsQuiltOrPalletAdd || string.IsNullOrEmpty(serialNumber))
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                string text = serialNumber;
                List<string> stringlist = text.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var model = new QuiltPalletRequestModel
                {
                    serialNumbers = stringlist,
                    individualQuiltsOnly = false,
                    customerDetailsRequired = false,
                    individualQuiltPallets = false
                };
                var response = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(ApiEndpoints.GetQuiltPalletDetailsBySerialNumber, model, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                var listdata = response.Data;
                if (response.StatusCode == Constants.HttpStatusCodeOk && listdata != null)
                {
                    for (int i = 0; i < listdata.Count; i++)
                    {
                        bool containsItemP = qlist.Any(item => item.serialNumber.ToLower().Contains(listdata[i].serialNumber.ToLower()));
                        if (!containsItemP && PalletList.palletStatusId == listdata[i].statusId)
                        {
                            if (listdata[i].quilts == null)
                            {
                                listdata[i].PlusIconVisibleOrNot = false;
                            }
                            else
                            {
                                listdata[i].PlusIconVisibleOrNot = true;
                            }
                            qlist.Add(listdata[i]);
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                            IsQuiltOrPalletAdd = false;
                        }
                        else
                        {
                            if (listdata[i].statusId != PalletList.palletStatusId)
                            {
                                Toast.LongAlert("You can only Add/Merge with same status");
                            }
                            else
                            {
                                Toast.ShortAlert(listdata[i].serialNumber + " already added!");
                            }
                        }
                    }

                    QuiltPalletlistToMerge = qlist;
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
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        public int PalletId { get; set; }


        private bool _isquiltPalletAdd;
        public bool IsQuiltOrPalletAdd
        {
            get
            {
                return _isquiltPalletAdd;
            }
            set
            {
                _isquiltPalletAdd = value;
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

        private bool _isScanQRCodeVisible;
        public bool ScanQRCodeVisible
        {
            get { return _isScanQRCodeVisible; }
            set { _isScanQRCodeVisible = value; OnPropertyChanged(); }
        }

        private bool _isSavePalletButtonColorVisible;
        public bool IsSavePalletButtonColorVisible
        {
            get
            {
                return _isSavePalletButtonColorVisible;

            }
            set
            {
                _isSavePalletButtonColorVisible = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<PalletQuiltDataResponseModel> _quiltpalletGetlist;
        public ObservableCollection<PalletQuiltDataResponseModel> QuiltPalletlistToMerge
        {
            get { return _quiltpalletGetlist; }
            set
            {
                _quiltpalletGetlist = value;
                OnPropertyChanged(nameof(QuiltPalletlistToMerge));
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

        private PalletDetailListModel _palletList;
        public PalletDetailListModel PalletList
        {
            get
            {
                return _palletList;

            }
            set
            {
                _palletList = value;
                OnPropertyChanged();
            }
        }

        private string _selectAndClear;
        public string SelectAndClear
        {
            get { return _selectAndClear; }
            set { _selectAndClear = value; OnPropertyChanged(nameof(SelectAndClear)); }
        }

        #endregion

        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });
        public ICommand SelectAllCommand => new Command(() =>
        {
            if (QuiltPalletlistToMerge != null && QuiltPalletlistToMerge.Count != 0)
            {
                bool isSelectAll = SelectAndClear == "Select All";
                foreach (var quiltPallet in QuiltPalletlistToMerge)
                {
                    quiltPallet.IsCheckboxChecked = isSelectAll;
                }

                SelectAndClear = isSelectAll ? "Clear All" : "Select All";
            }
            else
            {
                Toast.LongAlert("Please Add quilts/pallets first");
            }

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
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                            IsQuiltOrPalletAdd = true;
                            await AddQuiltPallet(stringparameter);
                        }
                        else
                        {
                            IsQuiltOrPalletAdd = false;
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

        public ICommand AddButtonCommand => new Command(async () =>
        {
            await AddQuiltPallet(EnteredQuiltOrPalletSrlNumber);
        });


        readonly List<string> list = new List<string>();
        public ICommand AddMergePalletSaveCommand => new Command(async () =>
        {
            try
            {
                IsBusy = true;
                if (!IsSavePalletButtonColorVisible)
                    return;

                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                list.Clear();
                list.AddRange(QuiltPalletlistToMerge
                    .Where(pallet => pallet.IsCheckboxChecked || (pallet.quilts != null
                    && pallet.quilts.Exists(quilt => quilt.IsCheckboxCheckedNew)))
                    .SelectMany(pallet =>
                    {
                        if (pallet.IsCheckboxChecked)
                        {
                            return new[] { pallet.serialNumber };
                        }
                        else
                        {
                            return pallet.quilts.Where(quilt => quilt.IsCheckboxCheckedNew).Select(quilt => quilt.serialNumber);
                        }
                    }));


                AddMergePageModel model = new AddMergePageModel
                {
                    id = PalletId,
                    quiltSerialNumbers = list
                };
                ResponseModel<PalletDetailListModel> response = await new ApiData().PostData<PalletDetailListModel>(ApiEndpoints.MergePallet, model, true);
                if (response == null)
                {
                    Toast.LongAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk)
                {
                    AppStaticData.IsPallet = true;
                    Toast.ShortAlert(response.Message);
                    await Navigation.PopAsync();
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch
            {
                /*Ignore*/
            }
            finally
            {
                IsBusy = false;
            }
        });
        #endregion
    }
}
