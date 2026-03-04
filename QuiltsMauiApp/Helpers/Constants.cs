namespace QuiltsMobileApp.Helpers
{
    internal static class ApiEndpoints
    {
        public const string Login = "/api/login";
        public const string ChangePassword = "/api/change-password";
        public const string UpdateProfile = "/api/User/profile";
        public const string GetQuiltPalletDetailsBySerialNumber = "/api/Quilts/GetQuiltPalletDetailsBySerialNumber";
        public const string AssignInventory = "/api/inventory/AssignInventory";
        public const string MergePallet = "/api/Pallets/MergePallet";
        public const string Pallets = "/api/Pallets";
        public const string GetOrDeletePallet = "/api/Pallets/";
        public const string GetAllCustomersOnlyOpenOrdersRequired = "/api/CustGroup/GetAllCustGroups?onlyOpenOrdersRequired=true";
        public const string GetAllCustomers = "/api/CustGroup/GetAllCustGroups";
        public const string TrackLogintime = "/api/logout";
        public const string GetFAQs = "/api/FAQ/GetFAQs";
        public const string DeleteFAQById = "/api/FAQ/DeleteFAQ/";
        public const string AddUpdateFAQ = "/api/FAQ/AddUpdateFAQ";
        public const string GetUserGuide = "/api/UserGuide/GetUserGuide";
        public const string UploadUserGuide = "/api/UserGuide/UploadUserGuide";
        public const string RemoveUserGuide = "/api/UserGuide/RemoveUserGuide/?documentId=";
        public const string DownloadUserGuide = "/api/UserGuide/DownloadUserGuide/?documentId=";
        public const string GetFeedback = "/api/Feedback/GetFeedback";
        public const string AddFeedback = "/api/Feedback/AddFeedback";
        public const string IssueType =  "/api/Jira/IssueType";
        public const string Severity = "/api/Jira/Severity";
        public const string AppMode = "/api/Jira/AppMode";
        public const string Browser = "/api/Jira/Browser";
        public const string MobilePlatform = "/api/Jira/MobilePlatform";
        public const string Jira = "/api/Jira";
        public const string UploadJiraAttachment = "/api/Jira/UploadJiraAttachment?issueKey=";

    }
    internal static class Constants
    {
        public const string NoInternetAccess = "No internet access!!";
        public const string SomethingWentWrong = "Something went wrong!";
        public const int HttpStatusCodeOk = 200;
        public const int HttpStatusCodeCreated = 201;
        public const string AuthrizationSet = "set-authorization";
        public const string SessionExpired = "Session expired!";
        public const string ServiceUnavailable = "Service Unavailable";
    }
}
