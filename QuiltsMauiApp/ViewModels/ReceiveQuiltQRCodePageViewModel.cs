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
using RGPopup.Maui.Services;

namespace QuiltsMobileApp.ViewModels
{
    public class ReceiveQuiltQRCodePageViewModel : ObservableObjects
    {

        #region Constructor
        public ReceiveQuiltQRCodePageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            IsReceiveAndCreateVisible = UserSecrets.User_type != "Consignment User"&& UserSecrets.User_type != "Master Admin" && UserSecrets.User_type != "Service Center Manager" && UserSecrets.User_type != "Service Center User";
        }

        #endregion

        #region Methods
        private async Task AddQuiltPallet(string enteredQuiltOrPalletSrlNumber)
        {
            try
            {
                if (!IsQuiltAdd || string.IsNullOrEmpty(enteredQuiltOrPalletSrlNumber))
                    return;

                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                string textTrimmed = string.Concat(enteredQuiltOrPalletSrlNumber.Where(c => !char.IsWhiteSpace(c)));
                List<string> stringlist = textTrimmed.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();
                var model = new QuiltPalletRequestModel
                {
                    serialNumbers = stringlist,
                    individualQuiltsOnly = false,
                    customerDetailsRequired = true,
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
                    for (int i = 0; i < listdata.Count; i++)
                    {
                        OrderId = Convert.ToInt32(listdata[i].orderId);
                        CustomerId = Convert.ToInt32(listdata[i].customerId);
                        bool containsItemP = QPlist.Any(item => item.serialNumber.ToLower().Contains(listdata[i].serialNumber.ToLower()));
                        if (!containsItemP)
                        {
                            listdata[i].PlusIconVisibleOrNot = listdata[i].quilts != null;
                            QPlist.Add(listdata[i]);
                            EnteredQuiltOrPalletSrlNumber = string.Empty;
                            IsQuiltAdd = false;
                        }
                        else
                        {
                            Toast.ShortAlert(listdata[i].serialNumber + " already added!");
                        }
                    }
                    QuiltPalletforReceive = QPlist;
                    IsSelect = true;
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

        #region Commands
        public ICommand ToggleReceiveQuiltPopupCommand => new Command(() =>
        {
            IsReceiveQuiltPopupIsVisible = !IsReceiveQuiltPopupIsVisible;
        });

        public ICommand ToggleReceiveAndCreateWarning => new Command(() =>
        {
            ReceiveWithCreatePalletWarningVisible = false;
            IgnoreInvalidQuilts = false;
            CreateAndReceive = false;
        });

        public ICommand ToggleReceiveQuiltCancelPopupCommand => new Command(() =>
        {
            IsReceiveQuiltPopupIsVisible = false;
        });

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand AddButtonCommand => new Command(async () =>
        {
            await AddQuiltPallet(EnteredQuiltOrPalletSrlNumber);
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
            if (!IsSelect)
                return;

            try
            {
                if (SelectAndClear == "Select All")
                {
                    if (QuiltPalletforReceive != null)
                    {
                        for (int i = 0; i < QuiltPalletforReceive.Count; i++)
                        {
                            QuiltPalletforReceive[i].IsCheckboxChecked = true;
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
                    if (QuiltPalletforReceive != null)
                    {
                        for (int i = 0; i < QuiltPalletforReceive.Count; i++)
                        {
                            QuiltPalletforReceive[i].IsCheckboxChecked = false;
                        }
                        SelectAndClear = "Select All";
                    }
                    else
                    {
                        SelectAndClear = "Select All";
                    }
                }
            }
            catch (Exception)
            {
                /*Ignore*/
            }

        });


        public ICommand GoToReceiveQuiltPageCommand => new Command(async () =>
        {
            await ReceiveQuilt(false);
        });
        private bool CreateAndReceive { get; set; }
        private async Task ReceiveQuilt(bool createAndReceive)
        {
            if (!IsReceiveQuilt)
                return;

            if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User")
            {
                if (QuiltPalletforReceive == null)
                {
                    Toast.LongAlert("Please add quilts/pallets first");
                    return;
                }
                receiveQPlist.Clear();
                ReceiveQPModellist.Clear();
                for (int i = 0; i < QuiltPalletforReceive.Count; i++)
                {
                    if (QuiltPalletforReceive[i].IsCheckboxChecked)
                    {
                        receiveQPlist.Add(QuiltPalletforReceive[i].serialNumber);
                        ReceiveQPModellist.Add(QuiltPalletforReceive[i]);
                        customerNamelist.Add(QuiltPalletforReceive[i].customerName);
                    }
                }
                if (customerNamelist == null || customerNamelist.Exists(o => o == null))
                {
                    await ReceiveFromPopUp(createAndReceive, false, true);
                }
                else if (customerNamelist.Exists(o => o != customerNamelist[0]))
                {
                    IsReceiveQuiltPopupIsVisible = true;
                    IsReceiveQuilt = true;
                    CreateAndReceive = createAndReceive;
                }
                else
                {
                    GoToReceiveQuiltPage(createAndReceive, false, receiveQPlist, ReceiveQPModellist);
                }
            }
            else
            {
                await ReceiveFromPopUp(false, false, false);
            }
        }

        private void GoToReceiveQuiltPage(bool createAndReceive, bool emailSend, List<string> receiveQPlist, ObservableCollection<PalletQuiltDataResponseModel> selectedQuiltPallets)
        {
            ReceiveQuiltsPage receiveQuiltsPage = new ReceiveQuiltsPage(receiveQPlist, selectedQuiltPallets, createAndReceive);
            var receiveQPVm = receiveQuiltsPage.BindingContext as ReceiveQuiltsPageViewModel;
            receiveQPVm.EmailSend = emailSend;
            Navigation.PushAsync(receiveQuiltsPage);
            receiveQPVm.ActionResult += (Sender, quiltList) =>
            {
                if (quiltList == null)
                {
                    QuiltPalletforReceive = new ObservableCollection<PalletQuiltDataResponseModel>();

                    IsReceiveQuilt = QuiltPalletforReceive.Any(x => x.IsCheckboxChecked);

                    if (!QuiltPalletforReceive.Any())
                    {
                        IsSelect = false;
                        SelectAndClear = "Select All";
                    }
                    else
                    {
                        int _selectedCount = QuiltPalletforReceive.Count(x => x.IsCheckboxChecked);
                        var _isAllSelected = _selectedCount == QuiltPalletforReceive.Count();
                        SelectAndClear = _isAllSelected ? "Clear All" : "Select All";
                    }
                    return;
                }
                if (quiltList?.Count > 0)
                {
                    UpdateReceivingList(quiltList);
                }
            };
        }

        private void UpdateReceivingList(ObservableCollection<string> quiltList)
        {
            try
            {
                // var filteredQuiltPalletforReceive = new ObservableCollection<PalletQuiltDataResponseModel>(QuiltPalletforReceive.Where(item => quiltList.Contains(item.serialNumber) || !item.IsCheckboxChecked));

                var filteredQuiltPalletforReceive = new ObservableCollection<PalletQuiltDataResponseModel>(QuiltPalletforReceive.Where(item => quiltList.Contains(item.serialNumber) || !item.IsCheckboxChecked));

                QPlist = filteredQuiltPalletforReceive;
                QuiltPalletforReceive = filteredQuiltPalletforReceive;
            }
            catch (Exception)
            {
                /*Ignore*/
            }
        }

        public ICommand ReceiveQuiltPopupCommand => new Command(() =>
        {
            if (!IsReceiveQuilt)
                return;

            receiveQPlist.Clear();

            if (QuiltPalletforReceive == null)
            {
                Toast.LongAlert("Please add quilts/pallets first");
                return;
            }
            var selectedQuiltPallets = QuiltPalletforReceive?.Where(q => q.IsCheckboxChecked);
            receiveQPlist.AddRange(selectedQuiltPallets.Select(q => q.serialNumber));

            GoToReceiveQuiltPage(CreateAndReceive, true, receiveQPlist, (ObservableCollection<PalletQuiltDataResponseModel>)selectedQuiltPallets);

            IsReceiveQuiltPopupIsVisible = false;
        });


        public ICommand CreatePalletCommnand => new Command(() =>
        {
            if (!IsReceiveQuilt) return;

            PopUpMessage = "Please confirm if you want to receive a pallet of the selected quilts";
            ReceiveWithCreatePalletWarningVisible = true;
            CreateAndReceive = true;
        });

        public ICommand ReceiveWithCreateCommand => new Command(async () =>
        {
            ReceiveWithCreatePalletWarningVisible = false;
            await ReceiveFromPopUp(CreateAndReceive, IgnoreInvalidQuilts, false);
        });

        private async Task ReceiveFromPopUp(bool createWithReceive, bool ignoreInvalidQuilts, bool customerNotAvailable)
        {
            try
            {
                IsBusy = true;
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                if (QuiltPalletforReceive == null)
                {
                    Toast.LongAlert("Please add quilts/pallets first");
                    return;
                }

                if ((UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                    || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User") && !customerNotAvailable)
                {
                    await ReceiveQuilt(true);
                    return;
                }

                receiveQPlist.Clear();
                foreach (var quiltPallet in QuiltPalletforReceive.Where(q => q.IsCheckboxChecked))
                {
                    receiveQPlist.Add(quiltPallet.serialNumber);
                }
                ReceiveQuiltsRequestPageModel req = new ReceiveQuiltsRequestPageModel
                {
                    orderId = OrderId,
                    customerId = CustomerId,
                    sendEmail = false,
                    inventories = receiveQPlist,
                    ignoreInvalidQuilts = ignoreInvalidQuilts,
                    receiveAndCreatePallet = createWithReceive,
                    mockPalletId = 0,
                };

                var response = await new ApiData().PostDataNew<ReceiveShipmentErrorDetails>("/api/Shipments/ReceiveShipment", req, true);
                if (response == null)
                {
                    Toast.LongAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response?.Message != null && response?.ErrorType == "Popup")
                {
                    this.IgnoreInvalidQuilts = false;
                    this.CreateAndReceive = false;
                    var typeOfMessage = new List<object>();

                    if (response?.Data != null)
                    {
                        foreach (var item in response.Data)
                        {
                            if (item.ReceiveShipmentErrorType != "IncorrectInventoryStatus")
                            {
                                typeOfMessage.Add(new
                                {
                                    type = item.ReceiveShipmentErrorType,
                                    palletArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Pallet")
                                        .Select(obj => obj.SerialNumber)
                                        .ToList(),
                                    quiltArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Quilt")
                                        .Select(obj => obj.SerialNumber)
                                        .ToList(),
                                    inventoryStatusArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryStatus != null && obj.InventoryStatus != "")
                                        .Select(obj => obj.InventoryStatus)
                                        .ToList()
                                });
                            }
                            else
                            {
                                typeOfMessage.Add(new
                                {
                                    type = item.ReceiveShipmentErrorType,
                                    palletArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Pallet" && obj.InventoryStatus != null)
                                        .GroupBy(obj => obj.InventoryStatus)
                                        .ToDictionary(g => g.Key, g => g.Select(obj => obj.SerialNumber).ToList()),
                                    quiltArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Quilt" && obj.InventoryStatus != null)
                                        .GroupBy(obj => obj.InventoryStatus)
                                        .ToDictionary(g => g.Key, g => g.Select(obj => obj.SerialNumber).ToList()),
                                    inventoryStatusArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryStatus != null && obj.InventoryStatus != "")
                                        .Select(obj => obj.InventoryStatus)
                                        .Distinct()
                                        .ToList()
                                });
                            }
                        }
                    }

                    var finalMessage = this.ErrorMessageConcat(typeOfMessage);
                    await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Group", !string.IsNullOrEmpty(finalMessage) ? finalMessage : response?.Message));
                    typeOfMessage.Clear();
                    ResetView(response.Data);

                    //this.newQuilts.Clear();
                    //this.newPallets.Clear();
                    //this.newSerialNumber.Clear();
                    //this.ResetForm();
                }
                else if (response.StatusCode >= Constants.HttpStatusCodeOk && response.StatusCode < 300)
                {
                    if (response.Data?.Count > 0)
                    {
                        UpdateReceivingList(new ObservableCollection<string>(response.Data.FirstOrDefault().ReceiveShipmentErrorModels.Select(i => i.SerialNumber)));
                        IgnoreInvalidQuilts = false;
                        CreateAndReceive = false;
                        await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Success", response.Message));
                        return;
                    }
                    await Navigation.PopAsync();
                    await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Success", response.Message));
                }
                else if (response?.Message != null && response?.ErrorType == "Confirm")
                {
                    ignoreInvalidQuilts = true;
                    CreateAndReceive = false;
                    var typeOfMessage = new List<object>();

                    if (response?.Data != null)
                    {
                        foreach (var item in response.Data)
                        {
                            if (item.ReceiveShipmentErrorType != "IncorrectInventoryStatus")
                            {
                                typeOfMessage.Add(new
                                {
                                    type = item.ReceiveShipmentErrorType,
                                    palletArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Pallet")
                                        .Select(obj => obj.SerialNumber)
                                        .ToList(),
                                    quiltArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Quilt")
                                        .Select(obj => obj.SerialNumber)
                                        .ToList(),
                                    inventoryStatusArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryStatus != null && obj.InventoryStatus != "")
                                        .Select(obj => obj.InventoryStatus)
                                        .ToList()
                                });
                            }
                            else
                            {
                                typeOfMessage.Add(new
                                {
                                    type = item.ReceiveShipmentErrorType,
                                    palletArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Pallet" && obj.InventoryStatus != null)
                                        .GroupBy(obj => obj.InventoryStatus)
                                        .ToDictionary(g => g.Key, g => g.Select(obj => obj.SerialNumber).ToList()),
                                    quiltArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryType == "Quilt" && obj.InventoryStatus != null)
                                        .GroupBy(obj => obj.InventoryStatus)
                                        .ToDictionary(g => g.Key, g => g.Select(obj => obj.SerialNumber).ToList()),
                                    inventoryStatusArr = item.ReceiveShipmentErrorModels
                                        .Where(obj => obj.InventoryStatus != null && obj.InventoryStatus != "")
                                        .Select(obj => obj.InventoryStatus)
                                        .Distinct()
                                        .ToList()
                                });
                            }
                        }
                    }
                    string finalMessage = this.ErrorMessageConcat(typeOfMessage);
                    PopUpMessage = finalMessage + " " + response.Data;
                    ReceiveWithCreatePalletWarningVisible = true;
                    IgnoreInvalidQuilts = true;
                }
                else
                {
                    IgnoreInvalidQuilts = false;
                    CreateAndReceive = false;
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception)
            {
                IgnoreInvalidQuilts = false;
                CreateAndReceive = false;
            }
            finally
            {
                IsBusy = false;
            }
        }


        private void ResetView(ObservableCollection<ReceiveShipmentErrorDetails> data)
        {
            var itemToBeRemoved = QuiltPalletforReceive.Where(x=>x.IsCheckboxChecked).ToList();
            if (data?.Count > 0)
            {
                foreach (var item in data)
                {
                    var palletModel = itemToBeRemoved.FirstOrDefault(x => item.ReceiveShipmentErrorModels.Any(y => y.SerialNumber == x.serialNumber));
                    if (palletModel != null) 
                    {
                        itemToBeRemoved.Remove(palletModel);
                    }
                }
            }

            foreach (var item in itemToBeRemoved) 
            {
                var model = QuiltPalletforReceive.FirstOrDefault(x=>x.serialNumber == item.serialNumber);
                QuiltPalletforReceive.Remove(model);
            }


            IsReceiveQuilt = QuiltPalletforReceive.Any(x => x.IsCheckboxChecked);

            if (QuiltPalletforReceive.Count() == 0)
            {
                IsSelect = false;
                SelectAndClear = "Select All";
            }
            else
            {
                int _selectedCount = QuiltPalletforReceive.Count(x => x.IsCheckboxChecked);
                var _isAllSelected = _selectedCount == QuiltPalletforReceive.Count();
                SelectAndClear = _isAllSelected ? "Clear All" : "Select All";
            }
        }


        public string ErrorMessageConcat(List<object> errTypeArr)
        {
            string IncorrectSerialNumberMessage = string.Empty;
            string IncorrectOrderMappingMessage = string.Empty;
            string IncorrectInventoryStatusMessage = string.Empty;
            string ConsignedLocationErrorMessage = string.Empty;
            string ReceiveErrorMessage = string.Empty;
            string IncorrectPartNumberMessage = string.Empty;
            string SameLocationMessage = string.Empty;
            string errortype = string.Empty;
            List<string> subText = new List<string>();
            Dictionary<string, string> addedText = new Dictionary<string, string>();
            Console.WriteLine(errTypeArr);

            foreach (dynamic errType in errTypeArr)
            {
                if (errType.quiltArr.Count > 0 && errType.palletArr.Count > 0)
                {
                    errortype = "Quilt/Pallet";
                }
                else if (errType.palletArr.Count > 0)
                {
                    errortype = errortype.Length > 0 && errortype == "Quilt" ? "Quilt/Pallet" : "Pallet";
                }
                else
                {
                    errortype = errortype.Length > 0 && errortype == "Pallet" ? "Quilt/Pallet" : "Quilt";
                }

                if (errType.inventoryStatusArr.Count == 0)
                {
                    if (errType.type == "IncorrectSerialNumber")
                    {
                        IncorrectSerialNumberMessage = $"The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} cannot be received as these have invalid serialnumber.";
                    }
                    if (errType.type == "IncorrectOrderMapping")
                    {
                        IncorrectOrderMappingMessage = $"The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} cannot be received for this customer at this time due to belonging to a different customer or a different order.";
                    }
                    if (errType.type == "ConsignedLocationError")
                    {
                        ConsignedLocationErrorMessage = $" The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} cannot be received as autoshipments are not allowed through consigned location.";
                    }
                    if (errType.type == "ReceiveError")
                    {
                        ReceiveErrorMessage = $"The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} cannot be received due to some technical error at backend.";
                    }
                    if (errType.type == "IncorrectPartNumber")
                    {
                        IncorrectPartNumberMessage = $"The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} cannot be received as these does not belongs to correct part number.";
                    }
                    if (errType.type == "SameLocationAsDestination")
                    {
                        SameLocationMessage = $"The scanned {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr)} and pallets {string.Join(", ", errType.palletArr)}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr)}" : $"pallets {string.Join(", ", errType.palletArr)}")} is already present in your inventory.";
                    }
                }
                else
                {
                    foreach (var item in errType.inventoryStatusArr)
                    {
                        if (errType.type == "IncorrectInventoryStatus")
                        {
                            string mainText = "You are not allowed to receive the following inventory due to incorrect status.";
                            addedText[item] = $"The {(errortype == "Quilt/Pallet" ? $"quilts {string.Join(", ", errType.quiltArr[item])} and pallets {string.Join(", ", errType.palletArr[item])}" : errortype == "Quilt" ? $"quilts {string.Join(", ", errType.quiltArr[item])}" : $"pallets {string.Join(", ", errType.palletArr[item])}")} has {item} status.";
                            subText.Add(addedText[item]);
                            IncorrectInventoryStatusMessage = mainText + string.Join(", ", subText);
                        }
                    }
                }
            }
            return IncorrectSerialNumberMessage + IncorrectOrderMappingMessage + IncorrectInventoryStatusMessage + ConsignedLocationErrorMessage + ReceiveErrorMessage + IncorrectPartNumberMessage + SameLocationMessage;
        }



        #endregion

        #region Properties
        private bool _isReceiveQuilt;
        public bool IsReceiveQuilt
        {
            get { return _isReceiveQuilt; }
            set
            {
                _isReceiveQuilt = value;
                OnPropertyChanged();
            }
        }

        private bool _receiveAndCreate;
        public bool IsReceiveAndCreateVisible
        {
            get { return _receiveAndCreate; }
            set { _receiveAndCreate = value; OnPropertyChanged(); }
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
        private string _selectAndclear = "Select All";

        public string SelectAndClear
        {
            get { return _selectAndclear; }
            set { _selectAndclear = value; OnPropertyChanged(nameof(SelectAndClear)); }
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

        private bool _IsCompanyAdminReceiveQuiltWarningPopupIsVisible;
        public bool ReceiveWithCreatePalletWarningVisible
        {
            get { return _IsCompanyAdminReceiveQuiltWarningPopupIsVisible; }
            set { _IsCompanyAdminReceiveQuiltWarningPopupIsVisible = value; OnPropertyChanged(); }
        }

        private bool _isReceiveQuiltPopupIsVisible;
        public bool IsReceiveQuiltPopupIsVisible
        {
            get { return _isReceiveQuiltPopupIsVisible; }
            set
            {
                _isReceiveQuiltPopupIsVisible = value;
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

        private int _customerId;
        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; OnPropertyChanged(); }
        }
        private int _orderId;
        public int OrderId
        {
            get { return _orderId; }
            set { _orderId = value; OnPropertyChanged(); }
        }


        private ObservableCollection<PalletQuiltDataResponseModel> _quiltpalltlist;
        public ObservableCollection<PalletQuiltDataResponseModel> QuiltPalletforReceive
        {
            get { return _quiltpalltlist; }
            set
            {
                _quiltpalltlist = value;
                OnPropertyChanged(nameof(QuiltPalletforReceive));
            }
        }


        private string _popupMessage;
        public string PopUpMessage
        {
            get { return _popupMessage; }
            set { _popupMessage = value; OnPropertyChanged(); }
        }


        public INavigation Navigation { get; set; }
        private bool IgnoreInvalidQuilts { get; set; }

        private ObservableCollection<PalletQuiltDataResponseModel> QPlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        private readonly List<string> receiveQPlist = new List<string>();
        private readonly List<string> customerNamelist = new List<string>();

        private readonly ObservableCollection<PalletQuiltDataResponseModel> ReceiveQPModellist = new ObservableCollection<PalletQuiltDataResponseModel>();

        #endregion

    }
}
