using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views.CustomViews;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;
using RGPopup.Maui.Services;

namespace QuiltsMobileApp.ViewModels
{
    public class ShipQuiltDetailPageViewModel : ObservableObjects
    {
        #region Constructor

        public ShipQuiltDetailPageViewModel(INavigation navigation, List<string> shipQPlist, Order shippingDatils)
        {
            Navigation = navigation;
            ETACollection = new ObservableCollection<ShipmentEtaResponsePageModel>();
            CarrierCollection = new ObservableCollection<ShipQuiltCarrierPageModel>();
            LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>();
            consignedCustomerList = new ObservableCollection<ConsignedCustomerModel>();
            OrderDetailsList = new ObservableCollection<OrderOpenResponseModel>();
            CustomerList = new ObservableCollection<CustomerModel>();
            CompanyList = new ObservableCollection<CompanyModel>();
            ShipmentTypesCollection = new ObservableCollection<ShipmentTypeModel>();
            ShipQPList = new List<string>(shipQPlist);
            UpdateDetails(shippingDatils);

        }

        private void UpdateDetails(Order shippingDatils)
        {
            bool isServiceCenterUser = UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User";
            bool isMasterAdminOrWarehouseUser = UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User";
            bool isConsignmentUser = UserSecrets.User_type == "Consignment Admin" || UserSecrets.User_type == "Consignment Manager" || UserSecrets.User_type == "Consignment User";
            bool showReturnToCustomer = string.Equals(UserSecrets.User_type, "Customer Admin", StringComparison.OrdinalIgnoreCase) ||
                                        string.Equals(UserSecrets.User_type, "Customer manager", StringComparison.OrdinalIgnoreCase) ||
                                        string.Equals(UserSecrets.User_type, "Customer User", StringComparison.OrdinalIgnoreCase);

            ShowReturnToCustomer = showReturnToCustomer && UserSecrets.Is_Freight_Forwarder;
            RegionCustAndOrderEnable = isServiceCenterUser;
            RegionVisible = MAorWUSelectionVisible = isMasterAdminOrWarehouseUser || isServiceCenterUser;
            ConsignedSelectionVisible = isConsignmentUser;
            ShipmentEnable = LocationSelectionEnable = true;

            if (shippingDatils != null)
            {

                //SelectedCompany = new CompanyModel { id = shippingDatils.companyId, name = shippingDatils.companyName };
                SelectedCustomer = new CustomerModel { id = shippingDatils.customerId, name = shippingDatils.customerName };
                SelectedOrder = new OrderOpenResponseModel { id = shippingDatils.orderId, orderNumber = shippingDatils.orderNumber };

                if (shippingDatils.shipTo != null && shippingDatils.orderTypeId == 3)
                {
                    LocationSelectionEnable = false;
                    SelectedLocation = new ShipQuiltLocationPageModel { id = shippingDatils.shipTo.id, name = shippingDatils.shipTo.shipToLocation };
                }

                RegionVisible = shippingDatils.companyName != null;
                RegionCustAndOrderEnable = false;
                MAorWUSelectionVisible = true;
            }
            else
            {
                _isOtherShipment = true;
                RegionVisible = MAorWUSelectionVisible = RegionCustAndOrderEnable = isServiceCenterUser || isMasterAdminOrWarehouseUser;
                //ShipmentEnable = !isMasterAdminOrWarehouseUser;
                SelectedShipmentType = isMasterAdminOrWarehouseUser || isServiceCenterUser ? new ShipmentTypeModel { id = 4, name = "Internal Transfer" } : null;
                ShipmentTypeChangeCommand?.Execute(null);
            }

        }

        #endregion

        #region Methods

