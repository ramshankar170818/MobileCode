using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PalletDetailsPage : ContentPage
    {
        private readonly PalletDetailsPageViewModel pageViewModel;
        public PalletDetailsPage(int Id)
        {
            PalletId = Id;
            InitializeComponent();
            var palletDetailsPageViewModel = new PalletDetailsPageViewModel(Navigation, Id);
            BindingContext = palletDetailsPageViewModel;
            pageViewModel = palletDetailsPageViewModel;

        }
        public int PalletId { get; set; }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (AppStaticData.IsPallet)
            {
                await pageViewModel.GetEditPalletDetails(PalletId);
            }
        }
    }
}