namespace Microondas.API.Configuration;

public static class SerilogConfig
{
    public static WebApplicationBuilder AddSerilogConfig(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog();

        return builder;
    }
}