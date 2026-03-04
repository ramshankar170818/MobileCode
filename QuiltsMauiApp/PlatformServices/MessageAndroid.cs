#if ANDROID
using Android.Content;
using Android.Views;
using Android.Widget;
using Toast = Android.Widget.Toast;

#endif
#if IOS

#endif
using QuiltsMobileApp.Interfaces;
using CommunityToolkit.Maui.Alerts;


namespace QuiltsMauiApp.PlatformServices
{
    public class MessageAndroid : IMessage
    {

        public string GetPath()
        {
#if ANDROID
            return Android.App.Application.Context.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads).AbsolutePath;
#endif
#if IOS
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
#endif
        }

        /*public void LongAlert(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Toast.MakeText(Android.App.Application.Context, message, ToastLength.Long).Show();
        }

        public void ShortAlert(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Toast.MakeText(Android.App.Application.Context, message, ToastLength.Short).Show();
        }*/

        public async void ShortAlert(string message)
        {
#if ANDROID
            if (string.IsNullOrWhiteSpace(message))
                return;

            var context = Android.App.Application.Context;
            var inflater = context.GetSystemService(Context.LayoutInflaterService) as LayoutInflater;
            var view = inflater.Inflate(Resource.Layout.custom_toast, null);

            var textView = view.FindViewById<TextView>(Resource.Id.text);
            textView.Text = message;

            var toast = new Android.Widget.Toast(context);
            toast.SetGravity(GravityFlags.Bottom, 0, 200);
            toast.Duration = ToastLength.Short;
            toast.View = view;
            toast.Show();
#endif

#if IOS
if (string.IsNullOrWhiteSpace(message))
                return;

 CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            // ToastDuration duration = ToastDuration.Short;
            var toast = Toast.Make(message);
            await toast.Show(cancellationTokenSource.Token);
#endif
        }

        public async void LongAlert(string message)
        {
#if ANDROID
            if (string.IsNullOrWhiteSpace(message))
                return;

            var context = Android.App.Application.Context;
            var inflater = context.GetSystemService(Context.LayoutInflaterService) as LayoutInflater;
            var view = inflater.Inflate(Resource.Layout.custom_toast, null);

            var textView = view.FindViewById<TextView>(Resource.Id.text);
            textView.Text = message;

            var toast = new Toast(context);
            toast.SetGravity(GravityFlags.Bottom, 0, 200);
            toast.Duration = ToastLength.Long;
            toast.View = view;
            toast.Show();
#endif

#if IOS
            if (string.IsNullOrWhiteSpace(message))
                return;

 CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            // ToastDuration duration = ToastDuration.Long;
            var toast = Toast.Make(message);
            await toast.Show(cancellationTokenSource.Token);
#endif
        }
    }
}
