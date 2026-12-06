using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Airtable.Core.Extensions;
using Airtable.Core.Models;

namespace Airtable.Models;

/// <summary>
/// Request body for creating or replacing a SCIM user.
/// </summary>
public record ScimUserCreateRequest
{
    [JsonPropertyName("schemas")]
    public required IReadOnlyList<string> Schemas
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique username for the user, typically an email address.
    /// </summary>
    [JsonPropertyName("userName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public Name? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emails")]
    public IReadOnlyList<Email>? Emails { get; init; }

    /// <summary>
    /// Whether the user account should be active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active")]
    public bool? Active { get; init; } = true;

    /// <summary>
    /// The user's job title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScimUserCreateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schemas.ValueEquals(other.Schemas)
            && UserName.ValueEquals(other.UserName)
            && Name.ValueEquals(other.Name)
            && Emails.ValueEquals(other.Emails)
            && Active.ValueEquals(other.Active)
            && Title.ValueEquals(other.Title)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schemas);
        hash.AddValue(UserName);
        hash.AddValue(Name);
        hash.AddValue(Emails);
        hash.AddValue(Active);
        hash.AddValue(Title);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
