# GitHub Cloud Connector

A simple .NET Core Web API that connects to GitHub using Personal Access Token (PAT).

## Features
- **Authentication**: Uses GitHub Personal Access Token (PAT) for API calls.
- **Get Repositories**: Fetch list of repositories for the authenticated user.
- **List Issues**: List issues for a specific repository.
- **Create Issue**: Create a new issue in a specific repository.
- **List Commits**: Fetch recent commits from a repository.
- **Create Pull Request**: (Bonus) Programmatically create pull requests.

## Setup Instructions

### 1. Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher.
- A GitHub Personal Access Token (PAT). [How to create a PAT](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens).
    - Required scopes: `repo` (to read/write issues and view private repos).

### 2. Configuration
Open `appsettings.json` and update the `GitHub` section with your token:
```json
"GitHub": {
  "PersonalAccessToken": "your_token_here",
  "BaseUrl": "https://api.github.com/",
  "UserAgent": "GitHubCloudConnector"
}
```
*Note: For production, use Environment Variables or Secret Manager to store secrets.*

### 3. Run the Project
Navigate to the project folder and run:
```bash
dotnet run
```
The API will be available at `http://localhost:5000` (or as configured in your launch settings). You can access Swagger UI at `http://localhost:5000/swagger`.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/GitHub/repos` | List repositories for the authenticated user. |
| GET | `/api/GitHub/issues/{owner}/{repo}` | List issues for a repository. |
| POST | `/api/GitHub/create-issue` | Create a new issue. |
| GET | `/api/GitHub/commits/{owner}/{repo}` | List recent commits. |
| POST | `/api/GitHub/create-pull-request` | Create a new pull request. |

### Create Issue Request Body
```json
{
  "owner": "username",
  "repo": "repository-name",
  "title": "Issue Title",
  "body": "Detailed description of the issue."
}
```

## Tech Stack
- **Framework**: ASP.NET Core 8.0
- **API**: GitHub REST API
- **Client**: `IHttpClientFactory` for efficient HTTP requests.
- **Serialization**: `System.Text.Json` with snake_case naming policy for direct API mapping.

## Code Quality
- Modular architecture with Services and Controllers.
- Centralized configuration using `IOptions` pattern.
- Error handling for API failures and invalid inputs.
- Clean and readable code following C# naming conventions.
