using QuiltsMobileApp.Helpers;
using System.Collections.Generic;

namespace QuiltsMobileApp.Models
{
    public class FAQResponseModel
    {
        public List<MobileApplicationFAQ> mobileApplicationFAQ { get; set; }
        public List<object> webApplicationFAQ { get; set; }
    }

    public class MobileApplicationFAQ
    {
        public int id { get; set; }
        public int applicationId { get; set; }
        public string question { get; set; }
        public string answer { get; set; }

        public bool ActionButtonIsVisible
        {
            get { return UserSecrets.User_type == "Master Admin"; }

        }
    }
}
