<<<<<<< HEAD
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using octo_fiesta.Models.Domain;
using octo_fiesta.Models.Search;
using octo_fiesta.Models.Settings;
using octo_fiesta.Services;
=======
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using octo_fiesta.Models.Domain;
using octo_fiesta.Models.Settings;
>>>>>>> upstream/dev
using octo_fiesta.Services.AppleMusic;
using octo_fiesta.Services.Common;
using octo_fiesta.Services.Local;

namespace octo_fiesta.Tests;

<<<<<<< HEAD
public class AppleMusicProviderTests : IDisposable
{
    private readonly string _library;

    public AppleMusicProviderTests()
    {
        _library = Path.Combine(Path.GetTempPath(), "octo-fiesta-applemusic-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(_library);
=======
/// <summary>
/// The Apple Music provider, which reads the catalog and downloads through alacarte's integration API.
/// </summary>
public class AppleMusicProviderTests : IDisposable
{
    private const string Instance = "http://alacarte.local:7373";
    private const string Token = "integration-token";

    private const string Song = """
        {"id":"1440833098","title":"One More Time","artist":"Daft Punk","artistId":"5468295",
         "album":"Discovery","albumId":"1440833007","albumArtist":null,"track":1,"disc":1,"durationMs":320357,
         "isrc":"GBDUW0000053","year":2001,"releaseDate":"2001-03-07","genre":"Electronic","composer":"Thomas Bangalter",
         "explicit":false,"artworkUrl":"https://is1.mzstatic.com/600x600bb.jpg","artworkUrlLarge":"https://is1.mzstatic.com/1400x1400bb.jpg"}
        """;

    private const string Album = """
        {"id":"1440833007","title":"Discovery","artist":"Daft Punk","artistId":"5468295","year":2001,"trackCount":14,
         "genre":"Electronic","releaseType":"album","upc":"0724384960650","label":"Parlophone","copyright":"℗ 2001 Daft Life",
         "artworkUrl":"https://is1.mzstatic.com/600x600bb.jpg","artworkUrlLarge":"https://is1.mzstatic.com/1400x1400bb.jpg"
        """;

    private const string AlacM4a = "AAAAHGZ0eXBNNEEgAAACAE00QSBpc29taXNvMgAAAAhmcmVlAAAAHW1kYXQAABAAAACgAAAPCAEAAAAAAAAA+XgAAAKqbW9vdgAAAGxtdmhkAAAAAAAAAAAAAAAAAAAfQAAAAFAAAQAAAQAAAAAAAAAAAAAAAAEAAAAAAAAAAAAAAAAAAAABAAAAAAAAAAAAAAAAAABAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAgAAAdV0cmFrAAAAXHRraGQAAAADAAAAAAAAAAAAAAABAAAAAAAAAFAAAAAAAAAAAAAAAAEBAAAAAAEAAAAAAAAAAAAAAAAAAAABAAAAAAAAAAAAAAAAAABAAAAAAAAAAAAAAAAAAAAkZWR0cwAAABxlbHN0AAAAAAAAAAEAAABQAAAAAAABAAAAAAFNbWRpYQAAACBtZGhkAAAAAAAAAAAAAAAAAAAfQAAAAFBVxAAAAAAALWhkbHIAAAAAAAAAAHNvdW4AAAAAAAAAAAAAAABTb3VuZEhhbmRsZXIAAAAA+G1pbmYAAAAQc21oZAAAAAAAAAAAAAAAJGRpbmYAAAAcZHJlZgAAAAAAAAABAAAADHVybCAAAAABAAAAvHN0YmwAAABYc3RzZAAAAAAAAAABAAAASGFsYWMAAAAAAAAAAQAAAAAAAAAAAAEAEAAAAAAfQAAAAAAAJGFsYWMAAAAAAAAQAAAQKAoOAQAAAAAgBAAB9AAAAB9AAAAAGHN0dHMAAAAAAAAAAQAAAAEAAABQAAAAHHN0c2MAAAAAAAAAAQAAAAEAAAABAAAAAQAAABRzdHN6AAAAAAAAABUAAAABAAAAFHN0Y28AAAAAAAAAAQAAACwAAABhdWR0YQAAAFltZXRhAAAAAAAAACFoZGxyAAAAAAAAAABtZGlyYXBwbAAAAAAAAAAAAAAAACxpbHN0AAAAJKl0b28AAAAcZGF0YQAAAAEAAAAATGF2ZjYzLjEuMTAy";

    private const string Flac24 = "ZkxhQ4AAACIAUABQAAANAAANAfQBcAAAAFDOpn/65iDmQQ7QWQ3G7JuS//hkDABPogAAAADWWA==";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "octo-fiesta-applemusic-" + Guid.NewGuid());
    private string AlacartePath => Path.Combine(_root, "alacarte");
    private string LibraryPath => Path.Combine(_root, "library");

    public AppleMusicProviderTests()
    {
        Directory.CreateDirectory(AlacartePath);
        Directory.CreateDirectory(LibraryPath);
>>>>>>> upstream/dev
    }

    public void Dispose()
    {
<<<<<<< HEAD
        if (Directory.Exists(_library)) Directory.Delete(_library, true);
    }

    private static AlacarteSong Song(string id, string title, string? albumId = "10", string? artistId = "20") =>
        new(id, title, "Artist", artistId, "Album", albumId, "Album Artist", 3, 1, 321_600, "USRC10000001",
            2020, "2020-01-01", "Pop", null, true, "https://a/600.jpg", "https://a/1400.jpg");

    [Fact]
    public void Mapper_BuildsExternalIdsAndMetadata()
    {
        var song = AppleMusicMapper.ToSong(Song("1", "Title"));
        Assert.Equal("applemusic", song.ExternalProvider);
        Assert.Equal("1", song.ExternalId);
        Assert.Equal("ext-applemusic-album-10", song.AlbumId);
        Assert.Equal("ext-applemusic-artist-20", song.ArtistId);
        Assert.Equal(322, song.Duration);
        Assert.Equal("Album Artist", song.AlbumArtist);
        Assert.Equal(1, song.ExplicitContentLyrics);
        Assert.False(song.IsLocal);

        var album = AppleMusicMapper.ToAlbum(new AlacarteAlbum("10", "Album", "Album Artist", "20", 2020, 2, "Pop",
            "album", "123", "Label", "(c)", "https://a/600.jpg", null, new() { Song("1", "A"), Song("2", "B") }));
        Assert.Equal("ext-applemusic-album-10", album.Id);
        Assert.Equal(new[] { "1", "2" }, album.Songs.Select(s => s.ExternalId));
        Assert.All(album.Songs, s => Assert.Equal(2, s.TotalTracks));
    }

    [Fact]
    public async Task Search_LeavesOutSongsAndAlbumsAlreadyInTheLibrary()
    {
        var json = "{\"songs\":[{\"id\":\"1\",\"title\":\"Owned\",\"artist\":\"A\",\"album\":\"X\",\"explicit\":false,\"inLibrary\":true},"
            + "{\"id\":\"2\",\"title\":\"New\",\"artist\":\"A\",\"album\":\"X\",\"explicit\":false,\"inLibrary\":false}],"
            + "\"albums\":[{\"id\":\"10\",\"title\":\"Owned Album\",\"artist\":\"A\",\"inLibrary\":true},"
            + "{\"id\":\"11\",\"title\":\"New Album\",\"artist\":\"A\",\"inLibrary\":false}],\"artists\":[],\"playlists\":[]}";
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(json) });
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(It.IsAny<string>()))
            .Returns(new HttpClient(handler.Object) { BaseAddress = new Uri("http://alacarte/api/integration/v1/") });
        var client = new AlacarteClient(factory.Object,
            Options.Create(new AppleMusicSettings { AlacarteUrl = "http://alacarte", ApiToken = "t" }), NullLogger<AlacarteClient>.Instance);

