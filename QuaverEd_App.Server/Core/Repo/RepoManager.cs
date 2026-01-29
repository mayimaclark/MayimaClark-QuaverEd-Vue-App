using QuaverEd.Data.Objects.Repo.Models;

namespace QuaverEd_App.Server.Core.Repo
{
    public class RepoManager(IGitHubRepoService githubRepositoryService, IRepoRepository repoRepository) : IRepoManager
    {
        private readonly IGitHubRepoService _githubRepositoryService = githubRepositoryService ?? throw new ArgumentNullException(nameof(githubRepositoryService));
        private readonly IRepoRepository _repoRepository = repoRepository ?? throw new ArgumentNullException(nameof(repoRepository));

        public async Task<IEnumerable<GitHubRepo>> GetAndUpdateLatestTopRepositoriesAsync()
        {
            try
            {
                //helper service to grab necessary data from github api
                var topRepositories = await _githubRepositoryService.GetLatestTopRepositoriesAsync();
                if (!topRepositories.Any()) return [];
                //upsert repositories returned from above into mysql db and return latest from table
                await _repoRepository.UpsertLatestTopRepositoriesAsync(topRepositories);
                return await _repoRepository.GetTopRepositoriesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve top GitHub repositories.", ex);
            }
        }
    }
}
