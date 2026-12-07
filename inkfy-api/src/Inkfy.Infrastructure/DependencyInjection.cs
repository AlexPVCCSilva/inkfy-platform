using Inkfy.Application.Interfaces;
using Inkfy.Application.Services;
using Inkfy.Infrastructure.Data;
using Inkfy.Infrastructure.Gateways;
using Inkfy.Infrastructure.Repositories;
using Inkfy.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Inkfy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInkfyInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' não encontrada.");

        var serverVersion = new MySqlServerVersion(new Version(8, 0, 46));

        services.AddDbContext<InkfyDbContext>(options =>
            options.UseMySql(connectionString, serverVersion));

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEstiloRepository, EstiloRepository>();
        services.AddScoped<ITatuadorRepository, TatuadorRepository>();
        services.AddScoped<IDisponibilidadeRepository, DisponibilidadeRepository>();
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();

        services.AddScoped<IGatewayPagamento, SandboxPixGateway>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITatuadorService, TatuadorService>();
        services.AddScoped<IDisponibilidadeService, DisponibilidadeService>();
        services.AddScoped<IPortfolioService, PortfolioService>();
        services.AddScoped<IAgendamentoService, AgendamentoService>();
        services.AddScoped<IChatService, ChatService>();

        return services;
    }
}
