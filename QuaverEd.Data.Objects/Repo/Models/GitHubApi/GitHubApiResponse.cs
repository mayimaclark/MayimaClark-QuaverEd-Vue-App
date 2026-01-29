using System.Text.Json.Serialization;

namespace QuaverEd.Data.Objects.Repo.Models.GitHubApi
{
    public class GitHubApiResponse
    {

        [JsonPropertyName("items")]
        public List<GitHubRepo>? Items { get; set; }
        [JsonPropertyName("total_count")]
        public int TotalCount { get; set; }
        [JsonPropertyName("incomplete_results")]
        public bool IncompleteResults { get; set; }
    }
}
