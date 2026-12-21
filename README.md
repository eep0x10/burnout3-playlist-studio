# Burnout 3 Playlist Studio

**Your music. Your playlist. Your next takedown.**

[![Windows portable build](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml/badge.svg)](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml)

**Playlist Studio 1.4.0 • Windows x64 • Takedawn 0.3.1**

Press **F8** while playing Burnout 3 to create playlists, import links and watch MP3s finish downloading. Pick the soundtrack in the game's own **EA GAMES TRAX** menu.

[Download the portable ZIP](https://github.com/eep0x10/burnout3-playlist-studio/releases/latest) · [Português brasileiro](README.pt-BR.md) · [Sync guide](docs/SYNC.md) · [Updates](docs/UPDATES.md)

## From desktop to race

1. Extract the **entire ZIP** into a writable folder. Keep `Launch-Takedawn.vbs` beside `BurnoutPlaylistStudio.exe`. The .NET runtime is included.
2. Open Studio, click **Criar atalho** (Create shortcut) and select your `Takedawn.exe`. To set a starting soundtrack while the game is closed, use **Nova playlist → Importar → Usar no jogo**.
3. Launch **Takedawn + Playlist Studio** from your desktop. The shortcut syncs the selection before launch, starts Studio minimized and closes it when you exit. You can also start with an empty library.

## Using the F8 panel

Pause the game and press **F8** with Takedawn in focus. Studio displays a companion window over the game. Opening it does not automatically pause a race.

| 1 · Pick or create a playlist | 2 · Follow the download |
| --- | --- |
| ![F8 panel showing playlist selection and import controls](docs/screenshots/f8-panel.png) | ![F8 sync progress and cancel button](docs/screenshots/f8-sync.png) |
| Choose **Nova playlist** (New playlist) or select an existing list at the top. **Importar link / MP3** opens the import dialog. | Paste a public YouTube or Spotify playlist URL, or choose local files. Downloads start automatically. |

*The real Portuguese-language panel is shown with demo data outside the game. The ZIP ships with an empty library.*

- **Atualizar** refreshes the linked source. Spotify supplies track names and artists. Studio looks for audio on YouTube, so recordings can differ. Incomplete listings preserve missing tracks.
- **Usar no jogo** prepares a folder and displays its name. **Esc** or **F8** returns to the game. Reopen the panel to check progress.
- **Remover playlist** asks for confirmation. Cleanup of files in use waits until the game closes. Use the full editor to reorder tracks, edit metadata or correct a match.

### Switch soundtracks while playing

**Already loaded** — Open **Driver Details → Settings → EA GAMES TRAX**. Press **X** to cycle through soundtracks and **A** to confirm.

**New or changed playlist** — Open **F1 → Audio → Custom music folder**, enter `Trax` and choose the subfolder shown in the panel. Go up one level with `..` if you are already inside another playlist. Confirm **Use this folder**, return to the game and select the soundtrack with **X** and **A** in EA GAMES TRAX. The current song may finish before playback switches.

**F8 missing?** Check that Studio is running and try windowed or borderless mode. Starting the game executable alone skips the launcher. Panel focus and race playback still need in-game validation.

## Before each session

![Prelaunch synchronization window using a demo service](docs/screenshots/prelaunch-sync.png)

Import a playlist URL to keep its source linked. Use **Fonte…** for older lists. Initial setup downloads yt-dlp, FFmpeg, ffprobe and Deno into `tools/` and requires internet and spare disk space. Cancelling stops launch. Partial results require confirmation. If sync fails, Studio can offer to start with a verified local copy.

On Takedawn 0.3.1 the shortcut publishes ready playlists under `data/Trax/`, one soundtrack per folder. Only the selected soundtrack plays. Older revisions remain available while the game uses them. Avoid editing exported MP3s directly because they can share storage with the cache. See [sync limits](docs/SYNC.md).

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

Preparation runs automatically after import and edits. Active soundtrack changes are applied with the game closed. The core also supports managed exports for the traditional multi-soundtrack folder workflow.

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

Settings are backed up before changes. Export reconciliation checks ownership and hashes, preserving unmanaged or manually changed files. Removing tracks/playlists cleans their owned managed audio, lyrics and obsolete exports; local originals are preserved. Active soundtrack changes and cleanup are deferred while Takedawn is running, with unfinished work retained for retry.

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
