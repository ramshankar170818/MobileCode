using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;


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

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {

            var main_stack = (sender as Grid).Parent as VerticalStackLayout;
            var stack = main_stack.Children[1] as VerticalStackLayout;
            var data = e.Parameter as PalletQuiltDataResponseModel;
            if (data.quilts?.Count != 0)
            {
                stack.IsVisible = !stack.IsVisible;
                var img = (sender as Grid).Children[1] as Image;
                img.Source = stack.IsVisible ? "minus.png" : "plus.png";
            }
            else
                return;
        }
    }
}