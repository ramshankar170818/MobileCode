using QuiltsMobileApp.ViewModels;
using System.Collections.Generic;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ShipQuiltsPage : ContentPage
    {
        public ShipQuiltsPage()
        {
            InitializeComponent();
            BindingContext = new ShipQuiltsPageViewModel(Navigation);
        }

        private void ShipQuilCollection_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {
            var scrollCurrentVerticalPosition = e.FirstVisibleItemIndex;
            if (scrollCurrentVerticalPosition > 3)
                imgButton.IsVisible = true;
        }

        private void ImgButton_Clicked(object sender, System.EventArgs e)
        {
            ShipQuilCollection.ScrollTo(0, -1, ScrollToPosition.Start, false);
            imgButton.IsVisible = false;
        }
    }
}