# Burnout 3 Playlist Studio

**Your music. Your playlist. Your next takedown.**

[![Windows portable build](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml/badge.svg)](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml)

**Playlist Studio 1.5.2 • Windows x64 • Takedawn 0.3.1**

Switch your **Burnout 3** playlist from **F8** or an Xbox controller. The next song comes from your selection without opening F1.

[Download the portable ZIP](https://github.com/eep0x10/burnout3-playlist-studio/releases/latest) · [Português brasileiro](README.pt-BR.md) · [Sync guide](docs/SYNC.md) · [Updates](docs/UPDATES.md)

## Using the F8 panel

**First launch** · Use Takedawn 0.3.1 and a local NTFS drive for Studio. Extract the entire ZIP and keep `Launch-Takedawn.vbs` next to the EXE. With the game closed, open Studio, choose **Nova playlist → Importar** and wait for the tracks to finish. Click **Usar no jogo** (Use in game). Choose **Criar atalho** (Create shortcut) and select `Takedawn.exe`.

**Next time** · Start **Takedawn + Playlist Studio** from the desktop. The shortcut syncs your selection, starts Studio minimized and closes it when you exit. Your 1.4.0 shortcut still works if the paths have stayed the same.

### Switch playlists without opening F1

Pause the race and tap **F8**. The panel stays open until you return to the game or switch apps. In 1.5.2, holding F8 counts as a single press.

![F8 panel showing Midnight Run, 12 tracks, LB and RB selectors and the orange Usar no jogo button](docs/screenshots/f8-panel.png)

1. Use **LB / RB** or click the arrows to browse ready playlists. Click the name or press **Enter** with the selector focused to open the full list.
2. Press **X** or click **Usar no jogo** (Use in game). Look for confirmation below the buttons. Browsing alone keeps the current soundtrack.
3. Return with **B**, **Esc** or another tap of **F8**. The switch takes effect on the next track. Skip the current song in the game to hear the change sooner.

### Controller shortcuts

| Action | XInput controller |
| --- | --- |
| Open while Takedawn has focus | Hold **Back/View + Y** for **0.6 seconds**, then release |
| Select the previous or next playlist | **LB / RB** |
| Apply the selected playlist | **X** |
| Move focus between buttons | **D-pad** |
| Confirm | **A** activates the focused button. On the selector, the first press moves focus to **Usar no jogo** |
| Return to the game | **B** |

![Confirmation that Road Rage with 18 tracks will take over on the next song](docs/screenshots/f8-switch.png)

The panel is a separate window and does not pause the race. The new list may start partway through. The game can show cached titles or repeated tracks. Check your selection in the panel.

### Add music during a session

Choose **Nova → Importar**. Paste a public YouTube or Spotify playlist URL or choose local files. Preparation starts automatically. **Atualizar** refreshes the source. Wait for the playlist to finish, then press **X** to use it. Text and file dialogs may require a keyboard and mouse.

![F8 panel showing sync progress and the cancel button](docs/screenshots/f8-sync.png)

*The screenshots show the actual Portuguese UI with demo data outside the game. Controller tests used simulated input. Fullscreen focus and race playback still need in-game validation.*

**If switching fails**, check that you launched with at least one ready playlist using the combined shortcut. Starting the game EXE alone skips setup. Try windowed or borderless mode if the panel is hidden. Use Takedawn’s manual selection on other file systems.

## Before each session

![Prelaunch synchronization window using a demo service](docs/screenshots/prelaunch-sync.png)

Import a playlist URL to keep its source linked. Use **Fonte…** for older lists. Initial setup downloads yt-dlp, FFmpeg, ffprobe and Deno into `tools/` and requires internet and spare disk space. Cancelling stops launch. Partial results require confirmation. If sync fails, Studio can offer to start with a verified local copy.

Studio maintains one **Playlist Studio** station in `data/RadioSets/`. Its 500 filenames link to cached MP3s on NTFS. Avoid editing these files directly. [How sync works](docs/SYNC.md).

## Automatic program updates

In **1.3.0+**, Studio checks this repository's stable GitHub releases, verifies the package and updates when safe to close. **Playlists, music, tools and settings are preserved.** An idle editor can restart; a game-companion session waits for normal shutdown without reopening the manager. Prelaunch music synchronization never installs program updates.

Use **Atualizações** (Updates) in the footer to disable automatic updates, view status or **Verificar e instalar** (Check and install) manually. Offline errors do not block the editor. Program files are backed up and failed replacement attempts are rolled back when possible. [Behaviour and recovery](docs/UPDATES.md).

![Automatic-update preference and manual check, using a demonstration response without network](docs/screenshots/updates.png)

## Start and close together with Takedawn

In **1.1.3 or later**, create the shortcut inside the manager:

1. Extract the entire portable folder and run `BurnoutPlaylistStudio.exe`.
2. Click **Criar atalho** (Create shortcut) and select your installed `Takedawn.exe`.
3. Use **Takedawn + Playlist Studio**, created on your desktop. The manager opens minimized with notifications enabled and closes when you exit the game. Creating the shortcut does not launch the game.

![Create shortcut button in the manager header, with demonstration library](docs/screenshots/shortcut.png)

The app asks before replacing a shortcut with the same name. If you move either application, use **Criar atalho** again to update the paths.

### Manual alternative (1.1.2 or later)

The package includes `Launch-Takedawn.vbs`. To configure it yourself:

1. Extract the ZIP and keep `Launch-Takedawn.vbs` beside `BurnoutPlaylistStudio.exe`.
2. Right-click your Windows desktop → **New → Shortcut**.
3. Paste the target below, replacing both example paths with your actual manager and `Takedawn.exe` locations. Keep the quotation marks:

   ```text
   %SystemRoot%\System32\wscript.exe "C:\Games\Playlist Studio\Launch-Takedawn.vbs" "C:\Games\Takedawn\Takedawn.exe"
   ```

4. Name it **Takedawn + Playlist Studio**. Optionally select `Takedawn.exe` under **Properties → Change Icon**.
5. Use this shortcut to play. It starts the manager **minimized**, enables track notifications and launches Takedawn. An already-open manager for the same data folder is reused.
6. When Takedawn exits, the manager closes automatically. Active downloads and other operations are cancelled and allowed to finish cleanup; the manager is not forcibly terminated.

To edit playlists independently, run **`BurnoutPlaylistStudio.exe` directly**. Use the combined shortcut for automatic startup/shutdown; running `Takedawn.exe` alone bypasses this integration. The launcher follows the game process it starts, including when the manager was already open beforehand.

Do not double-click the `.vbs` without supplying the game path. Use folders without percent signs. Update the shortcut if you move either application. The launcher requires Windows Script Host (`wscript.exe`); if it is disabled on your PC, open both apps manually. No Windows startup entry is installed. [Notification details and limits](docs/NOW_PLAYING.md).

## Track-change notification

Keep the manager open and enable **Aviso da música no jogo**. A title/artist popup appears at the lower-left when a managed MP3 is detected in the foreground Takedawn window. You can minimize the manager and use **Testar aviso** for a labelled preview without opening the game.

**Start both with one click:** `Launch-Takedawn.vbs` starts the manager minimized with notifications enabled, then launches the game. Version 1.1.2 also closes the manager when the game exits, allowing active operations to finish cleanup. [Shortcut setup](docs/NOW_PLAYING.md#start-together-with-takedawn-111).

This is an external, game-style notification, not a patch to the native HUD. It reads only file-handle metadata for managed audio; no game-memory capture or verbose diagnostics are required. Stable file detection can take one or two seconds and cannot confirm audible output or pause. Fullscreen gameplay still requires user validation. [How it works and limits](docs/NOW_PLAYING.md).

![Track notification preview with demonstration data, outside the game](docs/screenshots/now-playing-preview.png)

## Manage your library

![Library and player](docs/screenshots/library.png)

- Create, rename and remove playlists; add/remove tracks and filter the list.
- Reorder tracks with ↑ / ↓ and edit title, artist and album.
- Download MP3 audio from a YouTube video or resolve a song name to a candidate.
- Import YouTube playlists and visible metadata from public Spotify playlists.
- Import local MP3, WAV, FLAC or Ogg files without changing the originals.
- Play/pause, seek, skip tracks and adjust volume.
- Read synchronized or plain lyrics when LRCLIB has a matching entry.
- Watch progress, cancel processing and retry failed tracks.

| Add songs | Edit track information |
| --- | --- |
| ![Import sources](docs/screenshots/import.png) | ![Track metadata editor](docs/screenshots/edit-track.png) |

Preparation runs automatically after import and edits. F8 switches ready playlists during play. The core also supports managed exports for the traditional multi-soundtrack folder workflow.

### Spotify and text imports

Spotify supplies names/artists, **not audio**; audio candidates are resolved on YouTube. Public pages may omit tracks, so the import reports unconfirmed completeness and preserves absent tracks. Full API access requires compatible authorization. See [synchronization](docs/SYNC.md).

Use one `Artist - Title` or YouTube URL per line. CSV accepts commas or semicolons and headers such as `Title`, `Artist`, `Album`, `Track Name`, `Artist Name(s)`, `Album Name`, or `YouTube URL`:

```csv
Title,Artist,Album
My Track,My Artist,My Playlist
```

### Lyrics

Lyrics are best effort. Missing lyrics or a provider failure does not discard a valid MP3. The app shows whether an entry is synchronized, plain, instrumental, unavailable or failed. `.lrc` / `.txt` sidecars are for the manager and external tools; **there is no in-game lyrics overlay**.

## Compatibility and limits

- Windows x64; native WinForms application, currently PT-BR.
- Takedawn **0.2.1+** for automatic startup selection; **0.2.0** uses manual selection.
- Game soundtrack limits: 100 soundtracks, 500 tracks each; in-game titles display up to 31 Latin-1 characters. Full metadata remains in the library.
- Per-video download limits: 30 minutes and approximately 250 MB.
- The selected custom soundtrack replaces the regular music source; it does not mix with all other playlists. Player menu changes and unsupported game modes can affect playback.
- Use audio you are authorized to download and play. No DRM, CAPTCHA or account restrictions are bypassed.

Official references: [custom music](https://github.com/xenophobentx/takedawn/blob/v0.3.1/docs/custom-music.md), [startup selection behaviour](https://github.com/xenophobentx/takedawn/blob/v0.3.1/src/game/soundtrack_start.h), [Takedawn releases](https://github.com/xenophobentx/takedawn/releases).

## Portable data and backups

Move the EXE and `Launch-Takedawn.vbs` together with `data/` and `tools/`. Prepared audio, lyrics and library state live under `data/`; verified tool receipts live under `tools/`. Installed exports elsewhere do not move automatically.

Settings are backed up before changes. Export reconciliation checks ownership and hashes, preserving unmanaged or manually changed files. Removing tracks/playlists cleans their owned managed audio, lyrics and obsolete exports; local originals are preserved. Cleanup of files in use is deferred while Takedawn is running, with unfinished work retained for retry.

Network access is limited to requested operations: YouTube for matches/audio, Spotify for playlist metadata, LRCLIB for lyrics, GitHub/Gyan for tool downloads. There is no project-operated telemetry service. Never share your `data/` folder or account tokens in public issues.

## Build and contribute

Requires Windows and **.NET SDK 10**:

```powershell
dotnet run --project Tests/Burnout3.PlaylistStudio.Tests.csproj -c Release
dotnet run --project AppTests -c Release
dotnet run --project UpdaterTests -c Release
./build.ps1
```

The self-contained `win-x64` build is written to `dist/`. CI runs isolated tests and uploads a portable build. `App/` contains WinForms; `Core/` owns library, imports, downloads, activation and installation. See [contributing](CONTRIBUTING.md) and [verification notes](docs/VERIFICATION.md).

For an isolated demonstration:

```powershell
./dist/BurnoutPlaylistStudio.exe --data C:/Demo/Studio/data --config C:/Demo/Studio/settings.toml
```

Choose a separate test music folder as well. Do not use personal game settings during development.

## License

[MIT](LICENSE). See [third-party notices](THIRD_PARTY_NOTICES.md) and bundled .NET notices. Independent fan utility, not affiliated with EA, Criterion, Spotify, YouTube or the Takedawn team. No game, ROM, commercial music or third-party lyrics are included.
