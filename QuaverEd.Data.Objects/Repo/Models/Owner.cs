using System.Text.Json.Serialization;

namespace QuaverEd.Data.Objects.Repo.Models
{
    public class Owner
    {
        [JsonPropertyName("login")]
        public string? Login { get; set; }
    }
}
