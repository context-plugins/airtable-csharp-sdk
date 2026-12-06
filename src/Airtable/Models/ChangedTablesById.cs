using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

public record ChangedTablesById
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changedRecordsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? ChangedRecordsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdRecordsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CreatedRecordsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destroyedRecordIds")]
    public IReadOnlyList<string>? DestroyedRecordIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changedFieldsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? ChangedFieldsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdFieldsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CreatedFieldsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destroyedFieldIds")]
    public IReadOnlyList<string>? DestroyedFieldIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changedViewsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? ChangedViewsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdViewsById")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CreatedViewsById
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destroyedViewIds")]
    public IReadOnlyList<string>? DestroyedViewIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChangedTablesById? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangedRecordsById.ValueEquals(other.ChangedRecordsById)
            && CreatedRecordsById.ValueEquals(other.CreatedRecordsById)
            && DestroyedRecordIds.ValueEquals(other.DestroyedRecordIds)
            && ChangedFieldsById.ValueEquals(other.ChangedFieldsById)
            && CreatedFieldsById.ValueEquals(other.CreatedFieldsById)
            && DestroyedFieldIds.ValueEquals(other.DestroyedFieldIds)
            && ChangedViewsById.ValueEquals(other.ChangedViewsById)
            && CreatedViewsById.ValueEquals(other.CreatedViewsById)
            && DestroyedViewIds.ValueEquals(other.DestroyedViewIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangedRecordsById);
        hash.AddValue(CreatedRecordsById);
        hash.AddValue(DestroyedRecordIds);
        hash.AddValue(ChangedFieldsById);
        hash.AddValue(CreatedFieldsById);
        hash.AddValue(DestroyedFieldIds);
        hash.AddValue(ChangedViewsById);
        hash.AddValue(CreatedViewsById);
        hash.AddValue(DestroyedViewIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
