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
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                palletPageVM.Toast.LongAlert("No internet access!");
                return;
            }

            if (!palletPageVM.IsSearchPerform)
                return;

            if (palletPageVM.SearchOrResetSorce != "searchicon")
            {
                palletPageVM.SearchOrResetSorce = "searchicon";
                palletPageVM.PalletSerialNumber = string.Empty;
                palletPageVM.IsSearchPerform = false;
                await palletPageVM.PalletsItemCollection(1, palletPageVM.pageSize * palletPageVM.pageNumber);
                return;
            }
            if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User" || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User")
            {
                IsBusy = true;
                string textTrimmed = string.Concat(palletPageVM.PalletSerialNumber.Where(c => !char.IsWhiteSpace(c)));
                var url = "/api/Pallets?SearchBy=" + textTrimmed;
                var response = await new ApiData().GetData<PalletPageModel>(url, true);
                if (response == null)
                {
                    palletPageVM.Toast.ShortAlert(Constants.SomethingWentWrong);
                    IsBusy = false;
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    palletPageVM.PalletCollection = response.Data.pallets;
                    palletPageVM.SearchOrResetSorce = "ClearIcon";
                }
                else
                {
                    palletPageVM.Toast.LongAlert(response.Message);
                }

                IsBusy = false;
            }
            else
            {
                IsBusy = true;
                string textTrimmed = string.Concat(palletPageVM.PalletSerialNumber.Where(c => !char.IsWhiteSpace(c)));
                var url = "/api/Pallets/GetPalletsForCompany?PalletNumber=" + textTrimmed;
                var response = await new ApiData().GetData<CAorLuPalletPageModel>(url, true);
                if (response == null)
                {
                    palletPageVM.Toast.ShortAlert(Constants.SomethingWentWrong);
                    IsBusy = false;
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    palletPageVM.CAorLuPalletCollection = response.Data.palletList.pallets;
                    palletPageVM.SearchOrResetSorce = "ClearIcon";
                }
                else
                {
                    palletPageVM.Toast.LongAlert(response.Message);
                }
                IsBusy = false;
            }

        }

        private void Search_Unfocused(object sender, FocusEventArgs e)
        {
            string srchitem = Search.Text;
            if (!string.IsNullOrEmpty(srchitem))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(srchitem, @"^[a-zA-Z0-9\s,]*$"))
                {
                    LblSerialError.Text = "Please Input Correct Serial Number";
                    LblSerialError.IsVisible = true;
                    palletPageVM.IsSearchPerform = false;
                }
                else
                {
                    palletPageVM.IsSearchPerform = true;
                    LblSerialError.Text = string.Empty;
                    LblSerialError.IsVisible = false;
                }
            }
            else
            {
                palletPageVM.IsSearchPerform = false;
                LblSerialError.IsVisible = false;
            }

        }

        private void Search_Focused(object sender, FocusEventArgs e)
        {
            palletPageVM.IsSearchPerform = false;
            LblSerialError.IsVisible = false;
        }
    }
}