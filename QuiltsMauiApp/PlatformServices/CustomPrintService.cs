
#if ANDROID
using Android.Content;
using Android.Print;
#endif

#if IOS
using Foundation;
using UIKit;
#endif

using QuiltsMobileApp.Interfaces;

namespace QuiltsMobileApp.Droid.Services
{
    public class CustomPrintService : IPrintService
    {
        public CustomPrintService()
        {
        }


        public bool PrintPdfFile(Stream file)
        {
#if ANDROID
            try
            {
                if (file.CanSeek)
                    //Reset the position of PDF document stream to be printed
                    file.Position = 0;
                var appDirectory = FileSystem.AppDataDirectory;
                string createdFilePath = System.IO.Path.Combine((appDirectory), "PrintSampleFile");
                using (var dest = System.IO.File.OpenWrite(createdFilePath))
                    file.CopyTo(dest);
                string filePath = createdFilePath;
                var activity = Platform.CurrentActivity;
                PrintManager printManager = (PrintManager)activity.GetSystemService(Context.PrintService);
                PrintDocumentAdapter pda = new CustomPrintDocumentAdapter(filePath);
                //Print with null PrintAttributes
                printManager.Print("PrintSampleFile Job", pda, null);
            }
            catch (Exception e)
            {
                /*Ignore*/
            }

            return true;
#endif
#if IOS

            var printInfo = UIPrintInfo.PrintInfo;
            printInfo.OutputType = UIPrintInfoOutputType.General;
            printInfo.JobName = "Print PDF";

            //Get the path of the MyDocuments folder
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //Get the path of the Library folder within the MyDocuments folder
            var library = Path.Combine(documents, "..", "Library");
            //Create a new file with the input file name in the Library folder
            var filepath = Path.Combine(library, "PrintSampleFile");

            //Write the contents of the input file to the newly created file
            using (MemoryStream tempStream = new MemoryStream())
            {
                file.Position = 0;
                file.CopyTo(tempStream);
                File.WriteAllBytes(filepath, tempStream.ToArray());
            }

            var printer = UIPrintInteractionController.SharedPrintController;
            printInfo.OutputType = UIPrintInfoOutputType.General;

            printer.PrintingItem = NSUrl.FromFilename(filepath);
            printer.PrintInfo = printInfo;


            printer.ShowsPageRange = true;

            printer.Present(true, (handler, completed, err) =>
            {
                if (!completed && err != null)
                {
                    Console.WriteLine("error");
                }
            });
            file.Dispose();
            return true;

            #endif
        }
    }
}