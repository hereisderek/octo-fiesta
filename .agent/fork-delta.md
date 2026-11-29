# My changes (hereisderek/octo-fiesta `dev`)

Only changes authored by Derek. Code inherited from other fork authors (cover art, search dedupe, Navidrome upload, Apple Music/alacarte, etc.) is deliberately not listed.

Upstream = `V1ck3s/octo-fiesta` (remote `upstream`). Recompute this list any time:

```bash
git fetch upstream
git log --author=Derek --no-merges --format='%h %ad %s' --date=short upstream/dev..dev
git log --author=Derek --no-merges --name-only --format= upstream/dev..dev | sort | uniq -c | sort -rn
```

## Features and fixes

| Change | Where |
|---|---|
| **GDStudio provider** (no credentials): multiple comma-separated sources, per-source timeout (default 8s, first call 3x), count clamped to API max (99; Apple capped at 50 with retry), rate-limit survival, reliable album/artist open (tracks remembered per album, one paged keyword search per artist), Apple-source artist matching, `GDSTUDIO_*` env aliases | `Services/GDStudio/*`, `Models/Settings/GDStudioSettings.cs`, `GDStudioRateLimitTests`, `GDStudioAppleSourceTests` |
| **Optional GDStudio HTTP handler plugin** loaded from `/config/gdstudio/gdstudio-proxy.dll` | `GDStudioHandlerPlugin.cs`, `GDStudioHttpClientConfiguration.cs` |
| **Multiple `MUSIC_SERVICE` providers** (comma list; `MusicService` stays the enum, multi-value parsed separately); Apple Music is opt-in via this setting | `Models/Settings/SubsonicSettings.cs`, `Program.cs`, `MusicServicesSettingTests` |
| **Composite resilience**: an offline or hanging provider never fails the query against the others | `Services/Composite/*`, `CompositeResilienceTests` |
| **Bitrate upgrade on collision**: `ALLOW_BITRATE_UPGRADE=true` replaces an existing same-name file when the new download has a higher bitrate; otherwise upstream's numbered-variant behaviour applies | `BaseDownloadService.cs` (`IsBitrateUpgrade`, in `SaveDownloadStreamToFileAsync`), `SubsonicSettings.cs`, `BaseDownloadServiceDedupeTests` |
| **Origin suffix** on undownloaded external songs (e.g. `GDStudio-Apple`); only used when the provider gives no `ExpectedFormat` | `SubsonicResponseBuilder.cs` (`GetSuffixContentTypeAndBitrate`), `ExternalSongSuffixTests`, `ExternalOriginFieldTests` |
| **On-the-fly `rest/download`** | `Controllers/SubSonicController.cs`, `SubsonicControllerStreamTests` |
| **Docker image tagged `latest`** on dev | `.github/workflows/docker.yml` |
| **Docs/config**: provider docs, GDStudio and Apple Music settings, combined example | `README.md`, `.env.example`, `docker-compose.yml`, `docs/configuration.md`, `docs/supported-music-providers.md` |

## Dropped in favour of upstream (2026-11-30 merge)

- Per-provider `DownloadPath` override: upstream now has `DownloadPathResolver` and `<PROVIDER>_DOWNLOAD_PATH`. Use that.
- Skip-on-collision (keep existing file): replaced by upstream's numbered variants.

## Merge hotspots (upstream files I edited)

`Program.cs`, `SubsonicSettings.cs`, `SubsonicResponseBuilder.cs`, `BaseDownloadService.cs`, `SubSonicController.cs`, `CompositeMetadataService.cs`, `CompositeDownloadService.cs`, `SubsonicProxyService.cs`, `PlaylistSyncService.cs`, `PlaylistIdHelper.cs`, `StartupValidationOrchestrator.cs`, `docker.yml`, `README.md`, `.env.example`, `docker-compose.yml`, `docs/*`.

After an upstream merge, check these first. Startup validation lives in `Services/Validation/` now; `StartupValidationService.cs` is gone upstream.
