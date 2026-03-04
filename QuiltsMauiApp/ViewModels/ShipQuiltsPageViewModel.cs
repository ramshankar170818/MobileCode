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
    public class ShipQuiltsPageViewModel : ObservableObjects
    {

        #region Constructor
        public ShipQuiltsPageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            _ = AddQuiltShipsCollection();
        }

        #endregion

        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand OrderTapCommand => new Command(async (obj) =>
        {
            if (!(obj is Order type))
                return;
            await App.Current.MainPage.Navigation.PushAsync(new OrderDetailsPage(type));
        });

        public ICommand OtherShipmentCommand => new Command(async () =>
        {
            await Navigation.PushAsync(new ShipQuiltQRCodePage());
        });

        public ICommand GoToShipQuiltQRCodePageCommand => new Command(async (obj) =>
        {
            if (!(obj is Order type))
                return;

            await Navigation.PushAsync(new ShipQuiltQRCodePage(type));

        });

        public ICommand LoadMoreShipDetailsCommand => new Command(async () =>
        {
            if (pageLoad)
            {
                pageLoad = false;
                return;
            }

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            await Task.Delay(1000);
            var response = await new ApiData().GetData<ShipQuiltsPageModel>($"/api/inventory/GetCustomerQuiltDistribution?PageNumber={pageNumber}&PageSize={pageSize}", true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                IsBusy = false;
                return;
            }

            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                if (response.Data.orders != null && response.Data.orders.Count > 0)
                {
                    foreach (var record in response.Data.orders)
                    {
                        ShipQuilts.Add(record);
                    }
                    pageNumber += 1;
                }
            }
            else
            {
                Toast.ShortAlert(response.Message);
            }
            IsBusy = false;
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
                ShipQuilts = new ObservableCollection<Order>();
                pageNumber = 1;
                pageSize = 25;
                var response = await new ApiData().GetData<ShipQuiltsPageModel>($"/api/inventory/GetCustomerQuiltDistribution?PageNumber={pageNumber}&PageSize={pageSize}", true);
                if (response?.StatusCode == Constants.HttpStatusCodeOk)
                {
                    ShipQuilts = response.Data.orders;
                }
                else
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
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

        #region Methods
        private async Task AddQuiltShipsCollection()
        {
            try
            {
                IsBusy = true;
                ShipQuilts = new ObservableCollection<Order>();
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }

                var response = await new ApiData().GetData<ShipQuiltsPageModel>($"/api/inventory/GetCustomerQuiltDistribution?PageNumber={pageNumber}&PageSize={pageSize}", true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null && response.Data.orders?.Count > 0)
                {
                    ShipQuilts = response.Data.orders;
                    pageNumber += 1;
                }
                else
                {
                    Toast.ShortAlert(response.Message);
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
        #endregion

        #region Properties

        private int pageNumber = 1;
        private int pageSize = 25;
        private bool pageLoad = true;

        private ObservableCollection<Order> _shipQuilts;
        public ObservableCollection<Order> ShipQuilts
        {
            get { return _shipQuilts; }
            set { _shipQuilts = value; OnPropertyChanged(); }
        }

        public INavigation Navigation { get; set; }

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get { return _isRefreshing; }
            set { _isRefreshing = value; OnPropertyChanged(); }
        }


        #endregion
    }
}
