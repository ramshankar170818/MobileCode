using Microsoft.Maui.Controls.Compatibility;
using RGPopup.Maui.Pages;

namespace QuiltsMobileApp.Views.CustomViews
{
    public partial class ScanQRCodePopupPage : PopupPage
    {
        private bool _useFrontCamera;
        public ScanQRCodePopupPage(bool useFrontCamera = false)
        {
            InitializeComponent();
            SetScanner(useFrontCamera);
        }

        private void SetScanner(bool useFrontCamera)
        {
            //_useFrontCamera = useFrontCamera;
            //_scanView.Options = new MobileBarcodeScanningOptions()
            //{
            //    AutoRotate = false,
            //    DelayBetweenContinuousScans = 1500,
            //    TryHarder = false,
            //    TryInverted = true,
            //    UseFrontCameraIfAvailable = useFrontCamera,
            //    UseNativeScanning = true,
            //    DelayBetweenAnalyzingFrames = 5,
            //    PossibleFormats = new List<ZXing.BarcodeFormat>()
            //    {
            //        ZXing.BarcodeFormat.QR_CODE
            //    }
            //};
            //Device.BeginInvokeOnMainThread(() =>
            //{
            //    Animation animation = new Animation(v => line.TranslationY = v, 0, 500);
            //    animation.Commit(this, "SimpleAnimation", 16, 1800, Easing.Linear, (v, c) => line.TranslationY = 500, () => true);
            //});
        }

        public EventHandler<string> Action { get; set; }
        private int InvalidCount { get; set; } = 0;

        //private void ScanView_OnScanResult(ZXing.Result result)
        //{
        //    //try
        //    //{
        //    //    Device.BeginInvokeOnMainThread(async () =>
        //    //    {
        //    //        if (result != null && System.Text.RegularExpressions.Regex.IsMatch(result.Text, @"^[a-zA-Z0-9]*$"))
        //    //        {
        //    //            Action?.Invoke(this, result.Text);
        //    //            await PopupNavigation.Instance.PopAsync();
        //    //        }
        //    //        else
        //    //        {
        //    //            InvalidCount++;
        //    //            Action?.Invoke(this, string.Empty);
        //    //            if (InvalidCount < 3)
        //    //            {
        //    //                await DisplayAlert("Invalid QR Code", "We do not recognize this code. Please try another one.", "OK");
        //    //            }
        //    //            else
        //    //            {
        //    //                await PopupNavigation.Instance.PopAsync();
        //    //            }
        //    //        }
        //    //    });
        //    }
        //    catch (Exception)
        //    {
        //        /*Ignore*/
        //    }
        //}

        protected override void OnDisappearing()
        {
            //base.OnDisappearing();
            //if (_scanView != null)
            //{
            //    _scanView.IsScanning = false;
            //    _scanView.IsAnalyzing = false;
            //    _scanView.IsTorchOn = false;
            //}
        }

        void FlashTurnOffOrOn_Clicked(object sender, EventArgs e)
        {
            //if (_flashTurnOffOrOn.BackgroundColor == Color.FromArgb("#8f8584"))
            //{
            //    _scanView.IsTorchOn = true;
            //    _flashTurnOffOrOn.BackgroundColor = Color.FromArgb("#3D7CCA");
            //}
            //else
            //{
            //    _scanView.IsTorchOn = false;
            //    _flashTurnOffOrOn.BackgroundColor = Color.FromArgb("#8f8584");
            //}
        }

        async void ImageButton_Clicked(object sender, EventArgs e)
        {
           // await PopupNavigation.Instance.PopAsync();
        }

        private void FlipCamera_Clicked(object sender, EventArgs e)
        {
            //_useFrontCamera = !_useFrontCamera;
            //scanningVisible.Children.Remove(_scanView);
            //scanningVisible.Children.Remove(line);
            //scanningVisible.Children.Remove(buttonStackLayout);
            //_scanView = new ZXingScannerView
            //{
            //    HorizontalOptions = LayoutOptions.FillAndExpand,
            //    VerticalOptions = LayoutOptions.Fill,
            //    IsScanning = true,
            //    IsAnalyzing = true,
            //    IsTorchOn = false,
            //    BackgroundColor = Colors.Transparent
            //};

            //_scanView.OnScanResult += ScanView_OnScanResult;
            //_scanView.Options = new MobileBarcodeScanningOptions()
            //{
            //    AutoRotate = false,
            //    DelayBetweenContinuousScans = 1500,
            //    TryHarder = false,
            //    TryInverted = true,
            //    UseFrontCameraIfAvailable = _useFrontCamera,
            //    UseNativeScanning = true,
            //    DelayBetweenAnalyzingFrames = 5,
            //    PossibleFormats = new List<ZXing.BarcodeFormat>()
            //    {
            //        ZXing.BarcodeFormat.QR_CODE
            //    }
            //};
            //scanningVisible.Children.Add(_scanView, 0, 0);

            //line = new Image
            //{
            //    VerticalOptions = LayoutOptions.Start,
            //    Source = "animate_line"
            //};

            //scanningVisible.Children.Add(line, 0, 0);
            //Device.BeginInvokeOnMainThread(() =>
            //{
            //    Animation animation = new Animation(v => line.TranslationY = v, 0, 500);
            //    animation.Commit(this, "SimpleAnimation", 16, 1800, Easing.Linear, (v, c) => line.TranslationY = 500, () => true);
            //});

            //InitializeButtons();
        }

        private void InitializeButtons()
        {
            //buttonStackLayout = new StackLayout
            //{
            //    HorizontalOptions = LayoutOptions.EndAndExpand,
            //    VerticalOptions = LayoutOptions.Start,
            //    Spacing = 10,
            //    Margin = new Thickness(10, 0, 10, 0),
            //    Orientation = StackOrientation.Horizontal
            //};

            //ImageButton flipCameraButton = CreateButton("SwitchIcon", "flipCamera", FlipCamera_Clicked);
            //ImageButton flashlightButton = CreateButton("flashlight", "_flashTurnOffOrOn", FlashTurnOffOrOn_Clicked);
            //ImageButton clearButton = CreateButton("ClearIcon", "clearButton", ImageButton_Clicked);

            //buttonStackLayout.Children.Add(flipCameraButton);
            //buttonStackLayout.Children.Add(flashlightButton);
            //buttonStackLayout.Children.Add(clearButton);

            //scanningVisible.Children.Add(buttonStackLayout, 0, 0); // Assume you want to add it to row 0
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


    }
}
