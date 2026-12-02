using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<BookRepository>();
        services.AddScoped<IBookRepository>(provider => provider.GetRequiredService<BookRepository>());
        services.AddScoped<IBookQueries>(provider => provider.GetRequiredService<BookRepository>());
        
        services.AddScoped<GenreRepository>();
        services.AddScoped<IGenreRepository>(provider => provider.GetRequiredService<GenreRepository>());
        services.AddScoped<IGenreQueries>(provider => provider.GetRequiredService<GenreRepository>());
        
        services.AddScoped<PublisherRepository>();
        services.AddScoped<IPublisherRepository>(provider => provider.GetRequiredService<PublisherRepository>());
        services.AddScoped<IPublisherQueries>(provider => provider.GetRequiredService<PublisherRepository>());
        
        services.AddScoped<AuthorRepository>();
        services.AddScoped<IAuthorRepository>(provider => provider.GetRequiredService<AuthorRepository>());
        services.AddScoped<IAuthorQueries>(provider => provider.GetRequiredService<AuthorRepository>());
        
        services.AddScoped<IBookCoverRepository, BookCoverRepository>();
    }
}