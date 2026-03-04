using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.ViewModels;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProfilePage : ContentPage
    {
        private readonly ProfilePageViewModel profilePageViewModel;
        private bool _canClose = false;
        public ProfilePage()
        {
            InitializeComponent();
            BindingContext = profilePageViewModel = new ProfilePageViewModel(Navigation);
            _canClose = false;
        }
        protected override bool OnBackButtonPressed()
        {
            if (_canClose)
            {
                return base.OnBackButtonPressed();
            }
            else
            {
                profilePageViewModel.Toast.ShortAlert("Press again to exit");
                _canClose = true;
                Task.Factory.StartNew(async () =>
                {
                    await Task.Delay(5000);
                    _canClose = false;
                });
                return true;
            }
        }
        protected async override void OnAppearing()
        {
            base.OnAppearing();
            if (AppStaticData.RunMethod)
            {
                await profilePageViewModel.GetProfileDetail();
            }
        }

    }
}