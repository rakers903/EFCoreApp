using Application.Abstractions;
using Application.Services;
using Domain.Exceptions;
using Domain.Repositories;
using Infrastructure.Repositories;
using Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

await Host.CreateDefaultBuilder(args)
    .UseEnvironment(Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development")
    .ConfigureServices((context, services) =>
    {
        services.Configure<AppSettings>(context.Configuration.GetSection("AppSettings"));
        services.AddSingleton<IAuthorService, DefaultAuthorService>();
        services.Configure<DatabaseSettings>(context.Configuration.GetSection("DatabaseSettings"));
        services.AddSingleton<IAuthorRepository, DefaultAuthorRepository>();
        services.AddHostedService<EFCoreApp.Application>();
    })
    .Build()
    .RunAsync();

public record class AppSettings
{
    public string Name { get; init; } = string.Empty;
}
