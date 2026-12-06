using System;
using System.Text.Json.Serialization;
using Airtable.Core.Models;

namespace Airtable.Models;

public record RecordIdCommentsRequest
{
    /// <summary>
    /// The text content of the comment. Supports @[usrXXXXXXXX] syntax for mentions.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
