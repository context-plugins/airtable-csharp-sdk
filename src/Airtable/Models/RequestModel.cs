using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

public record RequestModel
{
    [JsonPropertyName("records")]
    [MaxLength(10)]
    public required IReadOnlyList<RecordRequest> Records
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, the API will attempt to convert string values to the appropriate cell value type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typecast")]
    public bool? Typecast { get; init; }

    /// <summary>
    /// If true, the response will use field IDs as keys instead of field names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("returnFieldsByFieldId")]
    public bool? ReturnFieldsByFieldId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Records.ValueEquals(other.Records)
            && Typecast.ValueEquals(other.Typecast)
            && ReturnFieldsByFieldId.ValueEquals(other.ReturnFieldsByFieldId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Records);
        hash.AddValue(Typecast);
        hash.AddValue(ReturnFieldsByFieldId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
