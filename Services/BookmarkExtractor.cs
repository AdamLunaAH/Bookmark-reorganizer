using System.Globalization;
using System.Text.RegularExpressions;
using ReorganizeBookmarks.Models;

namespace ReorganizeBookmarks.Services;

/// <summary>
/// Pulls bookmark entries out of Netscape Bookmark File content. A regex is used instead of an HTML parser
/// because the format is not well-formed HTML (unclosed tags, etc). Old folder headers are ignored this way.
/// </summary>
public static partial class BookmarkExtractor
{
    [GeneratedRegex(@"<DT><A\b[^>]*>.*?</A>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex BookmarkEntryRegex();

    [GeneratedRegex(@"HREF=""([^""]*)""", RegexOptions.IgnoreCase)]
    private static partial Regex HrefAttributeRegex();

    [GeneratedRegex(@"<A\b[^>]*>(.*?)</A>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex BookmarkTitleRegex();

    [GeneratedRegex(@"ADD_DATE=""(\d+)""", RegexOptions.IgnoreCase)]
    private static partial Regex AddDateAttributeRegex();

    public static List<Bookmark> ExtractBookmarks(string bookmarkFileContent)
    {
        List<Bookmark> bookmarks = new();

        foreach (Match entryMatch in BookmarkEntryRegex().Matches(bookmarkFileContent))
        {
            string originalMarkup = entryMatch.Value;

            Match hrefMatch = HrefAttributeRegex().Match(originalMarkup);
            string url = hrefMatch.Success ? hrefMatch.Groups[1].Value : string.Empty;

            Match titleMatch = BookmarkTitleRegex().Match(originalMarkup);
            string title = titleMatch.Success ? titleMatch.Groups[1].Value : string.Empty;

            Match addDateMatch = AddDateAttributeRegex().Match(originalMarkup);
            long? addDateUnixSeconds = addDateMatch.Success
                && long.TryParse(addDateMatch.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out long parsedAddDate)
                    ? parsedAddDate
                    : null;

            bookmarks.Add(new Bookmark(originalMarkup, url, title, addDateUnixSeconds));
        }

        return bookmarks;
    }
}
