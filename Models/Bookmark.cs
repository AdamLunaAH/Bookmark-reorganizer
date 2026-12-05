namespace ReorganizeBookmarks.Models;

/// <summary>
/// A single bookmark. The original markup is kept verbatim so title, icon and dates are never altered.
/// </summary>
public sealed record Bookmark(string OriginalMarkup, string Url, string Title, long? AddDateUnixSeconds);