        private async Task GetCompanies()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            var response = await new ApiData().GetDataNew<CompanyModel>("/api/Generic/companies", true);
            if (response == null)
            {
                IsBusy = false;
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                var compList = response.Data;
                if (compList.Count > 0)
                {
                    compList[compList.Count - 1].Seperator = false;
                    CompanyList = new ObservableCollection<CompanyModel>(compList);
                    ListHeight = CompanyList.Count > 10 ? 400 : CompanyList.Count * 40;
                }
                else
                {
                    CompanyList = compList;
                    ListHeight = 35;
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        private async Task GetCustomers()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }
            //if (SelectedCompany == null)
            //{
            //    Toast.LongAlert("Please select company first!");
            //    return;
            //}

            IsBusy = true;
            var response = await new ApiData().GetDataNew<CustomerModel>($"/api/CustGroup/GetAllCustGroups", true);
            if (response == null)
            {
                IsBusy = false;
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                var custList = response.Data;
                if (custList.Count > 0)
                {
                    custList[custList.Count - 1].Seperator = false;
                    CustomerList = new ObservableCollection<CustomerModel>(custList);
                    ListHeight = CustomerList.Count > 10 ? 400 : CustomerList.Count * 40;
                }
                else
                {
                    CustomerList = new ObservableCollection<CustomerModel>(custList);
                    ListHeight = 35;
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        public async Task GetOrderdetails()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                if ((UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User" || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User") && SelectedCustomer == null)
                {
                    Toast.LongAlert("Please select customer first!");
                    return;
                }

                IsBusy = true;
                string baseUrl = UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                               || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User"
                    ? $"/api/customers/{SelectedCustomer.id}/Orders/open"
                    : $"/api/customers/{SelectedConsignedCustomer.id}/Orders/open";
                var response = await new ApiData().GetDataNew<OrderOpenResponseModel>(baseUrl, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var orderDetails = response.Data;
                    if (orderDetails.Count > 0)
                    {
                        orderDetails[orderDetails.Count - 1].Seperator = false;
                        OrderDetailsList = new ObservableCollection<OrderOpenResponseModel>(orderDetails);
                        ListHeight = OrderDetailsList.Count > 10 ? 400 : OrderDetailsList.Count * 45;
                    }
                    else
                    {
                        OrderDetailsList = new ObservableCollection<OrderOpenResponseModel>(orderDetails);
                        ListHeight = 35;
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }

            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }
        }



        internal ObservableCollection<ConsignedCustomerModel> consignedCustomerList { get; private set; }
        private async Task GetConsignedCustomers()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            var response = await new ApiData().GetDataNew<ConsignedCustomerModel>($"/api/Shipments/GetConsignedCustomer", true);
            if (response == null)
            {
                IsBusy = false;
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                consignedCustomerList = response.Data;
                if (consignedCustomerList.Count > 0)
                {
                    consignedCustomerList[consignedCustomerList.Count - 1].Seperator = false;
                    ConsignedCustomerList = new ObservableCollection<ConsignedCustomerModel>(consignedCustomerList);
                    ListHeight = ConsignedCustomerList.Count > 10 ? 450 : ConsignedCustomerList.Count * 45;
                    IsConsignedSearchBarVisible = ConsignedCustomerList.Count > 10;
                }
                else
                {
                    ConsignedCustomerList = new ObservableCollection<ConsignedCustomerModel>(consignedCustomerList);
                    ListHeight = 35;
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        public async Task GetLocations()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                string baseUrl = string.Empty;
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                    || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User")
                {
                    if (SelectedShipmentType?.name == "Internal Transfer")
                    {
                        baseUrl = "/api/Locations/GetLocationsByLocationType?locationIds=4";
                    }
                    else
                    {
                        baseUrl = $"/api/Locations/GetLocationsByOrderId?orderId={SelectedOrder?.id}";
                    }
                }
                else if (UserSecrets.User_type == "Consignment Admin" || UserSecrets.User_type == "Consignment Manager" || UserSecrets.User_type == "Consignment User")
                {
                    if (SelectedConsignedCustomer == null)
                    {
                        Toast.LongAlert("Please select customer first!");
                        return;
                    }
                    baseUrl = $"/api/Locations/GetLocationsByCustomerId/{SelectedConsignedCustomer.id}";
                }
                else
                {
                    baseUrl = $"/api/Locations/GetLocationsByCustomerGroupIdForCompanyUser/{UserSecrets.Customer_Group_Id}?selfLocationRequired=false";
                }
                var response = await new ApiData().GetDataNew<ShipQuiltLocationPageModel>(baseUrl, true);

                if (response == null)
                    return;

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    LocatonCollection = response.Data;
                    LocationListIsVisible = true;
                    locationList = response.Data;
                    if (locationList != null && locationList.Count > 0)
                    {
                        locationList[locationList.Count - 1].Seperator = false;
                        LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>(locationList);
                        ListHeight = LocatonCollection.Count > 10 ? 450 : LocatonCollection.Count * 45;
                        IsLocationSearchBarVisible = LocatonCollection.Count > 10;

                    }
                    else
                    {
                        LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>(locationList);
                        ListHeight = 35;
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }


            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }

        }
        public async Task GetLocationsByOrderId()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                string baseUrl = string.Empty;

                baseUrl = $"/api/Customers/GetCustomerForOrder";

                var customerDetail = await new ApiData().PostDataNew<PalletQuiltDataResponseModel>(baseUrl, ShipQPList);

                if (customerDetail == null || customerDetail.Data?.Count == 0) 
                {
                    return;
                }

                baseUrl = $"/api/Locations/GetLocationsByCustomerId/{customerDetail.Data[0].customerId}?locationTypeId=2";
               
                var response = await new ApiData().GetDataNew<ShipQuiltLocationPageModel>(baseUrl, true);

                if (response == null)
                    return;

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    LocatonCollection = response.Data;
                    LocationListIsVisible = true;
                    locationList = response.Data;
                    if (locationList != null && locationList.Count > 0)
                    {
                        locationList[locationList.Count - 1].Seperator = false;
                        LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>(locationList);
                        ListHeight = LocatonCollection.Count > 10 ? 450 : LocatonCollection.Count * 45;
                        IsLocationSearchBarVisible = LocatonCollection.Count > 10;

                    }
                    else
                    {
                        LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>(locationList);
                        ListHeight = 35;
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }


            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }

        }

