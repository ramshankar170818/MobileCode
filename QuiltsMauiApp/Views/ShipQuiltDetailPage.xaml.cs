using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;

namespace QuiltsMobileApp.Views
{
    public partial class ShipQuiltDetailPage : ContentPage
    {
        private readonly ShipQuiltDetailPageViewModel pageViewModel;

        public ShipQuiltDetailPage(List<string> shipQPlist, Order shippingDatils = null)
        {
            InitializeComponent();
            BindingContext = pageViewModel = new ShipQuiltDetailPageViewModel(Navigation, shipQPlist, shippingDatils);
        }

        private void OtherCarrier_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(otherCarrier.Text))
            {
                pageViewModel.ShipEnableValidation();
            }
            else
            {
                pageViewModel.IsShipmentEnable = false;
            }
        }

        private async void DatePicker_Unfocused(object sender, FocusEventArgs e)
        {
            await Device.InvokeOnMainThreadAsync(() =>
            {
                EntryDatePicker.Text = datePicker.Date.ToString("MM/dd/yyyy");
                pageViewModel.selectedDate = datePicker.Date;
            });
        }

        private void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
#if ANDROID
            var handler = datePicker.Handler as IDatePickerHandler;
            handler.PlatformView.PerformClick();
#endif

#if IOS
        var iosHandler = datePicker.Handler as IDatePickerHandler;
        iosHandler.PlatformView.ResignFirstResponder();
#endif
        }

        private void SearchConsignedCustomer_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                SearchBar searchBar = (SearchBar)sender;
                string srchitem = searchBar.Text;
                if (!string.IsNullOrEmpty(srchitem))
                {
                    var res = pageViewModel.ConsignedCustomerList.Where(x => x.customerName.ToLower().Contains(srchitem.ToLower()));
                    pageViewModel.ConsignedCustomerList = new ObservableCollection<ConsignedCustomerModel>(res);
                }
                else
                {
                    pageViewModel.ConsignedCustomerList = pageViewModel.consignedCustomerList;
                }
            }
            catch (Exception)
            {
                /*ignore*/
            }
        }

        private void SearchLocation_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                SearchBar searchBar = (SearchBar)sender;
                string srchitem = searchBar.Text;
                if (!string.IsNullOrEmpty(srchitem))
                {
                    var res = pageViewModel.LocatonCollection.Where(x => x.name.ToLower().Contains(srchitem.ToLower()));
                    pageViewModel.LocatonCollection = new ObservableCollection<ShipQuiltLocationPageModel>(res);
                }
                else
                {
                    pageViewModel.LocatonCollection = pageViewModel.locationList;
                }
            }
            catch (Exception)
            {
                /*ignore*/
            }
        }

        private void SearchCarrier_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                SearchBar searchBar = (SearchBar)sender;
                string srchitem = searchBar.Text;
                if (!string.IsNullOrEmpty(srchitem))
                {
                    var res = pageViewModel.CarrierCollection.Where(x => x.name.ToLower().Contains(srchitem.ToLower()));
                    pageViewModel.CarrierCollection = new ObservableCollection<ShipQuiltCarrierPageModel>(res);
                }
                else
                {
                    pageViewModel.CarrierCollection = pageViewModel.carrierList;
                }
            }
            catch (Exception)
            {
                /*ignore*/
            }
        }

        private void datePicker_DateSelected(object sender, DateChangedEventArgs e)
        {
            EntryDatePicker.Text = datePicker.Date.ToString("MM/dd/yyyy");
            pageViewModel.selectedDate = datePicker.Date;
        }
    }
}
