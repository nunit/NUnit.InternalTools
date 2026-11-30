using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Alteridem.GetChanges
{
    /// <summary>
    /// A simple class for communicating with GitHub
    /// </summary>
    internal class GitHubApi
    {
        private readonly GitHubClient _github;
        private readonly string _organization;
        private readonly string _repository;
        private readonly HttpClient httpClient;

        /// <summary>
        /// Constructs a class for talking to GitHub
        /// </summary>
        /// <param name="organization">The organization you are interested in</param>
        /// <param name="repository">The repository within an organization</param>
        public GitHubApi(string organization, string repository)
        {
            _organization = organization;
            _repository = repository;
            _github = new GitHubClient(new Octokit.ProductHeaderValue("Alteridem.GetChangeset"))
            {
                Credentials = new Credentials(Secrets.Token)
            };
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("token", Secrets.Token);
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Alteridem.GetChangeset");
        }

        public async Task<IReadOnlyList<Milestone>> GetOpenMilestones()
        {
            var request = new MilestoneRequest
            {
                State = ItemStateFilter.Open,
                SortProperty = MilestoneSort.DueDate,
                SortDirection = SortDirection.Descending
            };
            try
            {
                return await _github.Issue.Milestone.GetAllForRepository(_organization, _repository, request);
            }
            catch (Octokit.AuthorizationException ex)
            {
                Console.Error.WriteLine("Authorization failed. Please check your GitHub token or permissions.");
                Console.Error.WriteLine($"Details: {ex.Message}");
                // Depending on the application's requirements, you might want to re-throw,
                // return an empty list, or prompt the user for a new token.
                // For now, we'll just return an empty list.
                throw;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Failed to get milestones for repository, {0}", ex.Message);
                throw;
            }
        }

        public async Task<IReadOnlyList<Issue>> GetClosedIssuesForMilestone(Milestone milestone)
        {
            var request = new RepositoryIssueRequest
            {
                State = ItemStateFilter.Closed,
                SortProperty = IssueSort.Created,
                SortDirection = SortDirection.Descending,
                Milestone = milestone.Number.ToString()
            };
            try
            {
                return await _github.Issue.GetAllForRepository(_organization, _repository, request);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Failed to get issues for repository, {0}", ex.Message);
            }

            return new List<Issue>();
        }

        /// <summary>
        /// Actually gets either pull requests or issues by id
        /// </summary>
        public async Task<Issue> GetIssueOrPulLRequest(int id)
        {
            try
            {
                var pr = await _github.Issue.Get(_organization, _repository, id);
                return pr;

            }
            catch (ApiException e)
            {
                Console.Error.WriteLine($"Could not get Id={id}, exception: {e}");
                throw;
            }
        }

        public async Task<User> GetUser(string login)
        {
            try
            {
                var user = await _github.User.Get(login);
                return user;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"User {login} not found. {e}");
                return null;
            }
        }

        public async Task<HashSet<User>> GetCommentersAsync(int issueNumber)
        {
            var comments = await _github.Issue.Comment.GetAllForIssue(_organization, _repository, issueNumber);
            return comments
                .Select(comment => comment.User)
                .Where(user => !IsBot(user.Login))
                .ToHashSet(); // Unique list of commenters, excluding bots
        }

        /// <summary>
        /// Gets the [!IMPORTANT] note from an issue's body or comments
        /// </summary>
        public async Task<string> GetImportantNoteAsync(int issueNumber, string issueBody)
        {
            // First check the issue body
            var note = IssuePrItem.ExtractImportantNote(issueBody);
            if (!string.IsNullOrEmpty(note))
                return note;

            // Then check comments
            var comments = await _github.Issue.Comment.GetAllForIssue(_organization, _repository, issueNumber);
            foreach (var comment in comments)
            {
                note = IssuePrItem.ExtractImportantNote(comment.Body);
                if (!string.IsNullOrEmpty(note))
                    return note;
            }

            return null;
        }

        /// <summary>
        /// Checks if a user login belongs to a bot account
        /// </summary>
        private static bool IsBot(string login)
        {
            if (string.IsNullOrEmpty(login)) return false;
            return login.Contains("[bot]", StringComparison.OrdinalIgnoreCase) ||
                   login.StartsWith("app/", StringComparison.OrdinalIgnoreCase) ||
                   login.Equals("dependabot", StringComparison.OrdinalIgnoreCase) ||
                   login.Equals("copilot", StringComparison.OrdinalIgnoreCase) ||
                   login.Contains("copilot", StringComparison.OrdinalIgnoreCase) ||
                   login.EndsWith("-bot", StringComparison.OrdinalIgnoreCase);
        }


        /// <summary>
        /// Finds the merged pull requests that fixed an issue: the PR that closed it, and the PRs
        /// GitHub links as closing it (the Development sidebar, "Fixes #n" keywords).
        /// PRs that only mention the issue are ignored, since they are often test or refactoring PRs.
        /// </summary>
        /// <param name="issueNumber">The issue number</param>
        /// <returns>The merged PR numbers, the PR that closed the issue first. Empty when none is linked.</returns>
        internal async Task<List<int>> FindMergedPullRequests(int issueNumber)
        {
            var query = @"
                query($owner: String!, $repo: String!, $issueNumber: Int!) {
                    repository(owner: $owner, name: $repo) {
                        issue(number: $issueNumber) {
                            timelineItems(last: 10, itemTypes: [CLOSED_EVENT]) {
                                nodes {
                                    ... on ClosedEvent {
                                        closer { ... on PullRequest { number merged } }
                                    }
                                }
                            }
                            closedByPullRequestsReferences(first: 25, includeClosedPrs: true) {
                                nodes { number merged }
                            }
                        }
                    }
                }";

            var requestBody = new
            {
                query,
                variables = new
                {
                    owner = _organization,
                    repo = _repository,
                    issueNumber
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await httpClient.PostAsync("https://api.github.com/graphql", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"GraphQL request failed for issue {issueNumber}: {response.StatusCode}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (root.TryGetProperty("errors", out var errors))
            {
                throw new InvalidOperationException($"GraphQL errors for issue {issueNumber}: {errors}");
            }

            var issueElement = root
                .GetProperty("data")
                .GetProperty("repository")
                .GetProperty("issue");

            var closers = issueElement.GetProperty("timelineItems").GetProperty("nodes").EnumerateArray()
                .Where(n => n.TryGetProperty("closer", out var c) && c.ValueKind == JsonValueKind.Object)
                .Select(n => n.GetProperty("closer"));
            var linked = issueElement.GetProperty("closedByPullRequestsReferences").GetProperty("nodes").EnumerateArray();

            return closers.Concat(linked)
                .Where(pr => pr.TryGetProperty("merged", out var merged) && merged.GetBoolean())
                .Select(pr => pr.GetProperty("number").GetInt32())
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Gets the effective author of a PR. If the PR was authored by a bot (e.g., Copilot),
        /// this returns the human who triggered the bot or merged the PR.
        /// </summary>
        /// <param name="prNumber">The PR number</param>
        /// <returns>A tuple of (login, name, htmlUrl) for the effective author</returns>
        internal async Task<(string Login, string Name, string HtmlUrl, bool IsBot)> GetEffectivePrAuthor(int prNumber)
        {
            var query = @"
                query($owner: String!, $repo: String!, $prNumber: Int!) {
                    repository(owner: $owner, name: $repo) {
                        pullRequest(number: $prNumber) {
                            author {
                                login
                                ... on User {
                                    name
                                    url
                                }
                                ... on Bot {
                                    url
                                }
                            }
                            mergedBy {
                                login
                                ... on User {
                                    name
                                    url
                                }
                            }
                            comments(first: 20) {
                                nodes {
                                    author {
                                        login
                                        ... on User {
                                            name
                                            url
                                        }
                                    }
                                    body
                                }
                            }
                        }
                    }
                }";

            var requestBody = new
            {
                query,
                variables = new
                {
                    owner = _organization,
                    repo = _repository,
                    prNumber
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await httpClient.PostAsync("https://api.github.com/graphql", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.Error.WriteLine($"GraphQL request failed for PR {prNumber}: {response.StatusCode}");
                return (null, null, null, false);
            }

            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (root.TryGetProperty("errors", out var errors))
            {
                Console.Error.WriteLine($"GraphQL errors for PR {prNumber}: {errors}");
                return (null, null, null, false);
            }

            var pr = root
                .GetProperty("data")
                .GetProperty("repository")
                .GetProperty("pullRequest");

            // Get author info
            var author = pr.GetProperty("author");
            var authorLogin = author.TryGetProperty("login", out var loginProp) ? loginProp.GetString() : null;
            var authorName = author.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : null;
            var authorUrl = author.TryGetProperty("url", out var urlProp) ? urlProp.GetString() : null;

            // Check if author is a bot
            bool isBot = IsBot(authorLogin);

            if (!isBot)
            {
                return (authorLogin, authorName, authorUrl, false);
            }

            // It's a bot - try to find who triggered it from comments
            if (pr.TryGetProperty("comments", out var comments) &&
                comments.TryGetProperty("nodes", out var commentNodes))
            {
                foreach (var comment in commentNodes.EnumerateArray())
                {
                    if (comment.TryGetProperty("body", out var bodyProp))
                    {
                        var body = bodyProp.GetString() ?? "";
                        // Look for @copilot mentions which indicate who triggered the bot
                        if (body.Contains("@copilot", StringComparison.OrdinalIgnoreCase))
                        {
                            if (comment.TryGetProperty("author", out var commentAuthor))
                            {
                                var triggerLogin = commentAuthor.TryGetProperty("login", out var tl) ? tl.GetString() : null;
                                var triggerName = commentAuthor.TryGetProperty("name", out var tn) ? tn.GetString() : null;
                                var triggerUrl = commentAuthor.TryGetProperty("url", out var tu) ? tu.GetString() : null;

                                if (!string.IsNullOrEmpty(triggerLogin))
                                {
                                    return (triggerLogin, triggerName, triggerUrl, true);
                                }
                            }
                        }
                    }
                }
            }

            // Fall back to mergedBy
            if (pr.TryGetProperty("mergedBy", out var mergedBy) && mergedBy.ValueKind != JsonValueKind.Null)
            {
                var mergerLogin = mergedBy.TryGetProperty("login", out var ml) ? ml.GetString() : null;
                var mergerName = mergedBy.TryGetProperty("name", out var mn) ? mn.GetString() : null;
                var mergerUrl = mergedBy.TryGetProperty("url", out var mu) ? mu.GetString() : null;

                if (!string.IsNullOrEmpty(mergerLogin))
                {
                    return (mergerLogin, mergerName, mergerUrl, true);
                }
            }

            // Last resort - return the bot info
            return (authorLogin, authorName, authorUrl, true);
        }
    }
}