        public async Task GetCarrier()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                string baseUrl = "/api/Carrier/GetPreferredCarriers/";
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                    || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User")
                {
                    if (SelectedShipmentType?.name == "Internal Transfer")
                    {
                        baseUrl += 0;
                    }
                    else
                    {
                        if (SelectedCustomer == null)
                        {
                            Toast.LongAlert("Please select customer first!");
                            return;
                        }
                        baseUrl += SelectedCustomer.id;
                    }
                }
                else if (UserSecrets.User_type == "Consignment Admin" || UserSecrets.User_type == "Consignment Manager" || UserSecrets.User_type == "Consignment User")
                {
                    if (SelectedConsignedCustomer == null)
                    {
                        Toast.LongAlert("Please select customer first!");
                        return;
                    }
                    baseUrl += SelectedConsignedCustomer.id;
                }
                else
                {
                    baseUrl += UserSecrets.Customer_Group_Id;
                }
                var response = await new ApiData().GetDataNew<ShipQuiltCarrierPageModel>(baseUrl, true);

                ShipQuiltCarrierPageModel modelcarrier = new ShipQuiltCarrierPageModel()
                {
                    id = 0,
                    name = "Other",
                    phoneNumber = null,
                    additionalNotes = null,
                    isPreferred = false,
                    customerId = 0
                };
                if (response == null)
                    return;

                response.Data.Add(modelcarrier);
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    CarrierIsVisible = true;
                    carrierList = response.Data;
                    if (carrierList != null && carrierList.Count > 0)
                    {
                        carrierList[carrierList.Count - 1].Seperator = false;
                        CarrierCollection = new ObservableCollection<ShipQuiltCarrierPageModel>(carrierList);

                        ListHeight = CarrierCollection.Count > 10 ? 450 : CarrierCollection.Count * 45;
                        IsCarrierSearchBarVisible = CarrierCollection.Count > 10;
                    }
                    else
                    {
                        CarrierCollection = new ObservableCollection<ShipQuiltCarrierPageModel>(carrierList);
                        ListHeight = 35;
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }

        }

        public async Task GetETAs()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                var etaResponse = await new ApiData().GetDataNew<ShipmentEtaResponsePageModel>("/api/Generic/shipmentETAs", true);

                if (etaResponse == null)
                    return;

