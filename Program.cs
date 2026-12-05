using System.Text;
using System.Text.RegularExpressions;

class Program
{
    // Short 2nd-level domains commonly used in bookmarks
    static readonly HashSet<string> Short2ndLevel =
        new(StringComparer.OrdinalIgnoreCase) { "co", "com", "org", "net", "gov", "ac", "edu" };
    // Regular expression to match bookmark entries
    static readonly Regex BookmarkRe = new(
        @"<DT><A\b[^>]*>.*?</A>",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);
    // Regular expression to extract the HREF attribute from a bookmark entry
    static readonly Regex HrefRe = new(
        @"HREF=""([^""]*)""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    // Regular expression to extract the ADD_DATE attribute from a bookmark entry
    static readonly Regex AddDateRe = new(
        @"ADD_DATE=""(\d+)""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Regular expression to match the PERSONAL_TOOLBAR_FOLDER H3 element
    static readonly Regex ToolbarFolderRe = new(
        @"<DT><H3\b([^>]*?)PERSONAL_TOOLBAR_FOLDER=""true""([^>]*)>([^<]*)</H3>",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Extract the registrable domain from a URL
    static string RegistrableDomain(string href)
    {
        // Attempt to parse the URL
        if (!Uri.TryCreate(href, UriKind.Absolute, out var uri))
            return "other";

        // Only consider HTTP and HTTPS URLs for domain extraction
        string scheme = uri.Scheme.ToLowerInvariant();
        if (scheme != "http" && scheme != "https")
            return string.IsNullOrEmpty(scheme) ? "other" : scheme;

        // Convert the host to lowercase and split it into labels
        string host = uri.Host.ToLowerInvariant();
        string[] labels = host.Split('.').Where(l => l.Length > 0).ToArray();

        // Handle cases where the host has only one or two labels
        if (labels.Length <= 2)
            return host;
        if (Short2ndLevel.Contains(labels[^2]))
            return string.Join(".", labels[^3..]);
        return string.Join(".", labels[^2..]);
    }

    // Generate a sort key for a bookmark string by normalizing spaces and hyphens
    static string SortKey(string s) =>
        s.Replace("%20", " ").Replace("-", " ").ToLowerInvariant();

    // Entry point of the program
    static void Main(string[] args)
    {
        // Validate command-line arguments
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: reorganize_bookmarks <input1.html> [input2.html ...] <output.html>");
            Environment.Exit(1);
        }

        // Separate the input file paths and the output file path
        string[] srcPaths = args[..^1];
        string dstPath = args[^1];

        // Read the contents of all input files into memory
        var contents = srcPaths.Select(p => File.ReadAllText(p, Encoding.UTF8)).ToList();

        // Collect bookmarks from all files, deduplicating by URL
        // and keep track of the total number of raw bookmarks found
        var allBookmarks = new List<string>();
        var seenHrefs = new HashSet<string>();
        int totalRaw = 0;

        // Extract bookmarks from each file, deduplicating by URL
        foreach (var content in contents)
        {
            // Find all bookmark tags in the current file
            var matches = BookmarkRe.Matches(content);
            // Update the total count of raw bookmarks found
            totalRaw += matches.Count;
            // Iterate over each bookmark match and add it if it's not a duplicate
            foreach (Match bm in matches)
            {
                // Extract the href attribute from the bookmark tag
                var hm = HrefRe.Match(bm.Value);
                // Normalize the href to lowercase for deduplication purposes
                string href = hm.Success ? hm.Groups[1].Value.ToLowerInvariant() : "";
                // Add the bookmark if its href hasn't been seen before
                if (seenHrefs.Add(href))
                    allBookmarks.Add(bm.Value);
            }
        }

        // Print a summary of the bookmark extraction results
        Console.WriteLine($"Found {totalRaw} bookmarks across {srcPaths.Length} file(s), " +
                          $"{totalRaw - allBookmarks.Count} duplicate(s) removed, {allBookmarks.Count} unique");

        // Group bookmarks by domain
        var buckets = new Dictionary<string, List<string>>();
        // Group bookmarks by their registrable domain
        foreach (var tag in allBookmarks)
        {
            // Extract the href attribute from the bookmark tag
            var hm = HrefRe.Match(tag);
            // Normalize the href to lowercase for consistent domain extraction
            string href = hm.Success ? hm.Groups[1].Value : "";
            string domain = RegistrableDomain(href);
            // Add the bookmark to the appropriate domain bucket
            if (!buckets.TryGetValue(domain, out var list))
            // Create a new list for this domain if it doesn't exist
                buckets[domain] = list = new List<string>();
            list.Add(tag);
        }

        // Sort bookmarks within each domain by URL
        foreach (var list in buckets.Values)
            // Sort each list of bookmarks by their URL within the domain
            list.Sort((a, b) =>
            {
                // Extract the href attributes from both bookmark tags for comparison
                var am = HrefRe.Match(a);
                var an = am.Success ? am.Groups[1].Value : "";
                var bm = HrefRe.Match(b);
                // Extract the href attribute from the second bookmark tag for comparison
                return string.Compare(
                    am.Success ? SortKey(am.Groups[1].Value) : "",
                    bm.Success ? SortKey(bm.Groups[1].Value) : "",
                    StringComparison.Ordinal);
            });

        // Sort the domains alphabetically using the SortKey function
        var sortedDomains = buckets.Keys.OrderBy(SortKey).ToList();

        // Grab the file header up to and including the opening <DL><p>
        string firstContent = contents[0];
        // Find the index of the opening <DL><p> tag to separate the header from the rest of the content
        int dlIdx = firstContent.IndexOf("<DL><p>", StringComparison.OrdinalIgnoreCase);
        // Extract the header portion of the content up to and including the <DL><p> tag
        string header = firstContent[..(dlIdx + "<DL><p>".Length)];

        // Find the original toolbar folder to preserve its title and attributes
        string favBarAttrs = "";
        // Initialize variables to store the attributes and title of the original toolbar folder
        string favBarTitle = "Favourites bar";
        // Loop through the contents to find the toolbar folder and extract its attributes and title
        foreach (var content in contents)
        {
            // Attempt to match the toolbar folder using the regular expression
            var m = ToolbarFolderRe.Match(content);
            // If the match is successful, extract the attributes and title
            if (m.Success)
            {
                favBarAttrs = (m.Groups[1].Value + @"PERSONAL_TOOLBAR_FOLDER=""true""" + m.Groups[2].Value).Trim();
                favBarTitle = m.Groups[3].Value;
                break;
            }
        }

        // Initialize the list of lines that will make up the reorganized bookmarks file
        var lines = new List<string>
        {
            $"    <DT><H3 {favBarAttrs}>{favBarTitle}</H3>",
            "    <DL><p>"
        };

        // Loop through each sorted domain and add its bookmarks to the reorganized file
        foreach (var domain in sortedDomains)
        {
            // Retrieve the list of bookmark tags for the current domain
            var tags = buckets[domain];
            // Extract the ADD_DATE values from the bookmark tags to determine the earliest date
            var dates = tags
                .Select(t => AddDateRe.Match(t))
                .Where(m => m.Success)
                .Select(m => long.Parse(m.Groups[1].Value))
                .ToList();
            // Determine the earliest ADD_DATE value among the bookmarks for the current domain
            long earliest = dates.Count > 0 ? dates.Min() : 0;

            // Add the domain folder with the earliest ADD_DATE and LAST_MODIFIED attributes
            lines.Add($"        <DT><H3 ADD_DATE=\"{earliest}\" LAST_MODIFIED=\"{earliest}\">{domain}</H3>");
            // Add the bookmarks for the current domain within the domain folder
            lines.Add("        <DL><p>");
            // Add each bookmark tag for the current domain, indented for readability
            lines.AddRange(tags.Select(t => $"            {t}"));
            // Close the domain folder after adding all its bookmarks
            lines.Add("        </DL><p>");
        }

        // Close the main bookmarks list
        lines.Add("    </DL><p>");
        // Add the closing tag for the overall bookmarks list
        lines.Add("</DL><p>");

        // Write the reorganized bookmarks to the destination file
        File.WriteAllText(dstPath, header + "\n" + string.Join("\n", lines) + "\n", Encoding.UTF8);
        // Print a summary of the operation to the console
        Console.WriteLine($"Wrote {sortedDomains.Count} domain folders to {dstPath}");
    }
}
