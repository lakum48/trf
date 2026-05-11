using Pr2.ModulesAndDi.Services;

namespace Pr2.ModulesAndDi.Tests;

[Trait("Practice", "2")]
[Trait("Suite", "Модули и DI — формат строки каталога «название|часы»")]
public sealed class StudyLineValidatorTests
{
    [Fact(DisplayName = "[Практика 2] StudyLineValidator: корректная строка «название|часы» без ошибок")]
    public void Valid_line_has_no_errors()
    {
        var e = StudyLineValidator.Validate("Заголовок задачи|2.5");
        Assert.Empty(e);
    }

    [Fact(DisplayName = "[Практика 2] StudyLineValidator: отрицательные часы после «|» отклоняются")]
    public void Rejects_negative_hours()
    {
        var e = StudyLineValidator.Validate("Заголовок задачи|-1");
        Assert.NotEmpty(e);
    }

    [Fact(DisplayName = "[Практика 2] StudyLineValidator: слишком короткое название (до «|») отклоняется")]
    public void Rejects_short_title()
    {
        var e = StudyLineValidator.Validate("аб|0");
        Assert.NotEmpty(e);
    }

    [Fact(DisplayName = "[Практика 2] StudyLineValidator: строка без разделителя «|» отклоняется")]
    public void Rejects_missing_pipe()
    {
        var e = StudyLineValidator.Validate("Только текст без часов");
        Assert.NotEmpty(e);
    }
}
