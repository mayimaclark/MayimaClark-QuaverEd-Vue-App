using Microsoft.AspNetCore.Mvc;
using QuaverEd_App.Server.Core.Repo;

namespace QuaverEd_App.Server.Controllers.Repo
{
    [ApiController]
    [Route("api/[controller]")]
    public class RepoController(IRepoManager repoManager) : ControllerBase
    {
        private readonly IRepoManager _repoManager = repoManager ?? throw new ArgumentNullException(nameof(repoManager));

        [HttpPatch("top-repos")]
        public async Task<IActionResult> GetAndUpdateLatestTopRepositoriesAsync()
        {
            var repositories = await _repoManager.GetAndUpdateLatestTopRepositoriesAsync();
            return Ok(repositories);
        }
    }
}
