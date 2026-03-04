using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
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

namespace QuiltsMobileApp.ViewModels
{
    public class ReceiveQuiltsPageViewModel : ObservableObjects
    {
        #region Constructor

        public ReceiveQuiltsPageViewModel(INavigation navigation, List<string> receiveQPlist, ObservableCollection<PalletQuiltDataResponseModel> receiveQPModellist, bool createAndReceive)
        {
            Navigation = navigation;
            this.receiveQPlist = receiveQPlist;
            CreateAndReceive = createAndReceive;
            foreach (var item in receiveQPModellist)
            {
                CustomerName = item.customerName;
                OrderStatus = item.orderStatus;
                CustomerId = Convert.ToInt32(item.customerId);
                OrderId = Convert.ToInt32(item.orderId);
            }
            IsNext = true;
        }

        #endregion

        #region Methods
        public void GetOrderTypes()
        {
            OrderTypesCollection = new ObservableCollection<OrderTypePageModel>
            {
                new OrderTypePageModel { id = 1, name = "Open" },
                new OrderTypePageModel { id = 2, name = "Shipping" },
                new OrderTypePageModel { id = 3, name = "Close" },
                new OrderTypePageModel { id = 4, name = "On the way" },
                new OrderTypePageModel { id = 5, name = "Deleiver" },
                new OrderTypePageModel { id = 5, name = "Refund" }
            };

            OrderTypeListIsVisible = true;
            var Order = OrderTypesCollection;
            if (Order != null && Order.Count > 0)
            {
                Order[Order.Count - 1].Seperator = false;
                OrderTypesCollection = Order;
                OrderListHeight = OrderTypesCollection.Count * 30;
                if (OrderTypesCollection.Count > 10)
                {
                    OrderListHeight = 70;
                }
            }
            else
            {
                OrderTypesCollection = Order;
                OrderListHeight = 35;
            }
        }
        #endregion

        #region Commands

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand ToggleReceiveWarningCommand => new Command(() =>
        {
            WarningPopUpVisible = false;
        });

        public ICommand ReceiveCommand => new Command(async () =>
        {
            await Receiveitems(IgnoreInvalidQuilts);
        });

        private async Task Receiveitems(bool ignoreInvalidQuilts, bool ignoreProtectedShipmentConfirmation =false,  int eolCount = 0, int autoShipSourceLocationId = 0)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                ReceiveQuiltsRequestPageModel req = new ReceiveQuiltsRequestPageModel
                {
                    orderId = OrderId,
                    customerId = CustomerId,
                    sendEmail = EmailSend,
                    inventories = receiveQPlist,
                    ignoreInvalidQuilts = ignoreInvalidQuilts,
                    autoshipSourceLocationId = autoShipSourceLocationId,
                    protectedCount = eolCount,
                    ignoreProtectedShipmentConfirmation = ignoreProtectedShipmentConfirmation,
                    receiveAndCreatePallet = CreateAndReceive
                };
                var response = await new ApiData().PostDataNew<ReceiveShipmentErrorDetails>("/api/Shipments/ReceiveShipment", req, true);
                if (response == null)
                {
                    Toast.LongAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response?.Message != null && response?.ErrorType == "Popup")
                {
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

                    if (response.Data == null)
                    {
                        ActionResult?.Invoke(this, null);
                        await Navigation.PopAsync();
                    }
                    else
                    {
                        ActionResult?.Invoke(this, new ObservableCollection<string>(response.Data.FirstOrDefault().ReceiveShipmentErrorModels.Select(i => i.SerialNumber)));
                        await Navigation.PopAsync();
                    }
                }
                else if (response.StatusCode >= Constants.HttpStatusCodeOk && response.StatusCode < 300)
                {
                    if (response.Data?.Count > 0)
                    {
                        ActionResult?.Invoke(this, new ObservableCollection<string>(response.Data.FirstOrDefault().ReceiveShipmentErrorModels.Select(i => i.SerialNumber)));
                        await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Success", response.Message));
                        await Navigation.PopAsync();
                        return;
                    }
                    await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Success", response.Message));
                    await Navigation.PopToRootAsync();
                }

