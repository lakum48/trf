using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Core;
using Pr2.ModulesAndDi.Services;

namespace Pr2.ModulesAndDi.Modules;

public sealed class ValidationModule : IAppModule
{
    public string Name => "Validation";

    public IReadOnlyCollection<string> Requires => new[] { "Core" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IAppAction, ValidationAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        => Task.CompletedTask;

    private sealed class ValidationAction : IAppAction
    {
        private readonly IStorage _storage;

        public ValidationAction(IStorage storage) => _storage = storage;

        public string Title => "Проверка правил данных";

        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var line = "Практика №2: модульный каркас и DI|1.5";
            var errors = StudyLineValidator.Validate(line);
            if (errors.Count > 0)
                throw new InvalidOperationException(string.Join(" ", errors));

            _storage.Add(line);
            return Task.CompletedTask;
        }
    }
}
