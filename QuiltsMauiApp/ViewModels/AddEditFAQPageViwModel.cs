using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class AddEditFAQPageViwModel : ObservableObjects
    {
        public AddEditFAQPageViwModel(INavigation navigation, MobileApplicationFAQ FAQ)
        {
            Navigation = navigation;
            LoadData(FAQ);
        }

        public void LoadData(MobileApplicationFAQ FAQ)
        {
            if (FAQ == null)
            {
                HeaderText = "Add FAQ";
                return;
            }
            HeaderText = "Edit FAQ";
            ExistingFAQ = FAQ;
            Question = FAQ.question;
            Answer = FAQ.answer;
        }

        #region commands

        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        public ICommand SaveButtonCommand => new Command(async () =>
        {
            if (string.IsNullOrEmpty(Question))
            {
                Toast.LongAlert("Please enter your question."); return;
            }
            else if (string.IsNullOrEmpty(Answer))
            {
                Toast.LongAlert("Please enter your answer."); return;
            }
            MobileApplicationFAQ requestModel = new MobileApplicationFAQ();
            if (ExistingFAQ != null && ExistingFAQ.id != 0)
            {
                requestModel = new MobileApplicationFAQ()
                {
                    id = ExistingFAQ.id,
                    applicationId = 1,//for mobile app
                    question = Question,
                    answer = Answer,
                };
            }
            else
            {
                requestModel = new MobileApplicationFAQ()
                {
                    applicationId = 1,//for mobile app
                    question = Question,
                    answer = Answer,
                };
            }
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }
                IsBusy = true;
                var response = await new ApiData().PostData<string>(ApiEndpoints.AddUpdateFAQ, requestModel, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }
                if (response.StatusCode == 201 || response.StatusCode == 200)
                {
                    Toast.LongAlert(response.Message);
                    await Navigation.PopAsync();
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
        });

        public ICommand CancelButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });
        #endregion

        #region properties
        public INavigation Navigation { get; }
        public MobileApplicationFAQ ExistingFAQ { get; set; }



        private string _headerText;
        public string HeaderText
        {
            get { return _headerText; }
            set
            {
                _headerText = value;
                OnPropertyChanged();
            }
        }

        private string _question;
        public string Question
        {
            get { return _question; }
            set
            {
                _question = value;
                OnPropertyChanged();
            }
        }

        private string _answer;
        public string Answer
        {
            get { return _answer; }
            set
            {
                _answer = value;
                OnPropertyChanged();
            }
        }
        #endregion
    }
}
