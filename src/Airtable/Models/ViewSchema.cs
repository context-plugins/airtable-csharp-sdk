using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;
using Airtable.Models.Enums;

namespace Airtable.Models;

/// <summary>
/// The schema definition of a view within a table.
/// </summary>
public record ViewSchema
{
    /// <summary>
    /// The unique identifier of the view (starts with 'viw').
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the view.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the view.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeViewSchema Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If set, this is a personal view only visible to the specified user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalForUserId")]
    public string? PersonalForUserId { get; init; }

    /// <summary>
    /// The IDs of fields visible in this view. Only included if visibleFieldIds is requested via the include parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("visibleFieldIds")]
    public IReadOnlyList<string>? VisibleFieldIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ViewSchema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && PersonalForUserId.ValueEquals(other.PersonalForUserId)
            && VisibleFieldIds.ValueEquals(other.VisibleFieldIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(PersonalForUserId);
        hash.AddValue(VisibleFieldIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
