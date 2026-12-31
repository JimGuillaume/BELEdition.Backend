using Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Security;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Services externes (email, stockage de fichiers)
        services.AddSingleton<IEidHasher, EidHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<INettoyeurHtml, NettoyeurHtml>();
        services.AddScoped<IItsmeClient, ItsmeClient>();
        services.AddSingleton<IEidCertificateReader, EidCertificateReader>();

        return services;
    }
}
