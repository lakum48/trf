namespace Pr2.ModulesAndDi.Services;

/// <summary>Правила строки каталога учебных работ в формате «название|часы» (согласовано с темой практики 1).</summary>
public static class StudyLineValidator
{
    public const int MinTitleLength = 3;
    public const int MaxTitleLength = 200;

    public static IReadOnlyList<string> Validate(string value)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add("Строка не должна быть пустой.");
            return errors;
        }

        var t = value.Trim();
        var pipe = t.IndexOf('|');
        if (pipe < 0)
        {
            errors.Add("Ожидается формат «название|часы».");
            return errors;
        }

        var title = t[..pipe].Trim();
        var hoursPart = t[(pipe + 1)..].Trim();

        if (title.Length < MinTitleLength)
            errors.Add($"Название не короче {MinTitleLength} символов.");
        if (title.Length > MaxTitleLength)
            errors.Add($"Название не длиннее {MaxTitleLength} символов.");

        if (!decimal.TryParse(hoursPart, System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out var hours))
            errors.Add("Часы должны быть числом (InvariantCulture).");
        else if (hours < 0)
            errors.Add("Часы не могут быть отрицательными.");

        return errors;
    }
}
