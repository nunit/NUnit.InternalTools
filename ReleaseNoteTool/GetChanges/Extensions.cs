using System.Linq;
using Octokit;

namespace Alteridem.GetChanges;

public static class Extensions
{
    public static bool LabelExist(this Issue issue, string labelName)
    {
        return issue.Labels.FirstOrDefault(l => l.Name == labelName) != null;
    }

    public static bool LabelStartsWith(this IssuePrItem issue, string labelName)
    {
        return issue.Labels.FirstOrDefault(l => l.StartsWith(labelName)) != null;
    }

    /// <summary>
    /// IssueId is either not labeled with closed: or is labeled with closed:done
    /// </summary>
    public static bool ClosedDone(this Issue issue)
    {
        var label = issue.Labels.FirstOrDefault(l => l.Name.StartsWith("closed:"));
        return label == null || label.Name.EndsWith("done");
    }

    /// <summary>
    /// Escapes &lt; and &gt; so markdown doesn't read them as HTML, except inside `code spans`,
    /// where markdown shows entities literally. An unmatched backtick doesn't start a code span.
    /// </summary>
    public static string EscapeAngleBrackets(this string text)
    {
        var parts = text.Split('`');
        for (int i = 0; i < parts.Length; i++)
        {
            bool inCodeSpan = i % 2 == 1 && i < parts.Length - 1;
            if (!inCodeSpan)
                parts[i] = parts[i].Replace("<", "&lt;").Replace(">", "&gt;");
        }
        return string.Join('`', parts);
    }
}