using System;
using System.Text.Json.Serialization;
using Airtable.Core.Enum;

namespace Airtable.Models.Enums;

/// <summary>
/// The type of the view.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeViewSchema>))]
public sealed class TypeViewSchema : OpenStringEnum<TypeViewSchema>
{
    private TypeViewSchema(string value) : base(value)
    {
    }

    public static readonly TypeViewSchema Grid = new("grid");

    public static readonly TypeViewSchema Form = new("form");

    public static readonly TypeViewSchema Calendar = new("calendar");

    public static readonly TypeViewSchema Gallery = new("gallery");

    public static readonly TypeViewSchema Kanban = new("kanban");

    public static readonly TypeViewSchema Timeline = new("timeline");

    public static readonly TypeViewSchema Block = new("block");

    public TResult Match<TResult>(Func<TResult> onGrid,
        Func<TResult> onForm,
        Func<TResult> onCalendar,
        Func<TResult> onGallery,
        Func<TResult> onKanban,
        Func<TResult> onTimeline,
        Func<TResult> onBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Grid => onGrid(),
            _ when this == Form => onForm(),
            _ when this == Calendar => onCalendar(),
            _ when this == Gallery => onGallery(),
            _ when this == Kanban => onKanban(),
            _ when this == Timeline => onTimeline(),
            _ when this == Block => onBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrid,
        Action onForm,
        Action onCalendar,
        Action onGallery,
        Action onKanban,
        Action onTimeline,
        Action onBlock,
        Action<string> otherwise)
    {
        if (this == Grid) onGrid();
        else if (this == Form) onForm();
        else if (this == Calendar) onCalendar();
        else if (this == Gallery) onGallery();
        else if (this == Kanban) onKanban();
        else if (this == Timeline) onTimeline();
        else if (this == Block) onBlock();
        else otherwise(Value);
    }
}
