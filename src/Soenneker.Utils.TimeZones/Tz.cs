using System;
using System.Runtime.CompilerServices;

namespace Soenneker.Utils.TimeZones;

/// <summary>
/// A utility library for easy access to common <see cref="TimeZoneInfo"/>
/// </summary>
public static class Tz
{
    private static readonly Lazy<TimeZoneInfo> _easternLazy = new(() => TimeZoneInfo.FindSystemTimeZoneById("America/New_York"));
    private static readonly Lazy<TimeZoneInfo> _centralLazy = new(() => TimeZoneInfo.FindSystemTimeZoneById("America/Chicago"));
    private static readonly Lazy<TimeZoneInfo> _mountainLazy = new(() => TimeZoneInfo.FindSystemTimeZoneById("America/Boise"));
    private static readonly Lazy<TimeZoneInfo> _pacificLazy = new(() => TimeZoneInfo.FindSystemTimeZoneById("America/Los_Angeles"));
    private static readonly Lazy<TimeZoneInfo> _arizonaLazy = new(() => TimeZoneInfo.FindSystemTimeZoneById("America/Phoenix"));

    /// <summary>
    /// Gets the <see cref="TimeZoneInfo"/> for the Eastern Standard Time zone (EST), covering the east coast of the United States.
    /// </summary>
    public static TimeZoneInfo Eastern => _easternLazy.Value;

    /// <summary>
    /// Gets the <see cref="TimeZoneInfo"/> for the Central Standard Time zone (CST), covering the central part of the United States.
    /// </summary>
    public static TimeZoneInfo Central => _centralLazy.Value;

    /// <summary>
    /// Gets the <see cref="TimeZoneInfo"/> for the Mountain Standard Time zone (MST), covering the mountain regions of the United States.
    /// </summary>
    public static TimeZoneInfo Mountain => _mountainLazy.Value;

    /// <summary>
    /// Gets the <see cref="TimeZoneInfo"/> for the Pacific Standard Time zone (PST), covering the west coast of the United States.
    /// </summary>
    public static TimeZoneInfo Pacific => _pacificLazy.Value;

    /// <summary>
    /// Gets the <see cref="TimeZoneInfo"/> for Arizona, which does not observe daylight saving time and is effectively in Mountain Standard Time year-round.
    /// </summary>
    public static TimeZoneInfo Arizona => _arizonaLazy.Value;

    /// <summary>
    /// Resolves an IANA time-zone identifier using the time-zone data available to .NET.
    /// Both America/Denver and America/Boise return <see cref="Mountain"/>.
    /// </summary>
    /// <param name="cldrTimeZoneId">The IANA/CLDR time-zone identifier to resolve.</param>
    /// <returns>A cached <see cref="TimeZoneInfo"/> for the identifier.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeZoneInfo FromCldr(string cldrTimeZoneId) => cldrTimeZoneId switch
    {
        "UTC" => TimeZoneInfo.Utc,
        "America/New_York" => Eastern,
        "America/Chicago" => Central,
        "America/Denver" => Mountain,
        "America/Boise" => Mountain,
        "America/Los_Angeles" => Pacific,
        "America/Phoenix" => Arizona,
        _ => TimeZoneInfo.FindSystemTimeZoneById(cldrTimeZoneId)
    };
}
