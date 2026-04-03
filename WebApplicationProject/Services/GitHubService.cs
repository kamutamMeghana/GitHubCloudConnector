using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using WebApplicationProject.Models;
using Microsoft.Extensions.Options;

namespace WebApplicationProject.Services
{
    public interface IGitHubService
    {
        Task<IEnumerable<GitHubRepo>> GetUserRepositoriesAsync();
        Task<IEnumerable<GitHubIssue>> GetRepoIssuesAsync(string owner, string repo);
        Task<GitHubIssue> CreateIssueAsync(CreateGitHubIssueRequest request);
        Task<IEnumerable<GitHubCommit>> GetRepoCommitsAsync(string owner, string repo);
        Task<GitHubPullRequest> CreatePullRequestAsync(CreateGitHubPullRequestRequest request);
    }

    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _httpClient;
        private readonly GitHubSettings _settings;
        private readonly JsonSerializerOptions _jsonOptions;

        public GitHubService(HttpClient httpClient, IOptions<GitHubSettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", _settings.UserAgent);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.PersonalAccessToken);

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<IEnumerable<GitHubRepo>> GetUserRepositoriesAsync()
        {
            var response = await _httpClient.GetAsync("user/repos");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<GitHubRepo>>(content, _jsonOptions) ?? Enumerable.Empty<GitHubRepo>();
        }

        public async Task<IEnumerable<GitHubIssue>> GetRepoIssuesAsync(string owner, string repo)
        {
            var response = await _httpClient.GetAsync($"repos/{owner}/{repo}/issues");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<GitHubIssue>>(content, _jsonOptions) ?? Enumerable.Empty<GitHubIssue>();
        }

        public async Task<GitHubIssue> CreateIssueAsync(CreateGitHubIssueRequest request)
        {
            var issueData = new { title = request.Title, body = request.Body };
            var json = JsonSerializer.Serialize(issueData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"repos/{request.Owner}/{request.Repo}/issues", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<GitHubIssue>(responseContent, _jsonOptions) ?? new GitHubIssue();
        }

        public async Task<IEnumerable<GitHubCommit>> GetRepoCommitsAsync(string owner, string repo)
        {
            var response = await _httpClient.GetAsync($"repos/{owner}/{repo}/commits");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<GitHubCommit>>(content, _jsonOptions) ?? Enumerable.Empty<GitHubCommit>();
        }

        public async Task<GitHubPullRequest> CreatePullRequestAsync(CreateGitHubPullRequestRequest request)
        {
            var prData = new { title = request.Title, head = request.Head, @base = request.Base, body = request.Body };
            var json = JsonSerializer.Serialize(prData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"repos/{request.Owner}/{request.Repo}/pulls", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<GitHubPullRequest>(responseContent, _jsonOptions) ?? new GitHubPullRequest();
        }
    }
}
