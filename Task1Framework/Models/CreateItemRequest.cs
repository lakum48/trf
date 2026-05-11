namespace Task1Framework.Models;

public sealed class CreateItemRequest
{
    public string? Title { get; init; }
    public decimal? EstimatedHours { get; init; }
}
