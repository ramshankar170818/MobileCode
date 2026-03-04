using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Interfaces;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Networking;
using Microsoft.Maui.ApplicationModel;

namespace QuiltsMobileApp.ViewModels
{
    internal class HelpPageViewModel : ObservableObjects
    {
        public event Action ClosePickerEvent;
        public HelpPageViewModel(INavigation navigation)
        {
            Navigation = navigation;

            SelectedTab = "FAQs";
        }

        public async void LoadData()
        {
            FeedbackTabIsVisible = UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Customer Manager" || UserSecrets.User_type == "Customer User" || UserSecrets.User_type == "Global Company Admin";
            CanAddFeedback = UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Customer Manager" || UserSecrets.User_type == "Customer User" || UserSecrets.User_type == "Global Company Admin";
            CanAddFAQ = UserSecrets.User_type == "Master Admin";
            CanUploadUserGuide = UserSecrets.User_type == "Master Admin";
            SupportTabIsVisible = UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Service Center Manager" || UserSecrets.User_type == "Service Center User" || UserSecrets.User_type == "Customer Admin" || UserSecrets.User_type == "Customer Manager" || UserSecrets.User_type == "Customer User" || UserSecrets.User_type == "Consignment Admin" || UserSecrets.User_type == "Consignment Manager" || UserSecrets.User_type == "Consignment User";
            await GetFAQs();

            if(SupportTabIsVisible)
            {
                _ = GetIssueTypesAsync();
                _ = GetSeverityTypesAsync();
                _ = GetAppModeTypesAsync();
            }
        }

        #region Command 
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand TabChangeCommand => new Command<string>(async (string tab) =>
        {
            SelectedTab = tab;
            ClosePickerEvent?.Invoke();
            if (SelectedTab == "FAQs")
                await GetFAQs();
            else if (SelectedTab == "UserGuide")
                await GetUserGuides();
            else if (SelectedTab == "Feedback" && UserSecrets.User_type == "Master Admin")
            {
                await GetFeedbacks();
            }
        });

        //FAQs

        public ICommand AddFAQCommand => new Command(async () =>
       {
           await Navigation.PushAsync(new AddEditFAQPage(null));
       });

        public ICommand EditFAQCommand => new Command<MobileApplicationFAQ>(async (MobileApplicationFAQ FAQDetails) =>
       {
           await Navigation.PushAsync(new AddEditFAQPage(FAQDetails));
       });

        public ICommand SubmitSupportCommand => new Command(async () => await SubmitSupportTicketAsync());

        public ICommand DeleteFAQCommand => new Command<MobileApplicationFAQ>(async (MobileApplicationFAQ FAQDetails) =>
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }
            IsBusy = true;
            var response = await new ApiData().DeleteData<FAQResponseModel>(ApiEndpoints.DeleteFAQById + FAQDetails.id, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk)
            {
                Toast.LongAlert(response.Message);
                GetFAQs();
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        });

        //User Guides
        public ICommand UploadUserGuideCommand => new Command(async () =>
        {
            var options = new PickOptions
            {
                PickerTitle = "Please select a file", FileTypes= FilePickerFileType.Pdf
            };

            var result = await FilePicker.PickAsync(options);
            Stream stream = default;
            byte[] byteData = default;

            if (result == null)
            {
               // Toast.LongAlert("Something went wrong."); 
               return;
            }

            stream = File.OpenRead(result.FullPath);
            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                byteData = ms.ToArray();
                ms.Dispose();
            }


            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;

            var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(byteData);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "file",
                FileName = result.FileName
            };
            content.Add(fileContent);

