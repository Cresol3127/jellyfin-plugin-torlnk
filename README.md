# Jellyfin Torlink Plugin

Search torrents with Torlink, queue downloads from Jellyfin, and automatically
import completed media into a library. Signed-in users can search and submit
downloads; download management and plugin settings are administrator-only.

Here, `torlnk` refers to the Torlink command-line project by baairon:
[github.com/baairon/torlink](https://github.com/baairon/torlink). It is an
external dependency and must be available on Jellyfin's `PATH`.

![Torrent Search page](docs/screenshots/torrent-search.png)

![Torrent Downloader settings](docs/screenshots/plugin-settings.png)

*UI previews showing the plugin pages and available settings.*

## Requirements

- Jellyfin Server 10.11.x
- .NET 9 SDK to build from source
- Torlink CLI installed on the Jellyfin host, with `torlnk` available on `PATH`
- Writable staging and media-library directories for the Jellyfin service user

## Install

### Build and install manually

1. Install the requirements above and clone this repository. On a host with
   Node.js 22 and npm, install the Torlink CLI with:

   ```sh
   npm install --global torlnk@1.9.0
   ```

   Confirm `torlnk` is on the `PATH` used by the Jellyfin service.
2. Build the plugin:

   ```sh
   dotnet publish Jellyfin.Plugin.Torlink/Jellyfin.Plugin.Torlink.csproj \
     --configuration Release \
     --output ./publish
   ```

3. Create a plugin directory named `TorrentDownloader_1.0.9.0` in Jellyfin's
   plugins directory (commonly `/var/lib/jellyfin/plugins/`).
4. Copy the contents of `publish/` into that directory. Ensure the files are
   readable and the directory is writable by the Jellyfin service account, then
   restart Jellyfin.

### NixOS

Package the published output in your NixOS configuration and install it into
Jellyfin's mutable plugin directory before the service starts. Make sure the
Jellyfin service user can write to that directory, the staging directory, and
the destination media folders; add `torlnk` to the service's `PATH`.

## Setup

1. In Jellyfin, open **Dashboard → Plugins → Torrent Downloader**.
2. Set **Staging Directory** to a path with enough free space that Jellyfin can
   write to. Leave **Auto-Import Enabled** on if completed downloads should be
   moved into a library automatically.
3. Make sure Jellyfin can write to the destination library folders. Set
   **Listen Port** to the port allowed by your firewall (default `6881`, TCP and
   UDP).
4. Restart Jellyfin after changing settings that require service
   reinitialization.
5. Open **Torrent Search** from Jellyfin's main menu, enter a search, select a
   category, then choose **Download** on a result. Administrators can manage
   queued downloads in **Dashboard → Torrent Manager**.

Search depends on the external Torlink CLI being available to the Jellyfin
service. If search fails, verify `torlnk` is on that service's `PATH` and check
the Jellyfin logs.

Only download content you are legally permitted to obtain.

## Build and test

```sh
dotnet build Jellyfin.Plugin.Torlink.sln --configuration Release
dotnet test Jellyfin.Plugin.Torlink.sln --configuration Release
```

## Acknowledgements

This project would not have been possible without
[Torlink](https://github.com/baairon/torlink).

## AI Usage Disclosure

AI assisted with the coding; the project idea and it's direction are of the author's original work.
