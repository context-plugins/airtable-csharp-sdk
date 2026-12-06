using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// A paginated list of webhook payloads.
/// </summary>
public record WebhookPayloadList
{
    [JsonPropertyName("payloads")]
    public required IReadOnlyList<WebhookPayload> Payloads
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cursor for fetching the next page of payloads.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cursor")]
    public int? Cursor { get; init; }

    /// <summary>
    /// Whether there may be more payloads to fetch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mightHaveMore")]
    public bool? MightHaveMore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookPayloadList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Payloads.ValueEquals(other.Payloads)
            && Cursor.ValueEquals(other.Cursor)
            && MightHaveMore.ValueEquals(other.MightHaveMore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Payloads);
        hash.AddValue(Cursor);
        hash.AddValue(MightHaveMore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
