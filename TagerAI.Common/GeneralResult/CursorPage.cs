namespace TagerAI.Common.GeneralResult;

public sealed class CursorPage<T>
{
    public List<T> Items { get; init; } = [];

    public string? NextCursor { get; init; }

    public bool HasMore { get; init; }
}
