namespace TagerAI.BLL.DTOs.Catalog;

public class CreateCategoryRequest
{
    public required string Name { get; init; }
}

public class UpdateCategoryRequest
{
    public required string Name { get; init; }
}

public class CategoryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public int ProductCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