                if (etaResponse.StatusCode == Constants.HttpStatusCodeOk && etaResponse.Data != null)
                {
                    ETACollection = etaResponse.Data;
                    ETAListIsVisible = true;
                    var etaData = etaResponse.Data;
                    if (etaData != null && etaData.Count > 0)
                    {
                        etaData[etaData.Count - 1].Seperator = false;
                        ETACollection = new ObservableCollection<ShipmentEtaResponsePageModel>(etaData);
                        ListHeight = ETACollection.Count > 10 ? 400 : ETACollection.Count * 40;
                    }
                    else
                    {
                        ETACollection = new ObservableCollection<ShipmentEtaResponsePageModel>(etaData);
                        ListHeight = 35;
                    }
                }
                else
                {
                    Toast.LongAlert(etaResponse.Message);
                }
            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void GetShipmentTypes()
        {
            IsBusy = true;

            // Define the basic shipment types
            ObservableCollection<ShipmentTypeModel> baseShipmentTypes = new ObservableCollection<ShipmentTypeModel>
            {
                new ShipmentTypeModel { id = 1, name = "Protected" },
                new ShipmentTypeModel { id = 2, name = "Reverse" },
                new ShipmentTypeModel { id = 3, name = "Transfer" },
            };

            if (_isOtherShipment && ( UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User"))
                baseShipmentTypes.Add(new ShipmentTypeModel { id = 4, name = "Internal Transfer" });

            ShipmentTypesCollection = new ObservableCollection<ShipmentTypeModel>(baseShipmentTypes);
            ShipmentTypesCollection[ShipmentTypesCollection.Count - 1].Seperator = false; // Using the range operator to access the last element
            ListHeight = ShipmentTypesCollection.Count * 35;
            ShipmentTypeListIsVisible = true;
            IsBusy = false;
        }

        public void ShipEnableValidation()
        {
            bool isValidSelection = SelectedLocation != null && SelectedETA != null && SelectedCarrier != null && SelectedShipmentType != null;

            if (RegionCustAndOrderEnable)
            {
                bool isOrderSelected = false;
                if (SelectedShipmentType.name != "Internal Transfer")
                {
                    isOrderSelected = (SelectedCustomer != null && SelectedOrder != null);
                }
                else
                {
                    isOrderSelected = true;
                }
                IsShipmentEnable = isOrderSelected && isValidSelection;
            }
            else
            {
                IsShipmentEnable = isValidSelection;
            }

            if (IsOtherCarrierNameEntryVisible)
            {
                IsShipmentEnable &= !string.IsNullOrWhiteSpace(OrtherCarrierName);
            }
        }


        #endregion

        #region Commands
        public ICommand ShipCommand => new Command(async () =>
        {
            if (!IsShipmentEnable)
                return;

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                IsBusy = true;
                IFormatProvider formatProvider = new CultureInfo("en-US");

                // Parse the input string into a DateTimeOffset
                DateTimeOffset dateTimeOffset = DateTimeOffset.Parse(selectedDate.ToString("MM/dd/yyyy"), formatProvider);

                // Convert it to a DateTime (without the offset)
                DateTime dateTimeWithoutOffset = dateTimeOffset.DateTime;
                int custimerId = 0;
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                    || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User")
                {
                    if (SelectedShipmentType?.name == "Internal Transfer")
                    {
                        custimerId = 0;
                    }
                    else
                    {
                        custimerId = SelectedCustomer.id;
                    }
                }
                else if (UserSecrets.User_type == "Consignment Admin" || UserSecrets.User_type == "Consignment Manager" || UserSecrets.User_type == "Consignment User")
                {
                    custimerId = SelectedConsignedCustomer.id;
                }
                else
                {
                    custimerId = (int)UserSecrets.Customer_Group_Id;
                }
                ShipmentRequestPageModel req = new ShipmentRequestPageModel
                {
                    id = 0,
                    orderId = SelectedOrder != null ? SelectedOrder.id : 0,
                    customerGroupId = custimerId,
                    shipmentTypeId = SelectedShipmentType.id,
                    locationId = SelectedLocation.id,
                    shipmentETAId = SelectedETA.id,
                    carrierId = SelectedCarrier.id,
                    carrierName = SelectedCarrier.name == "Other" ? OrtherCarrierName : SelectedCarrier.name,
                    inventories = ShipQPList,
                    proNumber = ProNumber,
                    additionalNotes = " ",
                    shipmentNumber = ShipmentNumber,
                    shippingDate = dateTimeWithoutOffset,
                    confirmAssignShip = confirmAssignShip,
                    confirmCustomerAssign = confirmCustomerAssign,
                    ignoreInvalidQuilts = ignoreInvalidQuilts
                };
                var shipmentResp = await new ApiData().PostDataNew<string>("/api/Shipments", req, true);
                if (shipmentResp == null)
                {
                    Toast.LongAlert(Constants.SomethingWentWrong);
                    return;
                }

                string errorList = shipmentResp.ErrorDetails != null ? string.Join(", ", shipmentResp.ErrorDetails) : string.Empty;
                string itemList = shipmentResp.Data != null ? string.Join(", ", shipmentResp.Data) : string.Empty;
                if (shipmentResp.StatusCode == 400 && shipmentResp.ErrorType == "Confirm")
                {
                    itemList = ignoreInvalidQuilts ? "" : itemList;
                    PopUpMessage = $"{shipmentResp.Message} \n {errorList}";
                    ConfirmationPopupVisible = true;

                    switch (shipmentResp.Id)
                    {
                        case 1:
                            confirmAssignShip = true;
                            break;
                        case 2:
                            confirmCustomerAssign = true;
                            break;
                        case 3:
                            ignoreInvalidQuilts = true;
                            break;
                        default:
                            break;
                    }
                    return;
                }

                if (shipmentResp.StatusCode == Constants.HttpStatusCodeOk)
                {
                    if (shipmentResp.ErrorType == "Popup")
                    {
                        await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Success", $"{shipmentResp.Message} \n {errorList}"));
                    }
                    else
                    {
                        Toast.LongAlert(shipmentResp.Message);
                    }
                    await Navigation.PopToRootAsync();
                }
                else
                {
                    if (shipmentResp.ErrorType == "Popup")
                    {
                        await PopupNavigation.Instance.PushAsync(new WarningMessagePopupPage("Group", $"{shipmentResp.Message} \n {errorList}"));
                    }
                    else
                    {
                        Toast.LongAlert(shipmentResp.Message);
                    }
                    confirmAssignShip = false;
                    ignoreInvalidQuilts = false;
                    confirmCustomerAssign = false;
                }
            }
            catch (Exception)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
            }
            finally
            {
                IsBusy = false;
            }
        });

