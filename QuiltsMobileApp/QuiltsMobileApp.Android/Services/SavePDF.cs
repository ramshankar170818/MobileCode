using Android;
using Android.Content.PM;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using QuiltsMobileApp.Droid.Services;
using QuiltsMobileApp.Interfaces;
using System;
using System.IO;
using Xamarin.Forms;

[assembly: Xamarin.Forms.Dependency(typeof(SavePDF))]
namespace QuiltsMobileApp.Droid.Services
{
    public class SavePDF : ISavePDF
    {
        public void SavePDFFromByte(byte[] pdfByte, string filename)
        {
            try
            {
                string root;

                if (ContextCompat.CheckSelfPermission(Forms.Context, Manifest.Permission.WriteExternalStorage) != Permission.Granted)
                {
                    ActivityCompat.RequestPermissions((Android.App.Activity)Forms.Context, new String[] { Manifest.Permission.WriteExternalStorage }, 1);
                }

                root = Path.Combine(Android.OS.Environment.ExternalStorageDirectory.AbsolutePath, Android.OS.Environment.DirectoryDownloads);


                var fullNamePath = Path.Combine(root, filename);

                if (System.IO.File.Exists(fullNamePath))
                {
                    System.IO.File.Delete(fullNamePath);
                }

                System.IO.File.WriteAllBytes(fullNamePath, pdfByte);
            }
            catch (Exception ex)
            {

            }
        }
    }
}