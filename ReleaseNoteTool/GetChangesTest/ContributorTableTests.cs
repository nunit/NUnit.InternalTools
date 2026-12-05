using Alteridem.GetChanges;

namespace GetChangesTest;

internal class ContributorTableTests
{
    private static PullRequestCredit Pr(int number, string nick, string name) => new() { Number = number, AuthorNick = nick, Author = name };

    [Test]
    public void CountsIssuesAndDistinctPrsPerAuthor_MostIssuesFirst()
    {
        var issues = new List<List<PullRequestCredit>>
        {
            new() { Pr(10, "bob", "Bob") },
            new() { Pr(10, "bob", "Bob") },             // same PR fixes a second issue
            new() { Pr(11, "bob", "Bob"), Pr(12, "al", "Al") },
            new() { Pr(13, "al", "") },                 // no name known: name from another credit
            new() { Pr(14, "cy", "") },                 // no name at all: nick
            new(),                                      // issue without PR is not counted
        };

        var table = Program.GenerateContributorTable(issues);

        Assert.That(table, Is.EqualTo(
            "| Contributor                   | Issues | PRs   |\n" +
            "|-------------------------------|--------|-------|\n" +
            "| [Bob](https://github.com/bob) | 3      | 2     |\n" +
            "| [Al](https://github.com/al)   | 2      | 2     |\n" +
            "| [cy](https://github.com/cy)   | 1      | 1     |\n" +
            "| **Total**                     | **5**  | **5** |\n"));
    }

    [Test]
    public void EscapesPipesInNames()
    {
        var table = Program.GenerateContributorTable([[Pr(1, "x", "A | B")]]);
        Assert.That(table, Does.Contain("[A \\| B](https://github.com/x)"));
    }

    [Test]
    public void EmptyWhenNoIssueHasAPr()
    {
        Assert.That(Program.GenerateContributorTable([[], []]), Is.Empty);
    }
}
