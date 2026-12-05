using ReorganizeBookmarks;
using ReorganizeBookmarks.Models;
using ReorganizeBookmarks.Services;

class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0 || args.Any(argument => argument is "-h" or "--help" or "/?"))
        {
            Console.WriteLine(CommandLineArguments.UsageText);
            return args.Length == 0 ? 1 : 0;
        }

        CommandLineArguments? commandLineArguments = CommandLineArguments.Parse(args, out string? errorMessage);
        if (commandLineArguments is null)
        {
            Console.Error.WriteLine($"Error: {errorMessage}\n");
            Console.Error.WriteLine(CommandLineArguments.UsageText);
            return 1;
        }

        try
        {
            LoadedBookmarkFiles loadedFiles = BookmarkFileReader.ReadFiles(commandLineArguments.InputFilePaths);

            ReorganizeResult result = BookmarkReorganizer.Reorganize(
                loadedFiles.AllBookmarks,
                loadedFiles.FavouritesBarFolderTitle,
                commandLineArguments.Options);

            Console.WriteLine(
                $"Found {result.TotalBookmarksFound} bookmarks across {commandLineArguments.InputFilePaths.Count} file(s), " +
                $"{result.DuplicatesRemoved} duplicate(s) removed, {result.UniqueBookmarkCount} unique");

            BookmarkFileWriter.WriteFile(commandLineArguments.OutputFilePath, loadedFiles, result.FavouritesBarFolder);

            Console.WriteLine($"Wrote {result.DomainFolderCount} domain folders to {commandLineArguments.OutputFilePath}");
            return 0;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {exception.Message}");
            return 1;
        }
    }
}
