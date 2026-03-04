using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Interfaces;
using QuiltsMobileApp.Style;
using QuiltsMobileApp.Views;
using System;
using System.Web;
using Xamarin.Essentials;
using Xamarin.Forms;

[assembly: ExportFont("OpenSans-Regular.ttf", Alias = "OpenSansRegular")]
[assembly: ExportFont("OpenSans-Bold.ttf", Alias = "OpenSansBold")]
[assembly: ExportFont("OpenSans-SemiBold.ttf", Alias = "OpenSansSemiBold")]
[assembly: ExportFont("OpenSans-Medium.ttf", Alias = "OpenSansMedium")]
[assembly: ExportFont("OpenSans-Light.ttf", Alias = "OpenSansLight")]
[assembly: ExportFont("OpenSans-Italic.ttf", Alias = "OpenSansItalic")]
[assembly: ExportFont("OpenSans-SemiBoldItalic.ttf", Alias = "OpenSansSemiBoldItalic")]
namespace QuiltsMobileApp
{
    public partial class App : Application
    {
        public class MessageKeys
        {
            public const string OnStart = nameof(OnStart);
            public const string OnSleep = nameof(OnSleep);
            public const string OnResume = nameof(OnResume);
        }
        private IMessage Toast { get; set; }
        const int smallWightResolution = 768;
        const int smallHeightResolution = 1280;
        public static bool useFrontCamera { get; set; }


        public App()
        {
            InitializeComponent();
            LoadStyles();
            Toast = DependencyService.Get<IMessage>();
        }

        private void LoadStyles()
        {
            if (IsASmallDevice())
            {
                dictionary.MergedDictionaries.Add(SmallDevicesStyle.SharedInstance);
            }
            else
            {
                dictionary.MergedDictionaries.Add(GeneralDevicesStyle.SharedInstance);
            }
        }

        private bool IsASmallDevice()
        {
            var mainDisplayInfo = DeviceDisplay.MainDisplayInfo;

            // Width (in pixels)
            var width = mainDisplayInfo.Width;

            // Height (in pixels)
            var height = mainDisplayInfo.Height;
            return (width <= smallWightResolution && height <= smallHeightResolution);

        }
        protected override void OnStart()
        {
            MessagingCenter.Send(this, MessageKeys.OnStart);
            if (string.IsNullOrEmpty(ResetToken) || string.IsNullOrEmpty(UserEmail))
            {
                MainPage = new NavigationPage(new SplashPage());
            }
        }
        protected override void OnSleep()
        {
            MessagingCenter.Send(this, MessageKeys.OnSleep);
        }

        protected override void OnResume()
        {
            MessagingCenter.Send(this, MessageKeys.OnResume);
        }

        private string ResetToken { get; set; }
        private string UserEmail { get; set; }
        protected override void OnAppLinkRequestReceived(Uri uri)
        {
            base.OnAppLinkRequestReceived(uri);
            if (uri.Host.EndsWith("quilt-tracker.com", StringComparison.OrdinalIgnoreCase))
            {
                string decodedUrl = HttpUtility.UrlDecode(uri.AbsoluteUri);
                var substrings = decodedUrl.Split(new string[] { "=", "&" }, StringSplitOptions.None);
                var token = substrings[1];
                var email = substrings[3];
                if (uri.Segments != null && uri.Segments.Length == 3)
                {
                    string action = uri.Segments[2];
                    if (action != null && action == "reset-password")
                    {
                        ResetToken = token;
                        UserEmail = email;
                        MainPage = new NavigationPage(new SetNewPasswordPage(ResetToken, UserEmail));
                    }
                    else
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        MainPage = new NavigationPage(new OnBoardingPage());
                    }
                }
                else
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    MainPage = new NavigationPage(new OnBoardingPage());
                }

            }
        }
    }

}

