namespace Microondas.API.Configuration;

public static class ApiConfiguration
{
    public static IServiceCollection AddApiConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSwaggerConfig();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(typeof(CadastrarProgramaCommand).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(CadastrarProgramaCommand).Assembly);

        services.AddInfrastructure(configuration);

        services.AddJwtAuthentication(configuration);

        return services;
    }
}
