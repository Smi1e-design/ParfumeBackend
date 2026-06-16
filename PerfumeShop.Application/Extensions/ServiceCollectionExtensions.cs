using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PerfumeShop.Application.Mapping;
using System.Reflection;

namespace PerfumeShop.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }
}
