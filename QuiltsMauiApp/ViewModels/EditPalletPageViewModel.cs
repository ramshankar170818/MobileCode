using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class EditPalletPageViewModel : ObservableObjects
    {
        #region Constructor
        public EditPalletPageViewModel(INavigation navigation, int palletId)
        {
            Navigation = navigation;
            if (palletId != 0)
            {
                _ = GetEditPalletDetails(palletId);
            }
        }
        #endregion

        #region Methods
        private async Task GetEditPalletDetails(int PalletID)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            IsBusy = true;
            var response = await new ApiData().GetData<PalletDetailListModel>(ApiEndpoints.GetOrDeletePallet + PalletID, true);
            if (response == null)
            {
                Toast.LongAlert(Constants.SomethingWentWrong);
                IsBusy = false;
                return;
            }
            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
            {
                PalletList = response.Data;
                Description = string.IsNullOrEmpty(PalletList.description) ? string.Empty : PalletList.description;

                QuiltCollection = response.Data.quilts;
                masterquiltid = QuiltCollection[0].masterQuiltTypeId;
            }
            else
            {
                Toast.LongAlert(response.Message);
            }
            IsBusy = false;
        }

        #endregion

        #region Commands
        public ICommand BackButtonCommand => new Command(async () =>
        {
            await Navigation.PopAsync();
        });

        readonly List<string> list = new List<string>();
        public ICommand SavePalletCommand => new Command(async () =>
        {
            try
            {
                list.Clear();
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    Toast.LongAlert(Constants.NoInternetAccess);
                    return;
                }

                if (!IsPalletSaved)
                    return;

                if (QuiltCollection == null)
                {
                    Toast.ShortAlert("No items in pallet!");
                    return;
                }

                IsBusy = true;
                foreach (var item in QuiltCollection)
                {
                    list.Add(item.serialNumber);
                }
                var model = new CreatePalletRequestModel()
                {
                    id = PalletList.id,
                    palletStatusId = PalletList.palletStatusId,
                    masterQuiltTypeId = masterquiltid,
                    description = Description,
                    quiltSerialNumbers = list
                };
                var response = await new ApiData().PostData<CreatepalletResponseModel>(ApiEndpoints.Pallets, model, true);
                if (response == null)
                {
                    Toast.ShortAlert(Constants.SomethingWentWrong);
                    return;
                }

                if (response.StatusCode == Constants.HttpStatusCodeOk)
                {
                    AppStaticData.IsPallet = true;
                    Toast.ShortAlert(response.Message);
                    await Navigation.PopAsync();
                }
                else
                {
                    Toast.LongAlert(response.Message);
                }

            }
            catch (Exception)
            {
                /*Ignore*/
            }
            finally
            {
                IsBusy = false;
            }
        });

        public bool quiltDeleted { get; set; }
        public ICommand QuiltDeleteCommand => new Command((obj) =>
        {
            var type = obj as QuiltDetailListModel;
            if (QuiltCollection != null)
            {
                if (QuiltCollection.Count > 1)
                {
                    QuiltCollection.Remove(type);
                    quiltDeleted = true;
                    IsPalletSaved = true;
                }
                else
                {
                    Toast.LongAlert("A pallet with a single quilt can't be edited, Please add one more for editing.");
                }
            }
        });

        #endregion

        #region Properties
        public INavigation Navigation { get; set; }
        public int masterquiltid { get; set; }

        private bool _IsAddMerge;
        public bool IsAddMerge
        {
            get { return _IsAddMerge; }
            set
            {
                _IsAddMerge = value;
                OnPropertyChanged();
            }
        }

        private bool _IsPalletSaved;
        public bool IsPalletSaved
        {
            get
            {
                return _IsPalletSaved;
            }
            set
            {
                _IsPalletSaved = value;
                OnPropertyChanged();
            }
        }


        public ObservableCollection<PalletDetailListModel> PalletCollection { get; private set; }

        private string _description = string.Empty;
        public string Description
        {
            get
            {
                return _description;

            }
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<QuiltDetailListModel> _quiltCollection;
        public ObservableCollection<QuiltDetailListModel> QuiltCollection
        {
            get
            {
                return _quiltCollection;

            }
            set
            {
                _quiltCollection = value;
                OnPropertyChanged();
            }
        }

        private PalletDetailListModel _palletList;
        public PalletDetailListModel PalletList
        {
            get
            {
                return _palletList;

            }
            set
            {
                _palletList = value;
                OnPropertyChanged();
            }
        }

        #endregion

    }
}
