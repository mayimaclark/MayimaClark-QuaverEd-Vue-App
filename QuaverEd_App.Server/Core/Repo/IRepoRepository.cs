using QuaverEd.Data.Objects.Repo.Models;

namespace QuaverEd_App.Server.Core.Repo
{
    public interface IRepoRepository
    {
        Task<IEnumerable<GitHubRepo>> GetTopRepositoriesAsync();
        Task UpsertLatestTopRepositoriesAsync(IEnumerable<GitHubRepo> latestTopRepos);
    }
}
