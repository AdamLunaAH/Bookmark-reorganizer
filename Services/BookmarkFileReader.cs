using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using ReorganizeBookmarks.Models;

namespace ReorganizeBookmarks.Services;

public sealed record LoadedBookmarkFiles(
    List<Bookmark> AllBookmarks,
    string FileHeader,
    string FavouritesBarFolderAttributes,
    string FavouritesBarFolderTitle);

public static partial class BookmarkFileReader
{
    private const string FolderListStartMarker = "<DL><p>";
    private const string ToolbarFolderAttribute = "PERSONAL_TOOLBAR_FOLDER=\"true\"";
    private const string DefaultFavouritesBarTitle = "Favourites bar";

    private const string DefaultFileHeader =
        "<!DOCTYPE NETSCAPE-Bookmark-file-1>\n" +
        "<META HTTP-EQUIV=\"Content-Type\" CONTENT=\"text/html; charset=UTF-8\">\n" +
        "<TITLE>Bookmarks</TITLE>\n" +
        "<H1>Bookmarks</H1>\n" +
        FolderListStartMarker;

    [GeneratedRegex(@"<DT><H3\b([^>]*?)PERSONAL_TOOLBAR_FOLDER=""true""([^>]*)>([^<]*)</H3>", RegexOptions.IgnoreCase)]
    private static partial Regex ToolbarFolderRegex();

    /// <summary>
    /// Reads every file (UTF-8) and pools their bookmarks. The header comes from the first file and the toolbar folder
    /// attributes/title from the first file that has one, so the browser still shows the result on its bookmarks toolbar.
    /// </summary>
    public static LoadedBookmarkFiles ReadFiles(IReadOnlyList<string> bookmarkFilePaths)
    {
        List<string> fileContents = bookmarkFilePaths
            .Select(path => File.ReadAllText(path, Encoding.UTF8))
            .ToList();

        List<Bookmark> allBookmarks = fileContents
            .SelectMany(BookmarkExtractor.ExtractBookmarks)
            .ToList();

        string fileHeader = ExtractFileHeader(fileContents[0]);

        string favouritesBarAttributes = ToolbarFolderAttribute;
        string favouritesBarTitle = DefaultFavouritesBarTitle;

        foreach (string content in fileContents)
        {
            Match toolbarMatch = ToolbarFolderRegex().Match(content);
            if (toolbarMatch.Success)
            {
                favouritesBarAttributes = (toolbarMatch.Groups[1].Value + ToolbarFolderAttribute + toolbarMatch.Groups[2].Value).Trim();
                favouritesBarTitle = WebUtility.HtmlDecode(toolbarMatch.Groups[3].Value);
                break;
            }
        }

        return new LoadedBookmarkFiles(allBookmarks, fileHeader, favouritesBarAttributes, favouritesBarTitle);
    }

    private static string ExtractFileHeader(string firstFileContent)
    {
        int folderListStartIndex = firstFileContent.IndexOf(FolderListStartMarker, StringComparison.OrdinalIgnoreCase);

        return folderListStartIndex < 0
            ? DefaultFileHeader
            : firstFileContent[..(folderListStartIndex + FolderListStartMarker.Length)];
    }
}
