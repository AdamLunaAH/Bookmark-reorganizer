# Bookmark reorganizer

## Basic Functions

- multiple bookmark-files input
- Pools every bookmark in the file/files together, no matter which old folder it lived in (toolbar root, subfolders, nested subfolders, etc).
- Groups the pooled bookmarks by domain (`wikipedia.com`, `youtube.com`, ...), merging subdomains like `www.` and `m.` into the same folder.
- Creates one new folder per domain, sorted alphabetically.
- Sorts the bookmarks inside each domain folder alphabetically by URL.
- Wraps all the new domain folders inside a single "Favourites bar" folder, so the result still shows up on the browser's bookmarks toolbar.

## Expanded functions

- Option to sort the domains in Alphanumeric folders (with an extra folder for other domains (Internationalized domain name, etc )) ex. folder "A" for domains that start with "A". Within the folder the domains should be sorted in Alphanumeric order
- Option to sort the bookmarks in the domain folder in Alphanumeric-folders (and a folder for non-Alphanumeric bookmarks within the domain).
- Option to remove language options that are included in the bookmark link, so it default to the default language when visiting the site, ex. "/en-us/", "/en/", etc.

## Usage

```powershell
dotnet run -- <input1.html> [input2.html ...] <output.html> [--group-domains] [--group-bookmarks]

dotnet run testfiles/test.html testfiles/output.html --group-domains --group-bookmarks
```

- `--group-domains` puts the domain folders inside alphanumeric folders (`0-9`, `A`–`Z`, `Other`; internationalized domains go in `Other`).
- `--group-bookmarks` puts the bookmarks of each domain inside alphanumeric folders, based on the first character of the bookmark title (symbols, emoji and non-ASCII titles go in `Other`). Bookmarks stay sorted by URL within each folder.
- Removing language options from links is not implemented yet.

## Coding notes

- Variables and functions should have descriptive names, even if they can be quite long.
- The code can be split into different functions and new files. It is encouraged.
- The bookmark reorganizer will later be expanded to a include a GUI. The option that are considered are WinUI 3, WPF, and/or MAUI for desktop and Blazor and/or Angular for the web.
- It does not need to copy anything from the python version. It could be completely made from scratch. And it probably would be easier than trying to make some kind of conversion.
