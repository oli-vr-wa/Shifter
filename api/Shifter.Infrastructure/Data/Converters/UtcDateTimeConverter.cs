using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Shifter.Infrastructure.Data.Converters;

/// <summary>
/// Converts DateTime values to Coordinated Universal Time (UTC) when writing to and reading from the data store.
/// </summary>
/// <remarks>Local values are converted to UTC, unspecified values are treated as UTC, and UTC values remain
/// unchanged. Values read from the data store are marked as UTC without changing the underlying date and
/// time.</remarks>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => ToUtc(value),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc))
{
    /// <summary>
    /// Converts a DateTime value to UTC. If the value is already in UTC, it returns it as is. If it's in local time, it converts it to UTC. 
    /// If the kind is unspecified, it assumes the value is in UTC and specifies the kind accordingly. 
    /// </summary>
    /// <param name="value">The DateTime value to convert to UTC.</param>
    /// <returns>The UTC DateTime value.</returns>
    internal static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}

public class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
    value => value.HasValue ? UtcDateTimeConverter.ToUtc(value.Value) : value,
    value => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value);
