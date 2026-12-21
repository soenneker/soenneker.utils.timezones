using Soenneker.Tests.HostedUnit;

using AwesomeAssertions;

namespace Soenneker.Utils.TimeZones.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class TimeZonesTests : HostedUnitTest
{
    public TimeZonesTests(Host host) : base(host)
    {
    }

    [Test]
    public void Retrieving_all_zones_should_retrieve()
    {
        Tz.Eastern.Should().NotBeNull();
        Tz.Central.Should().NotBeNull();
        Tz.Mountain.Should().NotBeNull();
        Tz.Pacific.Should().NotBeNull();
    }

    [Test]
    public void Cldr_aliases_and_fallback_preserve_zone_selection()
    {
        Tz.FromCldr("UTC").Should().BeSameAs(System.TimeZoneInfo.Utc);
        Tz.FromCldr("America/Denver").Should().BeSameAs(Tz.Mountain);
        Tz.FromCldr("America/Boise").Should().BeSameAs(Tz.Mountain);
        Tz.FromCldr("America/Phoenix").Should().BeSameAs(Tz.Arizona);
        Tz.FromCldr("Europe/Paris").Id.Should().Be(System.TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris").Id);
    }
}
