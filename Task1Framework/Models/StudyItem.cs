namespace Task1Framework.Models;

/// <summary>Элемент каталога учебных задач (предметная область).</summary>
public sealed record StudyItem(Guid Id, string Title, decimal EstimatedHours);
