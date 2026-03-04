using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Interfaces;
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
using RGPopup.Maui.Extensions;

namespace QuiltsMobileApp.ViewModels
{
    public class QuiltsMaintenancePageViewModel : ObservableObjects
    {
        #region Constructor
        public QuiltsMaintenancePageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            SelectAndClear = "Select All";
            string quiltPallet = UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Global Company Admin" ? "quilts" : "quilts/pallets";
            ScanningDiscription = $"To add multiple {quiltPallet} at once, separate them by comma or add them by scanning the QR code.";
            OnStart();
        }

        public QuiltsMaintenancePageViewModel(INavigation navigation, QuiltPalletStatusUpdate quiltPalletStatusUpdate)
        {
            Navigation = navigation;
            this.quiltPalletStatusUpdate = quiltPalletStatusUpdate;
            Toast = DependencyService.Get<IMessage>();
            IsUpdateStatusWarningPopUpVisible = false;
            string quiltPallet = UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Global Company Admin" ? "quilts" : "quilts/pallets";
            UpdateConfirmationMessage = $"Are you sure you want to update the status of selected {quiltPallet}";
        }
        #endregion

        #region Methods
        private async void OnStart()
        {
            await GetStatusList();
        }

        private async Task<string> GetStatusList()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return string.Empty;
            }

            try
            {
                var response = await new ApiData().GetDataNew<QuiltsMaintenancePageModels>("/api/Generic/quiltstatuses", true);

                if (response?.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    QuiltPalletStatusList = response.Data;

                    bool userIsCustomerAdmin = UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Global Company Admin";
                    bool serviceCenterUsers = UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User";
                    SubStatus[] subStatuses;
                    if (userIsCustomerAdmin)
                    {
                        subStatuses = new[]
                                        {
                                          new SubStatus { id = 8, subName = "Damaged" },
                                          new SubStatus { id = 13, subName = "Repurposed" }
                                      };
                        PopupHeight = 150;

                    }
                    else if (serviceCenterUsers)
                    {

                        subStatuses = new[]
                                        {
                                          new SubStatus { id = 8, subName = "Damaged" },
                                          new SubStatus { id = 13, subName = "Repurposed" }
                                      };
                        PopupHeight = 250;
                    }
                    else
                    {

                        subStatuses = new[]
                                        {
                                          new SubStatus { id = 13, subName = "Repurposed" },
                                          new SubStatus { id = 8, subName = "Damaged" },
                                          new SubStatus { id = 10, subName = "Lost" }
                                      };
                        PopupHeight = 400;
                    }
                    var quiltModel = QuiltPalletStatusList.FirstOrDefault(q => q.id == 7);

                    if (quiltModel != null)
                    {
                        if (quiltModel.subStatus == null)
                        {
                            quiltModel.subStatus = new ObservableCollection<SubStatus>();
                        }
                        // Add the subStatus items to the found quilt model
                        foreach (var subStatus in subStatuses)
                        {
                            quiltModel.subStatus.Add(subStatus);
                        }
                    }
                    ObservableCollection<QuiltsMaintenancePageModels> qpList = new ObservableCollection<QuiltsMaintenancePageModels>(QuiltPalletStatusList);

                    foreach (var item in QuiltPalletStatusList.ToList())
                    {
                        if ((userIsCustomerAdmin && !(item.id == 6 || item.id == 7))
                            || (serviceCenterUsers && (item.id == 1 || item.id == 2 || item.id == 3 || item.id == 8 || item.id == 10 || item.id == 12 || item.id == 13))
                            || (!userIsCustomerAdmin && !serviceCenterUsers && (item.id == 1 || item.id == 2 || item.id == 3 || item.id == 8 || item.id == 10 || item.id == 13)))
                        {
                            qpList.Remove(item);
                        }
                    }

                    QuiltPalletStatusList = qpList;
                }
                else
                {
                    Toast.LongAlert(response?.Message ?? Constants.SomethingWentWrong);
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
            }

            return string.Empty;
        }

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

                bool userIsCustomerAdmin = UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Global Company Admin";
                string textTrimmed = string.Concat(serialNumber.Where(c => !char.IsWhiteSpace(c)));
                List<string> stringlist = textTrimmed.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var model = new QuiltPalletRequestModel
                {
                    serialNumbers = stringlist,
                    individualQuiltsOnly = userIsCustomerAdmin,
                    customerDetailsRequired = false,
                    individualQuiltPallets = !userIsCustomerAdmin
                };
                var QandPurl = "/api/Quilts/GetQuiltPalletDetailsBySerialNumber";
                var response = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(QandPurl, model, true);

                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode != Constants.HttpStatusCodeOk || response.Data == null)
                {
                    Toast.LongAlert(response.Message);
                    return;
                }

                var listdata = response.Data;
                for (int i = 0; i < listdata.Count; i++)
                {
                    bool containsItemP = QPlist.Any(item => item.serialNumber.ToLower().Contains(listdata[i].serialNumber.ToLower()));
                    if (!containsItemP)
                    {
                        if (userIsCustomerAdmin && (listdata[i].statusId == 2 || listdata[i].statusId == 4))
                        {
                            Toast.ShortAlert($"You can not update {listdata[i].serialNumber}({listdata[i].status}) status!");
                        }
                        else if (!userIsCustomerAdmin && (listdata[i].statusId == 1 || listdata[i].statusId == 2 || listdata[i].statusId == 3))
                        {
                            Toast.ShortAlert($"You can not update {listdata[i].serialNumber} status!");
                        }
                        else
                        {
                            if (listdata[i].quilts == null)
                            {
                                listdata[i].PlusIconVisibleOrNot = false;
                            }
                            else
                            {
                                listdata[i].PlusIconVisibleOrNot = true;
                            }
                            QPlist.Add(listdata[i]);
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                            IsQuiltAdd = true;
                        }
                    }
                    else
                    {
                        Toast.ShortAlert(listdata[i].serialNumber + " already added!");
                    }
                }
                QuiltPalletforUpdate = QPlist;

            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally { IsBusy = false; }
        }
        #endregion

        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        readonly QuiltPalletStatusUpdate quiltPalletStatusUpdate = new QuiltPalletStatusUpdate();
        readonly List<string> quiltspalletSrlNumber = new List<string>();
        public ICommand QuiltMaintenanceCommand => new Command(async () =>
        {
            if (QuiltPalletforUpdate != null && IsQuiltMaintenance)
            {
                quiltspalletSrlNumber.Clear();
                var list = QuiltPalletforUpdate;
                for (int i = 0; i < list.Count; i++)
                {
                    quiltspalletSrlNumber.Add(list[i].serialNumber);
                }
                quiltPalletStatusUpdate.serialNumbers = quiltspalletSrlNumber;

                var popup = new QMUpdateStatusPopupPage(quiltPalletStatusUpdate, QuiltPalletStatusList);
                await Navigation.PushPopupAsync(popup);

                popup.Disappearing += (sender, e) => { OnAppearing(); };
            }
        });

        internal void OnAppearing()
        {
            if (AppStaticData.StatusUpdated)
            {
                QuiltPalletforUpdate.Clear();
                AppStaticData.StatusUpdated = false;
                EnteredQuiltOrPalletSrlNumber = string.Empty;
                IsQuiltMaintenance = false;
            }
        }

        public ICommand AddButtonCommand => new Command(async () =>
        {
            await AddQuiltPallet(EnteredQuiltOrPalletSrlNumber);
        });

        public ICommand UpdateQuiltPalletStatusCommand => new Command(() =>
        {
            if (IsUpdateColor)
            {
                IsUpdateStatusWarningPopUpVisible = true;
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
            if (SelectAndClear == "Select All")
            {
                if (QuiltPalletforUpdate != null && QuiltPalletforUpdate.Count != 0)
                {
                    for (int i = 0; i < QuiltPalletforUpdate.Count; i++)
                    {
                        QuiltPalletforUpdate[i].IsCheckboxChecked = true;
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
                    SelectAndClear = "Select All";
                }
                else
                {
                    SelectAndClear = "Select All";
                }
            }
        });
        public ICommand ToggleUpdateQuiltMaintenancePopupCommand => new Command(async () =>
        {
            await Navigation.PopPopupAsync();
        });


        public ICommand NoUpdateCommand => new Command(() =>
        {
            IsUpdateStatusWarningPopUpVisible = false;
        });


        public ICommand YesUpdateCommand => new Command(async () =>
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                if (quiltPalletStatusUpdate.serialNumbers.Count > 0)
                {
                    IsUpdateStatusWarningPopUpVisible = false;
                    quiltPalletStatusUpdate.statusId = SelectedStatusId;
                    var Updationnurl = "/api/inventory/UpdateInventoryStatus";

                    var response = await new ApiData().PostData<string>(Updationnurl, quiltPalletStatusUpdate, true);
                    if (response == null)
                    {
                        IsUpdateColor = false;
                        await Navigation.PopPopupAsync();
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }

                    AppStaticData.StatusUpdated = response.StatusCode == Constants.HttpStatusCodeOk;
                    IsUpdateColor = false;
                    await Navigation.PopPopupAsync();
                    Toast.LongAlert(response.Message);
                }

            }
            catch (Exception)
            {
                /*Ignore*/
            }
        });
        #endregion

        #region Properties

        private readonly ObservableCollection<PalletQuiltDataResponseModel> QPlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        public INavigation Navigation { get; set; }
        public int SelectedStatusId { get; set; }

        private bool _isQuiltMaintenance;
        public bool IsQuiltMaintenance
        {
            get { return _isQuiltMaintenance; }
            set
            {
                _isQuiltMaintenance = value;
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

        private string _lblSerialError;
        public string LblSerialError
        {
            get
            {
                return _lblSerialError;
            }
            set
            {
                _lblSerialError = value;
                OnPropertyChanged();
            }
        }

        private bool _isUpdateStatusEnbl;

        public bool IsUpdateStatusEnable
        {
            get { return _isUpdateStatusEnbl; }
            set { _isUpdateStatusEnbl = value; OnPropertyChanged(); }
        }

        private bool _isUpdateColor;

        public bool IsUpdateColor
        {
            get { return _isUpdateColor; }
            set { _isUpdateColor = value; OnPropertyChanged(); }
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

        private ObservableCollection<QuiltsMaintenancePageModels> _qpStatuslist;
        public ObservableCollection<QuiltsMaintenancePageModels> QuiltPalletStatusList
        {
            get
            {
                return _qpStatuslist;
            }
            set
            {
                _qpStatuslist = value;
                OnPropertyChanged(nameof(QuiltPalletStatusList));
            }
        }

        private string _selectAndclear;
        public string SelectAndClear
        {
            get { return _selectAndclear; }
            set { _selectAndclear = value; OnPropertyChanged(nameof(SelectAndClear)); }
        }

        private bool _updateStatusWarning;

        public bool IsUpdateStatusWarningPopUpVisible
        {
            get { return _updateStatusWarning; }
            set { _updateStatusWarning = value; OnPropertyChanged(); }
        }

        private string _scanningDisp;
        public string ScanningDiscription
        {
            get { return _scanningDisp; }
            set { _scanningDisp = value; OnPropertyChanged(); }
        }

        private string _updateConfMsg;
        public string UpdateConfirmationMessage
        {
            get { return _updateConfMsg; }
            set { _updateConfMsg = value; OnPropertyChanged(); }
        }

        private int _popUpHeight = 400;
        public int PopupHeight
        {
            get { return _popUpHeight; }
            set { _popUpHeight = value; OnPropertyChanged(); }
        }
        #endregion
    }
}
