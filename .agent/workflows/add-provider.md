# Add a music provider

1. `Models/Settings/<X>Settings.cs`, bound in `Program.cs`.
2. `Services/<X>/<X>MetadataService.cs` (`IMusicMetadataService`) and `<X>DownloadService.cs` (derive `BaseDownloadService`).
3. Optional `<X>StartupValidator` under the validation orchestrator.
4. Register in `Program.cs` and `Services/Composite/` so `MUSIC_SERVICE=<x>` and multi-provider lists work. Add the name to `ProviderNames`.
5. Tests in `octo-fiesta.Tests/` (copy the closest provider's tests).
6. Docs: `.env.example`, `docs/configuration.md`, `docs/supported-music-providers.md`, README table.

Reference fork-added providers: `Services/GDStudio/`, `Services/AppleMusic/`.
