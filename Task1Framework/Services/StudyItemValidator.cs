using Task1Framework.Models;

namespace Task1Framework.Services;

public static class StudyItemValidator
{
    public const int MaxTitleLength = 200;

    /// <summary>Правила: непустое имя, неотрицательные часы, ограничение длины названия.</summary>
    public static IReadOnlyList<string> ValidateCreate(string? title, decimal? estimatedHours)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(title))
            errors.Add("Название задачи не должно быть пустым.");
        else if (title.Length > MaxTitleLength)
            errors.Add($"Название не длиннее {MaxTitleLength} символов.");
        if (estimatedHours is null)
            errors.Add("Поле estimatedHours обязательно.");
        else if (estimatedHours < 0)
            errors.Add("Оценка трудоёмкости (часы) не может быть отрицательной.");
        return errors;
    }
}
