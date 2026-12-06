using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// The schema definition of a table within a base.
/// </summary>
public record TableSchema
{
    /// <summary>
    /// The unique identifier of the table (starts with 'tbl').
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the primary field for this table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryFieldId")]
    public string? PrimaryFieldId { get; init; }

    /// <summary>
    /// The list of field definitions in the table.
    /// </summary>
    [JsonPropertyName("fields")]
    public required IReadOnlyList<FieldSchema> Fields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of view definitions in the table.
    /// </summary>
    [JsonPropertyName("views")]
    public required IReadOnlyList<ViewSchema> Views
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TableSchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && PrimaryFieldId.ValueEquals(other.PrimaryFieldId)
            && Fields.ValueEquals(other.Fields)
            && Views.ValueEquals(other.Views)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(PrimaryFieldId);
        hash.AddValue(Fields);
        hash.AddValue(Views);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
