using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Octokit;

namespace Alteridem.GetChanges;

internal class Loader(Options options)
{
    public GitHubApi Github { get; } = new(options.Organization, options.Repository);
    public Milestone Milestone { get; private set; }

    public IssuesPrList IssuePrItemList { get; set; } = new();

    internal async Task LoadMilestone()
    {
        Console.Out.WriteLine($"Loading milestone '{options.Milestone}'...");
        var milestones = await Github.GetOpenMilestones();
        Milestone = milestones.FirstOrDefault(m => m.Title == options.Milestone);
        if (Milestone != null)
            Console.Out.WriteLine($"Found milestone: {Milestone.Title} (#{Milestone.Number})");
    }

    /// <summary>
    /// Require LoadMilestone to be called first
    /// </summary>
    /// <returns></returns>
    internal async Task LoadIssues()
    {
        if (Milestone == null)
        {
            Console.Error.WriteLine("Error: Milestone not found");
            return;
        }
        Console.Out.WriteLine("Loading issues from GitHub...");
        // The issues API also returns pull requests assigned to the milestone; they are not issues.
        // Issues closed as not planned were not fixed. Issues labeled is:fix (framework) are follow-up
        // fixes of a bug or feature that has its own issue, so they are not listed either.
        var issues = (await Github.GetClosedIssuesForMilestone(Milestone))
            .Where(i => i.PullRequest == null)
            .Where(i => i.StateReason?.Value != ItemStateReason.NotPlanned)
            .Where(i => !i.LabelExist("is:fix"))
            .ToList();
        Console.Out.WriteLine($"Found {issues.Count} closed issues in milestone");

        int processed = 0;
        foreach (var issue in issues)
        {
            try
            {
                var issuePr = await LoadIssueWithPr(issue);
                IssuePrItemList.Add(issuePr);
                processed++;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing issue #{issue.Number}: {ex.Message}");
                Environment.ExitCode = 2;
            }
        }
        Console.Out.WriteLine($"Successfully loaded {IssuePrItemList.Items.Count} of {issues.Count} issues");
    }
    internal async Task<IssuePrItem> LoadIssueWithPr(Issue issue)
    {
        var commenters = await Github.GetCommentersAsync(issue.Number);
        var issuePr = new IssuePrItem(issue)
        {
            Commenters = commenters,
            IssueId = issue.Number
        };
        foreach (var prNumber in await Github.FindMergedPullRequests(issue.Number))
        {
            var pr = await Github.GetIssueOrPulLRequest(prNumber);
            // Get effective author (resolves bot authors to the human who triggered/merged)
            var (login, name, url, _) = await Github.GetEffectivePrAuthor(prNumber);
            issuePr.PullRequests.Add(new PullRequestCredit
            {
                Number = prNumber,
                AuthorNick = login ?? pr.User.Login,
                Author = UserName.CleanName(name) ?? login ?? pr.User.Login,
                AuthorUrl = url ?? pr.User.HtmlUrl,
                Commenters = await Github.GetCommentersAsync(prNumber)
            });
        }

        // For breaking changes, fetch the [!IMPORTANT] note from body or comments
        Console.Out.WriteLine($"  Issue #{issue.Number} labels: [{string.Join(", ", issuePr.Labels)}]");
        if (issuePr.LabelStartsWith("Breaking"))
        {
            Console.Out.WriteLine($"  Issue #{issue.Number} IS a breaking change, fetching IMPORTANT note...");
            issuePr.ImportantNote = await Github.GetImportantNoteAsync(issue.Number, issue.Body);
            Console.Out.WriteLine($"  Issue #{issue.Number} ImportantNote: {(string.IsNullOrEmpty(issuePr.ImportantNote) ? "(empty)" : issuePr.ImportantNote)}");
        }

        return issuePr;
    }

    /// <summary>
    /// Require LoadIssues to be called first
    /// </summary>
    /// <returns></returns>
    //public async Task LoadUserNames()
    //{
    //    MoveUsers();
    //    foreach (var user in IssuePrItemList.Users)
    //    {
    //        var userDetail = await Github.GetUser(user.Login);
    //        IssuePrItemList.UserNames.Add(new UserName {Login=user.Login,Name=userDetail.Name, HtmlUrl = userDetail.HtmlUrl});
    //    }
    //}

