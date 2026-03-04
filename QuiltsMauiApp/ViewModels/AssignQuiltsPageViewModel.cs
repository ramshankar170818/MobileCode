using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class AssignQuiltsPageViewModel : ObservableObjects
    {
        public ShipQuiltsPageModel DetailsType { get; private set; }

        #region Constructor
        public AssignQuiltsPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            CustomerName = "Customer Name";
            CustomerNumber = "Customer Number";
            OrderNumber = "Order Number";
            CustNameTextColor = CustNumTextColor = OrderNumTextColor = "#8FABC9";
            OnStart();
        }



        #endregion

        #region Methods
        private async void OnStart()
        {
            await GetAllCustomers();
        }


        public async Task GetAllCustomers()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                var response = await new ApiData().GetDataNew<CustomerListModel>(ApiEndpoints.GetAllCustomersOnlyOpenOrdersRequired, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    customerList = response.Data;
                    if (customerList != null && customerList.Count > 0)
                    {
                        customerList[customerList.Count - 1].Seperator = false;
                        CustomerList = customerList;
                        CustomerListHeight = CustomerList.Count * 45;
                        if (CustomerList.Count > 10)
                        {
                            CustomerListHeight = 400;
                            IsSearchBarVisible = true;
                        }
                        else
                        {
                            IsSearchBarVisible = false;
                        }
                    }
                    else
                    {
                        CustomerList = customerList;
                        CustomerListHeight = 35;
                    }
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

        public async Task GetOrderdetails(int custid)
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                var response = await new ApiData().GetDataNew<OrderOpenResponseModel>($"/api/customers/{custid}/Orders/open", true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var OrderDetails = response.Data;
                    if (OrderDetails.Count > 0)
                    {
                        OrderDetails[OrderDetails.Count - 1].Seperator = false;
                        OrderDetailsList = OrderDetails;
                        OrderlistRowHeight = OrderDetailsList.Count * 52;
                        if (OrderDetailsList.Count > 7)
                        {
                            OrderlistRowHeight = 350;
                        }
                    }
                    else
                    {
                        OrderDetailsList = OrderDetails;
                        OrderlistRowHeight = 35;
                    }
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

        public async Task GetQuiltTypeAndRemaining(int customerid, int orderid)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            string Url = $"/api/customers/{customerid}/Orders/QuiltTypeCountsByOrderId/{orderid}";
            var response = await new ApiData().GetData<TypeAndLocationResponse>(Url, true);
            if (response == null)
            {
                IsBusy = false;
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                ObservableCollection<QultTypsebyOrderResponse> datalist = response.Data.quiltTypeCount;
                ShipToLocationDetails = response.Data.shipTo;
                IsLocationInfoVisible = ShipToLocationDetails != null;
                if (datalist != null && datalist.Count > 0)
                {
                    datalist[datalist.Count - 1].Seperator = false;
                    QuiltTypeListForOrder = datalist;
                    int height = QuiltTypeListForOrder.Count == 1 ? 20 : 0;
                    OrderInfoRowHeight = QuiltTypeListForOrder.Count * 50 + 60 + height;
                    if (QuiltTypeListForOrder.Count > 11)
                    {
                        OrderInfoRowHeight = 300;
                    }
                    IsOrderInfoVisible = true;
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }
        #endregion

        #region Commands
        public ICommand TogglePopupCommand => new Command(() =>
        {
            CustomerListVisible = false;
        });

        public ICommand TogglePopupCommand1 => new Command(() =>
        {
            OrderListVisible = false;
        });

        public ICommand SelectCustomerTap => new Command(() =>
        {
            if (CustomerList == null)
            {
                CustomerListVisible = false;
            }
            else
            {
                CustomerListVisible = true;
                OrderListVisible = false;
            }
        });

        public ICommand SelectOrderTap => new Command(() =>
        {
            if (OrderDetailsList == null)
            {
                OrderListVisible = false;
            }
            else
            {
                OrderListVisible = true;
            }
        });

        public CustomerListModel Customerdetails { get; set; }
        public ICommand SelectCustomerNameCommand => new Command(async (obj) =>
        {
            try
            {
                Customerdetails = obj as CustomerListModel;
                CustomerName = Customerdetails.name;
                CustNameTextColor = "#444444";
                CustNumTextColor = "#AAAAAA";
                var cusid = Customerdetails.id;
                CustomerNumber = Customerdetails.customerNumber;
                ShipToLocationDetails = null;
                IsLocationInfoVisible = false;
                await GetOrderdetails(cusid);
                OrderNumber = "Order Number";
                OrderNumTextColor = "#8FABC9";
                IsNext = false;
                IsOrderInfoVisible = false;
                CustomerListVisible = false;
            }
            catch (Exception)
            {
                /*Ignore*/
            }
        });

        public OrderOpenResponseModel Orderdetails { get; set; }
        public ICommand SelectOrderNameCommand => new Command(async (obj) =>
        {
            try
            {
                Orderdetails = obj as OrderOpenResponseModel;
                OrderNumber = Orderdetails.orderNumber;
                OrderNumTextColor = "#444444";
                OrderListVisible = false;
                IsNext = true;
                await GetQuiltTypeAndRemaining(Customerdetails.id, Orderdetails.id);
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

        public ICommand GoToNextCommand => new Command(async () =>
        {
            if (!IsNext)
                return;

            await Navigation.PushAsync(new AssignQuiltQRCodePage(Orderdetails, Customerdetails));
        });

        public ICommand RefreshCommand => new Command(async () =>
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }

                IsRefreshing = true;
                var response = await new ApiData().GetDataNew<CustomerListModel>(ApiEndpoints.GetAllCustomersOnlyOpenOrdersRequired, true);
                if (response == null)
                {
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var Custlist = response.Data;
                    if (Custlist != null && Custlist.Count > 0)
                    {
                        Custlist[Custlist.Count - 1].Seperator = false;
                        CustomerList = Custlist;
                        CustomerListHeight = CustomerList.Count * 45;
                        if (CustomerList.Count > 10)
                        {
                            CustomerListHeight = 400;
                        }
                    }
                    else
                    {
                        CustomerList = Custlist;
                        CustomerListHeight = 35;
                    }

                    CustomerName = "Customer Name";
                    CustomerNumber = "Customer Number";
                    OrderNumber = "Order Number";
                    CustNameTextColor = CustNumTextColor = OrderNumTextColor = "#8FABC9";
                    CustomerListVisible = false;
                    OrderListVisible = false;
                    OrderDetailsList = null;
                    QuiltTypeListForOrder = null;
                    ShipToLocationDetails = null;
                    IsLocationInfoVisible = false;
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
                IsRefreshing = false;
            }
        });

        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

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


        private bool _custListVsbl;
        public bool CustomerListVisible
        {
            get { return _custListVsbl; }
            set
            {
                _custListVsbl = value;
                OnPropertyChanged(nameof(CustomerListVisible));
            }
        }

        private bool _ordrListVsbl;
        public bool OrderListVisible
        {
            get { return _ordrListVsbl; }
            set
            {
                _ordrListVsbl = value;
                OnPropertyChanged(nameof(OrderListVisible));
            }
        }

        private string _custName;
        public string CustomerName
        {
            get { return _custName; }
            set
            {
                _custName = value;
                OnPropertyChanged(nameof(CustomerName));
            }
        }

        private string _custNameColor;
        public string CustNameTextColor
        {
            get { return _custNameColor; }
            set
            {
                _custNameColor = value;
                OnPropertyChanged();
            }
        }

        private string _cusnumColor;
        public string CustNumTextColor
        {
            get { return _cusnumColor; }
            set { _cusnumColor = value; OnPropertyChanged(); }
        }

        private string _ordrNumColor;
        public string OrderNumTextColor
        {
            get { return _ordrNumColor; }
            set { _ordrNumColor = value; OnPropertyChanged(); }
        }

        private ObservableCollection<CustomerListModel> _cusList;
        public ObservableCollection<CustomerListModel> CustomerList
        {
            get { return _cusList; }
            set
            {
                _cusList = value;
                OnPropertyChanged(nameof(CustomerList));
            }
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

        private string _custNum;
        public string CustomerNumber
        {
            get { return _custNum; }
            set
            {
                _custNum = value;
                OnPropertyChanged(nameof(CustomerNumber));
            }
        }

        private string _ordrNum;
        public string OrderNumber
        {
            get { return _ordrNum; }
            set
            {
                _ordrNum = value;
                OnPropertyChanged(nameof(OrderNumber));
            }
        }

        private ObservableCollection<QultTypsebyOrderResponse> _quilttyplist;
        public ObservableCollection<QultTypsebyOrderResponse> QuiltTypeListForOrder
        {
            get { return _quilttyplist; }
            set
            {
                _quilttyplist = value;
                OnPropertyChanged(nameof(QuiltTypeListForOrder));
            }
        }

        private ShipToModel _shipToLocdetails;
        public ShipToModel ShipToLocationDetails
        {
            get { return _shipToLocdetails; }
            set { _shipToLocdetails = value; OnPropertyChanged(); }
        }

        private bool _isOrderInfovsbl;
        public bool IsOrderInfoVisible
        {
            get { return _isOrderInfovsbl; }
            set { _isOrderInfovsbl = value; OnPropertyChanged(); }
        }

        private bool _locInfoVsbl;
        public bool IsLocationInfoVisible
        {
            get { return _locInfoVsbl; }
            set { _locInfoVsbl = value; OnPropertyChanged(); }
        }


        private int _inforowheight;
        public int OrderInfoRowHeight
        {
            get { return _inforowheight; }
            set { _inforowheight = value; OnPropertyChanged(); }
        }

        private int _ordrListheight;
        public int OrderlistRowHeight
        {
            get { return _ordrListheight; }
            set { _ordrListheight = value; OnPropertyChanged(nameof(OrderlistRowHeight)); }
        }

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get { return _isRefreshing; }
            set { _isRefreshing = value; OnPropertyChanged(nameof(IsRefreshing)); }
        }

        private int _customerlistHight;

        public int CustomerListHeight
        {
            get { return _customerlistHight; }
            set { _customerlistHight = value; OnPropertyChanged(nameof(CustomerListHeight)); }
        }

        public ObservableCollection<CustomerListModel> customerList { get; private set; }

        private bool _isSearchBarVsbl;
        public bool IsSearchBarVisible
        {
            get { return _isSearchBarVsbl; }
            set { _isSearchBarVsbl = value; OnPropertyChanged(); }
        }


        #endregion
    }
}
