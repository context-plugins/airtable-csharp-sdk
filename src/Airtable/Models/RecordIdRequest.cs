using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

public record RecordIdRequest
{
    /// <summary>
    /// A mapping of field names (or field IDs when returnFieldsByFieldId is true) to their cell values. The structure depends on the field types defined in the table schema.
    /// </summary>
    [JsonPropertyName("fields")]
    public required IReadOnlyDictionary<string, JsonElement> Fields
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// If true, the API will attempt to convert string values to the appropriate cell value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typecast")]
    public bool? Typecast { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnFieldsByFieldId")]
    public bool? ReturnFieldsByFieldId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecordIdRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fields.ValueEquals(other.Fields)
            && Typecast.ValueEquals(other.Typecast)
            && ReturnFieldsByFieldId.ValueEquals(other.ReturnFieldsByFieldId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fields);
        hash.AddValue(Typecast);
        hash.AddValue(ReturnFieldsByFieldId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
