namespace Microondas.API.Common.Errors;

public class GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Erro não tratado: {Message}", exception.Message);


        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        if (exception is ArgumentException || exception.Message.Contains("inválido") || exception is MicroondasApplicationException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        }
        else if (exception is ValidationException validationException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            var errors = validationException.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });

            var errorResponse = new
            {
                status = context.Response.StatusCode,
                message = "Erro de validação.",
                errors
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }

        var response = new
        {
            status = context.Response.StatusCode,
            message = "Ocorreu um erro no processamento.",
            detail = exception.Message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
