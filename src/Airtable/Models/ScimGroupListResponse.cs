using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// A SCIM 2.0 ListResponse containing group resources.
/// </summary>
public record ScimGroupListResponse
{
    [JsonPropertyName("schemas")]
    public required IReadOnlyList<string> Schemas
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total number of results matching the query.
    /// </summary>
    [JsonPropertyName("totalResults")]
    public required int TotalResults { get; init; }

    /// <summary>
    /// The number of results returned in this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("itemsPerPage")]
    public int? ItemsPerPage { get; init; }

    /// <summary>
    /// The 1-based index of the first result in this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startIndex")]
    public int? StartIndex { get; init; }

    /// <summary>
    /// The list of SCIM group resources.
    /// </summary>
    [JsonPropertyName("Resources")]
    public required IReadOnlyList<ScimGroup> Resources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScimGroupListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schemas.ValueEquals(other.Schemas)
            && TotalResults.ValueEquals(other.TotalResults)
            && ItemsPerPage.ValueEquals(other.ItemsPerPage)
            && StartIndex.ValueEquals(other.StartIndex)
            && Resources.ValueEquals(other.Resources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schemas);
        hash.AddValue(TotalResults);
        hash.AddValue(ItemsPerPage);
        hash.AddValue(StartIndex);
        hash.AddValue(Resources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
