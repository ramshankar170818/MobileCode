#if ANDROID
using Android;
using Android.Content.PM;
using AndroidX.Core.App;
using AndroidX.Core.Content;
#endif
using QuiltsMobileApp.Droid.Services;
using QuiltsMobileApp.Interfaces;
using System;
using System.IO;

namespace QuiltsMobileApp.Droid.Services
{
    public class SavePDF : ISavePDF
    {
        public void SavePDFFromByte(byte[] pdfByte, string filename)
        {
            #if ANDROID
            try
            {
                string root;

                if (ContextCompat.CheckSelfPermission(Platform.AppContext, Manifest.Permission.WriteExternalStorage) != Permission.Granted)
                {
                    ActivityCompat.RequestPermissions(Platform.CurrentActivity, new String[] { Manifest.Permission.WriteExternalStorage }, 1);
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
            #endif
            #if IOS

            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(path, filename);

            File.WriteAllBytes(filePath, pdfByte);   

            #endif
        }
    }
}

