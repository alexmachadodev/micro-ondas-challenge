namespace Microondas.API.Endpoints;

public static class AutenticacaoEndpoints
{
    public static IEndpointRouteBuilder MapAutenticacaoEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api/auth");

        group.MapPost("/login", async (LoginCommand command, IMediator mediator) =>
        {
            try 
            {
                var token = await mediator.Send(command);
                return Results.Ok(new { token });
            }
            catch(MicroondasApplicationException ex)
            {
                return Results.Json(new { error = ex.Message }, statusCode: 401);
            }
        });

        return builder;
    }
}
