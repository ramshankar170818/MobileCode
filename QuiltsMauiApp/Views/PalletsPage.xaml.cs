using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;
using System.Collections.ObjectModel;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PalletsPage : ContentPage
    {
        private readonly PalletPageViewModel palletPageVM;
        private bool _canClose = false;
        public PalletsPage()
        {
            InitializeComponent();
            BindingContext = palletPageVM = new PalletPageViewModel(Navigation);
            _canClose = false;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            if (AppStaticData.IsPallet)
            {
                await palletPageVM.PalletsItemCollection(1, palletPageVM.pageSize * palletPageVM.pageNumber);
                AppStaticData.IsPallet = false;
            }
        }
        protected override bool OnBackButtonPressed()
        {
            if (_canClose)
            {
                return base.OnBackButtonPressed();
            }
            else
            {
                palletPageVM.Toast.ShortAlert("Press again to exit");
                _canClose = true;
                Task.Factory.StartNew(async () =>
                {
                    await Task.Delay(5000);
                    _canClose = false;
                });
                return true;
            }
        }



        private async void SearchClickedCommand(object sender, System.EventArgs e)
        {

            SearchItem();
        }


        public async void SearchItem()
        {
            try
            {
                if (palletPageVM.SearchOrResetSorce != "searchicon")
                {
                    palletPageVM.SearchOrResetSorce = "searchicon";
                    SearchButton.Source = "searchicon";
                    LblSerialError.Text = string.Empty;
                    LblSerialError.IsVisible = false;

                    palletPageVM.PalletSerialNumber = string.Empty;

                    await palletPageVM.PalletsItemCollection(1, 20);
                    return;
                }
                else
                {
                    string srchitem = palletPageVM.PalletSerialNumber?.Trim();
                    if (!System.Text.RegularExpressions.Regex.IsMatch(srchitem, @"^[a-zA-Z0-9\s,]*$"))
                    {
                        LblSerialError.Text = "Please Input Correct Serial Number";
                        LblSerialError.IsVisible = true;
                        palletPageVM.SearchOrResetSorce = "clear_icon";
                        SearchButton.Source = SearchButton.Source = "clear_icon";
                        return;
                    }
                    else
                    {
                        LblSerialError.Text = string.Empty;
                        LblSerialError.IsVisible = false;
                        palletPageVM.SearchOrResetSorce = "searchicon";
                        SearchButton.Source = "searchicon";
                    }

                    await palletPageVM.PalletsItemCollection(1, 20);
                    //palletPageVM.PalletCollection = new ObservableCollection<PalletDetailListModel>(palletPageVM.AllPallets.Where(p => p.serialNumber.ToLower().Contains(srchitem.ToLower())).ToList());
                    palletPageVM.SearchOrResetSorce = "clear_icon";
                    SearchButton.Source = "clear_icon";

                }
            }
            catch (System.Exception ex)
            {
                palletPageVM.Toast.ShortAlert("Error: " + ex.Message);
            }
        }


        private void Search_Unfocused(object sender, FocusEventArgs e)
        {
            string srchitem = palletPageVM.PalletSerialNumber?.Trim();

            if (!string.IsNullOrEmpty(srchitem))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(srchitem, @"^[a-zA-Z0-9\s,]*$"))
                {
                    LblSerialError.Text = "Please Input Correct Serial Number";
                    LblSerialError.IsVisible = true;
                    palletPageVM.SearchOrResetSorce = "clear_icon";
                    SearchButton.Source = SearchButton.Source = "clear_icon";
                    return;
                }
                else
                {
                    LblSerialError.Text = string.Empty;
                    LblSerialError.IsVisible = false;
                    palletPageVM.SearchOrResetSorce = "searchicon";
                    SearchButton.Source = "searchicon";
                }
            }
            else
            {
                LblSerialError.IsVisible = false;
                return;
            }
        }

        private void Search_Focused(object sender, FocusEventArgs e)
        {
            // palletPageVM.IsSearchPerform = false;
            // LblSerialError.IsVisible = false;
        }
    }
}