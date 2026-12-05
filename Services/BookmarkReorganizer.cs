using ReorganizeBookmarks.Models;

namespace ReorganizeBookmarks.Services;

public static class BookmarkReorganizer
{
    /// <summary>
    /// Removes duplicate links (case-insensitive, first occurrence wins), groups the rest by domain and sorts everything.
    /// The returned folder holds the new structure and is meant to be wrapped in the toolbar ("Favourites bar") folder.
    /// </summary>
    public static ReorganizeResult Reorganize(
        IReadOnlyList<Bookmark> allBookmarks,
        string favouritesBarFolderTitle,
        ReorganizeOptions options)
    {
        List<Bookmark> uniqueBookmarks = RemoveDuplicatesByUrl(allBookmarks);

        Dictionary<string, List<Bookmark>> bookmarksByDomain = GroupByDomain(uniqueBookmarks);

        List<BookmarkFolder> domainFolders = bookmarksByDomain
            .OrderBy(domainGroup => SortKeyBuilder.BuildSortKey(domainGroup.Key), StringComparer.Ordinal)
            .Select(domainGroup => BuildDomainFolder(domainGroup.Key, domainGroup.Value, options))
            .ToList();

        BookmarkFolder favouritesBarFolder = new(favouritesBarFolderTitle);

        if (options.GroupDomainsIntoAlphanumericFolders)
        {
            favouritesBarFolder.Subfolders.AddRange(GroupDomainFoldersIntoAlphanumericFolders(domainFolders));
        }
        else
        {
            favouritesBarFolder.Subfolders.AddRange(domainFolders);
        }

        return new ReorganizeResult(
            favouritesBarFolder,
            TotalBookmarksFound: allBookmarks.Count,
            DuplicatesRemoved: allBookmarks.Count - uniqueBookmarks.Count,
            UniqueBookmarkCount: uniqueBookmarks.Count,
            DomainFolderCount: domainFolders.Count);
    }

    private static List<Bookmark> RemoveDuplicatesByUrl(IReadOnlyList<Bookmark> allBookmarks)
    {
        HashSet<string> alreadySeenUrls = new(StringComparer.OrdinalIgnoreCase);
        List<Bookmark> uniqueBookmarks = new();

        foreach (Bookmark bookmark in allBookmarks)
        {
            if (alreadySeenUrls.Add(bookmark.Url))
            {
                uniqueBookmarks.Add(bookmark);
            }
        }

        return uniqueBookmarks;
    }

    private static Dictionary<string, List<Bookmark>> GroupByDomain(List<Bookmark> bookmarks)
    {
        Dictionary<string, List<Bookmark>> bookmarksByDomain = new(StringComparer.Ordinal);

        foreach (Bookmark bookmark in bookmarks)
        {
            string domain = DomainExtractor.GetRegistrableDomain(bookmark.Url);

            if (!bookmarksByDomain.TryGetValue(domain, out List<Bookmark>? domainBookmarks))
            {
                domainBookmarks = new List<Bookmark>();
                bookmarksByDomain[domain] = domainBookmarks;
            }

            domainBookmarks.Add(bookmark);
        }

        return bookmarksByDomain;
    }

    private static BookmarkFolder BuildDomainFolder(string domain, List<Bookmark> domainBookmarks, ReorganizeOptions options)
    {
        List<Bookmark> sortedBookmarks = domainBookmarks
            .OrderBy(bookmark => SortKeyBuilder.BuildSortKey(bookmark.Url), StringComparer.Ordinal)
            .ToList();

        BookmarkFolder domainFolder = new(domain);

        if (options.GroupBookmarksIntoAlphanumericFolders)
        {
            domainFolder.Subfolders.AddRange(GroupBookmarksIntoAlphanumericFolders(sortedBookmarks));
        }
        else
        {
            domainFolder.Bookmarks.AddRange(sortedBookmarks);
        }

        return domainFolder;
    }

    private static List<BookmarkFolder> GroupBookmarksIntoAlphanumericFolders(List<Bookmark> sortedBookmarks)
    {
        return sortedBookmarks
            .GroupBy(bookmark => AlphanumericFolderNamer.GetFolderNameForBookmarkTitle(bookmark.Title))
            .OrderBy(group => AlphanumericFolderNamer.GetFolderOrderRank(group.Key))
            .ThenBy(group => group.Key, StringComparer.Ordinal)
            .Select(group =>
            {
                BookmarkFolder alphanumericFolder = new(group.Key);
                alphanumericFolder.Bookmarks.AddRange(group);
                return alphanumericFolder;
            })
            .ToList();
    }

    private static List<BookmarkFolder> GroupDomainFoldersIntoAlphanumericFolders(List<BookmarkFolder> sortedDomainFolders)
    {
        return sortedDomainFolders
            .GroupBy(domainFolder => AlphanumericFolderNamer.GetFolderNameForDomain(domainFolder.Title))
            .OrderBy(group => AlphanumericFolderNamer.GetFolderOrderRank(group.Key))
            .ThenBy(group => group.Key, StringComparer.Ordinal)
            .Select(group =>
            {
                BookmarkFolder alphanumericFolder = new(group.Key);
                alphanumericFolder.Subfolders.AddRange(group);
                return alphanumericFolder;
            })
            .ToList();
    }
}
