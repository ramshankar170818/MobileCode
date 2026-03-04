#if ANDROID
using HtmlAgilityPack;
#endif
using QuiltsMobileApp.Interfaces;

namespace QuiltsMauiApp.PlatformServices
{
    public class CustomLatestVersionService : ILatestVersionService
    {
        public Task<bool> IsUsingLatestVersion()
        {
            if(DeviceInfo.Platform == DevicePlatform.Android)
            {
                return GetLatestVersionOnAndroid();
            }
            else
            {
                return Task.FromResult(true);
            }
        }


        public async Task<bool> GetLatestVersionOnAndroid()
        {
#if ANDROID
            var latestVersion = string.Empty;

            try
            {
                string packageName = Android.App.Application.Context.PackageName;
                string versionName = Android.App.Application.Context.PackageManager.GetPackageInfo(Android.App.Application.Context.PackageName, 0).VersionName;
                var url = $"https://play.google.com/store/apps/details?id={packageName}&hl=en";

                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    using (var handler = new HttpClientHandler())
                    {
                        using (var client = new HttpClient(handler))
                        {
                            using (var responseMsg = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead))
                            {
                                if (!responseMsg.IsSuccessStatusCode)
                                {
                                    //throw new LatestVersionException($"Error connecting to the Play Store. Url={url}.");
                                }

                                try
                                {
                                    var content = responseMsg.Content == null ? null : await responseMsg.Content.ReadAsStringAsync();

                                    var doc = new HtmlDocument();
                                    doc.LoadHtml(content);

                                    var scripts = doc.DocumentNode.Descendants()
                                        .Where(n => n.Name == "script" && n.InnerText.Contains("AF_initDataCallback({key: 'ds:5'"))
                                        .ToArray();

                                    var script = scripts.First().InnerText;

                                    var engine = new Jurassic.ScriptEngine();
                                    var eval = "(function() { var AF_initDataCallback = function(p) { return p.data[1][2][140][0][0][0]; };  return " + script + " })()";
                                    var result = engine.Evaluate(eval);

                                    latestVersion = result is null ? string.Empty : result.ToString();
                                }
                                catch (Exception e)
                                {
                                    //throw new LatestVersionException($"Error parsing content from the Play Store. Url={url}.", e);
                                }
                            }
                        }
                    }
                }

                return !string.IsNullOrEmpty(latestVersion) ? Version.Parse(latestVersion).CompareTo(Version.Parse(versionName)) <= 0 : true;
            }
            catch (Exception e)
            {
                return false;
                //throw new LatestVersionException($"Error comparing current app version number with latest. Version name={_versionName} and lastest version={latestVersion}", e);
            }
#endif
            return true;
        }
    }
}
