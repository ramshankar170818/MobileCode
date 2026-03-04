using Android.Content;
using Android.Views;
using Android.Widget;
using QuiltsMobileApp.Interfaces;

namespace QuiltsMobileApp.Droid.CustomRenderers
{
    public class MessageAndroid : IMessage
    {

        public string GetPath()
        {
            return Android.App.Application.Context.GetExternalFilesDir(Android.OS.Environment.DirectoryDownloads).AbsolutePath;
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

        public void ShortAlert(string message)
        {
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
        }

        public void LongAlert(string message)
        {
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
        }
    }
}
