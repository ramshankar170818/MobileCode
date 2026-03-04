using System.Threading.Tasks;

namespace QuiltsMobileApp.Interfaces
{
    public interface ILatestVersionService
    {
        Task<bool> IsUsingLatestVersion();
    }
}
