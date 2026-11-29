# Fork delta vs upstream (V1ck3s/octo-fiesta)

Snapshot at `7340ad8`. Refresh with:

```bash
git log --oneline upstream/dev..dev
git diff --stat upstream/dev...dev
```

Roughly 79 files, +7.6k/-0.4k lines, 96 commits ahead (many are upstream merges). Fork-only features first, then edits to upstream files.

## Fork-only features

| Feature | Where |
|---|---|
| **Local-library-aware search**: dedupe external albums/tracks/playlists against Navidrome (artist case, feat-credit title variants) | `Services/Subsonic/SubsonicModelMapper.SearchDeduplication.cs`, `Services/Common/StringNormalizer.SongTitles.cs`, `Services/Local/*.Fork.cs` |
| **Download dedupe**: reuse local tracks; on filename collision keep the higher bitrate; `ALLOW_BITRATE_UPGRADE` gates replacing a file | `Services/Common/BaseDownloadService.cs` (+417 lines) |
| **External cover art**: cache, honours `size`, configurable "remote" badge until downloaded | `Services/Subsonic/{CoverArtCache,CoverArtTransformer,ExternalCoverArtService,ExternalAlbumAvailabilityService}.cs`, `Models/Settings/ExternalCoverSettings.cs`, `docs/feishin-external-style.css` |
| **Navidrome upload API** (`USE_NAVIDROME_UPLOAD_API`, needs filipton/navidrome fork) | `Services/Subsonic/NavidromeUploadService.cs`, `Models/Settings/SubsonicSettings.NavidromeUpload.cs` |
| **GDStudio provider** (no credentials, multi-source, per-source timeout, optional signed-proxy plugin DLL at `/config/gdstudio/gdstudio-proxy.dll`) | `Services/GDStudio/`, `Models/Settings/GDStudioSettings.cs` |
| **Apple Music provider** via alacarte | `Services/AppleMusic/`, `Models/Settings/AppleMusicSettings.cs` |
| **Multiple providers at once** (`MUSIC_SERVICE=a,b`), resilient to an offline provider; `ProviderNames` | `Services/Composite/`, `Services/AppleMusic/MultiProviderServices.cs`, `Services/Common/ProviderNames.cs` |
| **Per-provider `DownloadPath`** override (e.g. `Deezer__DownloadPath`) | `BaseDownloadService.cs`, `Program.cs` |
| **Origin suffix** on undownloaded external songs (e.g. `GDStudio-Apple`) | mapper / `ExternalSongSuffix` tests |
| **Subsonic compat**: `reportPlayback` accepts `id` and `mediaId`; external ID to local ID resolution; lyrics error-70 normalised | `Controllers/SubSonicController*.cs` |
| **On-the-fly `rest/download`** (latest commit) | `Controllers/SubSonicController.cs` |
| **Qobuz** `QOBUZ_APP_ID` / `QOBUZ_APP_SECRET` | `Services/Qobuz/*.Fork.cs`, `QobuzStartupValidator.cs` |
| **CI**: daily upstream sync workflow (needs `SYNC_TOKEN` secret), docker tags `latest` on dev | `.github/workflows/{sync-upstream,docker}.yml` |
| **Migration helper** | `scripts/library_rename_to_qobuz.py` |

Central DI seam: `Services/ForkFeatures.cs` (`AddForkFeatures`), called from `Program.cs`.

## Edited upstream files (conflict hotspots)

`Program.cs` (+207), `BaseDownloadService.cs`, `SubsonicSettings.cs`, `LocalLibraryService.cs`, `SubsonicModelMapper.cs`, `SubsonicProxyService.cs`, `SubsonicResponseBuilder.cs`, `PlaylistSyncService.cs`, `QobuzStartupValidator.cs`, `appsettings.json`, `octo-fiesta.csproj`, `.env.example`, `README.md`, `docs/*`.

Upstream restructured startup validation (`StartupValidationService.cs` removed; see `Services/Validation/`). Follow the validator pattern, not the old service.

## Tests

About 19 fork-touched files and 2.7k lines under `octo-fiesta.Tests/` (e.g. `GDStudio*`, `CompositeResilienceTests`, `CoverArtTransformerTests`, `ExternalCoverSettingsTests`, `*Fork*Tests`, `SubsonicModelMapperDeduplicationTests`).
