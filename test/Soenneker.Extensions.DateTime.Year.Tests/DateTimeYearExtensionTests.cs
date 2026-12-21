using System;
using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Extensions.DateTime.Year.Tests;

public class DateTimeYearExtensionTests : UnitTest
{
    [Test]
    public async global::System.Threading.Tasks.Task ToEndOfYear_includes_leap_day(CancellationToken cancellationToken)
    {
        var value = new System.DateTime(2024, 2, 29, 12, 0, 0, DateTimeKind.Utc);

        System.DateTime result = value.ToEndOfYear();

        await Assert.That(result).IsEqualTo(new System.DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1));
    }

    [Test]
    public async global::System.Threading.Tasks.Task Time_zone_next_year_start_is_utc(CancellationToken cancellationToken)
    {
        var value = new System.DateTime(2026, 8, 29, 12, 0, 0, DateTimeKind.Utc);

        System.DateTime result = value.ToStartOfNextTzYear(TimeZoneInfo.Utc);

        await Assert.That(result).IsEqualTo(new System.DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc));
    }

    [Test]
    public void Boundary_cache_distinguishes_zones_with_the_same_id()
    {
        var instant = new System.DateTime(2024, 1, 1, 12, 0, 0, System.DateTimeKind.Utc);
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(1), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(2), "Test", "Test");

        foreach (var zone in new[] { first, first, second, second, first })
        {
            var result = instant.ToStartOfTzYear(zone);
            var midnight = new System.DateTime(2024, 1, 1);
            if (result.Ticks != midnight.Ticks - zone.BaseUtcOffset.Ticks || result.Kind != System.DateTimeKind.Utc)
                throw new System.InvalidOperationException("Incorrect UTC boundary for the supplied zone.");
        }
    }
}
