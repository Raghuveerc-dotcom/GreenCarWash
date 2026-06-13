using System.Text.Json;
using GreenCarWash.Models;
using GreenCarWash.Exceptions;

namespace GreenCarWash.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (NotFoundException ex)
            { await Respond(ctx, 404, ex.Message); }
        catch (ValidationException ex)
            { await Respond(ctx, 400, ex.Message); }
        catch (DuplicateException ex)
            { await Respond(ctx, 409, ex.Message); }
        catch (BusinessRuleException ex)
            { await Respond(ctx, 422, ex.Message); }
        catch (UnauthorizedException ex)
            { await Respond(ctx, 403, ex.Message); }
        catch (PaymentException ex)
            {
                _logger.LogWarning(ex, "Payment processing failure");
                await Respond(ctx, 402, ex.Message);
            }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                ctx.Request.Method, ctx.Request.Path);
            await Respond(ctx, 500, "An unexpected error occurred.");
        }
    }

    private static async Task Respond(HttpContext ctx, int code, string msg)
    {
        ctx.Response.StatusCode  = code;
        ctx.Response.ContentType = "application/json";
        var body = JsonSerializer.Serialize(ApiResponse<object>.Fail(msg, code));
        await ctx.Response.WriteAsync(body);
    }
}
