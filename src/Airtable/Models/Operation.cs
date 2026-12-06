using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;
using Airtable.Models.Enums;

namespace Airtable.Models;

public record Operation
{
    /// <summary>
    /// The operation type.
    /// </summary>
    [JsonPropertyName("op")]
    public required Op Op
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The attribute path to operate on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// The value to set for add and replace operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Operation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Op.ValueEquals(other.Op)
            && Path.ValueEquals(other.Path)
            && Value.ValueEquals(other.Value)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Op);
        hash.AddValue(Path);
        hash.AddValue(Value);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
