using System.Net;

namespace ReorganizeBookmarks.Services;

/// <summary>
/// Decides which alphanumeric folder ("A".."Z", "0-9" or "Other") a piece of text belongs in.
/// Only ASCII letters and digits get their own folder; everything else (internationalized names, punycode, symbols) goes to "Other".
/// </summary>
public static class AlphanumericFolderNamer
{
    public const string DigitsFolderName = "0-9";
    public const string OtherFolderName = "Other";

    private const string PunycodePrefix = "xn--";

    public static string GetFolderNameForDomain(string domain)
    {
        bool isInternationalizedDomain = domain.StartsWith(PunycodePrefix, StringComparison.OrdinalIgnoreCase)
            || domain.Any(character => character > 127);

        if (isInternationalizedDomain)
        {
            return OtherFolderName;
        }

        return GetFolderNameForFirstCharacter(domain);
    }

    /// <summary>
    /// Files a bookmark by the first character of its title. Titles that start with a symbol, emoji, non-ASCII letter or nothing go to "Other".
    /// </summary>
    public static string GetFolderNameForBookmarkTitle(string title)
    {
        return GetFolderNameForFirstCharacter(WebUtility.HtmlDecode(title).TrimStart());
    }

    /// <summary>
    /// Sort rank so folders come out as "0-9", "A".."Z", "Other".
    /// </summary>
    public static int GetFolderOrderRank(string folderName)
    {
        if (folderName == DigitsFolderName)
        {
            return 0;
        }

        return folderName == OtherFolderName ? 2 : 1;
    }

    private static string GetFolderNameForFirstCharacter(string text)
    {
        if (text.Length == 0)
        {
            return OtherFolderName;
        }

        char firstCharacter = char.ToUpperInvariant(text[0]);

        if (firstCharacter is >= 'A' and <= 'Z')
        {
            return firstCharacter.ToString();
        }

        return firstCharacter is >= '0' and <= '9' ? DigitsFolderName : OtherFolderName;
    }
}
