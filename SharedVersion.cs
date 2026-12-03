using System.Reflection;

// Upstream Jellyfin 13.0 baseline. The last digit is our own iteration counter: clients
// (Android/iOS/official web) compare this number against the server feature floor, so keep
// the major/minor in sync with the upstream release we are based on instead of starting at 0.x.
[assembly: AssemblyVersion("13.0.0")]
[assembly: AssemblyFileVersion("13.0.0")]
[assembly: AssemblyInformationalVersion("13.0.0-videotools")]
