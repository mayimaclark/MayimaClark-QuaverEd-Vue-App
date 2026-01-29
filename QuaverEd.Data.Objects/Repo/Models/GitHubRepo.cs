using System.Text.Json.Serialization;

namespace QuaverEd.Data.Objects.Repo.Models
{
    public class GitHubRepo
    {
        public int PrimaryId { get; set; }
        [JsonPropertyName("id")]
        public int RepositoryId { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("owner")]
        public Owner? Owner { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("html_url")]
        public string? HtmlUrl { get; set; }
        [JsonPropertyName("stargazers_count")]
        public int StargazersCount { get; set; }
        [JsonPropertyName("created_at")]
        public DateTime CreatedDate { get; set; }
        [JsonPropertyName("pushed_at")]
        public DateTime LastPushDate { get; set; }
    }
}