        public ICommand ToggleConfirmation => new Command(() =>
        {
            confirmAssignShip = false;
            ignoreInvalidQuilts = false;
            confirmCustomerAssign = false;
            PopUpMessage = string.Empty;
            ConfirmationPopupVisible = false;
        });

        private bool confirmAssignShip = false;
        private bool ignoreInvalidQuilts = false;
        private bool confirmCustomerAssign = false;
        public ICommand ConfirmationCommand => new Command(() =>
        {
            try
            {
                ConfirmationPopupVisible = false;
                ShipCommand.Execute(true);
            }
            catch (Exception)
            {
                /*Ignore*/
            }
        });

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });
        public ICommand TogglePopupCommand => new Command(() =>
        {
            CompanyListIsVisible = CustomerListIsVisible = OrderListVisible = LocationListIsVisible
            = ETAListIsVisible = CarrierIsVisible = ShipmentTypeListIsVisible = false;
        });

        public ICommand SelectCompanyOrRegionCmd => new Command(async () =>
        {
            await GetCompanies();
            CompanyListIsVisible = CompanyList != null;
            CustomerListIsVisible = OrderListVisible = LocationListIsVisible = ETAListIsVisible
            = CarrierIsVisible = ShipmentTypeListIsVisible = false;
        });
        public ICommand CompanyChangeCommand => new Command(() =>
        {
            IsShipmentEnable = CompanyListIsVisible = false;

            SelectedCustomer = null;
            CustomerList = null;

            SelectedOrder = null;
            OrderDetailsList = null;

            SelectedLocation = null;
            LocatonCollection = null;

            SelectedCarrier = null;
            CarrierCollection = null;
        });



        public ICommand SelectCustomerCommand => new Command(async () =>
        {
            await GetCustomers();
            CustomerListIsVisible = CustomerList != null;
            CompanyListIsVisible = OrderListVisible = LocationListIsVisible = ETAListIsVisible
            = CarrierIsVisible = ShipmentTypeListIsVisible = false;
        });
        public ICommand CustomerChangeCommand => new Command(() =>
        {
            IsShipmentEnable = CustomerListIsVisible = false;

            SelectedOrder = null;
            OrderDetailsList = null;

            SelectedLocation = null;
            LocatonCollection = null;

            SelectedCarrier = null;
            CarrierCollection = null;
        });

        public ICommand SelectOrderCommand => new Command(async () =>
        {
            await GetOrderdetails();
            OrderListVisible = OrderDetailsList != null;
            CompanyListIsVisible = CustomerListIsVisible = LocationListIsVisible = ETAListIsVisible
            = CarrierIsVisible = ShipmentTypeListIsVisible = false;

        });
        public ICommand OrderChangeCommand => new Command(() =>
        {
            IsShipmentEnable = OrderListVisible = false;

            SelectedLocation = null;
            LocatonCollection = null;

            SelectedCarrier = null;
            CarrierCollection = null;
        });



        public ICommand SelectConsignedCustomerTap => new Command(async () =>
        {
            await GetConsignedCustomers();
            ConsignedCustomerListVisible = ConsignedCustomerList != null;
            LocationListIsVisible = ETAListIsVisible
            = CarrierIsVisible = ShipmentTypeListIsVisible = false;
        });
        public ICommand ConsignedCustomerChangeCommand => new Command(() =>
        {
            IsShipmentEnable = ConsignedCustomerListVisible = false;

            SelectedLocation = null;
            LocatonCollection = null;

            SelectedCarrier = null;
            CarrierCollection = null;

        });


        public ICommand SelectLocationTap => new Command(async () =>
        {
            if (ReturnToCustomer)
            {
                await GetLocationsByOrderId();
            }
            else
            {
                await GetLocations();
            }
            LocationListIsVisible = LocatonCollection != null;
            ETAListIsVisible = CarrierIsVisible = ShipmentTypeListIsVisible = false;
        });
        public ICommand LocationChangeCommand => new Command(() =>
        {
            LocationListIsVisible = false;
            ShipEnableValidation();
        });


        public ICommand SelectShipmentTypeTap => new Command(() =>
        {
            GetShipmentTypes();
            ShipmentTypeListIsVisible = ShipmentTypesCollection != null;
            LocationListIsVisible = ETAListIsVisible = CarrierIsVisible = false;
        });
        public ICommand ShipmentTypeChangeCommand => new Command((obj) =>
        {
            ShipmentTypeListIsVisible = false;
            if (SelectedShipmentType?.name == "Internal Transfer")
            {
                RegionVisible = MAorWUSelectionVisible = false;
            }
            else
            {
                RegionVisible = MAorWUSelectionVisible = UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User"
                                      || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User";

            }
            ShipEnableValidation();
        });



        public ICommand SelectCarrierTap => new Command(async () =>
        {
            await GetCarrier();
            CarrierIsVisible = CarrierCollection != null;
            LocationListIsVisible = ETAListIsVisible = ShipmentTypeListIsVisible = false;
        });
        public ICommand CarrierChangeCommand => new Command(() =>
        {
            IsOtherCarrierNameEntryVisible = SelectedCarrier?.name == "Other";
            CarrierIsVisible = false;
            ShipEnableValidation();
        });



        public ICommand SelectETATap => new Command(async () =>
        {
            await GetETAs();
            ETAListIsVisible = ETACollection != null;
            ShipmentTypeListIsVisible = CarrierIsVisible = LocationListIsVisible = false;
            ShipEnableValidation();
        });
        public ICommand ETAChangeCommand => new Command(() =>
        {
            ETAListIsVisible = false;
            ShipEnableValidation();
        });
        #endregion

        #region Properties
        private bool _isOtherShipment;
        internal DateTime selectedDate = DateTime.Today.Date;

        private ObservableCollection<ShipQuiltLocationPageModel> _locatonCollection;
        public ObservableCollection<ShipQuiltLocationPageModel> LocatonCollection
        {
            get { return _locatonCollection; }
            set
            {
                _locatonCollection = value;
                OnPropertyChanged();
            }
        }



        private int _listHeight;
        public int ListHeight
        {
            get { return _listHeight; }
            set
            {
                _listHeight = value;
                OnPropertyChanged(nameof(ListHeight));
            }
        }


        private bool _isShip;
        public bool IsShipmentEnable
        {
            get { return _isShip; }
            set
            {
                _isShip = value;
                OnPropertyChanged();
            }
        }

        private bool _locationListIsVisible;
        public bool LocationListIsVisible
        {
            get { return _locationListIsVisible; }
            set
            {
                _locationListIsVisible = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ShipQuiltLocationPageModel> locationList { get; private set; }

        private ShipQuiltLocationPageModel _shipQuilt;
        public ShipQuiltLocationPageModel ShipQuilt
        {
            get { return _shipQuilt; }
            set
            {
                _shipQuilt = value; OnPropertyChanged();
            }
        }

        private string _shipmentNum;
        public string ShipmentNumber
        {
            get { return _shipmentNum; }
            set { _shipmentNum = value; OnPropertyChanged(); }
        }

        private string _proNumber;
        public string ProNumber
        {
            get { return _proNumber; }
            set { _proNumber = value; OnPropertyChanged(nameof(ProNumber)); }
        }

        private bool _maOrdervisible;
        public bool MAorWUSelectionVisible
        {
            get { return _maOrdervisible; }
            set { _maOrdervisible = value; OnPropertyChanged(); }
        }

        private List<string> ShipQPList { get; set; }

        public INavigation Navigation { get; set; }



        private string _ortherCrName;
        public string OrtherCarrierName
        {
            get { return _ortherCrName; }
            set { _ortherCrName = value; OnPropertyChanged(nameof(OrtherCarrierName)); }
        }

        private bool _isOthercrNameVsbl;
        public bool IsOtherCarrierNameEntryVisible
        {
            get { return _isOthercrNameVsbl; }
            set { _isOthercrNameVsbl = value; OnPropertyChanged(); }
        }


        //private CompanyModel _selectedCompany;
        //public CompanyModel SelectedCompany
        //{
        //    get { return _selectedCompany; }
        //    set { _selectedCompany = value; OnPropertyChanged(); }
        //}
        private bool _regionVisible;
        public bool RegionVisible
        {
            get { return _regionVisible; }
            set { _regionVisible = value; OnPropertyChanged(); }
        }


        private CustomerModel _selectedCustomer;
        public CustomerModel SelectedCustomer
        {
            get { return _selectedCustomer; }
            set { _selectedCustomer = value; OnPropertyChanged(); }
        }

        private OrderOpenResponseModel _selectedOrder;
        public OrderOpenResponseModel SelectedOrder
        {
            get { return _selectedOrder; }
            set { _selectedOrder = value; OnPropertyChanged(); }
        }

        private ShipQuiltLocationPageModel _selectedLoc;
        public ShipQuiltLocationPageModel SelectedLocation
        {
            get { return _selectedLoc; }
            set { _selectedLoc = value; OnPropertyChanged(); }
        }

        private bool _carrierIsVisible;
        public bool CarrierIsVisible
        {
            get { return _carrierIsVisible; }
            set
            {
                _carrierIsVisible = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ShipQuiltCarrierPageModel> carrierList { get; private set; }

        private ShipQuiltCarrierPageModel _carrierPage;
        public ShipQuiltCarrierPageModel SelectedCarrier
        {
            get { return _carrierPage; }
            set
            {
                _carrierPage = value; OnPropertyChanged();
            }
        }

        private ObservableCollection<ShipQuiltCarrierPageModel> _carrierCollection;
        public ObservableCollection<ShipQuiltCarrierPageModel> CarrierCollection
        {
            get
            {
                return _carrierCollection;
            }
            set
            {
                _carrierCollection = value;
                OnPropertyChanged();
            }
        }


        private bool _shipmentTypeListIsVisible;
        public bool ShipmentTypeListIsVisible
        {
            get { return _shipmentTypeListIsVisible; }
            set
            {
                _shipmentTypeListIsVisible = value;
                OnPropertyChanged();
            }
        }

        private ShipmentTypeModel _selectedShipmentType;
        public ShipmentTypeModel SelectedShipmentType
        {
            get { return _selectedShipmentType; }
            set { _selectedShipmentType = value; OnPropertyChanged(); }
        }

        private ObservableCollection<ShipmentTypeModel> _shipmentTypesCollection;
        public ObservableCollection<ShipmentTypeModel> ShipmentTypesCollection
        {
            get { return _shipmentTypesCollection; }
            set { _shipmentTypesCollection = value; OnPropertyChanged(); }
        }


        private bool _eTAListIsVisible;
        public bool ETAListIsVisible
        {
            get { return _eTAListIsVisible; }
            set
            {
                _eTAListIsVisible = value;
                OnPropertyChanged();
            }
        }

        private ShipmentEtaResponsePageModel _selectedETA;
        public ShipmentEtaResponsePageModel SelectedETA
        {
            get { return _selectedETA; }
            set
            {
                _selectedETA = value; OnPropertyChanged();
            }
        }

        private ObservableCollection<ShipmentEtaResponsePageModel> _eTACollection;
        public ObservableCollection<ShipmentEtaResponsePageModel> ETACollection
        {
            get
            {
                return _eTACollection;
            }
            set
            {
                _eTACollection = value;
                OnPropertyChanged();
            }
        }


        private bool _consignedCustVisible;
        public bool ConsignedSelectionVisible
        {
            get { return _consignedCustVisible; }
            set { _consignedCustVisible = value; OnPropertyChanged(); }
        }

        private bool _conCustListVsbl;
        public bool ConsignedCustomerListVisible
        {
            get { return _conCustListVsbl; }
            set { _conCustListVsbl = value; OnPropertyChanged(); }
        }

        private ConsignedCustomerModel _selectedconCustomer;
        public ConsignedCustomerModel SelectedConsignedCustomer
        {
            get { return _selectedconCustomer; }
            set { _selectedconCustomer = value; OnPropertyChanged(); }
        }

        private ObservableCollection<ConsignedCustomerModel> _conCustomerist;
        public ObservableCollection<ConsignedCustomerModel> ConsignedCustomerList
        {
            get { return _conCustomerist; }
            set { _conCustomerist = value; OnPropertyChanged(); }
        }

        private bool _locSelectionEnable;
        public bool LocationSelectionEnable
        {
            get { return _locSelectionEnable; }
            set { _locSelectionEnable = value; OnPropertyChanged(); }
        }

        private bool _confirmPopVsbl;
        public bool ConfirmationPopupVisible
        {
            get { return _confirmPopVsbl; }
            set { _confirmPopVsbl = value; OnPropertyChanged(); }
        }

        private string _popUpmessage;
        public string PopUpMessage
        {
            get { return _popUpmessage; }
            set { _popUpmessage = value; OnPropertyChanged(); }
        }

        private bool _consignedSearchBar;
        public bool IsConsignedSearchBarVisible
        {
            get { return _consignedSearchBar; }
            set { _consignedSearchBar = value; OnPropertyChanged(); }
        }

        private bool _isLocationSearchBarVsbl;
        public bool IsLocationSearchBarVisible
        {
            get { return _isLocationSearchBarVsbl; }
            set { _isLocationSearchBarVsbl = value; OnPropertyChanged(); }
        }

        private bool _isCarrierSearchvsbl;
        public bool IsCarrierSearchBarVisible
        {
            get { return _isCarrierSearchvsbl; }
            set { _isCarrierSearchvsbl = value; OnPropertyChanged(); }
        }


        private ObservableCollection<CompanyModel> _companyList;
        public ObservableCollection<CompanyModel> CompanyList
        {
            get { return _companyList; }
            set { _companyList = value; OnPropertyChanged(); }
        }

        private ObservableCollection<CustomerModel> _customerist;
        public ObservableCollection<CustomerModel> CustomerList
        {
            get { return _customerist; }
            set { _customerist = value; OnPropertyChanged(); }
        }

        private ObservableCollection<OrderOpenResponseModel> _ordrDetailsList;
        public ObservableCollection<OrderOpenResponseModel> OrderDetailsList
        {
            get { return _ordrDetailsList; }
            set
            {
                _ordrDetailsList = value;
                OnPropertyChanged(nameof(OrderDetailsList));
            }
        }
        private bool _companyListVsbl;
        public bool CompanyListIsVisible
        {
            get { return _companyListVsbl; }
            set { _companyListVsbl = value; OnPropertyChanged(); }
        }

        private bool _CustListVsbl;
        public bool CustomerListIsVisible
        {
            get { return _CustListVsbl; }
            set { _CustListVsbl = value; OnPropertyChanged(); }
        }

        private bool _orderListVsbl;
        public bool OrderListVisible
        {
            get { return _orderListVsbl; }
            set { _orderListVsbl = value; OnPropertyChanged(); }
        }

        private bool _regionCusOrderEnable;
        public bool RegionCustAndOrderEnable
        {
            get { return _regionCusOrderEnable; }
            set { _regionCusOrderEnable = value; OnPropertyChanged(); }
        }

        private bool _shipemntEnable;
        public bool ShipmentEnable
        {
            get { return _shipemntEnable; }
            set { _shipemntEnable = value; OnPropertyChanged(); }
        }

        private bool _showReturnToCustomer;
        public bool ShowReturnToCustomer
        {
            get { return _showReturnToCustomer; }
            set { _showReturnToCustomer = value; OnPropertyChanged(); }
        }

        private bool _returnToCustomer;
        public bool ReturnToCustomer
        {
            get { return _returnToCustomer; }
            set { _returnToCustomer = value; OnPropertyChanged(); }
        }


        #endregion
    }
}
