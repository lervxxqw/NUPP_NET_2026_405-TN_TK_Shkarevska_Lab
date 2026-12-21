using Library.Infrastructure.Data;
using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using Library.Infrastructure.Services;
using Library.Common.Services;
using Library.Common.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddLibraryInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LibraryContext>(options => options.UseSqlite(connectionString));
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<ICrudServiceAsync<Book>, BookCrudServiceAsync>();
        services.AddScoped<ICrudServiceAsync<Author>, AuthorCrudServiceAsync>();
        return services;
    }
}
