using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// Request body for creating a new base.
/// </summary>
public record CreateBaseRequest
{
    /// <summary>
    /// The name of the new base.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the workspace where the base will be created (starts with 'wsp').
    /// </summary>
    [JsonPropertyName("workspaceId")]
    public required string WorkspaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initial table definitions for the base.
    /// </summary>
    [JsonPropertyName("tables")]
    [MinLength(1)]
    public required IReadOnlyList<Table> Tables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateBaseRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && Tables.ValueEquals(other.Tables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(WorkspaceId);
        hash.AddValue(Tables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
