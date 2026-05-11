using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Core;

namespace Pr2.ModulesAndDi.Tests;

[Trait("Practice", "2")]
[Trait("Suite", "Модули и DI — каталог модулей и порядок выполнения")]
public sealed class ModuleCatalogTests
{
    [Fact(DisplayName = "[Практика 2] ModuleCatalog: порядок модулей A→B→C согласован с графом зависимостей")]
    public void Порядок_запуска_учитывает_зависимости()
    {
        var a = new FakeModule("A", Array.Empty<string>());
        var b = new FakeModule("B", new[] { "A" });
        var c = new FakeModule("C", new[] { "B" });

        var all = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [a.Name] = a,
            [b.Name] = b,
            [c.Name] = c
        };

        var order = ModuleCatalog.BuildExecutionOrder(all, new[] { "A", "B", "C" });

        Assert.Equal(new[] { "A", "B", "C" }, order.Select(m => m.Name).ToArray());
    }

    [Fact(DisplayName = "[Практика 2] ModuleCatalog: включён несуществующий модуль — ModuleLoadException с текстом «Модуль не найден»")]
    public void Отсутствующий_модуль_даёт_понятную_ошибку()
    {
        var a = new FakeModule("A", Array.Empty<string>());

        var all = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [a.Name] = a
        };

        var ex = Assert.Throws<ModuleLoadException>(() => ModuleCatalog.BuildExecutionOrder(all, new[] { "A", "B" }));
        Assert.Contains("Модуль не найден", ex.Message);
    }

    [Fact(DisplayName = "[Практика 2] ModuleCatalog: у включённого модуля не хватает зависимости в списке — понятная ошибка")]
    public void Отсутствующая_зависимость_включённых_модулей_даёт_ошибку()
    {
        var core = new FakeModule("Core", Array.Empty<string>());
        var export = new FakeModule("Export", new[] { "Core", "Validation" });

        var all = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [core.Name] = core,
            [export.Name] = export
        };

        var ex = Assert.Throws<ModuleLoadException>(() =>
            ModuleCatalog.BuildExecutionOrder(all, new[] { "Core", "Export" }));
        Assert.Contains("Не хватает", ex.Message);
    }

    [Fact(DisplayName = "[Практика 2] ModuleCatalog: цикл A↔B в Requires — обнаружение циклической зависимости")]
    public void Цикл_зависимостей_обнаруживается()
    {
        var a = new FakeModule("A", new[] { "B" });
        var b = new FakeModule("B", new[] { "A" });

        var all = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase)
        {
            [a.Name] = a,
            [b.Name] = b
        };

        var ex = Assert.Throws<ModuleLoadException>(() => ModuleCatalog.BuildExecutionOrder(all, new[] { "A", "B" }));
        Assert.Contains("циклическая", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "[Практика 2] IAppModule.InitializeAsync получает IServiceProvider с зарегистрированными сервисами (DI)")]
    public async Task Внедрение_зависимостей_работает()
    {
        var services = new ServiceCollection();
        services.AddSingleton<MarkerService>();

        var provider = services.BuildServiceProvider();

        var module = new FakeModule("A", Array.Empty<string>())
        {
            OnInit = sp =>
            {
                var s = sp.GetService<MarkerService>();
                Assert.NotNull(s);
            }
        };

        await module.InitializeAsync(provider, CancellationToken.None);
    }

    private sealed class MarkerService { }

    private sealed class FakeModule : IAppModule
    {
        public FakeModule(string name, IReadOnlyCollection<string> requires)
        {
            Name = name;
            Requires = requires;
        }

        public string Name { get; }

        public IReadOnlyCollection<string> Requires { get; }

        public Action<IServiceProvider>? OnInit { get; init; }

        public void RegisterServices(IServiceCollection services) { }

        public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            OnInit?.Invoke(serviceProvider);
            return Task.CompletedTask;
        }
    }
}
