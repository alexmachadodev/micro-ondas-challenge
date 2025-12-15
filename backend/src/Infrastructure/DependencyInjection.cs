namespace Microondas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var stringConexao = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<MicroondasDbContext>(options =>
            options.UseSqlServer(stringConexao));

        services.AddScoped<IProgramaAquecimentoRepository, ProgramaAquecimentoRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
