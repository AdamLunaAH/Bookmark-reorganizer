using System.Net;

namespace ReorganizeBookmarks.Services;

public static class DomainExtractor
{
    public const string FallbackDomainName = "other";

    // Common short second-level labels, so "example.co.uk" is not collapsed into "co.uk".
    private static readonly HashSet<string> ShortSecondLevelLabels = new(StringComparer.Ordinal)
    {
        "co", "com", "org", "net", "gov", "ac", "edu"
    };

    /// <summary>
    /// Returns the folder-worthy domain of a link: "sub.example.com" becomes "example.com".
    /// Links that are not http(s) are grouped by their scheme name ("file", "edge", ...).
    /// </summary>
    public static string GetRegistrableDomain(string url)
    {
        string decodedUrl = WebUtility.HtmlDecode(url).Trim();

        if (!Uri.TryCreate(decodedUrl, UriKind.Absolute, out Uri? parsedUri))
        {
            return FallbackDomainName;
        }

        string scheme = parsedUri.Scheme.ToLowerInvariant();
        if (scheme != Uri.UriSchemeHttp && scheme != Uri.UriSchemeHttps)
        {
            return string.IsNullOrEmpty(scheme) ? FallbackDomainName : scheme;
        }

        string host = parsedUri.Host.ToLowerInvariant();
        if (host.Length == 0)
        {
            return FallbackDomainName;
        }

        if (IPAddress.TryParse(host.Trim('[', ']'), out _))
        {
            return host;
        }

        string[] labels = host.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (labels.Length <= 2)
        {
            return host;
        }

        int labelsToKeep = ShortSecondLevelLabels.Contains(labels[^2]) ? 3 : 2;
        return string.Join('.', labels[^labelsToKeep..]);
    }
}
