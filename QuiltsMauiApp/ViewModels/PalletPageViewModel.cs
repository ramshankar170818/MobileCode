using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Networking;

namespace QuiltsMobileApp.ViewModels
{
    public class PalletPageViewModel : ObservableObjects
    {
        #region Constructor
        public PalletPageViewModel(INavigation navigation)
        {
            SearchOrResetSorce = "searchicon";
            IsCreatePallet = !string.IsNullOrWhiteSpace(UserSecrets.User_type) && UserSecrets.User_type != "Consignment User";
            OnStart();
            InternetConnectivity();
            Navigation = navigation;
        }

        #endregion

        #region Methods
        private async void OnStart()
        {
            await PalletsItemCollection(pageNumber, pageSize);
        }
        private void InternetConnectivity()
        {
            Connectivity.ConnectivityChanged += Connectivity_ConnectivityChanged;
        }
        private async void Connectivity_ConnectivityChanged(object sender, ConnectivityChangedEventArgs e)
        {
            if (Connectivity.NetworkAccess == NetworkAccess.Internet)
            {
                if (PalletCollection == null)
                {
                    await PalletsItemCollection(pageNumber, pageSize);
                }
            }
            else
            {
                NoInternetConnected = true;
                int _countSeconds = 3;
                // TODO Xamarin.Forms.Device.StartTimer is no longer supported. Use Microsoft.Maui.Dispatching.DispatcherExtensions.StartTimer instead. For more details see https://learn.microsoft.com/en-us/dotnet/maui/migration/forms-projects#device-changes
                Device.StartTimer(TimeSpan.FromSeconds(1), () =>
                {
                    _countSeconds--;
                    if (_countSeconds == 0)
                    {
                        NoInternetConnected = false;
                    }
                    return Convert.ToBoolean(_countSeconds);
                });
            }
        }


        public async Task PalletsItemCollection(int PageNumber, int PageSize)
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.ShortAlert(Constants.NoInternetAccess);
                return;
            }
            try
            {

                //https://quilttracker-qa-backend.azurewebsites.net/api/Pallets?QuiltTypeId=0&PalletNumber=&LocationId=0&QuiltSerialNumber=&Description=&InventoryStatusId=0&SearchBy=PIDA00368&PageNumber=1&PageSize=10
                IsBusy = true;
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User")
                {
                    IsCAorLUuserVisible = false;
                    IsMAorWUuserVisible = true;

                    var url = $"/api/Pallets?SearchBy={PalletSerialNumber?.Trim()}&PageNumber={PageNumber}&PageSize={PageSize}";
                    var response = await new ApiData().GetData<PalletPageModel>(url, true);
                    if (response == null)
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }
                    if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                    {
                        pageNumber += 1;
                        PalletCollection = response.Data.pallets;
                        AllPallets = new ObservableCollection<PalletDetailListModel>(response.Data.pallets);
                    }
                    else
                    {
                        Toast.LongAlert(response.Message);
                    }

                }
                else
                {
                    IsCAorLUuserVisible = true;
                    IsMAorWUuserVisible = false;

                    var url = "/api/Pallets/GetPalletsForCompany?SearchBy=" + PalletSerialNumber?.Trim() + "&PageNumber=" + PageNumber + "&PageSize=" + PageSize;
                    var response = await new ApiData().GetData<CAorLuPalletPageModel>(url, true);
                    if (response == null)
                    {
                        Toast.ShortAlert(Constants.SomethingWentWrong);
                        return;
                    }
                    if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                    {
                        pageNumber += 1;
                        CAorLuPalletCollection = response.Data.palletList.pallets;
                        AllCAorLUPallets = new ObservableCollection<CAorLuPallet>(response.Data.palletList.pallets);
                    }
                    else
                    {
                        Toast.LongAlert(response.Message);
                    }
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally
            {
                IsBusy = false;
            }
        }
        #endregion

        #region Properties
        public INavigation Navigation { get; set; }

        internal int pageNumber = 1;
        internal int pageSize = 20;
        private bool loadingComplete = false;


        private bool _isloading;
        public bool IsLoading
        {
            get { return _isloading; }
            set { _isloading = value; OnPropertyChanged(); }
        }

