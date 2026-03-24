using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var problem = new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = ex.Message,
                Status = 500
            };

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}