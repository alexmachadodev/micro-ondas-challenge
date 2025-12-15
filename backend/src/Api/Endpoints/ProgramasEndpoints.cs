namespace Microondas.API.Endpoints;

public static class ProgramasEndpoints
{
    public static IEndpointRouteBuilder MapProgramasEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api/programas")
            .RequireAuthorization();

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new ListarProgramasQuery());
            return Results.Ok(result);
        });

        group.MapPost("/", async (CadastrarProgramaCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/programas/{result.Id}", result);
        });

        return builder;
    }
}
