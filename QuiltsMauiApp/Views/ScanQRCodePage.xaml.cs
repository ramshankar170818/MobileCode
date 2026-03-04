using QuiltsMobileApp.ViewModels;
using Scandit.DataCapture.Core.Source;
using Scandit.DataCapture.Core.UI;
using Scandit.DataCapture.Barcode.UI.Overlay;
using StackLayout = Microsoft.Maui.Controls.StackLayout;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ScanQRCodePage : ContentPage
    {
        public readonly ScanQRCodePageViewModel viewModel;
        public ScanQRCodePage()
        {
            InitializeComponent();
            BindingContext = viewModel = new ScanQRCodePageViewModel(Navigation);

        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            _ = this.viewModel.OnResumeAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.viewModel.OnSleep();
        }

        private async void flipCamera_Clicked(object sender, System.EventArgs e)
        {
            App.useFrontCamera = !App.useFrontCamera;
            mainGrid.Children.Remove(scanView);
            mainGrid.Children.Remove(buttonStackLayout);

            CameraPosition cameraPosition = App.useFrontCamera ? CameraPosition.UserFacing : CameraPosition.WorldFacing;
            await viewModel.FlipCamera(cameraPosition);

            //scanView = new DataCaptureView
            //{
            //    DataCaptureContext = viewModel.DataCaptureContext,
            //};
            ////var barcodeOverlay = new BarcodeCaptureOverlay
            ////{
            ////    BarcodeCapture = viewModel.BarcodeCapture,
            ////    Viewfinder = viewModel.Viewfinder,
            ////    Style = BarcodeCaptureOverlayStyle.Frame
            ////};
            //var barCodeOverlay = BarcodeCaptureOverlay.Create(viewModel.BarcodeCapture, null, BarcodeCaptureOverlayStyle.Frame);
            //scanView.Children.Add(barcodeOverlay);
            mainGrid.Children.Add(scanView);
            InitializeButtons();

        }

        private void InitializeButtons()
        {
            buttonStackLayout = new StackLayout
            {
                HorizontalOptions = LayoutOptions.EndAndExpand,
                VerticalOptions = LayoutOptions.Start,
                Spacing = 10,
                Margin = new Thickness(10),
                Orientation = StackOrientation.Horizontal
            };

            ImageButton flipCameraButton = CreateButton("switch_icon", "flipCamera", flipCamera_Clicked);
            ImageButton flashlightButton = CreateButton("flashlight", "_flashTurnOffOrOn", _flashTurnOffOrOn_Clicked);
            ImageButton clearButton = CreateButton("clear_icon.png", "clearButton", CloseScanner_Clicked);

            buttonStackLayout.Children.Add(flipCameraButton);
            buttonStackLayout.Children.Add(flashlightButton);
            buttonStackLayout.Children.Add(clearButton);

            mainGrid.Children.Add(buttonStackLayout); // Assume you want to add it to row 0
        }
        private ImageButton CreateButton(string source, string name, EventHandler clickHandler)
        {
            ImageButton button = new ImageButton
            {
                Source = source,
                Aspect = Aspect.AspectFit,
                HeightRequest = 36,
                WidthRequest = 36,
                CornerRadius = 18,
                Padding = new Thickness(7),
                HorizontalOptions = LayoutOptions.CenterAndExpand,
                VerticalOptions = LayoutOptions.CenterAndExpand,
                BackgroundColor = Color.FromArgb("#8f8584"),
                AutomationId = name // AutomationId can be set for testing purposes if needed
            };

            if (clickHandler != null)
            {
                button.Clicked += clickHandler;
            }

            return button;
        }
        private void _flashTurnOffOrOn_Clicked(object sender, System.EventArgs e)
        {
            if (_flashTurnOffOrOn.BackgroundColor == Color.FromArgb("#8f8584"))
            {
                _flashTurnOffOrOn.BackgroundColor = Color.FromArgb("#3D7CCA");
                viewModel.Camera.DesiredTorchState = TorchState.On;
            }
            else
            {
                _flashTurnOffOrOn.BackgroundColor = Color.FromArgb("#8f8584");
                viewModel.Camera.DesiredTorchState = TorchState.Off;
            }
        }

        private async void CloseScanner_Clicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}