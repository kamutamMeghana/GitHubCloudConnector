using Microsoft.AspNetCore.Mvc;
using WebApplicationProject.Models;
using WebApplicationProject.Services;

namespace WebApplicationProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("repos")]
        public async Task<IActionResult> GetRepositories()
        {
            try
            {
                var repos = await _gitHubService.GetUserRepositoriesAsync();
                return Ok(repos);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error calling GitHub API", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        [HttpGet("issues/{owner}/{repo}")]
        public async Task<IActionResult> GetIssues(string owner, string repo)
        {
            try
            {
                var issues = await _gitHubService.GetRepoIssuesAsync(owner, repo);
                return Ok(issues);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error calling GitHub API", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        [HttpPost("create-issue")]
        public async Task<IActionResult> CreateIssue([FromBody] CreateGitHubIssueRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Owner) || string.IsNullOrWhiteSpace(request.Repo) || string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { message = "Missing required fields (Owner, Repo, Title)" });
            }

            try
            {
                var issue = await _gitHubService.CreateIssueAsync(request);
                return Created(issue.HtmlUrl, issue);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error calling GitHub API", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        [HttpGet("commits/{owner}/{repo}")]
        public async Task<IActionResult> GetCommits(string owner, string repo)
        {
            try
            {
                var commits = await _gitHubService.GetRepoCommitsAsync(owner, repo);
                return Ok(commits);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error calling GitHub API", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }

        [HttpPost("create-pull-request")]
        public async Task<IActionResult> CreatePullRequest([FromBody] CreateGitHubPullRequestRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Owner) || string.IsNullOrWhiteSpace(request.Repo) || 
                string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Head) || string.IsNullOrWhiteSpace(request.Base))
            {
                return BadRequest(new { message = "Missing required fields (Owner, Repo, Title, Head, Base)" });
            }

            try
            {
                var pr = await _gitHubService.CreatePullRequestAsync(request);
                return Created(pr.HtmlUrl, pr);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = "Error calling GitHub API", details = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", details = ex.Message });
            }
        }
    }
}