        var result = await new AppleMusicMetadataService(client).SearchAllAsync("x");

        Assert.Equal(new[] { "2" }, result.Songs.Select(s => s.ExternalId));
        Assert.Equal(new[] { "11" }, result.Albums.Select(a => a.ExternalId));
    }

    [Fact]
    public void PlaylistSongs_UseThePlaylistAsAlbum_AndIdsRoundTrip()
    {
        var playlist = new AlacartePlaylist("pl.abc-def", "Mix", "Apple Music", null, 2, null, null,
            new() { Song("1", "A"), Song("2", "B") });
        var songs = AppleMusicMapper.ToPlaylistSongs(playlist);
        Assert.Equal(new int?[] { 1, 2 }, songs.Select(s => s.Track));
        Assert.All(songs, s => Assert.Equal("Mix", s.Album));

        var id = AppleMusicMapper.ToPlaylist(playlist).Id;
        Assert.True(PlaylistIdHelper.IsExternalPlaylist(id));
        Assert.Equal(("applemusic", "pl.abc-def"), PlaylistIdHelper.ParsePlaylistId(id));
    }

    [Fact]
    public void ToLibraryPath_StaysInsideTheLibrary()
    {
        Assert.Equal(Path.Combine(_library, "A", "B", "01. C.flac"),
            AppleMusicDownloadService.ToLibraryPath(_library, "A/B/01. C.flac"));
        Assert.Throws<InvalidOperationException>(() => AppleMusicDownloadService.ToLibraryPath(_library, "../etc/passwd"));
        Assert.Throws<InvalidOperationException>(() => AppleMusicDownloadService.ToLibraryPath(_library, "/etc/passwd"));
    }

    [Fact]
    public async Task LibraryPathResult_IsUsedInPlace_WithoutCopyingOrRetagging()
    {
        // alacarte's own layout, deliberately different from the folder template
        var alacarteFile = Path.Combine(_library, "Album Artist", "Album (2020)", "07. Title.flac");
        Directory.CreateDirectory(Path.GetDirectoryName(alacarteFile)!);
        await File.WriteAllTextAsync(alacarteFile, "alacarte-file");

        var localLib = new Mock<ILocalLibraryService>();
        var meta = new Mock<IMusicMetadataService>();
        meta.Setup(x => x.GetSongAsync("fake", "1")).ReturnsAsync(new Song
        {
            ExternalId = "1", ExternalProvider = "fake", Title = "Title", Artist = "Artist", Album = "Album", Track = 7,
        });
        var service = new LibraryPathDownloadService(
            new Mock<IHttpClientFactory>().Object,
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Library:DownloadPath"] = _library }).Build(),
            localLib.Object, meta.Object,
            new SubsonicSettings { FolderTemplate = "{artist}/{album}/{track}. {title}", StorageMode = StorageMode.Permanent, DownloadMode = DownloadMode.Track },
            new Mock<IServiceProvider>().Object, NullLogger.Instance) { LibraryFile = alacarteFile };

        var path = await service.DownloadSongAsync("fake", "1");

        Assert.Equal(alacarteFile, path);
        Assert.Equal("alacarte-file", await File.ReadAllTextAsync(alacarteFile));
        Assert.Single(Directory.GetFiles(_library, "*", SearchOption.AllDirectories));
        localLib.Verify(x => x.RegisterDownloadedSongAsync(It.IsAny<Song>(), alacarteFile, "FLAC", null), Times.Once);
    }

    [Fact]
    public void ProviderDisplayName_IsAppleMusic()
    {
        Assert.Equal("Apple Music", ProviderNames.Display("applemusic"));
        Assert.Equal("Qobuz", ProviderNames.Display("qobuz"));
    }

    [Fact]
    public async Task MultiProvider_SearchesBothAndRoutesByProvider()
    {
        var primary = new Mock<IMusicMetadataService>();
        primary.Setup(x => x.SearchAllAsync("q", 20, 20, 20)).ReturnsAsync(new SearchResult
        {
            Songs = new() { new Song { Title = "P", ExternalProvider = "qobuz", ExternalId = "1" } },
        });
        primary.Setup(x => x.GetSongAsync("qobuz", "1")).ReturnsAsync(new Song { Title = "from qobuz" });
        var apple = new Mock<IMusicMetadataService>();
        apple.Setup(x => x.SearchAllAsync("q", 20, 20, 20)).ReturnsAsync(new SearchResult
        {
            Songs = new() { new Song { Title = "A", ExternalProvider = "applemusic", ExternalId = "2" } },
        });
        apple.Setup(x => x.GetSongAsync("applemusic", "2")).ReturnsAsync(new Song { Title = "from apple" });
        var multi = new MultiProviderMetadataService(primary.Object, apple.Object);

        var result = await multi.SearchAllAsync("q");

        Assert.Equal(new[] { "P", "A" }, result.Songs.Select(s => s.Title));
        Assert.Equal("from qobuz", (await multi.GetSongAsync("qobuz", "1"))!.Title);
        Assert.Equal("from apple", (await multi.GetSongAsync("applemusic", "2"))!.Title);

        var primaryDl = new Mock<IDownloadService>();
        var appleDl = new Mock<IDownloadService>();
        var downloads = new MultiProviderDownloadService(primaryDl.Object, appleDl.Object);
        downloads.DownloadFullAlbumInBackground("applemusic", "9");
        downloads.DownloadFullAlbumInBackground("qobuz", "8");
        appleDl.Verify(x => x.DownloadFullAlbumInBackground("applemusic", "9"), Times.Once);
        primaryDl.Verify(x => x.DownloadFullAlbumInBackground("qobuz", "8"), Times.Once);
    }

    [Fact]
    public void Alongside_KeepsThePrimaryDiscoverableAndInjectsTheMultiProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOptions();
        services.Configure<AppleMusicSettings>(s => { s.AlacarteUrl = "http://alacarte"; s.ApiToken = "t"; });
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> { ["Library:DownloadPath"] = _library }).Build());
        services.AddSingleton(Options.Create(new SubsonicSettings()));
        services.AddSingleton(new Mock<ILocalLibraryService>().Object);
        services.AddSingleton<IMusicMetadataService, PrimaryMetadataService>();
        services.AddSingleton<IDownloadService, PrimaryDownloadService>();

        AppleMusicRegistration.AddAppleMusicAlongside(services, enableExternalPlaylists: false);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });

        Assert.IsType<MultiProviderMetadataService>(provider.GetRequiredService<IMusicMetadataService>());
        Assert.IsType<MultiProviderDownloadService>(provider.GetRequiredService<IDownloadService>());
        var all = provider.GetServices<IMusicMetadataService>().Select(s => s.GetType()).ToList();
        Assert.Contains(typeof(PrimaryMetadataService), all);
        Assert.Contains(typeof(AppleMusicMetadataService), all);
        var downloads = provider.GetServices<IDownloadService>().Select(s => s.GetType()).ToList();
        Assert.Contains(typeof(PrimaryDownloadService), downloads);
        Assert.Contains(typeof(AppleMusicDownloadService), downloads);
    }

    public sealed class PrimaryMetadataService : IMusicMetadataService
    {
        public Task<List<Song>> SearchSongsAsync(string query, int limit = 20) => Task.FromResult(new List<Song>());
        public Task<List<Album>> SearchAlbumsAsync(string query, int limit = 20) => Task.FromResult(new List<Album>());
        public Task<List<Artist>> SearchArtistsAsync(string query, int limit = 20) => Task.FromResult(new List<Artist>());
        public Task<SearchResult> SearchAllAsync(string query, int songLimit = 20, int albumLimit = 20, int artistLimit = 20) => Task.FromResult(new SearchResult());
        public Task<Song?> GetSongAsync(string externalProvider, string externalId) => Task.FromResult<Song?>(null);
        public Task<Album?> GetAlbumAsync(string externalProvider, string externalId) => Task.FromResult<Album?>(null);
        public Task<Artist?> GetArtistAsync(string externalProvider, string externalId) => Task.FromResult<Artist?>(null);
        public Task<List<Album>> GetArtistAlbumsAsync(string externalProvider, string externalId) => Task.FromResult(new List<Album>());
        public Task<List<octo_fiesta.Models.Subsonic.ExternalPlaylist>> SearchPlaylistsAsync(string query, int limit = 20) => Task.FromResult(new List<octo_fiesta.Models.Subsonic.ExternalPlaylist>());
        public Task<octo_fiesta.Models.Subsonic.ExternalPlaylist?> GetPlaylistAsync(string externalProvider, string externalId) => Task.FromResult<octo_fiesta.Models.Subsonic.ExternalPlaylist?>(null);
        public Task<List<Song>> GetPlaylistTracksAsync(string externalProvider, string externalId) => Task.FromResult(new List<Song>());
    }

    public sealed class PrimaryDownloadService : BaseDownloadService
    {
        public PrimaryDownloadService(IHttpClientFactory f, IConfiguration c, ILocalLibraryService l, IMusicMetadataService m, IOptions<SubsonicSettings> s, IServiceProvider sp, ILogger<PrimaryDownloadService> log)
            : base(f, c, l, m, s.Value, sp, log) { }
        protected override string ProviderName => "primary";
        public override Task<bool> IsAvailableAsync() => Task.FromResult(true);
        protected override string? ExtractExternalIdFromAlbumId(string albumId) => albumId;
        protected override string? GetTargetQuality() => null;
        protected override Task<DownloadResult> DownloadTrackAsync(string trackId, Song song, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }

    private sealed class LibraryPathDownloadService : BaseDownloadService
    {
        public string LibraryFile { get; set; } = "";

        public LibraryPathDownloadService(IHttpClientFactory f, IConfiguration c, ILocalLibraryService l, IMusicMetadataService m,
            SubsonicSettings s, IServiceProvider sp, Microsoft.Extensions.Logging.ILogger log) : base(f, c, l, m, s, sp, log) { }

        protected override string ProviderName => "fake";
        public override Task<bool> IsAvailableAsync() => Task.FromResult(true);
        protected override string? ExtractExternalIdFromAlbumId(string albumId) => albumId;
        protected override string? GetTargetQuality() => null;

        protected override Task<DownloadResult> DownloadTrackAsync(string trackId, Song song, CancellationToken cancellationToken) =>
            Task.FromResult(new DownloadResult(Stream.Null, ".flac", "FLAC", LibraryPath: LibraryFile));
=======
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, true);
        }
    }

    [Fact]
    public async Task SearchAll_AsksAlacarteOnceWithTheToken()
    {
        var handler = new TidalStubHandler().Respond("/api/integration/v1/search", $$"""
            {"songs":[{{Song}}],"albums":[{{Album}}}],
             "artists":[{"id":"5468295","name":"Daft Punk","artworkUrl":"https://is1.mzstatic.com/a.jpg"}],"playlists":[]}
            """);

        var result = await Metadata(handler).SearchAllAsync("one more time", 20, 40, 5);

        var song = Assert.Single(result.Songs);
        Assert.Equal("ext-applemusic-album-1440833007", song.AlbumId);
        Assert.Equal("ext-applemusic-artist-5468295", song.ArtistId);
        Assert.Equal(320, song.Duration);
        Assert.Equal("GBDUW0000053", song.Isrc);
        Assert.Equal("flac", song.ExpectedFormat?.Suffix);
        Assert.Equal("ext-applemusic-album-1440833007", Assert.Single(result.Albums).Id);
        Assert.Equal("Daft Punk", Assert.Single(result.Artists).Name);

        var request = Assert.Single(handler.Requests);
        Assert.Equal($"Bearer {Token}", request.Headers.Authorization?.ToString());
        Assert.Equal("/api/integration/v1/search?q=one%20more%20time&songs=20&albums=25&artists=5&playlists=0",
            request.RequestUri!.PathAndQuery);
    }

    [Fact]
    public async Task GetAlbum_GivesItsTracksTheAlbumDetails()
    {
        var handler = new TidalStubHandler()
            .Respond("/albums/1440833007", $$"""{{Album}},"tracks":[{{Song}}]}""");

        var album = await Metadata(handler).GetAlbumAsync("applemusic", "1440833007");

        var song = Assert.Single(album!.Songs);
        Assert.Equal("Daft Punk", song.AlbumArtist);
        Assert.Equal(14, song.TotalTracks);
        Assert.Equal("0724384960650", song.Barcode);
        Assert.Equal("Parlophone", song.Label);
        Assert.Equal("album", song.ReleaseType);
    }

    [Fact]
    public async Task CleanOnly_LeavesExplicitSongsOut()
    {
        var handler = new TidalStubHandler().Respond("/search", $$"""
            {"songs":[{{Song}},{{Song.Replace("\"explicit\":false", "\"explicit\":true").Replace("1440833098", "2")}}]}
            """);

        var songs = await Metadata(handler, ExplicitFilter.CleanOnly).SearchSongsAsync("one more time");

        Assert.Equal("1440833098", Assert.Single(songs).ExternalId);
    }

    [Fact]
    public async Task PlaylistTracks_AreNumberedInPlaylistOrder()
    {
        var handler = new TidalStubHandler().Respond("/playlists/pl.u-abc", $$"""
            {"id":"pl.u-abc","name":"Mix","trackCount":2,
             "tracks":[{{Song}},{{Song.Replace("\"track\":1", "\"track\":7").Replace("1440833098", "2")}}]}
            """);

        var songs = await Metadata(handler).GetPlaylistTracksAsync("applemusic", "pl.u-abc");

        Assert.Equal(new int?[] { 1, 2 }, songs.Select(s => s.Track));
    }

    [Fact]
    public async Task PlaylistLink_OpensTheApplePlaylist()
    {
        var handler = new TidalStubHandler()
            .Respond("/playlists/pl.u-abc", """{"id":"pl.u-abc","name":"Mix","trackCount":0,"tracks":[]}""");

        var playlist = await Metadata(handler).GetPlaylistByUrlAsync(new Uri("https://music.apple.com/fr/playlist/mix/pl.u-abc"));

        Assert.Equal("ext-applemusic-playlist-pl.u-abc", playlist?.Id);
        Assert.Equal(("applemusic", "pl.u-abc"), PlaylistIdHelper.ParsePlaylistId(playlist!.Id));
    }

    [Fact]
    public async Task Download_MovesAlacartesFileIntoTheLibrary()
    {
        var alacarteFile = Path.Combine(AlacartePath, "Daft Punk", "Discovery", "01. One More Time.flac");
        Directory.CreateDirectory(Path.GetDirectoryName(alacarteFile)!);
        await File.WriteAllBytesAsync(alacarteFile, Convert.FromBase64String(Flac24));
        var handler = Ensuring("""{"status":"downloaded","path":"Daft Punk/Discovery/01. One More Time.flac","jobId":"j1"}""");
        var library = new Mock<ILocalLibraryService>();

        var path = await Download(handler, library.Object).DownloadSongAsync("applemusic", "1440833098");

        Assert.StartsWith(LibraryPath, path);
        Assert.True(File.Exists(path));
        Assert.False(File.Exists(alacarteFile));
        using (var tagged = TagLib.File.Create(path))
        {
            Assert.Equal("GBDUW0000053", tagged.Tag.ISRC);
        }
        library.Verify(l => l.RegisterDownloadedSongAsync(
            It.Is<Song>(s => s.ExternalId == "1440833098"), path, "FLAC_24"), Times.Once);
        Assert.Equal(HttpMethod.Post, handler.Requests.Single(r => r.RequestUri!.AbsolutePath.EndsWith("/ensure")).Method);
    }

    [Fact]
    public async Task Download_RefusesAPathOutsideAlacartesFolder()
    {
        var handler = Ensuring("""{"status":"existing","path":"../library/secret.flac"}""");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => Download(handler, Mock.Of<ILocalLibraryService>()).DownloadSongAsync("applemusic", "1440833098"));
    }

    [Fact]
    public async Task Download_ReportsWhyAlacarteFailed()
    {
        var handler = Ensuring("""{"error":"not released yet"}""", HttpStatusCode.Conflict);

        var error = await Assert.ThrowsAsync<HttpRequestException>(
            () => Download(handler, Mock.Of<ILocalLibraryService>()).DownloadSongAsync("applemusic", "1440833098"));

        Assert.Contains("not released yet", error.Message);
    }

    [Fact]
    public async Task Quality_IsReadFromTheFile()
    {
        var alac = Path.Combine(AlacartePath, "a.m4a");
        var flac = Path.Combine(AlacartePath, "b.flac");
        var aac = Path.Combine(AlacartePath, "c.m4a");
        await File.WriteAllBytesAsync(alac, Convert.FromBase64String(AlacM4a));
        await File.WriteAllBytesAsync(flac, Convert.FromBase64String(NativeMetadataTagsTests.SilentFlac));
        await File.WriteAllBytesAsync(aac, Convert.FromBase64String(NativeMetadataTagsTests.SilentM4a));

        Assert.Equal("ALAC", AppleMusicDownloadService.DetectQuality(alac));
        Assert.Equal("FLAC", AppleMusicDownloadService.DetectQuality(flac));
        Assert.Equal("AAC_256", AppleMusicDownloadService.DetectQuality(aac));
    }

    /// <summary>
    /// alacarte's answer to the download, then the catalog the download reads its tags from.
    /// </summary>
    private static TidalStubHandler Ensuring(string body, HttpStatusCode status = HttpStatusCode.OK) => new TidalStubHandler()
        .Respond("/songs/1440833098/ensure", body, status)
        .Respond("/songs/1440833098", Song)
        .Respond("/albums/1440833007", $$"""{{Album}},"tracks":[{{Song}}]}""");

    private AlacarteClient Client(TidalStubHandler handler)
    {
        var settings = Options.Create(new AppleMusicSettings
        {
            AlacarteUrl = Instance + "/", ApiToken = Token, AlacarteMusicPath = AlacartePath
        });
        var services = new ServiceCollection().AddSingleton(settings).BuildServiceProvider();
        var http = new HttpClient(handler);
        AlacarteClient.ConfigureClient(services, http);

        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(AlacarteClient.HttpClientName)).Returns(http);
        return new AlacarteClient(factory.Object, settings, Mock.Of<ILogger<AlacarteClient>>());
    }

    private AppleMusicMetadataService Metadata(TidalStubHandler handler, ExplicitFilter filter = ExplicitFilter.All)
        => new(Client(handler), Options.Create(new SubsonicSettings { ExplicitFilter = filter }));

    private AppleMusicDownloadService Download(TidalStubHandler handler, ILocalLibraryService library)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Library:DownloadPath"] = LibraryPath })
            .Build();

        return new AppleMusicDownloadService(
            TidalTestFactory.HttpClientFactory(new TidalStubHandler()),
            configuration,
            library,
            Metadata(handler),
            Options.Create(new SubsonicSettings { StorageMode = StorageMode.Permanent }),
            Client(handler),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<AppleMusicDownloadService>>());
>>>>>>> upstream/dev
    }
}
