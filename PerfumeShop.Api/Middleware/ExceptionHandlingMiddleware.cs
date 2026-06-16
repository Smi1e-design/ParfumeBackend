using FluentValidation;
using PerfumeShop.Api.Common;
using PerfumeShop.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

namespace PerfumeShop.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(ex, "Request was canceled by the client.");

            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 499;
            }
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await WriteAsync(context, ex.Message, context.Response.StatusCode);
        }
        catch (AppException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await WriteAsync(context, ex.Message, ex.StatusCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await WriteAsync(context, "An unexpected error occurred.", context.Response.StatusCode);
        }
    }

    private static Task WriteAsync(HttpContext context, string message, int statusCode)
    {
        context.Response.ContentType = "application/json";
        var payload = JsonSerializer.Serialize(new ErrorResponse
        {
            Message = message,
            StatusCode = statusCode,
            TraceId = context.TraceIdentifier
        });

        return context.Response.WriteAsync(payload);
    }
}