        private ObservableCollection<PalletDetailListModel> _palletCollection;
        public ObservableCollection<PalletDetailListModel> PalletCollection
        {
            get
            {
                return _palletCollection;
            }
            set
            {
                _palletCollection = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<PalletDetailListModel> _allPallets;
        public ObservableCollection<PalletDetailListModel> AllPallets
        {
            get
            {
                return _allPallets;
            }
            set
            {
                _allPallets = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<CAorLuPallet> _allCAorLUPallets;
        public ObservableCollection<CAorLuPallet> AllCAorLUPallets
        {
            get
            {
                return _allCAorLUPallets;
            }
            set
            {
                _allCAorLUPallets = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<CAorLuPallet> _cAorLuPalletCollection;
        public ObservableCollection<CAorLuPallet> CAorLuPalletCollection
        {
            get { return _cAorLuPalletCollection; }
            set { _cAorLuPalletCollection = value; OnPropertyChanged(); }
        }
        private CAorLuPalletPageModel _CAorLuPalletList;
        public CAorLuPalletPageModel CAorLuPalletList
        {
            get
            {
                return _CAorLuPalletList;
            }
            set
            {
                _CAorLuPalletList = value;
                OnPropertyChanged();
            }
        }

        private PalletPageModel _palletList;
        public PalletPageModel PalletList
        {
            get
            {
                return _palletList;
            }
            set
            {
                _palletList = value; OnPropertyChanged();
            }
        }

        private bool _isCreatepallet;
        public bool IsCreatePallet
        {
            get { return _isCreatepallet; }
            set { _isCreatepallet = value; OnPropertyChanged(); }
        }

        private bool _isSearch;
        public bool IsSearchPerform
        {
            get { return _isSearch; }
            set { _isSearch = value; OnPropertyChanged(); }
        }

        private string _palletSerialNum;
        public string PalletSerialNumber
        {
            get { return _palletSerialNum; }
            set { _palletSerialNum = value; OnPropertyChanged(); }
        }

        private string _searchOrreset;
        public string SearchOrResetSorce
        {
            get { return _searchOrreset; }
            set
            {
                _searchOrreset = value;
                OnPropertyChanged(nameof(SearchOrResetSorce));
            }
        }

        private bool _noInternet;
        public bool NoInternetConnected
        {
            get { return _noInternet; }
            set { _noInternet = value; OnPropertyChanged(nameof(NoInternetConnected)); }
        }

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get { return _isRefreshing; }
            set { _isRefreshing = value; OnPropertyChanged(nameof(IsRefreshing)); }
        }

        private bool _isMAorWUuserVisible;
        public bool IsMAorWUuserVisible
        {
            get { return _isMAorWUuserVisible; }
            set { _isMAorWUuserVisible = value; OnPropertyChanged(); }
        }

        private bool _isCAorLUuserVisible;
        public bool IsCAorLUuserVisible
        {
            get { return _isCAorLUuserVisible; }
            set { _isCAorLUuserVisible = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public ICommand GoToPalletDetailPageCommand => new Command(async (obj) =>
        {
            IsBusy = true;
            if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User")
            {
                PalletDetailListModel type = obj as PalletDetailListModel;
                if (type != null)
                {
                    await Navigation.PushAsync(new PalletDetailsPage(type.id));
                }
            }
            else
            {
                CAorLuPallet type = obj as CAorLuPallet;
                if (type != null)
                {
                    await Navigation.PushAsync(new PalletDetailsPage(type.id));
                }
            }
            IsBusy = false;
        });

        public ICommand GotoCreatePalletPageCommand => new Command(async () =>
        {
            if (IsCreatePallet)
            {
                await Navigation.PushAsync(new CreatePalletPage());
            }
        });

        private bool pageLoad = true;
        public bool HasMoreData { get; set; } = true;
        public ICommand LoadMoreDataCommand => new Command(async () =>
        {
            if (pageLoad)
            {
                pageLoad = false;
                return;
            }
            if (!HasMoreData)
            {
                IsBusy = false;

                return;
            }
            if (IsBusy)
                return;
            IsBusy = true;
            await Task.Delay(2000);




            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User")
                {
                    IsCAorLUuserVisible = false;
                    IsMAorWUuserVisible = true;

                    if (PalletCollection.Count > 0 && !loadingComplete && SearchOrResetSorce != "clear_icon.png")
                    {
                        IsLoading = true;

                        var url = "/api/Pallets?PageNumber=" + pageNumber + "&PageSize=" + pageSize;
                        var response = await new ApiData().GetData<PalletPageModel>(url, true);
                        if (response != null)
                        {
                            if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                            {
                                HasMoreData = response.Data.hasNext;
                                PalletList = response.Data;
                                if (PalletList.pallets.Count > 0)
                                {
                                    pageNumber += 1;
                                    foreach (var record in PalletList.pallets)
                                    {
                                        PalletCollection.Add(record);
                                    }
                                    AllPallets = new ObservableCollection<PalletDetailListModel>(PalletCollection);

                                }
                                else
                                {
                                    loadingComplete = true;
                                }
                            }
                            else
                            {
                                Toast.LongAlert(response.Message);
                            }
                        }
                        IsLoading = false;
                    }
                }
                else
                {
                    IsLoading = true;
                    IsCAorLUuserVisible = true;
                    IsMAorWUuserVisible = false;
                    var url = "/api/Pallets/GetPalletsForCompany?PageNumber=" + pageNumber + "&PageSize=" + pageSize;
                    var response = await new ApiData().GetData<CAorLuPalletPageModel>(url, true);
                    if (response != null)
                    {
                        if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                        {
                            HasMoreData = response.Data.hasNext;

                            CAorLuPalletList = response.Data;
                            if (CAorLuPalletList.palletList.pallets.Count > 0)
                            {

                                pageNumber += 1;
                                foreach (var record in CAorLuPalletList.palletList.pallets)
                                {
                                    CAorLuPalletCollection.Add(record);
                                }
                                AllCAorLUPallets = new ObservableCollection<CAorLuPallet>(CAorLuPalletCollection);

                            }
                            else
                            {
                                loadingComplete = true;
                            }
                        }
                        else
                        {
                            Toast.LongAlert(response.Message);
                        }
                    }
                    IsLoading = false;
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally { IsBusy = false; }

        });


        public ICommand RefreshCommand => new Command(async () =>
        {
            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                Toast.LongAlert(Constants.NoInternetAccess);
                return;
            }

            try
            {
                pageLoad = true;
                IsRefreshing = true;
                pageNumber = 1;
                pageSize = 20;
                if (UserSecrets.User_type == "Master Admin" || UserSecrets.User_type == "Warehouse User")
                {
                    IsCAorLUuserVisible = false;
                    IsMAorWUuserVisible = true;

                    var url = "/api/Pallets?PageNumber=" + pageNumber + "&PageSize=" + pageSize;
                    var response = await new ApiData().GetData<PalletPageModel>(url, true);
                    if (response != null)
                    {
                        if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                        {
                            pageNumber += 1;
                            PalletCollection = response.Data.pallets;
                            AllPallets = new ObservableCollection<PalletDetailListModel>(response.Data.pallets);
                        }
                        else
                        {
                            Toast.LongAlert(response.Message);
                        }
                    }
                }
                else
                {
                    IsCAorLUuserVisible = true;
                    IsMAorWUuserVisible = false;
                    var url = "/api/Pallets/GetPalletsForCompany?PageNumber=" + pageNumber + "&PageSize=" + pageSize;
                    var response = await new ApiData().GetData<CAorLuPalletPageModel>(url, true);
                    if (response != null)
                    {
                        if (response.StatusCode == Constants.HttpStatusCodeOk && response.Data != null)
                        {
                            pageNumber += 1;
                            CAorLuPalletCollection = response.Data.palletList.pallets;
                            AllCAorLUPallets = new ObservableCollection<CAorLuPallet>(response.Data.palletList.pallets);
                        }
                        else
                        {
                            Toast.LongAlert(response.Message);
                        }
                    }
                }
            }
            catch (Exception)
            {
                Toast.ShortAlert("Things went wrong!");
            }
            finally
            {
                IsRefreshing = false;
            }
        });
        #endregion

    }
}