            var response = await new ApiData().PostMultipartData<UserGuideResponseModel>(ApiEndpoints.UploadUserGuide, content, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk)
            {
                Toast.LongAlert(response.Message);
                await GetUserGuides();
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        });

        public ICommand DownloadUserGuideCommand => new Command<UserGuideResponseModel>(async (UserGuideResponseModel userGuide) =>
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }
            IsBusy = true;
            var response = await new ApiData().GetData<string>(ApiEndpoints.DownloadUserGuide + userGuide.id, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk)
            {
                string base64 = response.Data;
                var base64EncodedBytes = System.Convert.FromBase64String(base64);
                using (WebClient wc = new WebClient())
                {
                    if (base64EncodedBytes != null && base64EncodedBytes.Length > 0)
                    {
                        DependencyService.Get<ISavePDF>().SavePDFFromByte(base64EncodedBytes, string.Format("{0}.{1}", Guid.NewGuid(), ".pdf"));
                        await Task.Delay(1000);
                        Toast.LongAlert("File downloaded!");
                    }
                }
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        });

        public ICommand ViewUserGuidePDFCommand => new Command<UserGuideResponseModel>(async (UserGuideResponseModel userGuide) =>
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }
            IsBusy = true;
            var response = await new ApiData().GetData<string>(ApiEndpoints.DownloadUserGuide + userGuide.id, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk)
            {
                string base64 = response.Data;
                var bytes = Convert.FromBase64String(base64);
                Stream stream = new MemoryStream(bytes);
                DependencyService.Get<IPrintService>().PrintPdfFile(stream);
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        });

        public ICommand RemoveUserGuideCommand => new Command<UserGuideResponseModel>(async (UserGuideResponseModel userGuide) =>
       {
           if (Connectivity.NetworkAccess != NetworkAccess.Internet)
           {
               Toast.LongAlert(Constants.NoInternetAccess);
               return;
           }
           IsBusy = true;
           var response = await new ApiData().PostData<UserGuideResponseModel>(ApiEndpoints.RemoveUserGuide + userGuide.id, true);
           if (response == null)
           {
               Toast.ShortAlert(Constants.SomethingWentWrong);
               return;
           }
           if (response.StatusCode == Constants.HttpStatusCodeOk)
           {
               Toast.LongAlert(response.Message);
               GetUserGuides();
           }
           else
           {
               Toast.LongAlert(response.Message);
           }
           IsBusy = false;
       });

        //Feedback
        public ICommand SubmitFeedbackCommand => new Command(async () =>
        {
            if (string.IsNullOrEmpty(CustomerFeedback))
            {
                Toast.LongAlert("Please add your feedback."); return;
            }
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }
            IsBusy = true;
            AddFeedbackRequestModel model = new AddFeedbackRequestModel()
            {
                title = "Customer Feedback",
                description = CustomerFeedback
            };
            var response = await new ApiData().PostData<object>(ApiEndpoints.AddFeedback, model, true);
            if (response == null)
            {
                Toast.ShortAlert(Constants.SomethingWentWrong);
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk)
            {
                Toast.LongAlert(response.Message);
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            CustomerFeedback = string.Empty;
            IsBusy = false;
        });

        public ICommand SelectFileForSupportTicketCommand => new Command(async () => await SelectFileForSupportTicketAsync());
        public ICommand RemoveFileCommand => new Command(() =>
        {
            RemoveSupportFile();
        });
        #endregion

        #region Methods
        public async Task GetFAQs()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                var response = await new ApiData().GetData<FAQResponseModel>(ApiEndpoints.GetFAQs, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    AllFAQs = new ObservableCollection<MobileApplicationFAQ>(response.Data.mobileApplicationFAQ);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task GetUserGuides()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                var response = await new ApiData().GetDataNew<UserGuideResponseModel>(ApiEndpoints.GetUserGuide, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    AllUserGuides = new ObservableCollection<UserGuideResponseModel>(response.Data);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task GetFeedbacks()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                FeedbackRequestModel model = new FeedbackRequestModel()
                {
                    companyId = 0,
                    endDate = null,
                    locationIds = null,
                    pageNumber = 1,
                    pageSize = 10,
                    searchBy = "",
                    sortAscendingOrder = true,
                    sortByColumn = "",
                    startDate = null
                };
                var response = await new ApiData().PostData<FeedbackResponseModel>(ApiEndpoints.GetFeedback, model, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    AllFeedbacks = new ObservableCollection<Report>(response.Data.reports);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
                IsBusy = false;
            }
        }

        async Task<string> PickAndShow(PickOptions options)
        {
            try
            {
                var result = await FilePicker.PickAsync(options);
                string base64 = string.Empty;
                byte[] byteData = default;

                if (result != null)
                {
                    //Byte[] bytes = result.ReadAllBytes("path");
                    //String file = Convert.ToBase64String(bytes);

                    Stream stream = File.OpenRead(result.FullPath);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        byteData = ms.ToArray();
                        ms.Dispose();
                    }
                    base64 = Convert.ToBase64String(byteData);
                }

                return base64;
            }
            catch (Exception ex)
            {
                // The user canceled or something went wrong
            }

            return null;
        }



        private void ResetSupportTicketForm()
        {
            SelectedIssue = null;
            SelectedSeverity = null;
            SelectedAppMode = null;
            SelectedBrowser = null;
            OtherBrowser = string.Empty;
            SelectedMobilePlatform = null;
            SummaryOfIssue = string.Empty;
            Description = string.Empty;
            ContactNumber = string.Empty;
            IssueDate = DateTime.Now;
            RemoveSupportFile();
        }

        private void RemoveSupportFile()
        {
            SelectedSupportTicketFilename = string.Empty;
            _supportFile = null;
        }

    private async Task GetIssueTypesAsync()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                var response = await new ApiData().GetData<List<JiraModel>>(ApiEndpoints.IssueType, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    IssueTypes = new ObservableCollection<JiraModel>(response.Data);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
            }
        }

        private async Task GetSeverityTypesAsync()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                var response = await new ApiData().GetData<List<JiraModel>>(ApiEndpoints.Severity, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    Severities = new ObservableCollection<JiraModel>(response.Data);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
            }
        }


        private async Task GetBrowsersOrMobilePlatformsBasedOnSelectedAppMode(JiraModel selectedAppMode)
        {
            SelectedBrowser = null;
            SelectedMobilePlatform = null;

            if (selectedAppMode == null)
            {
                return;
            }

            string url = selectedAppMode.name == "Mobile" ? ApiEndpoints.MobilePlatform : ApiEndpoints.Browser;
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                var response = await new ApiData().GetData<List<JiraModel>>(url, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    if (selectedAppMode.name == "Mobile")
                    {
                        MobilePlatforms = new ObservableCollection<JiraModel>(response.Data);
                    }
                    else
                    {
                        Browsers = new ObservableCollection<JiraModel>(response.Data);
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
                IsBusy = false;
            }
        }


        private async Task GetAppModeTypesAsync()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                var response = await new ApiData().GetData<List<JiraModel>>(ApiEndpoints.AppMode, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                {
                    AppModes = new ObservableCollection<JiraModel>(response.Data);
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {
            }
            finally
            {
            }
        }

        private async Task SubmitSupportTicketAsync()
        {
            var validateMessage = ValidateSupportForm();
            if(string.IsNullOrEmpty(validateMessage) == false)
            {
                Toast.LongAlert(validateMessage);
                return;
            }
            try
            {
                ClosePickerEvent?.Invoke();
                var jiraSupportRequest = new JiraSupportRequest()
                {
                    appMode = SelectedAppMode.jiraId,
                    browserUsed = SelectedBrowser == null ? "-1" : SelectedBrowser.jiraId,
                    contact = ContactNumber,
                    date = IssueDate,
                    description = Description,
                    issueType = SelectedIssue.jiraId,
                    mobilePlatform = SelectedMobilePlatform == null ? "-1" : SelectedMobilePlatform.jiraId,
                    otherBrowser = string.IsNullOrEmpty(OtherBrowser) ? "-1" : OtherBrowser,
                    priority = SelectedSeverity.jiraId,
                    summary = SummaryOfIssue
                };
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                var response = await new ApiData().PostData<JiraSupportResponse>(ApiEndpoints.Jira, jiraSupportRequest ,true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == Constants.HttpStatusCodeCreated && response.Data != null)
                {
                    Toast.ShortAlert("Support ticket raised successfully");

                    if (response.Data.result && _supportFile != null)
                    {
                        var uploadJiraFileUrl = $"{ApiEndpoints.UploadJiraAttachment}{response.Data.issueKey}";

                        var stream = await _supportFile.OpenReadAsync();
                        byte[] bytes = default;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            stream.CopyTo(ms);
                            bytes = ms.ToArray();
                            ms.Dispose();
                        }
                        var content = new MultipartFormDataContent();
                        var fileContent = new ByteArrayContent(bytes);
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                        fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                        {
                            Name = "file",
                            FileName = _supportFile.FileName
                        };
                        content.Add(fileContent);

                        var fileUploadResponse = await new ApiData().PostMultipartData<UserGuideResponseModel>(uploadJiraFileUrl, content, true);
                        if (response == null)
                        {
                            Toast.ShortAlert(Constants.SomethingWentWrong);
                            return;
                        }
                        if (response.StatusCode == Constants.HttpStatusCodeCreated)
                        {
                            ResetSupportTicketForm();
                        }
                        Toast.LongAlert(response.Message);
                    }
                    else
                    {
                        ResetSupportTicketForm();
                    }
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }
            }
            catch (Exception e)
            {

            }
            finally
            {
                IsBusy = false;
            }

        }

        private FileResult _supportFile;
        private async Task SelectFileForSupportTicketAsync()
        {
            //setting it false in on appearing of the page
            IsFilePickerOpen = true;
            var options = new PickOptions
            {
                PickerTitle = "Please select a file",
            };

            _supportFile = await FilePicker.PickAsync(options);
            SelectedSupportTicketFilename = _supportFile?.FileName;
        }

        private string ValidateSupportForm()
        {
            if (SelectedIssue == null)
            {
                return "Please select the type of the issue.";
            }

            if (string.IsNullOrEmpty(SummaryOfIssue))
            {
                return "Summary required.";
            }

            if (SelectedSeverity == null)
            {
                return "Please select the severity.";
            }

            if (string.IsNullOrEmpty(Description))
            {
                return "Description is required.";
            }

            if (SelectedAppMode == null)
            {
                return "Please select the mode of application.";
            }

            if (SelectedAppMode.name == "Mobile" && SelectedMobilePlatform == null)
                return "Please select the mobile platform.";
            else if (SelectedAppMode.name == "Web" && SelectedBrowser == null)
                return "Please select the browser.";
            else if (SelectedAppMode.name == "Web" && SelectedBrowser.name == "Other" && string.IsNullOrEmpty(OtherBrowser))
                return "Browser name required.";

            if (string.IsNullOrEmpty(ContactNumber))
            {
                return "Please enter valid contact number.";
            }

            if (ContactNumber.Length < 10)
            {
                return "Contact number must be minimum 10 characters.";
            }
            return string.Empty;
        }

        #endregion

            #region Properties
        public INavigation Navigation { get; }
        public bool IsFilePickerOpen { get; set; }

        private bool _feedbackTabIsVisible;
        public bool FeedbackTabIsVisible
        {
            get { return _feedbackTabIsVisible; }
            set
            {
                _feedbackTabIsVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _supportTabIsVisible;
        public bool SupportTabIsVisible
        {
            get { return _supportTabIsVisible; }
            set
            {
                _supportTabIsVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _canAddFeedback;
        public bool CanAddFeedback
        {
            get { return _canAddFeedback; }
            set
            {
                _canAddFeedback = value;
                OnPropertyChanged();
            }
        }

        private bool _canAddFAQ;
        public bool CanAddFAQ
        {
            get { return _canAddFAQ; }
            set
            {
                _canAddFAQ = value;
                OnPropertyChanged();
            }
        }

        private bool _canUploadUserGuide;
        public bool CanUploadUserGuide
        {
            get { return _canUploadUserGuide; }
            set
            {
                _canUploadUserGuide = value;
                OnPropertyChanged();
            }
        }

        private string _selectedTab;
        public string SelectedTab
        {
            get { return _selectedTab; }
            set
            {
                _selectedTab = value;
                OnPropertyChanged();
            }
        }

        private string _customerFeedback;
        public string CustomerFeedback
        {
            get { return _customerFeedback; }
            set
            {
                _customerFeedback = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<MobileApplicationFAQ> _allFAQs;
        public ObservableCollection<MobileApplicationFAQ> AllFAQs
        {
            get { return _allFAQs; }
            set
            {
                _allFAQs = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Report> _allFeedbacks;
        public ObservableCollection<Report> AllFeedbacks
        {
            get { return _allFeedbacks; }
            set
            {
                _allFeedbacks = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<UserGuideResponseModel> _allUserGuides;
        public ObservableCollection<UserGuideResponseModel> AllUserGuides
        {
            get { return _allUserGuides; }
            set
            {
                _allUserGuides = value;
                OnPropertyChanged();
            }
        }

        private string _project = "QTS";
        public string Project
        {
            get => _project;
            set
            {
                _project = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<JiraModel> _issueTypes;
        public ObservableCollection<JiraModel> IssueTypes
        {
            get { return _issueTypes; }
            set
            {
                _issueTypes = value;
                OnPropertyChanged();
            }
        }

        private JiraModel _selectedIssue;
        public JiraModel SelectedIssue
        {
            get => _selectedIssue;
            set
            {
                _selectedIssue = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<JiraModel> _severities;
        public ObservableCollection<JiraModel> Severities
        {
            get { return _severities; }
            set
            {
                _severities = value;
                OnPropertyChanged();
            }
        }


        private JiraModel _selectedSeverity;
        public JiraModel SelectedSeverity
        {
            get => _selectedSeverity;
            set
            {
                _selectedSeverity = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<JiraModel> _appModes;
        public ObservableCollection<JiraModel> AppModes
        {
            get { return _appModes; }
            set
            {
                _appModes = value;
                OnPropertyChanged();
            }
        }

        private JiraModel _selectedAppMode;
        public JiraModel SelectedAppMode
        {
            get => _selectedAppMode;
            set
            {
                _selectedAppMode = value;
                OnPropertyChanged();
                _ = GetBrowsersOrMobilePlatformsBasedOnSelectedAppMode(value);
            }
        }

        private ObservableCollection<JiraModel> _browsers;
        public ObservableCollection<JiraModel> Browsers
        {
            get { return _browsers; }
            set
            {
                _browsers = value;
                OnPropertyChanged();
            }
        }


        private JiraModel _selectedBrowser;
        public JiraModel SelectedBrowser
        {
            get => _selectedBrowser;
            set
            {
                OtherBrowser = string.Empty;
                _selectedBrowser = value;
                OnPropertyChanged();
            }
        }

        private string _otherBrowser;
        public string OtherBrowser
        {
            get => _otherBrowser;
            set
            {
                _otherBrowser = value;
                OnPropertyChanged();
            }
        }


        private ObservableCollection<JiraModel> _mobilePlatforms;
        public ObservableCollection<JiraModel> MobilePlatforms
        {
            get { return _mobilePlatforms; }
            set
            {
                _mobilePlatforms = value;
                OnPropertyChanged();
            }
        }

        private JiraModel _selectedMobilePlatform;
        public JiraModel SelectedMobilePlatform
        {
            get => _selectedMobilePlatform;
            set
            {
                _selectedMobilePlatform = value;
                OnPropertyChanged();
            }
        }

        private string _summaryOfIssue;
        public string SummaryOfIssue
        {
            get => _summaryOfIssue;
            set
            {
                _summaryOfIssue = value;
                OnPropertyChanged();
            }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        private string _contactNumber;
        public string ContactNumber
        {
            get => _contactNumber;
            set
            {
                _contactNumber = value;
                OnPropertyChanged();
            }
        }

        private DateTime _issueDate = DateTime.Now;
        public DateTime IssueDate
        {
            get=>_issueDate;
            set
            {
                _issueDate = value;
                OnPropertyChanged();
            }
        }

        private string _selectedSupportTicketFilename;
        public string SelectedSupportTicketFilename
        {
            get => _selectedSupportTicketFilename;
            set
            {
                _selectedSupportTicketFilename = value;
                OnPropertyChanged();
            }
        }

        #endregion
    }
}
