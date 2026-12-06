using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// A single webhook payload representing a batch of changes.
/// </summary>
public record WebhookPayload
{
    /// <summary>
    /// The time when the payload was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The transaction number for this batch of changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("baseTransactionNumber")]
    public int? BaseTransactionNumber { get; init; }

    /// <summary>
    /// The format version of the payload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadFormat")]
    public string? PayloadFormat { get; init; }

    /// <summary>
    /// Metadata about the action that triggered the webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionMetadata")]
    public ActionMetadata? ActionMetadata { get; init; }

    /// <summary>
    /// A mapping of table IDs to their changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changedTablesById")]
    public IReadOnlyDictionary<string, ChangedTablesById>? ChangedTablesById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookPayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timestamp.ValueEquals(other.Timestamp)
            && BaseTransactionNumber.ValueEquals(other.BaseTransactionNumber)
            && PayloadFormat.ValueEquals(other.PayloadFormat)
            && ActionMetadata.ValueEquals(other.ActionMetadata)
            && ChangedTablesById.ValueEquals(other.ChangedTablesById)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timestamp);
        hash.AddValue(BaseTransactionNumber);
        hash.AddValue(PayloadFormat);
        hash.AddValue(ActionMetadata);
        hash.AddValue(ChangedTablesById);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
