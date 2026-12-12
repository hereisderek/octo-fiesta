using Microsoft.Extensions.Options;
using octo_fiesta.Models.Domain;
using octo_fiesta.Models.Settings;
using octo_fiesta.Services.Common;
using octo_fiesta.Services.Local;

namespace octo_fiesta.Services.AppleMusic;

/// <summary>
<<<<<<< HEAD
/// Downloads Apple Music songs through alacarte. alacarte writes the file into
/// the shared library itself (its own layout, tags and FLAC conversion), so
/// the result points at that file instead of handing over a stream to save.
/// </summary>
public class AppleMusicDownloadService : BaseDownloadService
{
    private readonly AlacarteClient _client;
    private readonly ILogger<AppleMusicDownloadService> _logger;
=======
/// Downloads Apple Music songs through alacarte, which decrypts them with its wrapper and saves
/// them in its own music folder. Each file then moves into octo-fiesta's library like any other
/// download, with octo-fiesta's folder layout and tags.
/// </summary>
public class AppleMusicDownloadService : BaseDownloadService
{
    private const string AlbumPrefix = "ext-applemusic-album-";

    private readonly AlacarteClient _client;
>>>>>>> upstream/dev

    public AppleMusicDownloadService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILocalLibraryService localLibraryService,
        IMusicMetadataService metadataService,
        IOptions<SubsonicSettings> subsonicSettings,
        AlacarteClient client,
        IServiceProvider serviceProvider,
        ILogger<AppleMusicDownloadService> logger)
        : base(httpClientFactory, configuration, localLibraryService, metadataService, subsonicSettings.Value, serviceProvider, logger)
    {
        _client = client;
<<<<<<< HEAD
        _logger = logger;
    }

    protected override string ProviderName => AppleMusicMapper.Provider;

    public override async Task<bool> IsAvailableAsync()
    {
        if (!_client.IsConfigured)
        {
            _logger.LogWarning("Apple Music provider needs AppleMusic:AlacarteUrl and AppleMusic:ApiToken");
            return false;
        }
        return await _client.SearchAsync("a", 1, 0, 0, 0) != null;
    }

    protected override async Task<DownloadResult> DownloadTrackAsync(string trackId, Song song, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Asking alacarte for Apple Music song {TrackId} ({Artist} - {Title})", trackId, song.Artist, song.Title);
        var result = await _client.EnsureSongAsync(trackId, cancellationToken);
        var localPath = ToLibraryPath(DownloadPath, result.Path);
        if (!File.Exists(localPath))
        {
            throw new FileNotFoundException(
                $"alacarte reported {result.Path} but it is not visible under {DownloadPath}; both must share the same library folder",
                localPath);
        }
        _logger.LogInformation("alacarte {Status} {Path}", result.Status, localPath);
        var extension = Path.GetExtension(localPath);
        return new DownloadResult(Stream.Null, extension, QualityFromExtension(extension), LibraryPath: localPath);
    }

    /// <summary>
    /// Resolves alacarte's library-relative path under our library root,
    /// refusing anything that would point outside of it.
    /// </summary>
    public static string ToLibraryPath(string libraryRoot, string relativePath)
    {
        var root = Path.GetFullPath(libraryRoot);
        var full = Path.GetFullPath(Path.Combine(root, relativePath));
        var rootWithSlash = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        if (!full.StartsWith(rootWithSlash, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"alacarte returned a path outside the library: {relativePath}");
        }
        return full;
    }

    private static string? QualityFromExtension(string extension) => extension.ToLowerInvariant() switch
    {
        ".flac" => "FLAC",
        ".m4a" => "ALAC",
        _ => null,
    };

    protected override string? ExtractExternalIdFromAlbumId(string albumId) =>
        albumId.StartsWith(AppleMusicMapper.AlbumPrefix) ? albumId[AppleMusicMapper.AlbumPrefix.Length..] : null;

    // alacarte picks the quality; octo-fiesta must not try to upgrade its files
    protected override string? GetTargetQuality() => null;
=======
    }

    protected override string ProviderName => AppleMusicMetadataService.ProviderName;

    public override Task<bool> IsAvailableAsync() => _client.IsReachableAsync(CancellationToken.None);

    protected override async Task<DownloadResult> DownloadTrackAsync(string trackId, Song song, CancellationToken cancellationToken)
    {
        Logger.LogInformation("Asking alacarte for Apple Music song {TrackId}: {Artist} - {Title}", trackId, song.Artist, song.Title);
        var file = await _client.FetchSongAsync(trackId, cancellationToken);

        // Gone from alacarte's folder once octo-fiesta has its own copy
        var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read, 81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan | FileOptions.DeleteOnClose);

        return new DownloadResult(stream, Path.GetExtension(file).ToLowerInvariant(), DetectQuality(file))
        {
            ContentLength = stream.Length
        };
    }

    protected override string? ExtractExternalIdFromAlbumId(string albumId)
        => albumId.StartsWith(AlbumPrefix) ? albumId[AlbumPrefix.Length..] : null;

    // alacarte's own setting decides the format
    protected override string? GetTargetQuality() => null;

    /// <summary>
    /// alacarte saves FLAC by default, and can keep ALAC, AAC or Dolby Atmos in an M4A instead.
    /// </summary>
    internal static string? DetectQuality(string file)
    {
        try
        {
            using var tagFile = TagLib.File.Create(file);
            if (tagFile is TagLib.Flac.File)
            {
                return tagFile.Properties.BitsPerSample > 16 ? "FLAC_24" : "FLAC";
            }

            var codecs = string.Join(' ', tagFile.Properties.Codecs.Select(c => c?.Description));
            if (codecs.Contains("alac", StringComparison.OrdinalIgnoreCase)) return "ALAC";
            if (codecs.Contains("mp4a", StringComparison.OrdinalIgnoreCase)) return "AAC_256";
            return null;
        }
        catch (Exception ex) when (ex is TagLib.CorruptFileException or TagLib.UnsupportedFormatException or IOException)
        {
            return null;
        }
    }
>>>>>>> upstream/dev
}
