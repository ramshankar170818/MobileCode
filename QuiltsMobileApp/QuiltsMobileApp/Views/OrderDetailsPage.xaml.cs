using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OrderDetailsPage : ContentPage
    {
        public OrderDetailsPage(Order type)
        {
            InitializeComponent();
            BindingContext = new OrderDetailsViewModel(type);

        }
    }
}