using QuaverEd.Data.Objects.Repo.Models;
using QuaverEd.Data.Objects.Repo.Models.GitHubApi;
using System.Text.Json;

namespace QuaverEd_App.Server.Core.Repo
{
    public class GitHubRepoService : IGitHubRepoService
    {
        //personal access token provided via github for security
        private const string githubToken = "token";

        public async Task<IEnumerable<GitHubRepo>> GetLatestTopRepositoriesAsync()
        {
            try
            {
                //boilerplate setup for httpclient
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "MayimaClark-QuaverEd-Vue-App");
                client.DefaultRequestHeaders.Add("Authorization", $"token {githubToken}");

                //query github api with specific params to limit results
                //if these params (sort, order, per_page) were variable or user provided, these could be passed in but hardcoded for now
                var query = $"https://api.github.com/search/repositories?q=stars:>1&sort=stars&order=desc&per_page=100";
                var apiResponse = await client.GetStringAsync(query);
                var result = JsonSerializer.Deserialize<GitHubApiResponse>(apiResponse);
                return result?.Items ?? [];
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve top GitHub repositories from GitHub Api.", ex);
            }
        }
    }
}
