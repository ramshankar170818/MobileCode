using Newtonsoft.Json;
using Plugin.Permissions;
using Plugin.Permissions.Abstractions;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Views;
using QuiltsMobileApp.Views.CustomViews;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using PermissionStatus = Plugin.Permissions.Abstractions.PermissionStatus;

namespace QuiltsMobileApp.Helpers
{
    public class ApiData : ObservableObjects
    {
        public async Task<PdfDataResponseModel> PostDataPdf(string extURl, object sendData, bool authHeaders = true)
        {
            var result = new PdfDataResponseModel();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURl);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                HttpContent content;
                if (sendData != null)
                {
                    var json = JsonConvert.SerializeObject(sendData);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                else
                {
                    content = new StringContent(string.Empty);
                }

                var postresult = await client.PostAsync(url, content);
                HttpHeaders headers = postresult.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }
                if (postresult.IsSuccessStatusCode)
                {
                    var response = await postresult.Content.ReadAsStringAsync();
                    result = JsonConvert.DeserializeObject<PdfDataResponseModel>(response);
                }

                else if (postresult.StatusCode == HttpStatusCode.Unauthorized)
                {
                    result.message = Constants.SessionExpired;
                    result.statusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(result.message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (postresult.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    result.message = Constants.ServiceUnavailable;
                    result.statusCode = 503;
                }
                else if (postresult.StatusCode == HttpStatusCode.InternalServerError)
                {
                    result.message = "Something went wrong. Please try again later.";
                    result.statusCode = 500;
                }
            }
            catch (Exception)
            {
                result = default;
            }
            return result;
        }

        public async Task<ResponseModel<T>> PostData<T>(string extURl, object sendData, bool authHeaders = true)
        {
            ResponseModel<T> data = new ResponseModel<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURl);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                HttpContent content;
                if (sendData != null)
                {
                    var json = JsonConvert.SerializeObject(sendData);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                else
                {
                    content = new StringContent(string.Empty);
                }

                var result = await client.PostAsync(url, content);
                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
            }
            catch (Exception e)
            {
                data = default;
            }
            return data;
        }

        public async Task<ResponseModelNew<T>> PostDataNew<T>(string extURl, object sendData, bool authHeaders = true)
        {
            ResponseModelNew<T> data = new ResponseModelNew<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURl);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                HttpContent content;
                if (sendData != null)
                {
                    var json = JsonConvert.SerializeObject(sendData);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                else
                {
                    content = new StringContent(string.Empty);
                }

                var result = await client.PostAsync(url, content);
                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModelNew<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModelNew<T>>(response);
                }
            }
            catch (Exception)
            {
                data = default;
            }
            return data;
        }
        public async Task<ResponseModel<T>> GetData<T>(string extURL, bool authHeaders = true)
        {
            ResponseModel<T> data = new ResponseModel<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURL);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                var result = await client.GetAsync(url);
                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }

            }
            catch (Exception)
            {
                data = default;
            }
            return data;
        }

        public async Task<ResponseModelNew<T>> GetDataNew<T>(string extURL, bool authHeaders = true)
        {
            ResponseModelNew<T> data = new ResponseModelNew<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURL);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                var result = await client.GetAsync(url);

                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }

                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModelNew<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModelNew<T>>(response);
                }
            }
            catch (Exception e)
            {
                data = default;
            }
            return data;
        }
        public async Task<ResponseModel<T>> PutData<T>(string extURL, object sendData, bool authHeaders = true)
        {
            ResponseModel<T> data = new ResponseModel<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURL);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                HttpContent content;
                if (sendData != null)
                {
                    var json = JsonConvert.SerializeObject(sendData);
                    content = new StringContent(json, Encoding.UTF8, "application/json");
                }
                else
                {
                    content = new StringContent(string.Empty);
                }

                var result = await client.PutAsync(url, content);

                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }

                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
            }
            catch (Exception)
            {
                data = default;
            }
            return data;
        }
        public async Task<ResponseModel<T>> DeleteData<T>(string extURL, bool authHeaders = true)
        {
            ResponseModel<T> data = new ResponseModel<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURL);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                var result = await client.DeleteAsync(url);

                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }

                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }

            }
            catch (Exception)
            {
                data = default;
            }
            return data;
        }

        public async Task<ResponseModel<T>> PostMultipartData<T>(string extURl, MultipartFormDataContent sendData, bool authHeaders = true)
        {
            ResponseModel<T> data = new ResponseModel<T>();
            string url = string.Format("{0}{1}", ApiUrlConstant.BASE_URL, extURl);
            try
            {
                HttpClient client = new HttpClient();
                if (authHeaders)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await UserSecrets.GetAccessToken());
                
                
                var result = await client.PostAsync(url, sendData);
                HttpHeaders headers = result.Headers;
                if (headers.TryGetValues(Constants.AuthrizationSet, out IEnumerable<string> values))
                {
                    await UserSecrets.SetAccessToken(values.First());
                }
                if (result.IsSuccessStatusCode)
                {
                    var response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
                else if (result.StatusCode == HttpStatusCode.Unauthorized)
                {
                    data.Message = Constants.SessionExpired;
                    data.StatusCode = 401;
                    SecureStorage.RemoveAll();
                    Preferences.Clear();
                    Toast.ShortAlert(data.Message);
                    Application.Current.MainPage = new NavigationPage(new OnBoardingPage());
                }
                else if (result.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    data.Message = Constants.ServiceUnavailable;
                    data.StatusCode = 503;
                }
                else if (result.StatusCode == HttpStatusCode.InternalServerError)
                {
                    data.Message = "Something went wrong. Please try again later.";
                    data.StatusCode = 500;
                }
                else
                {
                    string response = await result.Content.ReadAsStringAsync();
                    data = JsonConvert.DeserializeObject<ResponseModel<T>>(response);
                }
            }
            catch (Exception)
            {
                data = default;
            }
            return data;
        }
    }
    public class Camera : ObservableObjects
    {
        public async Task<PermissionStatus> CheckAndRequestCameraPermission()
        {
            PermissionStatus status;
            if (Device.RuntimePlatform == Device.Android)
            {
                status = await CrossPermissions.Current.CheckPermissionStatusAsync<CameraPermission>();
                if (status == PermissionStatus.Granted)
                    return status;

                bool shouldShow = await CrossPermissions.Current.ShouldShowRequestPermissionRationaleAsync(Permission.Camera);
                if (shouldShow)
                {
                    status = await CrossPermissions.Current.RequestPermissionAsync<CameraPermission>();
                    if (status == PermissionStatus.Granted)
                        return status;
                    else if (status == PermissionStatus.Denied)
                    {
                        await PopupNavigation.Instance.PushAsync(new AccessWarningPopupPage());
                        return status;
                    }
                }

                status = await CrossPermissions.Current.RequestPermissionAsync<CameraPermission>();
                if (status == PermissionStatus.Granted)
                    return status;
                else if (status == PermissionStatus.Denied)
                {
                    await PopupNavigation.Instance.PushAsync(new AccessWarningPopupPage());
                    return status;
                }
            }
            else
            {
                status = await CrossPermissions.Current.CheckPermissionStatusAsync<CameraPermission>();
                if (status == PermissionStatus.Granted)
                    return status;
                status = await CrossPermissions.Current.RequestPermissionAsync<CameraPermission>();
                if (status == PermissionStatus.Granted)
                    return status;
                else if (status == PermissionStatus.Denied)
                {
                    await PopupNavigation.Instance.PushAsync(new AccessWarningPopupPage());
                }
            }
            return status;
        }
    }
}