    /// <summary>
    /// Picks up all users from the issues and moves them to the user list
    /// The issue reporter, the PR author, and all commenters
    /// </summary>
    private void MoveUsers()
    {
        foreach (var issue in IssuePrItemList.Items)
        {
            // Add reporter
            var user = IssuePrItemList.Users.FirstOrDefault(u => u.Login == issue.Issue.User.Login);
            if (user == null)
            {
                IssuePrItemList.Users.Add(issue.Issue.User);
            }
            // Add effective PR authors (already resolved from bot to human if applicable)
            // Add to UserNames directly since we already have the info from GraphQL
            foreach (var pr in issue.PullRequests)
            {
                if (IssuePrItemList.UserNames.All(u => u.Login != pr.AuthorNick))
                {
                    IssuePrItemList.UserNames.Add(new UserName
                    {
                        Login = pr.AuthorNick,
                        Name = pr.Author,
                        HtmlUrl = pr.AuthorUrl
                    });
                }
            }
            // Add issue and PR commenters
            foreach (var commenter in issue.Commenters.Concat(issue.PullRequests.SelectMany(p => p.Commenters)))
            {
                if (IssuePrItemList.Users.All(u => u.Login != commenter.Login))
                {
                    IssuePrItemList.Users.Add(commenter);
                }
            }
        }
    }

    private const string CacheFilePath = "UserNameCache.json";

    /// <summary>
    /// Require LoadIssues to be called first
    /// </summary>
    /// <returns></returns>
    public async Task LoadUserNames()
    {
        Console.Out.WriteLine("Loading user information...");

        // Load cached usernames from file
        await LoadCacheAsync();
        Console.Out.WriteLine($"  Loaded {IssuePrItemList.UserNames.Count} users from cache");

        // The PR credits get the author's name from the PR query; a cached name wins, so a name corrected
        // in the cache is used everywhere
        foreach (var credit in IssuePrItemList.Items.SelectMany(i => i.PullRequests))
        {
            var cached = IssuePrItemList.UserNames.FirstOrDefault(u => u.Login == credit.AuthorNick);
            if (!string.IsNullOrEmpty(cached?.Name))
                credit.Author = cached.Name;
        }

        // Ensure users are moved
        MoveUsers();

        // Find users not in cache
        var usersToFetch = IssuePrItemList.Users
            .Where(user => IssuePrItemList.UserNames.All(cached => cached.Login != user.Login))
            .ToList();

        if (usersToFetch.Count > 0)
        {
            Console.Out.WriteLine($"  Fetching {usersToFetch.Count} users from GitHub...");
            int fetched = 0;
            // Fetch missing users from GitHub
            foreach (var user in usersToFetch)
            {
                var userDetail = await Github.GetUser(user.Login);
                IssuePrItemList.UserNames.Add(new UserName
                {
                    Login = user.Login,
                    Name = UserName.CleanName(userDetail?.Name) ?? user.Login,
                    HtmlUrl = userDetail?.HtmlUrl??""
                });
                fetched++;
                Console.Out.Write($"\r  Fetching users: {fetched}/{usersToFetch.Count}");
            }
            Console.Out.WriteLine();
        }

        // Save updated cache to file
        await SaveCacheAsync();
        Console.Out.WriteLine($"  Total users: {IssuePrItemList.UserNames.Count}");
    }

    private async Task LoadCacheAsync()
    {
        if (File.Exists(CacheFilePath))
        {
            var json = await File.ReadAllTextAsync(CacheFilePath);
            var cachedUsers = JsonSerializer.Deserialize<HashSet<UserName>>(json);

            if (cachedUsers != null)
            {
                foreach (var user in cachedUsers)
                {
                    user.Name = UserName.CleanName(user.Name);
                    IssuePrItemList.UserNames.Add(user);
                }
            }
        }
    }

    private async Task SaveCacheAsync()
    {
        var json = JsonSerializer.Serialize(IssuePrItemList.UserNames);
        await File.WriteAllTextAsync(CacheFilePath, json);
    }
}