using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Pr3.ConfigAndSecurity.Config;

namespace Pr3.ConfigAndSecurity.Tests;

/// <summary>Подмена <see cref="AppOptions"/> в DI для интеграционных тестов (лимиты, CORS-origins).</summary>
internal sealed class Pr3WebAppFactory : WebApplicationFactory<Program>
{
    private readonly AppOptions _appOptions;

    public Pr3WebAppFactory(AppOptions appOptions) => _appOptions = appOptions;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services => { services.AddSingleton(_appOptions); });
    }
}
