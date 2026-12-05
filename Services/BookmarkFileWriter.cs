using System.Text;
using ReorganizeBookmarks.Models;

namespace ReorganizeBookmarks.Services;

public static class BookmarkFileWriter
{
    private const string IndentationUnit = "    ";

    public static void WriteFile(
        string outputPath,
        LoadedBookmarkFiles sourceInformation,
        BookmarkFolder favouritesBarFolder)
    {
        StringBuilder output = new();
        output.Append(sourceInformation.FileHeader).Append('\n');

        string favouritesBarHeading = $"<DT><H3 {sourceInformation.FavouritesBarFolderAttributes}>{EscapeFolderTitle(favouritesBarFolder.Title)}</H3>";
        AppendFolder(output, favouritesBarHeading, favouritesBarFolder, depth: 1);

        output.Append("</DL><p>\n");

        // UTF8Encoding(false) avoids writing a byte-order mark, which some browsers' importers dislike.
        File.WriteAllText(outputPath, output.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static void AppendFolder(StringBuilder output, string folderHeading, BookmarkFolder folder, int depth)
    {
        string indentation = BuildIndentation(depth);

        output.Append(indentation).Append(folderHeading).Append('\n');
        output.Append(indentation).Append("<DL><p>\n");

        foreach (BookmarkFolder subfolder in folder.Subfolders)
        {
            long earliestAddDate = subfolder.GetEarliestAddDateUnixSeconds();
            string subfolderHeading =
                $"<DT><H3 ADD_DATE=\"{earliestAddDate}\" LAST_MODIFIED=\"{earliestAddDate}\">{EscapeFolderTitle(subfolder.Title)}</H3>";
            AppendFolder(output, subfolderHeading, subfolder, depth + 1);
        }

        string bookmarkIndentation = BuildIndentation(depth + 1);
        foreach (Bookmark bookmark in folder.Bookmarks)
        {
            output.Append(bookmarkIndentation).Append(bookmark.OriginalMarkup).Append('\n');
        }

        output.Append(indentation).Append("</DL><p>\n");
    }

    // Only the characters that matter in HTML text; WebUtility.HtmlEncode would also turn every non-ASCII letter into a numeric entity.
    private static string EscapeFolderTitle(string title)
    {
        return title
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal);
    }

    private static string BuildIndentation(int depth)
    {
        return string.Concat(Enumerable.Repeat(IndentationUnit, depth));
    }
}
