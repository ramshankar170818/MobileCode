using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddEditFAQPage : ContentPage
    {
        public AddEditFAQPage(MobileApplicationFAQ FAQ)
        {
            InitializeComponent();
            BindingContext = new AddEditFAQPageViwModel(Navigation, FAQ);
        }
    }
}