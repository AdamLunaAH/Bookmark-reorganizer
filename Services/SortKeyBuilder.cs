namespace ReorganizeBookmarks.Services;

public static class SortKeyBuilder
{
    /// <summary>
    /// Builds a lowercase key where "%20" and "-" count as spaces, so links that use them in place of a space sort naturally.
    /// The text that is written to the output file is never changed, only the ordering is.
    /// </summary>
    public static string BuildSortKey(string text)
    {
        return text
            .Replace("%20", " ", StringComparison.Ordinal)
            .Replace('-', ' ')
            .ToLowerInvariant();
    }
}
