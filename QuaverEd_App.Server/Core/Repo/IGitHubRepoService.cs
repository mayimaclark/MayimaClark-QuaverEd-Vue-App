using QuaverEd.Data.Objects.Repo.Models;

namespace QuaverEd_App.Server.Core.Repo
{
    public interface IGitHubRepoService
    {
        Task<IEnumerable<GitHubRepo>> GetLatestTopRepositoriesAsync();
    }
}
