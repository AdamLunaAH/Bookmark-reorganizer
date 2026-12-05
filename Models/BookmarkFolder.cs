namespace ReorganizeBookmarks.Models;

public sealed class BookmarkFolder
{
    public BookmarkFolder(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public List<Bookmark> Bookmarks { get; } = new();

    public List<BookmarkFolder> Subfolders { get; } = new();

    /// <summary>
    /// Earliest add date of every bookmark in this folder, including nested folders. 0 when no bookmark has a date.
    /// </summary>
    public long GetEarliestAddDateUnixSeconds()
    {
        IEnumerable<long> ownDates = Bookmarks
            .Where(bookmark => bookmark.AddDateUnixSeconds.HasValue)
            .Select(bookmark => bookmark.AddDateUnixSeconds!.Value);

        IEnumerable<long> nestedDates = Subfolders
            .Select(subfolder => subfolder.GetEarliestAddDateUnixSeconds())
            .Where(date => date > 0);

        List<long> allDates = ownDates.Concat(nestedDates).ToList();
        return allDates.Count == 0 ? 0 : allDates.Min();
    }
}
