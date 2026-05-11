using Task1Framework.Services;

namespace Task1Framework.Tests;

[Trait("Practice", "1")]
[Trait("Suite", "Мини веб-служба — правила предметной области (StudyItemValidator)")]
public class StudyItemValidatorTests
{
    [Fact(DisplayName = "[Практика 1] Валидация: пустое название задачи отклоняется")]
    public void ValidateCreate_rejects_empty_title()
    {
        var e = StudyItemValidator.ValidateCreate("  ", 1m);
        Assert.Contains(e, x => x.Contains("пуст", StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "[Практика 1] Валидация: отрицательные estimatedHours отклоняются")]
    public void ValidateCreate_rejects_negative_hours()
    {
        var e = StudyItemValidator.ValidateCreate("Задача", -0.01m);
        Assert.Contains(e, x => x.Contains("отриц", StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "[Практика 1] Валидация: название длиннее MaxTitleLength отклоняется")]
    public void ValidateCreate_rejects_title_longer_than_max()
    {
        var title = new string('x', StudyItemValidator.MaxTitleLength + 1);
        var e = StudyItemValidator.ValidateCreate(title, 0m);
        Assert.NotEmpty(e);
    }

    [Fact(DisplayName = "[Практика 1] Валидация: корректная пара название + часы проходит без ошибок")]
    public void ValidateCreate_accepts_valid_payload()
    {
        var e = StudyItemValidator.ValidateCreate("Лабораторная работа", 3.5m);
        Assert.Empty(e);
    }
}
