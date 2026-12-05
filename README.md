# reorganize_bookmarks (C# version)

C# port of the Python bookmark reorganizer. Takes one or more browser bookmarks exports (Netscape Bookmark File format) and rebuilds the file so every bookmark is grouped into one folder per website.

## What it does

Identical behaviour to the Python version:

1. Pools **every** bookmark from all input files, discarding all old folders.
2. Groups bookmarks by registrable domain (`wikipedia.com`, `youtube.com`, …), merging subdomains like `www.` and `m.` into the same folder.
3. Creates one new folder per domain, sorted alphabetically.
4. Sorts the bookmarks inside each domain folder alphabetically by URL.
5. Wraps everything in a single "Favourites bar" folder (toolbar-marked), preserving the original toolbar folder title.
6. Deduplicates across multiple input files — the first occurrence of each URL wins.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Build

```powershell
cd Bookmark_reorganizer
dotnet build -c Release
```

Or publish as a self-contained executable:

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

## Usage

```powershell
dotnet run -- <input1.html> [input2.html ...] <output.html>
```

Or after building, run the compiled binary directly:

```powershell
reorganize_bookmarks <input1.html> [input2.html ...] <output.html>
```

Examples:

```powershell
dotnet run -- favourites_18_07_2026.html favourites_fixed.html
dotnet run -- chrome_bookmarks.html firefox_bookmarks.html merged_fixed.html
```

Then import `<output.html>` into your browser (e.g. Firefox: Bookmarks → Manage Bookmarks → Import and Backup → Import Bookmarks from HTML).

The program prints how many bookmarks it found, how many duplicates were removed, and how many domain folders it wrote.
