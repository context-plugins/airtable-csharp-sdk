using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// A paginated list of bases accessible to the authenticated user.
/// </summary>
public record BaseList
{
    [JsonPropertyName("bases")]
    public required IReadOnlyList<BaseSummary> Bases
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Pagination cursor for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offset")]
    public string? Offset { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BaseList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Bases.ValueEquals(other.Bases)
            && Offset.ValueEquals(other.Offset)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Bases);
        hash.AddValue(Offset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
