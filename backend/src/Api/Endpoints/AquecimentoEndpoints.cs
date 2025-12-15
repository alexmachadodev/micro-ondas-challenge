namespace Microondas.API.Endpoints;

public static class AquecimentoEndpoints
{
    public static IEndpointRouteBuilder MapAquecimentoEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api/aquecimento")
            .RequireAuthorization();

        group.MapPost("/iniciar", async (IniciarAquecimentoCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            return Results.Ok(new { message = result });
        });

        return builder;
    }
}
