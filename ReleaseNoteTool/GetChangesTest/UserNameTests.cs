using Alteridem.GetChanges;

namespace GetChangesTest;

internal class UserNameTests
{
    [TestCase("Siddhesh Bhojane (Sr. Software Engineer | Full-Stack Developer | React, Angular, .Net, Vue)", "Siddhesh Bhojane")]
    [TestCase("Jane Doe | Azure MVP", "Jane Doe")]
    [TestCase("Sergiu-Daniel Petrache", "Sergiu-Daniel Petrache")]
    [TestCase("Nurullah Türkoğlu", "Nurullah Türkoğlu")]
    [TestCase("(nobody)", "(nobody)")]
    public void CleanNameKeepsOnlyTheName(string name, string expected)
    {
        Assert.That(UserName.CleanName(name), Is.EqualTo(expected));
    }

    [Test]
    public void CleanNameKeepsNull()
    {
        Assert.That(UserName.CleanName(null!), Is.Null);
    }

    [Test]
    public void EqualEntriesAreStoredOnce()
    {
        var names = new HashSet<UserName>
        {
            new() { Login = "a", Name = "A", HtmlUrl = "u" },
            new() { Login = "a", Name = "A", HtmlUrl = "u" },
        };
        Assert.That(names, Has.Count.EqualTo(1));
    }
}
