using System;
using System.Text.RegularExpressions;

public static class TaskTextFormatter
{
    private const string LiteralStyle = "<color=#9BDCF8><mspace=0.58em>";
    private const string CommandHighlight = "<mark=#2A5C734D>";

    // Keep existing TMP tags and verbatim spans intact while scanning author markup.
    private static readonly Regex Markup = new Regex(
        @"<noparse>[\s\S]*?</noparse>|</?[a-z][^<>\r\n]*>|" +
        @"^```\r?\n(?<command>[^`\r\n]+)\r?\n```(?=\r?$)|" +
        @"(?<!`)`(?<literal>[^`\r\n]+)`(?!`)|" +
        @"(?<!\*)\*\*(?<label>(?:[^`*<>\r\n]|`[^`\r\n]+`)+)\*\*(?!\*)",
        RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);

    public static string Format(string text)
    {
        if (string.IsNullOrEmpty(text) || (text.IndexOf('`') < 0 && text.IndexOf('*') < 0))
            return text;

        return Markup.Replace(text, FormatMatch);
    }

    private static string FormatMatch(Match match)
    {
        Group label = match.Groups["label"];
        if (label.Success && !string.IsNullOrWhiteSpace(label.Value))
            return $"<b>{Format(label.Value)}</b>";

        Group command = match.Groups["command"];
        string literal = command.Success ? command.Value : match.Groups["literal"].Value;
        if (string.IsNullOrWhiteSpace(literal) ||
            literal.IndexOf("</noparse>", StringComparison.OrdinalIgnoreCase) >= 0)
            return match.Value;

        string styled = $"{LiteralStyle}<noparse>{literal}</noparse></mspace></color>";
        return command.Success ? $"{CommandHighlight}{styled}</mark>" : styled;
    }
}
