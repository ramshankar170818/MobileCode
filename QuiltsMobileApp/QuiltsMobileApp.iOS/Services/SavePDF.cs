using Foundation;
using QuiltsMobileApp.Interfaces;
using QuiltsMobileApp.iOS.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UIKit;
using Xamarin.Forms;

[assembly: Dependency(typeof(SavePDF))]
namespace QuiltsMobileApp.iOS.Services
{
    public class SavePDF : ISavePDF
    {
        public void SavePDFFromByte(byte[] pdfByte, string fileName)
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(path, fileName);

            File.WriteAllBytes(filePath, pdfByte);
        }
    }
}