using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class AssignAndSaveQuiltViewModel : ObservableObjects
    {
        #region Constructor
        public AssignAndSaveQuiltViewModel(INavigation navigation, CustomerListModel customerListModel, OrderOpenResponseModel orderdetails, QuiltPalletforAssign quiltPalletforAssign)
        {
            Navigation = navigation;
            IsBusy = false;
            UpdateDetails(customerListModel, orderdetails, quiltPalletforAssign);
        }

        #endregion

        #region Methods
        private void UpdateDetails(CustomerListModel customerListModel, OrderOpenResponseModel orderdetails, QuiltPalletforAssign quiltPalletforAssign)
        {
            try
            {
                CustomerName = customerListModel.name;
                Customerid = customerListModel.id;
                CustomerNumber = customerListModel.customerNumber;
                OrderNumber = orderdetails.orderNumber;
                Orderid = orderdetails.id;
                QuiltandPalletforAssign = quiltPalletforAssign;
                _ = GetQuiltTypeAndRemaining();
            }
            catch (Exception)
            {
                /*Ignore*/
            }
        }
        public async Task GetQuiltTypeAndRemaining()
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            string Url = $"/api/customers/{Customerid}/Orders/QuiltTypeCountsByOrderId/{Orderid}";
            var response = await new ApiData().GetData<TypeAndLocationResponse>(Url, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                IsBusy = false;
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                ObservableCollection<QultTypsebyOrderResponse> datalist = response.Data.quiltTypeCount;
                ShipToLocationDetails = response.Data.shipTo;
                IsLocationInfoVisible = ShipToLocationDetails != null;

                if (datalist == null || datalist.Count == 0)
                    return;

                datalist[datalist.Count - 1].Seperator = false;
                QuiltTypeListForOrder = datalist;
                OrderInfoRowHeight = QuiltTypeListForOrder.Count * 50 + 60;
                if (QuiltTypeListForOrder.Count > 11)
                {
                    OrderInfoRowHeight = 300;
                }
                IsOrderinfoVisible = true;
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;

        }
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }
        public QuiltPalletforAssign QuiltandPalletforAssign { get; set; }

        public int Customerid { get; set; }
        public int Orderid { get; set; }
        private string _cusName;
        public string CustomerName
        {
            get { return _cusName; }
            set { _cusName = value; OnPropertyChanged(); }
        }

        private string _ordrNum;

        public string OrderNumber
        {
            get { return _ordrNum; }
            set { _ordrNum = value; OnPropertyChanged(); }
        }
        private string _custNum;

        public string CustomerNumber
        {
            get { return _custNum; }
            set { _custNum = value; OnPropertyChanged(); }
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
        private bool _isOrderInfovsbl;
        public bool IsOrderinfoVisible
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

        private ShipToModel _shipToLocdetails;
        public ShipToModel ShipToLocationDetails
        {
            get { return _shipToLocdetails; }
            set { _shipToLocdetails = value; OnPropertyChanged(); }
        }

        private int _inforowheight;
        public int OrderInfoRowHeight
        {
            get { return _inforowheight; }
            set { _inforowheight = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand SaveAndAssignCommand => new Command(async () =>
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                IsBusy = true;
                var response = await new ApiData().PostData<string>(ApiEndpoints.AssignInventory, QuiltandPalletforAssign, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk)
                {
                    Toast.ShortAlert(response.Message);
                    await Navigation.PopToRootAsync();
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
        });

        public ICommand SaveAndShipCommand => new Command(async () =>
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                var response = await new ApiData().PostData<string>(ApiEndpoints.AssignInventory, QuiltandPalletforAssign, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk)
                {
                    Toast.ShortAlert(response.Message);

                    var type = new Order()
                    {
                        customerId = Customerid,
                        customerName = CustomerName,
                        orderId = Orderid,
                        orderNumber = OrderNumber,
                        shipTo = ShipToLocationDetails
                    };
                    await Navigation.PushAsync(new ShipQuiltQRCodePage(type));
                    var navigationStack = Navigation.NavigationStack;

                    // Find the HomePage and ShipQuiltQRCodePage in the navigation stack
                    Page homePage = navigationStack.FirstOrDefault(p => p is HomePage);
                    Page shipQuiltQRCodePage = navigationStack.FirstOrDefault(p => p is ShipQuiltQRCodePage);

                    // Use a while loop to iterate through the navigation stack and remove pages
                    int index = 0;
                    while (index < navigationStack.Count)
                    {
                        Page currentPage = navigationStack[index];

                        // If the current page is neither HomePage nor ShipQuiltQRCodePage, remove it
                        if (currentPage != homePage && currentPage != shipQuiltQRCodePage)
                        {
                            Navigation.RemovePage(currentPage);
                            // Do not increment index because the next page in the stack will shift down
                        }
                        else
                        {
                            // Only increment the index if the page is HomePage or ShipQuiltQRCodePage
                            index++;
                        }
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

        });
        #endregion
    }
}
