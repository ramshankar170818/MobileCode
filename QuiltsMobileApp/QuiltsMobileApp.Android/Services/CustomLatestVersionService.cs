using HtmlAgilityPack;
using QuiltsMobileApp.Interfaces;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Forms;
using Application = Android.App.Application;

[assembly: Dependency(typeof(QuiltsMobileApp.Droid.Services.CustomLatestVersionService))]
namespace QuiltsMobileApp.Droid.Services
{
    public class CustomLatestVersionService : ILatestVersionService
    {
        string PackageName => Application.Context.PackageName;
        string VersionName => Application.Context.PackageManager.GetPackageInfo(Application.Context.PackageName, 0).VersionName;

        public async Task<bool> IsUsingLatestVersion()
        {
            try
            {
                string latestVersion = await GetLatestVersionNumber();
                return string.IsNullOrEmpty(latestVersion) || Version.Parse(latestVersion).CompareTo(Version.Parse(VersionName)) <= 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<string> GetLatestVersionNumber()
        {
            var version = string.Empty;
            var url = $"https://play.google.com/store/apps/details?id={PackageName}&hl=en";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                using var handler = new HttpClientHandler();
                using var client = new HttpClient(handler);
                using var responseMsg = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead);

                try
                {
                    var content = responseMsg.Content == null ? null : await responseMsg.Content.ReadAsStringAsync();

                    var doc = new HtmlDocument();
                    doc.LoadHtml(content);

                    var scripts = doc.DocumentNode.Descendants()
                        .Where(n => n.Name == "script" && n.InnerText.Contains("AF_initDataCallback({key: 'ds:5'"))
                        .ToArray();

                    var script = scripts[0].InnerText;

                    var engine = new Jurassic.ScriptEngine();
                    var eval = "(function() { var AF_initDataCallback = function(p) { return p.data[1][2][140][0][0][0]; };  return " + script + " })()";
                    var result = engine.Evaluate(eval);

                    version = result is null ? string.Empty : result.ToString();
                }
                catch (Exception)
                {
                    /*Ignore*/
                }
            }

            return version;
        }


    }
}