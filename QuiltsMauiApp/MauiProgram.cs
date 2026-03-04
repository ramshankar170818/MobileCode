using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Compatibility.Hosting;
#if ANDROID
using QuiltsMauiApp.Platforms.Android.CustomRenders;
using QuiltsMobileApp.Droid.CustomRenderers;
#endif
#if IOS
using QuiltsMobileApp.iOS.CustomRenderer;
#endif
using QuiltsMauiApp.PlatformServices;
using QuiltsMobileApp;
using QuiltsMobileApp.Controls;
using QuiltsMobileApp.Interfaces;
using RGPopup.Maui.Extensions;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Scandit.DataCapture.Core.UI.Maui;
using QuiltsMobileApp.Droid.Services;

namespace QuiltsMauiApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.
                UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCompatibility()
                .UseSkiaSharp()
                .UseMauiRGPopup()
                .ConfigureMauiHandlers((handlers) =>
                {
                    handlers.AddHandler(typeof(DataCaptureView), typeof(DataCaptureViewHandler));

#if ANDROID
                    handlers.AddHandler(typeof(CustomFrame), typeof(CustomFrameRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomEntry), typeof(CustomEntryRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomEditor), typeof(CustomEditorRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomPicker), typeof(CustomPickerRenderer));
#endif

#if IOS
                    handlers.AddHandler(typeof(CustomFrame), typeof(CustomFrameRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomEntry), typeof(CustomEntryRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomEditor), typeof(CustomEditorRenderer));
                    handlers.AddCompatibilityRenderer(typeof(CustomPicker), typeof(CustomPickerRenderer));
#endif

                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Bold.ttf", "OpenSansBold");
                    fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
                    fonts.AddFont("OpenSans-Medium.ttf", "OpenSansMedium");
                    fonts.AddFont("OpenSans-Light.ttf", "OpenSansLight");
                    fonts.AddFont("OpenSans-Italic.ttf", "OpenSansItalic");
                    fonts.AddFont("OpenSans-SemiBoldItalic.ttf", "OpenSansSemiBoldItalic");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            RegisterDependencyServices();
            return builder.Build();
        }

        private static void RegisterDependencyServices()
        {
            DependencyService.Register<ILatestVersionService, CustomLatestVersionService>();
            DependencyService.Register<IMessage, MessageAndroid>();
            DependencyService.Register<IDeviceOrientation, DeviceOrientation>();
            DependencyService.Register<IPrintService, CustomPrintService>();
            DependencyService.Register<ISavePDF, SavePDF>();
        }
    }

}
