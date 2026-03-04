using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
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
    internal class OrderDetailsViewModel : ObservableObjects
    {
        public OrderDetailsViewModel(Order type)
        {
            ShippingDatils = type;
            if (ShippingDatils != null)
            {
                _ = CreateCollection(type.orderNumber);
            }
        }

        #region Command


        #region Methods
        private async Task CreateCollection(string orderNumber)
        {
            try
            {
                IsBusy = true;
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.ShortAlert(Constants.NoInternetAccess);
                    return;
                }
                var url = $"/api/Quilts/GetPalletandQuiltdetailsByOrderNumber?orderNumber={orderNumber}&showAll=true";
                var response = await new ApiData().GetDataNew<PalletQuiltDataResponseModel>(url, true);
                if (response == null)
                {
                    Toast.ShortAlert("things went wrong!");
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    var listdata = response.Data;
                    for (int i = 0; i < listdata.Count; i++)
                    {
                        if (listdata[i].quilts == null)
                        {
                            listdata[i].PlusIconVisibleOrNot = false;
                        }
                        else
                        {
                            listdata[i].PlusIconVisibleOrNot = true;
                        }
                        QSlist.Add(listdata[i]);

                    }
                    GetShipQuiltsCollection = QSlist;
                }
                else if (response.Data == null || response.Data.Count == 0)
                {
                    Toast.ShortAlert(response.Message);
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

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await App.Current.MainPage.Navigation.PopAsync();
        });
        #endregion

        #region Properties

        private readonly ObservableCollection<PalletQuiltDataResponseModel> QSlist = new ObservableCollection<PalletQuiltDataResponseModel>();
        private Order _shippingDetails;
        public Order ShippingDatils
        {
            get { return _shippingDetails; }
            set { _shippingDetails = value; OnPropertyChanged(); }
        }

        private ObservableCollection<PalletQuiltDataResponseModel> _getShipQuiltsCollection;
        public ObservableCollection<PalletQuiltDataResponseModel> GetShipQuiltsCollection
        {
            get { return _getShipQuiltsCollection; }
            set { _getShipQuiltsCollection = value; OnPropertyChanged(); }
        }
        #endregion
    }
}
