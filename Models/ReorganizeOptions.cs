namespace ReorganizeBookmarks.Models;

public sealed class ReorganizeOptions
{
    /// <summary>
    /// Place the domain folders inside folders named after the first character of the domain ("A", "B", ..., "0-9", "Other").
    /// </summary>
    public bool GroupDomainsIntoAlphanumericFolders { get; init; }

    /// <summary>
    /// Place the bookmarks of each domain folder inside folders named after the first character of the bookmark title ("A", "B", ..., "0-9", "Other").
    /// </summary>
    public bool GroupBookmarksIntoAlphanumericFolders { get; init; }
}
