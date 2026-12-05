using ReorganizeBookmarks.Models;

namespace ReorganizeBookmarks;

/// <summary>
/// Parses the command line: reorganize_bookmarks &lt;input1.html&gt; [input2.html ...] &lt;output.html&gt; [options]
/// </summary>
public sealed record CommandLineArguments(
    List<string> InputFilePaths,
    string OutputFilePath,
    ReorganizeOptions Options)
{
    public const string GroupDomainsOption = "--group-domains";
    public const string GroupBookmarksOption = "--group-bookmarks";

    public static string UsageText =>
        "Usage: reorganize_bookmarks <input1.html> [input2.html ...] <output.html> [options]\n" +
        "\n" +
        "Pools every bookmark from the input file(s) and re-splits them into one folder per domain.\n" +
        "The last path is the output file; all earlier paths are inputs (duplicate links are removed).\n" +
        "\n" +
        "Options:\n" +
        $"  {GroupDomainsOption}     Put the domain folders inside alphanumeric folders (0-9, A-Z, Other).\n" +
        $"  {GroupBookmarksOption}   Put the bookmarks of each domain inside alphanumeric folders by title (0-9, A-Z, Other).\n" +
        "  -h, --help           Show this help.";

    /// <summary>
    /// Returns null (with an error message) when the arguments are invalid.
    /// </summary>
    public static CommandLineArguments? Parse(string[] arguments, out string? errorMessage)
    {
        errorMessage = null;
        List<string> filePaths = new();
        bool groupDomains = false;
        bool groupBookmarks = false;

        foreach (string argument in arguments)
        {
            if (argument.Equals(GroupDomainsOption, StringComparison.OrdinalIgnoreCase))
            {
                groupDomains = true;
            }
            else if (argument.Equals(GroupBookmarksOption, StringComparison.OrdinalIgnoreCase))
            {
                groupBookmarks = true;
            }
            else if (argument.StartsWith("--", StringComparison.Ordinal))
            {
                errorMessage = $"Unknown option: {argument}";
                return null;
            }
            else
            {
                filePaths.Add(argument);
            }
        }

        if (filePaths.Count < 2)
        {
            errorMessage = "At least one input file and one output file are required.";
            return null;
        }

        string outputFilePath = filePaths[^1];
        List<string> inputFilePaths = filePaths.GetRange(0, filePaths.Count - 1);

        bool outputOverwritesAnInput = inputFilePaths.Any(inputPath =>
            Path.GetFullPath(inputPath).Equals(Path.GetFullPath(outputFilePath), StringComparison.OrdinalIgnoreCase));
        if (outputOverwritesAnInput)
        {
            errorMessage = "The output file must not be one of the input files.";
            return null;
        }

        ReorganizeOptions options = new()
        {
            GroupDomainsIntoAlphanumericFolders = groupDomains,
            GroupBookmarksIntoAlphanumericFolders = groupBookmarks
        };

        return new CommandLineArguments(inputFilePaths, outputFilePath, options);
    }
}
