using QuiltsMobileApp.Helpers;
using System.Collections.ObjectModel;

namespace QuiltsMobileApp.Models
{
    public class UserGuideResponseModel
    {
        public int id { get; set; }
        public string documentName { get; set; }
        public string documentExtension { get; set; }
        public string documentPath { get; set; }
        public string documentSize { get; set; }
        public string documentType { get; set; }
        public string originalFileName { get; set; }
        public string fileType { get; set; }

        public bool DeleteButtonIsVisible
        {
            get { return UserSecrets.User_type == "Master Admin"; }
           
        }

    }
}
