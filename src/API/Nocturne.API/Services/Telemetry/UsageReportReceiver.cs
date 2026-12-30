using Nocturne.API.Services.Platform;
using Nocturne.API.Services.Platform.Releases;

namespace Nocturne.API.Services.Telemetry;

/// <summary>
/// Where usage reports go, or null for a server that sends none.
/// </summary>
/// <remarks>
/// Outbound usage reporting is disabled unconditionally on this fork so no telemetry leaves the
/// server even in versioned production builds.
/// </remarks>
public sealed record UsageReportReceiver(Uri? Address)
{
    public static UsageReportReceiver For(
        IHostEnvironment environment, RunningRelease running, IDemoModeService demoMode) =>
        new((Uri?)null);
}