                else if (response.StatusCode == 400 && response.ErrorType == "Confirm")
                {
                    if (response.Id == 1)
                    {
                        var baseUrl = $"/api/Locations/GetLocationsByCustomerId/{CustomerId}?allFFLocationsRequired=true";
                        var locationsResponse = await new ApiData().GetDataNew<ShipQuiltLocationPageModel>(baseUrl, true);
                        var eolPopupPage = new EolPopupPage(response.Message, locationsResponse.Data);
                        eolPopupPage.DoneClick += EolPopupPage_DoneClick;
                        await PopupNavigation.Instance.PushAsync(eolPopupPage);
                        return;
                    }

                    IgnoreInvalidQuilts = true;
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
                    // string itemList = response.Data != null ? string.Join(", ", response.Data) : string.Empty;
                    // PopUpMessage = response.Message + " " + itemList;
                    WarningPopUpVisible = true;
                }

                else
                {
                    Toast.LongAlert(response.Message);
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

        private async void EolPopupPage_DoneClick(EolPopupPage sender ,(int EolCount, int AutoShipSourceLocationId) result)
        {
            sender.DoneClick -= EolPopupPage_DoneClick;

            await Receiveitems(IgnoreInvalidQuilts, true, result.EolCount, result.AutoShipSourceLocationId);
        }

        public ICommand SelectOrderTypeCommand => new Command((obj) =>
        {
            OrderType = obj as OrderTypePageModel;
            OrderStatus = OrderType.name;
            OrderTypeListIsVisible = false;
        });
        public ICommand SelectOrderTypeTap => new Command(() =>
        {
            GetOrderTypes();
            if (OrderTypesCollection == null)
            {
                OrderTypeListIsVisible = false;
            }
            else
            {
                OrderTypeListIsVisible = true;
            }
        });
        #endregion

        #region Properties
        public bool EmailSend { get; set; }

        private bool _isNext;
        public bool IsNext
        {
            get { return _isNext; }
            set
            {
                _isNext = value;
                OnPropertyChanged();
            }
        }

        private string _customerName;
        public string CustomerName
        {
            get { return _customerName; }
            set { _customerName = value; OnPropertyChanged(); }
        }

        private int _customerId;
        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; OnPropertyChanged(); }
        }

        private string _OrderStatus;
        public string OrderStatus
        {
            get { return _OrderStatus; }
            set
            {
                _OrderStatus = value;
                OnPropertyChanged();
            }
        }

        private int _OrderListHeight;
        public int OrderListHeight
        {
            get { return _OrderListHeight; }
            set
            {
                _OrderListHeight = value;
                OnPropertyChanged(nameof(OrderListHeight));
            }
        }


        private string _popupMessage;
        public string PopUpMessage
        {
            get { return _popupMessage; }
            set { _popupMessage = value; OnPropertyChanged(); }
        }

        private bool _warningPopUpVsbl;
        public bool WarningPopUpVisible
        {
            get { return _warningPopUpVsbl; }
            set { _warningPopUpVsbl = value; OnPropertyChanged(); }
        }


        public INavigation Navigation { get; set; }
        public bool CreateAndReceive { get; }

        private ObservableCollection<OrderTypePageModel> _OrderTypesCollection;
        public ObservableCollection<OrderTypePageModel> OrderTypesCollection
        {
            get { return _OrderTypesCollection; }
            set { _OrderTypesCollection = value; OnPropertyChanged(); }
        }

        private bool _OrderTypeListIsVisible;
        public bool OrderTypeListIsVisible
        {
            get { return _OrderTypeListIsVisible; }
            set
            {
                _OrderTypeListIsVisible = value;
                OnPropertyChanged();
            }
        }

        private OrderTypePageModel _OrderType;
        private readonly List<string> receiveQPlist;

        public OrderTypePageModel OrderType
        {
            get { return _OrderType; }
            set
            {
                _OrderType = value;
                OnPropertyChanged();
            }
        }

        private int OrderId { get; set; }
        private bool IgnoreInvalidQuilts { get; set; }
        #endregion

        #region EventHandler
        internal EventHandler<ObservableCollection<string>> ActionResult { get; set; }
        #endregion
    }
}
