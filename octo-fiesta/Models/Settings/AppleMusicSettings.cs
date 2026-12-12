namespace octo_fiesta.Models.Settings;

/// <summary>
<<<<<<< HEAD
/// Configuration for the Apple Music provider, which is backed by an alacarte
/// instance (https://github.com/sosjalapeno/alacarte). alacarte searches the
/// Apple Music catalog and downloads into the same library octo-fiesta serves.
=======
/// Configuration for the Apple Music provider, served by an alacarte instance
/// (https://github.com/norifm/alacarte) that holds the Apple Music account.
>>>>>>> upstream/dev
/// </summary>
public class AppleMusicSettings
{
    /// <summary>
<<<<<<< HEAD
    /// Base URL of the alacarte web UI, e.g. http://192.168.1.10:7373
=======
    /// Address of the alacarte web UI, e.g. http://alacarte:7373
>>>>>>> upstream/dev
    /// </summary>
    public string? AlacarteUrl { get; set; }

    /// <summary>
<<<<<<< HEAD
    /// alacarte integration API token (Settings -> octo-fiesta Integration in alacarte)
=======
    /// Token of alacarte's octo-fiesta integration, shown in its Settings → Integrations
>>>>>>> upstream/dev
    /// </summary>
    public string? ApiToken { get; set; }

    /// <summary>
<<<<<<< HEAD
    /// How long to wait for alacarte to finish downloading one song.
    /// Default: 15 minutes
    /// </summary>
    public int DownloadTimeoutSeconds { get; set; } = 900;
=======
    /// Where alacarte's music folder is mounted in octo-fiesta. alacarte downloads there,
    /// then octo-fiesta moves each file into its own library, so this folder should not be
    /// one the Subsonic server scans.
    /// </summary>
    public string? AlacarteMusicPath { get; set; }
>>>>>>> upstream/dev
}
