using QuaverEd.Data.Objects.Repo.Models;

namespace QuaverEd_App.Server.Core.Repo
{
    public interface IRepoManager
    {
        Task<IEnumerable<GitHubRepo>> GetAndUpdateLatestTopRepositoriesAsync();
    }
}
