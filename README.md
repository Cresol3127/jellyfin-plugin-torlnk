# Jellyfin Torrent Downloader

A Jellyfin plugin for Torlink torrent search, torrent downloads, and automatic
media-library import. Signed-in users can search and submit downloads; download
management remains administrator-only.

## Requirements

- Jellyfin 10.11.x
- .NET 9
- Torlink (`torlnk`) available on the Jellyfin server's `PATH`

## Build

```sh
dotnet build Jellyfin.Plugin.TorrentDownloader.sln --configuration Release
```

Configure download and import locations in the plugin settings. Only download
content you are legally permitted to obtain.
