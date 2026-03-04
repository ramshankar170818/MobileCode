using GlobalToast;
using QuiltsMobileApp.Interfaces;
using System;
using System.IO;

namespace QuiltsMobileApp.iOS.CustomRenderer
{
    public class MessageiOS : IMessage
    {

        public string GetPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
        }


        public void LongAlert(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Toast.MakeToast(message).Show();
        }

        public void ShortAlert(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Toast.MakeToast(message).Show();
        }



    }
}
