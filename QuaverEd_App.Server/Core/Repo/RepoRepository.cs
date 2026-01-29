using MySql.Data.MySqlClient;
using QuaverEd.Data.Objects.Repo.Models;
using System.Data;

namespace QuaverEd_App.Server.Core.Repo
{
    public class RepoRepository : IRepoRepository
    {
        private const string connectionString = "Server=localhost;User ID=root;Password=password;";

        public async Task<IEnumerable<GitHubRepo>> GetTopRepositoriesAsync()
        {
            try
            {
                var repos = new List<GitHubRepo>();
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                var command = new MySqlCommand(getTopRepositoriesSql, connection);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        //account for potentially null fields like description
                        var descriptionIdx = reader.GetOrdinal("Name");
                        var description = !reader.IsDBNull(descriptionIdx) ? reader.GetFieldValue<string?>(descriptionIdx) : null;
                        var owner = reader.GetFieldValue<string?>("OwnerUserName");

                        repos.Add(new GitHubRepo
                        {
                            PrimaryId = reader.GetFieldValue<int>("PrimaryId"),
                            RepositoryId = reader.GetFieldValue<int>("RepositoryId"),
                            Name = reader.GetFieldValue<string?>("Name"),
                            Owner = new Owner() { Login = owner },
                            Description = description,
                            HtmlUrl = reader.GetFieldValue<string?>("HtmlUrl"),
                            StargazersCount = reader.GetFieldValue<int>("StargazersCount"),
                            CreatedDate = reader.GetFieldValue<DateTime>("CreatedDate"),
                            LastPushDate = reader.GetFieldValue<DateTime>("LastPushedDate")
                        });
                    }
                }
                return repos;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve latest top GitHub repositories.", ex);
            }
        }

        public async Task UpsertLatestTopRepositoriesAsync(IEnumerable<GitHubRepo> latestTopRepos)
        {
            try
            {
                if (latestTopRepos.Any())
                {
                    using var connection = new MySqlConnection(connectionString);
                    await connection.OpenAsync();
                    //confirm database schema and table exist prior to upsert
                    await CreateDbResourceIfNotExistAsync(connection);

                    foreach (var topRepo in latestTopRepos)
                    {
                        //upsert each repository with specific params
                        using var command = new MySqlCommand(upsertTopRepositorySql, connection);
                        command.Parameters.AddWithValue("@PrimaryId", GetUpsertFieldValue(topRepo.PrimaryId));
                        command.Parameters.AddWithValue("@RepositoryId", GetUpsertFieldValue(topRepo.RepositoryId));
                        command.Parameters.AddWithValue("@Name", GetUpsertFieldValue(topRepo.Name));
                        command.Parameters.AddWithValue("@OwnerUserName", GetUpsertFieldValue(topRepo.Owner?.Login));
                        command.Parameters.AddWithValue("@Description", GetUpsertFieldValue(topRepo.Description));
                        command.Parameters.AddWithValue("@HtmlUrl", GetUpsertFieldValue(topRepo.HtmlUrl));
                        command.Parameters.AddWithValue("@StargazersCount", GetUpsertFieldValue(topRepo.StargazersCount));
                        command.Parameters.AddWithValue("@CreatedDate", GetUpsertFieldValue(topRepo.CreatedDate));
                        command.Parameters.AddWithValue("@LastPushedDate", GetUpsertFieldValue(topRepo.LastPushDate));
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to upsert latest top GitHub repositories.", ex);
            }
        }

        private static object GetUpsertFieldValue(object? field)
        {
            return field as object ?? DBNull.Value;
        }

        private static async Task CreateDbResourceIfNotExistAsync(MySqlConnection connection)
        {
            try
            {
                using var command = new MySqlCommand(createSchemaAndTableIfNotExistsSql, connection);
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create database resource.", ex);
            }
        }

        #region Stored Procedures
        private const string createSchemaAndTableIfNotExistsSql = @"
            CREATE SCHEMA IF NOT EXISTS github;
            DROP TABLE IF EXISTS github.top_repositories;
            CREATE TABLE IF NOT EXISTS github.top_repositories (
                PrimaryId INT AUTO_INCREMENT PRIMARY KEY,
                RepositoryId INT,
                Name VARCHAR(255),
                OwnerUserName VARCHAR(255),
                Description VARCHAR(500),
                HtmlUrl VARCHAR(255),
                StargazersCount INT,
                CreatedDate DATETIME,
                LastPushedDate DATETIME
            );
        ";
        private const string getTopRepositoriesSql = @"
            SELECT PrimaryId,
                RepositoryId,
                Name,
                OwnerUserName,
                Description,
                HtmlUrl,
                StargazersCount,
                CreatedDate,
                LastPushedDate
            FROM github.top_repositories
            ORDER BY StargazersCount DESC
            LIMIT 100;
        ";
        private const string upsertTopRepositorySql = @"
            INSERT INTO github.top_repositories (PrimaryId, RepositoryId, Name, OwnerUserName, Description, HtmlUrl, StargazersCount, CreatedDate, LastPushedDate)
            VALUES(@PrimaryId, @RepositoryId, @Name, @OwnerUserName, @Description, @HtmlUrl, @StargazersCount, @CreatedDate, @LastPushedDate)
            ON DUPLICATE KEY UPDATE
            RepositoryId = @RepositoryId,
            Name = @Name,
            OwnerUserName = @OwnerUserName,
            Description = @Description,
            HtmlUrl = @HtmlUrl,
            CreatedDate = @CreatedDate,
            LastPushedDate = @LastPushedDate,
            StargazersCount = @StargazersCount;
        ";
        #endregion
    }
}
