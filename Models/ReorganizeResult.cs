namespace ReorganizeBookmarks.Models;

public sealed record ReorganizeResult(
    BookmarkFolder FavouritesBarFolder,
    int TotalBookmarksFound,
    int DuplicatesRemoved,
    int UniqueBookmarkCount,
    int DomainFolderCount);
