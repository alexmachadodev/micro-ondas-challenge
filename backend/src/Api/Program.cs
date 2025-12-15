using Microondas.Infrastructure.Persistence;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel:LogEventLevel.Error)
    .CreateBootstrapLogger();

Log.Information("Inicializando a aplicação ...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddSerilogConfig();
    builder.Services.AddApiConfiguration(builder.Configuration);
    builder.Services.AddCorsConfig(builder.Configuration);

    var app = builder.Build();

    app.UseSwaggerConfig();

    app.UseCorsConfig();

    app.UseMiddleware<GlobalExceptionHandler>();

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapAutenticacaoEndpoints();
    app.MapProgramasEndpoints();
    app.MapAquecimentoEndpoints();

    using (var scope = app.Services.CreateScope())
    {
        await InicializadorBancoDados.Inicializar(scope.ServiceProvider);
    }

    await app.RunAsync();

}
catch (Exception exc)
{
    Log.Fatal(exc, "O aplicativo não pôde ser iniciado.");
}
finally
{
    await Log.CloseAndFlushAsync();
}