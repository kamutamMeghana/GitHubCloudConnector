namespace WebApplicationProject.Models
{
    public class GitHubSettings
    {
        public string PersonalAccessToken { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
    }

    public class GitHubRepo
    {
        public string Name { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class GitHubIssue
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
    }

    public class CreateGitHubIssueRequest
    {
        public string Owner { get; set; } = string.Empty;
        public string Repo { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
    public class GitHubPullRequest
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string Title { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string HtmlUrl { get; set; } = string.Empty;
    }

    public class GitHubCommit
    {
        public string Sha { get; set; } = string.Empty;
        public CommitInfo Commit { get; set; } = new();
        public string HtmlUrl { get; set; } = string.Empty;
    }

    public class CommitInfo
    {
        public string Message { get; set; } = string.Empty;
        public AuthorInfo Author { get; set; } = new();
    }

    public class AuthorInfo
    {
        public string Name { get; set; } = string.Empty;
        public System.DateTime Date { get; set; }
    }

    public class CreateGitHubPullRequestRequest
    {
        public string Owner { get; set; } = string.Empty;
        public string Repo { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Head { get; set; } = string.Empty; // branch name
        public string Base { get; set; } = "main";      // branch name
        public string Body { get; set; } = string.Empty;
    }
}
