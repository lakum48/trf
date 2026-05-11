using Microsoft.Extensions.Configuration;
using Pr3.ConfigAndSecurity.Config;

namespace Pr3.ConfigAndSecurity.Tests;

[Trait("Practice", "3")]
[Trait("Suite", "Конфигурация и безопасность — приоритет источников и валидация")]
public sealed class ConfigurationPriorityTests
{
    private static Dictionary<string, string> SwitchMappings => new(StringComparer.OrdinalIgnoreCase)
    {
        ["--mode"] = "App:Mode",
        ["--origins"] = "App:TrustedOrigins",
        ["--readPerMinute"] = "App:RateLimits:ReadPerMinute",
        ["--writePerMinute"] = "App:RateLimits:WritePerMinute"
    };

    [Fact(DisplayName = "[Практика 3] Порядок как в Program: JSON → PR3_ env → командная строка; последний перекрывает")]
    public void Приоритет_источников_совпадает_с_Program()
    {
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["App:RateLimits:ReadPerMinute"] = "10"
            })
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PR3__App__RateLimits__ReadPerMinute"] = "20"
            })
            .AddCommandLine(new[] { "--readPerMinute", "30" }, SwitchMappings)
            .Build();

        var opt = new AppOptions();
        cfg.GetSection("App").Bind(opt);

        Assert.Equal(30, opt.RateLimits.ReadPerMinute);
    }

    [Fact(DisplayName = "[Практика 3] AppOptionsValidator: пустые origins и нулевые лимиты дают непустой список ошибок")]
    public void Некорректные_настройки_даёт_ошибки_проверки()
    {
        var opt = new AppOptions
        {
            TrustedOrigins = Array.Empty<string>(),
            RateLimits = new RateLimitOptions { ReadPerMinute = 0, WritePerMinute = 0 }
        };

        var errors = AppOptionsValidator.Validate(opt);

        Assert.True(errors.Count >= 2);
        Assert.Contains(errors, e => e.Contains("доверенных", StringComparison.OrdinalIgnoreCase));
    }
}
