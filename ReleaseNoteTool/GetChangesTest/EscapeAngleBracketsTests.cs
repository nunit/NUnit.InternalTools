using Alteridem.GetChanges;

namespace GetChangesTest;

internal class EscapeAngleBracketsTests
{
    [TestCase("Add a generic EqualityAdapter<T>", "Add a generic EqualityAdapter&lt;T&gt;")]
    [TestCase("`Is.EqualTo` fails for `IEquatable<T>` types", "`Is.EqualTo` fails for `IEquatable<T>` types")]
    [TestCase("List<T> and `List<T>`", "List&lt;T&gt; and `List<T>`")]
    [TestCase("Unmatched ` before List<T>", "Unmatched ` before List&lt;T&gt;")]
    [TestCase("`a` then ` and <b>", "`a` then ` and &lt;b&gt;")]
    public void EscapesOnlyOutsideCodeSpans(string title, string expected)
    {
        Assert.That(title.EscapeAngleBrackets(), Is.EqualTo(expected));
    }
}
